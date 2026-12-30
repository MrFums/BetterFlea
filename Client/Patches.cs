using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System;
#if SPT5
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Ragfair;
using EFT.UI;
using EFT;

namespace BetterFlea.Client.Patches;

// Greys items out in the add-offer screen with our reason instead of the game's generic one.
internal class RagfairSelectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // Static on SPT 4.1, an instance method on 5.0.
        return typeof(RagFair).GetMethod(nameof(RagFair.CanBeSelectedAtRagfair), BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPostfix]
    public static void Postfix(Item item, ref string error, ref bool __result)
    {
        if (FleaStatus.SellingOff)
        {
            error = Tags.SellingOffWarning;
            __result = false;
        }
        else if (FleaStatus.IsFleaBanned(item))
        {
            error = Tags.FleaBannedWarning;
            __result = false;
        }
        else if (FleaStatus.IsBoughtFromTrader(item))
        {
            error = Tags.BoughtFromTraderWarning;
            __result = false;
        }
#if SPT41
        else if (FleaStatus.SellLockLevel(item) is var level && level > 0)
        {
            error = Tags.LevelLockWarning(level);
            __result = false;
        }
#endif
        // The game's own "can't be sold" for items its data bans, worded like ours.
        else if (!__result && error == CannotBePlaced)
        {
            error = Tags.FleaBannedWarning;
        }
        else if (!__result && !item.CanSellOnRagfair && item.TryCast<CompoundItem>() is { } compound && LastForbidden(compound) is { } inside)
        {
            error = Tags.ContainsWarning(inside.Name.Localized());
        }
    }

    private static string CannotBePlaced => "ragfair/This item cannot be placed at ragfair".Localized();

    private static Item LastForbidden(CompoundItem compound)
    {
        Item inside = null;
        return compound.TryGetLastForbiddenItem(out inside) ? inside : null;
    }
}

#if SPT5
// SPT 5.0: hovering a greyed item in the add-offer window shows the game's one generic text for all of them, not the
// reason above, so the reason is put in its place.
internal class AddOfferHoverPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagfairNewOfferItemView).GetMethod(nameof(RagfairNewOfferItemView.OnPointerEnter), BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPostfix]
    public static void Postfix(RagfairNewOfferItemView __instance)
    {
        var context = __instance._offerContext;
        var item = __instance.Item;
        if (item == null || context?._ragfair == null || context._itemController == null)
        {
            return;
        }

        string error = null;
        if (!context._ragfair.CanBeSelectedAtRagfair(item, context._itemController, out error) && !string.IsNullOrEmpty(error))
        {
            ItemUiContext.Instance?.Tooltip?.Show(error);
        }
    }
}
#endif

// Every listing goes through here, quick-sell mods included. A bought item is stopped with a warning
// instead of a server error; the callback still runs so the caller can tidy up.
internal class AddOfferPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(RagFair).GetMethod(nameof(RagFair.AddOffer), BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPrefix]
    public static bool Prefix(RagFair __instance, bool sellInOnePiece, ref GameStrings items, ref GameAction callback)
    {
        if (FleaStatus.SellingOff)
        {
            NotificationManager.DisplayWarningNotification(Tags.SellingOffNotice);
            callback?.Invoke();
            return false;
        }

        if (items != null && !ListingLimitCheck.Fit(__instance, sellInOnePiece, ref items))
        {
            callback?.Invoke();
            return false;
        }

        if (items == null || !items.Any(id => FleaStatus.IsBoughtFromTrader(id)))
        {
            // Once listed, say if it waits longer for buyers (the flip penalty).
            callback = FlipNotice.After(callback);
            return true;
        }

        if (!FleaStatus.NotificationsOff)
        {
            NotificationManager.DisplayWarningNotification(ClientText.Get("Trader items can't be sold at the Flea Market."));
        }

        callback?.Invoke();
        return false;
    }
}

