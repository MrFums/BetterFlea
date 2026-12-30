# How the market works

[Back to the guide](README.md)

What happens to the flea over time: how offers are made, how long they last, who buys them, and the sellers behind
them. Settings are on the [Listings](02-settings-reference.md#listings-tab) and [Market](02-settings-reference.md#market-tab)
tabs.

## Where offers come from

There are three kinds of offer on the flea:

| Kind | Who makes it | Notes |
|---|---|---|
| Trader offers | SPT, from each trader's assort | Unchanged by Better Flea |
| Generated offers | SPT's offer generator, with Better Flea's patches | The NPC sellers. Everything on this page is about these |
| Player offers | Real players | Measured against the same normal price; see [Selling](07-selling.md) |

**How many.** SPT makes 7 to 30 offers per item. Better Flea follows the shape of the live flea of December 2026
(which items have more and which fewer), filled out so it never looks empty (`multiplier` 1.5): at least 8 offers of
every item and 20 of every gun, 3 of a very rare item, and far more of common things (a barter item about 60, a medkit
about 90). It's uneven on purpose (`popularitySpread`). Money itself (dollars, euros) almost never
has an offer, like live.

**Made when someone looks.** Making all of those up front would take far more memory. So at startup each item gets 15%
of its offers (at least 3), and the rest are made when a player opens its category or searches for it. Players see the
same flea either way:
- The last 4 lists you opened stay filled; opening another trims the oldest.
- An item nobody has looked at for 2 minutes goes back to its start share.
- At most 15,000 extra offers exist at once. Past that, the items looked at longest ago go back first.
- A search over more than 400 items (a whole top category like Weapon parts) shows what's there without filling every
  item. Open a smaller category to see everything.

This is why Better Flea runs at about the same memory as SPT without it, 390 to 450 MB against vanilla's 457 MB in
our tests.

## How long offers last

Live, an offer is up for 12 hours plus 3 hours for each extra item (or full stack of rounds), up to 5 days, and
that is the rule here too (`hoursPerExtraItem`). So a single item is up for 12 hours and a stack of 10 for 39.

Each offer is found partway through its time, and mostly soon after it went up (`freshness`), so few offers show the
red "under 10 hours". Good deals are fresher still, because they don't last; overpriced ones are older, because nobody
bought them.

## Other players buying

Every 5 minutes, buyers come round the generated offers:

- An offer at the normal price sells within an hour 4% of the time.
- A deal 20% under normal sells 20 times as fast; 20% over, 20 times slower.
- **Deals don't last:** an offer 10% or more under normal is bought by someone else 1 to 6 minutes after it appears. If
  you see one, buy it now.
- **The top of each list keeps moving:** the cheapest few offers of every item sell and are relisted fresh, about every
  2 hours for a typical item, even items nobody has open. Busy items turn over faster (wires about every hour), rare
  ones hardly ever (a LEDX).
- A sold offer is replaced by a newly listed one a while later.

## Sold before you

Buying a gun or a barter item from another seller fails 5% of the time: the game's own "offer is already sold"
message, and the offer is gone. Never on trader offers.

## Barter offers

About 1 offer in 200 wants items instead of money: one or two kinds of barter item people actually carry (common or
rare, no quest items), worth 85 to 97% of the offer's normal price. Offers under 20,000 roubles always want money.

**Dogtag barters.** A quarter of barter offers worth 25,000 roubles or more (`dogtagChance`, `dogtagMinRoubles`) want
PMC dogtags instead, as on live: a few dogtags of a level or higher, either side or one. Mostly level 15 and up (about
three in four), sometimes 1, 5 or 10. A dogtag is valued at about 8,000 roubles plus 1,600 a level (15% more for one
side only), and the count makes up the offer's value. They sort and count as offers at their normal price, never as
deals.

Only Better Flea's chance counts. SPT's own flea barter chance (`ragfair.json`, or another mod that sets it) is set to 0
at startup, with a note in the server log when it wasn't 0.

**Found in raid barters** (off by default): barter offers only take found in raid items as payment, and buying with
anything else fails with a notification naming the item. A second switch does the same for trader barters, on the flea
and on the trader's own screen.

## Packs

3% of offers of the item types SPT allows in packs are packs: 2 to 10 of an item you must buy together.
- 60% are scams, priced 2 to 25% over buying the items one by one, so they sit mid-list looking like any other offer.
  Divide the price by the count.
- The rest are a fair bundle a little under the single offers, near the top.
- 2% are silly big (50 to 80: 60 golden eggs someone buys without reading the count).

## Sellers

**Ratings.** Generated sellers have flea ratings from 2 to 350 (SPT's own go -2 to 20), set from the live PvE flea:
- Everyday players run up to 75, most in double digits.
- Regulars run 20 to 350, the high end rarer. A fifth of single-item sellers are regulars.
- Someone selling several of one item is usually a flipper: half are regulars, more for bigger stacks (90% at most). Many stacks go up under the name of a seller rated 100 or more, big stacks mostly under one rated 500 or more.
- 15% of single-item sellers are new to the flea, at -0.4 to 1.
- Now and then a seller is far above 350, up to 10,000: nearly always someone selling in bulk.
- Unheard players run about a quarter higher, EoD a tenth higher, plain accounts lower (live medians 42, 51 and 25).

**Badges.** 25% of sellers show an Edge of Darkness badge and 20% an Unheard badge, like live. 1 in 1000 has a special
one (Developer, Sherpa or Emissary). Never a trader's or system badge.

**The same seller everywhere.** Each seller name keeps the same rating and badge on every offer.

**Your own guns.** A gun you die with can be listed 5 to 30 minutes after the raid under your killer's name, 35% of
the time. Saved builds turn up very rarely. See [Guns](04-guns-and-attachments.md#how-a-gun-offer-is-built).

## Regular sellers

Some sellers stay around (`regularSellers`, on). There are 30 regulars, made the first time from the flea's own seller
names and kept in `data/regular-sellers.json`:

- **Ratings and badges:** high ratings, mostly 120 to 500 and now and then up to 2,000. Nearly half have an Edge of
  Darkness badge and nearly a third an Unheard one. Each keeps the same name, rating, badge and seller id on every offer, for
  good.
- **What they deal in:** one or two kinds of item each, such as barter goods, ammo, keys, meds, weapon parts, gear, guns
  or food. 8% of the offers of what they deal in are theirs, so a regular often has several offers up at once.
- **How they price:** about a third are always a little cheap (3 to 8% under), most are fair, and a fifth always ask a
  bit more (6 to 18% over). Never so cheap that it counts as a deal that other buyers snap up.

## Market events

Now and then part of the market moves for a few hours (`marketEvents`, off; the Chaos style turns it on). There are 26 events. About one event starts every ten hours
(`chancePerHour` 0.1), at most 2 at once, each lasting 3 to 10 hours. The same event doesn't come back within 12 hours.

| Event | What it hits | Price | Offers | Your listings |
|---|---|---|---|---|
| Bitcoin crash | Graphics cards | -25 to -40% | +60% | sell 30% slower |
| Mining craze | Graphics cards | +25 to +45% | -40% | sell 60% faster |
| Medical shortage | Medkits, bandages and splints, painkillers | +20 to +35% | -40% | sell 50% faster |
| Stim stash dumped | Stims | -20 to -30% | +50% | sell 30% slower |
| Ammo shortage | One calibre's rounds and boxes | +25 to +50% | -50% | sell 60% faster |
| Fuel crisis | Fuel | +30 to +50% | -40% | sell 50% faster |
| Key hype | Marked keys and keycards | +15 to +30% | -30% | sell 40% faster |
| Hideout rush | Barter items hideout stages need | +15 to +30% | -30% | sell 40% faster |
| Valuables dumped | Jewellery and valuables | -15 to -25% | +50% | sell 30% slower |
| Electronics glut | Electronics | -12 to -20% | +40% | sell 25% slower |
| Gunsmith weekend | Guns and weapon parts | -10 to -18% | +30% | as usual |
| Armour panic | Class 5 and 6 armour, rigs, helmets and plates | +15 to +30% | -30% | sell 40% faster |
| Food and water shortage | Food and drink | +20 to +35% | -40% | sell 40% faster |
| Flea sale | Everything | -8 to -12% | +20% | sell 20% faster |
| Inflation | Everything | +6 to +10% | as usual | as usual |
| Wipe rumours | Everything | -10 to -15% | +40% | sell 20% slower |
| Ammo glut | One calibre's rounds and boxes | -15 to -30% | +50% | sell 30% slower |
| Streamer gun hype | One gun (worth 20,000+) | +20 to +40% | -30% | sell 50% faster |
| Gun nerfed | One gun | -15 to -30% | +40% | sell 30% slower |
| Armour video | One body armour or armoured rig, class 4+ | +20 to +45% | -40% | sell 50% faster |
| Helmet tier list | One helmet, class 3+ | +20 to +40% | -40% | sell 50% faster |
| Key loot video | One key worth 60,000+ | +25 to +60% | -40% | sell 50% faster |
| Quest rush | One barter item a quest takes (not found-in-raid only) | +25 to +50% | -40% | sell 60% faster |
| Suppressor meta | Suppressors | +15 to +30% | -30% | sell 40% faster |
| Night raids | Night vision and thermals | +20 to +35% | -30% | sell 40% faster |
| Grenade surplus | Grenades | -15 to -25% | +50% | sell 25% slower |

The events about one item pick it when they start (a random gun, armour, helmet, key or quest item
that can be sold on the flea), and the card on the Home and Stocks tabs names it. Opposites never run at once: a gun's
hype and a nerf, an ammo shortage and a glut, two whole-market events, a Bitcoin crash and
a mining craze.

- **Gradual:** prices ease in over the first part of an event (15% of it, 20 minutes to an hour) and out over the last.
- **Offers already up move with it.** When prices jump, yesterday's cheap stock isn't left as free money; when they fall,
  old prices don't sit over everyone else's. Only other sellers' money offers move. Players' own offers never change.
- **Never past a trader's price:** a rise stops at what a trader sells the item for (any trader, money offers), so a
  shortage never makes buying from the trader and listing on the flea pay. Items no trader sells rise in full; falls
  aren't held back. What players need (Wipe Cycle) keeps to the same cap.
- **Your listings:** the normal price your listing is measured against moves with the event too, so you can sell into a
  spike. A shortage brings buyers sooner; a glut keeps them away.
- **Where to see it:** the Home and Stocks tabs show what's on, by how much, when it ends and a few of the items it hits.
  The Stocks tab also lists the last few events. The server log notes each start and end.
- `strength` scales the price swings (0.5 = half, 2 = double). Switch single events off on the Market tab.
- Events are saved in `data/market-events.json`, so a restart carries on where it was.

## Prices over time

Each item's price drifts up to 20% either way, a few percent at a time, about every 45 minutes. Buying up an item's
offers raises its next ones (2% per offer, 30% at most), and a player selling a lot of one item now and then lowers it a
little; half of either wears off in an hour. Only new offers get the new price. See
[How prices work](03-how-prices-work.md#what-better-flea-does-instead).
