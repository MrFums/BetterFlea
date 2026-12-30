using System.Collections.Concurrent;
using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Generators.Ragfair;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Eft.Trade;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Services.Ragfair;
using SPTarkov.Server.Core.Utils;

namespace BetterFlea.Offers;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class OfferLifecycleLoad(
    ConfigManager configManager,
    ItemHelper itemHelper,
    RagfairPriceService ragfairPriceService,
    RagfairOfferService ragfairOfferService,
    RagfairOfferHolder ragfairOfferHolder,
    TemplateTable templateTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        OfferLifecycle.Bind(configManager, itemHelper, ragfairPriceService, ragfairOfferService, ragfairOfferHolder);
        RegularSellers.Bind(configManager, itemHelper, templateTable);
        new OfferListedTimePatch().Enable();
        return Task.CompletedTask;
    }
}

// Offers last up to 24h, are found partway through, and come off early when bought.
// Good deals are mostly fresh and sell fast; overpriced ones have been sitting there.
internal static class OfferLifecycle
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static RagfairPriceService? _prices;
    private static RagfairOfferService? _offers;
    private static RagfairOfferHolder? _holder;
    private static Timer? _buyers;
    private static int _sold, _dealsSold;

    // Offers other buyers have bought since the server started, for the status page.
    public static int Sold => _sold;
    public static int DealsSold => _dealsSold;

    private const double DealRange = 0.2;

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, RagfairPriceService prices, RagfairOfferService offers, RagfairOfferHolder holder)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _prices = prices;
        _offers = offers;
        _holder = holder;
        var every = BuyerInterval();
        _buyers ??= new Timer(_ => BuyersComeRound(), null, every, every);
    }

    private static TimeSpan BuyerInterval() => TimeSpan.FromMinutes(Math.Max(1, _config!.Mod.GeneratedOffers.SimulatedSales.EveryMinutes));

    public static void SettingsChanged()
    {
        _buyers?.Change(BuyerInterval(), BuyerInterval());
        ForgetSellers();
    }

    // Under 1 = good deal, over 1 = overpriced, against the normal price for its condition.
    public static double DealRatio(RagfairOffer offer)
    {
        if (offer.Items is not { Count: > 0 } items || offer.RequirementsCost is not { } price || price <= 0)
        {
            return 1;
        }

        var gun = BetterFlea.Prices.GunPricing.Applies(items);
        var normal = gun ? BetterFlea.Prices.GunPricing.Value(items)
            : items.Where(item => !_itemHelper!.IsOfBaseclass(item.Template, BaseClasses.BUILT_IN_INSERTS)).Sum(item => BetterFlea.Prices.BookPrice.Of(item.Template));
        var quality = gun ? BetterFlea.Prices.GunPricing.Condition(items)
            : items.Min(UsedListingsGate.PriceQuality);

        // Where the wipe, drift or demand has moved an item's price, that price is normal for buyers too, and so is the
        // market multiplier every offer gets (SellerPricing.ApplyMultiplier). A gun's value has its drift already.
        normal *= BetterFlea.Prices.WipeEconomy.Factor(items[0].Template) * (_config!.Mod.Prices.PriceMultiplier)
            * (gun ? 1 : BetterFlea.Prices.PriceGate.MarketFactor(items[0].Template));
        return normal <= 0 ? 1 : price / (normal * quality);
    }

    // -1 best deal, 0 normal, 1 most overpriced.
    private static double DealLean(RagfairOffer offer) => Math.Clamp((DealRatio(offer) - 1) / DealRange, -1, 1);

    public static void SetListedTime(RagfairOffer offer, bool justListed)
    {
        var expiry = _config!.Mod.GeneratedOffers.OfferExpiry;
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var duration = (long)Duration(offer, expiry);

        // Mostly found soon after listing (live, most show 23h or 11h left, few the red under 10h). Deals fresher
        // still. A few percent over normal is normal (most sellers ask a little over); only well overpriced offers sit
        // there and age, and rare items (superrare, keys) a bit, as fewer buyers come for them.
        var lean = DealLean(offer);
        var roll = Random.Shared.NextDouble();
        var freshness = Math.Max(1, expiry.Freshness);
        var overpriced = Math.Max(0, lean - FairLean) / (1 - FairLean);
        var exponent = lean < 0 ? freshness * (1 + 3 * -lean) : freshness / (1 + 3 * overpriced);
        if (offer.Items?.FirstOrDefault() is { } root && (_itemHelper!.GetItem(root.Template).Value?.Properties?.RarityPvE == "Superrare"
            || root.Upd?.Key is not null))
        {
            exponent /= 2;
        }

        var through = justListed ? 0 : Math.Pow(roll, Math.Max(1, exponent));

        // At least a minute old ("now" shows as not available yet), at least five minutes left.
        var age = (long)Math.Clamp(through * duration, 60 + Random.Shared.Next(240), Math.Max(60, duration - 300));
        offer.StartTime = now - age;
        offer.EndTime = offer.StartTime + duration;
    }

    // 5% over normal (a quarter of DealRange).
    private const double FairLean = 0.25;

    // How many of the cheapest offers of each item turn over at the item's pace.
    private const int TopOffers = 6;

    // Seconds. Live, people list for 12 or 24 hours; a big stack is often up for days. With no listed time between
    // minMinutes and maxMinutes (a style with short offers), any time between them.
    private static double Duration(RagfairOffer offer, OfferExpiryConfig expiry)
    {
        var low = Math.Max(10, expiry.MinMinutes) * 60.0;
        var high = Math.Max(expiry.MaxMinutes * 60.0, low);
        double Between(double from, double to) => from + Random.Shared.NextDouble() * Math.Max(0, to - from);

        var root = offer.Items?.FirstOrDefault();
        var count = root?.Upd?.StackObjectsCount ?? 1;
        var single = root is not null && (_itemHelper!.GetItem(root.Template).Value?.Properties?.StackMaxSize ?? 1) == 1;
        if (single && count >= Math.Max(2, expiry.LongStackMin) && high > 2 * DaySeconds && Random.Shared.NextDouble() < expiry.LongChance)
        {
            return Between(Math.Max(low, 1.5 * DaySeconds), high);
        }

        var hours = expiry.Hours.Where(entry => double.TryParse(entry.Key, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var h) && h > 0 && entry.Value > 0)
            .Select(entry => (Seconds: double.Parse(entry.Key, System.Globalization.CultureInfo.InvariantCulture) * 3600, Weight: entry.Value))
            .Where(entry => entry.Seconds >= low && entry.Seconds <= high)
            .ToList();
        if (hours.Count == 0)
        {
            return Between(low, high);
        }

        // Live, the more is in an offer the longer it's up.
        var fullStack = Math.Max(1, root is null ? 1 : _itemHelper!.GetItem(root.Template).Value?.Properties?.StackMaxSize ?? 1);
        var extra = (Math.Ceiling(Math.Max(1, offer.Quantity) / (double)fullStack) - 1) * Math.Max(0, expiry.HoursPerExtraItem) * 3600;

        var pick = Random.Shared.NextDouble() * hours.Sum(entry => entry.Weight);
        foreach (var (seconds, weight) in hours)
        {
            pick -= weight;
            if (pick < 0)
            {
                return Math.Min(high, seconds + extra);
            }
        }

        return Math.Min(high, hours[^1].Seconds + extra);
    }

    private const double DaySeconds = 86400;

    // A real deal doesn't sit there: someone else buys it within a few minutes of it going up.
    // Guns are listed a little under their value as a rule (Gun prices), so only past the cheapest of that is a deal.
    private static double DealBelow(RagfairOffer offer)
    {
        if (offer.Items is not { Count: > 0 } items || !BetterFlea.Prices.GunPricing.Applies(items))
        {
            return 0.9;
        }

        var guns = _config!.Mod.Prices.Guns;
        return Math.Min(0.9, 1 + Math.Min(guns.OfferMinPercent, guns.StockOfferMinPercent) / 100 - 0.01);
    }

    public static void DealGoesSoon(RagfairOffer offer)
    {
        var settings = _config!.Mod.GeneratedOffers.SimulatedSales;
        if (!settings.Enabled || offer.SellInOnePiece == true || DealRatio(offer) > DealBelow(offer))
        {
            return;
        }

        var low = Math.Max(0.1, settings.DealGoneMinMinutes);
        var wait = TimeSpan.FromMinutes(low + Random.Shared.NextDouble() * Math.Max(0, settings.DealGoneMaxMinutes - low));
        var id = offer.Id;
        var tpl = offer.Items?.FirstOrDefault()?.Template;
        var units = Math.Max(1, offer.Quantity);
        _ = Task.Delay(wait).ContinueWith(_ =>
        {
            try
            {
                if (_offers?.GetOfferByOfferId(id) is null)
                {
                    return;
                }

                if (OnDemandOffers.Enabled)
                {
                    _offers.RemoveOfferById(id);
                }
                else
                {
                    _holder?.FlagOfferAsExpired(id);
                }

                if (tpl is { } sold)
                {
                    BetterFlea.Selling.OrderBook.Gone(sold);
                    BetterFlea.Web.PriceHistory.Sold(sold, units);
                }

                Interlocked.Increment(ref _dealsSold);
            }
            catch (Exception)
            {
            }
        }, TaskScheduler.Default);
    }

    // One seller per name: the same name shows the same rating and badge on every offer. Rolled from the name, so
    // a restart gives them the same again; rolled anew only when the wipe level (which ratings grow with) moves.
    private sealed record Seller(int WipeLevel, double? Rating, MemberCategory Badge);

    private static readonly ConcurrentDictionary<string, Seller> Sellers = new(StringComparer.Ordinal);

    public static void ForgetSellers()
    {
        Sellers.Clear();
        lock (WellRatedNames)
        {
            WellRatedNames.Clear();
            TopRatedNames.Clear();
        }
    }

    private const double WellRatedFrom = 100;
    private const double TopRatedFrom = 500;
    private const double StackRegularShare = 0.15;
    private const double BigStackRegularShare = 0.45;
    private static readonly List<string> WellRatedNames = [];
    private static readonly List<string> TopRatedNames = [];

    // A big stack often goes to one of the top sellers (500+), the people who list by the hundred.
    private static string? WellRated(bool bigStack)
    {
        lock (WellRatedNames)
        {
            var pool = bigStack && TopRatedNames.Count > 0 && Random.Shared.NextDouble() < 0.5 ? TopRatedNames : WellRatedNames;
            return pool.Count == 0 ? null : pool[Random.Shared.Next(pool.Count)];
        }
    }

    public static void SetSeller(RagfairOffer offer, bool keepName = false)
    {
        if (offer.User is not { } user)
        {
            return;
        }

        var wipeLevel = BetterFlea.Prices.WipeEconomy.Level > 0 ? BetterFlea.Prices.WipeEconomy.Level : 15;
        // Live, the bigger the stack, the higher the seller's standing: big stacks come from the people who trade a
        // lot. Some of them go up under one of the well-rated sellers' names.
        var bulkShare = offer.Quantity >= 10 ? BigStackRegularShare : offer.Quantity >= 2 ? StackRegularShare : 0;
        if (!keepName && bulkShare > 0 && Random.Shared.NextDouble() < bulkShare && WellRated(offer.Quantity >= 10) is { } regular
            && !RegularSellers.All.Any(entry => entry.Name == user.Nickname))
        {
            user.Nickname = regular;
        }

        var name = user.Nickname ?? "";
        if (!Sellers.TryGetValue(name, out var seller) || seller.WipeLevel != wipeLevel)
        {
            var roll = new Random(StableHash(name));
            var badge = RollBadge(roll);
            seller = new Seller(wipeLevel, ByBadge(RollRating(roll, wipeLevel, Math.Max(1, offer.Quantity)), badge), badge);
            Sellers[name] = seller;
            if (seller.Rating >= WellRatedFrom)
            {
                lock (WellRatedNames)
                {
                    if (WellRatedNames.Count < 2000)
                    {
                        WellRatedNames.Add(name);
                    }

                    if (seller.Rating >= TopRatedFrom && TopRatedNames.Count < 500)
                    {
                        TopRatedNames.Add(name);
                    }
                }
            }
        }

        if (seller.Rating is { } rating)
        {
            user.Rating = rating;
        }

        // SPT's own flea level gate only hides Default sellers; LevelGatePatch hides badged ones too.
        if (seller.Badge != MemberCategory.Default)
        {
            user.MemberType = seller.Badge;
            user.SelectedMemberCategory = seller.Badge;
        }
    }

    // Never Trader, System, Group or UnitTest: the game treats those offers differently.
    private static readonly MemberCategory[] SpecialBadges = [MemberCategory.Developer, MemberCategory.Sherpa, MemberCategory.Emissary];

    private static MemberCategory RollBadge(Random roll)
    {
        var settings = _config!.Mod.GeneratedOffers.SellerBadges;
        var dice = roll.NextDouble();
        var pick = roll.Next(SpecialBadges.Length);
        if (!settings.Enabled)
        {
            return MemberCategory.Default;
        }

        var special = Math.Clamp(settings.SpecialChance, 0, 1);
        var eod = Math.Clamp(settings.EdgeOfDarknessChance, 0, 1);
        var unheard = Math.Clamp(settings.UnheardChance, 0, 1);
        return dice < special ? SpecialBadges[pick]
            : dice < special + eod ? MemberCategory.UniqueId
            : dice < special + eod + unheard ? MemberCategory.Unheard
            : MemberCategory.Default;
    }

    // Mostly everyday players with low ratings, some regulars up to max. Bulk sellers are mostly regulars.
    // Null leaves SPT's.
    // Live, players who paid for Unheard average a third more standing than the rest, EoD a little more, plain
    // accounts less (median 42, 51 and 25).
    // Kept under max: going above it stays the rare far-above roll.
    private static double? ByBadge(double? rating, MemberCategory badge)
    {
        var max = _config!.Mod.GeneratedOffers.SellerRating.Max;
        if (rating is not { } value || value <= 0 || value > max)
        {
            return rating;
        }

        var factor = badge == MemberCategory.Unheard ? 1.27 : badge == MemberCategory.UniqueId ? 1.1 : 0.85;
        return Math.Round(Math.Min(value * factor, max), 2);
    }

    private static double? RollRating(Random roll, int wipeLevel, int quantity)
    {
        var settings = _config!.Mod.GeneratedOffers.SellerRating;
        if (!settings.Enabled)
        {
            return null;
        }

        // Sellers' ratings grow with the wipe: up to level 15 most are new to the flea, by level 50 few are. Goes by
        // the highest level of the players online (15 when nobody is).
        var t = Math.Clamp((wipeLevel - 15) / 35.0, 0, 1);
        var grown = t * t * (3 - 2 * t);

        // Always the same number of rolls, so a name's place in each range stays put as the wipe goes on.
        var (newRoll, regularRoll, shareRoll) = (roll.NextDouble(), roll.NextDouble(), roll.NextDouble());
        var (topRoll, topShare) = (roll.NextDouble(), roll.NextDouble());
        if (quantity == 1 && newRoll < settings.NewSellerChance * (1 - 0.85 * grown))
        {
            return Math.Round(-2 + shareRoll * (Math.Min(Math.Max(settings.Min, -2), 1) + 2), 2);
        }

        // Someone with several of one item is usually a flipper with a long flea history. Not always.
        // A seller far above max: seldom, nearly always someone selling in bulk, and hardly any early in the wipe. The
        // higher, the much rarer (most 500 to 1,000, a 2,000+ now and then).
        var topChance = (quantity == 1 ? settings.TopChance : settings.TopBulkChance) * (0.2 + 0.8 * grown);
        if (settings.TopMax > settings.Max && topRoll < topChance)
        {
            var top = Math.Max(1, settings.Max);
            return Math.Round(Math.Exp(Math.Log(top) + Math.Pow(topShare, 2.5) * (Math.Log(settings.TopMax) - Math.Log(top))), 2);
        }

        var regularChance = quantity == 1 ? settings.RegularChance : Math.Min(0.9, settings.FlipperChance + 0.03 * (quantity - 2));
        regularChance += (0.5 - regularChance) * 0.6 * grown;
        var regular = regularRoll < regularChance;
        var everydayMax = Math.Max(settings.Min, Math.Min(settings.EverydayMax * (1 + 0.1 * grown), settings.Max));
        var everydayMin = settings.Min + (Math.Min(3, everydayMax) - settings.Min) * grown;
        var (low, high, bias) = regular
            ? (Math.Min(20, settings.Max), settings.Max, 1.8 - 0.4 * grown)
            : (everydayMin, everydayMax, 1.0 - 0.3 * grown);
        low = Math.Max(0.01, low);
        high = Math.Max(low, high);
        var share = Math.Pow(shareRoll, bias);
        return Math.Round(Math.Exp(Math.Log(low) + share * (Math.Log(high) - Math.Log(low))), 2);
    }

    // string.GetHashCode changes every run.
    private static int StableHash(string text)
    {
        var hash = 2166136261u;
        foreach (var c in text)
        {
            hash = (hash ^ c) * 16777619u;
        }

        return (int)hash;
    }

    private static void BuyersComeRound()
    {
        try
        {
            var settings = _config!.Mod.GeneratedOffers.SimulatedSales;
            if (!settings.Enabled)
            {
                return;
            }

            var hours = Math.Max(1, settings.EveryMinutes) / 60.0;
            var onDemand = OnDemandOffers.Enabled;
            int sold = 0, deals = 0;
            var offers = _offers!.GetOffers().Where(offer => offer.IsFakePlayerOffer()).ToList();

            // The market keeps moving where the player isn't looking: the cheapest few offers of every item are bought
            // and relisted by new sellers at the item's own pace, so the top of a list stays freshly listed (23h, 11h
            // left) however long the server has been up. Wires turn over every hour or so, a LEDX hardly ever.
            var topRate = new Dictionary<MongoId, double>();
            if (settings.TopSellChancePerHour > 0)
            {
                foreach (var item in offers.Where(offer => offer.SellInOnePiece != true && offer.RequirementsCost > 0 && offer.Items is { Count: > 0 })
                    .GroupBy(offer => offer.Items![0].Template))
                {
                    var rate = Math.Clamp(settings.TopSellChancePerHour / Math.Max(0.05, BetterFlea.Selling.OrderBook.Volume(item.Key)), 0, 0.95);
                    foreach (var top in item.OrderBy(offer => offer.RequirementsCost).Take(TopOffers))
                    {
                        topRate[top.Id] = rate;
                    }
                }
            }

            foreach (var offer in offers)
            {
                var lean = DealLean(offer);
                var perHour = Math.Clamp(settings.NormalSellChancePerHour * Math.Pow(Math.Max(1, settings.DealSpeedup), -lean), 0, 0.95);
                if (lean <= 2 * FairLean && topRate.TryGetValue(offer.Id, out var top))
                {
                    perHour = Math.Max(perHour, top);
                }

                if (Random.Shared.NextDouble() >= 1 - Math.Pow(1 - perHour, hours))
                {
                    continue;
                }

                // On demand: comes back next time someone looks. Otherwise SPT replaces it like an expired one.
                if (onDemand)
                {
                    _offers.RemoveOfferById(offer.Id);
                    if (offer.Items?.FirstOrDefault() is { } boughtRoot)
                    {
                        BetterFlea.Selling.OrderBook.Gone(boughtRoot.Template);
                        BetterFlea.Web.PriceHistory.Sold(boughtRoot.Template, Math.Max(1, offer.Quantity));
                    }
                }
                else
                {
                    _holder!.FlagOfferAsExpired(offer.Id);
                }

                sold++;
                deals += lean < -0.25 ? 1 : 0;
                if (lean < -0.25 && deals <= 5)
                {
                    var (name, ratio, cost) = (offer.Items?.FirstOrDefault() is { } dealRoot ? _itemHelper!.GetItem(dealRoot.Template).Value?.Name : "?", DealRatio(offer), offer.RequirementsCost);
                    DebugLog.Write(() => $"Buyers: deal sold: {name} at {cost:0} RUB, x{ratio:0.00} of normal, {offer.Items?.Count} item(s)");
                }
            }

            Interlocked.Add(ref _sold, sold);
            Interlocked.Add(ref _dealsSold, deals);
            if (sold > 0)
            {
                DebugLog.Summary(() => $"Buyers: {sold} offer(s) sold in the last {settings.EveryMinutes:0.#} min ({deals} of them good deals).");
            }
        }
        catch (Exception exception)
        {
            DebugLog.Summary(() => $"Buyers: pass failed: {exception.GetBaseException().Message}");
        }
    }
}

