using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Ragfair;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Ragfair;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Offers;

// Sellers who stay around: a few dozen regulars with high flea ratings, each dealing in one or two kinds of item
// (keys, ammo, meds...) and pricing them their own way (one is always a little cheap, another always asks a bit
// more). They keep their name, rating and badge for good (data/regular-sellers.json), so a player starts to notice
// "that guy with the cheap keys". Names are taken from SPT's own seller names the first time.
internal static class RegularSellers
{
    private const string FileName = "regular-sellers.json";

    public sealed class Regular
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("rating")] public double Rating { get; set; }
        [JsonPropertyName("badge")] public string Badge { get; set; } = "";
        [JsonPropertyName("deals")] public List<string> Deals { get; set; } = new();
        // cheap, fair or dear.
        [JsonPropertyName("style")] public string Style { get; set; } = "fair";
    }

    // What regulars deal in, by the Bans tab's categories (a whole group, or one category), and how often.
    private static readonly (string Deals, double Weight)[] Trades =
    [
        ("other.barterItems", 0.2), ("ammo", 0.15), ("keys", 0.12), ("medical", 0.12), ("weaponParts", 0.12),
        ("gear", 0.12), ("weapons", 0.1), ("other.foodAndDrink", 0.07)
    ];

    private static ConfigManager? _config;
    private static ItemHelper? _itemHelper;
    private static TemplateTable? _templates;
    private static List<Regular> _regulars = new();
    private static readonly object Gate = new();
    private static bool _dirty;

    [ThreadStatic] private static Regular? _pending;

    private static RegularSellersConfig Settings => _config?.Mod.GeneratedOffers.RegularSellers ?? new RegularSellersConfig();

    public static void Bind(ConfigManager configManager, ItemHelper itemHelper, TemplateTable templates)
    {
        _config = configManager;
        _itemHelper = itemHelper;
        _templates = templates;
        _regulars = DataFiles.Read<List<Regular>>(FileName) ?? new();
    }

    public static IReadOnlyList<Regular> All
    {
        get
        {
            lock (Gate)
            {
                return _regulars.ToList();
            }
        }
    }

    // A new offer is being priced: no regular yet.
    public static void Reset() => _pending = null;

    private static string? Trade(MongoId tpl)
    {
        if (_templates?.Items.GetValueOrDefault(tpl) is not { } item || _itemHelper is null)
        {
            return null;
        }

        return BetterFlea.Flea.FleaCategories.Find(item, _itemHelper)?.Name;
    }

    private static bool DealsIn(Regular regular, string category) =>
        regular.Deals.Any(deal => category == deal || category.StartsWith(deal + ".", StringComparison.Ordinal));

    // Now and then one of the regulars who deal in this item lists it, at their own kind of price. Instead of the
    // usual seller pricing (quick sells, overpricing). True = priced here.
    public static bool PriceAs(CreateFleaOfferDetails details)
    {
        _pending = null;
        var settings = Settings;
        if (!settings.Enabled || settings.Chance <= 0 || details.Creator != OfferCreator.FakePlayer || details.SellInOnePiece
            || details.Items is not { Count: > 0 } items || details.BarterScheme is not { Count: > 0 } scheme
            || scheme.Any(barter => !barter.Count.HasValue || !_itemHelper!.IsOfBaseclass(barter.Template, BaseClasses.MONEY))
            || Random.Shared.NextDouble() >= settings.Chance || Trade(items[0].Template) is not { } category)
        {
            return false;
        }

        List<Regular> dealers;
        lock (Gate)
        {
            dealers = _regulars.Where(regular => DealsIn(regular, category)).ToList();
        }

        if (dealers.Count == 0)
        {
            return false;
        }

        var regular = dealers[Random.Shared.Next(dealers.Count)];
        double Between(double low, double high) => low + Random.Shared.NextDouble() * (high - low);

        // Never a real deal (other buyers would take it within minutes): the cheap ones stay over 0.9 of normal.
        var factor = regular.Style switch
        {
            "cheap" => Between(0.92, 0.97),
            "dear" => Between(1.06, 1.18),
            _ => Between(0.98, 1.03)
        };

        // Never under what a trader pays for it, like every other offer.
        var price = scheme.Sum(barter => barter.Count!.Value);
        var floor = BetterFlea.Prices.PriceGate.FloorForItems(items, scheme[0].Template);
        if (price > 0 && floor > 0)
        {
            factor = Math.Max(factor, floor / price);
        }

        foreach (var barter in scheme)
        {
            barter.Count = Math.Max(1, Math.Round(barter.Count!.Value * factor));
        }

        _pending = regular;
        return true;
    }

    // After the offer is made: a regular's name, id, rating and badge. False = not a regular's offer.
    public static bool Dress(RagfairOffer offer)
    {
        var regular = _pending;
        _pending = null;
        if (offer.User is not { } user)
        {
            return false;
        }

        if (regular is null)
        {
            Recruit(user.Nickname);
            // SPT gave it a regular's name: it's theirs, so the same name never shows two ratings.
            lock (Gate)
            {
                regular = _regulars.FirstOrDefault(entry => entry.Name == user.Nickname);
            }

            if (regular is null)
            {
                return false;
            }
        }

        user.Nickname = regular.Name;
        if (MongoId.IsValidMongoId(regular.Id))
        {
            user.Id = new MongoId(regular.Id);
        }

        user.Rating = regular.Rating;
        user.IsRatingGrowing = true;
        var badge = regular.Badge switch
        {
            "eod" => MemberCategory.UniqueId,
            "unheard" => MemberCategory.Unheard,
            _ => MemberCategory.Default
        };
        if (badge != MemberCategory.Default)
        {
            user.MemberType = badge;
            user.SelectedMemberCategory = badge;
        }

        return true;
    }

    // The first time (and whenever the pool is short of the setting), regulars are made from the names SPT gives its
    // sellers.
    private static void Recruit(string? nickname)
    {
        var settings = Settings;
        if (!settings.Enabled || string.IsNullOrWhiteSpace(nickname))
        {
            return;
        }

        lock (Gate)
        {
            if (_regulars.Count >= settings.Count || _regulars.Any(regular => regular.Name == nickname))
            {
                return;
            }

            var roll = Random.Shared;
            // Mostly 120 to 500, now and then far more: they've sold on the flea for years. Live, only 4% of offers come
            // from sellers above 500.
            var rating = Math.Round(Math.Exp(Math.Log(120) + Math.Pow(roll.NextDouble(), 2) * (Math.Log(2000) - Math.Log(120))), 2);
            var badgeRoll = roll.NextDouble();
            var deals = new List<string> { PickTrade(roll) };
            if (roll.NextDouble() < 0.35)
            {
                var second = PickTrade(roll);
                if (!deals.Contains(second))
                {
                    deals.Add(second);
                }
            }

            var styleRoll = roll.NextDouble();
            _regulars.Add(new Regular
            {
                Name = nickname!,
                Id = new MongoId().ToString(),
                Rating = rating,
                Badge = badgeRoll < 0.45 ? "eod" : badgeRoll < 0.75 ? "unheard" : "",
                Deals = deals,
                Style = styleRoll < 0.35 ? "cheap" : styleRoll < 0.8 ? "fair" : "dear"
            });
            _dirty = true;
            if (_regulars.Count >= settings.Count)
            {
                Save();
            }
        }
    }

    private static string PickTrade(Random roll)
    {
        var pick = roll.NextDouble() * Trades.Sum(entry => entry.Weight);
        foreach (var (deals, weight) in Trades)
        {
            pick -= weight;
            if (pick < 0)
            {
                return deals;
            }
        }

        return Trades[^1].Deals;
    }

    public static void Save()
    {
        lock (Gate)
        {
            if (!_dirty)
            {
                return;
            }

            DataFiles.Write(FileName, _regulars);
            _dirty = false;
        }
    }
}
