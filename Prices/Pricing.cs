using System.Collections.Concurrent;
using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Helpers.Commerce;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Ragfair;
using BetterFlea.Flea;
using BetterFlea.Offers;

namespace BetterFlea.Prices;

[Injectable(TypePriority = OnLoadOrder.RagfairCallbacks - 1)]
public class DynamicPricePatchesLoad(
    ConfigManager configManager,
    ItemHelper itemHelper,
    HandbookHelper handbookHelper,
    TradersTable tradersTable,
    TemplateTable templateTable,
    RagfairConfig ragfairConfig,
    QuestConfig questConfig,
    RagfairPriceService ragfairPriceService,
    RagfairOfferService ragfairOfferService,
    PresetHelper presetHelper) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        PriceGate.Bind(configManager, itemHelper, handbookHelper, tradersTable, templateTable, ragfairConfig);
        BookPrice.Bind(itemHelper, handbookHelper, ragfairConfig, ragfairPriceService);
        SellerPricing.Bind(configManager, itemHelper, ragfairOfferService);
        QuestDifficulty.Bind(templateTable, tradersTable, questConfig, handbookHelper, itemHelper);
        TraderFlip.Bind(configManager, itemHelper, handbookHelper, tradersTable);
        LivePrices.Reapply();
        GunPricing.Bind(configManager, itemHelper, handbookHelper, tradersTable, ragfairPriceService, presetHelper);
        EmptyFuelPricing.Bind(configManager, itemHelper, handbookHelper, ragfairPriceService);
        new DynamicPricePatch().Enable();
        new HighestTraderPricePatch().Enable();
        new IndexPriceCapPatch().Enable();
        PriceGate.FillHandbookCache();
        return Task.CompletedTask;
    }
}

// One of an item's normal flea price the way SPT prices an offer of it, before condition, drift and its random
// spread: never under what a trader pays, SPT's own multiplier for it (marked keys), and a mod or electronic whose
// flea price is silly next to its handbook price capped the way SPT caps it (not Better Flea's own prices, see
// IndexPriceCapPatch). Without the cap a modded muzzle with a
// 1.4M flea price and 42k offers looked like a 97% off deal, and could be listed for a fortune as "normal".
internal static class BookPrice
{
    private static ItemHelper? _itemHelper;
    private static HandbookHelper? _handbook;
    private static RagfairConfig? _ragfairConfig;
    private static RagfairPriceService? _prices;

    public static ItemHelper? Helper => _itemHelper;

    public static void Bind(ItemHelper itemHelper, HandbookHelper handbook, RagfairConfig ragfairConfig, RagfairPriceService prices)
    {
        _itemHelper = itemHelper;
        _handbook = handbook;
        _ragfairConfig = ragfairConfig;
        _prices = prices;
    }

    public static double Of(MongoId tpl)
    {
        if (_prices is null)
        {
            return 0;
        }

        var price = _prices.GetFleaPriceForItem(tpl);
        var dynamic = _ragfairConfig?.Dynamic;
        if (dynamic?.UseTraderPriceForOffersIfHigher == true)
        {
            price = Math.Max(price, PriceGate.BestTraderBuyPrice(tpl));
        }

        if (dynamic?.ItemPriceMultiplier?.TryGetValue(tpl, out var multiplier) == true)
        {
            price *= multiplier;
        }

        foreach (var (baseClass, cap) in dynamic?.UnreasonableModPrices ?? [])
        {
            if (cap.Enabled && price > 1 && !Trusted(tpl) && _itemHelper!.IsOfBaseclass(tpl, baseClass))
            {
                var handbook = _handbook!.GetTemplatePrice(tpl);
                if (price > handbook * cap.HandbookPriceOverMultiplier)
                {
                    price = handbook * cap.NewPriceHandbookMultiplier;
                }
            }
        }

        return price;
    }

    // Better Flea's index, a checked live price (LivePrices.Use: enough offers, near Better Flea's own) or the admin's
    // own price: SPT's cap for prices it can't trust (6x handbook for weapon mods, 11x for electronics) doesn't apply.
    // It cut the T-7 thermal to 2.86M (GitHub issue 10).
    public static bool Trusted(MongoId tpl) => LivePrices.UsesIndexPrice(tpl) || LivePrices.UsesCheckedLivePrice(tpl) || LivePrices.HasOwnPrice(tpl);
}

