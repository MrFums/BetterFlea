using System.Reflection;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Utils;
using BetterFlea.Flea;

namespace BetterFlea;

[Injectable(InjectionType.Singleton)]
public class ConfigManager(
    ISptLogger<ConfigManager> logger,
    ModHelper modHelper,
    JsonUtil jsonUtil)
{
    private const string ConfigFolder = "configs";

    private static readonly string[] ConfigFiles =
        ["flea.jsonc", "listings.jsonc", "condition.jsonc", "weapons.jsonc", "armor.jsonc", "market.jsonc", "prices.jsonc", "selling.jsonc", "economy.jsonc", "debug.jsonc", "web.jsonc"];

    // Single settings file from older versions, ported once (see PortOldConfig).
    private const string OldConfigFile = "config.jsonc";

    public ModConfig Mod { get; private set; } = new();

    public string ModPath { get; private set; } = string.Empty;

    public void Load()
    {
        ModPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        RestoreMissingConfigs();
        PortOldConfig();
        Mod = LoadSplit();
        Validate();
        DebugLog.BindSummaries(this, message => logger.Info(message));
        DataFiles.Bind(ModPath, jsonUtil, message => logger.Warning(message));
        if (MoveOldDefaults() | MoveOldLists() | MoveMarkedKeyMultiplier())
        {
            Mod = LoadSplit();
            Validate();
        }
    }

    // 2.4.1: Marked key price became the marked keys row of Prices by category. A value someone set (1.5, say) moves
    // there once, times anything already in that row, and the old line comes out of configs/prices.jsonc.
    private const string MarkedKeysMove = "2.4.1-marked-keys";

    private bool MoveMarkedKeyMultiplier()
    {
        var applied = DataFiles.Read<List<string>>(UpdatesFile) ?? [];
        if (applied.Contains(MarkedKeysMove))
        {
            return false;
        }

        var moved = false;
        var path = Path.Combine(ModPath, ConfigFolder, "prices.jsonc");
        try
        {
            if (File.Exists(path))
            {
                var text = File.ReadAllText(path);
                var options = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
                var old = JsonNode.Parse(text, documentOptions: options)?["markedKeyMultiplier"] is JsonValue value
                    && value.TryGetValue<double>(out var multiplier) ? multiplier : 1.0;
                if (old > 0 && Math.Abs(old - 1) > 1e-9 && FileValues("prices.jsonc") is JsonObject values)
                {
                    var table = values["categoryMultipliers"] as JsonObject ?? new JsonObject();
                    var current = table["keys.markedKeys"] is JsonValue now && now.TryGetValue<double>(out var had) ? had : 1.0;
                    table["keys.markedKeys"] = Math.Round(current * old, 3);
                    values["categoryMultipliers"] = table;
                    text = JsoncPort.Apply(text, values, FileDefaults("prices.jsonc"));
                    moved = true;
                    logger.Info($"[BetterFlea] Marked key price x{old} moved to Prices by category, Marked keys (configs/prices.jsonc).");
                }

                // The old line, and the two lines of notes the shipped file had above it.
                var cleaned = System.Text.RegularExpressions.Regex.Replace(text,
                    @"(\r?\n)[ \t]*// Price of marked keys[^\n]*\n[ \t]*// Trader prices do not change\.[^\n]*\n(?=[ \t]*""markedKeyMultiplier"")", "$1");
                cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"\r?\n[ \t]*""markedKeyMultiplier""[ \t]*:[^\n]*", "");
                // The blank lines either side of it become one.
                cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"(\r?\n)(?:[ \t]*\r?\n){2,}", "$1$1");
                if (cleaned != File.ReadAllText(path))
                {
                    File.WriteAllText(path, cleaned);
                }
            }
        }
        catch (Exception ex)
        {
            logger.Warning($"[BetterFlea] Could not move Marked key price to Prices by category ({ex.Message}).");
        }

        applied.Add(MarkedKeysMove);
        DataFiles.Write(UpdatesFile, applied);
        return moved;
    }

    // Defaults a version changed, as (update, file, setting, old default, new default). A setting still at its old
    // default takes the new one once; one the user changed is left alone. Old = NaN: a new entry in a table, added
    // once if it isn't there. New = NaN: a table entry still at its old value is taken out.
    private static readonly (string Update, string File, string[] Path, double Old, double New)[] ChangedDefaults =
    [
        ("2.3.0", "prices.jsonc", ["sellers", "quickSellChance"], 0.03, 0.004),
        ("2.3.0", "prices.jsonc", ["sellers", "quickSellMinPercent"], 15, 10),
        ("2.3.0", "prices.jsonc", ["sellers", "quickSellMaxPercent"], 35, 25),
        ("2.3.0", "weapons.jsonc", ["presets", "buildDealChance"], 0.1, 0.05),
        ("2.3.0", "market.jsonc", ["simulatedSales", "dealSpeedup"], 8, 20),
        ("2.3.0", "selling.jsonc", ["saleDelay", "expensivePercent"], 30, 15),
        ("2.3.0b", "weapons.jsonc", ["playerGuns", "savedBuildChance"], 0.05, 0.003),
        ("2.3.0c", "market.jsonc", ["sellerRating", "min"], 0.2, 2),
        ("2.3.0c", "market.jsonc", ["sellerRating", "everydayMax"], 50, 100),
        ("2.3.0c", "market.jsonc", ["sellerRating", "regularChance"], 0.08, 0.25),
        ("2.3.0d", "weapons.jsonc", ["presets", "buildDealChance"], 0.02, 0.05),
        ("2.3.0d", "weapons.jsonc", ["presets", "buildDealMinDiscount"], 0.15, 0.2),
        ("2.3.0d", "weapons.jsonc", ["presets", "buildDealMaxDiscount"], 0.3, 0.35),
        ("2.3.1", "selling.jsonc", ["flipPenalty", "maxExtraMinutes"], 90, 30),
        // From the live flea: mechanical keys nearly all full, marked keys nearly all at one use,
        // lowered max only on used guns and mostly 82-98, more repeated-digit prices and a longer overpriced end.
        ("2.4.0", "condition.jsonc", ["keys", "usedChance"], 0.4, 0.07),
        ("2.4.0", "condition.jsonc", ["keys", "usesLeftFalloff"], 0.97, 1.05),
        ("2.4.0", "condition.jsonc", ["markedKeys", "usedChance"], 0.45, 0.95),
        ("2.4.0", "condition.jsonc", ["markedKeys", "usesLeftFalloff"], 0.9, 0.6),
        ("2.4.0", "condition.jsonc", ["markedKeys", "oneUsePricePercent"], 20, 35),
        ("2.4.0", "condition.jsonc", ["guns", "lowMaxChance"], 0.25, 0.7),
        ("2.4.0", "condition.jsonc", ["guns", "lowMaxMin"], 55, 80),
        ("2.4.0", "condition.jsonc", ["guns", "lowMaxMax"], 95, 98),
        ("2.4.0", "prices.jsonc", ["sellers", "roundPriceChance"], 0.2, 0.4),
        ("2.4.0", "prices.jsonc", ["sellers", "overpriceMaxPercent"], 30, 50),
        // From the live flea: easier prices, offers listed for 12 or 24 hours (stacks for days), meds
        // and food nearly always full, a few more edition badges.
        ("2.4.0b", "prices.jsonc", ["sellers", "roundPriceChance"], 0.4, 0.75),
        ("2.4.0b", "market.jsonc", ["offerExpiry", "maxMinutes"], 1440, 7200),
        ("2.4.0b", "market.jsonc", ["sellerBadges", "edgeOfDarknessChance"], 0.2, 0.25),
        ("2.4.0b", "market.jsonc", ["sellerBadges", "unheardChance"], 0.15, 0.2),
        ("2.4.0b", "condition.jsonc", ["meds", "usedChance"], 0.3, 0.12),
        ("2.4.0b", "condition.jsonc", ["foodAndDrink", "usedChance"], 0.35, 0.08),
        // Marked keys: 0.12 left nearly all at 1 use and none past 3. 0.6 keeps 1 use the most common with a tail to 9.
        ("2.4.0c", "condition.jsonc", ["markedKeys", "usesLeftFalloff"], 0.12, 0.6),
        // Mechanical keys: a few more used ones, and further down.
        ("2.4.0d", "condition.jsonc", ["keys", "usedChance"], 0.04, 0.07),
        ("2.4.0d", "condition.jsonc", ["keys", "usesLeftFalloff"], 1.15, 1.05),
        // Marked keys: twice the offers, and more of them new or one use down.
        ("2.4.0e", "listings.jsonc", ["listings", "categoryMultipliers", "keys.markedKeys"], double.NaN, 2.0),
        ("2.4.0e", "condition.jsonc", ["markedKeys", "usedChance"], 0.95, 0.88),
        // Helmets: a flea of near-max helmets looked wrong.
        ("2.4.0f", "armor.jsonc", ["helmetDamage"], 0.25, 0.5),
        // Keys: more used, and long keys (40 uses) spread lower.
        ("2.4.0g", "condition.jsonc", ["keys", "usedChance"], 0.07, 0.12),
        // Offers: the top of a list mostly at 23h or 11h left.
        ("2.4.0h", "market.jsonc", ["offerExpiry", "freshness"], 6, 20),
        // Gun max durability: mostly 96-99, rarely under 93, where a gun starts to jam and people sell it.
        ("2.4.0i", "condition.jsonc", ["guns", "lowMaxMin"], 80, 93),
        ("2.4.0i", "condition.jsonc", ["guns", "lowMaxMax"], 98, 99),
        // Fewer used guns still at 100 max.
        ("2.4.0j", "condition.jsonc", ["guns", "lowMaxChance"], 0.7, 0.85),
        // Flip penalty: enough to put flipping off, not to stall a sale.
        ("2.4.0k", "selling.jsonc", ["flipPenalty", "maxExtraMinutes"], 30, 10),
        ("2.4.0k", "selling.jsonc", ["flipPenalty", "windowMinutes"], 60, 30),
        // A gun at the normal price sold in 9 to 37 minutes at 340,000 roubles; now 6 to 18 (dearness capped at 1.5).
        ("2.5.2", "selling.jsonc", ["saleDelay", "uniqueMinMinutes"], 5, 4),
        ("2.5.2", "selling.jsonc", ["saleDelay", "uniqueMaxMinutes"], 20, 12),
        // Live ratings mostly run 0 to 500.
        ("2.5.2b", "market.jsonc", ["sellerRating", "max"], 300, 500),
        // A gun at its normal price sells in 1 to 4 minutes, about as fast as a GPU.
        ("2.5.2c", "selling.jsonc", ["saleDelay", "uniqueMinMinutes"], 4, 1),
        ("2.5.2c", "selling.jsonc", ["saleDelay", "uniqueMaxMinutes"], 12, 4),
        // Overpricing goes by the roubles over now (overpriceRoubles); neverSellsPercent is only a safety cap again.
        ("2.5.2d", "selling.jsonc", ["saleDelay", "neverSellsPercent"], 60, 100),
        // A marked key at the normal price takes about 30 minutes, not 4; uniqueMaxMinutes is a cap now.
        ("2.5.2e", "selling.jsonc", ["saleDelay", "uniqueMaxMinutes"], 4, 60),
        // More bare carriers on the flea, cheapest first, with plated ones dearer.
        ("2.6.0a", "armor.jsonc", ["plates", "both"], 0.6, 0.45),
        ("2.6.0a", "armor.jsonc", ["plates", "frontOnly"], 0.12, 0.09),
        ("2.6.0a", "armor.jsonc", ["plates", "backOnly"], 0.08, 0.06),
        ("2.6.0a", "armor.jsonc", ["plates", "none"], 0.2, 0.4),
        // The flip penalty (and the 48-hour rule with it) is off by default. 1 = true, 0 = false.
        ("2.6.0b", "selling.jsonc", ["flipPenalty", "enabled"], 1, 0),
        // Used items priced as on the live flea of December 2026.
        ("3.0.0", "condition.jsonc", ["keys", "oneUsePricePercent"], 20, 40),
        ("3.0.0", "condition.jsonc", ["markedKeys", "oneUsePricePercent"], 35, 45),
        ("3.0.0", "condition.jsonc", ["keycards", "oneUsePricePercent"], 20, 25),
        ("3.0.0", "condition.jsonc", ["meds", "usedPricePercent"], 90, 100),
        ("3.0.0", "condition.jsonc", ["meds", "amountPriceWeight"], 0.5, 0.85),
        ("3.0.0", "condition.jsonc", ["foodAndDrink", "usedPricePercent"], 68, 95),
        ("3.0.0", "condition.jsonc", ["foodAndDrink", "amountPriceWeight"], 0.15, 0.05),
        ("3.0.0", "condition.jsonc", ["fuel", "usedPricePercent"], 85, 80),
        ("3.0.0", "condition.jsonc", ["fuel", "amountPriceWeight"], 0.2, 0.67),
        // Everything else the live flea of December 2026 does differently: offer counts, amounts, prices, wear, builds.
        ("3.0.0-live", "armor.jsonc", ["plates", "both"], 0.45, 0.31),
        ("3.0.0-live", "armor.jsonc", ["plates", "frontOnly"], 0.09, 0.1),
        ("3.0.0-live", "armor.jsonc", ["plates", "backOnly"], 0.06, 0.02),
        ("3.0.0-live", "armor.jsonc", ["plates", "none"], 0.4, 0.57),
        ("3.0.0-live", "armor.jsonc", ["sidePlateChance"], 0.3, 0.28),
        ("3.0.0-live", "armor.jsonc", ["helmetDamage"], 0.5, 0.65),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Common", "mint"], 0.3, 0.45),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Common", "worn"], 0.55, 0.26),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Common", "destroyed"], 0.1, 0.28),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Common", "obliterated"], 0.05, 0.01),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Rare", "mint"], 0.4, 0.45),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Rare", "worn"], 0.48, 0.27),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Rare", "destroyed"], 0.08, 0.27),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Rare", "obliterated"], 0.04, 0.01),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Superrare", "mint"], 0.55, 0.5),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Superrare", "worn"], 0.37, 0.24),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Superrare", "destroyed"], 0.05, 0.25),
        ("3.0.0-live", "armor.jsonc", ["conditionByRarity", "Superrare", "obliterated"], 0.03, 0.01),
        ("3.0.0-live", "condition.jsonc", ["keys", "usedChance"], 0.12, 0.055),
        ("3.0.0-live", "condition.jsonc", ["keys", "usesLeftFalloff"], 1.05, 1.4),
        ("3.0.0-live", "condition.jsonc", ["markedKeys", "usedChance"], 0.88, 0.28),
        ("3.0.0-live", "condition.jsonc", ["markedKeys", "oneDownChance"], 0.1, 0.3),
        ("3.0.0-live", "condition.jsonc", ["keycards", "usedChance"], 0.4, 0.33),
        ("3.0.0-live", "condition.jsonc", ["keycards", "usesLeftFalloff"], 0.9, 1.2),
        ("3.0.0-live", "condition.jsonc", ["meds", "usedChance"], 0.15, 0.2),
        ("3.0.0-live", "condition.jsonc", ["meds", "lowAmountBias"], 1.3, 0.7),
        ("3.0.0-live", "condition.jsonc", ["foodAndDrink", "usedChance"], 0.08, 0.055),
        ("3.0.0-live", "condition.jsonc", ["foodAndDrink", "lowAmountBias"], 1.3, 0.8),
        ("3.0.0-live", "condition.jsonc", ["fuel", "usedChance"], 0.5, 0.27),
        ("3.0.0-live", "condition.jsonc", ["fuel", "emptyChance"], 0.06, 0.85),
        ("3.0.0-live", "condition.jsonc", ["fuel", "emptyScamChance"], 0.3, 0.05),
        ("3.0.0-live", "condition.jsonc", ["repairKits", "usedChance"], 0.55, 0.05),
        ("3.0.0-live", "condition.jsonc", ["repairKits", "lowAmountBias"], 2, 0.2),
        ("3.0.0-live", "condition.jsonc", ["guns", "lowMaxChance"], 0.85, 0.75),
        ("3.0.0-keys-back", "condition.jsonc", ["keys", "usedChance"], 0.055, 0.12),
        ("3.0.0-keys-back", "condition.jsonc", ["keys", "usesLeftFalloff"], 1.4, 1.05),
        ("3.0.0-keys-back", "condition.jsonc", ["repairKits", "usedChance"], 0.05, 0.55),
        ("3.0.0-keys-back", "condition.jsonc", ["repairKits", "lowAmountBias"], 0.2, 2),
        ("3.0.0-consumables-back", "condition.jsonc", ["markedKeys", "usedChance"], 0.28, 0.88),
        ("3.0.0-consumables-back", "condition.jsonc", ["markedKeys", "oneDownChance"], 0.3, 0.1),
        ("3.0.0-consumables-back", "condition.jsonc", ["keycards", "usedChance"], 0.33, 0.4),
        ("3.0.0-consumables-back", "condition.jsonc", ["keycards", "usesLeftFalloff"], 1.2, 0.9),
        ("3.0.0-consumables-back", "condition.jsonc", ["meds", "usedChance"], 0.2, 0.15),
        ("3.0.0-consumables-back", "condition.jsonc", ["meds", "lowAmountBias"], 0.7, 1.3),
        ("3.0.0-consumables-back", "condition.jsonc", ["foodAndDrink", "usedChance"], 0.055, 0.08),
        ("3.0.0-consumables-back", "condition.jsonc", ["foodAndDrink", "lowAmountBias"], 0.8, 1.3),
        ("3.0.0-consumables-back", "condition.jsonc", ["fuel", "usedChance"], 0.27, 0.5),
        ("3.0.0-consumables-back", "condition.jsonc", ["fuel", "emptyChance"], 0.85, 0.06),
        ("3.0.0-consumables-back", "condition.jsonc", ["fuel", "emptyScamChance"], 0.05, 0.3),
        ("3.0.0-badges-back", "market.jsonc", ["sellerBadges", "edgeOfDarknessChance"], 0.22, 0.25),
        ("3.0.0-badges-back", "market.jsonc", ["sellerBadges", "unheardChance"], 0.33, 0.2),
        ("3.0.0-badges-b", "market.jsonc", ["sellerBadges", "edgeOfDarknessChance"], 0.25, 0.15),
        ("3.0.0-badges-b", "market.jsonc", ["sellerBadges", "unheardChance"], 0.2, 0.3),
        ("3.0.0-keys-c", "condition.jsonc", ["keys", "usedChance"], 0.12, 0.3),
        ("3.0.0-keys-c", "condition.jsonc", ["keys", "usesLeftFalloff"], 1.05, 0.7),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armbands"], 0.94, 2.35),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armorPlates"], 0.65, 1.625),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armoredRigs"], 0.86, 2.15),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.backpacks"], 0.81, 2.025),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.bodyArmor"], 0.84, 2.1),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.chestRigs"], 0.56, 1.4),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.containers"], 0.8, 2),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.eyewear"], 0.56, 1.4),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.faceCovers"], 0.85, 2.125),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.headphones"], 0.82, 2.05),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.headwear"], 0.76, 1.9),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "categoryMultipliers", "gear.helmetAttachments"], 0.76, 1.9),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.armbands"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.armorPlates"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.armoredRigs"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.backpacks"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.bodyArmor"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.chestRigs"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.containers"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.eyewear"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.faceCovers"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.headphones"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.headwear"], double.NaN, 20),
        ("3.0.0-gear-x2.5", "listings.jsonc", ["listings", "minimumOffers", "gear.helmetAttachments"], double.NaN, 20),
        ("3.0.0-balance", "armor.jsonc", ["plates", "both"], 0.31, 0.3),
        ("3.0.0-balance", "armor.jsonc", ["plates", "frontOnly"], 0.1, 0.09),
        ("3.0.0-balance", "armor.jsonc", ["plates", "backOnly"], 0.02, 0.02),
        ("3.0.0-balance", "armor.jsonc", ["plates", "none"], 0.57, 0.59),
        ("3.0.0-balance", "armor.jsonc", ["rigPlates", "both"], 0.17, 0.24),
        ("3.0.0-balance", "armor.jsonc", ["rigPlates", "frontOnly"], 0.01, 0.03),
        ("3.0.0-balance", "armor.jsonc", ["rigPlates", "backOnly"], 0.01, 0.02),
        ("3.0.0-balance", "armor.jsonc", ["rigPlates", "none"], 0.81, 0.71),
        ("3.0.0-balance", "armor.jsonc", ["rigDamage"], 0.05, 0.25),
        ("3.0.0-balance", "armor.jsonc", ["sidePlateChance"], 0.28, 0.29),
        ("3.0.0-balance", "armor.jsonc", ["helmetDamage"], 0.65, 0.6),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Common", "mint"], 0.45, 0.42),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Common", "worn"], 0.26, 0.33),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Common", "destroyed"], 0.28, 0.23),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Common", "obliterated"], 0.01, 0.02),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Rare", "mint"], 0.45, 0.43),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Rare", "worn"], 0.27, 0.33),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Rare", "destroyed"], 0.27, 0.22),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Rare", "obliterated"], 0.01, 0.02),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Superrare", "mint"], 0.5, 0.51),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Superrare", "worn"], 0.24, 0.27),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Superrare", "destroyed"], 0.25, 0.2),
        ("3.0.0-balance", "armor.jsonc", ["conditionByRarity", "Superrare", "obliterated"], 0.01, 0.02),
        ("3.0.0-balance", "condition.jsonc", ["guns", "repairBuffChance"], 0.03, 0.13),
        ("3.0.0-balance", "market.jsonc", ["simulatedSales", "normalSellChancePerHour"], 0.09, 0.04),
        ("3.0.0-balance", "market.jsonc", ["simulatedSales", "dealSpeedup"], 1.5, 20),
        ("3.0.0-balance", "market.jsonc", ["simulatedSales", "dealGoneMinMinutes"], 10, 1),
        ("3.0.0-balance", "market.jsonc", ["simulatedSales", "dealGoneMaxMinutes"], 90, 6),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "max"], 350, 500),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "topChance"], 0.002, 0.01),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "topBulkChance"], 0.03, 0.06),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "everydayMax"], 75, 100),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "regularChance"], 0.2, 0.25),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "flipperChance"], 0.5, 0.65),
        ("3.0.0-balance", "market.jsonc", ["sellerRating", "newSellerChance"], 0.15, 0.05),
        ("3.0.0-balance", "prices.jsonc", ["sellers", "trollChance"], 0.012, 0.019),
        ("3.0.0-balance", "prices.jsonc", ["sellers", "trollMaxMultiplier"], 20, 18),
        ("3.0.0-balance", "prices.jsonc", ["guns", "offerMinPercent"], -30, -12),
        ("3.0.0-balance", "prices.jsonc", ["guns", "offerMaxPercent"], 20, 0),
        ("3.0.0-balance", "prices.jsonc", ["guns", "stockOfferMinPercent"], -30, -15),
        ("3.0.0-balance", "prices.jsonc", ["guns", "stockOfferMaxPercent"], 20, -3),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "stripped", "weight"], 0.12, 0.21),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "stock", "weight"], 0.1, 0.22),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "stock", "dearWeight"], 0.08, 0.12),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "modded", "weight"], 0.45, 0.28),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "modded", "dearWeight"], 0.7, 0.52),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "broken", "weight"], 0.08, 0.16),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "gutted", "weight"], 0.02, 0.04),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "budget", "weight"], 0.35, 0.32),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "ground", "weight"], 0.85, 0.65),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "ground", "dearWeight"], 0.85, 0.55),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "ground", "magazine"], 0.97, 0.91),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "loadedMagazineChance"], 0.45, 0.38),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "nearStockMin"], 1, 3),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "nearStockMax"], 4, 10),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "modded", "grip"], 1, 0.95),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "modded", "other"], 0.95, 0.88),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "modded", "goodMagazineChance"], 0.6, 0.5),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "found", "grip"], 0.95, 0.85),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "found", "other"], 0.9, 0.85),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "found", "factory"], 0.12, 0.16),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "found", "goodMagazineChance"], 0.3, 0.22),
        ("3.0.0-balance", "weapons.jsonc", ["presets", "comboTacticalWeight"], 1, 2),
        ("3.0.0-live", "condition.jsonc", ["guns", "lowMaxMin"], 93, 85),
        ("3.0.0-live", "listings.jsonc", ["listings", "multiplier"], 3, 1),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "ammo.rounds"], double.NaN, 0.56),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "ammo.ammoBoxes"], double.NaN, 10),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armbands"], double.NaN, 0.94),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armorPlates"], 3, 0.65),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armoredRigs"], double.NaN, 0.86),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.backpacks"], double.NaN, 0.81),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.bodyArmor"], double.NaN, 0.84),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.chestRigs"], double.NaN, 0.56),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.containers"], double.NaN, 0.8),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.eyewear"], double.NaN, 0.56),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.faceCovers"], double.NaN, 0.85),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.headphones"], double.NaN, 0.82),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.headwear"], double.NaN, 0.76),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "gear.helmetAttachments"], double.NaN, 0.76),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "keys.keycards"], double.NaN, 0.91),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "keys.markedKeys"], 2, 1.04),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "medical.medkits"], 3, 2.6),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "medical.bandagesAndSplints"], 3, 1.99),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "medical.painkillers"], 3, 1.87),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "medical.stimulants"], 3, 2.43),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "other.barterItems"], double.NaN, 1.92),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "other.foodAndDrink"], double.NaN, 2.59),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "other.maps"], double.NaN, 0.68),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "other.posters"], double.NaN, 1.91),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weaponParts.magazines"], double.NaN, 0.39),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weaponParts.otherParts"], double.NaN, 0.34),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weaponParts.sights"], double.NaN, 0.36),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weaponParts.suppressors"], double.NaN, 0.38),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weapons.guns"], double.NaN, 1.15),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weapons.throwables"], double.NaN, 1.28),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "other.specialEquipment"], double.NaN, 0.97),
        ("3.0.0-live", "listings.jsonc", ["listings", "minimumOffers", "all"], 30, 1),
        ("3.0.0-live", "listings.jsonc", ["listings", "minimumOffers", "keys.markedKeys"], 20, double.NaN),
        ("3.0.0-live", "listings.jsonc", ["listings", "minimumOffers", "keys.keycards"], 20, double.NaN),
        ("3.0.0-live", "listings.jsonc", ["listings", "minimumOffers", "keys.mechanicalKeys"], 20, double.NaN),
        ("3.0.0-live", "listings.jsonc", ["listings", "minimumOffers", "weapons.guns"], 60, double.NaN),
        ("3.0.0-live", "listings.jsonc", ["listings", "superrareMinimumOffers", "weapons.guns"], 30, double.NaN),
        ("3.0.0-live", "listings.jsonc", ["listings", "rarityMultipliers", "Common"], 1.5, 0.8),
        // Live counts felt empty (most gun parts had one or two offers, many none): a fuller flea, rare items still rare.
        ("3.0.0-fuller", "listings.jsonc", ["listings", "multiplier"], 1, 1.5),
        ("3.0.0-fuller", "listings.jsonc", ["listings", "minimumOffers", "all"], 1, 8),
        ("3.0.0-fuller", "listings.jsonc", ["listings", "minimumOffers", "weapons.guns"], double.NaN, 20),
        ("3.0.0-fuller", "listings.jsonc", ["listings", "superrareMinimumOffers", "all"], double.NaN, 3),
        ("3.0.0-live", "listings.jsonc", ["listings", "rarityMultipliers", "Superrare"], 0.6, 1.25),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "max"], 500, 350),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "topChance"], 0.01, 0.002),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "topBulkChance"], 0.06, 0.03),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "newSellerChance"], 0.05, 0.15),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "bulk", "single"], 0, 0.4),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stock", "single"], 0, 0.5),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stock", "max"], 6, 12),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stock", "falloff"], 0.55, 0.8),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "few", "single"], 0, 0.75),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "few", "max"], 3, 10),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "few", "falloff"], 0.3, 0.7),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "ammoBoxes", "single"], 0, 0.7),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "ammoBoxes", "max"], 3, 8),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "ammoBoxes", "falloff"], 0.5, 0.7),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "magazines", "single"], 0, 0.3),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "ammoDumps", "chance"], 0.03, 0),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "grenadeBulk", "chance"], 0.04, 0.42),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "grenadeBulk", "min"], 6, 10),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "grenadeBulk", "max"], 12, 300),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stimBulk", "chance"], 0.03, 0.45),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stimBulk", "min"], 3, 2),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stimBulk", "max"], 6, 12),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stimBatch", "chance"], 0.01, 0.15),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stimBatch", "min"], 8, 12),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "stimBatch", "max"], 12, 150),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "fullStacks", "chance"], 0.03, 0.12),
        ("3.0.0-live", "listings.jsonc", ["itemsPerOffer", "fullStacks", "max"], 30, 120),
        ("3.0.0-live", "listings.jsonc", ["offerCurrency", "roubles"], 100, 96.8),
        ("3.0.0-live", "listings.jsonc", ["offerCurrency", "dollars"], 1, 2.4),
        ("3.0.0-live", "listings.jsonc", ["offerCurrency", "euros"], 1, 0.8),
        ("3.0.0-live", "market.jsonc", ["offerExpiry", "hours", "12"], 0.3, 1),
        ("3.0.0-live", "market.jsonc", ["offerExpiry", "hours", "24"], 0.7, double.NaN),
        ("3.0.0-live", "market.jsonc", ["offerExpiry", "longChance"], 0.35, 0),
        ("3.0.0-live", "market.jsonc", ["simulatedSales", "normalSellChancePerHour"], 0.04, 0.25),
        ("3.0.0-live", "market.jsonc", ["simulatedSales", "dealSpeedup"], 20, 3),
        ("3.0.0-live", "market.jsonc", ["simulatedSales", "dealGoneMinMinutes"], 1, 10),
        ("3.0.0-live", "market.jsonc", ["simulatedSales", "dealGoneMaxMinutes"], 6, 90),
        ("3.0.0-live", "market.jsonc", ["barterOffers", "chance"], 0.005, 0),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "topMax"], 3000, 10000),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "everydayMax"], 100, 75),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "regularChance"], 0.25, 0.2),
        ("3.0.0-live", "market.jsonc", ["sellerRating", "flipperChance"], 0.65, 0.5),
        ("3.0.0-live", "market.jsonc", ["sellerBadges", "edgeOfDarknessChance"], 0.25, 0.22),
        ("3.0.0-live", "market.jsonc", ["sellerBadges", "unheardChance"], 0.2, 0.33),
        ("3.0.0-live", "market.jsonc", ["packs", "chancePercent"], 3, 0),
        ("3.0.0-live", "prices.jsonc", ["unusableKeys", "pricePercent"], 10, 100),
        ("3.0.0-live", "prices.jsonc", ["sellers", "overpriceChance"], 0.1, 0.28),
        ("3.0.0-live", "prices.jsonc", ["sellers", "overpriceMaxPercent"], 50, 200),
        ("3.0.0-live", "prices.jsonc", ["sellers", "roundPriceChance"], 0.75, 0.9),
        ("3.0.0-live", "prices.jsonc", ["sellers", "trollChance"], 0.004, 0.012),
        ("3.0.0-live", "prices.jsonc", ["sellers", "trollGunChance"], 0.04, 0.07),
        ("3.0.0-live", "prices.jsonc", ["sellers", "trollMinMultiplier"], 5, 4),
        ("3.0.0-live", "prices.jsonc", ["sellers", "trollMaxMultiplier"], 15, 20),
        ("3.0.0-live", "prices.jsonc", ["spread", "maxPercent"], 15, 35),
        // Undo of a live-tuning step: cheap offers far under the price a player sells at made the flea a money exploit
        // (buy, relist, profit). Back to rare quick sells and a spread that hardly goes under normal.
        ("3.0.0-live-b", "prices.jsonc", ["sellers", "quickSellChance"], 0.12, 0.004),
        ("3.0.0-live-b", "prices.jsonc", ["sellers", "quickSellMinPercent"], 15, 10),
        ("3.0.0-live-b", "prices.jsonc", ["sellers", "quickSellMaxPercent"], 50, 25),
        ("3.0.0-live-b", "prices.jsonc", ["spread", "minPercent"], -14, -4),
        // Gun builds as on live: modded and found guns carry more rails, grips, lights and aftermarket mags, and a plain
        // flashlight is as likely as a combo unit.
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "modded", "grip"], 0.9, 1),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "modded", "other"], 0.8, 0.95),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "modded", "goodMagazineChance"], 0.4, 0.6),
        // Before the 3.0.0-live-c step below, or a 2.x setting at 0.75 stops at 0.9.
        ("3.0.0-live", "weapons.jsonc", ["presets", "found", "grip"], 0.75, 0.9),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "found", "grip"], 0.9, 0.95),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "found", "other"], 0.8, 0.9),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "found", "factory"], 0.2, 0.12),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "found", "goodMagazineChance"], 0.15, 0.3),
        ("3.0.0-live-c", "weapons.jsonc", ["presets", "comboTacticalWeight"], 3, 1),
        // Measured on live over a day (12-13 Dec 2026): prices move more and slower, other sellers' offers sell slower.
        ("3.0.0-live-d", "prices.jsonc", ["drift", "maxDriftPercent"], 20, 30),
        ("3.0.0-live-d", "prices.jsonc", ["drift", "stepPercent"], 4, 5),
        ("3.0.0-live-d", "market.jsonc", ["simulatedSales", "normalSellChancePerHour"], 0.25, 0.09),
        ("3.0.0-live-d", "market.jsonc", ["simulatedSales", "dealSpeedup"], 3, 1.5),
        ("3.0.0-live", "prices.jsonc", ["guns", "offerMinPercent"], -12, -30),
        ("3.0.0-live", "prices.jsonc", ["guns", "offerMaxPercent"], 0, 20),
        ("3.0.0-live", "prices.jsonc", ["guns", "stockOfferMinPercent"], -15, -30),
        ("3.0.0-live", "prices.jsonc", ["guns", "stockOfferMaxPercent"], -3, 20),
        ("3.0.0-live", "weapons.jsonc", ["presets", "stripped", "weight"], 0.3, 0.12),
        ("3.0.0-live", "weapons.jsonc", ["presets", "stock", "weight"], 0.35, 0.1),
        ("3.0.0-live", "weapons.jsonc", ["presets", "stock", "dearWeight"], 0.15, 0.08),
        ("3.0.0-live", "weapons.jsonc", ["presets", "modded", "weight"], 0.12, 0.45),
        ("3.0.0-live", "weapons.jsonc", ["presets", "modded", "dearWeight"], 0.35, 0.7),
        ("3.0.0-live", "weapons.jsonc", ["presets", "broken", "weight"], 0.25, 0.08),
        ("3.0.0-live", "weapons.jsonc", ["presets", "gutted", "weight"], 0.06, 0.02),
        ("3.0.0-live", "weapons.jsonc", ["presets", "budget", "weight"], 0.3, 0.35),
        ("3.0.0-live", "weapons.jsonc", ["presets", "ground", "weight"], 0.45, 0.85),
        ("3.0.0-live", "weapons.jsonc", ["presets", "ground", "dearWeight"], 0.25, 0.85),
        ("3.0.0-live", "weapons.jsonc", ["presets", "ground", "magazine"], 0.85, 0.97),
        ("3.0.0-live", "weapons.jsonc", ["presets", "loadedMagazineChance"], 0.3, 0.45),
        ("3.0.0-live", "weapons.jsonc", ["presets", "nearStockMin"], 5, 1),
        ("3.0.0-live", "weapons.jsonc", ["presets", "nearStockMax"], 15, 4),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "keys.mechanicalKeys"], double.NaN, 1.07),
        ("3.0.0-live", "listings.jsonc", ["listings", "categoryMultipliers", "weapons.melee"], double.NaN, 1.13),
        ("3.0.0-live", "condition.jsonc", ["keys", "oneUsePricePercent"], 40, 25),
        ("3.0.0-live", "condition.jsonc", ["markedKeys", "oneUsePricePercent"], 45, 40),
        ("3.0.0-live", "condition.jsonc", ["keycards", "oneUsePricePercent"], 25, 20),
        ("3.0.0-live", "condition.jsonc", ["meds", "amountPriceWeight"], 0.85, 1),
        // The first 3.0.0 build ran the updates above out of order, which left these on an older default.
        ("3.0.0-order", "market.jsonc", ["simulatedSales", "normalSellChancePerHour"], 0.09, 0.04),
        ("3.0.0-order", "market.jsonc", ["simulatedSales", "dealSpeedup"], 1.5, 20),
        ("3.0.0-order", "market.jsonc", ["simulatedSales", "dealGoneMinMinutes"], 10, 1),
        ("3.0.0-order", "market.jsonc", ["simulatedSales", "dealGoneMaxMinutes"], 90, 6),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "max"], 350, 500),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "topChance"], 0.002, 0.01),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "topBulkChance"], 0.03, 0.06),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "everydayMax"], 75, 100),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "regularChance"], 0.2, 0.25),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "flipperChance"], 0.5, 0.65),
        ("3.0.0-order", "market.jsonc", ["sellerRating", "newSellerChance"], 0.15, 0.05),
        ("3.0.0-order", "prices.jsonc", ["guns", "offerMinPercent"], -30, -12),
        ("3.0.0-order", "prices.jsonc", ["guns", "offerMaxPercent"], 20, 0),
        ("3.0.0-order", "prices.jsonc", ["guns", "stockOfferMinPercent"], -30, -15),
        ("3.0.0-order", "prices.jsonc", ["guns", "stockOfferMaxPercent"], 20, -3),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armbands"], 0.94, 2.35),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armorPlates"], 0.65, 1.625),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.armoredRigs"], 0.86, 2.15),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.backpacks"], 0.81, 2.025),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.bodyArmor"], 0.84, 2.1),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.chestRigs"], 0.56, 1.4),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.containers"], 0.8, 2),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.eyewear"], 0.56, 1.4),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.faceCovers"], 0.85, 2.125),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.headphones"], 0.82, 2.05),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.headwear"], 0.76, 1.9),
        ("3.0.0-order", "listings.jsonc", ["listings", "categoryMultipliers", "gear.helmetAttachments"], 0.76, 1.9),
        ("3.0.0-order", "prices.jsonc", ["sellers", "trollChance"], 0.012, 0.019),
        ("3.0.0-order", "prices.jsonc", ["sellers", "trollMaxMultiplier"], 20, 18),
        ("3.0.0-order", "weapons.jsonc", ["presets", "stripped", "weight"], 0.12, 0.21),
        ("3.0.0-order", "weapons.jsonc", ["presets", "stock", "weight"], 0.1, 0.22),
        ("3.0.0-order", "weapons.jsonc", ["presets", "stock", "dearWeight"], 0.08, 0.12),
        ("3.0.0-order", "weapons.jsonc", ["presets", "found", "grip"], 0.95, 0.85),
        ("3.0.0-order", "weapons.jsonc", ["presets", "found", "other"], 0.9, 0.85),
        ("3.0.0-order", "weapons.jsonc", ["presets", "found", "factory"], 0.12, 0.16),
        ("3.0.0-order", "weapons.jsonc", ["presets", "found", "goodMagazineChance"], 0.3, 0.22),
        ("3.0.0-order", "weapons.jsonc", ["presets", "modded", "weight"], 0.45, 0.28),
        ("3.0.0-order", "weapons.jsonc", ["presets", "modded", "dearWeight"], 0.7, 0.52),
        ("3.0.0-order", "weapons.jsonc", ["presets", "modded", "grip"], 1, 0.95),
        ("3.0.0-order", "weapons.jsonc", ["presets", "modded", "other"], 0.95, 0.88),
        ("3.0.0-order", "weapons.jsonc", ["presets", "modded", "goodMagazineChance"], 0.6, 0.5),
        ("3.0.0-order", "weapons.jsonc", ["presets", "broken", "weight"], 0.08, 0.16),
        ("3.0.0-order", "weapons.jsonc", ["presets", "gutted", "weight"], 0.02, 0.04),
        ("3.0.0-order", "weapons.jsonc", ["presets", "budget", "weight"], 0.35, 0.32),
        ("3.0.0-order", "weapons.jsonc", ["presets", "ground", "weight"], 0.85, 0.65),
        ("3.0.0-order", "weapons.jsonc", ["presets", "ground", "dearWeight"], 0.85, 0.55),
        ("3.0.0-order", "weapons.jsonc", ["presets", "ground", "magazine"], 0.97, 0.91),
        ("3.0.0-order", "weapons.jsonc", ["presets", "loadedMagazineChance"], 0.45, 0.38),
        ("3.0.0-order", "weapons.jsonc", ["presets", "nearStockMin"], 1, 3),
        ("3.0.0-order", "weapons.jsonc", ["presets", "nearStockMax"], 4, 10),
        ("3.0.0-order", "weapons.jsonc", ["presets", "comboTacticalWeight"], 1, 2)
    ];

    // The 3.0.0 updates in the order they were made (the table groups them by setting). Updates not named here come first.
    private static readonly string[] UpdateOrder =
    [
        "3.0.0", "3.0.0-live", "3.0.0-live-b", "3.0.0-live-c", "3.0.0-live-d", "3.0.0-fuller", "3.0.0-keys-back", "3.0.0-consumables-back",
        "3.0.0-badges-back", "3.0.0-balance", "3.0.0-badges-b", "3.0.0-gear-x2.5", "3.0.0-keys-c", "3.0.0-order"
    ];

    private const string UpdatesFile = "applied-updates.json";

    // Lists of numbers whose default changed: a list still at the old default takes the new one once.
    private static readonly (string Update, string File, string[] Path, double[] Old, double[] New)[] ChangedLists =
    [
        ("3.0.0-live-lists", "listings.jsonc", ["itemsPerOffer", "grenadeWeights"], [1, 4, 3, 1, 0.5, 0.25, 0.1, 0.05], [19, 10, 8, 6, 10, 5, 4, 3, 2, 9]),
        ("3.0.0-live-lists", "listings.jsonc", ["itemsPerOffer", "fullMedWeights"], [70, 16, 8, 3.5, 1.5, 1], [45, 14, 8, 5, 11, 3, 2, 2, 1, 6])
    ];

    private bool MoveOldLists()
    {
        var applied = DataFiles.Read<List<string>>(UpdatesFile) ?? [];
        var pending = ChangedLists.Where(change => !applied.Contains(change.Update)).ToList();
        if (pending.Count == 0)
        {
            return false;
        }

        var moved = 0;
        foreach (var group in pending.GroupBy(change => change.File))
        {
            try
            {
                if (FileValues(group.Key) is not JsonObject values)
                {
                    continue;
                }

                var defaults = FileDefaults(group.Key);
                foreach (var change in group)
                {
                    var section = change.Path[..^1].Aggregate((JsonNode?)values, (node, key) => node?[key]) as JsonObject;
                    var key = change.Path[^1];
                    if (section?[key] is JsonArray list && list.Count == change.Old.Length
                        && list.Select((node, i) => node is JsonValue value && value.TryGetValue<double>(out var number) && Math.Abs(number - change.Old[i]) < 1e-9).All(same => same))
                    {
                        section[key] = new JsonArray(change.New.Select(number => (JsonNode?)JsonValue.Create(number)).ToArray());
                        (change.Path[..^1].Aggregate(defaults, (node, part) => node?[part]) as JsonObject)?.Remove(key);
                        moved++;
                    }
                }

                var path = Path.Combine(ModPath, ConfigFolder, group.Key);
                var text = File.ReadAllText(path);
                var updated = JsoncPort.Apply(text, values, defaults);
                if (updated != text)
                {
                    File.WriteAllText(path, updated);
                }
            }
            catch (Exception ex)
            {
                logger.Warning($"[BetterFlea] Could not update {ConfigFolder}/{group.Key} to this version's defaults ({ex.Message})");
            }
        }

        applied.AddRange(pending.Select(change => change.Update).Distinct());
        DataFiles.Write(UpdatesFile, applied);
        if (moved > 0)
        {
            logger.Info($"[BetterFlea] {moved} list(s) still at an old default were moved to this version's default.");
        }

        return moved > 0;
    }

    private static JsonNode? At(JsonNode? node, string[] path) => path.Aggregate(node, (at, key) => (at as JsonObject)?[key]);

    private bool MoveOldDefaults()
    {
        var applied = DataFiles.Read<List<string>>(UpdatesFile) ?? [];
        var pending = ChangedDefaults.Where(change => !applied.Contains(change.Update)).OrderBy(change => Array.IndexOf(UpdateOrder, change.Update)).ToList();
        if (pending.Count == 0)
        {
            return false;
        }

        var moved = 0;
        foreach (var group in pending.GroupBy(change => change.File))
        {
            try
            {
                if (FileValues(group.Key) is not JsonObject values)
                {
                    continue;
                }

                // A setting already at this version's default stays: a new default can equal an older one further back.
                var current = FileDefaults(group.Key);
                var settled = group.Select(change => change.Path).Where(path => At(values, path) is { } now && JsonNode.DeepEquals(now, At(current, path)))
                    .Select(path => string.Join('/', path)).ToHashSet();
                var movedHere = new List<string[]>();
                foreach (var change in group)
                {
                    if (settled.Contains(string.Join('/', change.Path)))
                    {
                        continue;
                    }

                    var section = change.Path[..^1].Aggregate((JsonNode?)values, (node, key) => node?[key]) as JsonObject;
                    var key = change.Path[^1];
                    // A true/false setting goes as 1/0.
                    var flag = section?[key] is JsonValue boolValue && boolValue.TryGetValue<bool>(out var on) ? on : (bool?)null;
                    if (double.IsNaN(change.Old) ? section is not null && !section.ContainsKey(key)
                        : flag is { } set ? (set ? 1 : 0) == change.Old
                        : section?[key] is JsonValue value && value.TryGetValue<double>(out var number) && Math.Abs(number - change.Old) < 1e-9)
                    {
                        moved++;
                        // A new default of NaN: the entry is gone from the defaults (a table entry that now does nothing).
                        if (double.IsNaN(change.New))
                        {
                            section!.Remove(key);
                            continue;
                        }

                        section![key] = flag is not null ? JsonValue.Create(change.New != 0) : JsonValue.Create(change.New);
                        movedHere.Add(change.Path);
                    }
                }

                var path = Path.Combine(ModPath, ConfigFolder, group.Key);
                var text = File.ReadAllText(path);
                // A moved setting matches its new default, and the port leaves those out, so take it out of the defaults:
                // a new table entry or a new key in an object the file already has would otherwise never be written.
                var defaults = FileDefaults(group.Key);
                foreach (var movedPath in movedHere)
                {
                    (movedPath[..^1].Aggregate(defaults, (node, key) => node?[key]) as JsonObject)?.Remove(movedPath[^1]);
                }

                var updated = JsoncPort.Apply(text, values, defaults);
                if (updated != text)
                {
                    File.WriteAllText(path, updated);
                }
            }
            catch (Exception ex)
            {
                logger.Warning($"[BetterFlea] Could not update {ConfigFolder}/{group.Key} to this version's defaults ({ex.Message})");
            }
        }

        applied.AddRange(pending.Select(change => change.Update).Distinct());
        DataFiles.Write(UpdatesFile, applied);
        if (moved > 0)
        {
            logger.Info($"[BetterFlea] {moved} setting(s) still at an old default were moved to this version's default.");
        }

        return moved > 0;
    }

    private ModConfig LoadSplit()
    {
        var flea = LoadOrDefault<FleaConfig>(InFolder("flea.jsonc"));
        var listings = LoadOrDefault<ListingsFile>(InFolder("listings.jsonc"));
        var condition = LoadOrDefault<Offers.UsedListingsConfig>(InFolder("condition.jsonc"));
        var weapons = LoadOrDefault<WeaponsFile>(InFolder("weapons.jsonc"));
        var armor = LoadOrDefault<Offers.ArmorOffersConfig>(InFolder("armor.jsonc"));
        var market = LoadOrDefault<MarketFile>(InFolder("market.jsonc"));
        var prices = LoadOrDefault<Prices.PricesConfig>(InFolder("prices.jsonc"));
        var selling = LoadOrDefault<Selling.PlayerSellingConfig>(InFolder("selling.jsonc"));
        var economy = LoadOrDefault<Prices.EconomyFile>(InFolder("economy.jsonc"));
        var debug = LoadOrDefault<DebugFile>(InFolder("debug.jsonc"));
        var web = LoadOrDefault<WebConfig>(InFolder("web.jsonc"));

#if SPT5
        // Better Flea's own level lock, up to 2.x. The game has its own since SPT 5.0 (itemUnlockLevels).
        flea.Unknown?.Remove("levelLock");
#endif
        WarnUnknown(flea.Unknown, InFolder("flea.jsonc"), "");
        WarnUnknown(listings.Unknown, InFolder("listings.jsonc"), "");
        WarnUnknown(condition.Unknown, InFolder("condition.jsonc"), "");
        WarnUnknown(weapons.Unknown, InFolder("weapons.jsonc"), "");
        WarnUnknown(weapons.Presets.Unknown, InFolder("weapons.jsonc"), "presets.");
        WarnUnknown(weapons.ModdedParts.Unknown, InFolder("weapons.jsonc"), "moddedParts.");
        WarnUnknown(armor.Unknown, InFolder("armor.jsonc"), "");
        WarnUnknown(market.Unknown, InFolder("market.jsonc"), "");
        WarnUnknown(prices.Unknown, InFolder("prices.jsonc"), "");
        WarnUnknown(selling.Unknown, InFolder("selling.jsonc"), "");
        WarnUnknown(economy.Unknown, InFolder("economy.jsonc"), "");
        WarnUnknown(debug.Unknown, InFolder("debug.jsonc"), "");
        WarnUnknown(web.Unknown, InFolder("web.jsonc"), "");

        return new ModConfig
        {
            Flea = flea,
            GeneratedOffers = new Offers.GeneratedOffersConfig
            {
                Listings = listings.Listings,
                ItemsPerOffer = listings.ItemsPerOffer,
                OfferCurrency = listings.OfferCurrency,
                UsedItems = condition,
                Presets = weapons.Presets,
                PlayerGuns = weapons.PlayerGuns,
                ModdedParts = weapons.ModdedParts,
                Armor = armor,
                OfferExpiry = market.OfferExpiry,
                SimulatedSales = market.SimulatedSales,
                SoldBeforeYouChance = market.SoldBeforeYouChance,
                BarterOffers = market.BarterOffers,
                SellerRating = market.SellerRating,
                SellerBadges = market.SellerBadges,
                RegularSellers = market.RegularSellers,
                MarketEvents = market.MarketEvents,
                Packs = market.Packs
            },
            Prices = prices,
            PlayerSelling = selling,
            Economy = economy,
            DebugLogging = debug.DebugLogging,
            SaleSpeed = Math.Clamp(debug.SaleSpeed, 1.0, 1000.0),
            ShowSaleOdds = debug.ShowSaleOdds,
            Web = web
        };
    }

    // Raised after the settings are reloaded, so anything copied into SPT at startup can follow.
    public event Action? Changed;

    // A settings file was saved from the settings page.
    public event Action<string>? Saved;

    private readonly object _saveLock = new();

    // The files the web page edits, in page order. web.jsonc isn't one of them: the page can't change its own password.
    public static readonly string[] PageFiles =
        ["flea.jsonc", "listings.jsonc", "condition.jsonc", "weapons.jsonc", "armor.jsonc", "market.jsonc", "prices.jsonc", "selling.jsonc", "economy.jsonc", "debug.jsonc"];

    private static Type FileType(string file) => file switch
    {
        "flea.jsonc" => typeof(FleaConfig),
        "listings.jsonc" => typeof(ListingsFile),
        "condition.jsonc" => typeof(Offers.UsedListingsConfig),
        "weapons.jsonc" => typeof(WeaponsFile),
        "armor.jsonc" => typeof(Offers.ArmorOffersConfig),
        "market.jsonc" => typeof(MarketFile),
        "prices.jsonc" => typeof(Prices.PricesConfig),
        "selling.jsonc" => typeof(Selling.PlayerSellingConfig),
        "economy.jsonc" => typeof(Prices.EconomyFile),
        "debug.jsonc" => typeof(DebugFile),
        _ => throw new ArgumentException($"Not a settings file: {file}")
    };

    private static readonly JsonSerializerOptions Lenient = new() { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public string FileText(string file) => File.ReadAllText(Path.Combine(ModPath, ConfigFolder, file));

    // The file's settings as the server reads them: defaults filled in, unknown names left out.
    public JsonNode? FileValues(string file)
    {
        var type = FileType(file);
        object? values;
        try
        {
            values = JsonSerializer.Deserialize(FileText(file), type, Lenient);
        }
        catch (Exception)
        {
            values = null;
        }

        return JsonSerializer.SerializeToNode(DropUnknown(values ?? Activator.CreateInstance(type)!), type, JsonPortOptions);
    }

    public static JsonNode? FileDefaults(string file)
    {
        var type = FileType(file);
        return JsonSerializer.SerializeToNode(Activator.CreateInstance(type), type, JsonPortOptions);
    }

    // Writes new values into the file (its notes stay as they are) and reloads. Null when it worked, otherwise why not.
    public string? Save(string file, JsonNode values)
    {
        var type = FileType(file);
        try
        {
            JsonSerializer.Deserialize(values.ToJsonString(), type, Lenient);
        }
        catch (Exception ex)
        {
            return $"Not a valid value: {ex.Message}";
        }

        lock (_saveLock)
        {
            var path = Path.Combine(ModPath, ConfigFolder, file);
            var text = File.ReadAllText(path);
            var updated = JsoncPort.Apply(text, values, FileDefaults(file));
            if (updated != text)
            {
                File.WriteAllText(path, updated);
            }

            Reload();
        }

        Saved?.Invoke(file);
        return null;
    }

    public void Reload()
    {
        Mod = LoadSplit();
        Validate();
        Changed?.Invoke();
    }

    private static object DropUnknown(object settings)
    {
        foreach (var property in settings.GetType().GetProperties())
        {
            if (property.Name == "Unknown" && property.CanWrite)
            {
                property.SetValue(settings, null);
            }
            else if (property.PropertyType.Namespace?.StartsWith("BetterFlea", StringComparison.Ordinal) == true
                && property.GetIndexParameters().Length == 0 && property.GetValue(settings) is { } child)
            {
                DropUnknown(child);
            }
        }

        return settings;
    }

    private static string InFolder(string file) => Path.Combine(ConfigFolder, file);

    // Ported once, then deleted. A marker left by earlier test builds means it was already ported.
    private const string OldPortedMarker = ".ported-config.jsonc";

    private void PortOldConfig()
    {
        var oldPath = Path.Combine(ModPath, OldConfigFile);
        var markerPath = Path.Combine(ModPath, ConfigFolder, OldPortedMarker);
        if (File.Exists(markerPath))
        {
            File.Delete(markerPath);
            if (File.Exists(oldPath))
            {
                File.Delete(oldPath);
                logger.Warning($"[BetterFlea] Deleted {OldConfigFile}: its settings were already copied into the {ConfigFolder} folder.");
            }

            return;
        }

        if (!File.Exists(oldPath))
        {
            return;
        }

        try
        {
            var old = LoadOrDefault<ModConfig>(OldConfigFile);

            old.Flea.Unknown = null;
            old.GeneratedOffers.Presets.Unknown = null;
            old.GeneratedOffers.UsedItems.Unknown = null;
            old.GeneratedOffers.Armor.Unknown = null;
            old.Prices.Unknown = null;
            old.PlayerSelling.Unknown = null;

            var sections = new (string File, object Values, object Defaults)[]
            {
                ("flea.jsonc", old.Flea, new FleaConfig()),
                ("listings.jsonc", new ListingsFile { Listings = old.GeneratedOffers.Listings, ItemsPerOffer = old.GeneratedOffers.ItemsPerOffer, OfferCurrency = old.GeneratedOffers.OfferCurrency }, new ListingsFile()),
                ("condition.jsonc", old.GeneratedOffers.UsedItems, new Offers.UsedListingsConfig()),
                ("weapons.jsonc", new WeaponsFile { Presets = old.GeneratedOffers.Presets, PlayerGuns = old.GeneratedOffers.PlayerGuns }, new WeaponsFile()),
                ("armor.jsonc", old.GeneratedOffers.Armor, new Offers.ArmorOffersConfig()),
                ("market.jsonc", new MarketFile
                {
                    OfferExpiry = old.GeneratedOffers.OfferExpiry, SimulatedSales = old.GeneratedOffers.SimulatedSales,
                    SoldBeforeYouChance = old.GeneratedOffers.SoldBeforeYouChance, BarterOffers = old.GeneratedOffers.BarterOffers,
                    SellerRating = old.GeneratedOffers.SellerRating, Packs = old.GeneratedOffers.Packs
                }, new MarketFile()),
                ("prices.jsonc", old.Prices, new Prices.PricesConfig()),
                ("selling.jsonc", old.PlayerSelling, new Selling.PlayerSellingConfig()),
                ("debug.jsonc", new DebugFile { DebugLogging = old.DebugLogging }, new DebugFile())
            };

            var changed = 0;
            foreach (var (file, values, defaults) in sections)
            {
                var path = Path.Combine(ModPath, ConfigFolder, file);
                var text = File.ReadAllText(path);
                var ported = JsoncPort.Apply(text, JsonSerializer.SerializeToNode(values, values.GetType(), JsonPortOptions),
                    JsonSerializer.SerializeToNode(defaults, defaults.GetType(), JsonPortOptions));
                if (ported != text)
                {
                    File.WriteAllText(path, ported);
                    changed++;
                }
            }

            File.Delete(oldPath);
            logger.Warning($"[BetterFlea] Your settings from {OldConfigFile} were copied into the {ConfigFolder} folder ({changed} file(s) changed) "
                + $"and {OldConfigFile} was deleted. Change settings in the {ConfigFolder} folder from now on.");
        }
        catch (Exception ex)
        {
            logger.Warning($"[BetterFlea] Could not copy the settings from {OldConfigFile} into the {ConfigFolder} folder, so they're not used. "
                + $"Copy any you changed by hand, then delete {OldConfigFile}. ({ex.Message})");
        }
    }

    private static readonly JsonSerializerOptions JsonPortOptions = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    private void Validate()
    {
        if (Mod.Prices.PriceMultiplier <= 0)
        {
            logger.Warning("[BetterFlea] priceMultiplier (configs/prices.jsonc) must be > 0, resetting to 1.0");
            Mod.Prices.PriceMultiplier = 1.0;
        }

        Mod.Prices.PriceMultiplier = Math.Min(Mod.Prices.PriceMultiplier, 10);

        var listings = Mod.GeneratedOffers.Listings;
        listings.Multiplier = ClampListingMultiplier(listings.Multiplier, "multiplier");
        listings.CategoryMultipliers = new Dictionary<string, double>(listings.CategoryMultipliers, StringComparer.OrdinalIgnoreCase);
        foreach (var name in listings.CategoryMultipliers.Keys.ToList())
        {
            if (!FleaCategories.Names.Contains(name))
            {
                logger.Warning($"[BetterFlea] Unknown category '{name}' in listings.categoryMultipliers (configs/listings.jsonc), ignoring. Use names like 'keys.markedKeys'.");
                listings.CategoryMultipliers.Remove(name);
                continue;
            }

            listings.CategoryMultipliers[name] = ClampListingMultiplier(listings.CategoryMultipliers[name], name);
        }

        listings.RarityMultipliers = new Dictionary<string, double>(listings.RarityMultipliers, StringComparer.OrdinalIgnoreCase);

        var onDemand = listings.OnDemand;
        onDemand.StartShare = Math.Clamp(onDemand.StartShare, 0.0, 1.0);
        onDemand.MinStartOffers = Math.Max(1, onDemand.MinStartOffers);
        onDemand.KeepPages = Math.Max(0, onDemand.KeepPages);
        onDemand.KeepSeconds = Math.Max(10.0, onDemand.KeepSeconds);
        onDemand.MaxExtraOffers = Math.Max(0, onDemand.MaxExtraOffers);
        onDemand.MaxItemsPerSearch = Math.Max(1, onDemand.MaxItemsPerSearch);

        var used = Mod.GeneratedOffers.UsedItems;
        foreach (var settings in new[] { used.Keys, used.MarkedKeys, used.Keycards })
        {
            settings.UsedChance = Math.Clamp(settings.UsedChance, 0.0, 1.0);
            settings.UsesLeftFalloff = Math.Clamp(settings.UsesLeftFalloff, 0.0, 2.0);
            settings.OneUsePricePercent = Math.Clamp(settings.OneUsePricePercent, 1.0, 100.0);
            settings.OneDownChance = Math.Clamp(settings.OneDownChance, 0.0, 1.0);
            foreach (var rarity in settings.UsedChanceByRarity.Keys.ToList())
            {
                settings.UsedChanceByRarity[rarity] = Math.Clamp(settings.UsedChanceByRarity[rarity], 0.0, 100.0);
            }
        }

        var gunWear = used.Guns;
        gunWear.RepairBuffChance = Math.Clamp(gunWear.RepairBuffChance, 0.0, 1.0);
        gunWear.BossGunGroundShare = Math.Clamp(gunWear.BossGunGroundShare, 0.0, 1.0);
        gunWear.BossGunWear = Math.Clamp(gunWear.BossGunWear, 0.0, 1.0);

        foreach (var settings in new[] { used.Meds, used.FoodAndDrink, used.Fuel, used.RepairKits })
        {
            settings.UsedChance = Math.Clamp(settings.UsedChance, 0.0, 1.0);
            settings.LowAmountBias = Math.Clamp(settings.LowAmountBias, 0.1, 10.0);
            settings.UsedPricePercent = Math.Clamp(settings.UsedPricePercent, 1.0, 100.0);
            settings.AmountPriceWeight = Math.Clamp(settings.AmountPriceWeight, 0.0, 1.0);
        }

        var delay = Mod.PlayerSelling.SaleDelay;
        delay.MinMinutes = Math.Max(0.0, delay.MinMinutes);
        delay.MaxMinutes = Math.Max(0.0, delay.MaxMinutes);
        delay.NoDelayChance = Math.Clamp(delay.NoDelayChance, 0.0, 1.0);
        delay.ExpensivePercent = Math.Clamp(delay.ExpensivePercent, 10.0, 500.0);
        delay.NeverSellsPercent = Math.Clamp(delay.NeverSellsPercent, delay.ExpensivePercent + 5, 1000.0);
        delay.OverpriceRoubles = Math.Clamp(delay.OverpriceRoubles, 0.0, 10000000.0);
        delay.OverpriceRoublesMaxPercent = Math.Clamp(delay.OverpriceRoublesMaxPercent, 0.0, 1000.0);
        delay.OverpriceDearShrink = Math.Clamp(delay.OverpriceDearShrink, 0.0, 1.0);
        delay.OverpriceWaitMinutes = Math.Clamp(delay.OverpriceWaitMinutes, 0.0, 600.0);
        delay.DearFromRoubles = Math.Clamp(delay.DearFromRoubles, 1000.0, 100000000.0);
        delay.GearOverpricePercent = Math.Clamp(delay.GearOverpricePercent, 1.0, 100.0);
        delay.GearDearFromRoubles = Math.Clamp(delay.GearDearFromRoubles, 1000.0, 100000000.0);
        delay.WreckedWaitMultiplier = Math.Clamp(delay.WreckedWaitMultiplier, 1.0, 20.0);
        delay.CheaperWaitMultiplier = Math.Clamp(delay.CheaperWaitMultiplier, 1.0, 20.0);
        Mod.Prices.UnusableKeys.PricePercent = Math.Clamp(Mod.Prices.UnusableKeys.PricePercent, 1.0, 100.0);
        Mod.Prices.UnusableKeys.Keys ??= [];
        Mod.Prices.AmmoPremium.MinPenetration = Math.Clamp(Mod.Prices.AmmoPremium.MinPenetration, 0.0, 100.0);
        Mod.Prices.AmmoPremium.FullPenetration = Math.Clamp(Mod.Prices.AmmoPremium.FullPenetration, Mod.Prices.AmmoPremium.MinPenetration + 1, 101.0);
        Mod.Prices.AmmoPremium.MaxMultiplier = Math.Clamp(Mod.Prices.AmmoPremium.MaxMultiplier, 1.0, 10.0);
        delay.RareWaitMultiplier = Math.Clamp(delay.RareWaitMultiplier, 0.0, 10.0);
        delay.SuperrareWaitMultiplier = Math.Clamp(delay.SuperrareWaitMultiplier, 0.0, 10.0);
        delay.OverpriceDearSlowdown = Math.Clamp(delay.OverpriceDearSlowdown, 0.0, 1.0);
        if (delay.MinMinutes > delay.MaxMinutes)
        {
            logger.Warning("[BetterFlea] saleDelay.minMinutes (configs/selling.jsonc) is above maxMinutes, swapping them.");
            (delay.MinMinutes, delay.MaxMinutes) = (delay.MaxMinutes, delay.MinMinutes);
        }

        var buyers = Mod.PlayerSelling.Buyers;
        buyers.RarityMultipliers = new Dictionary<string, double>(buyers.RarityMultipliers, StringComparer.OrdinalIgnoreCase);
        foreach (var rarity in buyers.RarityMultipliers.Keys.ToList())
        {
            buyers.RarityMultipliers[rarity] = Math.Clamp(buyers.RarityMultipliers[rarity], 0.1, 20.0);
        }

        var saleTime = Mod.PlayerSelling.SaleTime;
        (saleTime.CommonMinMinutes, saleTime.CommonMaxMinutes) = SaleWindow(saleTime.CommonMinMinutes, saleTime.CommonMaxMinutes);
        (saleTime.RareMinMinutes, saleTime.RareMaxMinutes) = SaleWindow(saleTime.RareMinMinutes, saleTime.RareMaxMinutes);
        (saleTime.SuperrareMinMinutes, saleTime.SuperrareMaxMinutes) = SaleWindow(saleTime.SuperrareMinMinutes, saleTime.SuperrareMaxMinutes);

        var access = Mod.PlayerSelling.FleaAccess;
        access.UnlockLevel = access.UnlockLevel <= 0 ? 15 : Math.Clamp(access.UnlockLevel, 1, 79);
        access.OfferSlotsMultiplier = Math.Clamp(access.OfferSlotsMultiplier, 0.1, 20.0);
        access.ExtraOfferSlots = Math.Clamp(access.ExtraOfferSlots, -20, 100);
        access.RepGainMultiplier = Math.Clamp(access.RepGainMultiplier, 0.0, 100.0);
        access.ListingFeeMultiplier = Math.Clamp(access.ListingFeeMultiplier, 0.0, 10.0);

        var perOffer = Mod.GeneratedOffers.ItemsPerOffer;
        foreach (var profile in new[] { perOffer.Bulk, perOffer.Stock, perOffer.Few })
        {
            profile.Falloff = Math.Clamp(profile.Falloff, 0.0, 1.0);
            profile.Max = Math.Clamp(profile.Max, 1, 100);
        }

        foreach (var rarity in listings.RarityMultipliers.Keys.ToList())
        {
            listings.RarityMultipliers[rarity] = ClampListingMultiplier(listings.RarityMultipliers[rarity], rarity);
        }

        Mod.Prices.Floor.MarginPercent = Math.Clamp(Mod.Prices.Floor.MarginPercent, 0.0, 500.0);

        Mod.GeneratedOffers.Presets.LoadedMagazineChance = Math.Clamp(Mod.GeneratedOffers.Presets.LoadedMagazineChance, 0.0, 1.0);

        var expiry = Mod.GeneratedOffers.OfferExpiry;
        expiry.MinMinutes = Math.Clamp(expiry.MinMinutes, 5, 10080);
        expiry.MaxMinutes = Math.Clamp(expiry.MaxMinutes, expiry.MinMinutes, 10080);
        expiry.LongStackMin = Math.Clamp(expiry.LongStackMin, 2, 1000);
        expiry.LongChance = Math.Clamp(expiry.LongChance, 0.0, 1.0);
        expiry.Freshness = Math.Clamp(expiry.Freshness, 1.0, 20.0);

        var rating = Mod.GeneratedOffers.SellerRating;
        rating.Min = Math.Clamp(rating.Min, 0.01, 10000.0);
        rating.Max = Math.Clamp(rating.Max, rating.Min, 10000.0);
        rating.NewSellerChance = Math.Clamp(rating.NewSellerChance, 0.0, 1.0);
        rating.RegularChance = Math.Clamp(rating.RegularChance, 0.0, 1.0);
        rating.FlipperChance = Math.Clamp(rating.FlipperChance, 0.0, 1.0);
        var armor = Mod.GeneratedOffers.Armor;
        armor.FlippedDownChance = Math.Clamp(armor.FlippedDownChance, 0.0, 1.0);
        armor.HelmetAttachmentChance = Math.Clamp(armor.HelmetAttachmentChance, 0.0, 1.0);
        armor.NoFaceShieldChance = Math.Clamp(armor.NoFaceShieldChance, 0.0, 1.0);
        armor.NoFaceShieldScamChance = Math.Clamp(armor.NoFaceShieldScamChance, 0.0, 1.0);
        armor.FaceShieldChance = Math.Clamp(armor.FaceShieldChance, 0.0, 1.0);
        armor.HelmetDamage = Math.Clamp(armor.HelmetDamage, 0.0, 1.0);
        armor.RepairBuffChance = Math.Clamp(armor.RepairBuffChance, 0.0, 1.0);

        var regulars = Mod.GeneratedOffers.RegularSellers;
        regulars.Count = Math.Clamp(regulars.Count, 0, 500);
        regulars.Chance = Math.Clamp(regulars.Chance, 0.0, 1.0);

        var events = Mod.GeneratedOffers.MarketEvents;
        events.ChancePerHour = Math.Clamp(events.ChancePerHour, 0.0, 10.0);
        events.MaxActive = Math.Clamp(events.MaxActive, 0, 10);
        events.MinHours = Math.Clamp(events.MinHours, 0.25, 72.0);
        events.MaxHours = Math.Clamp(events.MaxHours, events.MinHours, 168.0);
        events.Strength = Math.Clamp(events.Strength, 0.0, 3.0);
        events.Disabled ??= new();

        var barters = Mod.GeneratedOffers.BarterOffers;
        barters.DogtagChance = Math.Clamp(barters.DogtagChance, 0.0, 1.0);
        barters.DogtagMinRoubles = Math.Clamp(barters.DogtagMinRoubles, 0.0, 100000000.0);

        var packs = Mod.GeneratedOffers.Packs;
        packs.ScamChance = Math.Clamp(packs.ScamChance, 0.0, 1.0);
        packs.Max = Math.Min(packs.Max, 50);
        packs.HugeChance = Math.Clamp(packs.HugeChance, 0.0, 1.0);
        packs.HugeMax = Math.Clamp(packs.HugeMax, 1, 200);
        packs.HugeMin = Math.Clamp(packs.HugeMin, 1, packs.HugeMax);
        rating.EverydayMax = Math.Clamp(rating.EverydayMax, rating.Min, rating.Max);
        rating.TopMax = Math.Max(rating.TopMax, rating.Max);
        rating.TopChance = Math.Clamp(rating.TopChance, 0.0, 1.0);
        rating.TopBulkChance = Math.Clamp(rating.TopBulkChance, 0.0, 1.0);

        var sales = Mod.GeneratedOffers.SimulatedSales;
        sales.EveryMinutes = Math.Clamp(sales.EveryMinutes, 1.0, 120.0);
        sales.NormalSellChancePerHour = Math.Clamp(sales.NormalSellChancePerHour, 0.0, 0.95);
        sales.TopSellChancePerHour = Math.Clamp(sales.TopSellChancePerHour, 0.0, 5.0);
        sales.DealSpeedup = Math.Clamp(sales.DealSpeedup, 1.0, 100.0);

        var playerGuns = Mod.GeneratedOffers.PlayerGuns;
        playerGuns.SavedBuildChance = Math.Clamp(playerGuns.SavedBuildChance, 0.0, 1.0);
        playerGuns.LostGunChance = Math.Clamp(playerGuns.LostGunChance, 0.0, 1.0);
        playerGuns.ScopeStripChance = Math.Clamp(playerGuns.ScopeStripChance, 0.0, 1.0);
        playerGuns.SuppressorStripChance = Math.Clamp(playerGuns.SuppressorStripChance, 0.0, 1.0);
        playerGuns.LostGunMinMinutes = Math.Max(0.0, playerGuns.LostGunMinMinutes);
        playerGuns.LostGunMaxMinutes = Math.Max(playerGuns.LostGunMinMinutes, playerGuns.LostGunMaxMinutes);
        var stacks = Mod.GeneratedOffers.ItemsPerOffer;
        foreach (var bulk in new[] { stacks.GrenadeBulk, stacks.StimBulk, stacks.FullStacks, stacks.StockGunStacks, stacks.TraderGunStacks, stacks.HelmetStacks })
        {
            bulk.Chance = Math.Clamp(bulk.Chance, 0.0, 1.0);
            bulk.Min = Math.Clamp(bulk.Min, 1, 100);
            bulk.Max = Math.Clamp(bulk.Max, bulk.Min, 100);
        }

        var sellers = Mod.Prices.Sellers;
        sellers.OverpriceChance = Math.Clamp(sellers.OverpriceChance, 0.0, 1.0);
        sellers.WornOverpriceChance = Math.Clamp(sellers.WornOverpriceChance, 0.0, 1.0);
        sellers.QuickSellChance = Math.Clamp(sellers.QuickSellChance, 0.0, 1.0);
        sellers.RoundPriceChance = Math.Clamp(sellers.RoundPriceChance, 0.0, 1.0);
        sellers.OverpriceMinPercent = Math.Clamp(sellers.OverpriceMinPercent, 0.0, 80.0);
        sellers.OverpriceMaxPercent = Math.Clamp(sellers.OverpriceMaxPercent, sellers.OverpriceMinPercent, 80.0);
        sellers.QuickSellMinPercent = Math.Clamp(sellers.QuickSellMinPercent, 0.0, 90.0);
        sellers.QuickSellMaxPercent = Math.Clamp(sellers.QuickSellMaxPercent, sellers.QuickSellMinPercent, 90.0);
        sellers.TrollChance = Math.Clamp(sellers.TrollChance, 0.0, 1.0);
        sellers.TrollGunChance = Math.Clamp(sellers.TrollGunChance, 0.0, 1.0);
        sellers.TrollMinMultiplier = Math.Clamp(sellers.TrollMinMultiplier, 1.0, 50.0);
        sellers.TrollMaxMultiplier = Math.Clamp(sellers.TrollMaxMultiplier, sellers.TrollMinMultiplier, 50.0);
        var guns = Mod.Prices.Guns;
        guns.TraderPricePercent = Math.Clamp(guns.TraderPricePercent, 10.0, 200.0);
        guns.PriceAtHalfDurabilityPercent = Math.Clamp(guns.PriceAtHalfDurabilityPercent, 1.0, 100.0);
        foreach (var shares in new[] { guns.FleaShareByLoyalty, guns.FleaShareByDifficulty })
        {
            foreach (var key in shares.Keys.ToList())
            {
                shares[key] = Math.Clamp(shares[key], 0.0, 1.0);
            }
        }

        var drift = Mod.Prices.Drift;
        drift.MaxDriftPercent = Math.Clamp(drift.MaxDriftPercent, 0.0, 90.0);
        drift.StepPercent = Math.Clamp(drift.StepPercent, 0.0, drift.MaxDriftPercent);
        drift.UpdateMinutes = Math.Max(1.0, drift.UpdateMinutes);

        var wipe = Mod.Economy.WipeCycle;
        wipe.Strength = Math.Clamp(wipe.Strength, 0.0, 3.0);
        wipe.LevelStep = Math.Clamp(wipe.LevelStep, 1, 20);
        wipe.CooldownMinutes = Math.Max(0.0, wipe.CooldownMinutes);
        wipe.EndLevel = Math.Clamp(wipe.EndLevel, 10, 100);
        wipe.Level = Math.Clamp(wipe.Level, 0, 100);
        Mod.Economy.LivePrices.RefreshHours = Math.Clamp(Mod.Economy.LivePrices.RefreshHours, 0.5, 168.0);

        var flip = Mod.PlayerSelling.FlipPenalty;
        var modded = Mod.GeneratedOffers.ModdedParts;
        modded.Percent = Math.Clamp(modded.Percent, 0.0, 1000.0);
        modded.DisabledMods ??= new();

        flip.WindowMinutes = Math.Max(1.0, flip.WindowMinutes);
        flip.FreePurchases = Math.Max(0.0, flip.FreePurchases);
        flip.MaxExtraMinutes = Math.Max(0.0, flip.MaxExtraMinutes);
        flip.FenceMultiplier = Math.Max(0.0, flip.FenceMultiplier);
        if (flip.PurchasesForMaxPenalty <= flip.FreePurchases)
        {
            logger.Warning("[BetterFlea] flipPenalty.purchasesForMaxPenalty (configs/selling.jsonc) must be above freePurchases, using freePurchases + 1.");
            flip.PurchasesForMaxPenalty = flip.FreePurchases + 1;
        }
    }

    private void WarnUnknown(Dictionary<string, System.Text.Json.JsonElement>? unknown, string file, string section)
    {
        if (unknown is not { Count: > 0 })
        {
            return;
        }

        var names = string.Join(", ", unknown.Keys.Select(key => section + key));
        logger.Warning($"[BetterFlea] Unknown setting(s) in {file}, ignored: {names}. Check the spelling, or compare with the file that ships with the mod.");
    }

    // Capped so a typo can't eat the server's RAM.
    // A set sale time's shortest and longest wait: 0 to a week, the longest never under the shortest.
    private static (double Min, double Max) SaleWindow(double min, double max)
    {
        min = Math.Clamp(min, 0.0, 10080.0);
        return (min, Math.Clamp(max, min, 10080.0));
    }

    private double ClampListingMultiplier(double value, string name)
    {
        const double max = 10.0;
        if (value < 0 || value > max)
        {
            logger.Warning($"[BetterFlea] Listing multiplier '{name}' must be between 0 and {max}, clamping.");
        }

        return Math.Clamp(value, 0.0, max);
    }

    // Write back any deleted file from the copy in the DLL. Existing files are never touched.
    private void RestoreMissingConfigs()
    {
        foreach (var file in ConfigFiles)
        {
            var path = Path.Combine(ModPath, ConfigFolder, file);
            if (File.Exists(path))
            {
                continue;
            }

            try
            {
                Directory.CreateDirectory(Path.Combine(ModPath, ConfigFolder));
                using var source = Assembly.GetExecutingAssembly().GetManifestResourceStream($"BetterFlea.configs.{file}")
                    ?? throw new InvalidOperationException("the default is missing from the DLL");
                using var target = File.Create(path);
                source.CopyTo(target);
                logger.Info($"[BetterFlea] {ConfigFolder}/{file} was missing, so a new one was made with the default settings.");
            }
            catch (Exception ex)
            {
                logger.Warning($"[BetterFlea] {ConfigFolder}/{file} is missing and a new one could not be made, using defaults. ({ex.Message})");
            }
        }
    }

    private T LoadOrDefault<T>(string relativeFile) where T : new()
    {
        try
        {
            return modHelper.GetJsonDataFromFile<T>(ModPath, relativeFile) ?? new T();
        }
        catch (Exception ex)
        {
            logger.Warning($"[BetterFlea] Could not read '{relativeFile}', using defaults. ({ex.Message})");
            return new T();
        }
    }
}

