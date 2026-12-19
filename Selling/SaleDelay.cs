using System.Collections.Concurrent;
using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Commerce;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Helpers.Traders;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Eft.Trade;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Ragfair;
using Item = SPTarkov.Server.Core.Models.Eft.Common.Tables.Item;

namespace BetterFlea.Selling;

[Injectable(TypePriority = OnLoadOrder.RagfairCallbacks - 1)]
public class SaleDelayPatchesLoad(
    ConfigManager configManager,
    GlobalTable globalTable,
    ItemHelper itemHelper,
    RagfairPriceService ragfairPriceService,
    SPTarkov.Server.Core.Models.Spt.Config.RagfairConfig ragfairConfig) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        SaleDelayGate.Bind(configManager, globalTable, itemHelper, ragfairPriceService, ragfairConfig);
        new SaleDelayPatch().Enable();
        new SellChancePatch().Enable();
        return Task.CompletedTask;
    }
}

// Sale speed goes by price against normal: undercut sells in under a minute, normal in a few minutes,
// past expensivePercent over never. SPT's buyer timeline is pushed
// back by one wait, so its spacing stays.
//
// "Normal" is worked out from what's actually listed, priced the way the flea's own offers are. SPT's normal is
// the average of every offer of that item, so a 1-plate armour was weighed against full-plate ones and sold at a
// full-plate price.
internal static class SaleDelayGate
{
    private static ConfigManager? _config;
    private static GlobalTable? _globals;
    private static ItemHelper? _itemHelper;
    private static RagfairPriceService? _prices;
    private static SPTarkov.Server.Core.Models.Spt.Config.RagfairConfig? _ragfairConfig;

    [ThreadStatic] private static double? _priceRatio;
    [ThreadStatic] private static double? _gunValue;
    [ThreadStatic] private static double? _contentsValue;
    [ThreadStatic] private static int _packUnits;
    [ThreadStatic] private static double? _cheapest;
    [ThreadStatic] private static bool _lowest;
    [ThreadStatic] private static MongoId? _listedTpl;
    [ThreadStatic] private static bool _plain;
    [ThreadStatic] private static bool _gear;
    [ThreadStatic] private static double? _normalUsed;
    [ThreadStatic] private static bool _wrecked;

    // Wrecked armour or a wrecked helmet (SellerPricing.IsWrecked) is a slow sell even at its normal price: buyers
    // take this many times longer to come (wreckedWaitMultiplier, 3). It still sells at a fair price, and over normal
    // as often as anything.
    internal static double WreckedWaitMultiplier => Math.Max(1, _config?.Mod.PlayerSelling.SaleDelay.WreckedWaitMultiplier ?? 3);

    // One thing with durability listed on its own (glasses, a bare helmet, a plate) that another seller has cheaper (not
    // well under normal): its buyer takes this many times as long to come (cheaperWaitMultiplier, 2). Guns and anything
    // with parts or plates in it aren't compared, so this never applies to them.
    private static double CheaperWaitMultiplier => Math.Max(1, _config?.Mod.PlayerSelling.SaleDelay.CheaperWaitMultiplier ?? 2);

    [ThreadStatic] private static bool _bought;
    [ThreadStatic] private static bool _cheaperUp;
    [ThreadStatic] private static double _overX;

    // How the listing went: its price against normal, and whether no other seller was cheaper. Null ratio = not judged.
    public static (double? Ratio, bool Lowest) Outcome => (_priceRatio, _lowest);

    // packUnits: how many of the item a pack offer sells at once (its price is for all of them). 1 otherwise.
    // bought: the player bought it lately (FlipPenaltyGate.BoughtLately), so it gets no long tail: buying at normal and
    // listing far over isn't a way to make money.
    public static void BeginListing(List<Item>? listed, ItemHelper itemHelper, int packUnits, bool bought = false, bool moneyOnly = true)
    {
        EndListing();
        _packUnits = Math.Max(1, packUnits);
        _bought = bought;
        if (listed is not { Count: > 0 })
        {
            return;
        }

        _listedTpl = listed[0].Template;
        _wrecked = _packUnits == 1 && BetterFlea.Prices.SellerPricing.IsWrecked(listed);
        // Only what the order book's buyers take (OrderBook.Handles): a lone gun or thing with durability (glasses,
        // a bare helmet) gets the roll, or nothing would ever buy it. Nor does a barter (items asked, not money): the
        // buyers only pay money, so it's rolled once like a gun.
        _plain = moneyOnly && listed.Count == 1 && _packUnits == 1 && listed[0].Upd?.Repairable is null
            && !itemHelper.IsOfBaseclass(listed[0].Template, BaseClasses.WEAPON);
        _gear = IsGear(listed, itemHelper);

        // One plain item (not a gun, not a pack) is up against the same item from other sellers.
        if (listed.Count == 1 && _packUnits == 1 && !itemHelper.IsOfBaseclass(listed[0].Template, BaseClasses.WEAPON))
        {
            var quality = BetterFlea.Offers.UsedListingsGate.PriceQuality(listed[0]);
            _cheapest = Undercuts.Cheapest(listed[0].Template, quality);
        }

        // A gun goes by the trader-based value the flea's guns use; with that off, by its parts like anything else.
        if (BetterFlea.Prices.GunPricing.Applies(listed))
        {
            _gunValue = TraderResale.Cap(listed, GunNormal(listed));
            return;
        }

        _contentsValue = ContentsValue(listed) is { } contents ? TraderResale.Cap(listed, contents) : null;
    }

    // Gear, which gets more room over normal (gearOverpricePercent): a gun, anything with durability (armour, a
    // helmet, glasses), or anything with parts in it (plates, inserts, attachments). Not a single plain item, nor a
    // pack of them.
    public static bool IsGear(List<Item> items, ItemHelper itemHelper)
    {
        if (items.Count == 0)
        {
            return false;
        }

        var ids = items.Select(item => item.Id.ToString()).ToHashSet();
        return itemHelper.IsOfBaseclass(items[0].Template, BaseClasses.WEAPON)
            || items.Any(item => item.Upd?.Repairable is not null || (item.ParentId is { } parent && ids.Contains(parent.ToString())));
    }

    // What one of this item (with everything in it) normally sells for in roubles: the price SellChance measures a
    // listing against. Price Check shows it. Null when there's nothing to go by.
    // raw: before TraderResale (what was paid for something bought from a trader).
    public static double? NormalPrice(List<Item> listed, bool raw = false)
    {
        if (listed is not { Count: > 0 } || _itemHelper is null)
        {
            return null;
        }

        var value = BetterFlea.Prices.GunPricing.Applies(listed) ? GunNormal(listed) : ContentsValue(listed);
        return raw || value is not { } v ? value : TraderResale.Cap(listed, v);
    }

    // A gun's normal price: its value for its condition, moved by the market multiplier and the wipe as other
    // sellers' guns are (SellerPricing.ApplyMultiplier), so it's measured against the same prices they ask. Never
    // under what traders pay for all of it, as with other sellers' guns.
    private static double GunNormal(List<Item> listed) =>
        Math.Max(BetterFlea.Prices.GunPricing.Value(listed) * BetterFlea.Prices.GunPricing.Condition(listed)
            * (_config?.Mod.Prices.PriceMultiplier ?? 1.0) * BetterFlea.Prices.WipeEconomy.Factor(listed[0].Template),
            BetterFlea.Prices.PriceGate.FloorForItems(listed, Money.ROUBLES));