public class OfferListedTimePatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairOfferGenerator).GetMethod(nameof(RagfairOfferGenerator.CreateAndAddFleaOffer), BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPostfix]
    public static void Postfix(CreateFleaOfferDetails details, RagfairOffer __result)
    {
        if (details.Creator == OfferCreator.FakePlayer && __result is not null)
        {
            BarterOffers.ValueDogtags(__result);
            BetterFlea.Prices.MarketEvents.Priced(__result);
            OfferLifecycle.SetListedTime(__result, justListed: ListingCountGate.NoCap);
            if (!RegularSellers.Dress(__result))
            {
                OfferLifecycle.SetSeller(__result);
            }
            OfferLifecycle.DealGoesSoon(__result);
        }
    }
}

[Injectable(TypePriority = OnLoadOrder.RagfairCallbacks - 1)]
public class BarterOffersLoad(
    ISptLogger<BarterOffersLoad> logger,
    ConfigManager configManager,
    ItemHelper itemHelper,
    RagfairServerHelper ragfairServerHelper,
    RagfairPriceService ragfairPriceService,
    TemplateTable templateTable,
    RagfairConfig ragfairConfig) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        BarterOffers.Bind(configManager, itemHelper, ragfairServerHelper, ragfairPriceService, templateTable, ragfairConfig,
            message => logger.Warning(message));

        // SPT's barter chance is a whole percent, so under 1% never fires. Better Flea rolls its own in
        // MaybeInsteadOfMoney, so SPT's (ragfair.json, or another mod) is switched off here, and BarterSchemePatch
        // turns any barter SPT still rolls (a mod setting it after this) back into a money offer.
        BarterOffers.SilenceSptRoll();
        new BarterSchemePatch().Enable();
        return Task.CompletedTask;
    }
}