// Order: key curve and used price curve, then drift, then never below what a trader pays.
internal static class PriceGate
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static HandbookHelper? _handbook;
    private static TradersTable? _traders;
    private static TemplateTable? _templates;
    private static RagfairConfig? _ragfairConfig;

    private static readonly ConcurrentDictionary<MongoId, double> BestBuyPrices = new();
    private static readonly object BuildLock = new();
    private static readonly ConcurrentDictionary<MongoId, Drift> Drifts = new();

    private static int _raisedToFloor;

    public static int RaisedToFloor => _raisedToFloor;

    public static void Bind(
        ConfigManager configManager,
        ItemHelper itemHelper,
        HandbookHelper handbookHelper,
        TradersTable tradersTable,
        TemplateTable templateTable,
        RagfairConfig ragfairConfig)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _handbook = handbookHelper;
        _traders = tradersTable;
        _templates = templateTable;
        _ragfairConfig = ragfairConfig;

        var max = configManager.Mod.Prices.Drift.MaxDriftPercent / 100.0;
        foreach (var (tpl, state) in DataFiles.Read<Dictionary<string, double[]>>(DriftFile) ?? [])
        {
            if (state.Length == 2)
            {
                Drifts[new MongoId(tpl)] = Drift.Restore(Math.Clamp(state[0], 1.0 - max, 1.0 + max), (long)state[1]);
            }
        }

        _driftSaveTimer ??= new Timer(_ => SaveDrift(), null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
    }

    // Saved so prices carry on after a restart. One entry per priced item.
    private const string DriftFile = "price-drift.json";
    private static Timer? _driftSaveTimer;
    private static int _driftMoved;

    private static void SaveDrift()
    {
        if (Interlocked.Exchange(ref _driftMoved, 0) == 0)
        {
            return;
        }

        DataFiles.Write(DriftFile, Drifts.ToDictionary(entry => entry.Key.ToString(), entry => entry.Value.State()));
    }

    // counted = false: only working out a price (a player's listing), no offer is being made.
    // parts: the item with everything in it, for a helmet or armour whose condition is its inserts' (ShellQuality).
    public static double Adjust(MongoId tpl, MongoId currency, Item? item, double price, bool counted = true, IEnumerable<Item>? parts = null)
    {
        price *= UsedListingsGate.KeyPriceFactor(tpl, item) * UsedListingsGate.ResourcePriceFactor(tpl, item) * UsedListingsGate.ShellQuality(item, parts);
        // Market events and what the players on the server need move a price for buyers and sellers alike: nobody can
        // cause them, so a rise counts for a player's listing too (unlike demand from buying).
        price *= DriftFactor(tpl) * (counted ? Demand.Factor(tpl) : Demand.SellerFactor(tpl)) * Rise(tpl);

        var floor = FloorFor(tpl, item, currency, parts);
        if (price < floor && !counted)
        {
            return floor;
        }

        if (price < floor)
        {
            Interlocked.Increment(ref _raisedToFloor);
            DebugLog.Write(() => $"Price floor: {Name(tpl)} raised {price:0.##} -> {floor:0.##} {CurrencyName(currency)} (best trader buy {BestTraderBuyPrice(tpl):0.##} RUB, cheapest trader sell {TraderSellPrice(tpl):0.##} RUB)");
            price = floor;
        }

        return price;
    }

    // Rounds in a mag are one item but a trader buys each round.
    public static double FloorForItems(IEnumerable<Item> items, MongoId currency) =>
        items.Sum(item => FloorFor(item.Template, item, currency, items) * (item.SlotId == "cartridges" ? Math.Max(1, item.Upd?.StackObjectsCount ?? 1) : 1));

    // 0 = no floor. The higher of the two floors, each on its own switch: what a trader pays for it (floor), and what a
    // trader sells it for (traderSellFloor). Both go by condition the same way.
    public static double FloorFor(MongoId tpl, Item? item, MongoId currency, IEnumerable<Item>? parts = null)
    {
        var settings = _config?.Mod.Prices.Floor;
        var sell = _config?.Mod.Prices.TraderSellFloor;
        var buyOn = settings is { Enabled: true };
        var sellOn = sell is { Enabled: true };
        if ((!buyOn && !sellOn) || _handbook is null)
        {
            return 0;
        }

        var bestBuy = buyOn && !(settings!.IgnoreForTraderLoops && TraderLoopItems().Contains(tpl)) ? BestTraderBuyPrice(tpl) : 0;
        var traderSell = sellOn && !IsInsertOfUnsold(item, parts) ? TraderSellPrice(tpl) : 0;
        var top = Math.Max(
            bestBuy * (1.0 + (settings?.MarginPercent ?? 0) / 100.0),
            traderSell * (1.0 + Math.Max(0, sell?.MarginPercent ?? 0) / 100.0));
        if (top <= 0)
        {
            return 0;
        }

        var condition = item is not null && !UsedListingsGate.IgnoresCondition(tpl)
            ? UsedListingsGate.SptQuality(item) * UsedListingsGate.ShellQuality(item, parts)
            : 1.0;

        var floor = top * condition;
        if (currency == Money.ROUBLES)
        {
            return floor;
        }

        // Not SPT's FromRoubles: it rounds to the nearest whole dollar or euro, so a floor of 4,263 roubles became 35 USD
        // (4,235 roubles) and dollar offers sat under it. Callers round up.
        var rate = _handbook.GetTemplatePrice(currency);
        return rate > 0 ? floor / rate : 0;
    }

    // A built-in insert of armour no trader sells. It can't be bought or taken out on its own, and the same insert is in
    // many vests, so what a trader charges for another vest with it says nothing about this one.
    private static bool IsInsertOfUnsold(Item? item, IEnumerable<Item>? parts) =>
        item?.ParentId is { } parent && parts is not null && _itemHelper!.IsOfBaseclass(item.Template, BaseClasses.BUILT_IN_INSERTS)
        && parts.FirstOrDefault(part => part.Id.ToString() == parent) is { } armour && TraderSellPrice(armour.Template) <= 0;

    // GP coins and TarCoins are in the game's money class too, but no trader sells them for roubles, and at their handbook
    // price Ref's offers come out many times what the item is worth (a TacTec for 103 GP coins: 770k).
    public static bool IsCash(MongoId tpl) => tpl == Money.ROUBLES || tpl == Money.DOLLARS || tpl == Money.EUROS;

    private static volatile Dictionary<MongoId, double>? _traderSellPrices;

    // The least any trader (modded ones too, not Fence) charges for one of the item in roubles, at any loyalty level,
    // rouble, dollar and euro offers only. 0 = no trader sells it for those. An offer that comes with parts (a gun, armour
    // with plates) is split over them by handbook price, so a gun's floor is the sum of its parts' and a part on its own
    // gets its share.
    public static double TraderSellPrice(MongoId tpl)
    {
        if (_traderSellPrices is not { } prices)
        {
            lock (BuildLock)
            {
                prices = _traderSellPrices ??= BuildTraderSellPrices();
            }
        }

        return prices.GetValueOrDefault(tpl);
    }

    private static Dictionary<MongoId, double> BuildTraderSellPrices()
    {
        var cheapest = new Dictionary<MongoId, double>();
        foreach (var (traderId, trader) in _traders ?? [])
        {
            if (traderId == Fence || trader.Assort?.Items is not { Count: > 0 } assort || trader.Assort.BarterScheme is not { } schemes)
            {
                continue;
            }

            var children = assort.Where(entry => entry.ParentId is not null).ToLookup(entry => entry.ParentId!);
            foreach (var root in assort.Where(entry => entry.ParentId == "hideout"))
            {
                if (!schemes.TryGetValue(root.Id, out var options) || options.FirstOrDefault() is not [{ Count: > 0 } payment]
                    || !IsCash(payment.Template))
                {
                    continue;
                }

                var cost = payment.Template == Money.ROUBLES ? payment.Count!.Value : _handbook!.InRoubles(payment.Count!.Value, payment.Template);
                var tree = new List<Item> { root };
                for (var i = 0; i < tree.Count; i++)
                {
                    tree.AddRange(children[tree[i].Id.ToString()]);
                }

                // The scheme is for one of the root item: rounds in an ammo box count by their stack.
                double Units(Item entry) => entry == root ? 1 : Math.Max(1, entry.Upd?.StackObjectsCount ?? 1);
                var total = tree.Sum(entry => _handbook!.GetTemplatePrice(entry.Template) * Units(entry));
                foreach (var entry in tree)
                {
                    var each = total > 0 ? cost * _handbook!.GetTemplatePrice(entry.Template) / total : entry == root ? cost : 0;
                    if (each > 0)
                    {
                        cheapest[entry.Template] = cheapest.TryGetValue(entry.Template, out var known) ? Math.Min(known, each) : each;
                    }
                }
            }
        }

        DebugLog.Summary(() => $"Trader sell floor: {cheapest.Count} item(s) a trader sells.");
        return cheapest;
    }

    // SPT only checks each trader's first loyalty level and ignores what they actually buy.
    public static double BestTraderBuyPrice(MongoId tpl)
    {
        return BestBuyPrices.GetOrAdd(tpl, static tpl =>
        {
            var handbookPrice = _handbook!.GetTemplatePrice(tpl);
            if (handbookPrice <= 0 || _traders is null)
            {
                return 0;
            }

            var best = 0.0;
            foreach (var trader in _traders.Values)
            {
                var traderBase = trader.Base;
                if (!Buys(traderBase, tpl) || traderBase.LoyaltyLevels is not { Count: > 0 } levels)
                {
                    continue;
                }

                var lowestCut = levels.Min(level => (double?)level.BuyPriceCoefficient ?? 100.0);
                best = Math.Max(best, handbookPrice * (100.0 - lowestCut) / 100.0);
            }

            return best;
        });
    }

    public static void ForgetTraderPrices()
    {
        BestBuyPrices.Clear();
        _traderLoopItems = null;
        _traderSellPrices = null;
    }

    // SPT makes flea offers on several threads at once, and its handbook price lookup adds an item it hasn't seen
    // to a plain dictionary. Two threads adding at once broke it and stopped the server ("Operations that change
    // non-concurrent collections must have exclusive access"), mostly with many modded items. Every item and
    // everything traders sell is looked up once here, on one thread, before offers are made, so later lookups
    // only read. Run again before each remake of the flea, for items a mod added later.
    public static void FillHandbookCache()
    {
        if (_handbook is null)
        {
            return;
        }

        lock (BuildLock)
        {
            foreach (var tpl in _templates?.Items.Keys ?? Enumerable.Empty<MongoId>())
            {
                _handbook.GetTemplatePrice(tpl);
            }

            foreach (var trader in _traders?.Values ?? Enumerable.Empty<Trader>())
            {
                foreach (var item in trader.Assort?.Items ?? [])
                {
                    _handbook.GetTemplatePrice(item.Template);
                }
            }
        }
    }

    private static volatile HashSet<MongoId>? _traderLoopItems;
    private static readonly MongoId Fence = new("579dc571d53a0658a154fbec");

    // Items a trader sells, with everything that comes with them, for less than the best trader pays for it all (a
    // mod's trader selling a helmet under what Ragman pays for it). Money offers only; not Fence, whose stock changes.
    private static HashSet<MongoId> TraderLoopItems()
    {
        if (_traderLoopItems is { } known)
        {
            return known;
        }

        lock (BuildLock)
        {
            return _traderLoopItems ??= BuildTraderLoopItems();
        }
    }

    private static HashSet<MongoId> BuildTraderLoopItems()
    {
        var loops = new HashSet<MongoId>();
        foreach (var (traderId, trader) in _traders ?? [])
        {
            if (traderId == Fence || trader.Assort?.Items is not { Count: > 0 } assort || trader.Assort.BarterScheme is not { } schemes)
            {
                continue;
            }

            var children = assort.Where(entry => entry.ParentId is not null).ToLookup(entry => entry.ParentId!);
            foreach (var root in assort.Where(entry => entry.ParentId == "hideout"))
            {
                if (!schemes.TryGetValue(root.Id, out var options) || options.FirstOrDefault() is not [{ Count: > 0 } payment]
                    || !IsCash(payment.Template))
                {
                    continue;
                }

                var tree = new List<Item> { root };
                for (var i = 0; i < tree.Count; i++)
                {
                    tree.AddRange(children[tree[i].Id.ToString()]);
                }

                var cost = payment.Template == Money.ROUBLES ? payment.Count!.Value : _handbook!.InRoubles(payment.Count!.Value, payment.Template);
                if (tree.Sum(entry => BestTraderBuyPrice(entry.Template)) > cost)
                {
                    loops.UnionWith(tree.Select(entry => entry.Template));
                }
            }
        }

        DebugLog.Summary(() => $"Price floor: {loops.Count} item(s) in a trader-to-trader loop have no floor (ignoreForTraderLoops).");
        return loops;
    }

    // Where the market has an item right now: drift, demand, market events and players' needs. 1 = normal.
    public static double MarketFactor(MongoId tpl) => DriftFactor(tpl) * Demand.Factor(tpl) * Rise(tpl);

    // Market events, players' needs and seasonal events together. A rise stops at what a trader sells the item for (any trader, any
    // loyalty level, money offers): past that, buying it from the trader and listing it on the flea would pay. The
    // Wipe Cycle caps the same way. A fall is never held back, and items no trader sells for money rise in full.
    public static double Rise(MongoId tpl)
    {
        var rise = MarketEvents.Factor(tpl) * WipeEconomy.NeedFactor(tpl) * SeasonPrices.Factor(tpl);
        if (rise <= 1)
        {
            return rise;
        }

        return Math.Min(rise, Math.Max(1, RiseRoom(tpl)));
    }

    // How far a rise can go before the trader cap: the cheapest trader price over the item's normal flea price.
    // Infinity when no trader sells it for money.
    public static double RiseRoom(MongoId tpl)
    {
        var trader = TraderSellPrice(tpl);
        var normal = BookPrice.Of(tpl) * WipeEconomy.Factor(tpl) * (_config?.Mod.Prices.PriceMultiplier ?? 1) * DriftFactor(tpl) * Demand.Factor(tpl);
        return trader > 0 && normal > 0 ? trader / normal : double.PositiveInfinity;
    }

    public static double DriftOf(MongoId tpl) => DriftFactor(tpl);

    // A new one's normal price in this currency, with drift and demand.
    public static double NewPrice(MongoId tpl, MongoId currency)
    {
        var price = BookPrice.Of(tpl) * MarketFactor(tpl);
        return currency == Money.ROUBLES || _handbook is null ? price : _handbook.FromRoubles(price, currency);
    }

    private static bool Buys(TraderBase trader, MongoId tpl)
    {
        return Matches(trader.ItemsBuy, tpl) && !Matches(trader.ItemsBuyProhibited, tpl);
    }

    private static bool Matches(ItemBuyData? list, MongoId tpl)
    {
        if (list is null)
        {
            return false;
        }

        return list.IdList.Contains(tpl)
            || (list.Category.Count > 0 && _itemHelper!.IsOfBaseclasses(tpl, list.Category));
    }

    private static double DriftFactor(MongoId tpl)
    {
        var settings = _config?.Mod.Prices.Drift;
        if (settings is null || !settings.Enabled || settings.MaxDriftPercent <= 0)
        {
            return 1.0;
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var drift = Drifts.GetOrAdd(tpl, _ =>
        {
            Interlocked.Exchange(ref _driftMoved, 1);
            return Drift.Start(settings, now);
        });
        return drift.Current(settings, now, tpl);
    }

    // The items furthest above and below their normal price right now, as (item, factor).
    public static List<(MongoId Tpl, double Factor)> Movers(int each)
    {
        var all = Drifts.Select(entry => (entry.Key, entry.Value.State()[0])).ToList();
        return all.OrderByDescending(entry => entry.Item2).Take(each)
            .Concat(all.OrderBy(entry => entry.Item2).Take(each))
            .ToList();
    }

    public static int DriftingItems => Drifts.Count;

    // Every drifting item and how far it is from its normal price (1 = normal).
    public static List<(MongoId Tpl, double Factor)> AllDrifts() => Drifts.Select(entry => (entry.Key, entry.Value.State()[0])).ToList();

    public static bool DriftOn => _config?.Mod.Prices.Drift is { Enabled: true, MaxDriftPercent: > 0 };

    private static string Name(MongoId tpl) => _itemHelper?.GetItem(tpl).Value?.Name ?? tpl.ToString();

    private static string CurrencyName(MongoId currency) =>
        currency == Money.ROUBLES ? "RUB"
        : currency == Money.DOLLARS ? "USD"
        : currency == Money.EUROS ? "EUR"
        : currency.ToString();

    // Random walk that leans back to normal.
    private sealed class Drift
    {
        // Slow: a move lasts hours, so a price is often 10-15% off yesterday's, as on live, but hardly moves in an hour.
        private const double PullBack = 0.03;
        private const int MaxCatchUpSteps = 5;

        private readonly object _lock = new();
        private double _factor;
        private long _nextMoveAt;

        public static Drift Start(PriceDriftConfig settings, long now)
        {
            var max = settings.MaxDriftPercent / 100.0;
            return new Drift
            {
                // Spread out from the start so the market isn't flat.
                _factor = 1.0 + (Random.Shared.NextDouble() - 0.5) * max,
                _nextMoveAt = now + NextWait(settings)
            };
        }

        public static Drift Restore(double factor, long nextMoveAt) => new() { _factor = factor, _nextMoveAt = nextMoveAt };

        public double[] State()
        {
            lock (_lock)
            {
                return [_factor, _nextMoveAt];
            }
        }

        public double Current(PriceDriftConfig settings, long now, MongoId tpl)
        {
            lock (_lock)
            {
                if (now < _nextMoveAt)
                {
                    return _factor;
                }

                var before = _factor;
                var max = settings.MaxDriftPercent / 100.0;
                var step = settings.StepPercent / 100.0;
                var waitSeconds = settings.UpdateMinutes * 60.0;

                // A few moves for an item nobody looked at for hours, not hundreds.
                var steps = Math.Clamp((int)((now - _nextMoveAt) / waitSeconds) + 1, 1, MaxCatchUpSteps);
                for (var i = 0; i < steps; i++)
                {
                    var nudge = (Random.Shared.NextDouble() * 2.0 - 1.0) * step;
                    _factor = Math.Clamp(_factor + (1.0 - _factor) * PullBack + nudge, 1.0 - max, 1.0 + max);
                }

                _nextMoveAt = now + NextWait(settings);
                Interlocked.Exchange(ref _driftMoved, 1);
                DebugLog.Write(() => $"Price drift: {Name(tpl)} {(before - 1.0) * 100:+0.0;-0.0}% -> {(_factor - 1.0) * 100:+0.0;-0.0}%");
                return _factor;
            }
        }

        private static long NextWait(PriceDriftConfig settings)
        {
            return (long)(settings.UpdateMinutes * 60.0 * (0.5 + Random.Shared.NextDouble()));
        }
    }
}

