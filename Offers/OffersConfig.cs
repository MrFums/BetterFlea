using System.Text.Json;
using System.Text.Json.Serialization;

namespace BetterFlea.Offers;

public record GeneratedOffersConfig
{
    [JsonPropertyName("listings")]
    public ListingsConfig Listings { get; set; } = new();

    [JsonPropertyName("offerCurrency")]
    public OfferCurrencyConfig OfferCurrency { get; set; } = new();

    [JsonPropertyName("presets")]
    public PresetOffersConfig Presets { get; set; } = new();

    [JsonPropertyName("offerExpiry")]
    public OfferExpiryConfig OfferExpiry { get; set; } = new();

    [JsonPropertyName("itemsPerOffer")]
    public OfferQuantityConfig ItemsPerOffer { get; set; } = new();

    [JsonPropertyName("usedItems")]
    public UsedListingsConfig UsedItems { get; set; } = new();

    [JsonPropertyName("armor")]
    public ArmorOffersConfig Armor { get; set; } = new();

    [JsonPropertyName("barterOffers")]
    public BarterOffersConfig BarterOffers { get; set; } = new();

    [JsonPropertyName("packs")]
    public PackOffersConfig Packs { get; set; } = new();

    [JsonPropertyName("sellerRating")]
    public SellerRatingConfig SellerRating { get; set; } = new();

    [JsonPropertyName("sellerBadges")]
    public SellerBadgesConfig SellerBadges { get; set; } = new();

    [JsonPropertyName("regularSellers")]
    public RegularSellersConfig RegularSellers { get; set; } = new();

    [JsonPropertyName("marketEvents")]
    public MarketEventsConfig MarketEvents { get; set; } = new();

    [JsonPropertyName("simulatedSales")]
    public SimulatedSalesConfig SimulatedSales { get; set; } = new();

    [JsonPropertyName("playerGuns")]
    public PlayerGunsConfig PlayerGuns { get; set; } = new();

    [JsonPropertyName("moddedParts")]
    public ModdedPartsConfig ModdedParts { get; set; } = new();

    [JsonPropertyName("soldBeforeYouChance")]
    public double SoldBeforeYouChance { get; set; } = 0.05;

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Unknown { get; set; }
}

public record ListingsConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("multiplier")]
    public double Multiplier { get; set; } = 1.5;

    // How uneven the counts are from item to item: 0 = an item's kind and rarity decide, 1 = some get many times more.
    [JsonPropertyName("popularitySpread")]
    public double PopularitySpread { get; set; } = 0.6;

    // Each item as the live flea has it: how listed it is, how often used, how much is left, several to an offer.
    [JsonPropertyName("itemPatterns")]
    public bool ItemPatterns { get; set; } = true;

    [JsonPropertyName("currencyMultiplier")]
    public double CurrencyMultiplier { get; set; } = 0.02;

    [JsonPropertyName("categoryMultipliers")]
    public Dictionary<string, double> CategoryMultipliers { get; set; } = new()
    {
        ["ammo.ammoBoxes"] = 10,
        ["ammo.rounds"] = 0.56,
        ["gear.armbands"] = 2.35,
        ["gear.armorPlates"] = 1.625,
        ["gear.armoredRigs"] = 2.15,
        ["gear.backpacks"] = 2.025,
        ["gear.bodyArmor"] = 2.1,
        ["gear.chestRigs"] = 1.4,
        ["gear.containers"] = 2,
        ["gear.eyewear"] = 1.4,
        ["gear.faceCovers"] = 2.125,
        ["gear.headphones"] = 2.05,
        ["gear.headwear"] = 1.9,
        ["gear.helmetAttachments"] = 1.9,
        ["keys.keycards"] = 0.91,
        ["keys.markedKeys"] = 1.04,
        ["keys.mechanicalKeys"] = 1.07,
        ["medical.bandagesAndSplints"] = 1.99,
        ["medical.medkits"] = 2.6,
        ["medical.painkillers"] = 1.87,
        ["medical.stimulants"] = 2.43,
        ["other.barterItems"] = 1.92,
        ["other.foodAndDrink"] = 2.59,
        ["other.maps"] = 0.68,
        ["other.posters"] = 1.91,
        ["other.specialEquipment"] = 0.97,
        ["weaponParts.magazines"] = 0.39,
        ["weaponParts.otherParts"] = 0.34,
        ["weaponParts.sights"] = 0.36,
        ["weaponParts.suppressors"] = 0.38,
        ["weapons.guns"] = 1.15,
        ["weapons.melee"] = 1.13,
        ["weapons.throwables"] = 1.28
    };

    [JsonPropertyName("minimumOffers")]
    public Dictionary<string, int> MinimumOffers { get; set; } = new()
    {
        ["all"] = 8,
        ["weapons.guns"] = 20,
        // Gear 2.5 times the usual minimum, with its multipliers: the flea looked short of gear (user, 16 Dec 2026).
        ["gear.armbands"] = 20,
        ["gear.armorPlates"] = 20,
        ["gear.armoredRigs"] = 20,
        ["gear.backpacks"] = 20,
        ["gear.bodyArmor"] = 20,
        ["gear.chestRigs"] = 20,
        ["gear.containers"] = 20,
        ["gear.eyewear"] = 20,
        ["gear.faceCovers"] = 20,
        ["gear.headphones"] = 20,
        ["gear.headwear"] = 20,
        ["gear.helmetAttachments"] = 20
    };

    [JsonPropertyName("superrareMinimumOffers")]
    public Dictionary<string, int> SuperrareMinimumOffers { get; set; } = new()
    {
        ["all"] = 3
    };

    [JsonPropertyName("rarityMultipliers")]
    public Dictionary<string, double> RarityMultipliers { get; set; } = new()
    {
        ["Common"] = 0.8,
        ["Rare"] = 1,
        ["Superrare"] = 1.25
    };

    [JsonPropertyName("onDemand")]
    public OnDemandOffersConfig OnDemand { get; set; } = new();
}

