using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Ragfair;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Flea;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class UnlockLevelsLoad(ConfigManager configManager, TemplateTable templates, GlobalTable globals) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        HandbookTree.Bind(templates);
        LevelGatePatch.Globals = globals;
        UnlockLevels.Apply(configManager, globals);
        new LevelGatePatch().Enable();
        return Task.CompletedTask;
    }
}

// Item unlock levels are the game's own since SPT 5.0 (RagfairLevelToTrade on items and handbook categories): the game
// shows them and SPT checks them (RagfairLevelService). They match live item for item, so Better Flea's own version
// from 4.1 is gone. What's left is this switch and the admin's own levels, written over the game's (ApplyLevels). On (the default) touches nothing, so another mod's choice stays.
// Players see a change when they next log in (the game reads globals at login).
internal static class UnlockLevels
{
    private static bool _offIsOurs;

    public static void Apply(ConfigManager configManager, GlobalTable globals)
    {
        var ragfair = globals.Configuration.RagFair;
        if (!configManager.Mod.Flea.ItemUnlockLevels)
        {
            _offIsOurs |= ragfair.RagfairMinUserLevelByCategory;
            ragfair.RagfairMinUserLevelByCategory = false;
        }
        else if (_offIsOurs)
        {
            ragfair.RagfairMinUserLevelByCategory = true;
            _offIsOurs = false;
        }
    }

    public const int MaxLevel = 79;

    // The levels as the game and other mods set them, from before ours went on. Only for the branches we changed.
    private static readonly Dictionary<MongoId, int?> GameCategories = new();
    private static readonly Dictionary<MongoId, int> GameItems = new();
    private static readonly HashSet<MongoId> Touched = new();
    private static readonly object Sync = new();

    // The admin's own levels (unlockLevels). The nearest one to the item wins. The game and SPT take the highest level
    // on the way from an item up its categories, so one category can't simply be lowered: a category gets the lowest
    // level of anything in it, and what opens later than that gets its level on itself. Only whole branches of the
    // handbook with a setting in them are touched; the others keep (or get back) what they had.
    public static void ApplyLevels(ConfigManager configManager, TemplateTable templates)
    {
        lock (Sync)
        {
            var own = OwnLevels(configManager);
            if (own.Count == 0 && Touched.Count == 0)
            {
                return;
            }

            var categories = templates.Handbook.Categories.DistinctBy(category => category.Id).ToDictionary(category => category.Id);
            var paths = categories.Keys.ToDictionary(id => id, id => Path(id, categories));
            var parents = templates.Handbook.Items.DistinctBy(entry => entry.Id).ToDictionary(entry => entry.Id, entry => entry.ParentId);
            foreach (var id in own.Keys)
            {
                if (paths.TryGetValue(id, out var path) || paths.TryGetValue(parents.GetValueOrDefault(id), out path))
                {
                    Touched.Add(path[^1]);
                }
            }

            // What each category is to open at, then what's written on it: no more than anything in it needs.
            var branch = categories.Values.Where(category => Touched.Contains(paths[category.Id][^1])).ToList();
            foreach (var category in branch)
            {
                GameCategories.TryAdd(category.Id, category.RagfairLevelToTrade);
            }

            var wanted = branch.ToDictionary(category => category.Id, category => Wanted(paths[category.Id], 0, own));
            var written = new Dictionary<MongoId, int>(wanted);
            foreach (var (id, level) in wanted)
            {
                Lower(paths[id], level, written);
            }

            var items = new List<(MongoId Id, MongoId Parent, TemplateItemProperties Properties, int Level)>();
            foreach (var (id, parent) in parents)
            {
                if (written.ContainsKey(parent) && templates.Items.GetValueOrDefault(id)?.Properties is { } properties)
                {
                    GameItems.TryAdd(id, properties.RagfairLevelToTrade);
                    var level = own.TryGetValue(id, out var single) ? single : Wanted(paths[parent], GameItems[id], own);
                    Lower(paths[parent], level, written);
                    items.Add((id, parent, properties, level));
                }
            }

            foreach (var (id, parent, properties, level) in items)
            {
                // Its categories may already hold it back that far: then its own level stays as the game has it.
                properties.RagfairLevelToTrade = level >= 0 && GameItems[id] >= 0 && Math.Max(GameItems[id], written[parent]) == level ? GameItems[id] : level;
            }

            var ownBranches = own.Keys.Select(id => paths.GetValueOrDefault(id) ?? paths.GetValueOrDefault(parents.GetValueOrDefault(id)))
                .Where(path => path is not null).Select(path => path![^1]).ToHashSet();
            foreach (var category in branch)
            {
                category.RagfairLevelToTrade = ownBranches.Contains(paths[category.Id][^1]) ? written[category.Id] : GameCategories[category.Id];
            }
        }
    }

    // For the settings page: a category's or an item's own level without the admin's changes.
    public static int GameLevel(HandbookCategory category)
    {
        lock (Sync)
        {
            return (GameCategories.TryGetValue(category.Id, out var level) ? level : category.RagfairLevelToTrade) ?? 0;
        }
    }

    public static int GameLevel(TemplateItem item)
    {
        lock (Sync)
        {
            return GameItems.TryGetValue(item.Id, out var level) ? level : item.Properties?.RagfairLevelToTrade ?? 0;
        }
    }

    private static Dictionary<MongoId, int> OwnLevels(ConfigManager configManager)
    {
        var own = new Dictionary<MongoId, int>();
        foreach (var (id, level) in configManager.Mod.Flea.LevelChanges)
        {
            if (MongoId.IsValidMongoId(id))
            {
                own[new MongoId(id)] = Math.Clamp(level, 0, MaxLevel);
            }
        }

        return own;
    }

    // A category and the ones above it, nearest first.
    private static List<MongoId> Path(MongoId id, Dictionary<MongoId, HandbookCategory> categories)
    {
        var path = new List<MongoId>();
        MongoId? next = id;
        while (next is { } here && path.Count < 32 && categories.TryGetValue(here, out var category))
        {
            path.Add(here);
            next = category.ParentId;
        }

        return path;
    }

    // The nearest level set by the admin, or the game's (the highest on the way up; under 0 means never).
    private static int Wanted(List<MongoId> path, int game, Dictionary<MongoId, int> own)
    {
        foreach (var id in path)
        {
            if (own.TryGetValue(id, out var level))
            {
                return level;
            }
        }

        var levels = path.Select(id => GameCategories.GetValueOrDefault(id) ?? 0).Append(game).ToList();
        return levels.Min() < 0 ? -1 : levels.Max();
    }

    // What can never be sold (under 0) doesn't pull its categories down.
    private static void Lower(List<MongoId> path, int level, Dictionary<MongoId, int> written)
    {
        foreach (var id in path)
        {
            if (level >= 0 && level < written[id])
            {
                written[id] = level;
            }
        }
    }
}
