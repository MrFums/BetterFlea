using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Il2CppInterop.Runtime;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BetterFlea.Client.Patches;

// Like live: the item's inspect window says which level it unlocks at on the flea, and flea categories show a lock
// with the level they open at. Both come from the server's level lock (modded items included).
internal static class LevelLockUi
{
    private const string BadgeName = "BetterFleaLevel";
    private const string HighlightName = "BetterFleaHighlight";

    private static readonly Color LockColor = new Color32(104, 196, 214, 255);
    private static readonly Color HighlightColor = new Color32(156, 98, 20, 150);

    private static Sprite _lockSprite;
    private static bool _lookedForSprite;

    // A lock icon from the game's own UI (the flea's "LOCKED" button).
    public static Sprite LockSprite
    {
        get
        {
            if (_lockSprite != null || _lookedForSprite)
            {
                return _lockSprite;
            }

            _lookedForSprite = true;
            try
            {
                _lockSprite = Resources.FindObjectsOfTypeAll<OfferView>()
                    .Where(view => view._lockedButton != null)
                    .SelectMany(view => view._lockedButton.GetComponentsInChildren<Image>(true))
                    .Select(image => image.sprite)
                    .FirstOrDefault(sprite => sprite != null && sprite.name.IndexOf("lock", StringComparison.OrdinalIgnoreCase) >= 0);
                _lockSprite ??= Resources.FindObjectsOfTypeAll<Sprite>()
                    .FirstOrDefault(sprite => sprite.name.Equals("icon_lock", StringComparison.OrdinalIgnoreCase) || sprite.name.Equals("lock", StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"No lock icon found for the flea categories: {ex.Message}");
            }

            // Looked for again later if the flea's offer list wasn't loaded yet.
            _lookedForSprite = _lockSprite != null;
            return _lockSprite;
        }
    }

    // ---------- inspect window ----------

    // The row's id. 4.1 used an enum of its own, so the game never mistook the row for one of its attributes. Under
    // IL2CPP the id must be an IL2CPP enum, so it's a value of an unrelated game enum (a handbook node type no node
    // has). Our row is told apart by the attribute object itself (see StyleUnlockRow).
    private static Il2CppSystem.Enum _attributeId;

    private static Il2CppSystem.Enum AttributeId =>
        _attributeId ??= Il2CppSystem.Enum.ToObject(Il2CppType.Of<ENodeType>(), 0x4246).Cast<Il2CppSystem.Enum>();

    public static ItemAttribute UnlockAttribute(Item item)
    {
        var level = item == null ? 0 : FleaStatus.UnlockLevel(item.StringTemplateId);
        if (level <= 0)
        {
            return null;
        }

        // The game's attribute callbacks are IL2CPP delegates; the lambdas are converted.
        return new ItemAttribute(AttributeId)
        {
            Name = "Unlocks on flea market",
            DisplayNameFunc = (Func<string>)(() => ClientText.Get("Unlocks on flea market")),
            StringValue = (Func<string>)(() => ClientText.Get("{0} Level", level)),
            FullStringValue = (Func<string>)(() => ClientText.Get("Can be bought and sold on the Flea Market from level {0}.", level)),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact)
        };
    }

    // unlockRow: the attribute UnlockAttribute made for this window, or null.
    public static void StyleUnlockRow(Item item, ViewList<ItemAttribute, CompactCharacteristicPanel> viewers, ItemAttribute unlockRow)
    {
        if (viewers == null)
        {
            return;
        }

        foreach (var pair in viewers)
        {
            var viewer = pair.Value;
            if (viewer == null)
            {
                continue;
            }

            var ours = unlockRow != null && pair.Key != null && pair.Key.Pointer == unlockRow.Pointer;
            var highlight = viewer.transform.Find(HighlightName);
            if (!ours)
            {
                // The game reuses rows, so take ours off any it gave back.
                highlight?.gameObject.SetActive(false);
                continue;
            }

            if (highlight == null)
            {
                var go = Il2Cpp.NewObject(HighlightName, typeof(RectTransform));
                go.transform.SetParent(viewer.transform, false);
                go.transform.SetAsFirstSibling();
                go.AddComponent<LayoutElement>().ignoreLayout = true;
                var rect = Il2Cpp.Rect(go);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                var image = go.AddComponent<Image>();
                image.color = HighlightColor;
                image.raycastTarget = false;
                highlight = go.transform;
            }

            var level = FleaStatus.UnlockLevel(item?.StringTemplateId);
            highlight.gameObject.SetActive(level > FleaStatus.PlayerLevel);
            if (viewer.Icon != null && LockSprite != null)
            {
                viewer.Icon.sprite = LockSprite;
                viewer.Icon.color = Color.white;
                viewer.Icon.gameObject.SetActive(true);
            }
        }
    }

    // ---------- flea categories ----------

    // Live's rule: a category of items shows the lowest level any of them needs, a category of categories the
    // highest of theirs (so the top one says when all of it is open).
    // By the node's IL2CPP pointer: each read of a game object gives a new C# wrapper, so a table keyed by wrapper
    // (4.1: ConditionalWeakTable) would never find it again. Handbook nodes live as long as the game.
    private static readonly Dictionary<IntPtr, Box> Levels = new Dictionary<IntPtr, Box>();

    private sealed class Box
    {
        public int Stamp;
        public int Level;
    }