public record PlayerGunsConfig
{
    [JsonPropertyName("savedBuildChance")]
    public double SavedBuildChance { get; set; } = 0.003;

    [JsonPropertyName("lostGunChance")]
    public double LostGunChance { get; set; } = 0.35;

    [JsonPropertyName("lostGunMinMinutes")]
    public double LostGunMinMinutes { get; set; } = 5;

    [JsonPropertyName("lostGunMaxMinutes")]
    public double LostGunMaxMinutes { get; set; } = 30;

    [JsonPropertyName("killerAsSeller")]
    public bool KillerAsSeller { get; set; } = true;

    [JsonPropertyName("scopeStripChance")]
    public double ScopeStripChance { get; set; } = 0.3;

    [JsonPropertyName("suppressorStripChance")]
    public double SuppressorStripChance { get; set; } = 0.25;
}

public record OnDemandOffersConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("startShare")]
    public double StartShare { get; set; } = 0.15;

    [JsonPropertyName("minStartOffers")]
    public int MinStartOffers { get; set; } = 3;

    [JsonPropertyName("keepPages")]
    public int KeepPages { get; set; } = 4;

    [JsonPropertyName("keepSeconds")]
    public double KeepSeconds { get; set; } = 120;

    // Older configs had keepMinutes.
    [JsonPropertyName("keepMinutes")]
    public double? KeepMinutes
    {
        get => null;
        set
        {
            if (value is { } minutes)
            {
                KeepSeconds = minutes * 60;
            }
        }
    }

    [JsonPropertyName("maxExtraOffers")]
    public int MaxExtraOffers { get; set; } = 15000;

    [JsonPropertyName("maxItemsPerSearch")]
    public int MaxItemsPerSearch { get; set; } = 400;
}

public record WeaponTierConfig
{
    [JsonPropertyName("weight")]
    public double Weight { get; set; } = 1;

    [JsonPropertyName("dearWeight")]
    public double? DearWeight { get; set; }

    [JsonPropertyName("magazine")]
    public double Magazine { get; set; } = 0.5;

    [JsonPropertyName("scope")]
    public double Scope { get; set; } = 0.5;

    [JsonPropertyName("muzzle")]
    public double Muzzle { get; set; } = 0.5;

    [JsonPropertyName("suppressor")]
    public double Suppressor { get; set; } = 0.3;

    [JsonPropertyName("stock")]
    public double Stock { get; set; } = 0.5;

    [JsonPropertyName("grip")]
    public double Grip { get; set; } = 0.5;

    [JsonPropertyName("other")]
    public double Other { get; set; } = 0.5;

    [JsonPropertyName("factory")]
    public double Factory { get; set; } = 0.5;

    [JsonPropertyName("barrelSwap")]
    public double BarrelSwap { get; set; } = 0.3;

    [JsonPropertyName("stripMin")]
    public int StripMin { get; set; }

    [JsonPropertyName("stripMax")]
    public int StripMax { get; set; } = 2;

    [JsonPropertyName("statFocus")]
    public double StatFocus { get; set; } = 1;

    [JsonPropertyName("colourMatch")]
    public double ColourMatch { get; set; } = 0.5;

    [JsonPropertyName("bestOf")]
    public int BestOf { get; set; } = 1;

    [JsonPropertyName("goodMagazineChance")]
    public double GoodMagazineChance { get; set; } = 0.02;
}

