using System.Collections.Concurrent;
using System.Text.Json.Serialization;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Services.Ragfair;
using BetterFlea.Flea;
using BetterFlea.Offers;

namespace BetterFlea.Prices;

[Injectable(TypePriority = OnLoadOrder.RagfairCallbacks + 1)]
public class MarketEventsLoad(ISptLogger<MarketEventsLoad> logger, ConfigManager configManager, ItemHelper itemHelper,
    TemplateTable templates, RagfairOfferService ragfairOfferService, LocaleService locales) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(configManager.ModPath))
        {
            configManager.Load();
        }

        MarketEvents.Start(configManager, itemHelper, templates, ragfairOfferService, locales, message => logger.Info(message));
        return Task.CompletedTask;
    }
}

// Market events: now and then something happens to a part of the market for a few hours. A Bitcoin crash floods the
// flea with graphics cards, a fuel crisis sends fuel up, someone dumps a stash of valuables. Prices ease in and out
// over the first and last part of it (offers already up move with them, so old stock never becomes a free deal), there
// are more or fewer offers, and players' own listings of those items sell faster or slower. Shown on the settings
// page's Home and Stocks tabs. Saved in data/market-events.json, so a restart carries on.
internal static class MarketEvents
{
    private const string FileName = "market-events.json";

    private static readonly MongoId GraphicsCard = new("57347ca924597744596b4e71");
    private static readonly MongoId RoundBase = new("5485a8684bdc2da71d8b4567");
    private static readonly MongoId AmmoBoxBase = new("543be5cb4bdc2deb348b4568");
    private static readonly MongoId FuelBase = new("5d650c3e815116009f6201d2");
    private static readonly MongoId JewelryBase = new("57864a3d24597754843f8721");
    private static readonly MongoId ElectronicsBase = new("57864ee62459775490116fc1");
    private static readonly MongoId BarterBase = new("5448eb774bdc2d0a728b4567");
    private static readonly MongoId NightVisionBase = new("5a2c3a9486f774688b05e574");
    private static readonly MongoId ThermalBase = new("5d21f59b6dbe99052b54ef83");

    // Calibres an ammo shortage can hit, and how the page names them.
    private static readonly (string Calibre, string Name)[] Calibres =
    [
        ("Caliber556x45NATO", "5.56x45"), ("Caliber545x39", "5.45x39"), ("Caliber762x39", "7.62x39"), ("Caliber762x51", "7.62x51"),
        ("Caliber762x54R", "7.62x54R"), ("Caliber9x19PARA", "9x19"), ("Caliber12g", "12 gauge"), ("Caliber9x39", "9x39"),
        ("Caliber366TKM", ".366 TKM"), ("Caliber46x30", "4.6x30"), ("Caliber57x28", "5.7x28"), ("Caliber68x51", "6.8x51")
    ];

    // What an event picks when it starts: nothing (a fixed set of items), a calibre, or one item.
    private enum Pick { None, Calibre, Gun, BodyArmour, Helmet, Key, QuestItem }

    // id, name, what happened ({0} = the calibre or the item's short name), how often (weight), price change range,
    // offers and how fast players' listings sell at the height of it, and what it hits (target = what it picked).
    // Group: never two events of the same group at once (a gun's hype and a nerf, a shortage and a glut, two
    // whole-market events, a crash and a craze).
    private sealed record Kind(string Id, string Name, string Text, double Weight, double MinChange, double MaxChange, double Offers, double Speed,
        Func<MongoId, string?, bool> Hits, Pick Pick = Pick.None, string? Group = null);

