using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BetterFlea.Client.Patches;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace BetterFlea.Client;

// SPT 5.0: a BepInEx 6 IL2CPP plugin. Load() instead of Awake(), and Unity callbacks (Update) live on an injected
// MonoBehaviour, since BasePlugin isn't one.
[BepInPlugin("com.fums.betterflea", "Fums-BetterFleaClient", "3.0.0")]
[BepInDependency("com.sptushonka.core", BepInDependency.DependencyFlags.SoftDependency)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;

    internal static ConfigEntry<bool> ShowFleaBannedIcon;
    internal static ConfigEntry<bool> ShowTraderIcon;

    public override void Load()
    {
        Log = base.Log;
        ShowFleaBannedIcon = Config.Bind("Icons", "ShowFleaBannedIcon", false, "Red icon on items banned at the Flea Market, with its tooltip text.");
        ShowTraderIcon = Config.Bind("Icons", "ShowTraderIcon", true, "Orange icon on items bought from a trader, with its tooltip text. Only shows when the server has the trader item lock on.");
        ShowFleaBannedIcon.SettingChanged += (_, __) => FleaMarker.RefreshAll();
        ShowTraderIcon.SettingChanged += (_, __) => FleaMarker.RefreshAll();

        // Before anything adds one.
        ClassInjector.RegisterTypeInIl2Cpp<FleaMarker.Marker>();

        // One at a time so a game update breaking one patch doesn't take the rest down.
        Enable(() => new ItemCellMarkerPatch());
        Enable(() => new InspectMarkerPatch());
        Enable(() => new ItemCanSellOnRagfairPatch());
        Enable(() => new CompoundItemCanSellOnRagfairPatch());
        Enable(() => new AmmoBoxCanSellOnRagfairPatch());
        Enable(() => new RagfairSelectPatch());
        Enable(() => new AddOfferPatch());
        Enable(() => new InventoryChangedPatch());
        Enable(() => new InspectUnlockPrefixPatch());
        Enable(() => new CategoryLevelPatch());
        Enable(() => new CategorySelectPatch());
        Enable(() => new CategoryDeselectPatch());
        Enable(() => new MedPricePatch());

        AddComponent<Ticker>();
        Log.LogInfo("Fums-BetterFleaClient 3.0.0 loaded.");
    }

    private static void Enable(Func<ModulePatch> create)
    {
        try
        {
            create().Enable();
        }
        catch (Exception ex)
        {
            Log.LogError($"A patch could not be enabled: {ex.Message}");
        }
    }
}

// The plugin's per-frame work (4.1: the plugin's own Update).
internal class Ticker : MonoBehaviour
{
    public Ticker(IntPtr pointer) : base(pointer)
    {
    }

    private void Update()
    {
        FleaMarker.RefreshIfChanged();
    }
}
