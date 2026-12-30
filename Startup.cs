using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Services.Ragfair;
using BetterFlea.Flea;
using BetterFlea.Offers;
using BetterFlea.Prices;
using BetterFlea.Selling;

namespace BetterFlea;

// Before RagfairCallbacks or the startup offers are made before the blacklist exists.
[Injectable(TypePriority = OnLoadOrder.RagfairCallbacks - 1)]
public class BetterFleaLoad(
    ISptLogger<BetterFleaLoad> logger,
    ConfigManager configManager,
    FleaCategoryFilter categoryFilter,
    FleaPriceMultipliers fleaPriceMultipliers,
    ModSupport modSupport,
    GlobalTable globalTable,
    TemplateTable templates,
#if SPT41
    NotifierHelper notifierHelper,
    NotificationSendHelper notificationSendHelper,
#endif
    ItemHelper itemHelper) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        // Each step on its own: one failing (say over an odd item from another mod) is logged and skipped, and never
        // stops the server or another mod loading.
        Step("mod check", modSupport.Check);
        Step("flea bans", categoryFilter.Apply);
#if SPT5
        Step("unlock levels", () => UnlockLevels.ApplyLevels(configManager, templates));
#endif
        Step("flea price multipliers", fleaPriceMultipliers.Apply);
        Step("condition pricing", () => UsedListingsGate.PriceUsedItemsByCondition(templates.Items));
        Step("found in raid only", () => ApplyFoundInRaidOnly(configManager, globalTable));
        Step("flea access", () =>
        {
            FleaAccess.Apply(configManager, globalTable);
#if SPT41
            FleaAccess.Bind(notifierHelper, notificationSendHelper);
#endif
            new RepGainPatch().Enable();
            if (configManager.Mod.PlayerSelling.FleaAccess.ListingFeeMultiplier != 1)
            {
                var ragfair = globalTable.Configuration.RagFair;
                logger.Info($"[BetterFlea] Listing fee x{configManager.Mod.PlayerSelling.FleaAccess.ListingFeeMultiplier:0.##}: "
                    + $"{ragfair.CommunityItemTax:0.##}% of the item's worth + {ragfair.CommunityRequirementTax:0.##}% of the price asked.");
            }
        });
        Step("listing limits", () => ListingLimits.Apply(configManager, globalTable, itemHelper));
        return Task.CompletedTask;
    }

    private void Step(string name, Action step)
    {
        try
        {
            step();
        }
        catch (Exception ex)
        {
            logger.Warning($"[BetterFlea] Startup: {name} failed and was skipped ({ex.GetType().Name}: {ex.Message}).");
        }
    }

    private static bool _foundInRaidOnlyIsOurs;

    // Only switched off again if it was this mod that switched it on, so another mod wanting FIR-only isn't overridden.
    public static void ApplyFoundInRaidOnly(ConfigManager configManager, GlobalTable globalTable)
    {
        var ragfair = globalTable.Configuration.RagFair;
        if (configManager.Mod.PlayerSelling.FoundInRaidOnly)
        {
            _foundInRaidOnlyIsOurs |= ragfair.IsOnlyFoundInRaidAllowed != true;
            ragfair.IsOnlyFoundInRaidAllowed = true;
        }
        else if (_foundInRaidOnlyIsOurs)
        {
            ragfair.IsOnlyFoundInRaidAllowed = false;
            _foundInRaidOnlyIsOurs = false;
        }
    }
}

// Last, so mods that change key uses or trader prices late are done.
[Injectable(TypePriority = int.MaxValue)]
public class BetterFleaLateLoad(
    ISptLogger<BetterFleaLateLoad> logger,
    ConfigManager configManager,
    StartupKeyOfferResync startupKeyOfferResync,
    TraderProfitAudit traderProfitAudit,
    RagfairOfferService ragfairOfferService,
    SaveServer saveServer) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        var raisedAtStartup = PriceGate.RaisedToFloor;
        PriceGate.ForgetTraderPrices();
        GunPricing.ForgetTraderPrices();
        PriceGate.FillHandbookCache();

        // Your prices for items a mod added late: set now, and the flea made again so its offers use them.
        if (LivePrices.UseOverridesAgain() > 0)
        {
            FleaRefresh.Saved("economy.jsonc");
        }

        // And once more a minute after the server is up, for a mod that adds or prices items even later.
        _ = Task.Delay(TimeSpan.FromMinutes(1)).ContinueWith(_ =>
        {
            if (LivePrices.UseOverridesAgain() > 0)
            {
                FleaRefresh.Saved("economy.jsonc");
            }
        });

        startupKeyOfferResync.Apply();
        traderProfitAudit.Run();
        PurchaseLock.CleanUp(saveServer);

        DebugLog.Summary(() => $"Flea has {ragfairOfferService.GetOffers().Count} offers (listings x{configManager.Mod.GeneratedOffers.Listings.Multiplier}).");
        if (configManager.Mod.Prices.Floor.Enabled)
        {
            DebugLog.Summary(() => $"Price floor raised {raisedAtStartup} startup offer price(s) to the best trader buy price + {configManager.Mod.Prices.Floor.MarginPercent}%.");
        }

        // Building the flea leaves a lot of garbage. Hand it back now.
        System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);

        logger.Success("[BetterFlea] Loaded.");
        DebugLog.Bind(configManager, message => logger.Info(message));
        if (configManager.Mod.DebugLogging)
        {
            logger.Warning("[BetterFlea] debugLogging is on: every price floor, drift and flip penalty decision will be logged.");
        }

        return Task.CompletedTask;
    }
}