    private static readonly Kind[] Kinds =
    [
        new("gpu-crash", "Bitcoin crash", "Bitcoin's price fell and miners are selling off their graphics cards.", 0.6, -0.4, -0.25, 1.6, 0.7,
            (tpl, _) => tpl == GraphicsCard, Group: "gpu"),
        new("gpu-rush", "Mining craze", "Everyone's building a Bitcoin farm: graphics cards are hard to find.", 0.5, 0.25, 0.45, 0.6, 1.6,
            (tpl, _) => tpl == GraphicsCard, Group: "gpu"),
        new("med-shortage", "Medical shortage", "Medkits, bandages and painkillers are running short.", 1.0, 0.2, 0.35, 0.6, 1.5,
            (tpl, _) => Category(tpl) is "medical.medkits" or "medical.bandagesAndSplints" or "medical.painkillers"),
        new("stim-dump", "Stim stash dumped", "Someone is selling off a big stash of stims.", 0.6, -0.3, -0.2, 1.5, 0.7,
            (tpl, _) => Category(tpl) == "medical.stimulants"),
        new("ammo-shortage", "{0} shortage", "{0} ammo is scarce: what's left costs more and sells fast.", 1.2, 0.25, 0.5, 0.5, 1.6,
            (tpl, calibre) => calibre is not null && CalibreOf(tpl) == calibre, Pick.Calibre, "calibre"),
        new("ammo-glut", "{0} glut", "Someone dumped crates of {0} on the flea: the rounds are cheap for now.", 0.6, -0.3, -0.15, 1.5, 0.7,
            (tpl, calibre) => calibre is not null && CalibreOf(tpl) == calibre, Pick.Calibre, "calibre"),
        new("fuel-crisis", "Fuel crisis", "Fuel is running out across Tarkov's hideouts.", 0.7, 0.3, 0.5, 0.6, 1.5,
            (tpl, _) => IsA(tpl, FuelBase)),
        new("key-hype", "Key hype", "A streamer's loot run has everyone after marked keys and keycards.", 0.6, 0.15, 0.3, 0.7, 1.4,
            (tpl, _) => Category(tpl) is "keys.markedKeys" or "keys.keycards"),
        new("hideout-rush", "Hideout rush", "Everyone's upgrading their hideout: building materials are in demand.", 0.8, 0.15, 0.3, 0.7, 1.4,
            (tpl, _) => IsA(tpl, BarterBase) && WipeEconomy.HideoutItems.Contains(tpl)),
        new("valuables-dump", "Valuables dumped", "Someone cleared out their stash: jewellery and valuables are everywhere.", 0.6, -0.25, -0.15, 1.5, 0.7,
            (tpl, _) => IsA(tpl, JewelryBase)),
        new("electronics-flood", "Electronics glut", "Raiders hit Interchange hard: electronics are flooding in.", 0.6, -0.2, -0.12, 1.4, 0.75,
            (tpl, _) => IsA(tpl, ElectronicsBase)),
        new("gunsmith-weekend", "Gunsmith weekend", "Gun sellers are clearing stock: guns and weapon parts are cheaper.", 0.6, -0.18, -0.1, 1.3, 1.0,
            (tpl, _) => Category(tpl) is { } category && (category == "weapons.guns" || category.StartsWith("weaponParts.", StringComparison.Ordinal))),
        new("armour-panic", "Armour panic", "A run of headshots and lost kits: high-class armour is in demand.", 0.6, 0.15, 0.3, 0.7, 1.4,
            (tpl, _) => WipeEconomy.ArmourClassOf(tpl) >= 5),
        new("food-shortage", "Food and water shortage", "Supplies aren't getting through: food and drink are running short.", 0.5, 0.2, 0.35, 0.6, 1.4,
            (tpl, _) => Category(tpl) == "other.foodAndDrink"),
        new("flea-sale", "Flea sale", "A slow week: sellers everywhere are cutting their prices.", 0.3, -0.12, -0.08, 1.2, 1.2,
            (_, _) => true, Group: "market"),
        new("inflation", "Inflation", "The rouble is weak: everything on the flea costs a bit more.", 0.3, 0.06, 0.1, 1.0, 1.0,
            (_, _) => true, Group: "market"),
        new("wipe-rumour", "Wipe rumours", "Word is a wipe is coming: players are dumping their stashes on the flea.", 0.25, -0.15, -0.1, 1.4, 0.8,
            (_, _) => true, Group: "market"),

        // One item, picked when the event starts: streamers, videos, patch notes, quests.
        new("gun-hype", "{0} hype", "A big streamer has been running the {0} all week: everyone wants one.", 0.9, 0.2, 0.4, 0.7, 1.5,
            IsTarget, Pick.Gun, "gun"),
        new("gun-nerf", "{0} nerfed", "Patch notes nerfed the {0}: people are selling theirs off.", 0.5, -0.3, -0.15, 1.4, 0.7,
            IsTarget, Pick.Gun, "gun"),
        new("armour-video", "{0} is the meta", "A YouTube video called the {0} the best armour in the game: everyone's buying one.", 0.8, 0.2, 0.45, 0.6, 1.5,
            IsTarget, Pick.BodyArmour, "armour"),
        new("helmet-video", "{0} on top", "A helmet tier list put the {0} at the top: it's flying off the flea.", 0.6, 0.2, 0.4, 0.6, 1.5,
            IsTarget, Pick.Helmet, "helmet"),
        new("key-video", "{0} key hype", "A streamer showed off the loot behind the {0}: everyone wants it.", 0.6, 0.25, 0.6, 0.6, 1.5,
            IsTarget, Pick.Key, "key"),
        new("quest-rush", "{0} wanted", "Everyone's on the same quest, and it wants the {0}.", 0.7, 0.25, 0.5, 0.6, 1.6,
            IsTarget, Pick.QuestItem, "quest"),

        // More of the market at once.
        new("suppressor-meta", "Suppressor meta", "A streamer went all in on quiet builds: suppressors are in demand.", 0.5, 0.15, 0.3, 0.7, 1.4,
            (tpl, _) => IsA(tpl, BaseClasses.SILENCER)),
        new("night-raids", "Night raids", "Night raids are the meta: night vision and thermals are wanted.", 0.5, 0.2, 0.35, 0.7, 1.4,
            (tpl, _) => IsA(tpl, NightVisionBase) || IsA(tpl, ThermalBase)),
        new("grenade-surplus", "Grenade surplus", "Someone emptied a crate of grenades onto the flea.", 0.4, -0.25, -0.15, 1.5, 0.75,
            (tpl, _) => Category(tpl) == "weapons.throwables")
    ];