// SPT picks any item near the value, guns and helmets included. People trade barter junk instead.
internal static class BarterOffers
{
    private static ItemHelper? _itemHelper;
    private static RagfairServerHelper? _ragfair;
    private static RagfairPriceService? _prices;
    private static TemplateTable? _templates;
    private static ConfigManager? _config;
    private static int _logged;

    private static readonly MongoId BarterItemBase = new("5448eb774bdc2d0a728b4567");

    private static RagfairConfig? _ragfairConfig;
    private static Action<string>? _warn;
    private static int _warnedSptRoll;

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, RagfairServerHelper ragfair, RagfairPriceService prices, TemplateTable templates,
        RagfairConfig ragfairConfig, Action<string> warn)
    {
        _config = configManager;
        _ragfairConfig = ragfairConfig;
        _itemHelper = itemHelper;
        _ragfair = ragfair;
        _prices = prices;
        _templates = templates;
        _warn = warn;
    }

    // Barters on the flea follow Better Flea's chance only (Market tab, Barter offers).
    public static void SilenceSptRoll()
    {
        if (_ragfairConfig?.Dynamic.Barter is not { } spt || spt.ChancePercent <= 0)
        {
            return;
        }

        WarnSptRoll(spt.ChancePercent);
        spt.ChancePercent = 0;
    }

    public static void WarnSptRoll(double chancePercent)
    {
        if (Interlocked.Exchange(ref _warnedSptRoll, 1) == 0)
        {
            _warn?.Invoke($"[BetterFlea] SPT's flea barter chance ({chancePercent:0.##}%, from ragfair.json or another mod) is ignored. "
                + "Better Flea sets how often an offer is a barter: Market tab, Barter offers (configs/market.jsonc barterOffers.chance).");
        }
    }

    private static BarterOffersConfig Settings => _config!.Mod.GeneratedOffers.BarterOffers;

    // Every barter item has CanRequireOnRagfair off, so that flag is ignored (SPT ignores it too).
    // Cheapest first.
    private static readonly Lazy<List<(MongoId Tpl, double Price)>> Wanted = new(() =>
        _templates!.Items.Values
            .Where(item => item.Type == "Item" && _itemHelper!.IsOfBaseclass(item.Id, BarterItemBase)
                && item.Properties is { } props && props.QuestItem != true
                && props.RarityPvE is "Common" or "Rare" && _ragfair!.IsItemValidRagfairItem(_itemHelper.GetItem(item.Id)))
            .Select(item => (item.Id, Price: _prices!.GetFleaPriceForItem(item.Id)))
            .Where(entry => entry.Price > 0)
            .OrderBy(entry => entry.Price)
            .ToList());

    private static double PriceOf(MongoId tpl) => Wanted.Value.FirstOrDefault(entry => entry.Tpl == tpl).Price;

    // Null = stay a money offer.
    public static List<BarterScheme>? SchemeFor(List<Item> offerItems, BarterDetails barterConfig)
    {
        // Better Flea's normal price for it (a gun at its gun price, parts, condition and market included), not SPT's
        // raw price: SPT's put a 133k M4A1 up for 16k of barter items.
        var price = BetterFlea.Selling.SaleDelayGate.NormalPrice(offerItems) is > 0 and var normal
            ? normal
            : _prices!.GetDynamicOfferPriceForOffer(offerItems, Money.ROUBLES, false);

        if (price < barterConfig.MinRoubleCostToBecomeBarter || Wanted.Value.Count == 0)
        {
            return null;
        }

        var low = Math.Clamp(Settings.ValueMin, 0.1, 3);
        var target = price * (low + Random.Shared.NextDouble() * Math.Max(0, Settings.ValueMax - low));
        if (price >= Settings.DogtagMinRoubles && Random.Shared.NextDouble() < Math.Clamp(Settings.DogtagChance, 0, 1)
            && DogtagScheme(target) is { } tags)
        {
            if (Interlocked.Increment(ref _logged) <= 10)
            {
                var root0 = offerItems.FirstOrDefault()?.Template;
                DebugLog.Summary(() => $"Barter offer: {_itemHelper!.GetItem(root0 ?? default).Value?.Name} ({price:0} RUB) for {tags[0].Count:0} dogtag(s), level {tags[0].Level}+, {tags[0].Side}");
            }

            return tags;
        }
        var kinds = Random.Shared.NextDouble() < 0.65 ? 1 : 2;
        var root = offerItems.FirstOrDefault()?.Template;
        var scheme = new List<BarterScheme>();
        foreach (var share in kinds == 1 ? new[] { target } : [target * 0.6, target * 0.4])
        {
            // 1 to 5 of something, otherwise several of the dearest thing under the share.
            var options = Wanted.Value.Where(entry => entry.Tpl != root && scheme.All(barter => barter.Template != entry.Tpl)
                && entry.Price >= share / 5 && entry.Price <= share * 1.1).ToList();
            if (options.Count == 0)
            {
                options = Wanted.Value.Where(entry => entry.Tpl != root && entry.Price <= share).TakeLast(5).ToList();
            }

            if (options.Count == 0)
            {
                continue;
            }

            var (tpl, each) = options[Random.Shared.Next(options.Count)];
            scheme.Add(new BarterScheme { Template = tpl, Count = Math.Clamp(Math.Round(share / each), 1, 20) });
        }

        // At most 20 of the dearest common or rare barter item can be worth far less than a very dear item (20 water
        // filters, 2.2M, for a 12M T-7 thermal): that stays a money offer.
        if (scheme.Count == 0 || scheme.Sum(barter => barter.Count!.Value * PriceOf(barter.Template)) < target * 0.75)
        {
            return null;
        }

        if (Interlocked.Increment(ref _logged) <= 10)
        {
            DebugLog.Summary(() => $"Barter offer: {_itemHelper!.GetItem(root ?? default).Value?.Name} ({price:0} RUB) for "
                + string.Join(" + ", scheme.Select(barter => $"{barter.Count:0} x {_itemHelper.GetItem(barter.Template).Value?.Name}"))
                + $" (worth {scheme.Sum(barter => barter.Count!.Value * _prices.GetFleaPriceForItem(barter.Template)):0} RUB)");
        }

        return scheme;
    }

    // PMC dogtags, as live sellers ask for them: a few dogtags of a level or higher, of either side (USEC's id) or one.
    // Mostly level 15 and up. What a dogtag is worth grows with its level; the count makes up the offer's value.
    public static readonly MongoId BearTag = new("59f32bb586f774757e1e8442");
    public static readonly MongoId UsecTag = new("59f32c3b86f77472a31742f0");

    private static readonly (int Level, double Weight)[] TagLevels =
        [(1, 0.06), (5, 0.06), (10, 0.1), (15, 0.24), (20, 0.18), (25, 0.1), (30, 0.1), (40, 0.1), (50, 0.06)];

    public static bool IsTag(MongoId tpl) => tpl == BearTag || tpl == UsecTag;

    // Roubles one dogtag of at least this level is worth to a buyer (one side only a little more).
    public static double TagValue(int level, DogtagExchangeSide? side) =>
        (8000 + 1600 * Math.Max(1, level)) * (side is DogtagExchangeSide.Bear or DogtagExchangeSide.Usec ? 1.15 : 1);

    private static List<BarterScheme>? DogtagScheme(double target)
    {
        var dice = Random.Shared.NextDouble();
        var side = dice < 0.6 ? DogtagExchangeSide.Any : dice < 0.8 ? DogtagExchangeSide.Bear : DogtagExchangeSide.Usec;
        var pick = Random.Shared.NextDouble() * TagLevels.Sum(entry => entry.Weight);
        var index = 0;
        for (; index < TagLevels.Length - 1; index++)
        {
            pick -= TagLevels[index].Weight;
            if (pick < 0)
            {
                break;
            }
        }

        // Too dear for even one tag at that level: a lower level. More than ten: a higher one.
        while (index > 0 && target < TagValue(TagLevels[index].Level, side) * 0.75)
        {
            index--;
        }

        while (index < TagLevels.Length - 1 && target / TagValue(TagLevels[index].Level, side) > 10)
        {
            index++;
        }

        var level = TagLevels[index].Level;
        var count = Math.Round(target / TagValue(level, side));
        if (count < 1 || count > 15)
        {
            return null;
        }

        return [new BarterScheme { Template = side == DogtagExchangeSide.Bear ? BearTag : UsecTag, Count = count, Level = level, Side = side }];
    }

    // A dogtag barter's rouble value, for sorting and the deal checks (SPT values a dogtag at its handbook price only).
    public static void ValueDogtags(RagfairOffer offer)
    {
        if (offer.Requirements is not { } requirements || !requirements.Any(requirement => IsTag(requirement.TemplateId)))
        {
            return;
        }

        // At the offer's normal price: no deal and no rip-off, the dogtags make up the value.
        var normal = offer.Items is { Count: > 0 } items ? BetterFlea.Selling.SaleDelayGate.NormalPrice(items) : null;
        var worth = normal is > 0 ? normal.Value
            : requirements.Sum(requirement => IsTag(requirement.TemplateId) ? (requirement.Count ?? 1) * TagValue(requirement.Level ?? 1, requirement.Side) : 0);
        offer.RequirementsCost = Math.Round(worth);
        offer.SummaryCost = Math.Round(worth);
    }

    public static bool MaybeInsteadOfMoney(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || details.SellInOnePiece || details.Items is not { Count: > 0 } items
            || details.BarterScheme is not { Count: 1 } current || !_itemHelper!.IsOfBaseclass(current[0].Template, BaseClasses.MONEY)
            || Settings.Chance <= 0 || Random.Shared.NextDouble() >= Settings.Chance
            || SchemeFor(items, _ragfairConfig!.Dynamic.Barter) is not { } scheme)
        {
            return false;
        }

        details.BarterScheme = scheme;
        return true;
    }
}