// Writes values into a .jsonc file's text, keeping its notes and layout. Tables that differ are
// replaced whole; settings the file doesn't have are added only when they aren't at their default.
internal static class JsoncPort
{
    // A value on one line in the files' own style: { "a": 1, "b": 2 } and [1, 2], not {"a":1,"b":2}.
    private static string Inline(JsonNode? node) => node switch
    {
        null => "null",
        JsonObject obj => obj.Count == 0 ? "{}" : "{ " + string.Join(", ", obj.Select(entry => $"{JsonSerializer.Serialize(entry.Key)}: {Inline(entry.Value)}")) + " }",
        JsonArray array => "[" + string.Join(", ", array.Select(Inline)) + "]",
        _ => node.ToJsonString()
    };
    private static readonly JsonDocumentOptions Lenient = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static string Apply(string text, JsonNode? values, JsonNode? defaults)
    {
        var edits = new List<(int Start, int End, string Text)>();
        var i = Skip(text, 0);
        if (i < text.Length && text[i] == '{' && values is JsonObject root)
        {
            Section(text, i, root, defaults as JsonObject, edits);
        }

        var result = new System.Text.StringBuilder(text);
        foreach (var (start, end, replacement) in edits.OrderByDescending(edit => edit.Start))
        {
            result.Remove(start, end - start).Insert(start, replacement);
        }

        return result.ToString();
    }