public class DynamicPricePatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairPriceService).GetMethod(
            nameof(RagfairPriceService.GetDynamicItemPrice),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPostfix]
    public static void Postfix(MongoId itemTemplateId, MongoId desiredCurrency, Item? item, IEnumerable<Item>? offerItems, ref double? __result)
    {
        if (__result is not { } price)
        {
            return;
        }

        // SPT 4.1.7 and 5.0 (since December 2026) add an armour's built-in soft inserts to its price, on top of the armour itself. Better
        // Flea's armour prices are for the whole thing, so they'd count twice (a 35k TacTec asked 460k).
        if (LivePrices.PricesWholeArmour(offerItems?.FirstOrDefault()?.Template, itemTemplateId))
        {
            __result = 0;
            return;
        }

        __result = PriceGate.Adjust(itemTemplateId, desiredCurrency, item, price, parts: offerItems);
    }
}

// SPT caps a weapon mod's flea price at 6x its handbook price and electronics at 11x (ragfair.json
// unreasonableModPrices), for prices it can't trust. Better Flea's own prices, checked live prices and the admin's own
// prices aren't capped: the T-7 thermal (12M) sold for 2.88M. SPT's own prices and modded items' estimates still are.
public class IndexPriceCapPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(RagfairPriceService).GetMethod("AdjustUnreasonablePrice", BindingFlags.Instance | BindingFlags.NonPublic)!;

    [PatchPrefix]
    public static bool Prefix(MongoId itemTpl, double price, ref double __result)
    {
        if (!BookPrice.Trusted(itemTpl))
        {
            return true;
        }

        __result = price;
        return false;
    }
}

