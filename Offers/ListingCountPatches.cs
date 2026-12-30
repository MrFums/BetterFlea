using System.Collections.Concurrent;
using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Generators.Ragfair;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Utils;
using BetterFlea.Flea;

namespace BetterFlea.Offers;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class ListingCountPatchesLoad(
    ConfigManager configManager,
    ItemHelper itemHelper,
    SPTarkov.Server.Core.Models.Spt.Config.RagfairConfig ragfairConfig) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        ListingCountGate.Bind(configManager, itemHelper);
        ListingCountGate.BindRagfairConfig(ragfairConfig);
        ItemPatterns.Enabled = () => configManager.Mod.GeneratedOffers.Listings.ItemPatterns;
        new TrackAssortItemPatch().Enable();
        new ListingCountPatch().Enable();
        new AddOfferCapPatch().Enable();
        return Task.CompletedTask;
    }
}

// SPT only passes the parent when picking a count, which can't tell marked keys apart. Each assort entry
// runs on its own task, so remember the item per thread.
internal static class ListingCountGate
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static readonly ConcurrentDictionary<MongoId, double> MultiplierCache = new();

    public static void ForgetCaches()
    {
        MultiplierCache.Clear();
        GroupMultiplierCache.Clear();
        MinimumCache.Clear();
        NoneThisTime.Clear();
    }

    // Live, about a third of the items that can go on the flea had no offer at all (most of them gun parts). Each such
    // item mostly has none here too, rolled again each time the flea is made, so which ones turn up changes. A minimum
    // over 1 (minimumOffers) still wins.
    private const double NoneLiveChance = 0.75;

    private static readonly ConcurrentDictionary<MongoId, bool> NoneThisTime = new();

    private static bool NoOffers(MongoId tpl) =>
        ItemPatterns.For(tpl)?.NoneLive is > 0 && MinimumCache.GetOrAdd(tpl, MinimumFor) <= 1
        && NoneThisTime.GetOrAdd(tpl, _ => Random.Shared.NextDouble() < NoneLiveChance);

    [ThreadStatic]
    private static MongoId? _currentTpl;

    // Asked twice: how many to make, and the cap inside AddOffer.
    [ThreadStatic]
    private static bool _inAddOffer;

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper)
    {
        _config = configManager;
        _itemHelper = itemHelper;
    }

    private static SPTarkov.Server.Core.Models.Spt.Config.RagfairConfig? _ragfairConfig;

    public static void BindRagfairConfig(SPTarkov.Server.Core.Models.Spt.Config.RagfairConfig ragfairConfig) => _ragfairConfig = ragfairConfig;

    // SPT rolls an item's count anew each time it asks (7 to 30 for most items), and asks again for the cap in AddOffer.
    // An item with a live pattern already says how listed it is, so it takes the middle of SPT's range every time: a
    // popular gun no longer swings from 55 offers one restart to 144 the next, or gets cut by a lower second roll.
    private static int? SteadyCount(MongoId tpl)
    {
        if (ItemPatterns.For(tpl)?.Popularity is null || _ragfairConfig?.Dynamic.OfferItemCount is not { } counts
            || _itemHelper!.GetItem(tpl).Value?.Parent is not { } parent)
        {
            return null;
        }

        if (!counts.TryGetValue(parent.ToString(), out var range) && !counts.TryGetValue("default", out range))
        {
            return null;
        }

        return range is null ? null : (int)Math.Round((range.Min + range.Max) / 2.0);
    }

    public static void Enter(MongoId? tpl) => _currentTpl = tpl;

    public static void Exit() => _currentTpl = null;

    // Lost guns go on whatever the cap says.
    [ThreadStatic]
    public static bool NoCap;

    public static void EnterAddOffer() => _inAddOffer = true;

    public static void ExitAddOffer() => _inAddOffer = false;

    public static int Scale(int count)
    {
        if (NoCap && _inAddOffer)
        {
            return int.MaxValue;
        }

        if (_currentTpl is not { } tpl || count <= 0)
        {
            return count;
        }

        // Money only uses currencyMultiplier, and only with offer counts on.
        if (_itemHelper!.IsOfBaseclass(tpl, BaseClasses.MONEY))
        {
            if (!_config!.Mod.GeneratedOffers.Listings.Enabled)
            {
                return count;
            }

            var currency = MultiplierCache.GetOrAdd(tpl, MultiplierFor);
            return currency == 1.0 ? count : (int)Math.Round(count * currency);
        }

        if (NoOffers(tpl))
        {
            return 0;
        }

        if (SteadyCount(tpl) is { } steady)
        {
            count = steady;
        }

        var full = OnDemandOffers.FullCount(tpl, FullCount(tpl, count));
        return _inAddOffer ? full : OnDemandOffers.CountToMake(tpl, full);
    }

    private static int FullCount(MongoId tpl, int count)
    {
        if (!_config!.Mod.GeneratedOffers.Listings.Enabled)
        {
            return count;
        }

        // Group multiplier goes on last so 3.0 really means three times as many.
        var multiplier = MultiplierCache.GetOrAdd(tpl, MultiplierFor) * Popularity(tpl);
        var scaled = multiplier == 1.0 ? count : (int)Math.Round(count * multiplier);
        var group = GroupMultiplierCache.GetOrAdd(tpl, GroupMultiplierFor);
        var grouped = group is 1.0 or <= 0 ? (int)(scaled * group) : Math.Max(1, (int)Math.Round(scaled * group));
        // The minimum goes on after the group multiplier, so it means what it says. A group set to 0 still means none.
        var total = group <= 0 ? 0 : AtLeastMinimum(grouped, MinimumCache.GetOrAdd(tpl, MinimumFor));

        // Guns get some near-stock offers on top: the factory gun, cheap.
        if (_itemHelper!.IsOfBaseclass(tpl, BaseClasses.WEAPON) && total > 0)
        {
            var presets = _config.Mod.GeneratedOffers.Presets;
            var low = Math.Max(0, presets.NearStockMin);
            var extra = NearStockExtra.GetOrAdd(tpl, _ => Random.Shared.Next(low, Math.Max(low, presets.NearStockMax) + 1));
            total += extra;
            NearStockShares[tpl] = extra / (double)total;
        }

        // Market events (a fuel crisis: fewer fuel offers) and the Wipe Cycle (late-wipe gear scarce early on).
        var news = BetterFlea.Prices.MarketEvents.OffersFactor(tpl) * BetterFlea.Prices.WipeEconomy.OfferShare(tpl);
        if (total > 0 && Math.Abs(news - 1) > 0.01)
        {
            total = Math.Max(1, (int)Math.Round(total * news));
        }

        return total;
    }

    // Some items have piles of offers and others one or two, and it's the same items every time. Normally spread on a log
    // scale, from the item's id.
    private static double Popularity(MongoId tpl)
    {
        var spread = Math.Clamp(_config!.Mod.GeneratedOffers.Listings.PopularitySpread, 0, 2);
        var known = ItemPatterns.For(tpl)?.Popularity;
        if (spread <= 0 && known is null)
        {
            return 1;
        }

        var hash = 2166136261u;
        foreach (var letter in tpl.ToString())
        {
            hash = (hash ^ letter) * 16777619;
        }

        var roll = new Random((int)hash);
        var normal = Math.Sqrt(-2 * Math.Log(1 - roll.NextDouble())) * Math.Cos(2 * Math.PI * roll.NextDouble());
        // An item the live flea showed: about as listed as there, give or take a little.
        return known is { } p
            ? Math.Clamp(p, 0.05, 16) * Math.Exp(0.2 * Math.Clamp(normal, -2, 2))
            : Math.Exp(spread * Math.Clamp(normal, -2.5, 2.5));
    }

    private static readonly ConcurrentDictionary<MongoId, int> NearStockExtra = new();
    private static readonly ConcurrentDictionary<MongoId, double> NearStockShares = new();

    // Share of a gun's offers that are near-stock.
    public static double NearStockShare(MongoId tpl) => NearStockShares.GetValueOrDefault(tpl);

    private static readonly ConcurrentDictionary<MongoId, double> GroupMultiplierCache = new();

    private static double GroupMultiplierFor(MongoId tpl)
    {
        var listings = _config!.Mod.GeneratedOffers.Listings;
        var item = _itemHelper!.GetItem(tpl).Value;
        return listings.CategoryMultipliers.Count > 0 && item is not null
            && FleaCategories.Find(item, _itemHelper) is { } category
            && listings.CategoryMultipliers.TryGetValue(category.Name, out var groupMultiplier)
            ? Math.Clamp(groupMultiplier, 0, MaxMultiplier)
            : 1.0;
    }

    // Land a bit above the minimum so everything below it doesn't sit on the same number.
    private static int AtLeastMinimum(int scaled, int minimum) =>
        scaled >= minimum ? scaled : minimum + Random.Shared.Next((int)Math.Round(minimum * MinimumSpread) + 1);

    private const double MinimumSpread = 0.5;

    private static readonly ConcurrentDictionary<MongoId, int> MinimumCache = new();

    private static int MinimumFor(MongoId tpl)
    {
        var listings = _config!.Mod.GeneratedOffers.Listings;
        var minimums = listings.MinimumOffers;
        var everything = minimums.TryGetValue("all", out var all) ? all : 0;

        var item = _itemHelper!.GetItem(tpl).Value;
        if (item is null || FleaCategories.Find(item, _itemHelper) is not { } category)
        {
            return everything;
        }

        // A superrare item is rare on the flea too, so its own minimum replaces the others.
        if (item.Properties?.RarityPvE == "Superrare"
            && (listings.SuperrareMinimumOffers.TryGetValue(category.Name, out var superrare)
                || listings.SuperrareMinimumOffers.TryGetValue("all", out superrare)))
        {
            return superrare;
        }

        var forCategory = minimums.TryGetValue(category.Name, out var minimum) ? minimum : 0;
        return Math.Max(everything, forCategory);
    }

    private static double MultiplierFor(MongoId tpl)
    {
        var listings = _config!.Mod.GeneratedOffers.Listings;
        var item = _itemHelper!.GetItem(tpl).Value;
        if (_itemHelper.IsOfBaseclass(tpl, BaseClasses.MONEY))
        {
            return Math.Clamp(listings.CurrencyMultiplier, 0, MaxMultiplier);
        }

        var multiplier = listings.Multiplier;
        // An item the live flea showed already has its own popularity, rarity and all.
        if (item?.Properties?.RarityPvE is { } rarity && ItemPatterns.For(tpl)?.Popularity is null
            && listings.RarityMultipliers.TryGetValue(rarity, out var rarityMultiplier))
        {
            multiplier *= rarityMultiplier;
        }

        return Math.Min(multiplier, MaxMultiplier);
    }

    private const double MaxMultiplier = 10.0;
}