// A barter SPT rolled itself (its chance set after load) becomes a money offer: Better Flea's chance is the only one.
public class BarterSchemePatch : AbstractPatch
{
    private static readonly MethodInfo CurrencyScheme = typeof(RagfairOfferGenerator).GetMethod("CreateCurrencyBarterScheme",
        BindingFlags.Instance | BindingFlags.NonPublic, [typeof(IEnumerable<Item>), typeof(bool), typeof(double)])
        ?? throw new MissingMethodException(nameof(RagfairOfferGenerator), "CreateCurrencyBarterScheme");

    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairOfferGenerator).GetMethod("CreateBarterBarterScheme", BindingFlags.Instance | BindingFlags.NonPublic)!;
    }

    [PatchPrefix]
    public static bool Prefix(RagfairOfferGenerator __instance, IEnumerable<Item> offerItems, BarterDetails barterConfig, ref List<BarterScheme> __result)
    {
        BarterOffers.WarnSptRoll(barterConfig.ChancePercent);
        __result = (List<BarterScheme>)CurrencyScheme.Invoke(__instance, [offerItems, false, 1.0])!;
        return false;
    }
}

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class SoldBeforeYouPatchesLoad(
    ConfigManager configManager,
    RagfairOfferService ragfairOfferService,
    EventOutputHolder eventOutputHolder,
    HttpResponseUtil httpResponseUtil,
    LocaleService localeService,
    ItemHelper itemHelper) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        SoldBeforeYou.Bind(configManager, ragfairOfferService, eventOutputHolder, httpResponseUtil, localeService, itemHelper);
        new SoldBeforeYouPatch().Enable();
        new TraderBarterFirPatch().Enable();
        return Task.CompletedTask;
    }
}

