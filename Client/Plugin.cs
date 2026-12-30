using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BetterFlea.Client.Patches;
#if SPT5
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.Reflection.Patching;
using UnityEngine;
#else
using SPT.Reflection.Patching;
#endif

namespace BetterFlea.Client;

#if SPT5
// SPT 5.0: a BepInEx 6 IL2CPP plugin. Load() instead of Awake(), and Unity callbacks (Update) live on an injected
// MonoBehaviour, since BasePlugin isn't one.
[BepInPlugin("com.fums.betterflea", "Fums-BetterFleaClient", Version)]
[BepInDependency("com.sptushonka.core", BepInDependency.DependencyFlags.SoftDependency)]
public class Plugin : BasePlugin
#else
[BepInPlugin("com.fums.betterflea", "Fums-BetterFleaClient", Version)]
[BepInDependency("com.SPT.core", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
#endif
{
    private const string Version = "3.1.0";

#if SPT5
    internal static new ManualLogSource Log;
#else
    internal static ManualLogSource Log;
#endif

    internal static ConfigEntry<bool> ShowFleaBannedIcon;
    internal static ConfigEntry<bool> ShowTraderIcon;

#if SPT5
    public override void Load()
    {
        Log = base.Log;
#else
    private void Awake()
    {
        Log = Logger;
#endif
        ShowFleaBannedIcon = Config.Bind("Icons", "ShowFleaBannedIcon", false, "Red icon on items banned at the Flea Market, with its tooltip text.");
        ShowTraderIcon = Config.Bind("Icons", "ShowTraderIcon", true, "Orange icon on items bought from a trader, with its tooltip text. Only shows when the server has the trader item lock on.");
        ShowFleaBannedIcon.SettingChanged += (_, __) => FleaMarker.RefreshAll();
        ShowTraderIcon.SettingChanged += (_, __) => FleaMarker.RefreshAll();

#if SPT5
        // Before anything adds one.
        ClassInjector.RegisterTypeInIl2Cpp<FleaMarker.Marker>();
#endif

        // One at a time so a game update breaking one patch doesn't take the rest down.
        Enable(() => new ItemCellMarkerPatch());
        Enable(() => new InspectMarkerPatch());
        Enable(() => new ItemCanSellOnRagfairPatch());
        Enable(() => new CompoundItemCanSellOnRagfairPatch());
        Enable(() => new AmmoBoxCanSellOnRagfairPatch());
        Enable(() => new RagfairSelectPatch());
#if SPT5
        Enable(() => new AddOfferHoverPatch());
#endif
        Enable(() => new AddOfferPatch());
        Enable(() => new InventoryChangedPatch());
#if SPT41
        Enable(() => new InspectUnlockPrefixPatch());
        Enable(() => new CategoryLevelPatch());
        Enable(() => new CategorySelectPatch());
        Enable(() => new CategoryDeselectPatch());
#endif
        Enable(() => new MedPricePatch());

#if SPT5
        AddComponent<Ticker>();
        Log.LogInfo($"Fums-BetterFleaClient {Version} loaded.");
#endif
    }

#if SPT41
    private void Update()
    {
        FleaMarker.RefreshIfChanged();
    }
#endif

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

#if SPT5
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
#endif