// Live's per-item listing limits (graphics cards, LEDX, keycards...), as the game's own add-offer window checks them.
// Quick-sell mods (Flogger) list a whole stack in one go without asking, and the server refuses all of it. Here the
// offer keeps as many items as fit and the player sees the game's own limit message. Items are kept in the order
// given and the price stays per item. A pack (sell in one piece) is all or nothing, as its price is for the pack.
// The server empties the table when its listing limits are off, so nothing is checked then.
internal static class ListingLimitCheck
{
    public static bool Fit(RagFair ragFair, bool sellInOnePiece, ref GameStrings items)
    {
        try
        {
            var limits = Singleton<GlobalConfiguration>.Instance?.RagFair?.ItemRestrictions;
            var profile = ragFair._profile;
            if (limits == null || limits.Length == 0 || profile?.Inventory == null)
            {
                return true;
            }

            var wanted = new HashSet<string>(items);
            var found = new Dictionary<string, Item>();
            foreach (var item in Interop.Items(profile.Inventory.GetPlayerItems()))
            {
                if (item != null && wanted.Contains(item.Id))
                {
                    found.TryAdd(item.Id, item);
                }
            }

            var kept = new List<string>();
            Item over = null;
            RagfairItemRestrictions overLimit = null;
            var room = new Dictionary<string, int>();
            foreach (var id in items)
            {
                if (!found.TryGetValue(id, out var item) || Limit(limits, item) is not { } limit)
                {
                    kept.Add(id);
                    continue;
                }

                var tpl = item.StringTemplateId;
                if (!room.TryGetValue(tpl, out var left))
                {
                    left = int.MaxValue;
                    if (limit.MaxFleaStacked >= 0)
                    {
                        left = limit.MaxFleaStacked;
                    }

                    if (limit.MaxFlea >= 0)
                    {
                        left = Math.Min(left, Math.Max(0, limit.MaxFlea - Listed(ragFair, profile, tpl)));
                    }
                }

                var units = Math.Max(1, item.StackObjectsCount);
                if (units <= left)
                {
                    kept.Add(id);
                    left -= units;
                }
                else
                {
                    over ??= item;
                    overLimit ??= limit;
                }

                room[tpl] = left;
            }

            if (over == null)
            {
                return true;
            }

            NotificationManager.DisplayWarningNotification(string.Format("ragfair/restrictionLimits{0}{1}{2}".Localized(),
                (over.StringTemplateId + " Name").Localized(), overLimit.MaxFlea, overLimit.MaxFleaStacked));
            if (kept.Count == 0 || sellInOnePiece)
            {
                return false;
            }

            NotificationManager.DisplayMessageNotification(ClientText.Format("Listing limit: {0} of {1} listed.", kept.Count, items.Length));
            items = kept.ToArray();
            return true;
        }
        catch (Exception ex)
        {
            // Never stop a listing over this: the server checks the limits too.
            Plugin.Log.LogWarning($"Listing limit check skipped: {ex.Message}");
            return true;
        }
    }

    // The item's own entry, else the nearest one up its parent chain.
    private static RagfairItemRestrictions Limit(ItemLimits limits, Item item)
    {
        for (var template = item.Template; template != null; template = template.Parent)
        {
            var id = template._id.ToString();
            for (var i = 0; i < limits.Length; i++)
            {
                if (limits[i]?.TemplateId == id)
                {
                    return limits[i];
                }
            }
        }

        return null;
    }

    // Items of this exact kind already up: the higher of the flea screen's list and the profile's.
    private static int Listed(RagFair ragFair, Profile profile, string tpl)
    {
        int Units(Offer offer) => offer?.Item != null && offer.Item.StringTemplateId == tpl ? offer.TotalItemCount : 0;

        var onScreen = 0;
        if (ragFair.MyOffers is { } mine)
        {
            foreach (var offer in mine)
            {
                onScreen += Units(offer);
            }
        }

        var inProfile = 0;
        if (profile.RagfairInfo?.Offers is { } saved)
        {
            foreach (var offer in saved)
            {
                inProfile += Units(offer);
            }
        }

        return Math.Max(onScreen, inProfile);
    }
}