public record ArmorOffersConfig
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Unknown { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("plates")]
    public ArmorPlateMixConfig Plates { get; set; } = new();

    [JsonPropertyName("rigPlates")]
    public ArmorPlateMixConfig RigPlates { get; set; } = new() { Both = 0.24, FrontOnly = 0.03, BackOnly = 0.02, None = 0.71 };

    [JsonPropertyName("rigDamage")]
    public double RigDamage { get; set; } = 0.25;

    [JsonPropertyName("mixedClassChance")]
    public double MixedClassChance { get; set; } = 0.2;

    [JsonPropertyName("class3Chance")]
    public double Class3Chance { get; set; } = 0.15;

    [JsonPropertyName("sidePlateChance")]
    public double SidePlateChance { get; set; } = 0.29;

    [JsonPropertyName("bestKitChance")]
    public double BestKitChance { get; set; } = 0.05;

    [JsonPropertyName("flippedDownChance")]
    public double FlippedDownChance { get; set; } = 0.3;

    // A helmet comes with an attachment on it (a Bastion's armor plate, a shroud), as its last owner had it.
    [JsonPropertyName("helmetAttachmentChance")]
    public double HelmetAttachmentChance { get; set; } = 0.2;

    // A helmet that normally has a face shield (Killa's, an Altyn) is listed without it, and priced to match.
    [JsonPropertyName("noFaceShieldChance")]
    public double NoFaceShieldChance { get; set; } = 0.25;

    // Of those, this share are priced as if the face shield were still on (a seller hoping nobody looks).
    [JsonPropertyName("noFaceShieldScamChance")]
    public double NoFaceShieldScamChance { get; set; } = 0.1;

    // A helmet that comes without a face shield (an Altyn, a Rys-T, a FAST) is listed with one that fits it.
    [JsonPropertyName("faceShieldChance")]
    public double FaceShieldChance { get; set; } = 0.2;

    // Helmets are rarely badly damaged.
    // 1 = like the rest, 0 = never badly damaged.
    [JsonPropertyName("helmetDamage")]
    public double HelmetDamage { get; set; } = 0.6;

    // A helmet a boss or guard can wear sometimes comes off one: good max, low current (they were shot to death).
    [JsonPropertyName("bossHelmetChance")]
    public double BossHelmetChance { get; set; } = 0.25;

    // A piece repaired down (lower max) now and then has a repair kit bonus (the gold background). Very rare.
    [JsonPropertyName("repairBuffChance")]
    public double RepairBuffChance { get; set; } = 0.02;

    [JsonPropertyName("conditionByRarity")]
    public Dictionary<string, ArmorConditionWeights> ConditionByRarity { get; set; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Common"] = new() { Mint = 0.42, Worn = 0.33, Destroyed = 0.23, Obliterated = 0.02 },
        ["Rare"] = new() { Mint = 0.43, Worn = 0.33, Destroyed = 0.22, Obliterated = 0.02 },
        ["Superrare"] = new() { Mint = 0.51, Worn = 0.27, Destroyed = 0.2, Obliterated = 0.02 }
    };
}

public record ArmorPlateMixConfig
{
    [JsonPropertyName("both")]
    public double Both { get; set; } = 0.3;

    [JsonPropertyName("frontOnly")]
    public double FrontOnly { get; set; } = 0.09;

    [JsonPropertyName("backOnly")]
    public double BackOnly { get; set; } = 0.02;

    [JsonPropertyName("none")]
    public double None { get; set; } = 0.59;
}

public record ArmorConditionWeights
{
    [JsonPropertyName("mint")]
    public double Mint { get; set; } = 0.35;

    [JsonPropertyName("worn")]
    public double Worn { get; set; } = 0.45;

    [JsonPropertyName("destroyed")]
    public double Destroyed { get; set; } = 0.12;

    [JsonPropertyName("obliterated")]
    public double Obliterated { get; set; } = 0.08;
}

public record BuildStylesConfig
{
    [JsonPropertyName("ergo")]
    public double Ergo { get; set; } = 0.45;

    [JsonPropertyName("hybrid")]
    public double Hybrid { get; set; } = 0.4;

    [JsonPropertyName("recoil")]
    public double Recoil { get; set; } = 0.15;
}