// SPT's "most a trader pays for this" ignores what each trader buys, so the BTR Driver, Lightkeeper and the
// Storyteller (no cut at all) count as paying the full handbook price for everything. With useTraderPriceForOffersIfHigher
// that put every item worth less than its handbook price at the handbook price on the flea (a 657k LEDX at 970k).
// Only traders that buy the item count.
public class HighestTraderPricePatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(SPTarkov.Server.Core.Helpers.Traders.TraderHelper).GetMethod(
            nameof(SPTarkov.Server.Core.Helpers.Traders.TraderHelper.GetHighestSellToTraderPrice),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static bool Prefix(object[] __args, ref double __result)
    {
        if (__args is not [MongoId tpl, ..])
        {
            return true;
        }

        __result = PriceGate.BestTraderBuyPrice(tpl);
        return false;
    }
}

internal static class SellerPricing
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static RagfairOfferService? _offers;
    private static int _logged;

    private static int _packsLogged;

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, RagfairOfferService offers)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _offers = offers;
    }

    // Nobody lists a wrecked helmet or plate at what it's worth: a 4/13 Bastion is worth about 11k, but its seller
    // looks at the list and goes a bit under the cheapest decent one (39k). A poor deal, but the cheapest on the list.
    // Armour, helmets and anything else with durability under half a new one's worth, all its parts together
    // (WearQuality); not guns. Never under its worth. After the multiplier, before Humanise.
    private const double JunkQuality = 0.5;

    public static bool IsWrecked(IReadOnlyList<Item> items) =>
        items.Count > 0 && _itemHelper is not null && !_itemHelper.IsOfBaseclass(items[0].Template, BaseClasses.WEAPON)
        && UsedListingsGate.WearQuality(items) < JunkQuality;
    private const double JunkMinShare = 0.85;
    private const double JunkMaxShare = 0.97;

    // With no decent offer up yet, about what the cheapest of them goes for.
    private const double JunkFallbackShare = 0.75;

    public static void PriceJunk(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || details.SellInOnePiece || _itemHelper is null || _offers is null
            || details.Items is not { Count: > 0 } items || details.BarterScheme is not [{ Count: { } price } barter]
            || !_itemHelper.IsOfBaseclass(barter.Template, BaseClasses.MONEY) || !IsWrecked(items))
        {
            return;
        }

        var cheapest = double.MaxValue;
        foreach (var offer in _offers.GetOffersOfType(items[0].Template) ?? [])
        {
            if (offer.CreatedBy == OfferCreator.FakePlayer && offer.SellInOnePiece != true && offer.Items is { Count: > 0 } listed
                && offer.RequirementsCost is { } cost && cost > 0
                && offer.Requirements?.All(requirement => _itemHelper.IsOfBaseclass(requirement.TemplateId, BaseClasses.MONEY)) == true
                && UsedListingsGate.WearQuality(listed) >= JunkQuality)
            {
                cheapest = Math.Min(cheapest, cost);
            }
        }

        var anchor = cheapest < double.MaxValue ? cheapest
            : PriceGate.NewPrice(items[0].Template, Money.ROUBLES) * JunkFallbackShare * (_config?.Mod.Prices.PriceMultiplier ?? 1.0);
        var wanted = BetterFlea.Offers.BuildQuality.FromRoubles(anchor * (JunkMinShare + Random.Shared.NextDouble() * (JunkMaxShare - JunkMinShare)), barter.Template);
        if (wanted > price)
        {
            barter.Count = Math.Round(wanted);
            if (Interlocked.Increment(ref _junkLogged) <= 12)
            {
                var (name, quality, found) = (_itemHelper.GetItem(items[0].Template).Value?.Name, UsedListingsGate.WearQuality(items), cheapest < double.MaxValue);
                DebugLog.Summary(() => $"Junk price: {name} at {quality:P0} condition {price:0} -> {wanted:0} ({(found ? "under the cheapest decent offer" : "no decent offer up")}, {anchor:0})");
            }
        }
    }

    private static int _junkLogged;

    // SPT's random spread comes in whole percent steps, so a list of one item had a dozen offers at exactly the same
    // price. People price to the rouble: each offer moves a little, and now and then a seller lists a little under one
    // already up, the way people undercut. Never below the floor. Last, after every other change to the price.
    public static void Humanise(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || _itemHelper is null || details.Items is not { Count: > 0 } items
            || details.BarterScheme is not { Count: 1 } scheme || scheme[0].Count is not { } price || price <= 1
            || !_itemHelper.IsOfBaseclass(scheme[0].Template, BaseClasses.MONEY))
        {
            return;
        }

        var units = details.SellInOnePiece ? Math.Max(1, details.Quantity) : 1;
        var floor = Math.Ceiling(PriceGate.FloorForItems(items, scheme[0].Template) * units);
        var wanted = price * (1 + (Random.Shared.NextDouble() - 0.5) * 0.016);

        // Some sellers undercut an offer near this price (same money, single offers only): 74 444 as 74 443, 74 440,
        // 74 433. Before the easy numbers, or every 45 000 stays a 45 000.
        if (!details.SellInOnePiece && items.Count == 1 && Random.Shared.NextDouble() < UndercutChance && _offers is not null)
        {
            var near = new List<double>();
            var cheapest = double.MaxValue;
            foreach (var offer in _offers.GetOffersOfType(items[0].Template) ?? [])
            {
                if (offer.CreatedBy == OfferCreator.FakePlayer && offer.SellInOnePiece != true
                    && offer.Requirements?.ToList() is [{ } only] && only.TemplateId == scheme[0].Template && only.Count is { } count)
                {
                    cheapest = Math.Min(cheapest, count);
                    if (Math.Abs(count / price - 1) < 0.04)
                    {
                        near.Add(count);
                    }
                }
            }

            // People undercut the offers that catch the eye: an easy number like 74 444 or 45 000 more than 45 117.
            // Most of all the cheapest one, when they meant to ask about that: live, the cheapest few sit close together.
            var eyeCatching = near.Where(count => count >= 1000 && (count % 100 == 0 || count % 1000 >= 998 || SameDigits(count) == count)).ToList();
            var target = cheapest < double.MaxValue && price <= cheapest * 1.2 && Random.Shared.NextDouble() < 0.5 ? cheapest
                : eyeCatching.Count > 0 && Random.Shared.NextDouble() < 0.7 ? eyeCatching[Random.Shared.Next(eyeCatching.Count)]
                : near.Count > 0 ? near[Random.Shared.Next(near.Count)] : 0;
            if (target > 0 && Undercut(target) is { } under && under >= Math.Max(1, floor) && !near.Contains(under))
            {
                scheme[0].Count = under;
                return;
            }
        }

        // Some sellers type an easy number instead.
        if (Random.Shared.NextDouble() < (_config?.Mod.Prices.Sellers.RoundPriceChance ?? 0) && EasyNumber(wanted) is { } easy && easy >= floor)
        {
            scheme[0].Count = easy;
            return;
        }

        scheme[0].Count = Math.Max(Math.Max(1, floor), Math.Round(wanted));
    }

    private const double UndercutChance = 0.35;

    // A rouble or two under, a few under, down to the last 0 (74 440), the last two digits one lower (74 433), or 10 under.
    private static double? Undercut(double price)
    {
        var roll = Random.Shared.NextDouble();
        var under = roll < 0.65 ? price - 1
            : roll < 0.75 ? price - Random.Shared.Next(2, 10)
            : roll < 0.85 ? Math.Floor((price - 1) / 10) * 10
            : roll < 0.9 ? price - 11
            : price - 10;
        return under >= 1 && under < price ? under : null;
    }

    // 79412 as 79000, 79500, 79400, 79250, 79999 or 78888; 81372 as 81111; 43900 as 44444; 8247 as 8250. Live, a list
    // reads 44 444, 44 900, 45 000, 45 000, 45 998, 45 999, 46 000: easy to type. Repeated digits (13 333, 44 444,
    // 211 111) are about as common as round numbers. Null when nothing easy is within 4%.
    private static double? EasyNumber(double wanted)
    {
        if (wanted < 1000)
        {
            return null;
        }

        var step = Math.Pow(10, Math.Floor(Math.Log10(wanted)) - 1);
        var roll = Random.Shared.NextDouble();
        double easy;
        if (roll < 0.66)
        {
            easy = Math.Round(wanted / step) * step;
        }
        else if (roll < 0.7)
        {
            easy = Math.Round(wanted / (step / 2)) * (step / 2);
        }
        else if (roll < 0.74)
        {
            // 29 750, 44 900: a quarter or a tenth of the step.
            var fine = Random.Shared.NextDouble() < 0.5 ? step / 4 : step / 10;
            easy = Math.Round(wanted / fine) * fine;
        }
        else if (roll < 0.86)
        {
            easy = Math.Ceiling(wanted / step) * step - 1;
        }
        else if (roll < 0.9 && wanted >= 2000)
        {
            // The lucky ending: 44 888, 129 888.
            easy = Math.Floor(wanted / 1000) * 1000 + 888;
            if (easy > wanted * 1.04)
            {
                easy -= 1000;
            }
        }
        else
        {
            // The last digits repeat the one before them (81 111), or all but the first are the same (44 444, 13 333).
            var head = Math.Floor(wanted / step);
            var digit = head % 10;
            var tail = head * step + digit * (step - 1) / 9;
            var same = SameDigits(wanted);
            easy = Math.Abs(same / wanted - 1) <= 0.04 && Random.Shared.NextDouble() < 0.5 ? same : tail;
        }

        return Math.Abs(easy / wanted - 1) <= 0.04 ? easy : null;
    }

    // The nearest number whose digits after the first are all the same: 44 444, 13 333, 211 111, 2 777 777.
    private static double SameDigits(double wanted)
    {
        var length = (int)Math.Floor(Math.Log10(wanted));
        var ones = (Math.Pow(10, length) - 1) / 9;
        var best = double.MaxValue;
        for (var lead = 1; lead <= 9; lead++)
        {
            for (var digit = 1; digit <= 9; digit++)
            {
                var candidate = lead * Math.Pow(10, length) + digit * ones;
                if (Math.Abs(candidate - wanted) < Math.Abs(best - wanted))
                {
                    best = candidate;
                }
            }
        }

        return best;
    }

    // The whole market dearer or cheaper. Last, so deals and overpriced offers move with it. Never below the floor.
    public static void ApplyMultiplier(CreateFleaOfferDetails details)
    {
        var multiplier = (_config?.Mod.Prices.PriceMultiplier ?? 1.0)
            * (details.Items is { Count: > 0 } offerItems ? WipeEconomy.Factor(offerItems[0].Template) : 1.0);
        if (Math.Abs(multiplier - 1) < 0.001 || _itemHelper is null || details.Creator != OfferCreator.FakePlayer
            || details.Items is not { Count: > 0 } items || details.BarterScheme is not { Count: > 0 } scheme
            || scheme.Any(barter => !barter.Count.HasValue || !_itemHelper.IsOfBaseclass(barter.Template, BaseClasses.MONEY)))
        {
            return;
        }

        var units = details.SellInOnePiece ? Math.Max(1, details.Quantity) : 1;
        var floor = PriceGate.FloorForItems(items, scheme[0].Template) * units;
        var price = scheme.Sum(barter => barter.Count!.Value);
        var factor = multiplier < 1 && price > 0 && floor > 0 ? Math.Max(multiplier, floor / price) : multiplier;
        foreach (var barter in scheme)
        {
            barter.Count = Math.Max(1, Math.Round(barter.Count!.Value * factor));
        }
    }

    // A used key never asks more than a new one's normal price: the spread and worn overpricing put 9/10 and 7/10
    // marked keys among the dearest new ones, where a buyer only expects 10/10. After the multiplier, before Humanise.
    private const double ChancerKeyShare = 0.025;

    public static void CapUsedKey(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || details.SellInOnePiece || details.Items is not [{ } key]
            || key.Upd?.Key is null || details.BarterScheme is not [{ Count: { } price } barter] || UsedListingsGate.PriceQuality(key) >= 1)
        {
            return;
        }

        var cap = PriceGate.NewPrice(key.Template, barter.Template) * (_config?.Mod.Prices.PriceMultiplier ?? 1.0) * WipeEconomy.Factor(key.Template);

        // Now and then a chancer lists a used key among the dear new ones, hoping a buyer doesn't check the uses.
        // About 1 offer in 40 whatever share of the key's offers are used, so one or two to a list.
        var usedChance = UsedListingsGate.KeySettingsFor(key.Template).UsedChance;
        if (cap > 0 && usedChance > 0 && Random.Shared.NextDouble() < ChancerKeyShare / usedChance)
        {
            barter.Count = Math.Round(cap * (1.0 + Random.Shared.NextDouble() * 0.2));
            return;
        }

        if (cap > 0 && price > cap)
        {
            barter.Count = Math.Max(Math.Round(cap), Math.Ceiling(PriceGate.FloorForItems(details.Items, barter.Template)));
        }
    }

    public static void Apply(CreateFleaOfferDetails details)
    {
        var settings = _config?.Mod.Prices.Sellers;
        if (settings is null || !settings.Enabled || _itemHelper is null || details.Creator != OfferCreator.FakePlayer
            || details.Items is not { Count: > 0 } items || details.BarterScheme is not { Count: > 0 } scheme)
        {
            return;
        }

        if (scheme.Any(barter => !barter.Count.HasValue || !_itemHelper.IsOfBaseclass(barter.Template, BaseClasses.MONEY)))
        {
            return;
        }

        // The worst part decides how worn the offer is.
        var quality = items.Min(UsedListingsGate.PriceQuality);
        double Between(double low, double high) => low + Random.Shared.NextDouble() * Math.Max(0, high - low);

        var units = details.SellInOnePiece ? Math.Max(1, details.Quantity) : 1;
        var floor = PriceGate.FloorForItems(items, scheme[0].Template) * units;
        var price = scheme.Sum(barter => barter.Count!.Value);
        double AboveFloor(double wanted) => price > 0 && floor > 0 ? Math.Max(wanted, floor / price) : wanted;

        var quickSell = Math.Clamp(settings.QuickSellChance, 0, 1);
        var overprice = Math.Clamp(settings.OverpriceChance + (1 - quality) * settings.WornOverpriceChance, 0, 1);
        var troll = Math.Clamp(_itemHelper.IsOfBaseclass(items[0].Template, BaseClasses.WEAPON) ? settings.TrollGunChance : settings.TrollChance, 0, 1);
        var roll = Random.Shared.NextDouble();
        double factor;
        if (details.SellInOnePiece)
        {
            // Mostly scams, a little dearer than buying singly so they sit mid-list. The rest are a fair bundle
            // near the top, never cheap enough to split and sell on for a profit.
            var packs = _config!.Mod.GeneratedOffers.Packs;
            var scam = Random.Shared.NextDouble() < packs.ScamChance;
            factor = AboveFloor(scam ? Between(1.02, 1.25) : Between(0.9, 0.97));

            // Rarely a silly one (60 golden eggs), priced like a fair pack.
            if (Random.Shared.NextDouble() < packs.HugeChance && details.Quantity > 0)
            {
                var huge = Random.Shared.Next(Math.Max(details.Quantity, packs.HugeMin), Math.Max(packs.HugeMin, packs.HugeMax) + 1);
                factor = Between(0.9, 0.97) * huge / details.Quantity;
                details.Quantity = huge;
                units = huge;
                floor = PriceGate.FloorForItems(items, scheme[0].Template) * units;
                factor = AboveFloor(factor);
            }

            if (Interlocked.Increment(ref _packsLogged) <= 20)
            {
                var (name, count, f) = (_itemHelper.GetItem(items[0].Template).Value?.Name, details.Quantity, factor);
                DebugLog.Summary(() => $"Pack: {count} x {name}, {(scam ? "scam" : "fair")}, price x{f:0.00}");
            }
        }
        else if (roll < quickSell)
        {
            factor = AboveFloor(1 - Between(settings.QuickSellMinPercent, settings.QuickSellMaxPercent) / 100);
        }
        // Someone lists it at a silly price, 10 times normal (an NL545 at 2,950,000). Nobody buys these; they sit at
        // the end of the list. Live, gun lists have the most.
        else if (roll < quickSell + troll)
        {
            factor = settings.TrollMinMultiplier * Math.Pow(Math.Max(1, settings.TrollMaxMultiplier / Math.Max(0.1, settings.TrollMinMultiplier)), Random.Shared.NextDouble());
        }
        else if (roll < quickSell + troll + overprice)
        {
            // Most ask a bit too much, a few far too much.
            var most = _itemHelper.IsOfBaseclass(items[0].Template, BaseClasses.WEAPON) ? settings.OverpriceGunMaxPercent : settings.OverpriceMaxPercent;
            factor = 1 + (settings.OverpriceMinPercent + Math.Pow(Random.Shared.NextDouble(), 2) * Math.Max(0, most - settings.OverpriceMinPercent)) / 100
                + (1 - quality) * Between(0.2, 0.5);
        }
        else
        {
            return;
        }

        if (Math.Abs(factor - 1) < 0.01)
        {
            return;
        }

        foreach (var barter in scheme)
        {
            barter.Count = Math.Max(1, Math.Round(barter.Count!.Value * factor));
        }

        if (Interlocked.Increment(ref _logged) <= 12)
        {
            DebugLog.Summary(() => $"Seller price: {_itemHelper.GetItem(items[0].Template).Value?.Name} at {quality:P0} condition listed at {factor:P0} of normal ({(factor < 1 ? "quick sell" : "asks too much")})");
        }
    }
}