    public static void EndListing()
    {
        _priceRatio = null;
        _gunValue = null;
        _contentsValue = null;
        _packUnits = 1;
        _cheapest = null;
        _lowest = false;
        _listedTpl = null;
        _plain = false;
        _gear = false;
        _normalUsed = null;
        _wrecked = false;
        _bought = false;
        _cheaperUp = false;
        _overX = 0;
        _firstBuyer = null;
    }

    // A gun, armour or anything else the order book doesn't take: minutes from listing to its buyer, if it sells.
    // Null for anything else.
    [ThreadStatic] private static double? _firstBuyer;

    // How far over normal an offer is, as buyers feel it (x): the roubles over against an allowance of
    // 0.8 x expensivePercent of the normal price (12% at 15) plus overpriceRoubles (8,000), that part never more than
    // overpriceRoublesMaxPercent of the normal price (40%). Over DearFrom (100,000) the 12% shrinks by
    // (100,000 / normal)^overpriceDearShrink (0.22): 9% on a 730,000 LEDX, 4.6% on an 8,250,000 marked key, so nobody
    // makes a million on a dear item by overpricing it. A few thousand over on a cheap item hardly counts, and the same
    // share over on a dear one does. Price and normal are for one of the item, as listed (a key's uses left, armour's
    // durability and plates, a gun's parts). 0 at or under normal.
    // gear (IsGear): the share is gearOverpricePercent (20%) instead, shrinking only past gearDearFromRoubles (300,000).
    public static double OverpriceX(double price, double normal, bool gear = false)
    {
        if (normal <= 0 || price <= normal)
        {
            return 0;
        }

        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        var shrink = Math.Max(0, settings?.OverpriceDearShrink ?? 0.22);
        var share = gear
            ? Math.Max(0.01, (settings?.GearOverpricePercent ?? 20) / 100.0)
                * Math.Pow(Math.Min(1, Math.Max(1, settings?.GearDearFromRoubles ?? 300000) / normal), shrink)
            : Math.Max(0.01, (settings?.ExpensivePercent ?? 15) / 100.0 * 0.8) * Math.Pow(Math.Min(1, DearFrom / normal), shrink);
        var flat = Math.Min(Math.Max(0, settings?.OverpriceRoubles ?? 8000),
            Math.Max(0, settings?.OverpriceRoublesMaxPercent ?? 40) / 100.0 * normal);
        return (price - normal) / Math.Max(1, share * normal + flat);
    }

    // Chance an offer at this price sells at all before it ends, decided once, so leaving it up longer doesn't help.
    // Certain up to x 0.5 (OverpriceX), then falling smoothly, 0.5^((2x-1)^3): 96% at x 0.7, half at x 1, 1 in 7
    // at x 1.2, 1 in 30 at x 1.35, none from x 1.5. Never from neverSellsPercent over normal. tail false (an item
    // the player bought lately, FlipPenaltyGate.BoughtLately): none past expensivePercent over.
    public static double OverpriceSells(double price, double normal, bool tail = true, bool gear = false)
    {
        if (normal <= 0 || price <= normal)
        {
            return 1;
        }

        if (Classic)
        {
            return ClassicSells(price / normal, normal, tail);
        }

        var over = price / normal - 1;
        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        if (over >= (settings?.NeverSellsPercent ?? 100) / 100.0 || (!tail && over > (settings?.ExpensivePercent ?? 15) / 100.0))
        {
            return 0;
        }

        var x = OverpriceX(price, normal, gear);
        if (x <= 0.5)
        {
            return 1;
        }

        return x >= 1.5 ? 0 : Math.Pow(0.5, Math.Pow(2 * x - 1, 3));
    }

    // Where an item counts as dear (dearFromRoubles, 100,000): past this, the room over normal shrinks and the wait
    // over normal grows.
    private static double DearFrom => Math.Max(1, _config?.Mod.PlayerSelling.SaleDelay.DearFromRoubles ?? 100000);

    // Median minutes an offer this far over (OverpriceX) that sells waits on top of its wait at the normal price:
    // 30 x x^1.5, so 3 at x 0.2, 17 at x 0.68, 30 at x 1, 50 at x 1.4. Over DearFrom, times
    // (normal / 100,000)^overpriceDearSlowdown (0.4): twice as long for a 730,000 LEDX, 6 times for an 8,250,000 key.
    public static double OverpriceMinutes(double x, double normal)
    {
        if (x <= 0)
        {
            return 0;
        }

        var slowdown = Math.Max(0, _config?.Mod.PlayerSelling.SaleDelay.OverpriceDearSlowdown ?? 0.4);
        var minutes = Math.Max(0, _config?.Mod.PlayerSelling.SaleDelay.OverpriceWaitMinutes ?? 30);
        return minutes * Math.Pow(x, 1.5) * Math.Pow(Math.Max(1, normal / DearFrom), slowdown);
    }

    // One such wait: OverpriceMinutes give or take, never straight away. Most land between half and twice it, about
    // 1 in 100 under a quarter of it, so an offer that usually takes 3 hours doesn't sell in 10 minutes.
    public static double OverpriceWait(double x, double normal) => OverpriceMinutes(x, normal) * Spread(0.6) * Speed;

    // The wait over normal for an offer that sells: OverpriceWait, or with classicOverpricing on, ClassicWait.
    // price and normal of one item; x its OverpriceX.
    internal static double OverWait(double price, double normal, double x, bool tail = true) =>
        Classic ? ClassicWait(normal > 0 ? price / normal : 1, normal, tail) : OverpriceWait(x, normal);

    // classicOverpricing (off by default, not recommended): 2.5.1's overpricing in place of the rouble room above.
    // Every item gets the same room as a share of its price (expensivePercent), with no rouble room, no gear room and
    // no less room on dear items. In 2.5.1 a new buyer looked at an offer every so often until it ended, each taking
    // it as often as BuyerTakes says, so a dear offer still sold if left up long enough. Here those looks are summed
    // into the one chance decided at listing (ClassicSells), and the wait is when the buyer that took it came
    // (ClassicWait). Only OverpriceSells and OverWait read it, so with it off nothing here runs.
    internal static bool Classic => _config?.Mod.PlayerSelling.SaleDelay.ClassicOverpricing == true;

    // 2.5.1's chance one buyer takes an offer at this price against normal: certain up to normal, falling to 1 in 20
    // at expensivePercent over, then on to none at neverSellsPercent over. tail false: nothing past expensivePercent
    // (an item the player bought lately).
    internal static double BuyerTakes(double ratio, bool tail = true)
    {
        var over = ratio - 1;
        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        var limit = Math.Max(0.01, (settings?.ExpensivePercent ?? 15) / 100.0);
        var never = Math.Max(limit + 0.05, (settings?.NeverSellsPercent ?? 100) / 100.0);
        return over <= 0 ? 1
            : over <= limit ? Math.Exp(-Math.Log(20) / limit * over)
            : over >= never || !tail ? 0
            : 0.05 * Math.Pow((never - over) / (never - limit), 2);
    }