    private static bool IsTarget(MongoId tpl, string? target) => target is not null && tpl.ToString() == target;

    // Handbook price by item, for picking what an event is about.
    private static Dictionary<MongoId, double>? _book;

    private static double Book(MongoId tpl)
    {
        _book ??= _templates?.Handbook.Items.GroupBy(entry => entry.Id).ToDictionary(group => group.Key, group => (double)(group.First().Price ?? 0));
        return _book?.GetValueOrDefault(tpl) ?? 0;
    }

    private static readonly ConcurrentDictionary<Pick, MongoId[]> Candidates = new();

    // What an item event can pick: things people would talk about, all sellable on the flea.
    private static MongoId[] CandidatesFor(Pick pick) => Candidates.GetOrAdd(pick, kind =>
    {
        if (_templates is null)
        {
            return [];
        }

        bool Wanted(MongoId tpl) => kind switch
        {
            Pick.Gun => Category(tpl) == "weapons.guns" && Book(tpl) >= 20000,
            Pick.BodyArmour => Category(tpl) is "gear.bodyArmor" or "gear.armoredRigs" && WipeEconomy.ArmourClassOf(tpl) >= 4,
            Pick.Helmet => Category(tpl) == "gear.headwear" && WipeEconomy.ArmourClassOf(tpl) >= 3,
            Pick.Key => Category(tpl) is "keys.mechanicalKeys" or "keys.markedKeys" && Book(tpl) >= 60000,
            Pick.QuestItem => Category(tpl) == "other.barterItems" && WipeEconomy.QuestItems.Contains(tpl) && Book(tpl) >= 5000,
            _ => false
        };

        return _templates.Handbook.Items.Select(entry => entry.Id).Distinct()
            .Where(tpl => _templates.Items.GetValueOrDefault(tpl)?.Properties?.CanSellOnRagfair == true && Book(tpl) > 0 && Wanted(tpl))
            .ToArray();
    });