    private static void Section(string text, int open, JsonObject values, JsonObject? defaults, List<(int, int, string)> edits)
    {
        var seen = new HashSet<string>();
        string? indent = null;
        var lastEnd = -1;
        var i = open + 1;
        while (true)
        {
            i = Skip(text, i);
            if (i >= text.Length || text[i] == '}')
            {
                break;
            }

            if (text[i] == ',')
            {
                i++;
                continue;
            }

            indent ??= IndentAt(text, i);
            var keyEnd = ValueEnd(text, i);
            var key = JsonNode.Parse(text[i..keyEnd])!.GetValue<string>();
            i = Skip(text, keyEnd) + 1;
            var start = Skip(text, i);
            var end = ValueEnd(text, start);
            i = end;
            lastEnd = end;
            seen.Add(key);
            if (!values.TryGetPropertyValue(key, out var wanted))
            {
                continue;
            }

            var current = JsonNode.Parse(text[start..end], documentOptions: Lenient);
            if (current is JsonObject currentSection && wanted is JsonObject wantedSection
                && currentSection.All(entry => wantedSection.ContainsKey(entry.Key)))
            {
                Section(text, start, wantedSection, defaults?[key] as JsonObject, edits);
            }
            else if (!Same(current, wanted))
            {
                edits.Add((start, end, Inline(wanted)));
            }
        }

        // Settings the file doesn't have yet (it's from an older version) go at the end of their section.
        var close = i;
        var added = values.Where(entry => !seen.Contains(entry.Key) && !Same(entry.Value, defaults?[entry.Key]))
            .Select(entry => $"\n{indent ?? IndentAt(text, open) + "  "}\"{entry.Key}\": {Inline(entry.Value)}")
            .ToList();
        if (added.Count == 0)
        {
            return;
        }

        if (lastEnd < 0)
        {
            edits.Add((open + 1, open + 1, string.Join(",", added)));
            return;
        }

        // After the last setting's line, so a note at the end of that line stays with it.
        var lineEnd = text.IndexOf('\n', lastEnd);
        var at = lineEnd >= 0 && lineEnd < close ? lineEnd : lastEnd;
        if (at > lastEnd && text[at - 1] == '\r')
        {
            at--;
        }

        var comma = Skip(text, lastEnd) < close && text[Skip(text, lastEnd)] == ',' ? "" : ",";
        if (at == lastEnd)
        {
            edits.Add((at, at, comma + string.Join(",", added)));
            return;
        }

        if (comma.Length > 0)
        {
            edits.Add((lastEnd, lastEnd, comma));
        }

        edits.Add((at, at, string.Join(",", added)));
    }