public record PresetOffersConfig
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Unknown { get; set; }

    [JsonPropertyName("showCustomBuilds")]
    public bool ShowCustomBuilds { get; set; } = true;

    [JsonPropertyName("customBuildChance")]
    public double CustomBuildChance { get; set; } = 0.15;

    [JsonPropertyName("randomBuildChance")]
    public double RandomBuildChance { get; set; } = 1.0;

    [JsonPropertyName("stripped")]
    public WeaponTierConfig Stripped { get; set; } = new() { Weight = 0.21, DearWeight = 0.06, Magazine = 0.2, Scope = 0, Muzzle = 0.05, Suppressor = 0.02, Stock = 0.3, Grip = 0.3, Other = 0.2, Factory = 0.7, BarrelSwap = 0.1, StripMin = 4, StripMax = 5, StatFocus = 0, ColourMatch = 0, BestOf = 1, GoodMagazineChance = 0.02 };

    [JsonPropertyName("stock")]
    public WeaponTierConfig Stock { get; set; } = new() { Weight = 0.22, DearWeight = 0.12, Magazine = 0.5, Scope = 0.1, Muzzle = 0.2, Suppressor = 0.1, Stock = 0.9, Grip = 0.8, Other = 0.6, Factory = 0.85, BarrelSwap = 0.05, StripMin = 0, StripMax = 1, StatFocus = 0.5, ColourMatch = 0.2, BestOf = 1, GoodMagazineChance = 0.03 };

    [JsonPropertyName("found")]
    public WeaponTierConfig Found { get; set; } = new() { Weight = 0.3, Magazine = 0.6, Scope = 0.85, Muzzle = 0.45, Suppressor = 0.4, Stock = 0.8, Grip = 0.85, Other = 0.85, Factory = 0.16, BarrelSwap = 0.4, StripMin = 0, StripMax = 2, StatFocus = 1.5, ColourMatch = 0.6, BestOf = 1, GoodMagazineChance = 0.22 };

    [JsonPropertyName("modded")]
    public WeaponTierConfig Modded { get; set; } = new() { Weight = 0.28, DearWeight = 0.52, Magazine = 0.85, Scope = 0.9, Muzzle = 0.6, Suppressor = 0.8, Stock = 0.9, Grip = 0.95, Other = 0.88, Factory = 0.1, BarrelSwap = 0.9, StripMin = 0, StripMax = 0, StatFocus = 4, ColourMatch = 0.95, BestOf = 3, GoodMagazineChance = 0.5 };

    [JsonPropertyName("broken")]
    public WeaponTierConfig Broken { get; set; } = new() { Weight = 0.16, Magazine = 0, Scope = 0, Muzzle = 0.1, Suppressor = 0.05, Stock = 0.5, Grip = 0.5, Other = 0.4, Factory = 0.7, BarrelSwap = 0.15, StripMin = 1, StripMax = 4, StatFocus = 0, ColourMatch = 0, BestOf = 1 };

    [JsonPropertyName("gutted")]
    public WeaponTierConfig Gutted { get; set; } = new() { Weight = 0.04, Magazine = 0, Scope = 0, Muzzle = 0, Suppressor = 0, Stock = 0.5, Grip = 0.3, Other = 0.2, Factory = 0.8, BarrelSwap = 0.1, StripMin = 0, StripMax = 0, StatFocus = 0, ColourMatch = 0, BestOf = 1 };

    [JsonPropertyName("budget")]
    public WeaponTierConfig Budget { get; set; } = new() { Weight = 0.32, DearWeight = 0.25, Magazine = 0.7, Scope = 0.9, Muzzle = 0.4, Suppressor = 0.25, Stock = 0.9, Grip = 0.8, Other = 0.7, Factory = 0.15, BarrelSwap = 0.3, StripMin = 0, StripMax = 0, StatFocus = 2.5, ColourMatch = 0.3, BestOf = 2, GoodMagazineChance = 0 };

    [JsonPropertyName("ground")]
    public WeaponTierConfig Ground { get; set; } = new() { Weight = 0.65, DearWeight = 0.55, Magazine = 0.91 };

    [JsonPropertyName("loadedMagazineChance")]
    public double LoadedMagazineChance { get; set; } = 0.38;

    [JsonPropertyName("metaBuildChance")]
    public double MetaBuildChance { get; set; } = 0.3;

    [JsonPropertyName("lootedBuildChance")]
    public double LootedBuildChance { get; set; } = 0.2;

    [JsonPropertyName("buildDealChance")]
    public double BuildDealChance { get; set; } = 0.05;

    [JsonPropertyName("buildDealMinDiscount")]
    public double BuildDealMinDiscount { get; set; } = 0.2;

    [JsonPropertyName("buildDealMaxDiscount")]
    public double BuildDealMaxDiscount { get; set; } = 0.35;

    // A rarer, deeper deal than a build deal.
    [JsonPropertyName("buildStealChance")]
    public double BuildStealChance { get; set; } = 0.01;

    [JsonPropertyName("buildStealMinDiscount")]
    public double BuildStealMinDiscount { get; set; } = 0.4;

    [JsonPropertyName("buildStealMaxDiscount")]
    public double BuildStealMaxDiscount { get; set; } = 0.6;

    // Near-stock offers on top of a gun's others: the factory gun, now and then with a cheap sight or no magazine.
    [JsonPropertyName("nearStockMin")]
    public int NearStockMin { get; set; } = 3;

    [JsonPropertyName("nearStockMax")]
    public int NearStockMax { get; set; } = 10;

    // A seller who forgot the scope was on it: the build priced as if it weren't.
    [JsonPropertyName("forgotScopeChance")]
    public double ForgotScopeChance { get; set; } = 0.007;

    [JsonPropertyName("buildStyles")]
    public BuildStylesConfig BuildStyles { get; set; } = new();

    [JsonPropertyName("brokenMaxParts")]
    public int BrokenMaxParts { get; set; } = 3;

    [JsonPropertyName("brokenPriceBias")]
    public double BrokenPriceBias { get; set; } = 2;

    [JsonPropertyName("maxTacticalDevices")]
    public int MaxTacticalDevices { get; set; } = 2;

    [JsonPropertyName("comboTacticalWeight")]
    public double ComboTacticalWeight { get; set; } = 2;

    [JsonPropertyName("laserLightChance")]
    public double LaserLightChance { get; set; } = 0.35;

    [JsonPropertyName("extraTacticalChance")]
    public double ExtraTacticalChance { get; set; } = 0.05;

    [JsonPropertyName("emptyMountChance")]
    public double EmptyMountChance { get; set; } = 0.3;

    [JsonPropertyName("emptyRingsChance")]
    public double EmptyRingsChance { get; set; } = 0.2;

    [JsonPropertyName("maxAttachmentDepth")]
    public int MaxAttachmentDepth { get; set; } = 5;

    [JsonPropertyName("backupSightChance")]
    public double BackupSightChance { get; set; } = 0.25;

    [JsonPropertyName("tanBuildChance")]
    public double TanBuildChance { get; set; } = 0.15;
}