    // 2.5.1: minutes between buyers looking at an offer, half a unique wait (5 to 20 minutes, 12.5 on average, times
    // how dear it is: the square root of normal / 100,000, from 0.5 to 3).
    private static double ClassicGapMinutes(double normal) =>
        12.5 * Math.Clamp(Math.Sqrt(Math.Max(1, normal) / 100000), 0.5, 3) * OrderBook.BuyerGap;

    // How many buyers look at an offer before it ends (the first one when it's listed).
    private static int ClassicLooks(double normal) => 1 + (int)(OfferHours * 60 / ClassicGapMinutes(normal));

    // Chance one of those buyers takes it: 1 - (1 - BuyerTakes)^looks. About 95% at 40% over for a 12 hour offer.
    internal static double ClassicSells(double ratio, double normal, bool tail = true)
    {
        var p = BuyerTakes(ratio, tail);
        return p >= 1 ? 1 : p <= 0 ? 0 : 1 - Math.Pow(1 - p, ClassicLooks(normal));
    }

    // Minutes after its normal wait that the buyer who took it came, given that one did: the look it happened on,
    // drawn as 2.5.1 would have it.
    internal static double ClassicWait(double ratio, double normal, bool tail = true)
    {
        var p = BuyerTakes(ratio, tail);
        if (ratio <= 1 || p <= 0 || p >= 1)
        {
            return 0;
        }

        var any = 1 - Math.Pow(1 - p, ClassicLooks(normal));
        var look = Math.Floor(Math.Log(1 - Random.Shared.NextDouble() * any) / Math.Log(1 - p));
        return look * ClassicGapMinutes(normal) * Speed;
    }

    // Testing only (debug.jsonc saleSpeed): every wait before a player's offer sells is this share as long. 1 = real time.
    internal static double Speed => 1 / Math.Clamp(_config?.Mod.SaleSpeed ?? 1, 1, 1000);