public class TrackAssortItemPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairOfferGenerator).GetMethod(
            "CreateOffersFromAssort",
            BindingFlags.Instance | BindingFlags.NonPublic)!;
    }

    [PatchPrefix]
    public static bool Prefix(List<Item> assortItemWithChildren, bool isExpiredOffer)
    {
        var tpl = assortItemWithChildren.FirstOrDefault()?.Template;
        ListingCountGate.Enter(tpl);

        return !isExpiredOffer || tpl is not { } template || OnDemandOffers.ShouldReplaceExpired(template);
    }

    // Only entries that were actually listed, not ones a prefix skipped.
    [PatchPostfix]
    public static void Postfix(List<Item> assortItemWithChildren, bool isExpiredOffer, bool __runOriginal)
    {
        if (__runOriginal && !isExpiredOffer && assortItemWithChildren.FirstOrDefault()?.Template is { } tpl)
        {
            OnDemandOffers.Remember(tpl, assortItemWithChildren);
        }

        ListingCountGate.Exit();
    }
}

public class AddOfferCapPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairOfferHolder).GetMethod(nameof(RagfairOfferHolder.AddOffer), BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static void Prefix()
    {
        ListingCountGate.EnterAddOffer();
    }

    [PatchPostfix]
    public static void Postfix()
    {
        ListingCountGate.ExitAddOffer();
    }
}

public class ListingCountPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairServerHelper).GetMethod(
            nameof(RagfairServerHelper.GetOfferCountByBaseType),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPostfix]
    public static void Postfix(ref int __result)
    {
        __result = ListingCountGate.Scale(__result);
    }
}