    // Under Gate. What a new event picks: a calibre or an item. Null when there's nothing it could move.
    private static string? PickTarget(Kind kind)
    {
        if (kind.Pick == Pick.None)
        {
            return null;
        }

        if (kind.Pick == Pick.Calibre)
        {
            return Calibres[Random.Shared.Next(Calibres.Length)].Calibre;
        }

        // Not an item another event already moves (whole-market events aside), tried in a random order.
        var free = CandidatesFor(kind.Pick)
            .Where(tpl => _state.Active.All(running => KindOf(running.Id) is not { } other || other.Group == "market" || !other.Hits(tpl, running.Calibre)))
            .OrderBy(_ => Random.Shared.Next())
            .Take(40);
        return free.FirstOrDefault(tpl => Moves(kind, tpl)) is { IsEmpty: false } found ? found.ToString() : null;
    }

    // Whether the event would really move the item's price, from what it sells for now. A rise stops at the cheapest
    // trader price (PriceGate.Rise) and a fall at what a trader pays (the floor), so a streamer's gun a trader sells for
    // about its flea price, or a nerfed gun already at its floor, would change nothing. Needs room for the event's
    // smallest change.
    private static bool Moves(Kind kind, MongoId tpl)
    {
        try
        {
            var price = BetterFlea.Selling.SaleDelayGate.NormalPrice([new Item { Id = new MongoId(), Template = tpl }]) ?? 0;
            if (price <= 0)
            {
                return false;
            }

            if (kind.MaxChange > 0)
            {
                // The cap goes by the item's own normal flea price too (RiseRoom), which for a gun isn't its price.
                var trader = PriceGate.TraderSellPrice(tpl);
                return (trader <= 0 || trader >= price * (1 + kind.MinChange)) && PriceGate.RiseRoom(tpl) >= 1 + kind.MinChange;
            }

            return price * (1 + kind.MaxChange) >= PriceGate.FloorFor(tpl, null, Money.ROUBLES);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public sealed class Running
    {
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("calibre")] public string? Calibre { get; set; }
        [JsonPropertyName("change")] public double Change { get; set; }
        [JsonPropertyName("start")] public long Start { get; set; }
        [JsonPropertyName("end")] public long End { get; set; }
    }

    private sealed class State
    {
        [JsonPropertyName("active")] public List<Running> Active { get; set; } = new();
        // Ended events: id -> when, so the same one doesn't come straight back.
        [JsonPropertyName("ended")] public Dictionary<string, long> Ended { get; set; } = new();
        [JsonPropertyName("history")] public List<Running> History { get; set; } = new();
    }

    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static TemplateTable? _templates;
    private static RagfairOfferService? _offers;
    private static LocaleService? _locales;
    private static Action<string>? _log;
    private static Timer? _timer;
    private static State _state = new();
    private static readonly object Gate = new();
    private static readonly ConcurrentDictionary<MongoId, string?> Categories = new();
    private static readonly ConcurrentDictionary<MongoId, string?> CalibreCache = new();

    // Offer id -> the event factor its price was made at, for offers of items an event moves.
    private static readonly ConcurrentDictionary<MongoId, double> PricedAt = new();

    private static MarketEventsConfig Settings => _config?.Mod.GeneratedOffers.MarketEvents ?? new MarketEventsConfig();

    private static long Now() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    public static void Start(ConfigManager configManager, ItemHelper itemHelper, TemplateTable templates, RagfairOfferService offers, LocaleService locales,
        Action<string> log)
    {
        _config = configManager;
        _locales = locales;
        _itemHelper = itemHelper;
        _templates = templates;
        _offers = offers;
        _log = log;
        _state = DataFiles.Read<State>(FileName) ?? new State();
        _state.Active.RemoveAll(running => Kinds.All(kind => kind.Id != running.Id));
        _timer ??= new Timer(_ => Tick(), null, TimeSpan.FromSeconds(20), TimeSpan.FromMinutes(1));
    }

    private static bool On => Settings.Enabled;

    private static Kind? KindOf(string id) => Kinds.FirstOrDefault(kind => kind.Id == id);

    private static string? Category(MongoId tpl) => Categories.GetOrAdd(tpl, id =>
        _templates?.Items.GetValueOrDefault(id) is { } item && _itemHelper is not null ? FleaCategories.Find(item, _itemHelper)?.Name : null);

    private static bool IsA(MongoId tpl, MongoId baseClass) => _itemHelper?.IsOfBaseclass(tpl, baseClass) == true;

    // A round's calibre, or the calibre of the rounds in an ammo box.
    private static string? CalibreOf(MongoId tpl) => CalibreCache.GetOrAdd(tpl, id =>
    {
        if (_itemHelper is null || _templates?.Items.GetValueOrDefault(id) is not { } item)
        {
            return null;
        }

        if (_itemHelper.IsOfBaseclass(id, RoundBase))
        {
            return item.Properties?.Caliber;
        }

        if (_itemHelper.IsOfBaseclass(id, AmmoBoxBase) && item.Properties?.StackSlots?.FirstOrDefault()?.Properties?.Filters?.FirstOrDefault()?.Filter?.FirstOrDefault() is { } round)
        {
            return _templates.Items.GetValueOrDefault(round)?.Properties?.Caliber;
        }

        return null;
    });

    // 0 to 1: how far into the event it is, eased in over the first part and out over the last.
    private static double Ramp(Running running, long now)
    {
        if (now <= running.Start || now >= running.End)
        {
            return 0;
        }

        var ramp = Math.Clamp((running.End - running.Start) * 0.15, 20 * 60, 60 * 60);
        return Smooth((now - running.Start) / ramp) * Smooth((running.End - now) / ramp);
    }

    private static double Smooth(double t)
    {
        t = Math.Clamp(t, 0, 1);
        return t * t * (3 - 2 * t);
    }

    private static List<Running> Active()
    {
        lock (Gate)
        {
            return _state.Active.ToList();
        }
    }

    private static double Effect(MongoId tpl, Func<Kind, Running, double, double> each)
    {
        if (!On)
        {
            return 1;
        }

        var now = Now();
        var factor = 1.0;
        foreach (var running in Active())
        {
            if (KindOf(running.Id) is { } kind && kind.Hits(tpl, running.Calibre))
            {
                factor *= each(kind, running, Ramp(running, now));
            }
        }

        return factor;
    }

    // Price multiplier for the item right now. 1 = no event.
    public static double Factor(MongoId tpl) =>
        Math.Clamp(Effect(tpl, (_, running, ramp) => 1 + running.Change * Settings.Strength * ramp), 0.3, 3);

    // The event's part of the price after the trader cap (PriceGate.Rise): what a new offer really gets from it.
    public static double Applied(MongoId tpl) => PriceGate.Rise(tpl) / WipeEconomy.NeedFactor(tpl);

    // More or fewer offers of the item.
    public static double OffersFactor(MongoId tpl) =>
        Math.Clamp(Effect(tpl, (kind, _, ramp) => 1 + (kind.Offers - 1) * Math.Min(1, Settings.Strength) * ramp), 0.3, 3);

    // How much faster players' listings of the item sell (below 1 = slower).
    public static double Speed(MongoId tpl) =>
        Math.Clamp(Effect(tpl, (kind, _, ramp) => 1 + (kind.Speed - 1) * Math.Min(1, Settings.Strength) * ramp), 0.3, 3);

    // A new offer is priced at today's factor: remember it, so it moves with the event from here.
    public static void Priced(RagfairOffer offer)
    {
        if (!On || offer.Items is not { Count: > 0 } items || Active().Count == 0)
        {
            return;
        }

        var factor = Applied(items[0].Template);
        if (Math.Abs(factor - 1) > 0.001)
        {
            PricedAt[offer.Id] = factor;
        }
    }

    private static void Tick()
    {
        try
        {
            var now = Now();
            var settings = Settings;
            var changed = false;
            lock (Gate)
            {
                foreach (var ended in _state.Active.Where(running => running.End <= now).ToList())
                {
                    _state.Active.Remove(ended);
                    _state.Ended[ended.Id] = now;
                    _log?.Invoke($"[BetterFlea] Market events: {Title(ended)} is over.");
                    changed = true;
                }

                if (settings.Enabled && _state.Active.Count < settings.MaxActive && Random.Shared.NextDouble() < settings.ChancePerHour / 60)
                {
                    changed |= StartRandom(now, settings);
                }
            }

            Reprice(now);
            if (changed)
            {
                Save();
            }
        }
        catch (Exception ex)
        {
            DebugLog.Summary(() => $"Market events: tick failed: {ex.GetBaseException().Message}");
        }
    }

    // Under Gate.
    private static bool StartRandom(long now, MarketEventsConfig settings)
    {
        var cooldown = 12 * 3600;
        var groups = _state.Active.Select(running => KindOf(running.Id)?.Group).Where(group => group is not null).ToHashSet();
        var choices = Kinds.Where(kind => !settings.Disabled.Contains(kind.Id)
            && _state.Active.All(running => running.Id != kind.Id)
            && now - _state.Ended.GetValueOrDefault(kind.Id) >= cooldown
            // Never two of a group at once: two whole-market events, a crash and a craze, a gun's hype and a nerf.
            && (kind.Group is null || !groups.Contains(kind.Group))
            && (kind.Pick is Pick.None or Pick.Calibre || CandidatesFor(kind.Pick).Length > 0))
            .ToList();
        if (choices.Count == 0)
        {
            return false;
        }

        var pick = Random.Shared.NextDouble() * choices.Sum(kind => kind.Weight);
        var chosen = choices[^1];
        foreach (var kind in choices)
        {
            pick -= kind.Weight;
            if (pick < 0)
            {
                chosen = kind;
                break;
            }
        }

        // An item event with nothing it could move waits for another time.
        var target = PickTarget(chosen);
        if (chosen.Pick != Pick.None && target is null)
        {
            return false;
        }

        var hours = settings.MinHours + Random.Shared.NextDouble() * Math.Max(0, settings.MaxHours - settings.MinHours);
        Begin(chosen, now, hours, target);
        return true;
    }

    // Under Gate.
    private static Running Begin(Kind kind, long now, double hours, string? target)
    {
        var running = new Running
        {
            Id = kind.Id,
            Calibre = kind.Pick == Pick.None ? null : target ?? PickTarget(kind),
            Change = Math.Round(kind.MinChange + Random.Shared.NextDouble() * (kind.MaxChange - kind.MinChange), 3),
            Start = now,
            End = now + (long)(hours * 3600)
        };
        _state.Active.RemoveAll(other => other.Id == kind.Id);
        _state.Active.Add(running);
        _state.History.Add(running);
        if (_state.History.Count > 20)
        {
            _state.History.RemoveRange(0, _state.History.Count - 20);
        }

        _log?.Invoke($"[BetterFlea] Market events: {Title(running)} ({running.Change * 100:+0;-0}% for {hours:0.#} hours). {Text(running)}");
        return running;
    }

    // name: an item's short name (English in the log, the page's language on the page).
    private static string Title(Running running, Func<MongoId, string>? name = null) =>
        string.Format(KindOf(running.Id)?.Name ?? running.Id, TargetName(running, name));

    // A quest item by its full name in the text ("the Jar of pickles", not "the Pickles").
    private static string Text(Running running, Func<MongoId, string>? name = null, Func<MongoId, string>? fullName = null) =>
        string.Format(KindOf(running.Id)?.Text ?? "", TargetName(running, KindOf(running.Id)?.Pick == Pick.QuestItem ? fullName ?? EnglishName : name));

    private static string TargetName(Running running, Func<MongoId, string>? name)
    {
        var target = running.Calibre;
        if (KindOf(running.Id)?.Pick is Pick.None or Pick.Calibre or null || target is null || !MongoId.IsValidMongoId(target))
        {
            return Calibres.FirstOrDefault(entry => entry.Calibre == target).Name ?? target?.Replace("Caliber", "") ?? "";
        }

        return (name ?? EnglishShortName)(new MongoId(target));
    }

    private static string EnglishName(MongoId tpl) =>
        _locales?.GetLocaleDb("en") is { } english && english.TryGetValue(tpl + " Name", out var text) && !string.IsNullOrWhiteSpace(text) ? text : EnglishShortName(tpl);

    private static string EnglishShortName(MongoId tpl)
    {
        try
        {
            return _locales?.GetLocaleDb("en") is { } english && english.TryGetValue(tpl + " ShortName", out var text) && !string.IsNullOrWhiteSpace(text)
                ? text
                : _templates?.Items.GetValueOrDefault(tpl)?.Properties?.ShortName ?? tpl.ToString();
        }
        catch (Exception)
        {
            return tpl.ToString();
        }
    }

    // Offers already up move with the event: a spike doesn't leave yesterday's cheap stock as free money, a crash
    // doesn't leave yesterday's prices sitting over everyone else's. Money offers from other sellers only.
    private static void Reprice(long now)
    {
        if (_offers is null || _itemHelper is null)
        {
            return;
        }

        var active = Active();
        if (active.Count == 0 && PricedAt.IsEmpty)
        {
            return;
        }

        var moved = 0;
        foreach (var offer in _offers.GetOffers())
        {
            if (!offer.IsFakePlayerOffer() || offer.Items is not { Count: > 0 } items || offer.Requirements is not { } requirements)
            {
                continue;
            }

            var target = On ? Applied(items[0].Template) : 1;
            var had = PricedAt.GetValueOrDefault(offer.Id, 1);
            if (Math.Abs(target / had - 1) < 0.005)
            {
                continue;
            }

            if (!requirements.All(requirement => _itemHelper.IsOfBaseclass(requirement.TemplateId, BaseClasses.MONEY)))
            {
                PricedAt.TryRemove(offer.Id, out _);
                continue;
            }

            var ratio = target / had;

            // Never under what a trader pays for it: a fall stops at the floor (or buying on the flea and selling to a
            // trader would pay). What was really applied is remembered, so the end of the event takes back only that.
            var total = requirements.Sum(requirement => requirement.Count ?? 0);
            if (ratio < 1 && total > 0 && requirements.Count() == 1)
            {
                var units = offer.SellInOnePiece == true ? Math.Max(1, offer.Quantity) : 1;
                var floor = Math.Ceiling(PriceGate.FloorForItems(items, requirements.First().TemplateId) * units);
                if (floor > 0 && total * ratio < floor)
                {
                    ratio = Math.Min(1, floor / total);
                }
            }

            if (Math.Abs(ratio - 1) < 0.0005)
            {
                continue;
            }

            foreach (var requirement in requirements)
            {
                requirement.Count = Math.Max(1, Math.Round((requirement.Count ?? 1) * ratio));
            }

            offer.RequirementsCost = Math.Round((offer.RequirementsCost ?? 0) * ratio);
            offer.SummaryCost = Math.Round((offer.SummaryCost ?? 0) * ratio);
            var applied = had * ratio;
            if (Math.Abs(applied - 1) < 0.001)
            {
                PricedAt.TryRemove(offer.Id, out _);
            }
            else
            {
                PricedAt[offer.Id] = applied;
            }

            moved++;
        }

        // Offers that are gone.
        if (PricedAt.Count > 0 && moved == 0 && active.Count == 0)
        {
            PricedAt.Clear();
        }

        if (moved > 0)
        {
            DebugLog.Write(() => $"Market events: {moved} offer(s) moved with the market.");
        }
    }

    private static void Save()
    {
        lock (Gate)
        {
            DataFiles.Write(FileName, _state);
        }
    }

    // Admin, for testing: start an event now (hours; target optional: a calibre, or an item's id for the item events), or
    // end one. Null = done, otherwise why not.
    // ramped: as if it began a while ago, so it's at full strength now (for testing).
    public static string? StartNow(string id, double hours, string? calibre, bool ramped = false)
    {
        if (KindOf(id) is not { } kind)
        {
            return "No such event. Events: " + string.Join(", ", Kinds.Select(entry => entry.Id));
        }

        lock (Gate)
        {
            var target = kind.Pick switch
            {
                Pick.Calibre when Calibres.Any(entry => entry.Calibre == calibre) => calibre,
                not (Pick.None or Pick.Calibre) when calibre is { Length: > 0 } && MongoId.IsValidMongoId(calibre) => calibre,
                _ => PickTarget(kind)
            };
            if (kind.Pick != Pick.None && target is null)
            {
                return "Nothing for this event to pick right now.";
            }

            var running = Begin(kind, Now(), Math.Clamp(hours <= 0 ? 4 : hours, 0.1, 168), target);
            if (ramped)
            {
                // The longest ramp there is, so it's past it whatever the length.
                running.Start -= 3600;
                running.End += 3600;
            }
        }

        Save();
        return null;
    }

    public static string? Stop(string id)
    {
        lock (Gate)
        {
            if (_state.Active.FirstOrDefault(running => running.Id == id) is not { } running)
            {
                return "That event isn't running.";
            }

            // Eases out over the next few minutes, like any ending.
            running.End = Math.Min(running.End, Now() + 60);
        }

        Save();
        return null;
    }

    // For the settings page: what's going on, and what went before.
    // name: an item's name, shortName: its short name, both in the page's language.
    public static System.Text.Json.Nodes.JsonObject Report(Func<MongoId, string> name, Func<MongoId, string> shortName)
    {
        var now = Now();
        var settings = Settings;
        System.Text.Json.Nodes.JsonObject Row(Running running)
        {
            var kind = KindOf(running.Id);
            var row = new System.Text.Json.Nodes.JsonObject
            {
                ["id"] = running.Id, ["name"] = Title(running, shortName), ["text"] = Text(running, shortName, name),
                ["change"] = Math.Round(running.Change * settings.Strength * 100, 1),
                ["now"] = Math.Round(running.Change * settings.Strength * Ramp(running, now) * 100, 1),
                ["target"] = running.Calibre, ["start"] = running.Start, ["end"] = running.End,
                ["offers"] = kind is null ? null : Math.Round((kind.Offers - 1) * 100), ["speed"] = kind is null ? null : Math.Round((kind.Speed - 1) * 100)
            };
            return row;
        }

        List<Running> active, history;
        lock (Gate)
        {
            active = _state.Active.ToList();
            history = _state.History.Where(running => running.End <= now).OrderByDescending(running => running.End).Take(8).ToList();
        }

        var rows = new System.Text.Json.Nodes.JsonArray();
        foreach (var running in active.OrderBy(running => running.End))
        {
            var row = Row(running);
            row["examples"] = new System.Text.Json.Nodes.JsonArray(Examples(running).Select(tpl => (System.Text.Json.Nodes.JsonNode)name(tpl)).ToArray());
            row["hits"] = Hit(running).Count();
            rows.Add(row);
        }

        return new System.Text.Json.Nodes.JsonObject
        {
            ["enabled"] = settings.Enabled, ["now"] = now, ["active"] = rows,
            ["history"] = new System.Text.Json.Nodes.JsonArray(history.Select(running => (System.Text.Json.Nodes.JsonNode)Row(running)).ToArray()),
            ["kinds"] = new System.Text.Json.Nodes.JsonArray(Kinds.Select(kind => (System.Text.Json.Nodes.JsonNode)new System.Text.Json.Nodes.JsonObject
            {
                ["id"] = kind.Id, ["name"] = string.Format(kind.Name, "Ammo"), ["text"] = string.Format(kind.Text, "Some"),
                ["min"] = Math.Round(kind.MinChange * 100), ["max"] = Math.Round(kind.MaxChange * 100), ["off"] = settings.Disabled.Contains(kind.Id)
            }).ToArray())
        };
    }

    // A few of the dearest items it hits, to show what it's about. None for the events that hit everything.
    private static IEnumerable<MongoId> Examples(Running running) =>
        Hit(running).OrderByDescending(entry => entry.Price).Take(KindOf(running.Id)?.Group == "market" ? 0 : 5).Select(entry => entry.Id);

    // Every item on the flea the event hits.
    private static IEnumerable<SPTarkov.Server.Core.Models.Eft.Common.Tables.HandbookItem> Hit(Running running)
    {
        if (KindOf(running.Id) is not { } kind || _templates is null)
        {
            return [];
        }

        return _templates.Handbook.Items
            .Where(entry => _templates.Items.GetValueOrDefault(entry.Id)?.Properties?.CanSellOnRagfair == true && kind.Hits(entry.Id, running.Calibre));
    }
}
