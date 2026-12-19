# The live flea, measured (PvE, 2026-12-12)

From the two captures in `LIVE-CAPTURE-FORMAT.md`: 47,053 player offers, 28,280 sellers. One evening, PvE only.
"Ours" = the defaults before the tuning of 2026-12-12. Live is a guide to nudge these toward, not a target to copy (user, 2026-12-15): consumable condition is back on the "Ours" rules.

## Where ours differs

| | Live | Ours | Setting |
|---|---|---|---|
| Time listed | 12 h + 3 h per extra item, up to 120 h | 24 h (70%) or 12 h (30%); stacks random | `offerExpiry` |
| Offers per item (median) | parts 5-8, ammo 7-8, gear 4-18, guns 12-29, keys 19, barter 30-55, stims 46 | at least 30, guns 60 | `listings` |
| Empty fuel tanks | 85% of fuel offers; part-full 4%, full 11% | 6% empty, 50% part used | `fuel` |
| Fuel price, empty / full (median) | 80,000 / 340,000 | some empties priced as full | `fuel` |
| Marked keys used | 28% | 88% | `markedKeys` |
| Medkits used | 20% | 15% | `meds` |
| Food and drink used | 6% | 8% | `foodAndDrink` |
| Repair kits used | 5% | 55% | `repairKits` |
| Other keys used | 9%, mostly one use down | 12% | `keys` |
| Packs | 0.18% | 3% | `packs` |
| Player barters | 0 | 0.5% | `barterOffers` |
| Currency | RUB 96.8%, USD 2.3%, EUR 0.8% | 98 / 1 / 1 | `offerCurrency` |
| Badges | Unheard 32%, EOD 22% | 20% / 25% | `sellerBadges` |
| Loose rounds per offer | median 117; 38% are 60 or fewer, 23% are 600 or more, top 1% over 11,000 | median 160, 3% dumps of 600-2,000 | `ammoDumps` |
| Guns with a lowered max | 45% | by rarity | `guns` |
| Guns with a repair bonus | 6% | 3% of guns with a lowered max | `guns` |
| Factory guns | 41% of guns | see tiers | `weapons.jsonc` |
| Front/back plates, body armour | both 30%, front 9%, back 2%, none 59% | 45 / 9 / 6 / 40 | `plates` |
| Front/back plates, rigs | both 17%, none 81% | same as body armour | `plates` |
| Body armour badly worn (under 40%) | 26%; mint 30% | about 10-15% | `armor` |

- The old marked-key figure came from screenshots sorted by price. Used keys are the cheapest, so they filled the top rows.
- Ammo: the October screenshots and the hand-over's "5 to 50" are part of the truth. Live has many small offers and far
  more huge ones than ours.
- All rounds listed by players are ones the game allows. The game's files: 220 rounds, 165 allowed, 55 banned.

## Selling

- 18,492 offers are in both runs. No price changed, so prices move by new offers replacing old ones.
- Share gone about 1.2 hours later, by price within the item: cheapest tenth 74%, then 50%, 39%, 27%, 17%, 15%, 11%, 8%,
  7%, 8%. "Gone" means sold, pulled or missed by the second run; the 7-8% at the dear end is roughly the error.
- Ours: cheapest few 50% an hour, normal price 4% an hour.
- 35% of offers listed with 2 to 36 items are partly sold (worked out from the time-listed rule).

## Prices

- Normal spread around an item's median: 10% of offers under 0.70, half between 0.88 and 1.15, 10% over 1.55.
- Our index against live PvE: the median offer is 1.47 times the index, and the cheapest tenth starts at 1.10 times.
  Ammo is furthest out, medical closest.
- Against the index file's old PvE column, the cheapest quarter starts at 0.98 times. So most of the gap is PvE being
  dearer than PvP, not only an old index. No live PvP capture exists to set PvP prices.
- 54% of prices end in 000, 11% in 999, 4% in 888; 333, 555, 666 and 777 are about 2% each.

## Sellers

- Rating: median 28, a quarter over 82, 5% over 326, 1% over 845, highest 16,210. 1.6% are negative; 97% are rising.
- Sellers of 10 or more: median 95.
- 63% have one offer up, 21% two, 9% three.

## Guns (3,319 with parts, filters off)

- 59% differ from the factory gun, usually 8 parts added and 6 removed at the top quarter. 1,681 different builds.
- Of the changed guns: scope 53%, light or laser 51%, foregrip 46%, suppressor 27%, magazine 65%, stock 82%.
- 38% carry ammo.
- Changed guns cost 1.1 times the factory gun at the median, over 5.8 times for the top tenth.

## Fence

84 stocks, about 150 entries each: guns 32%, gear 26%, gun parts 16%, ammo 9%, medical 7%, barter 4%.
