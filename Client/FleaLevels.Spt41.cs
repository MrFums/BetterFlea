using System.Collections.Generic;
using EFT.InventoryLogic;

namespace BetterFlea.Client;

// SPT 4.1: the server's item unlock levels (its LevelLock). SPT 5.0's game has its own and shows them itself.
internal static partial class FleaStatus
{
    private const string LevelsRoute = "/betterflea/item-levels";

    // The level each item unlocks at, fetched again only when the server's LevelsVersion changes.
    private static Dictionary<string, int> _levels = new Dictionary<string, int>();
    private static int _levelsVersion = -1;

    // Bumped whenever the level data or the player's level changes, so the UI knows to redraw.
    public static int LevelsStamp { get; private set; }

    public static bool LevelLockOn
    {
        get
        {
            RefreshIfOld();
            return _current.LevelLockOn;
        }
    }

    public static int PlayerLevel => _current.PlayerLevel;

    // 0 when the item needs no level, or level locks are off.
    public static int UnlockLevel(string templateId)
    {
        RefreshIfOld();
        return _current.LevelLockOn && templateId != null && _levels.TryGetValue(templateId, out var level) ? level : 0;
    }

    // Only the item listed counts, not its parts (the server checks the same way).
    public static int SellLockLevel(Item item)
    {
        if (item == null || !LevelLockOn || !_current.LevelLockSelling)
        {
            return 0;
        }

        var level = UnlockLevel(item.StringTemplateId);
        return level > _current.PlayerLevel ? level : 0;
    }

    private static bool FetchLevels(ClientData data)
    {
        if (data.LevelsVersion == _levelsVersion)
        {
            return false;
        }

        _levels = Interop.ReadJson<Dictionary<string, int>>(QuietRequest.GetJson(LevelsRoute)) ?? new Dictionary<string, int>();
        _levelsVersion = data.LevelsVersion;
        return true;
    }
}