// SPT sums the parts' flea prices, which ends up well over what traders sell the gun for. A part (the gun itself
// too) is worth at most a trader's price for it (any loyalty level, not Fence), plus some of the gap to its flea
// price when it's a hard unlock: high loyalty, a hard quest (QuestDifficulty), a hidden trader. Never under the floor.
internal static class GunPricing
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static HandbookHelper? _handbook;
    private static TradersTable? _traders;
    private static RagfairPriceService? _prices;
    private static PresetHelper? _presets;
    private static Lazy<Dictionary<MongoId, List<TraderOffer>>> _traderValues = new(LoadTraderValues);
    private static int _logged;

    private static readonly MongoId Fence = new("579dc571d53a0658a154fbec");

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, HandbookHelper handbook, TradersTable traders, RagfairPriceService prices,
        PresetHelper presets)
    {
        _presets = presets;
        _config = configManager;
        _itemHelper = itemHelper;
        _handbook = handbook;
        _traders = traders;
        _prices = prices;
    }

    // Trader mods can still change assorts after the startup offers exist.
    public static void ForgetTraderPrices()
    {
        QuestDifficulty.Forget();
        _traderValues = new(LoadTraderValues);
    }

    private static GunPricingConfig? Settings => _config?.Mod.Prices.Guns;

    // Any trader (not Fence) sells it for cash, at any loyalty level or behind a quest SPT gives.
    public static bool TraderSells(MongoId tpl) => _traders is not null && _traderValues.Value.ContainsKey(tpl);

    public static bool Applies(List<Item> items) =>
        Settings is { Enabled: true } && _prices is not null && items.Count > 0 && _itemHelper!.IsOfBaseclass(items[0].Template, BaseClasses.WEAPON);

    // A part from a hard trader unlock keeps some of its flea price: few players can buy it there. The easiest
    // trader offer of it (the cheapest value) counts. With partsAtFleaPrice on, only the gun itself is valued this
    // way and its parts go by what they sell for on their own, less attachedPartPercent: buyers pay less for parts on
    // a gun than one by one, so taking a gun apart and selling the parts makes a little (the flip penalty slows that).
    public static double Value(IEnumerable<Item> items)
    {
        var settings = Settings!;
        var share = settings.TraderPricePercent / 100;
        var attached = Math.Clamp(settings.AttachedPartPercent / 100, 0, 1);
        var values = _traderValues.Value;
        var list = items as IList<Item> ?? items.ToList();
        // The parts the gun comes with (its default build) are part of what the gun is worth; only what's been added
        // or swapped in counts at attachedPartPercent.
        var stock = list.Count > 0 && settings.PartsAtFleaPrice && attached < 1 ? StockParts(list[0].Template) : null;
        var factoryShare = list.Count > 0 ? LivePrices.FactoryPartShare(list[0].Template) : 1;
        var worth = list.Select((item, index) => (item, index)).Sum(entry =>
        {
            var item = entry.item;
            var flea = BookPrice.Of(item.Template);
            if (entry.index > 0 && settings.PartsAtFleaPrice)
            {
                if (stock is not null && stock.GetValueOrDefault(item.Template) > 0)
                {
                    stock[item.Template]--;
                    return flea * factoryShare;
                }

                return KeepsFullPrice(item.Template) ? flea : flea * attached;
            }

            // A price the admin set (Your prices) is the price, whatever traders sell it for.
            // So is one worked out from what the gun really sells for.
            if (LivePrices.HasOwnPrice(item.Template) || LivePrices.UsesIndexPrice(item.Template) || !values.TryGetValue(item.Template, out var offers))
            {
                return flea;
            }

            return offers.Min(offer =>
            {
                // A category multiplier on guns moves the trader-based part too (the flea part already has it).
                var trader = offer.Roubles * share * FleaPriceMultipliers.Of(item.Template);
                return trader >= flea ? flea : trader + (flea - trader) * FleaShare(offer.Unlock);
            });
        });

        // Guns drift with the market too, but less than loose items: the gun's own drift at 40%. Market events move them
        // in full (a gunsmith weekend is about guns).
        return list.Count > 0
            ? worth * (1 + (PriceGate.DriftOf(list[0].Template) - 1) * 0.4) * PriceGate.Rise(list[0].Template)
            : worth;
    }

    // Sights, scopes, suppressors and tactical devices hold their value on a gun (they move from gun to gun), and so
    // do the rounds loaded in it.
    private static readonly MongoId[] FullPriceParts =
    [
        BaseClasses.COLLIMATOR, BaseClasses.COMPACT_COLLIMATOR, BaseClasses.OPTIC_SCOPE, BaseClasses.ASSAULT_SCOPE,
        BaseClasses.SPECIAL_SCOPE, BaseClasses.SILENCER, BaseClasses.FLASHLIGHT, BaseClasses.LIGHT_LASER,
        BaseClasses.TACTICAL_COMBO, BaseClasses.AMMO
    ];

    private static bool KeepsFullPrice(MongoId tpl) => _itemHelper!.IsOfBaseclasses(tpl, FullPriceParts);

    // Gun -> how many of each part its default build has. A fresh copy each call (Value counts them off).
    private static readonly Lazy<Dictionary<MongoId, Dictionary<MongoId, int>>> DefaultBuilds = new(() =>
    {
        var builds = new Dictionary<MongoId, Dictionary<MongoId, int>>();
        foreach (var preset in _presets?.GetDefaultPresets().Values.ToList() ?? [])
        {
            if (preset.Items is not { Count: > 1 } parts || builds.ContainsKey(parts[0].Template))
            {
                continue;
            }

            builds[parts[0].Template] = parts.Skip(1).GroupBy(part => part.Template).ToDictionary(group => group.Key, group => group.Count());
        }

        return builds;
    });

    private static Dictionary<MongoId, int>? StockParts(MongoId gun) =>
        DefaultBuilds.Value.TryGetValue(gun, out var parts) ? new Dictionary<MongoId, int>(parts) : null;

    // The higher of what its loyalty level and how hard its unlock is say.
    private static double FleaShare(Unlock unlock)
    {
        var settings = Settings!;
        var share = Math.Max(settings.FleaShareByLoyalty.GetValueOrDefault(unlock.Loyalty.ToString(), 0),
            settings.FleaShareByDifficulty.GetValueOrDefault(QuestDifficulty.Tier(unlock.Difficulty), 0));
        return Math.Clamp(share, 0, 1);
    }

    // How much a gun's durability leaves of its value, for the whole gun. SPT takes the square root of it off the
    // receiver alone, so a worn gun with costly parts was barely cheaper.
    public static double Condition(List<Item> items)
    {
        var root = items[0];
        if (root.Upd?.Repairable is not { Durability: { } durability } repairable)
        {
            return 1;
        }

        var max = _itemHelper!.GetItem(root.Template).Value?.Properties?.MaxDurability ?? repairable.MaxDurability ?? 0;
        if (max <= 0)
        {
            return 1;
        }

        var half = Math.Clamp(Settings!.PriceAtHalfDurabilityPercent / 100, 0.01, 1);
        return Math.Pow(Math.Clamp(durability / max, 0.01, 1), Math.Log(half) / Math.Log(0.5));
    }

    public static void Apply(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || details.Items is not { } items || !Applies(items)
            || details.BarterScheme is not { Count: 1 } scheme || scheme[0].Count is not { } count
            || !_itemHelper!.IsOfBaseclass(scheme[0].Template, BaseClasses.MONEY))
        {
            return;
        }

        var flea = items.Sum(item => BookPrice.Of(item.Template));
        // SPT's price has its own condition cut on the receiver only; take that back out first.
        var sptFlea = flea - BookPrice.Of(items[0].Template) * (1 - UsedListingsGate.SptQuality(items[0]));
        var value = Value(items);
        var condition = Condition(items);
        if (sptFlea <= 0 || value <= 0)
        {
            return;
        }

        // Every gun goes by its value and condition, listed a little under it as a rule (offerMinPercent to
        // offerMaxPercent): a buyer gets a bit off, and relisting at the value earns about what the listing fee takes.
        // SPT's own price for a build could come out a third over what its parts are worth, or next to nothing.
        var settingsGuns = Settings!;
        var nearStock = BetterFlea.Offers.PresetOfferGate.TakeBuildKind() == "nearstock";
        var low = 1 + Math.Clamp(nearStock ? settingsGuns.StockOfferMinPercent : settingsGuns.OfferMinPercent, -50, 50) / 100;
        var high = 1 + Math.Clamp(nearStock ? settingsGuns.StockOfferMaxPercent : settingsGuns.OfferMaxPercent, -50, 50) / 100;
        var own = low + Random.Shared.NextDouble() * Math.Max(0, high - low);
        var floor = PriceGate.FloorForItems(items, scheme[0].Template);
        var price = Math.Max(Math.Round(BetterFlea.Offers.BuildQuality.FromRoubles(value * condition * own, scheme[0].Template)), Math.Ceiling(floor));
        if (Interlocked.Increment(ref _logged) <= 10)
        {
            DebugLog.Summary(() => $"Gun price: {_itemHelper.GetItem(items[0].Template).Value?.Name} {count:0} -> {price:0} (trader prices for its parts, {condition:P0} for condition)");
        }

        scheme[0].Count = price;
    }

    // Difficulty: of the trader and any quest the offer is locked behind, 0 to 1 (QuestDifficulty).
    private readonly record struct Unlock(int Loyalty, double Difficulty);

    private readonly record struct TraderOffer(double Roubles, Unlock Unlock);

    // Each trader offer's price split over its items by flea price, with what it takes to buy it there. The cheapest
    // share per item and unlock is kept.
    private static Dictionary<MongoId, List<TraderOffer>> LoadTraderValues()
    {
        var values = new Dictionary<MongoId, List<TraderOffer>>();
        foreach (var (traderId, trader) in _traders ?? [])
        {
            if (traderId == Fence || trader.Assort?.Items is not { Count: > 0 } assortItems || trader.Assort.BarterScheme is not { } schemes)
            {
                continue;
            }

            if (QuestDifficulty.OfTrader(traderId) is not { } traderDifficulty)
            {
                continue;
            }

            // Offer -> how hard its quest lock is. "started": buyable once the quest is taken, so its quests before.
            var questLocks = new Dictionary<MongoId, double?>();
            foreach (var (group, locks) in trader.QuestAssort ?? [])
            {
                foreach (var (assortId, questId) in locks)
                {
                    questLocks[assortId] = group == "started" ? QuestDifficulty.OfStart(questId) : QuestDifficulty.Of(questId);
                }
            }

            var children = assortItems.Where(item => item.ParentId is not null).ToLookup(item => item.ParentId!);
            foreach (var root in assortItems.Where(item => item.ParentId == "hideout"))
            {
                if (!schemes.TryGetValue(root.Id, out var options) || options.FirstOrDefault() is not { Count: 1 } payment
                    || payment[0].Count is not { } cost || !PriceGate.IsCash(payment[0].Template))
                {
                    continue;
                }

                var roubles = payment[0].Template == Money.ROUBLES ? cost : _handbook!.InRoubles(cost, payment[0].Template);
                var tree = new List<Item> { root };
                for (var i = 0; i < tree.Count; i++)
                {
                    tree.AddRange(children[tree[i].Id.ToString()]);
                }

                var fleaTotal = tree.Sum(item => BookPrice.Of(item.Template));
                if (fleaTotal <= 0)
                {
                    continue;
                }

                var difficulty = traderDifficulty;
                if (questLocks.TryGetValue(root.Id, out var questDifficulty))
                {
                    // Behind a quest SPT never gives: nobody can buy it there.
                    if (questDifficulty is not { } quest)
                    {
                        continue;
                    }

                    difficulty = Math.Max(difficulty, quest);
                }

                var loyalty = trader.Assort.LoyalLevelItems is not null && trader.Assort.LoyalLevelItems.TryGetValue(root.Id, out var level) ? level : 1;
                var unlock = new Unlock(loyalty, difficulty);
                if (difficulty > 0 && _itemHelper!.IsOfBaseclasses(root.Template, [BaseClasses.WEAPON, BaseClasses.MOD]))
                {
                    DebugLog.Summary(() => $"Unlock: {_itemHelper.GetItem(root.Template).Value?.Name} at {trader.Base?.Nickname} LL{loyalty}, {QuestDifficulty.Tier(difficulty)} ({difficulty:0.00})");
                }
                foreach (var item in tree)
                {
                    var share = roubles * BookPrice.Of(item.Template) / fleaTotal;
                    if (share <= 0)
                    {
                        continue;
                    }

                    var offers = values.TryGetValue(item.Template, out var known) ? known : values[item.Template] = [];
                    var same = offers.FindIndex(offer => offer.Unlock == unlock);
                    if (same < 0)
                    {
                        offers.Add(new TraderOffer(share, unlock));
                    }
                    else if (share < offers[same].Roubles)
                    {
                        offers[same] = new TraderOffer(share, unlock);
                    }
                }
            }
        }

        return values;
    }
}