    // A random factor around 1 (lognormal): half the time under 1, half over; with spread 0.6 most fall between 0.5
    // and 2, with 0.5 between 0.55 and 1.8.
    internal static double Spread(double spread)
    {
        var u = 1 - Random.Shared.NextDouble();
        var gauss = Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * Random.Shared.NextDouble());
        return Math.Exp(spread * gauss);
    }

    // How much longer than at the normal price a buyer takes at this price: about a tenth 10% under, 4x at 15% over,
    // 13x at 40% over.
    public static double WaitScale(double ratio)
    {
        var past = (ratio - 0.85) / 0.15;
        return past <= 0 ? 0.03 : Math.Max(0.03, past * past);
    }


    public static int LotFor(MongoId tpl, int left)
    {
        var ammo = _itemHelper?.IsOfBaseclass(tpl, BaseClasses.AMMO) == true;
        var stackMax = Math.Max(1, _itemHelper?.GetItem(tpl).Value?.Properties?.StackMaxSize ?? 1);
        return Lot(Math.Max(1, left), ammo, stackMax);
    }

    // Buyers come one at a time, each taking what people buy at once: a round lot of ammo, one or two of anything
    // else. Every buyer after the first is less likely, so a pile of one item often only partly sells. The wait
    // between buyers is SPT's. Null leaves it to SPT (packs sell in one go). A plain offer of one item gets no roll
    // at all: the order book's buyers sell it when they get to it.
    public static List<SellResult>? RollForSale(double? sellChancePercent, int count, bool oneGo)
    {
        if (Fixed is { } set)
        {
            return FixedSale(set, sellChancePercent, count, oneGo);
        }

        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        if (settings is null || !settings.Enabled || oneGo || count < 1 || _listedTpl is not { } tpl
            || _itemHelper is null || _ragfairConfig is null)
        {
            return null;
        }

        if (_plain && OrderBook.On)
        {
            return [];
        }

        var chance = Math.Clamp((sellChancePercent ?? 0) / 100, 0, 1);
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var end = OfferEndsAt() ?? now + 24 * 3600;

        // A gun, armour or anything with durability: whether it sells at all is decided now, as often as the price
        // says (OverpriceSells). If it does, its buyer comes after the wait at the normal price plus the longer wait
        // for how far over it is (OverpriceWait).
        if (!_plain)
        {
            var first = FirstBuyerWait(OverWait((_priceRatio ?? 1) * (_normalUsed ?? 0), _normalUsed ?? 0, _overX, !_bought));
            _firstBuyer = first;
            var firstAt = now + Math.Max(5, (long)Math.Round(first * 60));
            if (Random.Shared.NextDouble() >= chance || firstAt > end)
            {
                DebugLog.Write(() => $"Sale roll: the first buyer in {first:0.#} min passes at x{_priceRatio ?? 1:0.00} ({chance:P0})");
                return [];
            }

            DebugLog.Write(() => $"Sale roll: sells in {first:0.#} min at x{_priceRatio ?? 1:0.00}");
            return [new SellResult { SellTime = firstAt, Amount = count }];
        }
        var ammo = _itemHelper.IsOfBaseclass(tpl, BaseClasses.AMMO);
        var stackMax = Math.Max(1, _itemHelper.GetItem(tpl).Value?.Properties?.StackMaxSize ?? 1);
        var shortest = _ragfairConfig.Sell.Time.Min * 60;
        var longest = (1 - chance) * _ragfairConfig.Sell.Time.Max * 60;
        if (longest < shortest)
        {
            longest = shortest + 5;
        }

        var sales = new List<SellResult>();
        var at = now + SlowSaleSeconds(chance, settings.SlowSaleMaxHours);
        var left = count;
        var interest = chance;
        while (left > 0 && at < end && Random.Shared.NextDouble() < interest)
        {
            var lot = Lot(left, ammo, stackMax);
            at += Math.Max(1, (long)(shortest + Random.Shared.NextDouble() * (longest - shortest)));
            sales.Add(new SellResult { SellTime = at, Amount = lot });
            left -= lot;
            interest *= ammo || stackMax > 1 ? 0.85 : 0.45;
        }

        DebugLog.Write(() => $"Sale roll: {count} listed, buyers for {count - left} ({string.Join(", ", sales.Select(sale => sale.Amount))})");
        return sales;
    }

    // A gun or armour offer that came back from a restart with no sale and no note of its roll (GearRolls): rolled
    // now as RollForSale would have when it was listed, for the time it has left. The flip penalty's wait isn't
    // added again.
    internal static void RollLoaded(RagfairOffer offer, MongoId player, long now)
    {
        if (Settings is null || Fixed is not null || _itemHelper is null || offer.Items is not { Count: > 0 } items
            || offer.RequirementsCost is not { } price || price <= 0 || offer.EndTime is not { } end)
        {
            return;
        }

        var moneyOnly = offer.Requirements?.All(requirement => _itemHelper.IsOfBaseclass(requirement.TemplateId, BaseClasses.MONEY)) != false;
        try
        {
            BeginListing(items, _itemHelper, 1, FlipPenaltyGate.BoughtLately(player, items), moneyOnly);
            if (_plain || NormalPrice(items) is not { } normal || SellChance(normal, price, 1) is not { } percent)
            {
                return;
            }

            var first = FirstBuyerWait(OverWait((_priceRatio ?? 1) * (_normalUsed ?? 0), _normalUsed ?? 0, _overX, !_bought));
            var at = now + Math.Max(5, (long)Math.Round(first * 60));
            var name = items[0].Template;
            if (Random.Shared.NextDouble() >= percent / 100 || at > end)
            {
                DebugLog.Summary(() => $"Sale roll after a restart: {name} at x{_priceRatio ?? 1:0.00} ({percent:0.#}%) finds no buyer");
                return;
            }

            offer.SellResults ??= [];
            offer.SellResults.Add(new SellResult { SellTime = at, Amount = Math.Max(1, offer.Quantity) });
            DebugLog.Summary(() => $"Sale roll after a restart: {name} at x{_priceRatio ?? 1:0.00} sells in {first:0.#} min");
        }
        finally
        {
            EndListing();
        }
    }

    // Set sale times (saleTime), or null with them off.
    internal static SaleTimeConfig? Fixed =>
        _config?.Mod.PlayerSelling is { Enabled: true } selling && selling.SaleTime.Enabled ? selling.SaleTime : null;

    // The wait in minutes, shortest and longest, for an item of this rarity under set sale times.
    internal static (double Min, double Max) FixedWindow(SaleTimeConfig set, MongoId tpl)
    {
        var (low, high) = _itemHelper?.GetItem(tpl).Value?.Properties?.RarityPvE switch
        {
            "Superrare" => (set.SuperrareMinMinutes, set.SuperrareMaxMinutes),
            "Rare" => (set.RareMinMinutes, set.RareMaxMinutes),
            _ => (set.CommonMinMinutes, set.CommonMaxMinutes)
        };
        low = Math.Max(0, low);
        return (low, Math.Max(low, high));
    }

    // Under set sale times: the chance an offer at this price sells at all, and how many times the wait it takes.
    // Over normal, as with saleDelay (OverpriceSells, WaitScale), unless ignorePrice. Price and normal of one item.
    internal static double FixedChance(SaleTimeConfig set, double price, double normal, bool bought = false) =>
        set.IgnorePrice ? 1 : OverpriceSells(price, normal, !bought);

    internal static double FixedScale(SaleTimeConfig set, double ratio) =>
        set.IgnorePrice || ratio <= 1 ? 1 : WaitScale(ratio);

    // The whole offer sells inside its rarity's wait, each buyer's lot at its own time in it, or (as often as the
    // price says) not at all. The flip penalty still adds its wait.
    private static List<SellResult>? FixedSale(SaleTimeConfig set, double? sellChancePercent, int count, bool oneGo)
    {
        if (count < 1 || _listedTpl is not { } tpl || _itemHelper is null)
        {
            return null;
        }

        var chance = set.IgnorePrice ? 1 : Math.Clamp((sellChancePercent ?? 0) / 100, 0, 1);
        if (Random.Shared.NextDouble() >= chance)
        {
            DebugLog.Write(() => $"Set sale time: {count} listed, no buyer at x{_priceRatio ?? 1:0.00} of normal");
            return [];
        }

        var (low, high) = FixedWindow(set, tpl);
        var scale = FixedScale(set, _priceRatio ?? 1);
        var flip = FlipPenaltyGate.ExtraWaitMinutes();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long At() => now + Math.Max(1, (long)Math.Round(((low + Random.Shared.NextDouble() * (high - low)) * scale + flip) * 60));

        var sales = new List<SellResult>();
        if (oneGo)
        {
            sales.Add(new SellResult { SellTime = At(), Amount = count });
        }
        else
        {
            var ammo = _itemHelper.IsOfBaseclass(tpl, BaseClasses.AMMO);
            var stackMax = Math.Max(1, _itemHelper.GetItem(tpl).Value?.Properties?.StackMaxSize ?? 1);
            for (var left = count; left > 0;)
            {
                var lot = Lot(left, ammo, stackMax);
                sales.Add(new SellResult { SellTime = At(), Amount = lot });
                left -= lot;
            }

            sales.Sort((a, b) => Nullable.Compare(a.SellTime, b.SellTime));
        }

        if (OfferEndsAt() is { } end)
        {
            sales.RemoveAll(sale => sale.SellTime > end);
        }

        DebugLog.Write(() => $"Set sale time: {count} listed, {low:0.#} to {high:0.#} min x{scale:0.00}, sells at {string.Join(", ", sales.Select(sale => $"{sale.Amount} in {(sale.SellTime - now) / 60.0:0.#} min"))}");
        return sales;
    }

    // A buyer who might come at any time over slowSaleMaxHours, as often as the chance says: a sure sale comes now,
    // a 50% one mostly in the first part, a 15% one about anywhere in it.
    internal static long SlowSaleSeconds(double chance, double maxHours)
    {
        if (chance >= 0.999 || chance <= 0 || maxHours <= 0)
        {
            return 0;
        }

        var hours = -Math.Log(1 - Random.Shared.NextDouble() * chance) / -Math.Log(1 - chance) * maxHours;
        return (long)Math.Round(hours * 3600);
    }

    private static int Lot(int left, bool ammo, int stackMax)
    {
        (int Size, double Weight)[] options = ammo
            ? left <= 30 ? [(left, 1)] : [(30, 3), (60, 3), (90, 1), (120, 2), (150, 1), (180, 2), (200, 1), (left, 3)]
            : stackMax > 1 ? [(stackMax, 2), (Math.Max(1, stackMax / 2), 2), (Math.Min(5, stackMax), 1), (left, 1)]
            : [(1, 7), (2, 2), (3, 1)];
        var fitting = options.Where(option => option.Size <= left).ToList();
        if (fitting.Count == 0)
        {
            return left;
        }

        var roll = Random.Shared.NextDouble() * fitting.Sum(option => option.Weight);
        foreach (var (size, weight) in fitting)
        {
            roll -= weight;
            if (roll <= 0)
            {
                return size;
            }
        }

        return fitting[^1].Size;
    }

    // One of the listed item with everything in it (plates, inserts, rounds in a mag), each part priced like on a
    // generated offer: base price and SPT's multiplier for it, its own condition, then key wear, drift and never under
    // what a trader pays. Then the whole market's multiplier and the Wipe Cycle. Null leaves it to SPT.
    private static double? ContentsValue(List<Item> listed)
    {
        if (_prices is null || _itemHelper is null || _ragfairConfig is null)
        {
            return null;
        }

        var root = listed[0];
        // An ammo box's price already covers the rounds in it.
        var parts = _itemHelper.IsOfBaseclass(root.Template, BaseClasses.AMMO_BOX) ? [root] : listed;
        var dynamic = _ragfairConfig.Dynamic;
        var total = 0.0;
        foreach (var item in parts)
        {
            // Built-in soft armour comes with the armour; SPT doesn't price it either.
            if (_itemHelper.IsOfBaseclass(item.Template, BaseClasses.BUILT_IN_INSERTS))
            {
                continue;
            }

            var price = BetterFlea.Prices.BookPrice.Of(item.Template);
            if (dynamic.IgnoreQualityPriceVarianceBlacklist?.Contains(item.Template) != true)
            {
                price *= BetterFlea.Offers.UsedListingsGate.SptQuality(item);
            }

            price = BetterFlea.Prices.PriceGate.Adjust(item.Template, Money.ROUBLES, item, price, counted: false, parts: listed);
            var rounds = item != root && item.SlotId == "cartridges" ? Math.Max(1, item.Upd?.StackObjectsCount ?? 1) : 1;
            total += price * rounds;
        }

        total *= (_config?.Mod.Prices.PriceMultiplier ?? 1.0) * BetterFlea.Prices.WipeEconomy.Factor(root.Template);

        // Never under what traders pay for all of it, as with generated offers: built-in inserts aren't priced above,
        // but a trader pays for them (a worn helmet was normal at 46k with Ragman paying 73k and every offer over that).
        total = Math.Max(total, BetterFlea.Prices.PriceGate.FloorForItems(parts, Money.ROUBLES));
        return total > 0 ? total : null;
    }

    // Null leaves it to SPT.
    public static double? SellChance(double normalPrice, double listedPrice, double quality)
    {
        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        var set = Fixed;
        if (listedPrice <= 0 || (set is null && (settings is null || !settings.Enabled)))
        {
            return null;
        }

        // SPT sums a gun's flea part prices; use the same trader-based value the flea's guns use. Anything else goes
        // by what's in it (condition included already).
        var normal = _gunValue is { } gun ? gun : _contentsValue is { } contents ? contents * _packUnits : normalPrice;
        if (normal <= 0)
        {
            return null;
        }

        var ratio = listedPrice / normal;
        _priceRatio = ratio;
        // One of the item: the rouble allowance over normal (OverpriceX) is per item, not per pack.
        var each = listedPrice / Math.Max(1, _packUnits);
        var normalEach = normal / Math.Max(1, _packUnits);
        _normalUsed = normalEach;
        DebugLog.Write(() => $"Sale check: listed {listedPrice:0} RUB against a normal {normal:0} (SPT's average says {normalPrice:0}), x{ratio:0.00}");
        if (set is not null)
        {
            return Math.Round(100 * FixedChance(set, each, normalEach, _bought), 1);
        }

        // Whether it sells at all, decided once: leaving it up longer doesn't help a dear offer.
        _overX = OverpriceX(each, normalEach, _gear);
        var chance = 100 * OverpriceSells(each, normalEach, !_bought, _gear);
        if (chance <= 0)
        {
            return 0;
        }

        // Buyers take a cheaper offer of the same item first, unless this one is well under normal: a gun, armour or
        // anything with durability waits longer for its buyer (CheaperWaitMultiplier). A plain item's buyers go
        // cheapest first anyway (OrderBook).
        _lowest = _cheapest is not { } cheapest || listedPrice <= cheapest;
        var safe = 1 - Math.Clamp(_config!.Mod.PlayerSelling.Undercut.SafeBelowPercent, 0, 90) / 100;
        if (!_lowest && ratio > safe)
        {
            _cheaperUp = true;
            DebugLog.Write(() => $"Sale check: another seller has it for {_cheapest:0} RUB, cheaper than {listedPrice:0}");
        }

        return chance < 0.1 ? 0 : Math.Round(chance, 1);
    }

    public static void Bind(ConfigManager configManager, GlobalTable globalTable, ItemHelper itemHelper, RagfairPriceService prices,
        SPTarkov.Server.Core.Models.Spt.Config.RagfairConfig ragfairConfig)
    {
        _config = configManager;
        _globals = globalTable;
        _itemHelper = itemHelper;
        _prices = prices;
        _ragfairConfig = ragfairConfig;
    }

    // Usual minutes an item at the normal price waits for a buyer, by what it's worth: uniqueMinMinutes at 20,000
    // roubles or less, times the square root of how many times dearer it is, times rareWaitMultiplier (1.25) or
    // superrareWaitMultiplier (1.5) for a rare item, never over uniqueMaxMinutes. At 1 and 60: a 33k gun 1.3, a 110k
    // one 2.3, a 300k GPU (superrare) 5.7, a 720k LEDX (superrare) 9, an 8,250,000 marked key (superrare) 30.
    internal static double PriceWait(double? normal = null, MongoId? tpl = null)
    {
        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        var low = Math.Max(0, settings?.UniqueMinMinutes ?? 1);
        var high = Math.Max(low, settings?.UniqueMaxMinutes ?? 60);
        var rarity = (tpl ?? _listedTpl) is { } id ? _itemHelper?.GetItem(id).Value?.Properties?.RarityPvE : null;
        var rare = rarity switch
        {
            "Superrare" => Math.Max(0, settings?.SuperrareWaitMultiplier ?? 1.5),
            "Rare" => Math.Max(0, settings?.RareWaitMultiplier ?? 1.25),
            _ => 1
        };
        var dearer = Math.Max(1, (normal ?? _normalUsed ?? 100000) / 20000);
        return Math.Min(high, low * Math.Sqrt(dearer) * rare) / BuyerRush(tpl ?? _listedTpl);
    }

    // How much faster than usual buyers come for an item: market events (a shortage brings them, a glut keeps them away)
    // and what the players on the server need. 1 = as usual.
    internal static double BuyerRush(MongoId? tpl) =>
        tpl is { } id ? Math.Clamp(BetterFlea.Prices.MarketEvents.Speed(id) * BetterFlea.Prices.WipeEconomy.NeedSpeed(id), 0.25, 4) : 1;

    // One such wait: PriceWait give or take, most between about half and twice it (Spread 0.5), so a marked key at
    // the normal price usually takes 15 minutes to an hour and seldom sells straight away.
    internal static double RolledPriceWait(double? normal = null, MongoId? tpl = null) => PriceWait(normal, tpl) * Spread(0.5) * Speed;

    // Minutes to the buyer of the gun or armour being listed: one unique wait, less when it's cheaper than normal
    // (WaitScale), three times as long when wrecked, plus extraMinutes for how far over normal it is (OverpriceWait),
    // all twice as long when another seller has it cheaper, plus the flip penalty.
    private static double FirstBuyerWait(double extraMinutes = 0)
    {
        var wait = RolledPriceWait() * WaitScale(Math.Min(1, _priceRatio ?? 1)) * (_wrecked ? WreckedWaitMultiplier : 1) + extraMinutes;
        return wait * (_cheaperUp ? CheaperWaitMultiplier : 1) + FlipPenaltyGate.ExtraWaitMinutes();
    }

    // One wait at the normal price for a unique item worth this much (RolledPriceWait). At least a minute.
    public static double UniqueWaitMinutes(double normal, MongoId? tpl = null) => Math.Max(Speed, RolledPriceWait(normal, tpl));

    public static void Delay(List<SellResult> sales)
    {
        var settings = _config?.Mod.PlayerSelling.SaleDelay;
        // A gun or armour was timed when it was rolled (RollForSale).
        if (settings is null || !settings.Enabled || sales.Count == 0 || Fixed is not null || _firstBuyer is not null)
        {
            return;
        }

        var flipMinutes = FlipPenaltyGate.ExtraWaitMinutes();
        var ratio = _priceRatio ?? 1.0;

        // A gun, armour or anything with durability is its own thing: at the normal price someone takes a while to
        // want that one, longer the dearer it is. Never straight away.
        var unique = !_plain;
        if (!unique && flipMinutes <= 0 && ratio <= 1.0 && Random.Shared.NextDouble() < settings.NoDelayChance)
        {
            return;
        }

        var scale = WaitScale(ratio);
        var low = settings.MinMinutes;
        var high = Math.Max(low, settings.MaxMinutes);
        var wait = unique ? RolledPriceWait() : (low + Random.Shared.NextDouble() * (high - low)) * Speed;
        var waitMinutes = wait * scale * (_wrecked ? WreckedWaitMultiplier : 1) + flipMinutes;
        var waitSeconds = (long)Math.Round(waitMinutes * 60.0);
        if (waitSeconds <= 0)
        {
            return;
        }

        foreach (var sale in sales)
        {
            sale.SellTime += waitSeconds;
        }

        // Past the end of the listing: the offer just expires.
        if (OfferEndsAt() is { } end)
        {
            sales.RemoveAll(sale => sale.SellTime > end);
        }
    }

    // How long a player's offer is up, in hours (12 in SPT).
    internal static double OfferHours => _globals?.Configuration?.RagFair?.OfferDurationTimeInHour is > 0 and var hours ? (int)hours : 12;

    internal static SaleDelayConfig? Settings => _config?.Mod.PlayerSelling is { Enabled: true } selling && selling.SaleDelay.Enabled ? selling.SaleDelay : null;

    private static long? OfferEndsAt()
    {
        var hours = _globals?.Configuration?.RagFair?.OfferDurationTimeInHour;
        if (hours is not { } duration || duration <= 0)
        {
            return null;
        }

        return DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (long)TimeSpan.FromHours((int)duration).TotalSeconds;
    }
}

public class SellChancePatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairSellHelper).GetMethod(
            nameof(RagfairSellHelper.CalculateSellChance),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static bool Prefix(double averageOfferPriceRub, double playerListedPriceRub, double qualityMultiplier, ref double __result)
    {
        if (SaleDelayGate.SellChance(averageOfferPriceRub, playerListedPriceRub, qualityMultiplier) is not { } chance)
        {
            return true;
        }

        __result = chance;
        return false;
    }
}

