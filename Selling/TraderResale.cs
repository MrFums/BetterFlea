using System.Reflection;
using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Commerce;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Traders;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Eft.Trade;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Services.Ragfair;
using Item = SPTarkov.Server.Core.Models.Eft.Common.Tables.Item;

namespace BetterFlea.Selling;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class TraderResaleLoad(
    ConfigManager configManager,
    ItemHelper itemHelper,
    HandbookHelper handbookHelper,
    TraderHelper traderHelper,
    TradersTable traders,
    RagfairOfferService offers) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        TraderResale.Bind(configManager, itemHelper, handbookHelper, traderHelper, traders, offers);
        new TraderResalePurchasePatch().Enable();
        new TraderResaleListingPatch().Enable();
        return Task.CompletedTask;
    }
}

// Something bought from a trader (cash, barter or Fence) can't be flipped on the flea for a sure profit. For the flea's
// buyers its normal price is what it cost, plus the rest of its flea value only in the share of players who can't buy
// it from that trader themselves: those under the player level its loyalty level needs (a spread around the level
// the server is at, the Wipe Cycle's, or 30 with that off). Early in a wipe most players can't reach LL4, so an LL4
// item bought there and listed at the flea's price still often finds a buyer, slowly (it counts as overpriced); late
// in a wipe it rarely does. An LL1 item, or one from Fence, is worth to buyers what it cost. A barter counts what was
// handed over at its normal price. The flea's own offers of the item aren't touched.
// What was paid is kept per item id (ids stay the same when listed), split over a bought gun's or armour's parts by
// handbook price, so a stripped part carries its share. Stacks merge and split under new ids, so they're kept per
// player and item type as a count still owed and the price per unit, taken off as they're listed and never more than
// the player holds. Saved in data/trader-resale.json.
internal static class TraderResale
{
    private const string FileName = "trader-resale.json";
    private const int MaxItems = 50000;

    private static readonly object Sync = new();
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static HandbookHelper? _handbook;
    private static TraderHelper? _traderHelper;
    private static RagfairOfferService? _offers;
    private static TradersTable? _traders;
    private static ResaleFile _data = new();

    // Spread of player levels around the server's: how many levels it takes to go from most players to few.
    private const double LevelSpread = 5;
    // Buyers with money to spend are well past the server's typical level: a trader item stops being scarce about this
    // many levels before the typical player reaches it (Dorm 314 key barter at Jaeger LL4, level 33, with players
    // around 30: a fifth of the margin is a sure sale, the rest takes its chances).
    private const double LevelLead = 10;
    private const int LevelWithoutWipeCycle = 30;

    [ThreadStatic] private static double? _paidEach;
    [ThreadStatic] private static int _count;
    [ThreadStatic] private static int _needLevel;
    [ThreadStatic] private static HashSet<string>? _ownedBefore;
    [ThreadStatic] private static int _warningsBefore;

    public sealed class ResaleFile
    {
        // Item id -> [roubles paid for that item (its own share), player level its trader level needs].
        [JsonPropertyName("items")]
        public Dictionary<string, double[]> Items { get; set; } = new();

        // Player -> item type -> [count still owed, roubles paid for one, player level needed].
        [JsonPropertyName("stacks")]
        public Dictionary<string, Dictionary<string, double[]>> Stacks { get; set; } = new();

        // A listed stack's id -> the normal price for one of it, for the flea's buyers.
        [JsonPropertyName("listings")]
        public Dictionary<string, double> Listings { get; set; } = new();
    }

    private static bool On => _config?.Mod.PlayerSelling.TraderResale.Enabled == true;

    public static void Bind(ConfigManager config, ItemHelper itemHelper, HandbookHelper handbook, TraderHelper traderHelper,
        TradersTable traders, RagfairOfferService offers)
    {
        _traders = traders;
        _config = config;
        _itemHelper = itemHelper;
        _handbook = handbook;
        _traderHelper = traderHelper;
        _offers = offers;
        _data = DataFiles.Read<ResaleFile>(FileName) ?? new ResaleFile();
    }

