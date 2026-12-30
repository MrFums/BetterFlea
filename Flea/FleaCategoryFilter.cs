using BetterFlea.Offers;
using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Helpers.Ragfair;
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
    ItemHelper itemHelper)
{
    public void Apply()
    {
        var config = configManager.Mod.Flea;
        var items = templates.Items;
        HandbookTree.Bind(templates);
#if SPT5
        // SPT 5.0 bans every loose round by type (customItemCategoryList), and that list beats any allow. The live flea
        // sells them, and the game marks the few it bans on the item itself, like everything else.
        ragfairConfig.Dynamic.Blacklist.CustomItemCategoryList.Remove(BaseClasses.AMMO);
#endif
        RememberFleaBanned(items);
        var allowed = ToMongoIdSet(config.AllowedItems, "allowedItems");
        var banned = ToMongoIdSet(config.BannedItems, "bannedItems");
        _overrides = ItemOverrides(config);
        // Only when a mod setting names a mod: finding which mod added an item reads every mod's files, which can take
        // a while with a lot of mods. The base game's list needs no lookup, and nor do single items (their id decides).
        _lookUpMods = NamesAMod(config.BannedModItems.Keys) || NamesAMod(config.AllowedModItems.Keys);

        ragfairConfig.Dynamic.Blacklist.EnableBsgList = config.EnableBsgBlacklist;
        ApplyLive();

        var bannedPerCategory = new Dictionary<string, int>();
        var forced = 0;
        var blocked = 0;
        var lifted = 0;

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
                if (itemHelper.IsOfBaseclass(entry.Id, BaseClasses.MOB_CONTAINER))
                {
                    AllowedContainers.Add(entry.Id);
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

        if (AllowedContainers.Count > 0 && !_containerPatchOn)
        {
            _itemHelper = itemHelper;
            _ragfairConfig = ragfairConfig;
            new AllowedContainerPatch().Enable();
            _containerPatchOn = true;
        }

        // An item allowed on its own in the tree counts as allowed by id here too.
        var unlisted = KeepUnreleasedOff(items, allowed.Concat(_overrides.Where(entry => entry.Value).Select(entry => entry.Key)).ToHashSet());

        var missing = allowed.Concat(banned).Concat(_overrides.Keys)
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
            $"(bsgBlacklist={config.EnableBsgBlacklist}, {lifted} of the game's bans lifted, {unlisted} dev and test items kept off)" + (blocked > 0 ? $" - {breakdown}" : string.Empty));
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

        // Taken off SPT's own offers too: unlike the ones above, SPT doesn't know these shouldn't be sold.
        foreach (var tpl in FlareRounds)
        {
            if (!allowed.Contains(tpl) && items.TryGetValue(tpl, out var item) && item.Properties is { CanSellOnRagfair: true } props)
            {
                props.CanSellOnRagfair = false;
                ragfairConfig.Dynamic.Blacklist.Custom.Add(tpl);
                count++;
            }
        }

        return count;
    }

    // The round inside a signal flare, which is no use on its own. SPT's item blacklist has the green, red, white and
    // yellow ones and misses these.
    private static readonly MongoId[] FlareRounds =
    [
        new("66d97834d2985e11480d5c1e"), // blue
        new("66d9f3047b82b9a9aa055d81"), // special yellow
        new("675ea4891b2579e8fe0250aa") // New Year
    ];

    // Turning off BSG's bans is for what the real flea bans (the Blackjack 50, M995), not for what can't be sold at all:
    // money, dogtags (only kills supply the dogtag barters), secure containers and armbands, or anything the real
    // game can't trade anywhere (no price in the index: the developer's balaclava, prestige and Arena rewards).
    private static readonly MongoId[] NeverSoldKinds =
    [
        BaseClasses.MONEY,
        BaseClasses.MOB_CONTAINER,
        new("5b3f15d486f77432d0509248") // armbands
    ];

    // SPT never makes flea offers of secure containers, whatever the bans say: its item check puts them with stashes
    // and loot boxes, which can't be traded (ItemHelper's default invalid base types), so allowing one on its own
    // (allowedItems, or set to allow in the tree) did nothing. One allowed that way gets past that one check
    // (AllowedContainerPatch); everything else SPT checks still applies.
    private static readonly HashSet<MongoId> AllowedContainers = [];
    private static bool _containerPatchOn;
    private static ItemHelper? _itemHelper;
    private static RagfairConfig? _ragfairConfig;
    private static HashSet<MongoId>? _invalidButContainers;

    public static bool IsAllowedContainer(TemplateItem item)
    {
        if (!AllowedContainers.Contains(item.Id) || _itemHelper is null || _ragfairConfig is null)
        {
            return false;
        }

        var blacklist = _ragfairConfig.Dynamic.Blacklist;
        if ((blacklist.EnableBsgList && item.Properties?.CanSellOnRagfair != true) || blacklist.Custom.Contains(item.Id)
            || (blacklist.EnableCustomItemCategoryList && blacklist.CustomItemCategoryList.Contains(item.Parent)))
        {
            return false;
        }

        _invalidButContainers ??= InvalidBaseTypesButContainers();
        return _itemHelper.IsValidItem(item, _invalidButContainers);
    }

    private static HashSet<MongoId> InvalidBaseTypesButContainers()
    {
        var sptTypes = typeof(ItemHelper).GetField("_defaultInvalidBaseTypes", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null)
            as IEnumerable<MongoId>;
        var types = sptTypes?.ToHashSet()
            ?? [BaseClasses.LOOT_CONTAINER, BaseClasses.STASH, BaseClasses.SORTING_TABLE, BaseClasses.INVENTORY, BaseClasses.STATIONARY_CONTAINER, BaseClasses.POCKETS];
        types.Remove(BaseClasses.MOB_CONTAINER);
        return types;
    }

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

        // SPT fails with nothing to pick from.
        if (roubles + dollars + euros <= 0)
        {
            roubles = 100;
        }

        ragfairConfig.Dynamic.OfferCurrencyChangePercent = new Dictionary<MongoId, double>
        {
            [new MongoId("5449016a4bdc2d6f028b456f")] = roubles,
            [new MongoId("5696686a4bdc2da3298b456a")] = dollars,
            [new MongoId("569668774bdc2da2298b4568")] = euros
        };
    }

    // true = allow, false = ban, null = leave. A tpl beats a category; allowed beats banned. A category is a handbook
    // one (what the settings page offers) or an item type. An item set on its own in the tree (modItemOverrides) is a
    // tpl too: it beats every category and whole-list setting.
    private bool? Decide(TemplateItem item, HashSet<MongoId> allowed, HashSet<MongoId> banned, out string reason)
    {
        var tpl = item.Id;
        reason = "bannedItems";
        bool? single = _overrides.TryGetValue(tpl, out var allowSingle) ? allowSingle : null;

        if (allowed.Contains(tpl) || single == true) return true;
        if (banned.Contains(tpl)) return false;
        if (single == false)
        {
            reason = "modItemOverrides";
            return false;
        }

        if (allowed.Count > 0 && (HandbookTree.InAny(tpl, allowed) || itemHelper.IsOfBaseclasses(tpl, allowed))) return true;
        if (banned.Count > 0 && (HandbookTree.InAny(tpl, banned) || itemHelper.IsOfBaseclasses(tpl, banned))) return false;

        var category = FleaCategories.Find(item, itemHelper);
        var flea = configManager.Mod.Flea;
        // Whether an item is a mod's at all is known without reading the mods' files; which mod, only when needed.
        var modded = ModItems.IsModded(tpl);
        var mod = modded && _lookUpMods ? ModItems.ModOf(tpl) : null;
        // The list the item is in on the Bans tab: its mod's, or the base game's. A mod item the scan can't place is in
        // neither, never the base game's.
        var list = modded ? mod : Vanilla;

        // A mod's own flea ban, lifted (or the game's, for the base game). Allowed beats banned, as above. As with
        // BSG's bans turned off, the base game's whole list or a category never lets on quest items or what nobody can
        // sell anywhere (money, dogtags, secure containers...): only an item allowed on its own does.
        if (list is not null && WasFleaBanned(tpl) && ModListHas(flea.AllowedModItems, list, category?.Name)
            && (modded || (item.Properties?.QuestItem != true && !NeverSold(tpl))))
        {
            return true;
        }

        // Turning off BSG's bans lifts the game's own, not a mod's: SPT's switch covers both, so a mod's stays here.
        // WTT ContentBackport's items are the game's, with the game's bans (the price index knows which they are).
        if (modded && !flea.EnableBsgBlacklist && WasFleaBanned(tpl) && !BetterFlea.Prices.LivePrices.IsBackport(tpl)
            && mod?.Contains("ContentBackport", StringComparison.OrdinalIgnoreCase) != true)
        {
            reason = "mod " + (mod ?? "items") + " (their own ban)";
            return false;
        }

        if (list is not null && ModListHas(flea.BannedModItems, list, category?.Name))
        {
            reason = modded ? "mod " + mod : "base game";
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

    public static bool WasFleaBanned(MongoId tpl) => _fleaBanned?.Contains(tpl) == true;

    // The base game's list on the Bans tab, in bannedModItems, allowedModItems and modItemOverrides.
    public const string Vanilla = "Vanilla";

    // modItemOverrides by item id: true = allow, false = ban. Taken at startup, with the other bans.
    private Dictionary<MongoId, bool> _overrides = new();
    private bool _lookUpMods;

    private static bool NamesAMod(IEnumerable<string> lists) =>
        lists.Any(list => !list.Equals(Vanilla, StringComparison.OrdinalIgnoreCase));

    private Dictionary<MongoId, bool> ItemOverrides(FleaConfig config)
    {
        var result = new Dictionary<MongoId, bool>();
        foreach (var (list, byId) in config.ModItemOverrides)
        {
            foreach (var (id, action) in byId ?? new Dictionary<string, string>())
            {
                bool? allow = action?.Trim().ToLowerInvariant() switch { "allow" => true, "ban" => false, _ => null };
                if (allow is null || !MongoId.IsValidMongoId(id))
                {
                    logger.Warning($"[BetterFlea] Ignoring modItemOverrides entry under '{list}': '{id}': '{action}' (needs an item id and \"ban\" or \"allow\").");
                    continue;
                }

                // The same item under two lists: allowed beats banned, as everywhere else.
                var tpl = new MongoId(id);
                result[tpl] = allow.Value || result.GetValueOrDefault(tpl);
            }
        }

        return result;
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

public class AllowedContainerPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(RagfairServerHelper).GetMethod(nameof(RagfairServerHelper.IsItemValidRagfairItem), BindingFlags.Instance | BindingFlags.Public)!;

    [PatchPostfix]
    public static void Postfix(KeyValuePair<bool, TemplateItem?> itemDetails, ref bool __result)
    {
        if (!__result && itemDetails is { Key: true, Value: { } item } && FleaCategoryFilter.IsAllowedContainer(item))
        {
            __result = true;
        }
    }
}