public record OfferExpiryConfig
{
    [JsonPropertyName("minMinutes")]
    public int MinMinutes { get; set; } = 360;

    [JsonPropertyName("maxMinutes")]
    public int MaxMinutes { get; set; } = 7200;

    // How long people list for, in hours, by weight. Live, nearly everyone picks 12 or 24. Empty = any time from
    // minMinutes to maxMinutes.
    [JsonPropertyName("hours")]
    public Dictionary<string, double> Hours { get; set; } = new() { ["12"] = 1 };

    // A big stack (this many or more of an item that doesn't stack) is often listed for days, up to maxMinutes.
    // Each item (or full stack of rounds) after the first adds this many hours, up to maxMinutes.
    [JsonPropertyName("hoursPerExtraItem")]
    public double HoursPerExtraItem { get; set; } = 3;

    [JsonPropertyName("longStackMin")]
    public int LongStackMin { get; set; } = 10;

    [JsonPropertyName("longChance")]
    public double LongChance { get; set; } = 0;

    // How fresh offers are when found. 1 = anywhere in their time, higher = most just listed, so few show the red
    // "under 10 hours" time. Deals are fresher still, overpriced offers older.
    [JsonPropertyName("freshness")]
    public double Freshness { get; set; } = 20;
}

public record PackOffersConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("chancePercent")]
    public int ChancePercent { get; set; } = 0;

    [JsonPropertyName("min")]
    public int Min { get; set; } = 2;

    [JsonPropertyName("max")]
    public int Max { get; set; } = 10;

    [JsonPropertyName("scamChance")]
    public double ScamChance { get; set; } = 0.6;

    [JsonPropertyName("hugeChance")]
    public double HugeChance { get; set; } = 0.02;

    [JsonPropertyName("hugeMin")]
    public int HugeMin { get; set; } = 50;

    [JsonPropertyName("hugeMax")]
    public int HugeMax { get; set; } = 80;
}

public record BarterOffersConfig
{
    [JsonPropertyName("chance")]
    public double Chance { get; set; } = 0;

    [JsonPropertyName("valueMin")]
    public double ValueMin { get; set; } = 0.85;

    [JsonPropertyName("valueMax")]
    public double ValueMax { get; set; } = 0.97;

    // true = a player's barter offer only takes found in raid items as payment.
    [JsonPropertyName("firOnly")]
    public bool FirOnly { get; set; } = false;

    // With firOnly on, true = trader barters too, on the Flea Market and on the trader's own screen.
    [JsonPropertyName("firOnlyTraderBarters")]
    public bool FirOnlyTraderBarters { get; set; } = false;

    // Share of barter offers that want PMC dogtags of a level or higher (mostly 15 and up), as on live. Only offers
    // worth dogtagMinRoubles or more. 0 = never.
    [JsonPropertyName("dogtagChance")]
    public double DogtagChance { get; set; } = 0.25;

    [JsonPropertyName("dogtagMinRoubles")]
    public double DogtagMinRoubles { get; set; } = 25000;
}

public record SellerRatingConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("min")]
    public double Min { get; set; } = 2;

    [JsonPropertyName("max")]
    public double Max { get; set; } = 500;

    // A few sellers are far above max (live: 522 up to 2,893, seldom): mostly flippers and bulk sellers.
    [JsonPropertyName("topMax")]
    public double TopMax { get; set; } = 10000;

    [JsonPropertyName("topChance")]
    public double TopChance { get; set; } = 0.01;

    [JsonPropertyName("topBulkChance")]
    public double TopBulkChance { get; set; } = 0.06;

    [JsonPropertyName("everydayMax")]
    public double EverydayMax { get; set; } = 100;

    [JsonPropertyName("regularChance")]
    public double RegularChance { get; set; } = 0.25;

    [JsonPropertyName("flipperChance")]
    public double FlipperChance { get; set; } = 0.65;

    [JsonPropertyName("newSellerChance")]
    public double NewSellerChance { get; set; } = 0.05;
}

