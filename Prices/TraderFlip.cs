using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Commerce;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Prices;

// Without found in raid only, buying from a trader and listing on the flea pays whenever the flea price is far over
// the trader's (live's prices hold because live allows only found in raid items). Each item a trader sells for money
// gets at most: the trader's price, plus the larger of the share its unlock keeps and an allowance spread over the buy
// limit, held so a full stock never makes more than maxPerRestock. The easiest trader that sells it decides.
// Applied where the base prices are set (LivePrices.Use), so every offer and every check sees the same price.
internal static class TraderFlip
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static HandbookHelper? _handbook;
    private static TradersTable? _traders;
    private static readonly MongoId Fence = new("579dc571d53a0658a154fbec");

    public static int Lowered { get; private set; }

    public static void Bind(ConfigManager config, ItemHelper itemHelper, HandbookHelper handbook, TradersTable traders)
    {
        _config = config;
        _itemHelper = itemHelper;
        _handbook = handbook;
        _traders = traders;
    }

    private static bool On => _config is { } config && config.Mod.Prices.TraderFlip.Enabled && !config.Mod.PlayerSelling.FoundInRaidOnly;

    // What one of a currency costs at the cheapest trader that sells it for roubles (Peacekeeper's dollar is 169,
    // the handbook's 122). Roubles 1; a currency no trader sells goes by the handbook.
    private static Dictionary<MongoId, double> CurrencyRates()
    {
        var rates = new Dictionary<MongoId, double> { [Money.ROUBLES] = 1 };
        foreach (var trader in _traders!.Values)
        {
            if (trader.Assort?.Items is not { } items || trader.Assort.BarterScheme is not { } schemes)
            {
                continue;
            }

            foreach (var item in items.Where(item => item.ParentId == "hideout" && _itemHelper!.IsOfBaseclass(item.Template, BaseClasses.MONEY)))
            {
                if (schemes.TryGetValue(item.Id, out var options) && options.FirstOrDefault() is [{ Count: > 0 } pay] && pay.Template == Money.ROUBLES)
                {
                    rates[item.Template] = rates.TryGetValue(item.Template, out var known) ? Math.Min(known, pay.Count!.Value) : pay.Count!.Value;
                }
            }
        }

        return rates;
    }

    public static void Apply(IDictionary<MongoId, double> prices)
    {
        Lowered = 0;
        if (!On || _traders is null || _itemHelper is null || _handbook is null)
        {
            return;
        }

        var settings = _config!.Mod.Prices.TraderFlip;
        var shares = _config.Mod.Prices.Guns;
        var rates = CurrencyRates();
        var caps = new Dictionary<MongoId, double>();
        var why = new Dictionary<MongoId, string>();
        foreach (var (traderId, trader) in _traders)
        {
            if (traderId == Fence || trader.Assort?.Items is not { Count: > 0 } assort || trader.Assort.BarterScheme is not { } schemes
                || QuestDifficulty.OfTrader(traderId) is not { } traderDifficulty)
            {
                continue;
            }

            var questLocks = new Dictionary<MongoId, double?>();
            foreach (var (group, locks) in trader.QuestAssort ?? [])
            {
                foreach (var (assortId, questId) in locks)
                {
                    questLocks[assortId] = group == "started" ? QuestDifficulty.OfStart(questId) : QuestDifficulty.Of(questId);
                }
            }

            var children = assort.Where(entry => entry.ParentId is not null).ToLookup(entry => entry.ParentId!);
            foreach (var root in assort.Where(entry => entry.ParentId == "hideout"))
            {
                // Guns are priced from trader prices already (GunPricing).
                // Paid in roubles or a currency a trader sells for roubles (not GP coins, which can't be bought).
                if (!schemes.TryGetValue(root.Id, out var options) || options.FirstOrDefault() is not [{ Count: > 0 } pay]
                    || !rates.TryGetValue(pay.Template, out var rate)
                    || _itemHelper.IsOfBaseclass(root.Template, BaseClasses.WEAPON)
                    || !prices.TryGetValue(root.Template, out var flea) || flea <= 0)
                {
                    continue;
                }

                var difficulty = traderDifficulty;
                if (questLocks.TryGetValue(root.Id, out var quest))
                {
                    // Behind a quest SPT never gives: nobody can buy it there.
                    if (quest is not { } q)
                    {
                        continue;
                    }

                    difficulty = Math.Max(difficulty, q);
                }

                // An offer with parts that come off (plates, a visor, a headset) is split over them by handbook price.
                // What can't come off (built-in inserts, an ammo box's rounds) is in the item's own flea price.
                var paid = pay.Count!.Value * rate;
                var tree = new List<(SPTarkov.Server.Core.Models.Eft.Common.Tables.Item Item, bool Own)> { (root, true) };
                for (var i = 0; i < tree.Count; i++)
                {
                    var (parent, own) = tree[i];
                    var slots = _itemHelper.GetItem(parent.Template).Value?.Properties?.Slots;
                    foreach (var child in children[parent.Id.ToString()])
                    {
                        var builtIn = parent == root && child.SlotId == "cartridges"
                            || slots?.FirstOrDefault(slot => slot.Name == child.SlotId)?.Properties?.Filters?.FirstOrDefault()?.Locked == true;
                        tree.Add((child, own && builtIn));
                    }
                }

                double Book((SPTarkov.Server.Core.Models.Eft.Common.Tables.Item Item, bool Own) entry) =>
                    _handbook.GetTemplatePrice(entry.Item.Template) * (entry.Item == root ? 1 : Math.Max(1, entry.Item.Upd?.StackObjectsCount ?? 1));
                var total = tree.Sum(Book);
                var cost = total > 0 ? paid * tree.Where(entry => entry.Own).Sum(Book) / total : paid;
                var gap = flea - cost;
                if (cost <= 0 || gap <= 0)
                {
                    if (!caps.TryGetValue(root.Template, out var lower) || flea < lower)
                {
                    caps[root.Template] = flea;
                    why[root.Template] = "trader dearer than the flea";
                }
                    continue;
                }

                var loyalty = trader.Assort.LoyalLevelItems?.GetValueOrDefault(root.Id) ?? 1;
                var share = Math.Clamp(Math.Max(shares.FleaShareByLoyalty.GetValueOrDefault(loyalty.ToString(), 0),
                    shares.FleaShareByDifficulty.GetValueOrDefault(QuestDifficulty.Tier(difficulty), 0)), 0, 1);
                var limit = root.Upd?.BuyRestrictionMax is { } max && max > 0 ? (double)max : 0;
                var margin = share * gap;
                if (limit > 0)
                {
                    margin = Math.Min(Math.Max(margin, settings.AllowancePerRestock / limit), settings.MaxPerRestock / limit);
                }

                var cap = cost + Math.Clamp(margin, 0, gap);
                if (!caps.TryGetValue(root.Template, out var known) || cap < known)
                {
                    caps[root.Template] = cap;
                    why[root.Template] = $"{trader.Base?.Nickname} LL{loyalty} {QuestDifficulty.Tier(difficulty)}, costs {cost:0}, limit {(limit > 0 ? limit.ToString("0") : "none")}, keeps {share:P0}";
                }
            }
        }

        var lowered = new List<object>();
        foreach (var (tpl, cap) in caps)
        {
            if (prices[tpl] > cap + 0.5)
            {
                lowered.Add(new { Item = tpl.ToString(), Name = _itemHelper.GetItem(tpl).Value?.Name, From = Math.Round(prices[tpl]), To = Math.Round(cap), Why = why.GetValueOrDefault(tpl) });
                prices[tpl] = Math.Round(cap);
            }
        }

        Lowered = lowered.Count;
        DataFiles.Write("trader-flip.json", lowered);

        DebugLog.Summary(() => $"Trader flip: {Lowered} item(s) a trader sells held near the trader's price.");
    }
}