    public static int NodeLevel(HandbookNode node)
    {
        if (node?.Data == null)
        {
            return 0;
        }

        if (node.Data.Type == ENodeType.Item)
        {
            return FleaStatus.UnlockLevel(node.Data.Item?.StringTemplateId ?? node.Id);
        }

        if (!Levels.TryGetValue(node.Pointer, out var box))
        {
            Levels[node.Pointer] = box = new Box();
        }
        if (box.Stamp == FleaStatus.LevelsStamp + 1)
        {
            return box.Level;
        }

        var children = node.OriginalChildren.Count > 0 ? node.OriginalChildren : node.Children;
        var categories = 0;
        var highest = 0;
        var lowestItem = int.MaxValue;
        foreach (var child in children)
        {
            if (child?.Data == null)
            {
                continue;
            }

            var level = NodeLevel(child);
            if (child.Data.Type == ENodeType.Category)
            {
                categories++;
                highest = Math.Max(highest, level);
            }
            else if (level > 0)
            {
                lowestItem = Math.Min(lowestItem, level);
            }
        }

        box.Level = categories > 0 ? Math.Max(highest, lowestItem == int.MaxValue ? 0 : lowestItem) : lowestItem == int.MaxValue ? 0 : lowestItem;
        box.Stamp = FleaStatus.LevelsStamp + 1;
        return box.Level;
    }

    public static void UpdateBadge(NodeBaseView view)
    {
        if (view == null || view._background == null || view.Node == null)
        {
            return;
        }

        var level = FleaStatus.LevelLockOn && view.Ragfair != null ? NodeLevel(view.Node) : 0;
        var row = view._background.transform;
        var badge = row.Find(BadgeName);
        if (level <= FleaStatus.PlayerLevel)
        {
            badge?.gameObject.SetActive(false);
            return;
        }

        if (badge == null)
        {
            badge = CreateBadge(view, row);
        }

        badge.gameObject.SetActive(true);
        var text = badge.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text != null)
        {
            text.text = level + " lvl";
            text.color = view.Selected ? (Color)view._hoverTextColor : Color.white;
        }
    }

    private static Transform CreateBadge(NodeBaseView view, Transform row)
    {
        var go = Il2Cpp.NewObject(BadgeName, typeof(RectTransform));
        go.transform.SetParent(row, false);
        go.AddComponent<LayoutElement>().ignoreLayout = true;
        var rect = Il2Cpp.Rect(go);
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 0.5f);
        rect.anchoredPosition = new Vector2(-12f, 0f);
        rect.sizeDelta = new Vector2(90f, 0f);

        var layout = go.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleRight;
        layout.spacing = 6f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        if (LockSprite != null)
        {
            var icon = Il2Cpp.NewObject("Icon", typeof(RectTransform));
            icon.transform.SetParent(go.transform, false);
            var image = icon.AddComponent<Image>();
            image.sprite = LockSprite;
            image.color = LockColor;
            image.preserveAspect = true;
            image.raycastTarget = false;
            var size = icon.AddComponent<LayoutElement>();
            size.preferredWidth = 12f;
            size.preferredHeight = 14f;
        }

        var text = UnityEngine.Object.Instantiate(view.CategoryChildCount, go.transform, false);
        text.name = "Text";
        text.gameObject.SetActive(true);
        text.raycastTarget = false;
        text.enableWordWrapping = false;
        text.alignment = TextAlignmentOptions.MidlineRight;
        text.fontStyle |= FontStyles.Bold;
        foreach (var element in text.GetComponents<LayoutElement>())
        {
            UnityEngine.Object.Destroy(element);
        }

        foreach (var fitter in text.GetComponents<ContentSizeFitter>())
        {
            UnityEngine.Object.Destroy(fitter);
        }

        return go.transform;
    }
}

internal class InspectUnlockPrefixPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(ItemSpecificationPanel).GetMethod(nameof(ItemSpecificationPanel.RecreateAttributeBars), BindingFlags.Instance | BindingFlags.Public);

    // Added to the item's own list just while the rows are made, then taken off again in the postfix.
    [PatchPrefix]
    // IL2CPP: the game's private fields are properties, so Harmony's ____field arguments don't work; read them off __instance.
    public static void Prefix(ItemSpecificationPanel __instance, ref ItemAttribute __state)
    {
        var item = __instance._item;
        __state = LevelLockUi.UnlockAttribute(item);
        if (__state != null)
        {
            item.Attributes.Add(__state);
        }
    }

    [PatchPostfix]
    public static void Postfix(ItemSpecificationPanel __instance, ItemAttribute __state)
    {
        if (__state != null)
        {
            __instance._item?.Attributes.Remove(__state);
        }

        LevelLockUi.StyleUnlockRow(__instance._item, __instance._compactBarAttributeViewers, __state);
    }
}

internal class CategoryLevelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(NodeBaseView).GetMethod(nameof(NodeBaseView.OffersCountUpdatedHandler), BindingFlags.Instance | BindingFlags.Public);

    [PatchPostfix]
    public static void Postfix(NodeBaseView __instance) => LevelLockUi.UpdateBadge(__instance);
}

internal class CategorySelectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(NodeBaseView).GetMethod(nameof(NodeBaseView.SelectView), BindingFlags.Instance | BindingFlags.Public);

    [PatchPostfix]
    public static void Postfix(NodeBaseView __instance) => LevelLockUi.UpdateBadge(__instance);
}

internal class CategoryDeselectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(NodeBaseView).GetMethod(nameof(NodeBaseView.DeselectView), BindingFlags.Instance | BindingFlags.Public);

    [PatchPostfix]
    public static void Postfix(NodeBaseView __instance) => LevelLockUi.UpdateBadge(__instance);
}