// Empty fuel is mostly the cheapest fuel offer. Some are priced like a full can.
internal static class EmptyFuelPricing
{
    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static HandbookHelper? _handbook;
    private static RagfairPriceService? _prices;

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, HandbookHelper handbook, RagfairPriceService prices)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _handbook = handbook;
        _prices = prices;
    }

    public static bool Apply(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || details.Items is not { Count: > 0 } items || items[0].Upd?.Resource is not { Value: <= 0 }
            || !_itemHelper!.IsOfBaseclass(items[0].Template, FleaCategories.Fuel)
            || details.BarterScheme is not { Count: 1 } scheme || !_itemHelper.IsOfBaseclass(scheme[0].Template, BaseClasses.MONEY))
        {
            return false;
        }

        var currency = scheme[0].Template;
        var full = _prices!.GetFleaPriceForItem(items[0].Template);
        if (currency != Money.ROUBLES)
        {
            full = _handbook!.FromRoubles(full, currency);
        }

        // The rest go by the used price curve, like any other fuel.
        if (Random.Shared.NextDouble() >= _config!.Mod.GeneratedOffers.UsedItems.Fuel.EmptyScamChance)
        {
            return false;
        }

        var share = 0.85 + Random.Shared.NextDouble() * 0.2;
        var floor = PriceGate.FloorFor(items[0].Template, items[0], currency);
        scheme[0].Count = Math.Max(1, Math.Max(Math.Round(full * share), Math.Ceiling(floor)));
        return true;
    }
}