// A purchase may have locked something, so ask the server again on the next hover.
internal class InventoryChangedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ClientBackendSession).GetMethod(nameof(ClientBackendSession.ApplyProfileChanges), BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPostfix]
    public static void Postfix()
    {
        FleaStatus.MarkStale();
    }
}

// Runs every time a cell sets up its found-in-raid icon, including when it hides it.
internal class ItemCellMarkerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemView).GetMethod(nameof(ItemView.SetQuestItemViewPanel), BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPostfix]
    public static void Postfix(ItemView __instance)
    {
        FleaMarker.UpdateCell(__instance);
    }
}

internal class InspectMarkerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(QuestItemViewPanel).GetMethod(nameof(QuestItemViewPanel.Show), BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPostfix]
    public static void Postfix(QuestItemViewPanel __instance, Item item, SimpleTooltip tooltip)
    {
        // Item cells are handled above.
        if (__instance.GetComponentInParent<ItemView>(true) != null)
        {
            return;
        }

        FleaMarker.Update(__instance, null, item, tooltip);
    }
}

// The game's own "can this go on the flea" check, so anything that asks (including quick-sell mods)
// gets no for banned types and trader purchases. Three item classes override it, so three patches,
// each with its own postfix (SPT only looks for the method on the patch class itself).
internal static class CanSellOnRagfair
{
    public static MethodBase Getter(Type itemType)
    {
        return itemType.GetProperty(nameof(Item.CanSellOnRagfair), BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)!.GetMethod;
    }

    public static void Apply(Item item, ref bool result)
    {
        if (result && (FleaStatus.SellingOff || FleaStatus.IsFleaBanned(item) || FleaStatus.IsBoughtFromTrader(item)))
        {
            result = false;
        }
#if SPT41
        else if (result && FleaStatus.SellLockLevel(item) > 0)
        {
            result = false;
        }
#endif
    }
}

internal class ItemCanSellOnRagfairPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => CanSellOnRagfair.Getter(typeof(Item));

    [PatchPostfix]
    public static void Postfix(Item __instance, ref bool __result) => CanSellOnRagfair.Apply(__instance, ref __result);
}

internal class CompoundItemCanSellOnRagfairPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => CanSellOnRagfair.Getter(typeof(CompoundItem));

    [PatchPostfix]
    public static void Postfix(Item __instance, ref bool __result) => CanSellOnRagfair.Apply(__instance, ref __result);
}

internal class AmmoBoxCanSellOnRagfairPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => CanSellOnRagfair.Getter(typeof(AmmoBox));

    [PatchPostfix]
    public static void Postfix(Item __instance, ref bool __result) => CanSellOnRagfair.Apply(__instance, ref __result);
}

// Meds are priced by what the game shows, not the hidden decimals: two CALOKs both at 1/3 get the same trader price,
// and so do AFAKs at 399 and 399.1. The game pays a trader sale at this price. Whole uses or HP, rounded down as the
// inspect window shows them. The amount is put back as soon as the price is worked out. The server does the same for
// flea prices.
internal class MedPricePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(EFT.Trading.PriceCalculator).GetMethod(nameof(EFT.Trading.PriceCalculator.CalculateBasePriceForSingleItem), BindingFlags.Public | BindingFlags.Static);

    [PatchPrefix]
    public static void Prefix(Item item, out float? __state)
    {
        __state = null;
        MedKitComponent medKit = null;
        if (item == null || !item.TryGetItemComponent(out medKit) || medKit == null)
        {
            return;
        }

        var usable = (float)Math.Floor(medKit.HpResource + 1e-3f);
        if (usable != medKit.HpResource)
        {
            __state = medKit.HpResource;
            medKit.HpResource = usable;
        }
    }

    [PatchFinalizer]
    public static void Finalizer(Item item, float? __state)
    {
        MedKitComponent medKit = null;
        if (__state is { } original && item.TryGetItemComponent(out medKit) && medKit != null)
        {
            medKit.HpResource = original;
        }
    }
}