    private static bool Stacks(MongoId tpl) =>
        _itemHelper is not null
        && ((_itemHelper.GetItem(tpl).Value?.Properties?.StackMaxSize ?? 1) > 1 || _itemHelper.IsOfBaseclass(tpl, BaseClasses.AMMO_BOX));

    // The player level a trader's loyalty level needs. 1 for Fence and anything unknown.
    private static int NeedLevel(MongoId trader, int? loyalty)
    {
        if (trader == Traders.FENCE || loyalty is not > 1 || _traders?.GetValueOrDefault(trader)?.Base?.LoyaltyLevels is not { } levels)
        {
            return 1;
        }

        return Math.Max(1, levels.ElementAtOrDefault(loyalty.Value - 1)?.MinLevel ?? 1);
    }

    // Share of players who can't buy it from the trader: under the level it needs.
    private static double Lacking(double needLevel)
    {
        if (needLevel <= 1)
        {
            return 0;
        }

        var level = BetterFlea.Prices.WipeEconomy.Level > 0 ? BetterFlea.Prices.WipeEconomy.Level : LevelWithoutWipeCycle;
        return 1 / (1 + Math.Exp((level - needLevel + LevelLead) / LevelSpread));
    }

    // What one is worth to the flea's buyers: what was paid, plus the rest of its value in the share who can't get it.
    private static double Worth(double value, double paid, double needLevel) =>
        Math.Min(value, paid + Math.Max(0, value - paid) * Lacking(needLevel));

    private static bool IsInside(List<Item> inventory, Item item, MongoId root)
    {
        for (var parent = item.ParentId; parent is not null;)
        {
            if (parent == root.ToString())
            {
                return true;
            }

            parent = inventory.FirstOrDefault(i => i.Id.ToString() == parent)?.ParentId;
        }

        return false;
    }

    private static double Book(MongoId tpl) => Math.Max(1, _handbook?.GetTemplatePrice(tpl) ?? 1);

    // What one of the bought item cost in roubles: money at its rate, barter items at their normal price.
    public static void BeforePurchase(PmcData pmcData, ProcessBuyTradeRequestData request, ItemEventRouterResponse output)
    {
        _paidEach = null;
        _ownedBefore = null;
        if (!On || _itemHelper is null || _handbook is null || request.Count is not > 0)
        {
            return;
        }

        double? paid = null;
        var need = 1;
        if (request.Type == "buy_from_trader")
        {
            var assort = _traderHelper?.GetTraderAssortsByTraderId(request.TransactionId);
            need = NeedLevel(request.TransactionId, assort?.LoyalLevelItems?.GetValueOrDefault(request.ItemId));
            var inventory = pmcData.Inventory?.Items ?? [];
            // A barter: what was handed over, as it is (a used key at its uses left), at its normal price.
            if (request.SchemeItems is { Count: > 0 } given && given.All(g => inventory.Any(item => item.Id == g.Id)))
            {
                paid = given.Sum(g =>
                {
                    if (inventory.FirstOrDefault(item => item.Id == g.Id) is not { } item || g.Count is not { } count)
                    {
                        return 0;
                    }

                    if (_itemHelper.IsOfBaseclass(item.Template, BaseClasses.MONEY))
                    {
                        return _handbook.InRoubles(count, item.Template);
                    }

                    var tree = inventory.Where(i => i.Id == item.Id || IsInside(inventory, i, item.Id)).Prepend(item).Distinct().ToList();
                    var stack = Math.Max(1, item.Upd?.StackObjectsCount ?? 1);
                    return (SaleDelayGate.NormalPrice(tree, raw: true) ?? Book(item.Template)) * Math.Min(count, stack);
                }) / Math.Max(1, request.Count ?? 1);
            }
            else if (assort?.BarterScheme?.GetValueOrDefault(request.ItemId) is { } schemes
                && schemes.ElementAtOrDefault(request.SchemeId ?? 0) is { } scheme)
            {
                paid = scheme.Sum(cost => cost.Template is { } tpl && cost.Count is { } count
                    ? _itemHelper.IsOfBaseclass(tpl, BaseClasses.MONEY)
                        ? _handbook.InRoubles(count, tpl)
                        : (SaleDelayGate.NormalPrice([new Item { Id = new MongoId(), Template = tpl }]) ?? Book(tpl)) * count
                    : 0);
            }
        }
        else if (request.Type == "buy_from_ragfair_trader")
        {
            var offer = _offers?.GetOfferByOfferId(request.ItemId);
            paid = offer?.RequirementsCost;
            if (offer?.User?.Id is { } trader)
            {
                need = NeedLevel(trader, offer.LoyaltyLevel);
            }
        }

        if (paid is > 0)
        {
            _paidEach = paid;
            _needLevel = need;
            _count = request.Count.Value;
            _warningsBefore = output.Warnings?.Count ?? 0;
            _ownedBefore = pmcData.Inventory?.Items?.Select(item => item.Id.ToString()).ToHashSet();
        }
    }

