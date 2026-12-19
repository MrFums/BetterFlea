using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Flea;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class UnlockLevelsLoad(ConfigManager configManager, TemplateTable templates, GlobalTable globals) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        HandbookTree.Bind(templates);
        LevelGatePatch.Globals = globals;
        UnlockLevels.Apply(configManager, globals);
        new LevelGatePatch().Enable();
        return Task.CompletedTask;
    }
}

// Item unlock levels are the game's own since SPT 5.0 (RagfairLevelToTrade on items and handbook categories): the game
// shows them and SPT checks them (RagfairLevelService). They match live item for item, so Better Flea's own version
// from 4.1 is gone and only this switch is left. On (the default) touches nothing, so another mod's choice stays.
// Players see a change when they next log in (the game reads globals at login).
internal static class UnlockLevels
{
    private static bool _offIsOurs;

    public static void Apply(ConfigManager configManager, GlobalTable globals)
    {
        var ragfair = globals.Configuration.RagFair;
        if (!configManager.Mod.Flea.ItemUnlockLevels)
        {
            _offIsOurs |= ragfair.RagfairMinUserLevelByCategory;
            ragfair.RagfairMinUserLevelByCategory = false;
        }
        else if (_offIsOurs)
        {
            ragfair.RagfairMinUserLevelByCategory = true;
            _offIsOurs = false;
        }
    }
}

// SPT hides player offers from anyone under the flea's level only when the seller has no badge (MemberType
// Default). Badged sellers (ours, or real players with Edge of Darkness) stay hidden too.
public class LevelGatePatch : AbstractPatch
{
    internal static GlobalTable? Globals;

    protected override MethodBase GetTargetMethod() =>
        typeof(RagfairOfferHelper).GetMethod("PassesSearchFilterCriteria", BindingFlags.Instance | BindingFlags.NonPublic)!;

    [PatchPostfix]
    public static void Postfix(RagfairOffer offer, PmcData pmcData, ref bool __result)
    {
        if (__result && !offer.IsTraderOffer() && pmcData.Info?.Level < Globals?.Configuration?.RagFair?.MinUserLevel)
        {
            __result = false;
        }
    }
}