// Now and then someone else gets there first. Guns and barter items from generated sellers only.
internal static class SoldBeforeYou
{
    private static ConfigManager? _config;
    private static RagfairOfferService? _offers;
    private static EventOutputHolder? _output;
    private static HttpResponseUtil? _responses;
    private static LocaleService? _locales;
    private static ItemHelper? _itemHelper;
    private static int _sniped;

    public static int Sniped => _sniped;

    private static readonly MongoId GunBase = new("5422acb9af1c889c16000029");

    public static void Bind(ConfigManager configManager, RagfairOfferService ragfairOfferService, EventOutputHolder eventOutputHolder,
        HttpResponseUtil httpResponseUtil, LocaleService localeService, ItemHelper itemHelper)
    {
        _config = configManager;
        _offers = ragfairOfferService;
        _output = eventOutputHolder;
        _responses = httpResponseUtil;
        _locales = localeService;
        _itemHelper = itemHelper;
    }

    public static ItemEventRouterResponse? BeforePurchase(PmcData? pmcData, ProcessRagfairTradeRequestData request, MongoId sessionId)
    {
        if (request.Offers is null)
        {
            return null;
        }

        // Already gone (sold or expired while the list was open).
        if (request.Offers.Any(wanted => wanted.Id is { } id && _offers!.GetOfferByOfferId(id) is null))
        {
            return _responses!.AppendErrorToOutput(_output!.GetOutput(sessionId), SoldMessage(), BackendErrorCodes.OfferNotFound);
        }

        foreach (var wanted in request.Offers)
        {
            if (wanted.Id is { } id && _offers!.GetOfferByOfferId(id) is { } offer && Flea.LevelLock.BuyRefusal(sessionId, offer) is { } tooLow)
            {
                return Refuse(sessionId, tooLow);
            }

            // Hidden from searches, but a list opened before the setting changed can still show one.
            if (wanted.Id is { } bannedId && _offers!.GetOfferByOfferId(bannedId) is { } banned
                && BetterFlea.Selling.FleaSellingGate.IsBuyBanned(banned, sessionId))
            {
                return Refuse(sessionId, BetterFlea.Selling.FleaSellingGate.BuyBannedMessage);
            }
        }

        foreach (var wanted in request.Offers)
        {
            if (wanted.Id is { } id && _offers!.GetOfferByOfferId(id) is { } offer
                && NotFoundInRaid(pmcData, wanted.Items, offer.User?.MemberType == MemberCategory.Trader) is { } refusal)
            {
                return Refuse(sessionId, refusal);
            }
        }

        var chance = _config?.Mod.GeneratedOffers.SoldBeforeYouChance ?? 0;
        if (chance <= 0)
        {
            return null;
        }

        foreach (var wanted in request.Offers)
        {
            if (wanted.Id is not { } offerId || _offers!.GetOfferByOfferId(offerId) is not { } offer
                || offer.User?.MemberType == MemberCategory.Trader || offer.Items?.FirstOrDefault() is not { } root
                || !_itemHelper!.IsOfBaseclasses(root.Template, [GunBase, BaseClasses.BARTER_ITEM])
                || Random.Shared.NextDouble() >= chance)
            {
                continue;
            }

            _offers.RemoveOfferById(offerId);
            BetterFlea.Selling.OrderBook.Gone(root.Template);
            BetterFlea.Web.PriceHistory.Sold(root.Template, Math.Max(1, offer.Quantity));
            var count = Interlocked.Increment(ref _sniped);
            DebugLog.Summary(() => $"Sold before you: {_itemHelper.GetItem(root.Template).Value?.Name} offer {offerId} went to someone else ({count} so far).");
            // Not the OfferSold code: the client kicks to the menu on that one.
            return _responses!.AppendErrorToOutput(_output!.GetOutput(sessionId), SoldMessage(), BackendErrorCodes.OfferNotFound);
        }

        return null;
    }