// Prices by category, as SPT's own per-item flea multipliers (ragfair
// dynamic.itemPriceMultiplier): the flea price every offer and a player's normal price start from, so other sellers'
// offers and the price a listing is measured against move together. Trader and handbook prices stay as they are.
[Injectable(InjectionType.Singleton)]
public class FleaPriceMultipliers(
    ConfigManager configManager,
    RagfairConfig ragfairConfig,
    TemplateTable templates,
    ItemHelper itemHelper)
{
    private Dictionary<MongoId, double> _applied = new();

    private static Dictionary<MongoId, double> _current = new();

    // The multiplier this applies to an item right now (1 for most). GunPricing uses it for the part of a gun's value
    // that comes from trader prices, so a category multiplier on guns moves the whole gun.
    public static double Of(MongoId tpl) => _current.GetValueOrDefault(tpl, 1.0);

    // Applied again on every settings change: what was applied last is taken back out first, so they don't stack.
    public void Apply()
    {
        var prices = configManager.Mod.Prices;
        // Better Flea's own categories (the Bans tab's, "weapons.guns"), or an item or category ID.
        var categories = new Dictionary<MongoId, double>();
        var named = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, multiplier) in prices.CategoryMultipliers ?? [])
        {
            if (multiplier <= 0)
            {
                continue;
            }

            if (MongoId.IsValidMongoId(key))
            {
                categories[new MongoId(key)] = Math.Clamp(multiplier, 0.1, 10);
            }
            else if (FleaCategories.Names.Contains(key))
            {
                named[key] = Math.Clamp(multiplier, 0.1, 10);
            }
        }

        var wanted = new Dictionary<MongoId, double>();
        if (categories.Count > 0 || named.Count > 0)
        {
            foreach (var (tpl, item) in templates.Items)
            {
                if (CategoryMultiplier(tpl, item, categories, named) is { } multiplier && Math.Abs(multiplier - 1) > 1e-9)
                {
                    wanted[tpl] = multiplier;
                }
            }
        }

        // Keys that open nothing (unusableKeys) are worth pricePercent of their usual price, on top of the above.
        // The floor still keeps them at what a trader pays.
        if (prices.UnusableKeys is { Enabled: true } unusable)
        {
            var share = Math.Clamp(unusable.PricePercent / 100.0, 0.01, 1);
            foreach (var id in unusable.Keys)
            {
                if (MongoId.IsValidMongoId(id) && new MongoId(id) is var tpl && templates.Items.ContainsKey(tpl) && share < 1)
                {
                    wanted[tpl] = wanted.GetValueOrDefault(tpl, 1.0) * share;
                }
            }
        }

        // High-pen rounds (ammoPremium) cost more by their penetration, on top of the above. Ammo boxes go with the
        // rounds in them, so opening a box doesn't make cheap rounds.
        if (prices.AmmoPremium is { Enabled: true } premium)
        {
            foreach (var (tpl, item) in templates.Items)
            {
                var round = item;
                if (itemHelper.IsOfBaseclass(tpl, BaseClasses.AMMO_BOX)
                    && item.Properties?.StackSlots?.FirstOrDefault()?.Properties?.Filters?.FirstOrDefault()?.Filter?.FirstOrDefault() is { } inside)
                {
                    round = templates.Items.GetValueOrDefault(inside);
                }
                else if (!itemHelper.IsOfBaseclass(tpl, BaseClasses.AMMO))
                {
                    continue;
                }

                var factor = premium.Factor(round?.Properties?.PenetrationPower ?? 0);
                if (factor > 1)
                {
                    wanted[tpl] = wanted.GetValueOrDefault(tpl, 1.0) * factor;
                }
            }
        }

        var priceMultipliers = ragfairConfig.Dynamic.ItemPriceMultiplier ??= new();
        var changed = 0;
        foreach (var tpl in _applied.Keys.Union(wanted.Keys).ToList())
        {
            var before = _applied.GetValueOrDefault(tpl, 1.0);
            var after = wanted.GetValueOrDefault(tpl, 1.0);
            if (before == after)
            {
                continue;
            }

            var value = priceMultipliers.GetValueOrDefault(tpl, 1.0) / before * after;
            if (Math.Abs(value - 1) < 1e-9)
            {
                priceMultipliers.Remove(tpl);
            }
            else
            {
                priceMultipliers[tpl] = value;
            }

            changed++;
        }

        _applied = wanted;
        _current = wanted;
        if (changed > 0)
        {
            DebugLog.Summary(() => $"Flea price multipliers: {wanted.Count} item(s) from {categories.Count + named.Count} category setting(s).");
        }
    }

    // An item's own setting beats its Better Flea category's, that beats its nearest handbook category's, and a handbook
    // category beats an item type (as unlock levels).
    private double? CategoryMultiplier(MongoId tpl, TemplateItem item, Dictionary<MongoId, double> settings, Dictionary<string, double> named)
    {
        if (settings.TryGetValue(tpl, out var multiplier))
        {
            return multiplier;
        }

        if (named.Count > 0 && FleaCategories.Find(item, itemHelper)?.Name is { } name && named.TryGetValue(name, out multiplier))
        {
            return multiplier;
        }

        foreach (var category in BetterFlea.Flea.HandbookTree.CategoriesOf(tpl))
        {
            if (settings.TryGetValue(category, out multiplier))
            {
                return multiplier;
            }
        }

        MongoId? kind = templates.Items.GetValueOrDefault(tpl)?.Parent;
        for (var depth = 0; depth < 10 && kind is { } current; depth++)
        {
            if (settings.TryGetValue(current, out multiplier))
            {
                return multiplier;
            }

            kind = templates.Items.GetValueOrDefault(current)?.Parent;
        }

        return null;
    }
}

