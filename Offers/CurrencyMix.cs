using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Ragfair;
using BetterFlea.Flea;

namespace BetterFlea.Offers;

// SPT picks dollars and euros at one rate for everything. Live, gun parts are priced in them far more often (7%) and
// keys hardly ever (under 1%), so each kind of item moves to its live share; the overall mix (offerCurrency) stays.
internal static class CurrencyMix
{
    private static readonly Dictionary<string, double> ForeignShare = new()
    {
        ["weaponParts"] = 0.071, ["weapons"] = 0.037, ["ammo"] = 0.031, ["medical"] = 0.02,
        ["gear"] = 0.018, ["other"] = 0.011, ["keys"] = 0.007
    };

    private static ItemHelper? _itemHelper;
    private static Func<OfferCurrencyConfig>? _weights;

    public static void Bind(ItemHelper itemHelper, Func<OfferCurrencyConfig> weights)
    {
        _itemHelper = itemHelper;
        _weights = weights;
    }

    public static void Apply(CreateFleaOfferDetails details)
    {
        if (_itemHelper is not { } itemHelper || _weights?.Invoke() is not { } weights)
        {
            return;
        }

        var roubles = Math.Max(0, weights.Roubles);
        var dollars = Math.Max(0, weights.Dollars);
        var euros = Math.Max(0, weights.Euros);
        var total = roubles + dollars + euros;
        if (total <= 0 || dollars + euros <= 0)
        {
            return;
        }

        // Scaled so the overall mix stays what offerCurrency asks (its default is the live 3.2 %).
        var sptForeignShare = (dollars + euros) / total;
        var scale = sptForeignShare / 0.032;
        var euroShare = euros / (dollars + euros);
        if (details.Creator != OfferCreator.FakePlayer || details.BarterScheme is not [{ Count: { } count } barter]
            || !itemHelper.IsOfBaseclass(barter.Template, BaseClasses.MONEY) || details.Items is not [{ } root, ..]
            || itemHelper.GetItem(root.Template).Value is not { } item || sptForeignShare is <= 0 or >= 1
            || FleaCategories.Find(item, itemHelper)?.Name is not { } category
            || !ForeignShare.TryGetValue(category.Split('.')[0], out var liveShare))
        {
            return;
        }

        var wanted = Math.Min(0.95, liveShare * scale);
        var foreign = barter.Template == Money.DOLLARS || barter.Template == Money.EUROS;
        MongoId? to = null;
        if (!foreign && barter.Template == Money.ROUBLES && wanted > sptForeignShare
            && Random.Shared.NextDouble() < (wanted - sptForeignShare) / (1 - sptForeignShare))
        {
            to = Random.Shared.NextDouble() < euroShare ? Money.EUROS : Money.DOLLARS;
        }
        else if (foreign && wanted < sptForeignShare && Random.Shared.NextDouble() < 1 - wanted / sptForeignShare)
        {
            to = Money.ROUBLES;
        }

        if (to is not { } currency)
        {
            return;
        }

        var from = BuildQuality.HandbookPrice(barter.Template);
        var rate = BuildQuality.HandbookPrice(currency);
        if (from <= 0 || rate <= 0)
        {
            return;
        }

        barter.Template = currency;
        barter.Count = Math.Max(1, Math.Round(count * from / rate));
    }
}
