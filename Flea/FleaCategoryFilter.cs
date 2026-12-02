using BetterFlea.Offers;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Flea;

// Bans go on the ragfair blacklist, not ItemConfig.Blacklist (that would change bot loot too).
[Injectable(InjectionType.Singleton)]
public class FleaCategoryFilter(
    ISptLogger<FleaCategoryFilter> logger,
    ConfigManager configManager,
    TemplateTable templates,
    RagfairConfig ragfairConfig,
    ItemConfig itemConfig,
    ItemHelper itemHelper,
    Offers.TraderCurrencyMix traderCurrency)
{
    public void Apply()
    {
        var config = configManager.Mod.Flea;
        var items = templates.Items;
        HandbookTree.Bind(templates);
        RememberFleaBanned(items);
        var allowed = ToMongoIdSet(config.AllowedItems, "allowedItems");
        var banned = ToMongoIdSet(config.BannedItems, "bannedItems");

        ragfairConfig.Dynamic.Blacklist.EnableBsgList = config.EnableBsgBlacklist;
        ApplyLive();

        var bannedPerCategory = new Dictionary<string, int>();
        var forced = 0;
        var blocked = 0;
        var lifted = 0;
        var forceAllowed = new HashSet<MongoId>();

        foreach (var entry in templates.Handbook.Items)
        {
            if (!items.TryGetValue(entry.Id, out var item) || item.Properties is null)
            {
                continue;
            }

            bool? decision = Decide(item, allowed, banned, out var reason);

            // With BSG's bans off, SPT only stops keeping the game's banned items off its own offers: the item still
            // says it can't go on the flea, so the game wouldn't let a player list one and showed it as banned. A
            // mod's own ban was decided above (Decide). Quest items, and what nobody can sell anywhere, stay off.
            if (decision is null && !config.EnableBsgBlacklist && item.Properties.CanSellOnRagfair == false && item.Properties.QuestItem != true
                && !NeverSold(item.Id))
            {
                item.Properties.CanSellOnRagfair = true;
                LiftInserts(item, items);
                if (WasFleaBanned(entry.Id))
                {
                    forceAllowed.Add(entry.Id);
                }

                lifted++;
                continue;
            }

            if (decision is null)
            {
                continue;
            }

            if (decision.Value)
            {
                item.Properties.CanSellOnRagfair = true;
                LiftInserts(item, items);
                ragfairConfig.Dynamic.Blacklist.Custom.Remove(entry.Id);
                if (WasFleaBanned(entry.Id))
                {
                    forceAllowed.Add(entry.Id);
                }

                forced++;
            }
            else
            {
                ragfairConfig.Dynamic.Blacklist.Custom.Add(entry.Id);
                bannedPerCategory[reason] = bannedPerCategory.GetValueOrDefault(reason) + 1;
                blocked++;
            }
        }

        var explicitAllows = ExplicitAllows(config);
        var unlisted = KeepUnreleasedOff(items, allowed.Concat(explicitAllows).ToHashSet());
        ForceAllowed = forceAllowed;
        SoftAllowAishi(explicitAllows);
        var liftedBlacklist = LiftItemFilter(explicitAllows);
        Prices.LivePrices.ApplyForceAllowMarkup();

        var missing = allowed.Concat(banned)
            .Where(id => !items.ContainsKey(id) && !HandbookTree.IsCategory(id))
            .Select(id => id.ToString())
            .Distinct()
            .ToList();

        if (missing.Count > 0)
        {
            logger.Warning($"[BetterFlea] {missing.Count} ID(s) not found in item DB: {string.Join(", ", missing)}");
        }

        var breakdown = string.Join(", ", bannedPerCategory.OrderBy(x => x.Key).Select(x => $"{x.Key} {x.Value}"));
        DebugLog.Summary(() =>
            $"Flea filter applied: {blocked} banned, {forced} forced allowed " +
            $"(bsgBlacklist={config.EnableBsgBlacklist}, {lifted} of the game's bans lifted, {unlisted} dev and test items kept off" +
            (liftedBlacklist.Count > 0 ? $", item-filter lifts: {string.Join(", ", liftedBlacklist)}" : "") +
            ")" + (blocked > 0 ? $" - {breakdown}" : string.Empty));
    }

    // SPT keeps some items out of the game altogether (its item blacklist: the developer's balaclava, test items,
    // shrapnel, parts the game doesn't have yet), but their data still lets a player list one. Those the real game
    // doesn't trade (no price in the index) can't be, unless allowed by id. Whatever BSG's bans are set to. Base-game
    // items only: mods put their own items on it to keep them out of bots' loot.
    private int KeepUnreleasedOff(Dictionary<MongoId, TemplateItem> items, HashSet<MongoId> allowed)
    {
        var count = 0;
        foreach (var tpl in itemConfig.Blacklist)
        {
            if (!allowed.Contains(tpl) && !ModItems.IsModded(tpl) && items.TryGetValue(tpl, out var item) && item.Properties is { CanSellOnRagfair: true } props
                && !BetterFlea.Prices.LivePrices.IndexPrices(tpl))
            {
                props.CanSellOnRagfair = false;
                count++;
            }
        }

        return count;
    }

    // Turning off BSG's bans is for what the real flea bans (the Blackjack 50, M995), not for what can't be sold at all:
    // money, dogtags (only kills supply the dogtag barters), secure containers and armbands, or anything the real
    // game can't trade anywhere (no price in the index: the developer's balaclava, prestige and Arena rewards).
    private static readonly MongoId[] NeverSoldKinds =
    [
        BaseClasses.MONEY,
        BaseClasses.MOB_CONTAINER,
        new("5b3f15d486f77432d0509248") // armbands
    ];

    private bool NeverSold(MongoId tpl) =>
        itemHelper.IsOfBaseclasses(tpl, NeverSoldKinds) || itemHelper.IsDogtag(tpl) || !BetterFlea.Prices.LivePrices.IndexPrices(tpl);

    // A helmet or armour can't be listed while any of its built-in inserts is banned, and the inserts aren't in the
    // handbook, so the loop above never reaches them (the Champion's helmet's top plate).
    private void LiftInserts(TemplateItem item, Dictionary<MongoId, TemplateItem> items)
    {
        foreach (var tpl in item.Properties?.Slots?.SelectMany(slot => slot.Properties?.Filters ?? [])
                     .SelectMany(filter => filter.Filter ?? []) ?? [])
        {
            if (items.TryGetValue(tpl, out var part) && part.Properties is { CanSellOnRagfair: false } props
                && itemHelper.IsOfBaseclass(tpl, BaseClasses.BUILT_IN_INSERTS))
            {
                props.CanSellOnRagfair = true;
            }
        }
    }

    // The parts that can change while the server runs. Bans are only applied at startup.
    public void ApplyLive()
    {
        ApplyOfferCurrency();
        ApplyOfferExpiry();
        ApplySpread();
        ApplyPacks();
        ragfairConfig.Dynamic.ShowDefaultPresetsOnly = !configManager.Mod.GeneratedOffers.Presets.ShowCustomBuilds;
    }

    private void ApplyOfferExpiry()
    {
        var expiry = configManager.Mod.GeneratedOffers.OfferExpiry;
        var min = Math.Max(1, expiry.MinMinutes);
        var max = Math.Max(min, expiry.MaxMinutes);
        ragfairConfig.Dynamic.EndTimeSeconds = new MinMax<int>(min * 60, max * 60);
    }

    private MinMax<double>? _sptSpread;

    // How far an ordinary offer strays from normal. Before ApplyPacks: packs are priced from the same range.
    private void ApplySpread()
    {
        var spread = configManager.Mod.Prices.Spread;
        var ranges = ragfairConfig.Dynamic.PriceRanges;
        _sptSpread ??= ranges.Default;
        if (!spread.Enabled)
        {
            ranges.Default = _sptSpread;
            return;
        }

        var low = 1 + Math.Clamp(spread.MinPercent, -50, 0) / 100;
        var high = Math.Max(low, 1 + Math.Clamp(spread.MaxPercent, 0, 100) / 100);
        ranges.Default = new MinMax<double>(low, high);
    }

    // SPT's own pack settings, put back when ours are switched off.
    private (double Chance, int Min, int Max, MinMax<double> Prices)? _sptPacks;

    // SPT's pack offers (several items you have to buy together).
    private void ApplyPacks()
    {
        var packs = configManager.Mod.GeneratedOffers.Packs;
        var pack = ragfairConfig.Dynamic.Pack;
        var ranges = ragfairConfig.Dynamic.PriceRanges;
        _sptPacks ??= (pack.ChancePercent, pack.ItemCountMin, pack.ItemCountMax, ranges.Pack);

        if (!packs.Enabled)
        {
            (pack.ChancePercent, pack.ItemCountMin, pack.ItemCountMax, ranges.Pack) = _sptPacks.Value;
            return;
        }

        pack.ChancePercent = Math.Clamp(packs.ChancePercent, 0, 100);
        pack.ItemCountMin = Math.Max(2, packs.Min);
        pack.ItemCountMax = Math.Max(pack.ItemCountMin, packs.Max);

        // SPT discounts packs (0.75-0.96 of normal). Ours are priced from the normal range instead, then made a
        // scam or a fair bundle (SellerPricing).
        ranges.Pack = ranges.Default;
    }

    private void ApplyOfferCurrency()
    {
        var weights = configManager.Mod.GeneratedOffers.OfferCurrency;
        var roubles = Math.Max(0, weights.Roubles);
        var dollars = Math.Max(0, weights.Dollars);
        var euros = Math.Max(0, weights.Euros);
        var gp = Math.Max(0, weights.Gp);

        // Nothing left to pay with: dollars, so turning roubles off is not undone.
        if (roubles + dollars + euros + gp <= 0)
        {
            dollars = 100;
        }

        var mix = new Dictionary<MongoId, double>();
        if (roubles > 0) mix[Money.ROUBLES] = roubles;
        if (dollars > 0) mix[Money.DOLLARS] = dollars;
        if (euros > 0) mix[Money.EUROS] = euros;
        if (gp > 0) mix[Money.GP] = gp;
        ragfairConfig.Dynamic.OfferCurrencyChangePercent = mix;
        traderCurrency.Apply();
    }

    // true = allow, false = ban, null = leave. A tpl beats a category; allowed beats banned. A category is a handbook
    // one (what the settings page offers) or an item type.
    private bool? Decide(TemplateItem item, HashSet<MongoId> allowed, HashSet<MongoId> banned, out string reason)
    {
        var tpl = item.Id;
        reason = "bannedItems";

        if (allowed.Contains(tpl)) return true;
        if (banned.Contains(tpl)) return false;

        var category = FleaCategories.Find(item, itemHelper);
        var flea = configManager.Mod.Flea;
        var moddedEarly = ModItems.IsModded(tpl);
        var modKey = moddedEarly ? ModItems.ModOf(tpl) ?? Vanilla : Vanilla;
        if (ItemOverride(flea, modKey, tpl) is { } itemOverride)
        {
            reason = "mod item " + modKey;
            return itemOverride;
        }

        if (allowed.Count > 0 && (HandbookTree.InAny(tpl, allowed) || itemHelper.IsOfBaseclasses(tpl, allowed))) return true;
        if (banned.Count > 0 && (HandbookTree.InAny(tpl, banned) || itemHelper.IsOfBaseclasses(tpl, banned))) return false;

        // A mod's own flea ban, lifted. Allowed beats banned, as above. Vanilla is the base game.
        if (WasFleaBanned(tpl) && ModListHas(flea.AllowedModItems, modKey, category?.Name))
        {
            return true;
        }

        // Turning off BSG's bans lifts the game's own, not a mod's: SPT's switch covers both, so a mod's stays here.
        // WTT ContentBackport's items are the game's, with the game's bans (the price index knows which they are).
        if (moddedEarly && !flea.EnableBsgBlacklist && WasFleaBanned(tpl) && !BetterFlea.Prices.LivePrices.IsBackport(tpl)
            && modKey.Contains("ContentBackport", StringComparison.OrdinalIgnoreCase) != true)
        {
            reason = "mod " + modKey + " (their own ban)";
            return false;
        }

        if (ModListHas(flea.BannedModItems, modKey, category?.Name))
        {
            reason = "mod " + modKey;
            return false;
        }
        if (category is not null && category.IsBanned(configManager.Mod.Flea.BannedCategories))
        {
            reason = category.Name;
            return false;
        }

        return null;
    }

    // What the game data and other mods ban from the flea, as it stood before Better Flea's own bans and allows.
    // Taken once: bans are only applied at startup.
    private static HashSet<MongoId>? _fleaBanned;

    public const string Vanilla = "Vanilla";

    // Items this run put back on the flea after they had been banned. The price layer marks those up.
    public static IReadOnlySet<MongoId> ForceAllowed { get; private set; } = new HashSet<MongoId>();

    public static bool WasFleaBanned(MongoId tpl) => _fleaBanned?.Contains(tpl) == true;

    // true = allow, false = ban. Missing or unreadable means no item override.
    private static bool? ItemOverride(FleaConfig flea, string modKey, MongoId tpl)
    {
        if (!TryModMap(flea.ModItemOverrides, modKey, out var items) || !TryItem(items, tpl, out var action))
        {
            return null;
        }

        if (action.Equals("allow", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (action.Equals("ban", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return null;
    }

    private static bool TryModMap(Dictionary<string, Dictionary<string, string>> map, string mod, out Dictionary<string, string> items)
    {
        if (map.TryGetValue(mod, out items!))
        {
            return true;
        }

        var found = map.FirstOrDefault(entry => entry.Key.Equals(mod, StringComparison.OrdinalIgnoreCase));
        items = found.Value!;
        return found.Key is not null;
    }

    private static bool TryItem(Dictionary<string, string> items, MongoId tpl, out string action)
    {
        if (items.TryGetValue(tpl.ToString(), out action!))
        {
            return true;
        }

        var found = items.FirstOrDefault(entry => entry.Key.Equals(tpl.ToString(), StringComparison.OrdinalIgnoreCase));
        action = found.Value!;
        return found.Key is not null;
    }

    private HashSet<MongoId> ExplicitAllows(FleaConfig config)
    {
        var set = ToMongoIdSet(config.AllowedItems, "allowedItems");
        foreach (var items in config.ModItemOverrides.Values)
        {
            foreach (var (id, action) in items)
            {
                if (action.Equals("allow", StringComparison.OrdinalIgnoreCase) && MongoId.IsValidMongoId(id))
                {
                    set.Add(new MongoId(id));
                }
            }
        }

        return set;
    }

    // ISB Aishi's flea gate reads AishiItemEconomy.FleaItems. Adding an allowed id there stops that gate winning.
    private void SoftAllowAishi(IReadOnlyCollection<MongoId> allowed)
    {
        if (allowed.Count == 0)
        {
            return;
        }

        try
        {
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("Aishi.AishiItemEconomy", throwOnError: false))
                .FirstOrDefault(found => found is not null);
            var field = type?.GetField("FleaItems", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (field?.GetValue(null) is not HashSet<MongoId> fleaItems)
            {
                return;
            }

            var added = 0;
            foreach (var tpl in allowed)
            {
                if (fleaItems.Add(tpl))
                {
                    added++;
                }
            }

            if (added > 0)
            {
                logger.Info($"[BetterFlea] Aishi flea allow list: added {added} item(s).");
            }
        }
        catch (Exception ex)
        {
            logger.Warning($"[BetterFlea] Aishi flea allow list was skipped ({ex.Message}).");
        }
    }

    // An allowed item that another mod still lists as blacklisted cannot be offered. Only those ids are removed.
    // The same list can feed bot loot, so the ids are logged.
    private List<string> LiftItemFilter(IReadOnlyCollection<MongoId> allowed)
    {
        var lifted = new List<string>();
        if (allowed.Count == 0)
        {
            return lifted;
        }

        foreach (var tpl in allowed)
        {
            if (itemConfig.Blacklist.Remove(tpl))
            {
                lifted.Add(tpl.ToString());
            }
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type? type;
            try
            {
                type = assembly.GetType("SPTarkov.Server.Core.Services.ItemFilterService", throwOnError: false);
            }
            catch
            {
                continue;
            }

            if (type is null)
            {
                continue;
            }

            foreach (var field in type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static))
            {
                if (field.FieldType != typeof(HashSet<MongoId>) && !typeof(ISet<MongoId>).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                if (!field.IsStatic)
                {
                    continue;
                }

                if (field.GetValue(null) is not ISet<MongoId> set)
                {
                    continue;
                }

                foreach (var tpl in allowed)
                {
                    if (set.Remove(tpl))
                    {
                        lifted.Add(tpl.ToString());
                    }
                }
            }
        }

        if (lifted.Count > 0)
        {
            logger.Info($"[BetterFlea] Item-filter blacklist lifted for allowed items (these can also appear in bot loot): {string.Join(", ", lifted.Distinct())}");
        }

        return lifted.Distinct().ToList();
    }

    private void RememberFleaBanned(Dictionary<MongoId, TemplateItem> items)
    {
        _fleaBanned ??= items.Where(entry => entry.Value.Properties?.CanSellOnRagfair == false)
            .Select(entry => entry.Key)
            .Concat(ragfairConfig.Dynamic.Blacklist.Custom)
            .ToHashSet();
    }

    private static bool ModListHas(Dictionary<string, List<string>> byMod, string mod, string? category) =>
        byMod.TryGetValue(mod, out var types)
        && types.Any(type => type.Equals("all", StringComparison.OrdinalIgnoreCase)
            || type.Equals(category ?? FleaCategories.Uncategorised, StringComparison.OrdinalIgnoreCase));

    private HashSet<MongoId> ToMongoIdSet(IEnumerable<string> raw, string section)
    {
        var set = new HashSet<MongoId>();
        foreach (var s in raw)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                continue;
            }

            if (!MongoId.IsValidMongoId(s))
            {
                logger.Warning($"[BetterFlea] Ignoring invalid ID in {section}: '{s}'");
                continue;
            }

            set.Add(new MongoId(s));
        }

        return set;
    }
}