    public static void AfterPurchase(PmcData pmcData, MongoId player, ItemEventRouterResponse output)
    {
        var before = _ownedBefore;
        var paidEach = _paidEach;
        _ownedBefore = null;
        _paidEach = null;
        if (before is null || paidEach is not { } each || (output.Warnings?.Count ?? 0) > _warningsBefore)
        {
            return;
        }

        var added = (pmcData.Inventory?.Items ?? []).Where(item => !before.Contains(item.Id.ToString())).ToList();
        if (added.Count == 0)
        {
            return;
        }

        // An ammo box's rounds are inside it and opened later: they're owed as rounds too, at the box's price.
        var units = added.Select(item => (item, n: Math.Max(1, item.Upd?.StackObjectsCount ?? 1))).ToList();
        var books = units.Sum(u => u.item.SlotId == "cartridges" ? 0 : Book(u.item.Template) * u.n);
        var total = each * _count;
        var need = _needLevel;
        lock (Sync)
        {
            foreach (var (item, n) in units)
            {
                if (item.SlotId == "cartridges" && item.ParentId is { } box && added.FirstOrDefault(a => a.Id.ToString() == box) is { } boxItem)
                {
                    var boxShare = total * Book(boxItem.Template) * Math.Max(1, boxItem.Upd?.StackObjectsCount ?? 1) / books;
                    Owe(player, item.Template, n, boxShare / n, need);
                    continue;
                }

                var share = total * Book(item.Template) * n / books;
                if (Stacks(item.Template))
                {
                    Owe(player, item.Template, n, share / n, need);
                }
                else
                {
                    _data.Items[item.Id.ToString()] = [share, need];
                }
            }

            while (_data.Items.Count > MaxItems)
            {
                _data.Items.Remove(_data.Items.Keys.First());
            }

            Save();
        }

        DebugLog.Write(() => $"Trader resale: {player} paid {total:0} RUB for {added.Count} item(s), trader level needs player level {need}");
    }

    private static void Owe(MongoId player, MongoId tpl, double n, double each, int need)
    {
        var mine = _data.Stacks.TryGetValue(player.ToString(), out var found) ? found : _data.Stacks[player.ToString()] = new();
        var key = tpl.ToString();
        var had = mine.GetValueOrDefault(key) ?? [0, 0, need];
        var owed = had[0] + n;
        mine[key] = [owed, (had[0] * had[1] + n * each) / owed, Math.Min(had.ElementAtOrDefault(2) is > 0 and var h ? h : need, need)];
    }