public record SellerBadgesConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("edgeOfDarknessChance")]
    public double EdgeOfDarknessChance { get; set; } = 0.15;

    [JsonPropertyName("unheardChance")]
    public double UnheardChance { get; set; } = 0.3;

    [JsonPropertyName("specialChance")]
    public double SpecialChance { get; set; } = 0.001;
}

// Market events (Prices.MarketEvents): now and then a part of the market moves for a few hours.
public record MarketEventsConfig
{
    // Off unless the admin or the Chaos style turns it on.
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    // Chance per hour that a new event starts (while fewer than maxActive are on). 0.1 = about one every ten hours.
    [JsonPropertyName("chancePerHour")]
    public double ChancePerHour { get; set; } = 0.1;

    [JsonPropertyName("maxActive")]
    public int MaxActive { get; set; } = 2;

    [JsonPropertyName("minHours")]
    public double MinHours { get; set; } = 3;

    [JsonPropertyName("maxHours")]
    public double MaxHours { get; set; } = 10;

    // Size of the price swings: 1 = as listed, 0.5 = half, 2 = double.
    [JsonPropertyName("strength")]
    public double Strength { get; set; } = 1;

    // Events that never happen, by id (gpu-crash, gpu-rush, med-shortage, stim-dump, ammo-shortage, fuel-crisis,
    // key-hype, hideout-rush, valuables-dump, electronics-flood, gunsmith-weekend, armour-panic, food-shortage,
    // flea-sale, inflation).
    [JsonPropertyName("disabled")]
    public List<string> Disabled { get; set; } = new();
}

// Sellers who stay around (RegularSellers).
public record RegularSellersConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    // How many regulars there are.
    [JsonPropertyName("count")]
    public int Count { get; set; } = 30;

    // Chance an offer of something a regular deals in is theirs.
    [JsonPropertyName("chance")]
    public double Chance { get; set; } = 0.08;
}

public record SimulatedSalesConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("everyMinutes")]
    public double EveryMinutes { get; set; } = 5;

    [JsonPropertyName("normalSellChancePerHour")]
    public double NormalSellChancePerHour { get; set; } = 0.04;

    // The cheapest few offers of every item sell at this chance per hour for an everyday item (less for dear or rare
    // ones, more for busy ones) and are relisted fresh, so the market keeps moving while nobody looks. 0 = off.
    [JsonPropertyName("topSellChancePerHour")]
    public double TopSellChancePerHour { get; set; } = 0.5;

    [JsonPropertyName("dealSpeedup")]
    public double DealSpeedup { get; set; } = 20;

    // An offer 10% or more under normal is bought by someone else this long after it appears (random between).
    [JsonPropertyName("dealGoneMinMinutes")]
    public double DealGoneMinMinutes { get; set; } = 1;

    [JsonPropertyName("dealGoneMaxMinutes")]
    public double DealGoneMaxMinutes { get; set; } = 6;
}

public record OfferCurrencyConfig
{
    [JsonPropertyName("roubles")]
    public double Roubles { get; set; } = 96.8;

    [JsonPropertyName("dollars")]
    public double Dollars { get; set; } = 2.4;

    [JsonPropertyName("euros")]
    public double Euros { get; set; } = 0.8;
}

