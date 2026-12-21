using System.Reflection;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables.Globals;

namespace BetterFlea.Selling;

// The flea's unlock level, offer slots and listing fee rates are in the globals the game gets at login: players see a change after
// logging in again. SPT reads the same unlock level on the server. Each value is only written while its setting is
// changed, and put back once it isn't, so another mod's (SVM's) stays when these are left alone.
public static class FleaAccess
{
    private static ConfigManager? _config;
    // SPT's own, the default: left alone, so another mod's level stays.
    private const int SptUnlockLevel = 15;
    // SPT 5.0 keeps MinUserLevel as a double (4.1: int) and the slot tiers as a List (4.1: IEnumerable).
    private static double? _sptLevel;
    private static List<RagFairActiveOfferCount>? _sptSlots;
    private static (double Item, double Requirement)? _sptFee;

    public static void Apply(ConfigManager configManager, GlobalTable globalTable)
    {
        _config = configManager;
        var ragfair = globalTable.Configuration.RagFair;
        var set = configManager.Mod.PlayerSelling.FleaAccess;

        if (set.UnlockLevel != SptUnlockLevel)
        {
            _sptLevel ??= ragfair.MinUserLevel;
            ragfair.MinUserLevel = set.UnlockLevel;
        }
        else if (_sptLevel is { } level)
        {
            ragfair.MinUserLevel = level;
            _sptLevel = null;
        }

        if (set.OfferSlotsMultiplier != 1 || set.ExtraOfferSlots != 0)
        {
            _sptSlots ??= ragfair.MaxActiveOfferCount;
            ragfair.MaxActiveOfferCount = _sptSlots.Select(tier => tier with
            {
                Count = Slots(tier.Count, set),
                CountForSpecialEditions = Slots(tier.CountForSpecialEditions, set)
            }).ToList();
        }
        else if (_sptSlots is { } slots)
        {
            ragfair.MaxActiveOfferCount = slots;
            _sptSlots = null;
        }

        // The listing fee: SPT works it out from these rates on the server, and the game shows it from the same ones.
        if (set.ListingFeeMultiplier != 1)
        {
            _sptFee ??= (ragfair.CommunityItemTax, ragfair.CommunityRequirementTax);
            ragfair.CommunityItemTax = _sptFee.Value.Item * set.ListingFeeMultiplier;
            ragfair.CommunityRequirementTax = _sptFee.Value.Requirement * set.ListingFeeMultiplier;
        }
        else if (_sptFee is { } fee)
        {
            ragfair.CommunityItemTax = fee.Item;
            ragfair.CommunityRequirementTax = fee.Requirement;
            _sptFee = null;
        }
    }

    // Rounded half up, like the settings page's table.
    // SPT 5.0 stores the counts as whole numbers (4.1: double).
    private static int Slots(int count, FleaAccessConfig set) =>
        (int)Math.Max(1, Math.Round(count * set.OfferSlotsMultiplier, MidpointRounding.AwayFromZero) + set.ExtraOfferSlots);

    // The offer slots by flea rep before these settings (SPT's, or another mod's), for the settings page.
    public static IEnumerable<RagFairActiveOfferCount> BaseSlots(GlobalTable globalTable) =>
        _sptSlots ?? globalTable.Configuration.RagFair.MaxActiveOfferCount;

    internal static double RepGain => _config?.Mod.PlayerSelling.FleaAccess.RepGainMultiplier ?? 1;
}

// Flea rep from a player's sale x repGainMultiplier. SPT 5.0 sends the game the new rating itself
// (RagfairOfferService.SendRatingChanged); 4.1 didn't, so Better Flea used to send it here.
public class RepGainPatch : AbstractPatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(RagfairOfferHelper).GetMethod(nameof(RagfairOfferHelper.IncreaseProfileRagfairRating))!;

    [PatchPrefix]
    public static void Prefix(ref double? amountToIncrementBy)
    {
        if (FleaAccess.RepGain != 1)
        {
            amountToIncrementBy *= FleaAccess.RepGain;
        }
    }
}