public class SaleDelayPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairSellHelper).GetMethod(
            nameof(RagfairSellHelper.RollForSale),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static bool Prefix(double? sellChancePercent, int itemSellCount, bool sellInOneGo, ref List<SellResult> __result)
    {
        if (SaleDelayGate.RollForSale(sellChancePercent, itemSellCount, sellInOneGo) is not { } sales)
        {
            return true;
        }

        __result = sales;
        return false;
    }

    [PatchPostfix]
    public static void Postfix(List<SellResult> __result)
    {
        SaleDelayGate.Delay(__result);
    }
}

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class FlipPenaltyPatchesLoad(
    ConfigManager configManager,
    ItemHelper itemHelper,
    TraderHelper traderHelper,
    RagfairOfferService ragfairOfferService,
    SPTarkov.Server.Core.Services.Commerce.MailSendService mailSendService) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        FlipPenaltyGate.Bind(configManager, itemHelper, traderHelper, ragfairOfferService, mailSendService);
        new RecordPurchasePatch().Enable();
        new ListingContextPatch().Enable();
        return Task.CompletedTask;
    }
}

// Recent buys per player, so a quick flip waits longer for buyers. Saved in data/recent-purchases.json;
// anything older than the window is dropped.
internal static class FlipPenaltyGate
{
    private const string FleaPurchase = "buy_from_ragfair_pmc";
    private const string FileName = "recent-purchases.json";
    private const int MaxPerItem = 200;

    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static TraderHelper? _traderHelper;
    private static RagfairOfferService? _offers;