    private static bool Same(JsonNode? a, JsonNode? b) => (a, b) switch
    {
        (null, null) => true,
        (JsonObject x, JsonObject y) => x.Count == y.Count && x.All(entry => y.TryGetPropertyValue(entry.Key, out var other) && Same(entry.Value, other)),
        (JsonArray x, JsonArray y) => x.Count == y.Count && x.Zip(y).All(pair => Same(pair.First, pair.Second)),
        (JsonValue x, JsonValue y) when x.TryGetValue<double>(out var dx) && y.TryGetValue<double>(out var dy) => Math.Abs(dx - dy) < 1e-9,
        _ => a?.ToJsonString() == b?.ToJsonString()
    };

    private static int Skip(string text, int i)
    {
        while (i < text.Length)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                i++;
            }
            else if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                i = text.IndexOf('\n', i) is var line and >= 0 ? line + 1 : text.Length;
            }
            else if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '*')
            {
                i = text.IndexOf("*/", i + 2, StringComparison.Ordinal) is var close and >= 0 ? close + 2 : text.Length;
            }
            else
            {
                break;
            }
        }

        return i;
    }

    private static int ValueEnd(string text, int i)
    {
        if (text[i] == '"')
        {
            for (i++; i < text.Length && text[i] != '"'; i++)
            {
                if (text[i] == '\\')
                {
                    i++;
                }
            }

            return i + 1;
        }

        if (text[i] is '{' or '[')
        {
            var depth = 0;
            while (i < text.Length)
            {
                i = Skip(text, i);
                if (text[i] == '"')
                {
                    i = ValueEnd(text, i);
                    continue;
                }

                depth += text[i] is '{' or '[' ? 1 : text[i] is '}' or ']' ? -1 : 0;
                i++;
                if (depth == 0)
                {
                    return i;
                }
            }

            return i;
        }

        while (i < text.Length && !char.IsWhiteSpace(text[i]) && text[i] is not (',' or '}' or ']' or '/'))
        {
            i++;
        }

        return i;
    }

    private static string IndentAt(string text, int i)
    {
        var lineStart = text.LastIndexOf('\n', Math.Max(0, i - 1)) + 1;
        return new string(' ', text[lineStart..i].TakeWhile(c => c == ' ').Count());
    }
}

