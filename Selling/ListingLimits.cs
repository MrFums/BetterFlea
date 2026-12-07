using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables.Globals;
using SPTarkov.Server.Core.Services.Locales;

namespace BetterFlea.Selling;

// Live's per-item flea limits (globals RagFair.ItemRestrictions: graphics cards, LEDX, keycards, cases, some keys and
// valuables). The game's own add-offer window already checks them, exactly as here: the item's own entry or the
// nearest one up its parent chain; MaxFleaStacked against this offer, MaxFlea against this offer plus the player's
// active offers of the same item; a negative value means no limit. The server checks them too, so a quick-sell mod
// can't go round the window. Off: the table is emptied, so the game (after a restart, it reads globals at login)
// doesn't check either, and put back when switched on again. Generated offers keep to MaxFleaStacked too: live, every
// seller is a player.
internal static class ListingLimits
{
    private static ConfigManager? _config;
    private static GlobalTable? _globals;
    private static ItemHelper? _itemHelper;
    private static List<RagFairItemRestriction>? _live;
    private static Dictionary<MongoId, RagFairItemRestriction> _byTpl = new();

    public static void Apply(ConfigManager configManager, GlobalTable globalTable, ItemHelper? itemHelper = null)
    {
        _config = configManager;
        _globals = globalTable;
        _itemHelper = itemHelper ?? _itemHelper;
        var ragfair = globalTable.Configuration.RagFair;
        _live ??= (ragfair.ItemRestrictions ?? []).ToList();
        // SPT 5.0 keeps TemplateId as a string (4.1: MongoId); entries that aren't a valid id are skipped.
        _byTpl = _live.Where(entry => MongoId.IsValidMongoId(entry.TemplateId))
            .GroupBy(entry => new MongoId(entry.TemplateId)).ToDictionary(group => group.Key, group => group.First());
        ragfair.ItemRestrictions = On ? _live.ToList() : [];
    }

    public static bool On => _config?.Mod.PlayerSelling.ListingLimits != false;

    public static int Count => _live?.Count ?? 0;

    // The limit for an item: its own entry, else its nearest parent's. Null = none.
    public static RagFairItemRestriction? For(MongoId tpl)
    {
        if (!On || _itemHelper is null || _byTpl.Count == 0)
        {
            return null;
        }

        var current = tpl;
        for (var depth = 0; depth < 20 && !current.IsEmpty; depth++)
        {
            if (_byTpl.TryGetValue(current, out var found))
            {
                return found;
            }

            var template = _itemHelper.GetItem(current).Value;
            if (template?.Parent is not { } parent || parent.IsEmpty || parent == current)
            {
                break;
            }

            current = parent;
        }

        return null;
    }

    // The game's own message, in the player's language: "This item ({0}) has a listing limit! Maximum: {1}, in one
    // pack: {2}", with the item's name as the game shows it.
    public static string Message(MongoId tpl, RagFairItemRestriction limit, LocaleService? locales)
    {
        const string key = "ragfair/restrictionLimits{0}{1}{2}";
        string? Text(string id)
        {
            try
            {
                if (locales?.GetLocaleDb(locales.GetDesiredGameLocale()) is { } locale && locale.TryGetValue(id, out var text) && !string.IsNullOrEmpty(text))
                {
                    return text;
                }

                return locales?.GetLocaleDb("en") is { } english && english.TryGetValue(id, out var englishText) && !string.IsNullOrEmpty(englishText)
                    ? englishText : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        var name = Text($"{tpl} Name") ?? _itemHelper?.GetItem(tpl).Value?.Name ?? tpl.ToString();
        var format = Text(key) ?? "This item ({0}) has a listing limit!\nMaximum: {1}, in one pack: {2}";
        try
        {
            return string.Format(format, name, limit.MaxFlea, limit.MaxFleaStacked);
        }
        catch (FormatException)
        {
            return $"This item ({name}) has a listing limit! Maximum: {limit.MaxFlea}, in one pack: {limit.MaxFleaStacked}";
        }
    }

    // Null = fine, otherwise the item that's over its limit. listed: the offer's root items (with stack counts).
    public static (MongoId Tpl, RagFairItemRestriction Limit)? Over(PmcData pmcData, IEnumerable<Item> roots)
    {
        if (!On)
        {
            return null;
        }

        foreach (var group in roots.GroupBy(item => item.Template))
        {
            if (For(group.Key) is not { } limit)
            {
                continue;
            }

            var inOffer = group.Sum(item => Units(item));
            if (limit.MaxFleaStacked >= 0 && inOffer > limit.MaxFleaStacked)
            {
                return (group.Key, limit);
            }

            var already = ActiveUnits(pmcData, group.Key);
            if (limit.MaxFlea >= 0 && inOffer + already > limit.MaxFlea)
            {
                return (group.Key, limit);
            }
        }

        return null;
    }

    private static double Units(Item item) => Math.Max(1, item.Upd?.StackObjectsCount ?? 1);

    // The player's offers still up, of this exact item: every item in them, as the game counts (TotalItemCount).
    private static double ActiveUnits(PmcData pmcData, MongoId tpl)
    {
        var total = 0.0;
        foreach (var offer in pmcData.RagfairInfo?.Offers ?? [])
        {
            if (offer.Items is not { Count: > 0 } items)
            {
                continue;
            }

            var rootParent = items[0].ParentId;
            total += items.Where(item => item.ParentId == rootParent && item.Template == tpl).Sum(Units);
        }

        return total;
    }

    // A generated offer of a limited item is never bigger than one player could list.
    public static void CapOffer(CreateFleaOfferDetails details)
    {
        if (details.Creator != OfferCreator.FakePlayer || details.Items is not [{ } root, ..] || For(root.Template) is not { MaxFleaStacked: >= 0 } limit)
        {
            return;
        }

        var cap = Math.Max(1, (int)limit.MaxFleaStacked);
        var quantity = Math.Max(1, details.Quantity);
        if (details.SellInOnePiece && quantity > cap && details.BarterScheme is { Count: > 0 } scheme)
        {
            // A pack's price is for the whole pack.
            foreach (var barter in scheme.Where(barter => barter.Count.HasValue))
            {
                barter.Count = Math.Max(1, Math.Round(barter.Count!.Value * cap / quantity));
            }
        }

        if (quantity > cap)
        {
            details.Quantity = cap;
        }

        if (root.Upd?.StackObjectsCount > cap)
        {
            root.Upd.StackObjectsCount = cap;
        }

        if (details.SellInOnePiece && details.Quantity <= 1)
        {
            details.SellInOnePiece = false;
        }
    }
}