public record OfferQuantityConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("armoredRigsSingle")]
    public bool ArmoredRigsSingle { get; set; } = true;

    [JsonPropertyName("bulk")]
    public QuantityProfile Bulk { get; set; } = new() { Single = 0.4, Max = 35, Falloff = 0.8 };

    [JsonPropertyName("stock")]
    public QuantityProfile Stock { get; set; } = new() { Single = 0.5, Max = 12, Falloff = 0.8 };

    [JsonPropertyName("few")]
    public QuantityProfile Few { get; set; } = new() { Single = 0.75, Max = 10, Falloff = 0.7 };

    [JsonPropertyName("signalFlares")]
    public QuantityProfile SignalFlares { get; set; } = new() { Max = 2, Falloff = 0.1 };

    [JsonPropertyName("ammoBoxes")]
    public QuantityProfile AmmoBoxes { get; set; } = new() { Single = 0.7, Max = 8, Falloff = 0.7 };

    // Empty magazines: spares get cleared out by the handful, often 5 or 10 at once. Superrare ones stay "few".
    [JsonPropertyName("magazines")]
    public QuantityProfile Magazines { get; set; } = new() { Single = 0.3, Max = 10, Falloff = 0.8 };

    // Loose rounds keep SPT's own roll (10-600% of a stack: up to about 360). Now and then someone dumps a heap.
    [JsonPropertyName("ammoRounds")]
    public AmmoRoundsConfig AmmoRounds { get; set; } = new();

    [JsonPropertyName("hoards")]
    public BulkOfferConfig Hoards { get; set; } = new() { Chance = 0.07, Min = 10, Max = 150 };

    [JsonPropertyName("ammoDumps")]
    public BulkOfferConfig AmmoDumps { get; set; } = new() { Chance = 0, Min = 600, Max = 2000 };

    [JsonPropertyName("grenadeWeights")]
    public List<double> GrenadeWeights { get; set; } = [19, 10, 8, 6, 10, 5, 4, 3, 2, 9];

    [JsonPropertyName("grenadeBulk")]
    public BulkOfferConfig GrenadeBulk { get; set; } = new() { Chance = 0.42, Min = 10, Max = 300 };

    [JsonPropertyName("stimBulk")]
    public BulkOfferConfig StimBulk { get; set; } = new() { Chance = 0.45, Min = 2, Max = 12 };

    // Rarely someone sells off a whole batch of one stim they had stored (a dozen Propitals).
    [JsonPropertyName("stimBatch")]
    public BulkOfferConfig StimBatch { get; set; } = new() { Chance = 0.15, Min = 12, Max = 150 };

    [JsonPropertyName("fullMedWeights")]
    public List<double> FullMedWeights { get; set; } = [45, 14, 8, 5, 11, 3, 2, 2, 1, 6];

    // Now and then someone dumps a big stack of full meds or drinks (an IFAK x30, water x31).
    [JsonPropertyName("fullStacks")]
    public BulkOfferConfig FullStacks { get; set; } = new() { Chance = 0.12, Min = 10, Max = 120 };

    // Factory guns as found (ground loot) now and then several to an offer: people farming a boss list their haul.
    [JsonPropertyName("stockGunStacks")]
    public BulkOfferConfig StockGunStacks { get; set; } = new() { Chance = 0.12, Min = 2, Max = 6 };

    // A trader's gun bought to flip: the exact factory gun at full durability, several to an offer. Chance per offer of
    // a gun a trader sells.
    // Helmets that are easy to come by (not superrare, or a trader sells them) now and then several to an offer, only
    // at max/max durability. Chance per such offer.
    [JsonPropertyName("helmetStacks")]
    public BulkOfferConfig HelmetStacks { get; set; } = new() { Chance = 0.05, Min = 2, Max = 5 };

    [JsonPropertyName("cosmeticStacks")]
    public BulkOfferConfig CosmeticStacks { get; set; } = new() { Chance = 0.15, Min = 2, Max = 5 };

    [JsonPropertyName("traderGunStacks")]
    public BulkOfferConfig TraderGunStacks { get; set; } = new() { Chance = 0.02, Min = 2, Max = 5 };
}

public record BulkOfferConfig
{
    [JsonPropertyName("chance")]
    public double Chance { get; set; }

    [JsonPropertyName("min")]
    public int Min { get; set; } = 2;

    [JsonPropertyName("max")]
    public int Max { get; set; } = 2;
}

public record AmmoRoundsConfig
{
    // Half the offers have fewer rounds than this, half more.
    [JsonPropertyName("typical")]
    public int Typical { get; set; } = 115;

    // 0 = always typical. 2 = from a handful to many thousands.
    [JsonPropertyName("spread")]
    public double Spread { get; set; } = 2.1;

    [JsonPropertyName("max")]
    public int Max { get; set; } = 25000;
}

public record QuantityProfile
{
    // Chance the offer is just one, before max and falloff.
    [JsonPropertyName("single")]
    public double Single { get; set; }

    [JsonPropertyName("max")]
    public int Max { get; set; } = 10;

    [JsonPropertyName("falloff")]
    public double Falloff { get; set; } = 0.7;
}

public record UsedListingsConfig
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Unknown { get; set; }

    // true = every generated offer in perfect condition, armour too. Lost guns, players and traders aren't touched.
    [JsonPropertyName("fullCondition")]
    public bool FullCondition { get; set; }

    [JsonPropertyName("keys")]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public KeyListingSettings Keys { get; set; } = new()
    {
        UsedChance = 0.3, UsesLeftFalloff = 0.7, OneUsePricePercent = 25,
        UsedChanceByRarity = new(StringComparer.OrdinalIgnoreCase) { ["Common"] = 0.5, ["Rare"] = 1, ["Superrare"] = 2 }
    };

    [JsonPropertyName("markedKeys")]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public KeyListingSettings MarkedKeys { get; set; } = new() { UsedChance = 0.88, UsesLeftFalloff = 0.6, OneUsePricePercent = 40, OneDownChance = 0.1 };

    [JsonPropertyName("keycards")]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public KeyListingSettings Keycards { get; set; } = new() { UsedChance = 0.4, UsesLeftFalloff = 0.9, OneUsePricePercent = 20 };

    [JsonPropertyName("meds")]
    public ResourceListingSettings Meds { get; set; } = new() { UsedChance = 0.15, LowAmountBias = 1.3, UsedPricePercent = 100, AmountPriceWeight = 1 };

    [JsonPropertyName("foodAndDrink")]
    public ResourceListingSettings FoodAndDrink { get; set; } = new() { UsedChance = 0.08, LowAmountBias = 1.3, UsedPricePercent = 95, AmountPriceWeight = 0.05 };

    [JsonPropertyName("fuel")]
    public ResourceListingSettings Fuel { get; set; } = new() { UsedChance = 0.5, LowAmountBias = 1.5, UsedPricePercent = 80, AmountPriceWeight = 0.67, EmptyChance = 0.06, EmptyScamChance = 0.3 };

    [JsonPropertyName("repairKits")]
    public ResourceListingSettings RepairKits { get; set; } = new() { UsedChance = 0.55, LowAmountBias = 2, UsedPricePercent = 100, AmountPriceWeight = 1 };

    [JsonPropertyName("guns")]
    public GunDurabilityConfig Guns { get; set; } = new();
}