    // Barter offers can be set to take found in raid items only (barterOffers.firOnly; trader barters with
    // firOnlyTraderBarters, on the flea and the trader's screen). Money always pays. Null = fine, otherwise why not.
    public static string? NotFoundInRaid(PmcData? pmcData, List<IdWithCount>? paidWith, bool trader)
    {
        var settings = _config?.Mod.GeneratedOffers.BarterOffers;
        if (settings is not { FirOnly: true } || (trader && !settings.FirOnlyTraderBarters)
            || paidWith is not { Count: > 0 } || pmcData?.Inventory?.Items is not { } inventory)
        {
            return null;
        }

        foreach (var paid in paidWith)
        {
            var item = inventory.FirstOrDefault(entry => entry.Id == paid.Id);
            if (item is not null && !_itemHelper!.IsOfBaseclass(item.Template, BaseClasses.MONEY) && item.Upd?.SpawnedInSession != true)
            {
                return $"Barters only take found in raid items. {GameName(item.Template)} isn't found in raid.";
            }
        }

        return null;
    }

    // OfferNotFound (1503): the game shows the message as a notification and stays where it is. Any other code (or none)
    // is a "Critical error" screen that sends the player back to the main menu.
    public static ItemEventRouterResponse Refuse(MongoId sessionId, string message) =>
        _responses!.AppendErrorToOutput(_output!.GetOutput(sessionId), message, BackendErrorCodes.OfferNotFound);

