using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Services.Server;

namespace BetterFlea.Prices;

[Injectable(TypePriority = OnLoadOrder.RagfairCallbacks - 1)]
public class SeasonPricesLoad(ISptLogger<SeasonPricesLoad> logger, ConfigManager configManager, TemplateTable templates,
    QuestConfig questConfig, SeasonalEventService seasonalEvents, TradersTable traders, HideoutTable hideout) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        SeasonPrices.Start(configManager, templates, questConfig, seasonalEvents, traders, hideout);
        if (SeasonPrices.Describe() is { Length: > 0 } active)
        {
            logger.Info($"[BetterFlea] Event prices: {active}");
        }

        return Task.CompletedTask;
    }
}

// Seasonal events (Christmas, Halloween, the Scourge) move prices only while they run, like live: what an event's
// quests and hideout crafts (the Christmas tree) use costs more, so do the inputs of trader barters and crafts that make
// those items (a smaller rise), what only drops during the event is plentiful and cheaper, and at Christmas warm hats
// sell for more. Once the event is over every price is back to normal; nothing it caused sticks. Uses the events SPT
// itself has running (so the flea agrees with the loot and the bots).
internal static class SeasonPrices
{
    private static ConfigManager? _config;
    private static SeasonalEventService? _events;
    private static readonly Dictionary<SeasonalEventType, HashSet<MongoId>> Wanted = new();
    private static readonly Dictionary<SeasonalEventType, HashSet<MongoId>> EventOnly = new();
    // One step back: what goes into a trader barter or a hideout craft that makes a wanted item.
    private static readonly Dictionary<SeasonalEventType, HashSet<MongoId>> Feeds = new();
    // The Christmas tree's crafts only run at Christmas.
    private const int ChristmasTreeArea = 21;
    private static HashSet<MongoId> _warm = [];

    private static EventPricesConfig? Settings => _config?.Mod.Economy.EventPrices;

    public static void Start(ConfigManager config, TemplateTable templates, QuestConfig questConfig, SeasonalEventService events,
        TradersTable traders, HideoutTable hideout)
    {
        _config = config;
        _events = events;
        Wanted.Clear();
        foreach (var (questId, data) in questConfig.EventQuests)
        {
            if (data.Season is SeasonalEventType.None or SeasonalEventType.Promo || !templates.Quests.TryGetValue(questId, out var quest))
            {
                continue;
            }

            foreach (var condition in quest.Conditions?.AvailableForFinish ?? [])
            {
                if (condition.ConditionType != "HandoverItem")
                {
                    continue;
                }

                // "Any food" style hand-overs spread over many items and move none of them.
                var targets = (condition.Target?.List ?? (condition.Target?.Item is { } one ? [one] : []))
                    .Where(MongoId.IsValidMongoId).Select(id => new MongoId(id)).Where(tpl => !Money.GetMoneyTpls().Contains(tpl)).ToList();
                if (targets.Count is > 0 and <= 4)
                {
                    Set(Wanted, data.Season).UnionWith(targets);
                }
            }
        }

        var recipes = hideout.Production.Recipes;
        foreach (var recipe in recipes.Where(recipe => (int)recipe.AreaType == ChristmasTreeArea))
        {
            Set(Wanted, SeasonalEventType.Christmas).UnionWith(Inputs(recipe.Requirements));
        }

        // What makes a wanted item: every trader barter and every craft outside the event's own area.
        var makers = new List<(MongoId Made, List<MongoId> Inputs)>();
        foreach (var trader in traders.Values)
        {
            if (trader.Assort?.Items is not { } items || trader.Assort.BarterScheme is not { } schemes)
            {
                continue;
            }

            foreach (var item in items.Where(item => item.ParentId == "hideout"))
            {
                foreach (var scheme in schemes.GetValueOrDefault(item.Id) ?? [])
                {
                    var inputs = scheme.Where(cost => cost.Template is { } tpl && !Money.GetMoneyTpls().Contains(tpl))
                        .Select(cost => cost.Template).Distinct().ToList();
                    if (inputs.Count > 0)
                    {
                        makers.Add((item.Template, inputs));
                    }
                }
            }
        }

        foreach (var recipe in recipes.Where(recipe => (int)recipe.AreaType != ChristmasTreeArea))
        {
            if (Inputs(recipe.Requirements) is { Count: > 0 } inputs)
            {
                makers.Add((recipe.EndProduct, inputs));
            }
        }

        Feeds.Clear();
        foreach (var (type, wanted) in Wanted)
        {
            var feeds = Set(Feeds, type);
            foreach (var (made, inputs) in makers.Where(maker => wanted.Contains(maker.Made)))
            {
                feeds.UnionWith(inputs.Where(input => !wanted.Contains(input)));
            }
        }

        EventOnly.Clear();
        Set(EventOnly, SeasonalEventType.Christmas).UnionWith(events.GetChristmasEventItems());
        Set(EventOnly, SeasonalEventType.Halloween).UnionWith(events.GetHalloweenEventItems());
        _warm = (Settings?.WinterWearItems ?? []).Where(MongoId.IsValidMongoId).Select(id => new MongoId(id)).ToHashSet();
    }

    private static List<MongoId> Inputs(IEnumerable<SPTarkov.Server.Core.Models.Eft.Hideout.Requirement>? requirements) =>
        (requirements ?? []).Where(requirement => requirement.Type == "Item" && requirement.TemplateId is { } tpl && !Money.GetMoneyTpls().Contains(tpl))
            .Select(requirement => requirement.TemplateId!.Value).Distinct().ToList();

    private static HashSet<MongoId> Set(Dictionary<SeasonalEventType, HashSet<MongoId>> sets, SeasonalEventType type) =>
        sets.TryGetValue(type, out var set) ? set : sets[type] = [];

    private static IEnumerable<SeasonalEventType> Active()
    {
        if (_events is null || Settings is not { Enabled: true })
        {
            return [];
        }

        return _events.GetActiveEvents().Select(seasonal => seasonal.Type).Distinct();
    }

    // 1 = no event touches this item right now.
    public static double Factor(MongoId tpl)
    {
        if (Settings is not { Enabled: true } settings)
        {
            return 1;
        }

        var factor = 1.0;
        foreach (var type in Active())
        {
            // An item can be both: Christmas ornaments drop everywhere and the tree eats them.
            if (EventOnly.TryGetValue(type, out var only) && only.Contains(tpl))
            {
                factor *= settings.EventItemMultiplier;
            }

            if (Wanted.TryGetValue(type, out var wanted) && wanted.Contains(tpl))
            {
                factor *= settings.QuestItemMultiplier;
            }
            else if (Feeds.TryGetValue(type, out var feeds) && feeds.Contains(tpl))
            {
                factor *= settings.FeedsMultiplier;
            }

            if (type == SeasonalEventType.Christmas && _warm.Contains(tpl))
            {
                factor *= settings.WinterWearMultiplier;
            }
        }

        return factor;
    }

    public static string Describe()
    {
        var active = Active().ToList();
        return string.Join(", ", active.Select(type =>
            $"{type} ({(Wanted.TryGetValue(type, out var w) ? w.Count : 0)} event items wanted, {(Feeds.TryGetValue(type, out var f) ? f.Count : 0)} items that make them, {(EventOnly.TryGetValue(type, out var o) ? o.Count : 0)} event items cheaper"
            + (type == SeasonalEventType.Christmas ? $", {_warm.Count} warm hats dearer)" : ")")));
    }
}
