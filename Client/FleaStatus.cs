using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Text;
using SPTushonka.Common.Http;
using EFT.InventoryLogic;
using System.Text.Json;

namespace BetterFlea.Client;

// Flea bans, trader-bought items and whether players can list at all, fetched from the server in the background so
// hovering never waits. Asked again after an inventory change or once a minute (the settings page can change them).
internal static class FleaStatus
{
    private const string Route = "/betterflea/client-data";
    private static readonly TimeSpan MaxAge = TimeSpan.FromSeconds(30);

    // After a failed check (server restarting, or no BetterFlea on it) wait this much longer before trying again.
    private static readonly TimeSpan RetryAfterFailure = TimeSpan.FromMinutes(3);

    private static Snapshot _current = new Snapshot(new HashSet<string>(), new HashSet<string>(), false, false, new ClientData());
    private static DateTime _fetchedAt = DateTime.MinValue;
    private static bool _fetching;
    private static bool _warned;

    // Bumped whenever the bans or trader purchases change, so cells drawn before the answer get their icon.
    public static int MarkersStamp { get; private set; }

    private sealed class Snapshot
    {
        public readonly HashSet<string> FleaBanned;
        public readonly HashSet<string> BoughtFromTrader;
        public readonly bool PurchaseLockOn;
        public readonly bool SellingOff;
        public readonly bool NotificationsOff;

        public Snapshot(HashSet<string> fleaBanned, HashSet<string> boughtFromTrader, bool purchaseLockOn, bool sellingOff, ClientData data)
        {
            FleaBanned = fleaBanned;
            BoughtFromTrader = boughtFromTrader;
            PurchaseLockOn = purchaseLockOn;
            SellingOff = sellingOff;
            NotificationsOff = data.NotificationsOff;
        }
    }

    private sealed class ClientData
    {
        public List<string> FleaBanned { get; set; }
        public List<string> BoughtFromTrader { get; set; }
        public bool PurchaseLockOn { get; set; }
        public bool SellingOff { get; set; }
        public bool NotificationsOff { get; set; }
    }

    // The server's selling.jsonc notifications switch: off = no pop-ups from this plugin.
    public static bool NotificationsOff
    {
        get
        {
            RefreshIfOld();
            return _current.NotificationsOff;
        }
    }

    public static bool SellingOff
    {
        get
        {
            RefreshIfOld();
            return _current.SellingOff;
        }
    }

    public static bool IsFleaBanned(Item item)
    {
        RefreshIfOld();
        return item != null && _current.FleaBanned.Contains(item.StringTemplateId);
    }

    // Stacks and ammo boxes never count (the server doesn't lock them either).
    public static bool IsBoughtFromTrader(Item item)
    {
        RefreshIfOld();
        var bought = _current.BoughtFromTrader;
        return item != null && _current.PurchaseLockOn && bought.Count > 0
            && Il2Cpp.Items(ItemExtensions.GetAllItems(item)).Any(part => part.StackMaxSize <= 1 && part.TryCast<AmmoBox>() == null && bought.Contains(part.Id));
    }

    public static bool IsBoughtFromTrader(string itemId)
    {
        RefreshIfOld();
        return itemId != null && _current.PurchaseLockOn && _current.BoughtFromTrader.Contains(itemId);
    }

    public static void MarkStale()
    {
        _fetchedAt = DateTime.MinValue;
    }

    private static void RefreshIfOld()
    {
        if (_fetching || DateTime.UtcNow - _fetchedAt < MaxAge)
        {
            return;
        }

        _fetching = true;
        Task.Run(Fetch);
    }

    private static void Fetch()
    {
        var next = DateTime.UtcNow;
        try
        {
            // Null (an empty answer) counts as a failure: keep what we had and wait before asking again.
            var data = JsonSerializer.Deserialize<ClientData>(QuietRequest.GetJson(Route) ?? "null", QuietRequest.Json)
                ?? throw new InvalidOperationException("empty answer");
            var before = _current;
            _current = new Snapshot(
                new HashSet<string>(data.FleaBanned ?? new List<string>()),
                new HashSet<string>(data.BoughtFromTrader ?? new List<string>()),
                data.PurchaseLockOn,
                data.SellingOff,
                data);
            if (before.PurchaseLockOn != _current.PurchaseLockOn
                || !before.FleaBanned.SetEquals(_current.FleaBanned)
                || !before.BoughtFromTrader.SetEquals(_current.BoughtFromTrader))
            {
                MarkersStamp++;
            }
        }
        catch (Exception ex)
        {
            // The server restarting, or no BetterFlea on it.
            if (!_warned)
            {
                _warned = true;
                Plugin.Log.LogWarning($"Could not get flea data from the server ({ex.Message}). Is BetterFlea installed on the server?");
            }

            // Keep what we had and try again later, rather than giving up until the game restarts.
            next += RetryAfterFailure;
        }
        finally
        {
            _fetchedAt = next;
            _fetching = false;
        }
    }
}

// SPT's RequestHandler writes two lines to the BepInEx log for every request ([REQUEST] and [REQUEST SUCCESSFUL]),
// and this plugin asks the server every 30 seconds while the flea or stash is open, which filled players' logs. Same
// request through the same client, without those lines. Failures still log (SPT's Client does that).
internal static class QuietRequest
{
    // Newtonsoft (4.1) matched names in any case; so does this.
    public static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    public static string GetJson(string path)
    {
        var bytes = Task.Run(() => RequestHandler.HttpClient.GetAsync(path)).Result;
        return bytes == null ? null : Encoding.UTF8.GetString(bytes);
    }
}

// A ban wins over a trader purchase.
internal static class Tags
{

    public static string FleaBannedWarning => ClientText.Get("Flea banned - cannot be listed");
    public static string SellingOffWarning => ClientText.Get("Player listings are turned off");
    public static string SellingOffNotice => ClientText.Get("Player listings are turned off at the Flea Market.");
    public static string BoughtFromTraderWarning => ClientText.Get("Bought from trader - cannot be listed");

    public static string ContainsWarning(string inside) => ClientText.Get("Contains {0} - cannot be listed", inside);

    // Tooltips: the heading in bold, the line under it plain, both in the icon's colour.
    public static string FleaBanned => $"<color=#c84b4b><b>{ClientText.Get("Flea banned")}</b>\n{ClientText.Get("Cannot be listed on the Flea Market")}</color>";
    public static string BoughtFromTrader => $"<color=#d9a441><b>{ClientText.Get("Bought from trader")}</b>\n{ClientText.Get("Cannot be listed on the Flea Market")}</color>";
}
