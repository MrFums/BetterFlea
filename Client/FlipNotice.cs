using System;
using EFT;
using EFT.Communications;
using EFT.UI;
using System.Text.Json;

namespace BetterFlea.Client;

// After a listing, the flip penalty on it (if any) from the server, shown on screen. The details go to the
// Messenger as well.
internal static class FlipNotice
{
    private const string Route = "/betterflea/flip-notice";

    // Properties, not fields: System.Text.Json (4.1: Newtonsoft) only reads properties by default.
    private sealed class Notice
    {
        public string Tpl { get; set; } = "";
        public double Minutes { get; set; }
        public double Bought { get; set; }
        public int ClearsIn { get; set; }
    }

    // The game's callback is an IL2CPP delegate; the managed lambda is converted back into one.
    public static Il2CppSystem.Action After(Il2CppSystem.Action callback) => (Action)(() =>
    {
        callback?.Invoke();
        Show();
    });

    private static void Show()
    {
        try
        {
            var notice = JsonSerializer.Deserialize<Notice>(QuietRequest.GetJson(Route) ?? "null", QuietRequest.Json);
            if (notice == null || notice.Minutes < 1 || FleaStatus.NotificationsOff)
            {
                return;
            }

            var name = (notice.Tpl + " ShortName").Localized();
            var text = ClientText.Format("Flip penalty on {0}: bought {1} recently, so buyers take about {2} min longer.",
                name, notice.Bought.ToString("0"), notice.Minutes.ToString("0"));
            if (notice.ClearsIn > 0)
            {
                text += " " + ClientText.Format("Listed in {0} min, there'd be no wait.", notice.ClearsIn);
            }

            NotificationManager.DisplayWarningNotification(text);
        }
        catch (Exception)
        {
            // An older server without the route, or it's restarting: the Messenger still has it.
        }
    }
}
