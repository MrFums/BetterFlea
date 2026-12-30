using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Ragfair;

namespace BetterFlea.Offers;

// "Operational only" on the live flea also hides fuel and meds that are as good as empty (under 1% left: every empty
// fuel can, a Salewa at 2/400); used ones with more left stay. Checked on live, 13 Dec 2026: metal fuel tanks 702 -> 226,
// Salewas 188 -> 187, Grizzlies and AFAKs unchanged. SPT's only looks at whether a gun has its parts, so the full fuel
// was pages down the list. Patched on the search filter, not on IsItemFunctional: that one is small enough for the JIT to
// inline into the filter, and the postfix never ran (7 pages of empty tanks, 15 Dec 2026).
[Injectable(TypePriority = OnLoadOrder.Preload)]
public class OperationalOnlyPatchLoad(ItemHelper itemHelper) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        OperationalOnlyPatch.ItemHelper = itemHelper;
        new OperationalOnlyPatch().Enable();
        return Task.CompletedTask;
    }
}

public class OperationalOnlyPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairOfferHelper).GetMethod("PassesSearchFilterCriteria", BindingFlags.Instance | BindingFlags.NonPublic)!;
    }

    internal static ItemHelper? ItemHelper;

    private const double EmptyBelow = 0.01;

    [PatchPostfix]
    public static void Postfix(SearchRequestData searchRequest, Item offerRootItem, ref bool __result)
    {
        if (!__result || searchRequest.OnlyFunctional != true || offerRootItem?.Upd is not { } upd || ItemHelper?.GetItem(offerRootItem.Template).Value?.Properties is not { } props)
        {
            return;
        }

        if (upd.Resource?.Value is { } fuel && props.MaxResource is > 0 and var maxFuel && fuel < EmptyBelow * maxFuel
            || upd.MedKit?.HpResource is { } hp && props.MaxHpResource is > 0 and var maxHp && hp < EmptyBelow * maxHp)
        {
            __result = false;
        }
    }
}