    private static readonly ConcurrentDictionary<MongoId, ConcurrentDictionary<MongoId, List<Purchase>>> History = new();

    // Player -> item id -> when it was bought, so only the bought items wait, not ones of the same kind the player
    // already had. Items that stack aren't kept: a stack can be split or merged, so those go by item type.
    private static readonly ConcurrentDictionary<MongoId, ConcurrentDictionary<string, long>> BoughtItems = new();

    // Player -> item id -> when it was bought, for NoTailHours whatever the flip penalty's settings, so an item bought
    // to sell on gets no long tail (SaleDelayGate.OverpriceSells): past expensivePercent over normal it never sells.
    private static readonly ConcurrentDictionary<MongoId, ConcurrentDictionary<string, long>> HeldItems = new();
    private const double NoTailHours = 48;

    private static readonly MongoId AmmoBox = new("543be5cb4bdc2deb348b4568");

    [ThreadStatic] private static Purchase? _pendingPurchase;
    [ThreadStatic] private static HashSet<string>? _ownedBefore;
    [ThreadStatic] private static (MongoId Player, MongoId Tpl)? _listing;

    // Counted: for the flip penalty. Not counted, it only marks the items as bought (HeldItems).
    private sealed record Purchase(MongoId Tpl, double Count, long At, bool Counted = true);

    // Player -> item -> [count, when] per purchase. Items: player -> bought item id -> when.
    public sealed class PurchaseFile
    {
        public Dictionary<string, Dictionary<string, List<double[]>>> Players { get; set; } = new();

        public Dictionary<string, Dictionary<string, long>> Items { get; set; } = new();

        public Dictionary<string, Dictionary<string, long>> Held { get; set; } = new();
    }

    private static int _dirty;
    private static Timer? _saveTimer;

