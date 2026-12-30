using System.Collections.Concurrent;
using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using BetterFlea.Flea;

namespace BetterFlea.Offers;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class OfferQuantityPatchesLoad(
    ConfigManager configManager,
    ItemHelper itemHelper,
    RagfairConfig ragfairConfig) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        OfferQuantityGate.Bind(configManager, itemHelper, ragfairConfig);
        new OfferQuantityPatch().Enable();
        return Task.CompletedTask;
    }
}

public enum QuantityTier
{
    Spt,
    Single,
    Few,
    Stock,
    Bulk
}

// Stackables keep SPT's own roll.
internal static class OfferQuantityGate
{
    private static readonly MongoId BarterItem = new("5448eb774bdc2d0a728b4567");
    // Signal flares, and the toy gun's 20x1mm disks, which are sold one or two at a time like them.
    private static readonly HashSet<string> FewAtATimeCalibers = ["Caliber26x75", "Caliber20x1mm"];
    private static readonly MongoId Throwable = new("543be6564bdc2df4348b4568");
    private static readonly MongoId AmmoBox = new("543be5cb4bdc2deb348b4568");
    // On SPT's list of things that only come one at a time, but live sellers do list several.
    private static readonly MongoId[] SeveralAtATime =
    [
        new("644120aa86ffbe10ee032b6f"), // Armour plates
        new("5448e53e4bdc2d60728b4567"), // Backpacks
        new("5645bcb74bdc2ded0b8b4578"), // Headphones
        new("5448e5724bdc2ddf718b4568"), // Eyewear
        new("543be5e94bdc2df1348b4568"), // Keys
        new("5447e0e74bdc2d3c308b4567"), // Special equipment
        new("55802f4a4bdc2ddb688b4569")  // Weapon parts
    ];

    // Stockpiled live: loose plates and special equipment (markers, cameras, signal jammers) go up by the handful.
    private static readonly MongoId[] Stockpiled =
    [
        new("644120aa86ffbe10ee032b6f"), // Armour plates
        new("5447e0e74bdc2d3c308b4567")  // Special equipment
    ];

    // Gun parts people hoard and list several at once, unlike scopes and suppressors.
    private static readonly MongoId[] NotHoardedParts =
    [
        new("5448fe7a4bdc2d6f028b456b"), // Sights
        new("550aa4cd4bdc2dd8348b456c"), // Suppressors
        new("5448bc234bdc2d3c308b4569")  // Magazines
    ];

    private static readonly MongoId WeaponMod = new("5448fe124bdc2da5018b4567");

    // Items listed with parts in them, each its own condition: one to an offer, as SPT has them.
    private static readonly MongoId[] WithParts =
    [
        new("5422acb9af1c889c16000029"), // Weapons
        new("5448e54d4bdc2dcc718b4568"), // Body armour
        new("57bef4c42459772e8d35a53b"), // Armoured equipment (helmets and their parts)
        new("5448e5284bdc2dcb718b4567")  // Rigs
    ];

