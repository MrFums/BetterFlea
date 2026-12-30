using System.Text.Json;
using System.Text.Json.Serialization;

namespace BetterFlea.Prices;

// configs/economy.jsonc
public record EconomyFile
{
    [JsonPropertyName("betterFleaPricing")]
    public BetterFleaPricingConfig BetterFleaPricing { get; set; } = new();

    [JsonPropertyName("livePrices")]
    public LivePricesConfig LivePrices { get; set; } = new();

    [JsonPropertyName("wipeCycle")]
    public WipeCycleConfig WipeCycle { get; set; } = new();

    // Every item's price checked every 15 minutes and kept for a week in data/price-history.bin, for the Lookup tab's
    // price chart. Off: nothing recorded or saved; history already saved stays.
    [JsonPropertyName("recordPriceHistory")]
    public bool RecordPriceHistory { get; set; } = true;

    [JsonPropertyName("eventPrices")]
    public EventPricesConfig EventPrices { get; set; } = new();

    // Item ID -> its base price in roubles, set by hand, in place of Better Flea's, the live or SPT's price.
    [JsonPropertyName("priceOverrides")]
    public Dictionary<string, double> PriceOverrides { get; set; } = new();

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Unknown { get; set; }
}

// Better Flea's own fixed price for every base-game item (built from real PvP and PvE flea and trader prices) as the
// base price. Takes the place of live prices while it's on.
public record BetterFleaPricingConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    // Items the real game doesn't have (modded items) get a price on the same scale, from similar base-game items.
    [JsonPropertyName("estimateModdedItems")]
    public bool EstimateModdedItems { get; set; } = true;

    // Base-game items that WTT ContentBackport adds (SPT 4.1.6 doesn't have them yet) get Better Flea's price too.
    // Off: they keep the price ContentBackport gives them.
    [JsonPropertyName("contentBackport")]
    public bool ContentBackport { get; set; } = true;

    // Traders pay what they do in the live game: each takes its live cut (Therapist pays 51% of an item's base price,
    // not SPT's 63%). Off: SPT's own.
    [JsonPropertyName("liveTraderPrices")]
    public bool LiveTraderPrices { get; set; } = true;
}

// Real flea prices (the 24 hour average from tarkov.dev) as the base price of every item.
public record LivePricesConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    // Which game's prices to use: "live" (PvP), "pve" or "season".
    [JsonPropertyName("gameMode")]
    public string GameMode { get; set; } = "live";

    [JsonPropertyName("refreshHours")]
    public double RefreshHours { get; set; } = 24;

    // Every live price is used as it is. Off: Better Flea's own price is used where the live one comes from a handful
    // of offers or is far from what the item sells for.
    [JsonPropertyName("useEveryPrice")]
    public bool UseEveryPrice { get; set; }

    // Items the real game doesn't have (modded items) get a price on the same scale, from similar base-game
    // items. Base-game items added by mods (content backports) aren't counted as modded.
    [JsonPropertyName("estimateModdedItems")]
    public bool EstimateModdedItems { get; set; } = true;

    // The tarkov.dev name of the game mode.
    public string Endpoint() => GameMode.ToLowerInvariant() switch
    {
        "pve" => "pve",
        "season" => "pvp-season",
        _ => "regular"
    };
}

// Prices follow how far into the wipe the players on the server are.
public record WipeCycleConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    // 1 = normal size of the swings, 0.5 = half, 2 = double.
    [JsonPropertyName("strength")]
    public double Strength { get; set; } = 1.0;

    // Prices move every this many levels.
    [JsonPropertyName("levelStep")]
    public int LevelStep { get; set; } = 3;

    // After the flea's level changes, it stays put this long.
    [JsonPropertyName("cooldownMinutes")]
    public double CooldownMinutes { get; set; } = 30;

    // About the level where a wipe "ends".
    [JsonPropertyName("endLevel")]
    public int EndLevel { get; set; } = 60;

    // What a prestiged player counts as: "reset" = a fresh wipe from their new level, "add" = late wipe (55 levels
    // per prestige on top of their level).
    [JsonPropertyName("prestige")]
    public string Prestige { get; set; } = "add";

    // For testing: pretend the players are this level. 0 = the highest level of the players online.
    [JsonPropertyName("level")]
    public int Level { get; set; }

    // What the players on the server still need for their next hideout upgrades and the quests they're on is dearer
    // and sells faster (WipeEconomy.PlayerNeeds).
    [JsonPropertyName("playerNeeds")]
    public bool PlayerNeeds { get; set; } = true;

    // Early in the wipe there are fewer offers of late-wipe gear (class 5 and 6 armour, the best ammo, the best guns,
    // dear stims, graphics cards); they fill up as the wipe goes on.
    [JsonPropertyName("scarceEarly")]
    public bool ScarceEarly { get; set; } = true;

    // Early in the wipe guns are mostly stock and stripped, with few modded and meta builds; late on, more modded.
    [JsonPropertyName("buildsFollowWipe")]
    public bool BuildsFollowWipe { get; set; } = true;
}

// Experimental. Seasonal events move prices only while they run (SeasonPrices). Off: events never touch a price.
public record EventPricesConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    // Items the running event's quests ask players to hand over, or its hideout crafts (the Christmas tree) use.
    [JsonPropertyName("questItemMultiplier")]
    public double QuestItemMultiplier { get; set; } = 1.4;

    // What goes into a trader barter or a hideout craft that makes one of those.
    [JsonPropertyName("feedsMultiplier")]
    public double FeedsMultiplier { get; set; } = 1.15;

    // Items that only drop while the event runs (Santa hats, Christmas ornaments, Halloween masks): plenty about.
    [JsonPropertyName("eventItemMultiplier")]
    public double EventItemMultiplier { get; set; } = 0.75;

    // Warm hats while Christmas runs.
    [JsonPropertyName("winterWearMultiplier")]
    public double WinterWearMultiplier { get; set; } = 1.5;

    [JsonPropertyName("winterWearItems")]
    public List<string> WinterWearItems { get; set; } =
    [
        "59e7708286f7742cbd762753", // Ushanka ear flap hat
        "6937f02dfd6488bb27024839", // Domontovich ushanka hat
        "5b4329075acfc400153b78ff", // Pompon hat
        "572b7fa124597762b472f9d2", // Beanie
        "60bf74184a63fc79b60c57f6", // Bomber beanie
        "5bd073c986f7747f627e796c", // Kotton beanie
        "5aa2ba19e5b5b00014028f4e", // Tactical fleece beanie (Tan)
        "5aa2ba46e5b5b000137b758d", // UX PRO beanie
        "5ab8f20c86f7745cdb629fb2", // Ski hat with holes for eyes
        "572b7f1624597762ae139822", // Balaclava
        "675ac888803644528007b3f6", // Balaclava (White)
        "5b432f3d5acfc4704b4a1dfb", // Momex balaclava
    ];
}
