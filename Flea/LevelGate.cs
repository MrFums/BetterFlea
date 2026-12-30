using System.Reflection;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Flea;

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