    private static readonly MongoId[] EverydayKinds =
    [
        new("543be5664bdc2dd4348b4569"), // Meds
        new("543be6674bdc2df1348b4569"), // Food and drink
        new("5448fe124bdc2da5018b4567")  // Weapon mods, incl. magazines and sights
    ];

    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static RagfairConfig? _ragfairConfig;
    private static readonly ConcurrentDictionary<MongoId, QuantityTier> Tiers = new();

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, RagfairConfig ragfairConfig)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _ragfairConfig = ragfairConfig;
    }

    public static int Quantity(MongoId tpl, bool isPreset, int sptCount)
    {
        var count = RollQuantity(tpl, isPreset, sptCount);
        if (_config?.Mod.GeneratedOffers.ItemsPerOffer is not { Enabled: true } || isPreset || _itemHelper is null
            || _itemHelper.IsOfBaseclass(tpl, AmmoRound) || TierFor(tpl) is QuantityTier.Single
            || _itemHelper.IsOfBaseclasses(tpl, WithParts) || TierFor(tpl) is QuantityTier.Spt && _itemHelper.GetItem(tpl).Value?.Properties?.StackMaxSize > 1)
        {
            return count;
        }

        return Several(tpl, count, () => RollQuantity(tpl, isPreset, sptCount));
    }

    // How often the live flea has several of this item to an offer, when the captures say: one, or several of the kind's
    // usual amounts.
    private static int Several(MongoId tpl, int count, Func<int> reroll)
    {
        if (ItemPatterns.For(tpl)?.Several is not { } several)
        {
            return count;
        }

        if (Random.Shared.NextDouble() >= several)
        {
            return 1;
        }

        for (var tries = 0; count <= 1 && tries < 6; tries++)
        {
            count = reroll();
        }

        return Math.Max(2, count);
    }

    private static int RollQuantity(MongoId tpl, bool isPreset, int sptCount)
    {
        var settings = _config?.Mod.GeneratedOffers.ItemsPerOffer;
        if (settings is null || !settings.Enabled || isPreset || _itemHelper is null)
        {
            return sptCount;
        }

        // Flares share the ammo class, so tell them apart by calibre.
        if (_itemHelper.GetItem(tpl).Value?.Properties?.Caliber is { } caliber && FewAtATimeCalibers.Contains(caliber))
        {
            return Roll(settings.SignalFlares);
        }

        if (_itemHelper.IsOfBaseclass(tpl, AmmoBox))
        {
            return Roll(settings.AmmoBoxes);
        }

        // Loose rounds (flares are handled above): SPT's roll, or now and then a dumped heap.
        if (_itemHelper.IsOfBaseclass(tpl, AmmoRound))
        {
            return RollBulk(settings.AmmoDumps) ?? RollRounds(settings.AmmoRounds);
        }

        if (IsCommonMagazine(tpl))
        {
            return RollBulk(settings.Hoards) ?? Roll(settings.Magazines);
        }

        if (_itemHelper.IsOfBaseclass(tpl, Throwable))
        {
            return IsBulkGrenade(tpl) && RollBulk(settings.GrenadeBulk) is { } pile ? pile : RollWeighted(settings.GrenadeWeights);
        }

        if (_itemHelper.IsOfBaseclass(tpl, StimBase) && (RollBulk(settings.StimBatch) ?? RollBulk(settings.StimBulk)) is { } handful)
        {
            return handful;
        }

        // SPT lists masks and hats one to an offer, like armour (they're "armored equipment" to it). The ones with no
        // armour (balaclavas, shemaghs, caps, beanies) pile up in stashes, so now and then a few go up together.
        if (IsCosmetic(tpl))
        {
            return RollBulk(settings.CosmeticStacks) ?? 1;
        }

        return TierFor(tpl) switch
        {
            QuantityTier.Single => 1,
            QuantityTier.Few => Roll(settings.Few),
            QuantityTier.Stock => RollBulk(settings.Hoards) ?? Roll(settings.Stock),
            QuantityTier.Bulk => RollBulk(settings.Hoards) ?? Roll(settings.Bulk),
            _ => sptCount
        };
    }

    public static QuantityTier TierFor(MongoId tpl) => Tiers.GetOrAdd(tpl, Classify);

    private static readonly MongoId AmmoRound = new("5485a8684bdc2da71d8b4567");
    private static readonly MongoId MagazineBase = new("5448bc234bdc2d3c308b4569");
    private static readonly ConcurrentDictionary<MongoId, bool> CommonMagazines = new();

    // Any magazine that doesn't stack and isn't superrare (those stay one or a few, as before).
    private static bool IsCommonMagazine(MongoId tpl) => CommonMagazines.GetOrAdd(tpl, id =>
        _itemHelper!.IsOfBaseclass(id, MagazineBase)
        && _itemHelper.GetItem(id).Value?.Properties is { } props
        && props.StackMaxSize <= 1 && props.RarityPvE != "Superrare");

    private static readonly ConcurrentDictionary<MongoId, bool> Cosmetics = new();

    // A mask or hat with no armour: armour class 0 (they do have durability), nothing in it, and not superrare.
    private static bool IsCosmetic(MongoId tpl) => Cosmetics.GetOrAdd(tpl, id =>
        _itemHelper!.IsOfBaseclasses(id, [HeadwearBase, FaceCoverBase])
        && _itemHelper.GetItem(id).Value?.Properties is { } props
        && !(int.TryParse(props.ArmorClass?.ToString(), out var armorClass) && armorClass > 0)
        && props.Slots?.Any() != true && props.RarityPvE != "Superrare");

    // Cheap common barter goods get dumped by the stack, meds/food/mods a few at a time, anything rare
    // or bulky one at a time.
    private static QuantityTier Classify(MongoId tpl)
    {
        var item = _itemHelper!.GetItem(tpl).Value;
        var props = item?.Properties;
        if (props is null || props.StackMaxSize > 1
            || _itemHelper.IsOfBaseclasses(tpl, _ragfairConfig!.Dynamic.ShowAsSingleStack) && !_itemHelper.IsOfBaseclasses(tpl, SeveralAtATime))
        {
            return QuantityTier.Spt;
        }

        if (_config!.Mod.GeneratedOffers.ItemsPerOffer.ArmoredRigsSingle && FleaCategories.Find(item!, _itemHelper)?.Name == "gear.armoredRigs")
        {
            return QuantityTier.Single;
        }

        var cells = Math.Max(1, (int?)props.Width ?? 1) * Math.Max(1, (int?)props.Height ?? 1);
        var rarity = RarityOf(props);

        if (_itemHelper.IsOfBaseclasses(tpl, Stockpiled))
        {
            return QuantityTier.Bulk;
        }

        if (rarity != Rarity.SuperRare && cells <= 1 && _itemHelper.IsOfBaseclass(tpl, WeaponMod) && !_itemHelper.IsOfBaseclasses(tpl, NotHoardedParts))
        {
            return QuantityTier.Stock;
        }

        if (_itemHelper.IsOfBaseclass(tpl, BarterItem))
        {
            return rarity switch
            {
                Rarity.Common when cells <= 1 => QuantityTier.Bulk,
                _ when cells <= 2 => QuantityTier.Stock,
                _ => QuantityTier.Few
            };
        }

        if (_itemHelper.IsOfBaseclasses(tpl, EverydayKinds))
        {
            return rarity == Rarity.Common && cells <= 2 ? QuantityTier.Stock : QuantityTier.Few;
        }

        return QuantityTier.Few;
    }

    private enum Rarity { Common, Rare, SuperRare }

    // No rarity (often modded): treat as rare.
    private static Rarity RarityOf(TemplateItemProperties props)
    {
        return props.RarityPvE switch
        {
            "Common" => Rarity.Common,
            "Superrare" or "Not_exist" => Rarity.SuperRare,
            _ => Rarity.Rare
        };
    }

    private static readonly MongoId FoodBase = new("5448e8d04bdc2ddf718b4569");
    private static readonly MongoId DrinkBase = new("5448e8d64bdc2dce718b4568");

    // A used med, food, fuel, repair kit or key is always one per offer, packs too: nobody has a pile of AFAKs all at
    // 206/400. Before pricing, so a pack is priced as the single item it becomes. Whatever itemsPerOffer says.
    public static void OneIfUsed(SPTarkov.Server.Core.Models.Spt.Ragfair.CreateFleaOfferDetails details)
    {
        if (details.Creator != SPTarkov.Server.Core.Models.Enums.OfferCreator.FakePlayer || details.Items is not { Count: 1 } items
            || _itemHelper is null || details.Quantity <= 1 && !details.SellInOnePiece)
        {
            return;
        }

        var root = items[0];
        var props = _itemHelper.GetItem(root.Template).Value?.Properties;
        var used = root.Upd?.Key?.NumberOfUsages > 0 || props is not null && ResourceOf(root, props) is { } resource && resource.Left < resource.Max;
        // Live, a used one now and then goes up with others like it (a few 2/3 CALOK-Bs, a pile of empty fuel cans).
        if (used && Random.Shared.NextDouble() >= UsedSeveralChance(root, props))
        {
            details.Quantity = 1;
            details.SellInOnePiece = false;
        }
    }

    // Once used, meds, food, fuel and repair kits are one per offer. Full meds come in ones, or now and then a few
    // (fullMedWeights); full meds and drinks rarely in a big stack (fullStacks).
    public static void MatchCondition(SPTarkov.Server.Core.Models.Spt.Ragfair.CreateFleaOfferDetails details)
    {
        var settings = _config?.Mod.GeneratedOffers.ItemsPerOffer;
        if (details.Creator != SPTarkov.Server.Core.Models.Enums.OfferCreator.FakePlayer || details.SellInOnePiece
            || details.Items is not { Count: 1 } items || _itemHelper is null || settings is not { Enabled: true })
        {
            return;
        }

        var root = items[0];
        var props = _itemHelper.GetItem(root.Template).Value?.Properties;
        if (props is null)
        {
            return;
        }

        var medical = _itemHelper.IsOfBaseclass(root.Template, MedicalBase);
        var provisions = medical || _itemHelper.IsOfBaseclasses(root.Template, [FoodBase, DrinkBase]);
        var resource = ResourceOf(root, props);
        // Single-use meds and food (a bandage, a pack of crackers) are always full: they go like full ones.
        var maxUses = resource?.Max ?? 1;
        if (maxUses <= 1 && !provisions)
        {
            return;
        }

        // Used: one per offer (OneIfUsed), or as often as live several like it (a few 2/3 CALOK-Bs).
        if (maxUses > 1 && resource!.Value.Left < maxUses)
        {
            if (details.Quantity <= 1 && Random.Shared.NextDouble() < UsedSeveralChance(root, props))
            {
                details.Quantity = Math.Max(2, RollWeighted(settings.FullMedWeights));
            }

            return;
        }

        var big = !medical || maxUses > UsedListingsGate.FewUsesMax || IsSurgical(props);

        // Now and then a big stack: full meds or drinks someone stocked up on.
        if ((provisions ? RollBulk(settings.FullStacks) : null) is { } bigStack)
        {
            details.Quantity = Several(root.Template, bigStack, () => RollWeighted(settings.FullMedWeights));
            return;
        }

        if (provisions)
        {
            details.Quantity = Several(root.Template, RollWeighted(settings.FullMedWeights), () => RollWeighted(settings.FullMedWeights));
            return;
        }

        // Items with a live pattern already got its share of several (Quantity): a full fuel can goes up 2+ at a time
        // more often than not.
        if (details.Quantity > 1 && big && ItemPatterns.For(root.Template)?.Several is null)
        {
            details.Quantity = Random.Shared.NextDouble() < BigFullSeveralChance ? Math.Min(details.Quantity, 5) : 1;
        }
    }

    // Factory guns as found (ground loot), now and then several to an offer: someone farming a boss lists the haul.
    public static void StockGunStack(SPTarkov.Server.Core.Models.Spt.Ragfair.CreateFleaOfferDetails details)
    {
        var settings = _config?.Mod.GeneratedOffers.ItemsPerOffer;
        if (details.Creator != SPTarkov.Server.Core.Models.Enums.OfferCreator.FakePlayer || details.SellInOnePiece
            || settings is not { Enabled: true } || PresetOfferGate.TakeBuildKind() is not ("ground" or "traderflip"))
        {
            return;
        }

        // Only ever several of a gun at 100/100: worn ones each differ, so they can't share an offer.
        if (details.Items is not [{ Upd.Repairable: { } repairable } gun, ..]
            || repairable.Durability < repairable.MaxDurability
            || repairable.MaxDurability < (_itemHelper!.GetItem(gun.Template).Value?.Properties?.MaxDurability ?? 0))
        {
            details.Quantity = 1;
            return;
        }

        // A trader flip already rolled its chance when the gun was picked.
        if (PresetOfferGate.TakeBuildKind() == "traderflip")
        {
            details.Quantity = RollBulk(settings.TraderGunStacks with { Chance = 1 }) ?? 1;
            return;
        }

        if (RollBulk(settings.StockGunStacks) is { } count)
        {
            details.Quantity = count;
        }
    }

    // Now and then several of a helmet to an offer, only at max/max durability and only one that's easy to come by
    // (not superrare, or a trader sells it): spares from someone's stash.
    public static void HelmetStack(SPTarkov.Server.Core.Models.Spt.Ragfair.CreateFleaOfferDetails details)
    {
        var settings = _config?.Mod.GeneratedOffers.ItemsPerOffer;
        if (details.Creator != SPTarkov.Server.Core.Models.Enums.OfferCreator.FakePlayer || details.SellInOnePiece
            || settings is not { Enabled: true } || details.Items is not [{ } helmet, ..]
            || !_itemHelper!.IsOfBaseclass(helmet.Template, HeadwearBase))
        {
            return;
        }

        // Caps and hats have no armor: left as they are.
        var pieces = details.Items.Where(item => item.Upd?.Repairable is not null).ToList();
        if (pieces.Count == 0 || !pieces.Any(item => int.TryParse(_itemHelper.GetItem(item.Template).Value?.Properties?.ArmorClass?.ToString(), out var armorClass) && armorClass > 0))
        {
            return;
        }

        if (_itemHelper.GetItem(helmet.Template).Value?.Properties?.RarityPvE == "Superrare" && !BetterFlea.Prices.GunPricing.TraderSells(helmet.Template))
        {
            details.Quantity = 1;
            return;
        }

        var mint = pieces.All(item => item.Upd!.Repairable!.Durability >= item.Upd.Repairable.MaxDurability
            && item.Upd.Repairable.MaxDurability >= (_itemHelper.GetItem(item.Template).Value?.Properties?.MaxDurability ?? 0));
        details.Quantity = mint ? RollBulk(settings.HelmetStacks) ?? 1 : 1;
    }

    private static readonly MongoId HeadwearBase = new("5a341c4086f77401f2541505");
    private static readonly MongoId FaceCoverBase = new("5a341c4686f77469e155819e");
    private const double BigFullSeveralChance = 0.25;
    private static readonly MongoId MedicalBase = new("543be5664bdc2dd4348b4569");
    private static readonly MongoId FuelBase = new("5d650c3e815116009f6201d2");
    private static readonly MongoId RepairKitBase = new("616eb7aea207f41933308f46");

    // A used item only goes up several to an offer when they can all be the same: a small pool (2/3 CALOKs, 1/3
    // splints) or an empty fuel can. Six AFAKs all at 96/400 out of 400 possible amounts never happens.
    private const double SmallPoolMax = 10;

    private static double UsedSeveralChance(Item root, TemplateItemProperties? props)
    {
        if (props is null)
        {
            return 0;
        }

        var resource = ResourceOf(root, props);
        var poolMax = root.Upd?.Key is not null ? props.MaximumNumberOfUsage ?? 0 : resource?.Max ?? 0;
        var emptyFuel = _itemHelper!.IsOfBaseclass(root.Template, FuelBase) && resource is { Left: <= 0 };
        return poolMax <= SmallPoolMax || emptyFuel ? ItemPatterns.For(root.Template)?.UsedSeveral ?? 0 : 0;
    }

    private static (double Left, double Max)? ResourceOf(Item item, TemplateItemProperties props)
    {
        var upd = item.Upd;
        if (_itemHelper!.IsOfBaseclass(item.Template, MedicalBase) && (props.MaxHpResource ?? 0) > 0)
        {
            return (upd?.MedKit?.HpResource is { } hp ? MedQualityPatch.Usable(hp) : props.MaxHpResource!.Value, props.MaxHpResource!.Value);
        }

        if (_itemHelper.IsOfBaseclasses(item.Template, [FoodBase, DrinkBase]) && (props.MaxResource ?? 0) > 0)
        {
            return (upd?.FoodDrink?.HpPercent ?? props.MaxResource!.Value, props.MaxResource!.Value);
        }

        if (_itemHelper.IsOfBaseclass(item.Template, FuelBase) && (props.MaxResource ?? 0) > 0)
        {
            return (upd?.Resource?.Value ?? props.MaxResource!.Value, props.MaxResource!.Value);
        }

        if (_itemHelper.IsOfBaseclass(item.Template, RepairKitBase) && (props.MaxRepairResource ?? 0) > 0)
        {
            return (upd?.RepairKit?.Resource ?? props.MaxRepairResource!.Value, props.MaxRepairResource!.Value);
        }

        return null;
    }

    internal static bool IsSurgical(TemplateItemProperties props) =>
        props.EffectsDamage?.Keys.Any(effect => effect.ToString() == "DestroyedPart") == true;

    private static readonly MongoId StimBase = new("5448f3a64bdc2d60728b456a");

    private static readonly HashSet<MongoId> BulkGrenades =
    [
        new("5448be9a4bdc2dfd2f8b456a"), // RGD-5
        new("5710c24ad2720bc3458b45a3"), // F-1
        new("58d3db5386f77426186285a0"), // M67
        new("5a0c27731526d80618476ac4"), // Zarya
        new("5e32f56fcb6d5863cc5e5ee4"), // VOG-17
        new("5e340dcdcb6d5863cc5e5efb"), // VOG-25
        new("5a2a57cfc4a2826c6e06d44a"), // RDG-2B
        new("617aa4dd8166f034d57de9c5")  // M18
    ];

    // Plus any cheap common/rare grenade a mod adds.
    private static bool IsBulkGrenade(MongoId tpl) =>
        BulkGrenades.Contains(tpl)
        || _itemHelper!.GetItem(tpl).Value?.Properties is { } props && props.RarityPvE is "Common" or "Rare"
            && BuildQuality.HandbookPrice(tpl) is > 0 and <= 20_000;

    private static int? RollBulk(BulkOfferConfig bulk)
    {
        if (bulk.Chance <= 0 || Random.Shared.NextDouble() >= bulk.Chance)
        {
            return null;
        }

        var low = Math.Max(1, bulk.Min);
        var high = Math.Max(low, bulk.Max);
        // As many 10-30s as 30-90s: big piles get rarer the bigger they are.
        return Math.Min(high, (int)Math.Floor(low * Math.Pow((high + 1.0) / low, Random.Shared.NextDouble())));
    }

    // Loose rounds, from a handful left over to a stash of thousands. Often a round number or full stacks.
    internal static int RollRounds(AmmoRoundsConfig settings)
    {
        var normal = Math.Sqrt(-2 * Math.Log(1 - Random.Shared.NextDouble())) * Math.Cos(2 * Math.PI * Random.Shared.NextDouble());
        var rounds = Math.Max(1, settings.Typical) * Math.Exp(Math.Clamp(settings.Spread, 0, 4) * normal);
        var step = rounds >= 1000 ? 100 : rounds >= 200 ? 20 : rounds >= 15 ? 10 : 1;
        if (Random.Shared.NextDouble() < 0.5)
        {
            rounds = Math.Round(rounds / step) * step;
        }

        return (int)Math.Clamp(Math.Round(rounds), 1, Math.Max(1, settings.Max));
    }

    internal static int RollWeighted(IReadOnlyList<double> weights)
    {
        var total = weights.Sum(w => Math.Max(0, w));
        if (total <= 0)
        {
            return 1;
        }

        var roll = Random.Shared.NextDouble() * total;
        for (var i = 0; i < weights.Count; i++)
        {
            roll -= Math.Max(0, weights[i]);
            if (roll < 0)
            {
                return i + 1;
            }
        }

        return weights.Count;
    }

    internal static int Roll(QuantityProfile profile)
    {
        if (Random.Shared.NextDouble() < profile.Single)
        {
            return 1;
        }

        var total = 0.0;
        var weight = 1.0;
        for (var count = 1; count <= profile.Max; count++)
        {
            total += weight;
            weight *= profile.Falloff;
        }

        var roll = Random.Shared.NextDouble() * total;
        weight = 1.0;
        for (var count = 1; count < profile.Max; count++)
        {
            roll -= weight;
            if (roll < 0)
            {
                return count;
            }

            weight *= profile.Falloff;
        }

        return profile.Max;
    }
}

public class OfferQuantityPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairServerHelper).GetMethod(
            nameof(RagfairServerHelper.CalculateDynamicStackCount),
            BindingFlags.Instance | BindingFlags.Public)!;
    }

    [PatchPostfix]
    public static void Postfix(MongoId tplId, bool isPreset, ref int __result)
    {
        __result = OfferQuantityGate.Quantity(tplId, isPreset, __result);
    }
}
