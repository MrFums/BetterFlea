using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Generators.Ragfair;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace BetterFlea.Offers;

// A trader price in a currency whose flea weight is 0 is rewritten into the enabled currency with the
// highest weight. Prices already in an enabled currency stay. Item-for-item barters and sales of money stay.
[Injectable(InjectionType.Singleton)]
public class TraderCurrencyMix(
    ConfigManager configManager,
    TradersTable tradersTable,
    HandbookHelper handbookHelper,
    RagfairConfig ragfairConfig,
    RagfairOfferGenerator ragfairOfferGenerator)
{
    private readonly Dictionary<(MongoId Trader, MongoId Assort), List<MoneySnap>> _money = new();
    private readonly Dictionary<MongoId, CurrencyType?> _payout = new();

    // Set once the flea has been built, so a later save can rebuild trader offers. The first apply runs
    // before that build and only rewrites the assort the build will copy.
    public static bool OffersReady { get; set; }

    private readonly record struct MoneySnap(int Option, int Index, MongoId Template, double Count);

    public void Apply()
    {
        var weights = configManager.Mod.GeneratedOffers.OfferCurrency;
        var dollars = Math.Max(0, weights.Dollars);
        var euros = Math.Max(0, weights.Euros);
        var gp = Math.Max(0, weights.Gp);
        var roubles = Math.Max(0, weights.Roubles);
        if (dollars + euros + gp + roubles <= 0)
        {
            dollars = 100;
        }

        // Tie-break is dollars, euros, GP, then roubles.
        (double Weight, MongoId Tpl, CurrencyType Type)[] channels =
        [
            (dollars, Money.DOLLARS, CurrencyType.USD),
            (euros, Money.EUROS, CurrencyType.EUR),
            (gp, Money.GP, CurrencyType.GP),
            (roubles, Money.ROUBLES, CurrencyType.RUB)
        ];
        var enabled = channels.Where(channel => channel.Weight > 0).ToList();
        if (enabled.Count == 0)
        {
            return;
        }

        // Highest weight. The list is already dollars, euros, GP, roubles, and OrderBy is stable, so a tie uses that order.
        var fallback = enabled.OrderByDescending(channel => channel.Weight).First();
        var touched = new List<MongoId>();
        foreach (var (traderId, trader) in tradersTable)
        {
            if (trader.Assort?.BarterScheme is not { } scheme)
            {
                continue;
            }

            var sold = trader.Assort.Items?
                .GroupBy(item => item.Id)
                .ToDictionary(group => group.Key, group => group.First().Template);
            var changed = false;
            foreach (var (assortId, options) in scheme)
            {
                if (sold is not null && sold.TryGetValue(assortId, out var template) && IsMoney(template))
                {
                    continue;
                }

                Remember(traderId, assortId, options);
                if (!_money.TryGetValue((traderId, assortId), out var snaps))
                {
                    continue;
                }

                Restore(options, snaps);
                foreach (var snap in snaps)
                {
                    if (WeightOf(snap.Template, channels) > 0)
                    {
                        continue;
                    }

                    if (snap.Option < 0 || snap.Option >= options.Count)
                    {
                        continue;
                    }

                    var requirements = options[snap.Option];
                    if (snap.Index < 0 || snap.Index >= requirements.Count)
                    {
                        continue;
                    }

                    var req = requirements[snap.Index];
                    var roubleValue = handbookHelper.InRoubles(snap.Count, snap.Template);
                    req.Template = fallback.Tpl;
                    req.Count = Math.Max(1, Math.Round(handbookHelper.FromRoubles(roubleValue, fallback.Tpl)));
                    changed = true;
                }
            }

            if (trader.Base is not null)
            {
                if (!_payout.ContainsKey(traderId))
                {
                    _payout[traderId] = trader.Base.Currency;
                }

                var payout = _payout[traderId];
                trader.Base.Currency = payout;
                if (payout is { } current && WeightOf(TemplateOf(current), channels) <= 0)
                {
                    trader.Base.Currency = fallback.Type;
                    changed = true;
                }
            }

            if (changed)
            {
                touched.Add(traderId);
            }
        }

        if (!OffersReady)
        {
            return;
        }

        var listed = ragfairConfig.Traders;
        foreach (var traderId in touched)
        {
            if (listed?.TryGetValue(traderId, out var on) == true && on && traderId != Traders.FENCE)
            {
                ragfairOfferGenerator.GenerateFleaOffersForTrader(traderId);
            }
        }
    }

    private static bool IsMoney(MongoId tpl) =>
        tpl == Money.ROUBLES || tpl == Money.DOLLARS || tpl == Money.EUROS || tpl == Money.GP;

    private static double WeightOf(MongoId tpl, (double Weight, MongoId Tpl, CurrencyType Type)[] channels)
    {
        foreach (var channel in channels)
        {
            if (channel.Tpl == tpl)
            {
                return channel.Weight;
            }
        }

        return 1;
    }

    private static MongoId TemplateOf(CurrencyType currency) => currency switch
    {
        CurrencyType.USD => Money.DOLLARS,
        CurrencyType.EUR => Money.EUROS,
        CurrencyType.GP => Money.GP,
        _ => Money.ROUBLES
    };

    private void Remember(MongoId traderId, MongoId assortId, List<List<BarterScheme>> options)
    {
        if (_money.ContainsKey((traderId, assortId)))
        {
            return;
        }

        var snaps = new List<MoneySnap>();
        for (var option = 0; option < options.Count; option++)
        {
            var requirements = options[option];
            for (var index = 0; index < requirements.Count; index++)
            {
                var req = requirements[index];
                if (IsMoney(req.Template) && req.Count is > 0)
                {
                    snaps.Add(new MoneySnap(option, index, req.Template, req.Count.Value));
                }
            }
        }

        _money[(traderId, assortId)] = snaps;
    }

    private static void Restore(List<List<BarterScheme>> options, List<MoneySnap> snaps)
    {
        foreach (var snap in snaps)
        {
            if (snap.Option < 0 || snap.Option >= options.Count)
            {
                continue;
            }

            var requirements = options[snap.Option];
            if (snap.Index < 0 || snap.Index >= requirements.Count)
            {
                continue;
            }

            var req = requirements[snap.Index];
            req.Template = snap.Template;
            req.Count = snap.Count;
        }
    }
}