    private static SPTarkov.Server.Core.Services.Commerce.MailSendService? _mail;

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, TraderHelper traderHelper, RagfairOfferService offers,
        SPTarkov.Server.Core.Services.Commerce.MailSendService mail)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _traderHelper = traderHelper;
        _offers = offers;
        _mail = mail;

        foreach (var (player, items) in DataFiles.Read<PurchaseFile>(FileName)?.Players ?? [])
        {
            foreach (var (tpl, purchases) in items)
            {
                var list = History.GetOrAdd(new MongoId(player), _ => new()).GetOrAdd(new MongoId(tpl), _ => new());
                list.AddRange(purchases.Where(entry => entry.Length == 2).Select(entry => new Purchase(new MongoId(tpl), entry[0], (long)entry[1])));
            }
        }

        var saved = DataFiles.Read<PurchaseFile>(FileName);
        foreach (var (player, items) in saved?.Items ?? [])
        {
            var bought = BoughtItems.GetOrAdd(new MongoId(player), _ => new());
            foreach (var (id, at) in items)
            {
                bought[id] = at;
            }
        }

        foreach (var (player, items) in saved?.Held ?? [])
        {
            var held = HeldItems.GetOrAdd(new MongoId(player), _ => new());
            foreach (var (id, at) in items)
            {
                held[id] = at;
            }
        }

        _saveTimer ??= new Timer(_ => SaveIfChanged(), null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
    }

    private static void SaveIfChanged()
    {
        if (Interlocked.Exchange(ref _dirty, 0) == 0)
        {
            return;
        }

        var window = (Settings?.WindowMinutes ?? 0) * 60.0;
        var now = Now();
        var file = new PurchaseFile();
        foreach (var (player, items) in History)
        {
            foreach (var (tpl, list) in items)
            {
                List<double[]> kept;
                lock (list)
                {
                    list.RemoveAll(p => now - p.At >= window);
                    if (list.Count > MaxPerItem)
                    {
                        list.RemoveRange(0, list.Count - MaxPerItem);
                    }

                    kept = list.Select(p => new[] { p.Count, p.At }).ToList();
                }

                if (kept.Count == 0)
                {
                    continue;
                }

                if (!file.Players.TryGetValue(player.ToString(), out var byItem))
                {
                    file.Players[player.ToString()] = byItem = new();
                }

                byItem[tpl.ToString()] = kept;
            }
        }

        foreach (var (player, bought) in BoughtItems)
        {
            foreach (var (id, at) in bought)
            {
                if (now - at >= window)
                {
                    bought.TryRemove(id, out _);
                }
            }

            if (!bought.IsEmpty)
            {
                file.Items[player.ToString()] = new Dictionary<string, long>(bought);
            }
        }

        foreach (var (player, held) in HeldItems)
        {
            foreach (var (id, at) in held)
            {
                if (now - at >= NoTailHours * 3600)
                {
                    held.TryRemove(id, out _);
                }
            }

            if (!held.IsEmpty)
            {
                file.Held[player.ToString()] = new Dictionary<string, long>(held);
            }
        }

        DataFiles.Write(FileName, file);
    }

    private static FlipPenaltyConfig? Settings =>
        _config?.Mod.PlayerSelling.FlipPenalty is { Enabled: true } settings ? settings : null;

    // Before SPT runs the trade: a sold-out offer is gone afterwards.
    public static void BeforePurchase(PmcData pmcData, ProcessBuyTradeRequestData request)
    {
        _pendingPurchase = null;
        _ownedBefore = null;
        var settings = Settings;
        var held = _config?.Mod.PlayerSelling.SaleDelay.Enabled == true;
        if (settings is null && !held)
        {
            return;
        }

        var fromFlea = string.Equals(request.Type, FleaPurchase, StringComparison.OrdinalIgnoreCase);
        var counted = settings is not null && (!fromFlea || settings.CountFleaPurchases);
        if (!counted && !held)
        {
            return;
        }

        MongoId? tpl = fromFlea
            ? _offers?.GetOfferByOfferId(request.ItemId)?.Items?.FirstOrDefault()?.Template
            : _traderHelper?.GetTraderAssortsByTraderId(request.TransactionId)?.Items?
                .FirstOrDefault(item => item.Id == request.ItemId)?.Template;

        if (tpl is { } found && request.Count is > 0)
        {
            var weight = !fromFlea && request.TransactionId == Traders.FENCE ? settings?.FenceMultiplier ?? 1.0 : 1.0;
            _pendingPurchase = new Purchase(found, request.Count.Value * weight, Now(), counted);
            _ownedBefore = pmcData.Inventory?.Items?.Select(item => item.Id.ToString()).ToHashSet();
        }
    }

    public static void AfterPurchase(PmcData pmcData, MongoId player, ItemEventRouterResponse output)
    {
        var purchase = _pendingPurchase;
        var before = _ownedBefore;
        _pendingPurchase = null;
        _ownedBefore = null;
        if (purchase is null || output.Warnings is { Count: > 0 })
        {
            return;
        }

        if (purchase.Counted)
        {
            var list = History.GetOrAdd(player, _ => new()).GetOrAdd(purchase.Tpl, _ => new());
            lock (list)
            {
                list.Add(purchase);
            }
        }

        // Attachments too, so parts stripped off a bought gun wait like the gun.
        if (before is not null)
        {
            var bought = purchase.Counted ? BoughtItems.GetOrAdd(player, _ => new()) : null;
            var held = HeldItems.GetOrAdd(player, _ => new());
            if (Stacks(purchase.Tpl))
            {
                held[StackKey(purchase.Tpl)] = purchase.At;
            }

            foreach (var item in pmcData.Inventory?.Items ?? [])
            {
                if (!before.Contains(item.Id.ToString()))
                {
                    held[item.Id.ToString()] = purchase.At;
                    if (bought is not null && !Stacks(item.Template))
                    {
                        bought[item.Id.ToString()] = purchase.At;
                    }
                }
            }
        }

        Interlocked.Exchange(ref _dirty, 1);

        DebugLog.Write(() => $"Flip penalty: {player} bought {purchase.Count} x {Name(purchase.Tpl)}, recent weight now {RecentWeight(player, purchase.Tpl):0.0}");
    }

    public static void BeginListing(PmcData pmcData, AddOfferRequestData offerRequest, MongoId player)
    {
        _listing = null;
        var firstId = offerRequest.Items?.FirstOrDefault();
        var item = firstId is { } id ? pmcData.Inventory?.Items?.FirstOrDefault(i => i.Id == id) : null;
        var listed = (offerRequest.Items ?? []).Select(listedId => pmcData.Inventory?.Items?.FirstOrDefault(i => i.Id == listedId)).OfType<Item>();
        if (item is not null && listed.Any(listedItem => RecentlyBought(player, listedItem)))
        {
            _listing = (player, item.Template);
        }

        // A pack's price is for every item in it; SPT counts them the same way.
        var packUnits = offerRequest.SellInOnePiece == true
            ? (int)(offerRequest.Items ?? []).Sum(id => pmcData.Inventory!.Items!.FirstOrDefault(i => i.Id == id)?.Upd?.StackObjectsCount ?? 1)
            : 1;
        var tree = item is null ? null : pmcData.Inventory!.Items!.GetItemWithChildren(item.Id);
        var moneyOnly = offerRequest.Requirements?.All(requirement => _itemHelper!.IsOfBaseclass(requirement.Template, BaseClasses.MONEY)) != false;
        SaleDelayGate.BeginListing(tree, _itemHelper!, packUnits, tree is not null && BoughtLately(player, tree), moneyOnly);
    }

    public static void EndListing()
    {
        _listing = null;
        SaleDelayGate.EndListing();
    }

    // A listing that waits longer because its item was just bought says so, so the wait isn't a mystery.
    public static void TellPlayer(MongoId player)
    {
        // A notice the client never picked up isn't this listing's.
        Notices.TryRemove(player, out _);
        if (_listing is null || _mail is null || _config?.Mod.PlayerSelling.SaleDelay.Enabled != true
            || !_config.Mod.PlayerSelling.Notifications)
        {
            return;
        }

        var extra = Math.Ceiling(ExtraWaitMinutes());
        if (extra < 1 || Settings is not { } settings || _listing is not { } listing)
        {
            return;
        }

        var (bought, clearsIn) = Recent(player, listing.Tpl, settings);
        // For the client plugin to show on screen, every listing.
        Notices[player] = new FlipNotice { Tpl = listing.Tpl.ToString(), Minutes = extra, Bought = Math.Round(bought), ClearsIn = clearsIn };

        // Listing several of it one after another: one message.
        var key = $"{player}:{listing.Tpl}";
        var now = Now();
        if (Told.TryGetValue(key, out var at) && now - at < 120)
        {
            return;
        }

        Told[key] = now;
        string Minutes(double count) => $"{count:0} minute{(Math.Round(count) == 1 ? "" : "s")}";
        try
        {
            var name = SafeName(listing.Tpl);
            var stacks = Stacks(listing.Tpl) ? $" (it stacks, so any {name} you list counts, not only the ones you bought)" : "";
            _mail.SendSystemMessageToPlayer(player,
                $"Better Flea flip penalty: you bought {bought:0} {name} in the last {Minutes(settings.WindowMinutes)}{stacks}. "
                + $"Buyers will take about {Minutes(extra)} longer to get to this offer. "
                + $"The first {settings.FreePurchases:0} you buy are free; from {settings.PurchasesForMaxPenalty:0} the wait is the longest, {Minutes(settings.MaxExtraMinutes)}. "
                + (clearsIn > 0 ? $"Listed in about {Minutes(clearsIn)}, there'd be no wait. " : "")
                + "It's there to put off buying to resell straight away.", null);
        }
        catch (Exception ex)
        {
            DebugLog.Write(() => $"Flip penalty: couldn't send the message ({ex.Message})");
        }
    }

    // Player and item -> when they were last told about the penalty.
    private static readonly ConcurrentDictionary<string, long> Told = new();

    // The penalty on each player's last listing, until the client plugin asks for it.
    private static readonly ConcurrentDictionary<MongoId, FlipNotice> Notices = new();

    public static FlipNotice? TakeNotice(MongoId player) => Notices.TryRemove(player, out var notice) ? notice : null;

    // The game's own name for the item (English), or its database name.
    private static string SafeName(MongoId tpl)
    {
        try
        {
            return _itemHelper?.GetItemName(tpl) is { Length: > 0 } name ? name : Name(tpl);
        }
        catch (Exception)
        {
            return Name(tpl);
        }
    }

    // How many of the item the player bought within the window (Fence's counted as fenceMultiplier each), and in how
    // many minutes the penalty would be gone.
    private static (double Bought, int ClearsIn) Recent(MongoId player, MongoId tpl, FlipPenaltyConfig settings)
    {
        if (!History.TryGetValue(player, out var byItem) || !byItem.TryGetValue(tpl, out var list))
        {
            return (0, 0);
        }

        var window = settings.WindowMinutes * 60.0;
        var now = Now();
        List<Purchase> recent;
        lock (list)
        {
            recent = list.Where(p => now - p.At < window).ToList();
        }

        double WeightIn(int minutes) => recent.Sum(p => p.Count * Math.Max(0, 1.0 - (now + minutes * 60 - p.At) / window));
        var clears = 0;
        while (clears < settings.WindowMinutes && WeightIn(clears) > settings.FreePurchases)
        {
            clears++;
        }

        return (recent.Sum(p => p.Count), clears);
    }

    public static double ExtraWaitMinutes()
    {
        if (_listing is not { } listing || Settings is not { } settings)
        {
            return 0;
        }

        var weight = RecentWeight(listing.Player, listing.Tpl);
        var extra = ShareOfMax(settings, weight) * settings.MaxExtraMinutes * SaleDelayGate.Speed;
        if (extra > 0)
        {
            DebugLog.Write(() => $"Flip penalty: {Name(listing.Tpl)} listed after buying {weight:0.0} recently, +{extra:0} min before the first buyer");
        }

        return extra;
    }

    // Fades from full to nothing over the window.
    private static double RecentWeight(MongoId player, MongoId tpl)
    {
        if (Settings is not { } settings
            || !History.TryGetValue(player, out var byItem)
            || !byItem.TryGetValue(tpl, out var list))
        {
            return 0;
        }

        var window = settings.WindowMinutes * 60.0;
        var now = Now();
        lock (list)
        {
            list.RemoveAll(p => now - p.At >= window);
            return list.Sum(p => p.Count * (1.0 - (now - p.At) / window));
        }
    }

    // Any of these items (an offer's, or what's being listed) bought by the player in the last NoTailHours. A stack
    // goes by its item type, since stacks split and merge under new ids.
    public static bool BoughtLately(MongoId player, IEnumerable<Item> items)
    {
        // Part of the flip penalty: off with it.
        if (Settings is null || !HeldItems.TryGetValue(player, out var held) || held.IsEmpty)
        {
            return false;
        }

        var since = Now() - NoTailHours * 3600;
        return items.Any(item => held.TryGetValue(Stacks(item.Template) ? StackKey(item.Template) : item.Id.ToString(), out var at) && at > since);
    }

    private static string StackKey(MongoId tpl) => "type:" + tpl;

    // A stack can't be told apart from one bought, so it counts as bought.
    private static bool RecentlyBought(MongoId player, Item item)
    {
        if (Stacks(item.Template))
        {
            return true;
        }

        var window = (Settings?.WindowMinutes ?? 0) * 60.0;
        return BoughtItems.TryGetValue(player, out var bought)
            && bought.TryGetValue(item.Id.ToString(), out var at)
            && Now() - at < window;
    }

    private static bool Stacks(MongoId tpl) =>
        _itemHelper is not null
        && ((_itemHelper.GetItem(tpl).Value?.Properties?.StackMaxSize ?? 1) > 1 || _itemHelper.IsOfBaseclass(tpl, AmmoBox));

    private static long Now() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    private static string Name(MongoId tpl) => _itemHelper?.GetItem(tpl).Value?.Name ?? tpl.ToString();

    internal static double ShareOfMax(FlipPenaltyConfig settings, double weight)
    {
        var over = weight - settings.FreePurchases;
        return over <= 0 ? 0 : Math.Min(1.0, over / (settings.PurchasesForMaxPenalty - settings.FreePurchases));
    }
}