// Items are handled by type, stats and price, so modded items just work. The few things the game only tells
// apart by name are found here and logged.
[Injectable(InjectionType.Singleton)]
public class ModSupport(
    ISptLogger<ModSupport> logger,
    IReadOnlyList<SptMod> loadedMods,
    TemplateTable templateTable,
    ItemHelper itemHelper,
    LocaleService localeService)
{
    private static readonly MongoId OpticBase = new("5448fe7a4bdc2d6f028b456b");
    private static readonly MongoId GunBase = new("5422acb9af1c889c16000029");

    public void Check()
    {
        var english = SafeEnglish();
        var items = templateTable.Items.Values.Where(item => item.Type == "Item").ToList();

        var markedKeys = items
            .Where(item => itemHelper.IsOfBaseclasses(item.Id, [FleaCategories.Key, FleaCategories.Keycard])
                && english.TryGetValue($"{item.Id} Name", out var name) && name.Contains("marked key", StringComparison.OrdinalIgnoreCase))
            .Select(item => item.Id);
        var newMarkedKeys = FleaCategories.AddMarkedKeys(markedKeys);

        var optics = items.Where(item => itemHelper.IsOfBaseclass(item.Id, OpticBase)
            && itemHelper.IsOfBaseclasses(item.Id, [new("55818ad54bdc2ddc698b4569"), new("55818acf4bdc2dde698b456b"),
                new("55818ae44bdc2dde698b456c"), new("55818aeb4bdc2ddc698b456a"), new("55818add4bdc2d5b648b456f")])).ToList();
        var byStats = optics.Where(item => !BuildQuality.IsKnownOptic(item.Id)).ToList();
        var newCalibres = items.Where(item => itemHelper.IsOfBaseclass(item.Id, GunBase))
            .Select(item => item.Properties?.AmmoCaliber ?? "")
            .Where(calibre => BuildQuality.IsBigBore(calibre) && !BuildQuality.IsListedBigBore(calibre))
            .Distinct().ToList();

        var others = loadedMods
            .Where(mod => !string.Equals(mod.ModMetadata?.ModGuid, "com.fums.betterflea", StringComparison.OrdinalIgnoreCase))
            .Select(mod => $"{mod.ModMetadata?.Name} {mod.ModMetadata?.Version}")
            .ToList();

        logger.Info($"[BetterFlea] Other server mods: {(others.Count == 0 ? "none" : string.Join(", ", others))}. "
            + $"{items.Count} items. Optics rated by type and zoom: {byStats.Count} of {optics.Count}. "
            + $"Extra full-power calibres: {(newCalibres.Count == 0 ? "none" : string.Join(", ", newCalibres.Select(calibre => calibre.Replace("Caliber", ""))))}. "
            + $"Extra marked keys: {newMarkedKeys}.");

        DebugLog.Summary(() => "Optics rated by type and zoom: " + string.Join(", ", byStats.Select(item =>
        {
            var (rating, kind, budget) = BuildQuality.OpticRating(item.Id);
            var name = english.TryGetValue($"{item.Id} ShortName", out var shortName) ? shortName : item.Name;
            return $"{name} ({kind} {rating:0.##}{(budget ? ", budget" : "")})";
        })));
    }

    private Dictionary<string, string> SafeEnglish()
    {
        try
        {
            return localeService.GetLocaleDb("en") ?? new Dictionary<string, string>();
        }
        catch (Exception)
        {
            return new Dictionary<string, string>();
        }
    }
}