    // The item's name as the game shows it (the player's language, else English), not its database name.
    private static string GameName(MongoId tpl)
    {
        var key = $"{tpl} Name";
        try
        {
            if (_locales!.GetLocaleDb(_locales.GetDesiredGameLocale()) is { } locale && locale.TryGetValue(key, out var text) && !string.IsNullOrEmpty(text))
            {
                return text;
            }

            if (_locales.GetLocaleDb("en") is { } english && english.TryGetValue(key, out var englishText) && !string.IsNullOrEmpty(englishText))
            {
                return englishText;
            }
        }
        catch (Exception)
        {
        }

        return _itemHelper?.GetItem(tpl).Value?.Name ?? "An item";
    }

    private static string SoldMessage()
    {
        const string key = "EBackendErrorCode/OfferSold";
        try
        {
            if (_locales!.GetLocaleDb(_locales.GetDesiredGameLocale()) is { } locale && locale.TryGetValue(key, out var text))
            {
                return text;
            }

            if (_locales.GetLocaleDb("en") is { } english && english.TryGetValue(key, out var englishText))
            {
                return englishText;
            }
        }
        catch (Exception)
        {
        }

        return "Offer is already sold";
    }
}

public class SoldBeforeYouPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TradeController).GetMethod(
            nameof(TradeController.ConfirmRagfairTrading),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    // By position so it doesn't depend on SPT's parameter names.
    [PatchPrefix]
    public static bool Prefix(PmcData __0, ProcessRagfairTradeRequestData __1, MongoId __2, ref ItemEventRouterResponse __result)
    {
        if (SoldBeforeYou.BeforePurchase(__0, __1, __2) is not { } refusal)
        {
            return true;
        }

        __result = refusal;
        return false;
    }
}

// A trader barter bought on the trader's own screen, for barterOffers.firOnlyTraderBarters.
public class TraderBarterFirPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TradeController).GetMethod(
            nameof(TradeController.ConfirmTrading),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static bool Prefix(PmcData __0, ProcessBaseTradeRequestData __1, MongoId __2, ref ItemEventRouterResponse __result)
    {
        if (__1 is not ProcessBuyTradeRequestData { Type: "buy_from_trader" } buy
            || SoldBeforeYou.NotFoundInRaid(__0, buy.SchemeItems, trader: true) is not { } refusal)
        {
            return true;
        }

        __result = SoldBeforeYou.Refuse(__2, refusal);
        return false;
    }
}
