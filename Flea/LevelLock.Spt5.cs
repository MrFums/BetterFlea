using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Ragfair;

namespace BetterFlea.Flea;

// Better Flea's own item unlock levels are for SPT 4.1 (LevelLock.Spt41.cs). SPT 5.0's game has its own and SPT checks
// them (UnlockLevels), so there's nothing to do or refuse here.
internal static class LevelLock
{
    public const bool UsesLiveLevels = false;

    public static void UseLive(Dictionary<string, int>? levels)
    {
    }

    public static void Forget()
    {
    }

    public static string? SellRefusal(PmcData pmcData, IEnumerable<Item> listed) => null;

    public static string? BuyRefusal(MongoId sessionId, RagfairOffer offer) => null;
}