// debugLogging output. Summary lines go live once the config is read; Write is only bound after
// startup so the startup offers don't flood the log.
internal static class DebugLog
{
    private static ConfigManager? _config;
    private static Action<string>? _summary;
    private static Action<string>? _write;

    private static bool On => _config?.Mod.DebugLogging == true;

    public static void BindSummaries(ConfigManager configManager, Action<string> write)
    {
        _config = configManager;
        _summary = write;
    }

    public static void Bind(ConfigManager configManager, Action<string> write)
    {
        _config = configManager;
        _write = write;
    }

    public static void Summary(Func<string> message)
    {
        if (On)
        {
            _summary?.Invoke("[BetterFlea] " + message());
        }
    }

    public static void Write(Func<string> message)
    {
        if (On)
        {
            _write?.Invoke("[BetterFlea] " + message());
        }
    }
}

// Files in data/ that last through a restart. Temp file first so a crash can't leave half a file.
// Each caller keeps its own file small.
internal static class DataFiles
{
    private static string _folder = string.Empty;
    private static JsonUtil? _json;
    private static Action<string>? _warn;
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, object> Locks = new();

    public static void Bind(string modPath, JsonUtil json, Action<string> warn)
    {
        _folder = Path.Combine(modPath, "data");
        _json = json;
        _warn = warn;
    }

    public static string PathOf(string name) => Path.Combine(_folder, name);

    public static T? Read<T>(string name) where T : class
    {
        var path = Path.Combine(_folder, name);
        if (_json is null || !File.Exists(path))
        {
            return null;
        }

        try
        {
            return _json.Deserialize<T>(File.ReadAllText(path));
        }
        catch (Exception ex)
        {
            _warn?.Invoke($"[BetterFlea] Could not read data/{name}, starting without it. ({ex.Message})");
            return null;
        }
    }

    public static void Write<T>(string name, T data)
    {
        if (_json is null || string.IsNullOrEmpty(_folder))
        {
            return;
        }

        var path = Path.Combine(_folder, name);
        lock (Locks.GetOrAdd(name, _ => new object()))
        {
            try
            {
                Directory.CreateDirectory(_folder);
                var temp = path + ".tmp";
                File.WriteAllText(temp, _json.Serialize(data));
                File.Move(temp, path, overwrite: true);
            }
            catch (Exception ex)
            {
                _warn?.Invoke($"[BetterFlea] Could not save data/{name}. ({ex.Message})");
            }
        }
    }
}