// Only reported, never changed: other mods' trader prices aren't ours to touch.
[Injectable(InjectionType.Singleton)]
public class TraderProfitAudit(
    ISptLogger<TraderProfitAudit> logger,
    ConfigManager configManager,
    TradersTable tradersTable,
    ItemHelper itemHelper,
    HandbookHelper handbookHelper)
{
    private const int ShownInLog = 15;

    public void Run()
    {
        if (!configManager.Mod.Prices.Floor.LogTraderProfitLoops)
        {
            return;
        }

        var loops = new List<(string Line, double Profit)>();
        foreach (var trader in tradersTable.Values)
        {
            var assort = trader.Assort;
            if (assort?.Items is null || assort.BarterScheme is null)
            {
                continue;
            }

            var roots = assort.Items
                .Where(item => string.Equals(item.ParentId, "hideout", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(item => item.Id);

            foreach (var (assortId, schemes) in assort.BarterScheme)
            {
                if (!roots.TryGetValue(assortId, out var root)
                    || schemes.FirstOrDefault() is not [{ } cost]
                    || !PriceGate.IsCash(cost.Template)
                    || cost.Count is not > 0)
                {
                    continue;
                }

                var price = cost.Template == Money.ROUBLES
                    ? cost.Count.Value
                    : handbookHelper.InRoubles(cost.Count.Value, cost.Template);
                var bestBuy = PriceGate.BestTraderBuyPrice(root.Template);
                if (bestBuy <= price)
                {
                    continue;
                }

                var name = itemHelper.GetItem(root.Template).Value?.Name ?? root.Template.ToString();
                loops.Add(($"{name} ({root.Template}): {trader.Base.Nickname ?? trader.Base.Name} sells for {price:0}, a trader pays up to {bestBuy:0} RUB", bestBuy - price));
            }
        }

        if (loops.Count == 0)
        {
            DebugLog.Summary(() => "Trader check: no items a trader sells below another trader's buy price.");
            return;
        }

        logger.Warning($"[BetterFlea] Trader check: {loops.Count} item(s) can be bought from a trader and sold to a trader for profit. Biggest:");
        foreach (var (line, _) in loops.OrderByDescending(loop => loop.Profit).Take(ShownInLog))
        {
            logger.Warning("[BetterFlea]   " + line);
        }
    }
}