public class RecordPurchasePatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TradeHelper).GetMethod(
            nameof(TradeHelper.BuyItem),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static void Prefix(PmcData pmcData, ProcessBuyTradeRequestData buyRequestData)
    {
        FlipPenaltyGate.BeforePurchase(pmcData, buyRequestData);
    }

    [PatchPostfix]
    public static void Postfix(PmcData pmcData, MongoId sessionId, ItemEventRouterResponse output)
    {
        FlipPenaltyGate.AfterPurchase(pmcData, sessionId, output);
    }
}

public class ListingContextPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairController).GetMethod(
            nameof(RagfairController.AddPlayerOffer),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPrefix]
    public static void Prefix(PmcData pmcData, AddOfferRequestData offerRequest, MongoId sessionID)
    {
        FlipPenaltyGate.BeginListing(pmcData, offerRequest, sessionID);
    }

    [PatchPostfix]
    public static void Postfix(PmcData pmcData, MongoId sessionID, ItemEventRouterResponse __result)
    {
        try
        {
            var (ratio, lowest) = SaleDelayGate.Outcome;
            // A gun or armour was rolled just now: note it, so a restart never rolls it again (GearRolls).
            if (__result?.Warnings is not { Count: > 0 }
                && __result?.ProfileChanges?.GetValueOrDefault(sessionID)?.RagFairOffers?.LastOrDefault() is { } listed
                && listed.SellInOnePiece != true && listed.Items is { Count: > 0 } && !OrderBook.Handles(listed))
            {
                GearRolls.Mark(listed);
            }

            Undercuts.AfterListing(sessionID, pmcData.RagfairInfo?.Offers, __result, ratio, lowest);
            if (__result?.Warnings is not { Count: > 0 })
            {
                FlipPenaltyGate.TellPlayer(sessionID);
            }
        }
        finally
        {
            FlipPenaltyGate.EndListing();
        }
    }
}