public record GunDurabilityConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("wornChanceByRarity")]
    public Dictionary<string, double> WornChanceByRarity { get; set; } = new()
    {
        ["Common"] = 0.9,
        ["Rare"] = 0.65,
        ["Superrare"] = 0.35
    };

    [JsonPropertyName("maxWear")]
    public double MaxWear { get; set; } = 40;

    // Share of worn guns whose max is lowered. A gun nobody has used has never been repaired.
    [JsonPropertyName("lowMaxChance")]
    public double LowMaxChance { get; set; } = 0.75;

    // Mostly near lowMaxMax. Around 93 a gun starts to jam, so most are sold before that.
    [JsonPropertyName("lowMaxMin")]
    public double LowMaxMin { get; set; } = 85;

    [JsonPropertyName("lowMaxMax")]
    public double LowMaxMax { get; set; } = 99;

    // A gun repaired down (lower max) now and then has a repair kit bonus (the gold background). Very rare.
    [JsonPropertyName("repairBuffChance")]
    public double RepairBuffChance { get; set; } = 0.13;

    // Guns only bosses and their guards carry (M60E6, PKP, Mk 43, AK-50): people farm the boss and list them as
    // found. This share is listed as ground loot, and the rest are worn this much as often (0.15 = 15%).
    [JsonPropertyName("bossGunGroundShare")]
    public double BossGunGroundShare { get; set; } = 0.6;

    [JsonPropertyName("bossGunWear")]
    public double BossGunWear { get; set; } = 0.15;

    [JsonPropertyName("wearByBuild")]
    public Dictionary<string, double> WearByBuild { get; set; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["meta"] = 0.5,
        ["player"] = 0.8,
        ["modded"] = 0.6,
        ["budget"] = 0.9,
        ["stock"] = 1.0,
        ["found"] = 1.1,
        ["looted"] = 1.3,
        ["stripped"] = 1.5,
        ["gutted"] = 1.8,
        ["broken"] = 2.0
    };
}

public record KeyListingSettings
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("usedChance")]
    public double UsedChance { get; set; } = 0.5;

    [JsonPropertyName("usesLeftFalloff")]
    public double UsesLeftFalloff { get; set; } = 0.75;

    [JsonPropertyName("oneUsePricePercent")]
    public double OneUsePricePercent { get; set; } = 25;

    // Share of used keys only one use down (9/10): used once and sold on.
    [JsonPropertyName("oneDownChance")]
    public double OneDownChance { get; set; } = 0;

    // usedChance times this, by rarity. Cheap common keys are bought for one quest and sold on new.
    [JsonPropertyName("usedChanceByRarity")]
    public Dictionary<string, double> UsedChanceByRarity { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public record ResourceListingSettings
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("usedChance")]
    public double UsedChance { get; set; } = 0.5;

    [JsonPropertyName("lowAmountBias")]
    public double LowAmountBias { get; set; } = 1.0;

    // Fuel only: cans listed bone dry.
    [JsonPropertyName("emptyChance")]
    public double EmptyChance { get; set; }

    [JsonPropertyName("emptyScamChance")]
    public double EmptyScamChance { get; set; } = 0.05;

    // Price of a used one, in % of a full one, and how much the amount left counts on top (0 = not at all,
    // 1 = all of it). 100 and 1 = SPT's own: price follows the amount left.
    [JsonPropertyName("usedPricePercent")]
    public double UsedPricePercent { get; set; } = 100;

    [JsonPropertyName("amountPriceWeight")]
    public double AmountPriceWeight { get; set; } = 1;
}

// Attachments from server mods on other sellers' gun builds.
public record ModdedPartsConfig
{
    // How often a modded part is picked, in % of a base-game part that fits as well. 0 = never.
    [JsonPropertyName("percent")]
    public double Percent { get; set; } = 100;

    // Mods whose parts are left off builds (by the name on the Bans tab). A part one is still used where nothing else
    // fits a part the gun needs, so a mod that depends on it (JSOC needs Epic's All in One) still gets built.
    [JsonPropertyName("disabledMods")]
    public List<string> DisabledMods { get; set; } = new();

    // Modded parts their mod marks as not sellable on the flea can still go on builds. Some mods mark a part a gun
    // needs (WTT's F2000 top rail, without which it can't take a scope), so this gives those guns more variety.
    [JsonPropertyName("allowFleaBannedParts")]
    public bool AllowFleaBannedParts { get; set; } = false;

    [JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement>? Unknown { get; set; }
}