    // At listing: a stack that holds bought units gets its normal price for the flea's buyers worked out once, from
    // what's still owed, and the owed count goes down by what's listed.
    public static void BeginListing(PmcData pmcData, AddOfferRequestData offerRequest, MongoId player)
    {
        if (!On || offerRequest.Items is not { Count: > 0 } ids || pmcData.Inventory?.Items is not { } inventory)
        {
            return;
        }

        lock (Sync)
        {
            if (!_data.Stacks.TryGetValue(player.ToString(), out var mine) || mine.Count == 0)
            {
                return;
            }

            var changed = false;
            foreach (var id in ids)
            {
                if (inventory.FirstOrDefault(item => item.Id == id) is not { } stack || !Stacks(stack.Template)
                    || !mine.TryGetValue(stack.Template.ToString(), out var owe))
                {
                    continue;
                }

                var held = inventory.Where(item => item.Template == stack.Template).Sum(item => Math.Max(1, item.Upd?.StackObjectsCount ?? 1));
                var owed = Math.Min(owe[0], held);
                var units = Math.Max(1, stack.Upd?.StackObjectsCount ?? 1);
                var part = Math.Min(owed, units);
                if (part <= 0)
                {
                    mine.Remove(stack.Template.ToString());
                    changed = true;
                    continue;
                }

                var normal = SaleDelayGate.NormalPrice([stack], raw: true) ?? owe[1];
                var need = owe.ElementAtOrDefault(2) is > 0 and var n ? n : 1;
                _data.Listings[stack.Id.ToString()] = (part * Worth(normal, owe[1], need) + (units - part) * normal) / units;
                owed -= part;
                if (owed <= 0)
                {
                    mine.Remove(stack.Template.ToString());
                }
                else
                {
                    mine[stack.Template.ToString()] = [owed, owe[1], need];
                }

                changed = true;
                DebugLog.Write(() => $"Trader resale: {player} lists {units} x {stack.Template}, {part} bought from a trader");
            }

            while (_data.Listings.Count > MaxItems)
            {
                _data.Listings.Remove(_data.Listings.Keys.First());
            }

            if (changed)
            {
                Save();
            }
        }
    }

    // The normal price for the flea's buyers: value as worked out, unless some of it was bought from a trader.
    public static double Cap(List<Item> listed, double value)
    {
        if (!On || listed.Count == 0)
        {
            return value;
        }

        lock (Sync)
        {
            if (_data.Listings.TryGetValue(listed[0].Id.ToString(), out var stackCap))
            {
                return Math.Min(value, stackCap);
            }

            if (!listed.Any(item => _data.Items.ContainsKey(item.Id.ToString())))
            {
                return value;
            }

            // Each part's share of the value by handbook price; bought parts at what they're worth to buyers.
            var books = listed.Sum(item => Book(item.Template));
            var worth = listed.Sum(item =>
            {
                var part = value * Book(item.Template) / books;
                return _data.Items.TryGetValue(item.Id.ToString(), out var paid) && paid.Length > 0
                    ? Worth(part, paid[0], paid.ElementAtOrDefault(1))
                    : part;
            });
            return Math.Min(value, worth);
        }
    }

    private static void Save() => DataFiles.Write(FileName, _data);
}

public class TraderResalePurchasePatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(TradeHelper).GetMethod(nameof(TradeHelper.BuyItem), BindingFlags.Instance | BindingFlags.Public)!;

    [PatchPrefix]
    public static void Prefix(PmcData pmcData, ProcessBuyTradeRequestData buyRequestData, ItemEventRouterResponse output) =>
        TraderResale.BeforePurchase(pmcData, buyRequestData, output);

    [PatchPostfix]
    public static void Postfix(PmcData pmcData, MongoId sessionId, ItemEventRouterResponse output) =>
        TraderResale.AfterPurchase(pmcData, sessionId, output);
}

public class TraderResaleListingPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(RagfairController).GetMethod(nameof(RagfairController.AddPlayerOffer), BindingFlags.Instance | BindingFlags.Public)!;

    [PatchPrefix]
    [HarmonyLib.HarmonyPriority(HarmonyLib.Priority.First)]
    public static void Prefix(PmcData pmcData, AddOfferRequestData offerRequest, MongoId sessionID) =>
        TraderResale.BeginListing(pmcData, offerRequest, sessionID);
}
