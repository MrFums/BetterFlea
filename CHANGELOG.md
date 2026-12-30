# Changelog

From 3.1.0 on, SPT 4.1 and 5.0 get the same version number, each with its own zip. Before that, 3.x was for SPT 5.0 and 2.x for SPT 4.1.

## 3.1.0

**Both versions**

New:
- **Full condition** (Condition tab, `fullCondition`, off by default): guns, armour, plates, helmets, keys, meds, food, fuel and repair kits on the flea are all at full condition. Builds and missing parts stay random. Guns you lost, and what players and traders list, keep their wear (issue #13).
- **Use every live price** (Economy tab, Live prices, `livePrices.useEveryPrice`, off by default): live prices are used as they are, even with only one or two listed. Off, Better Flea's own price is used for those, as the odd ones can be millions out. Items a trader sells still stay near the trader's price, turn off **No profit from reselling trader items** on the Prices tab if you don't want that (issue #12).

Fixed:
- With **Found in raid only** on, found in raid ammo packs, loaded magazines and guns with a round in the chamber were refused. SPT never marks the rounds themselves, so they aren't checked anymore when they're inside something.
- **Trader sell price floor** counted what Ref sells for GP coins as a cash price, so some items cost many times too much with it on (the green TacTec, some graphics cards). Only roubles, dollars and euros count now. Armour no trader sells isn't raised by inserts it shares with armour they do sell.
- Guns and parts Ref only sells for GP coins (the MP7A2, ASh-12, MP9-N) no longer count as cheap to buy from a trader, so they aren't listed as flipped trader guns.
- The rounds from inside blue, special yellow and New Year signal flares were on the flea for about 100-250 roubles. They're no use on their own, so they're off it now.
- The settings page's update check mixed up the two SPT versions: on 5.0 it could say "Up to date" when there was a newer one, and on 4.1 it offered the 5.0 build.

**5.0 only**

- **Unlock level by category** (Bans tab, `unlockLevels`): set the level each kind of item opens at on the flea. It starts on the game's own levels. Items with their own level, like graphics cards, can be changed too.

**4.1 only**

This is everything 3.0 brought to SPT 5.0, now on 4.1. The long version of most of these is under 3.0.0 below. Settings you changed yourself are kept, ones still at an old default move to the new one.

New:
- **Tuned to the live flea of December 2026**, measured from 47,000 live PvE offers. Offers are still made up fresh each time.
  - **Offer counts** follow live but fuller: at least 8 of every item and 20 of every gun, 3 for a very rare one (it was 30 of everything and 60 for guns). Common things have far more.
  - **Amounts:** loose rounds from a handful to thousands, and more stacks of meds, stims, grenades, food, barter goods, plates and common gun parts.
  - **Asking prices** hardly go under normal, cheap quick sells stay rare, and a few people ask for silly money.
  - **Guns:** close to half are the plain factory gun and the rest carry more parts, leaning to the ones live players fit. Which guns are listed the most follows live.
  - **Condition:** about a quarter of body armour is wrecked while rigs hardly ever are, and about 45% of guns have a lowered max durability.
  - **Prices** move slowly but further, up to 30%.
  - Offers stay up for 12 hours, and 3 more for each extra item.
  - No packs or player barters by default, as live has next to none. Both can be turned back on.
- **Listing fee multiplier** (Selling tab, Flea access, `fleaAccess.listingFeeMultiplier`): makes the game's flea listing fee bigger or smaller. 1 leaves it alone. Players see the new fee after logging in again.
- **Catalogue** (Lookup tab): every item by the flea's own categories, with its price now, the cheapest offer and how many are up.
- **Event prices** (Economy tab, `eventPrices`, experimental, off by default): prices follow SPT's Christmas, Halloween and Scourge events while they run.
- **Shorter address for the settings page:** `https://<server>:6969/flea` opens it too.

Changes:
- New price index: the old one, changed only where the live PvE flea of December 2026 clearly disagrees with it (229 of about 4,400 items).
- **No profit from reselling trader items** (Prices tab, `traderFlip`, on): with **Found in raid only** off, an item a trader sells for money has a flea price near the trader's. It covers about 790 items here, as 4.1's traders sell many things for money that 5.0's only barter.
- **No sure profit on trader items** (`traderResale`, off by default): something bought from a trader sells slowly at the full flea price.
- Used items are valued as on live: an empty fuel can about a quarter of a full one, meds by what's left, food and drink nearly full price, keys with one use left 25% (marked 40%, keycards 20%).
- Normal keys are used more often and further down: 30% are used (15% of common keys, 60% of very rare ones).
- Keys that open nothing cost their usual price (`unusableKeys.pricePercent` 100), as live sellers ask it.
- At least 20 of each piece of gear (armour, rigs, backpacks, helmets and so on), 3 for a very rare one.
- Seller badges: Edge of Darkness 15%, Unheard 30% (were 25% and 20%).

Fixed:
- **Live prices: a thin or odd one no longer sets the price** (issue #10). tarkov.dev's average can be one silly listing, and SPT then cut it down to a price that made no sense: the T-7 thermal sold for 2.86M with a live price of 32M. A live price from fewer than 5 offers, or more than 4x off Better Flea's own price, is replaced by Better Flea's own, and live prices that pass aren't cut by SPT anymore.
- "Operational only" now hides fuel and meds that are as good as empty (under 1% left), as on live. Usable fuel was pages down the list.
- Item lookup said "the real flea doesn't sell it" for items it does sell, when live prices had never been downloaded.
- A factory gun was rarely listed twice within half an hour, as if it were a copied build.
- An item's list could be one offer short, because an offer that had ended still held its place.

## 3.0.1

For SPT 5.0.

**Fixed**
- **Some default settings were wrong in 3.0.0**, on new installs and after updating from 2.x, and the flea style showed as "Custom". Guns could be up to 30% under normal, cheap offers stayed up for 10 to 90 minutes instead of 1 to 6, and after updating from 2.x there were fewer gear offers and more heavily modded guns than intended. They're put right on the next server start. Settings you changed yourself are kept, unless one is exactly the wrong value 3.0.0 set.
- Item lookup said "the real flea doesn't sell it" for items it does sell, when live prices had never been downloaded.

## 3.0.0

For SPT 5.0. Better Flea 2.x stays the version for SPT 4.1.

**New**
- **Tuned to the live flea of December 2026.** The default settings now make a flea shaped like a real one: 47,000 live PvE offers were measured, and the generator aims for the same patterns. Offers are still made up fresh each time. Everything is a setting, and settings you changed yourself are kept.
  - **Offer counts** by kind of item, shaped like live but fuller (`multiplier` 1.5): at least 8 of every item and 20 of every gun, 3 for a very rare item (it was at least 30 of everything, 60 for guns). Common things have far more: a barter item about 60, a medkit about 90. `popularitySpread` (new): some items have piles of offers and others one or two.
  - **Each item as on live** (`itemPatterns`, new, on): each item follows its own live pattern, not just its kind's: how many offers it has (water and sugar have piles, a rare scope a couple) and how often several go up in one offer, full or used. Items the capture didn't see use the settings. A used item with a big pool (an AFAK, Salewa, Grizzly, a repair kit, a part-full fuel can, a key with many uses) is always one per offer; only small pools (2/3 CALOKs, 1/3 splints) and empty fuel cans go up several at a time. An item live had no offers of at all (most of them gun parts) has the minimum here, so the flea doesn't look empty (set `minimumOffers` to 1 for live's gaps: most of those items then have none, a different few each restart).
  - **Amounts:** loose rounds from a handful to thousands (`ammoRounds`, new), big piles of small things (`hoards`, new), more stacks of meds, stims, grenades, food and barter goods, loose armour plates, special equipment and common gun parts often listed several at a time, and a chance of just one for each kind (`single`, new).
  - **Asking prices** spread as on live, but never cheap enough to buy and relist for a profit: offers hardly go under normal (spread -4% to +35%) and a cheap quick sell (10-25% under) stays rare. More ask far too much, joke prices of 4 to 18 times normal, and mostly easy numbers (45,000, 44,999, the lucky 44,888). Guns have the widest spread (`overpriceGunMaxPercent`, new).
  - **Condition:** about a quarter of body armour is wrecked while rigs hardly ever are (`rigPlates` and `rigDamage`, new).
  - **Guns:** close to half are the plain factory gun; the rest carry more parts. Which guns are listed follows live (the M4A1 is the most listed, about 8% of gun offers), steady from one restart to the next. Builds lean to the parts live players fit (Surefire X400 and M600 lights, Magpul M-LOK rails, KAC folding sights, Stark grips, low-profile gas blocks), still picked at random, and modded guns carry more rails, grips, lights and aftermarket mags. About 4 in 10 magazines in a gun are loaded, a third of those full, mostly with mid-grade rounds, and a quarter of guns have a round in the chamber.
  - **Loose magazines:** a few are loaded, mostly full; several to an offer are always full.
  - **Currency** by kind of item: gun parts are priced in dollars or euros about 7% of the time, keys under 1%, as on live. The overall mix (`offerCurrency`) is unchanged.
  - **Seller ratings** keep their old spread (most under 100, regulars up to 500, a few new sellers below zero), with two things from live: now and then a big seller up to 10,000, and Unheard players rated higher than EoD ones, plain accounts lower.
  - **Time listed:** 12 hours, and 3 more for each extra item (`hoursPerExtraItem`, new).
  - Other players buy offers at the pace measured on live over a day: about 9% an hour at the normal price, a bit slower the dearer it is, and anything under normal within minutes.
  - **Prices move as on live:** slowly, but further (up to 30%, often 10-15% off yesterday's). What your own listings sell at moves with them, so it can't be played.
  - No packs or player barters by default, as live has next to none. Both are still there to turn on.
- **Listing fee multiplier** (Selling tab, Flea access, `fleaAccess.listingFeeMultiplier`): makes the game's flea
  listing fee bigger or smaller. Default 1 keeps SPT's fee (or another mod's, like SVM's) untouched. Players see the
  new fee after logging in again.
- **Shorter address for the settings page:** `https://<server>:6969/flea` opens it too (it goes to `/betterflea`).
- **Bans down to one item** (Bans tab, Base game and mods): the base game is now its own list, above the mods. Open a list, then a category, then every item in it, and set the whole list, a category or one item to ban or allow. An item beats its category, and a category beats the whole list, so "no guns but the M4A1" or "everything WTT Armory adds but one rifle" is a couple of clicks. A list, category or item changed from its default shows in green with a dot, also while it's closed. Single items are saved in `modItemOverrides` (flea.jsonc). Like every ban, it needs a server restart, and a game restart for players. Thanks to mattpsvreis for the idea (PR #11).
  - Allowing the base game's whole list or a category lifts the game's own flea bans, but never on quest items, money, dogtags, secure containers or armbands. Allow one of those on its own if you really want it.
  - An item allowed on its own also counts as allowed for SPT's dev and test items, like an allowed item.
  - The base game's list and single items don't need the mod scan, so they don't slow down startup with lots of mods.
  - Without the new settings, bans are exactly as before.

**Changes**
- Keys that open nothing cost their usual price by default (`unusableKeys.pricePercent` 100): live sellers ask it.
- New price index: the old index, changed only where the live PvE flea of 12 and 13 December 2026 clearly disagrees with it. Each day gives a cheap end: the middle of the cheapest quarter of good-condition offers. An item moves to live only with enough offers (8+ each day and 25+ in all, 40+ for weapon parts, or 60+ on its one day, 25+ for loose rounds, never for parts), with the two days within 1.4x of each other, and with live under 0.8x or over 1.25x the old price. Then it takes the average of the two days. Past double or half the old price it takes the lower day, and only with 60+ offers (rounds 25+) and days within 1.3x; otherwise it stops at double or half. A rise also needs the PvP flea (tarkov.dev, 13 December) to back it, since PvE runs 2 to 3 times over PvP on rare items: with no PvP price, or PvP at or under the old price, the item keeps its old price, and otherwise it rises no further than the PvP 24-hour average (loose rounds are exempt, so ammo stays dearer on the flea than at a high-level trader). A fall needs PvP the same way (PvE was simply cheaper those days for many scopes, stims and suppressors: the Vortex Razor would have gone from 141k to 53k against 168k on PvP); plate carriers are left out, as live lists them bare. A gun part never goes above 3 times what a trader pays unless it already was, and nothing goes under what a trader pays. Items new to the game since the old index (RDA-78 vaccine, TG-Vi-24 vaccine prototype, Infected tissue sample, figurines, posters) take the PvP 24-hour average; the server had been pricing them at the handbook (RDA-78 vaccine at 700k against 2.9M, so one bought on the flea bartered into a 5M RB-BK key). Barters: no trader barter whose inputs are all on the flea may cost less than what a trader pays for its reward, or under half the reward's flea price (guns: trader price only); the inputs are raised to fit (Blood sample and Infected tissue for the Green keycard, 34 items in all, most by under 20%). `Research/tools/barter_check.py` lists every barter against the index. Set by hand after review (`Research/tools/blend-overrides.json`, over every rule): Chain with Prokill medallion 100k (live PvP 85k; the TKPD it barters for sells to a trader for 117k, so this holds that to about 30k per restock), Silver Badge 160k (on live, PvE and PvP alike, the 25 that buy the Dorm 314 key cost about 75% of it), Valkyrie poster 227k (PvE 24-hour average; PvP's 595k was far over). Everything else keeps the old price: 229 of about 4,400 items changed (plus ammo packs, priced as their rounds). Offers that vanished between two captures are not counted as sales: they were mostly pulled listings.
- **Event prices** (`eventPrices` on the Economy tab, experimental, off by default): while SPT has a seasonal event running (Christmas, Halloween, the Scourge), prices follow it like live, and go straight back to normal when it ends, so nothing an event causes sticks. What the event's quests ask you to hand over or its hideout crafts use costs 40% more (Halloween's medkits and vaccines, the Scourge's items, the Christmas tree's ornaments and tangerines), what goes into a trader barter or craft that makes one of those costs 15% more (at Halloween: splints, bandages and tourniquets for the medkit crafts, the Gas analyzer and UV lamp for Therapist's Grizzly barter), what only drops during it costs a quarter less (an ornament is both: plenty drop and the tree eats them) (SPT's own Christmas and Halloween item lists: Santa hats, ornaments, Olivier salad, Halloween masks), and warm hats and balaclavas cost 50% more at Christmas (`winterWearItems`). A rise never goes past what a trader sells the item for.
- **Live prices: a thin or odd live price no longer sets the price** (GitHub issue 10, reported on 2.6.2): tarkov.dev's 24-hour average can be one silly listing (the T-7 thermal's PvE average was a single 32-37M offer; a 26k Radian handguard averaged 5M). Such a price was then cut by SPT's cap for prices it can't trust (weapon parts at most 6x their handbook price, electronics 11x), so the T-7 sold for 2.86M. Now a live price from fewer than 5 offers, more than 4x off Better Flea's own price, or implausible next to SPT's, is replaced by Better Flea's own price (T-7 12M, the handguard about 90k), and live prices that pass these checks, like the admin's own prices (Your prices), aren't cut by SPT's cap. LEDX, GPUs and anything else with plenty of offers keep their live price.
- **Catalogue** (Lookup tab): every item by the flea's own categories, as in the game, with its normal price now, the cheapest offer, how many offers players see and how many items they hold in all (a stack of 60 rounds counts 60). Filter, sort by price or offers, and click an item to open it in Item lookup. Guests see it too.
- **No profit from reselling trader items** (`traderFlip` on the Prices tab, on): the live flea's prices hold because only found in raid items can be listed; here anything a trader sells could be bought and listed for its live price (Makarov PM (t) at Mechanic LL1, 6.9k, listed at 36k). With `foundInRaidOnly` off, an item a trader sells for money now has a flea price near the trader's: plus the share of the rest its unlock keeps (the Weapons tab's shares: LL3 a fifth, LL4 half, a very hard quest or Lightkeeper 90%), or 10k spread over its buy limit if that's more, and never more than 30k over its buy limit per restock. Same price for every offer, so nothing depends on where a player's copy came from. Dollars and euros count at what a trader sells them for. 177 items: M856A1 2,700 -> 1,371, M855 668 -> 368, M67 29.2k -> 17.9k, the Lancer L7AWM magazine 68.9k -> 24.8k; most by under 10%.
- **No sure profit on trader items** (`traderResale`, off by default: a player can't see why such an offer sells slowly): something bought from a trader (cash, barter or Fence) can no longer be listed at the flea price for a guaranteed sale. To the flea's buyers it's worth what it cost, plus the rest of its flea price only in the share of players who can't buy it from that trader yet (under the level its loyalty level needs, judged about 10 levels past the Wipe Cycle's level, or 30 with that off: the players with money to spend are ahead of the typical one). Early in a wipe an LL4 item listed at the flea price still finds a buyer now and then, slowly; late in a wipe, or for an LL1 item, it sells for about what it cost. A barter counts what was handed over as it was, so a used key swapped for a fresh one at Jaeger isn't free money. Ammo and other stacks count as bought until listed or used up. The flea's own offers of these items still ask full price.
- Used items are valued as on live: an empty fuel can about a quarter of a full one and a half-full one about half (it was close to full price), meds by what's left, food and drink nearly full price, keys with one use left 25% (marked 40%, keycards 20%). Settings you changed yourself are kept.
- Works on SPT 5.0. The game plugin is rebuilt for 5.0's game, which runs under IL2CPP with BepInEx 6.
- The plugin's settings file is new. Set `ShowFleaBannedIcon` and `ShowTraderIcon` again if you changed them.
- **Item unlock levels are the game's own now, and on by default.** The 5.0 game locks items by level on the flea itself, at the live game's levels (the M4A1 from 25, a graphics card from 40), so Better Flea's own version from 2.x is gone. The game shows the locks, and SPT checks buying and listing.
  - One switch is left: `itemUnlockLevels` (Bans tab). Off: every item opens with the flea. Players see a change when they next log in.
  - Gone with the old one: your own levels, levels for modded items by price (they go by their handbook category now), selling below the level, the `/betterflea/item-levels` route and the level fields in `/betterflea/client-data`. Old `levelLock` settings are ignored.
  - The Live progression flea style is now Better Flea plus the Wipe Cycle.
- Loose rounds are sold, as on live. Plain SPT 5.0 bans all of them; Better Flea only keeps off the ones the game itself bans.
- SPT 5.0 now tells the game about a new flea rating itself, so Better Flea no longer sends it too (no double message).
- The API routes now answer the way SPT 5.0's own routes do (see the API guide). Read them with `RequestHandler`, or send `responsecompressed: 0` to get plain JSON.
- Live trader prices: Better Flea knows SPT 5.0's own trader cuts, so it no longer reports that "another mod changed what these traders pay" on a plain install.
- SPT 4.1's tiered flea is gone in 5.0, so Better Flea no longer checks for it.

**Fixes**
- **Works on SPT BEM 64eb88e (2026-12-15).** That build removed the `fleaUnlocked` parameter from `RagfairCategoriesService.GetCategoriesFromOffers`, so the full category counts patch failed to load and the server stopped at start. The patch now matches the new signature and counts as SPT does (no locked-flea filter).
- "Operational only" now hides fuel and meds that are as good as empty (under 1% left), as on live. SPT's filter only checked guns, so usable fuel was pages down the list. Used meds with more left still show, as on live.
- Keys, marked keys, keycards, meds, food and drink, fuel and repair kits are used and worn by Better Flea's own Condition settings again, as before the live tuning, not by the live capture: the capture left nearly every key and med near full and almost no used repair kits. Normal keys are used more often and further down than before: 30% used (15% for common keys, 60% for very rare ones), most of them with only a few uses left (a used 10-use key has 2 left at the median, a 40-use key 8). Otherwise the old defaults: 88% of marked keys and 40% of keycards used; 15% of meds, 8% of food and drink and half of fuel cans part used, 6% of cans empty; over half of repair kits used, mostly well down. Saved settings at the live values move back; ones you set yourself are kept. Gear and guns still follow the capture.
- Seller badges: Edge of Darkness 15%, Unheard 30% (were 25% and 20%).
- **More gear:** 2.5 times as many offers of every kind of gear (armour, rigs, backpacks, helmets, headsets, eyewear, face covers, armbands, plates, containers), and at least 20 of each piece (very rare ones keep their own minimum of 3).
- Balanced against the live capture rather than copied from it:
  - **Guns:** about 45% have a lowered max (some under 90), and 6% a repair kit bonus, as on live (`guns.repairBuffChance` 0.13 of the guns with a lowered max).
  - **Armour plates:** body armour as on live (30% both, 9% front, 2% back, 59% none). Rigs between live and our old mix: 24% both, 71% none, wrecked a quarter as often as body armour.
  - **Armour condition** between our old mix and live: common armour 42% mint, 33% worn, 23% destroyed, 2% obliterated (rare and superrare alike, a little better). Side plates 29%, helmets a little less damaged.
  - **Overpriced and troll offers** as on live: troll prices on 1.9% of offers, 4 to 18 times the normal price.
  - **Gun builds** lean toward live but keep our mix: fewer modded and ground-loot guns than the live tuning had, more stock, stripped and broken ones. More near-stock offers (3 to 10 per gun).
  - **Market sales and gun offer prices** back to what they were: the live tuning changed numbers that already had their own logic (a normal-priced offer sells 4% an hour, a deal is gone in 1 to 6 minutes; guns 12% under to normal, near-stock 15% to 3% under).
  - Keys that open nothing stay at their normal price, as live sellers ask.
  Saved settings at the live-tuned values move to these; ones you set yourself are kept.
- Armour and helmets asked several times too much on the newest SPT 5.0 builds. SPT now adds built-in soft armour to the price, and Better Flea's armour prices already have it in.
- A loaded magazine on the flea was one round short of its price for each stack of rounds in it: SPT no longer prices rounds in a magazine at all.
- A factory gun was rarely listed twice within half an hour, as if it were a copied build.
- An item's list could be one offer short, because an offer that had ended still held its place.
- Listing more of an item than its limit in one go (3 graphics cards with a limit of 2, from a quick-sell mod such as Flogger) was refused whole by the server on SPT 5.0. The client plugin now lists as many as fit, as on SPT 4.1, and shows the game's limit message with how many went up. A pack (sell in one piece) is all or nothing.
- Hovering a greyed item in the add-offer window on SPT 5.0 only said "Cannot be listed on Flea Market". It says why again: flea banned, bought from a trader, the level it unlocks at, or player listings turned off.
- The server could stop at startup while making the flea ("Operations that change non-concurrent collections must have exclusive access"), mostly with lots of modded items (more often with `ignoreForTraderLoops` on, but not only then). SPT makes flea offers on several threads, and the price floor asked SPT's handbook for prices that SPT then adds to a list that only one thread may change at a time. Better Flea now looks up every item's handbook price once, on one thread, before offers are made (and before each remake of the flea), and builds its trader price lists one thread at a time. Restarting the server used to get past it.
- Secure containers in Always allowed (or allowed on their own on the Bans tab) never showed up on the flea. SPT's own item check never lets secure containers onto the flea, whatever the bans say. An allowed one now gets past that check; everything else SPT checks still applies.
- With Better Flea pricing on, SPT still cut some items' prices down to 6 times their handbook price (11 for electronics), its limit for prices it can't trust. The T-7 thermal, 12M in Better Flea's prices, sold for about 2.9M; nine weapon mods (PMAG D-60, Lancer L7AWM magazine, UNV DLOC-IRD mount and others) were cut by 5-55%. Better Flea's own prices are no longer cut; SPT's and live prices, and modded items, still are (issue #10).
- A barter for a very dear item could ask for far less than it's worth: at most 20 of the dearest common or rare barter item (20 water filters, 2.2M, for a 12M item). Such an offer now stays a money offer.

## 2.8.0

A hotfix for SPT 4.1.7, bundled with the 2.8 feature update. Works on SPT 4.1.0 to 4.1.7.

**SPT 4.1.7 fixes**
- Armour, helmets and rigs with built-in soft armour asked about twice their price on SPT 4.1.7 (some rigs several times: a TacTec over 150k). SPT 4.1.7 now adds the soft armour to the price, and Better Flea's armour prices already have it in. Prices are back to what they were on 4.1.6.
- A loaded magazine on the flea was one round short of its price for each stack of rounds in it on SPT 4.1.7, which no longer prices rounds in a magazine.

**New**
- **Bans down to one item** (Bans tab, Base game and mods): the base game is now its own list, above the mods. Open a list, then a category, then every item in it, and set the whole list, a category or one item to ban or allow. An item beats its category, and a category beats the whole list, so "no guns but the M4A1" or "everything WTT Armory adds but one rifle" is a couple of clicks. A list, category or item changed from its default shows in green with a dot, also while it's closed. Single items are saved in `modItemOverrides` (flea.jsonc). Like every ban, it needs a server restart, and a game restart for players. Thanks to mattpsvreis for the idea (PR #11).
  - Allowing the base game's whole list or a category lifts the game's own flea bans, but never on quest items, money, dogtags, secure containers or armbands. Allow one of those on its own if you really want it.
  - An item allowed on its own also counts as allowed for SPT's dev and test items, like an allowed item.
  - The base game's list and single items don't need the mod scan, so they don't slow down startup with lots of mods.
  - Without the new settings, bans are exactly as before.

**Fixes**
- The server could stop at startup while making the flea ("Operations that change non-concurrent collections must have exclusive access"), mostly with lots of modded items (more often with `ignoreForTraderLoops` on, but not only then). SPT makes flea offers on several threads, and the price floor asked SPT's handbook for prices that SPT then adds to a list that only one thread may change at a time. Better Flea now looks up every item's handbook price once, on one thread, before offers are made (and before each remake of the flea), and builds its trader price lists one thread at a time. Restarting the server used to get past it.
- Secure containers in Always allowed (or allowed on their own on the Bans tab) never showed up on the flea. SPT's own item check never lets secure containers onto the flea, whatever the bans say. An allowed one now gets past that check; everything else SPT checks still applies.
- With Better Flea pricing on, SPT still cut some items' prices down to 6 times their handbook price (11 for electronics), its limit for prices it can't trust. The T-7 thermal, 12M in Better Flea's prices, sold for about 2.9M; nine weapon mods (PMAG D-60, Lancer L7AWM magazine, UNV DLOC-IRD mount and others) were cut by 5-55%. Better Flea's own prices are no longer cut; SPT's and live prices, and modded items, still are (issue #10).
- A barter for a very dear item could ask for far less than it's worth: at most 20 of the dearest common or rare barter item (20 water filters, 2.2M, for a 12M item). Such an offer now stays a money offer.

## 2.7.0

**New**
- **Market events** (Market tab, `marketEvents`, off): now and then part of the market moves for a few hours. 26 events: Bitcoin crash (graphics cards 25-40% cheaper, more of them), mining craze (graphics cards 25-45% dearer), medical shortage, stim stash dumped, ammo shortage and ammo glut (one calibre), fuel crisis, key hype, hideout rush, valuables dumped, electronics glut, gunsmith weekend, armour panic, food and water shortage, flea sale, inflation, wipe rumours, suppressor meta, night raids and grenade surplus.
  - Some are about one item, picked when they start: a streamer runs a gun all week (that gun 20-40% dearer), patch notes nerf a gun, a YouTube video calls an armour the best in the game, a helmet tier list, a streamer shows the loot behind a key, everyone's on a quest that wants one item. The card names the item.
  - Prices ease in and out over the first and last part of an event. Offers already up move with them, so old stock never becomes a free deal when prices jump, and old prices don't sit over everyone else's when they fall.
  - A shortage means fewer offers and players' own listings of those items sell faster; a glut means more offers and slower sales.
  - About one event every ten hours (`chancePerHour` 0.1), at most 2 at once, each 3 to 10 hours. `strength` scales the swings; single events can be switched off.
  - What's on shows on the Home and Stocks tabs, with what went before. Events are saved in `data/market-events.json`, so a restart carries on.
- **Regular sellers** (Market tab, `regularSellers`, on): 30 regulars with high flea ratings (mostly a few hundred, now and then over 2,000) and Edge of Darkness or Unheard badges. Each deals in one or two kinds of item (keys, ammo, meds, barter goods, gear, guns...) and prices them their own way: some always a little cheap, some fair, some always a bit dear. 8% of the offers of what they deal in are theirs. They keep their name, rating, badge and seller id for good (`data/regular-sellers.json`).
- **Dogtag barters** (Market tab, `barterOffers.dogtagChance`, 0.25): a quarter of barter offers worth 25,000 roubles or more want PMC dogtags of a level or higher instead of items, as on live. Mostly level 15 and up, either side or one. The count makes up the offer's value. Barters are still rare (1 in 200 offers).
- **Listing limits like live** (Selling tab, `listingLimits`, on): live's per-item limits from the game's own data. At most 5 graphics cards, LEDX, Labs keycards, military electronics and some other valuables listed at once, and 1 case, keycard (other than Labs) or rare key. The game's add-offer window already checked these; the server now does too, so quick-sell mods can't go round them, with the game's own message. Other sellers' offers keep to the same limits. Off: no limits anywhere (players restart their game).
  - Quick-sell mods such as Flogger list a whole stack in one go. The client plugin now keeps such a listing to what fits under the limit, lists that, and shows the game's limit message with how many went up, instead of the server refusing all of it. A pack (sell in one piece) is still all or nothing.
- **Your sales** (Stocks tab): pick your name to see every flea sale you made: what each sold for against Better Flea's normal price for it (condition included, when it sold), how long it took, and totals. Players' sales are now saved as they happen, not once an hour.

**Changes**
- **Wipe Cycle, more progression** (Economy tab, all on with the Wipe Cycle, which the Live progression style turns on):
  - **What players need** (`playerNeeds`): what the players on the server still need for their next hideout upgrades and the quests they're on costs more, +10% for each player who needs it, up to +25%, and sells faster. Counts anyone who played in the last day. The Economy tab lists it.
- Market events and what players need never lift a price past what a trader sells the item for (any trader, money offers), so buying it from the trader and listing it on the flea doesn't pay. The Wipe Cycle already worked this way. Falls aren't held back, and items no trader sells rise in full.
  - **Late-wipe gear scarce early** (`scarceEarly`): early in the wipe there are fewer offers of class 5 and 6 armour, the best ammo and guns, dear stims and graphics cards (down to a third), filling up by about level 35.
  - **Gun builds follow the wipe** (`buildsFollowWipe`): early on guns are mostly stock and stripped with few modded builds; later, more modded ones.
- The Chaos style turns market events on, with more and bigger events. Base SPT turns regular sellers off.

**Fixes**
- A Surv12 cost the same whatever was left in it, on generated offers, on your own listings and in Price Index. Sugar did the same, and a worn Gzhel-K cost nearly what a new one does (only its plates counted). SPT's flea settings price all three as new at any condition. Better Flea now takes them off that list (and any med, food, drink, fuel, key, repair kit, armour or gun another mod puts there), so their condition counts like every other item's.
- The bot that killed you could list your gun on the flea even when that gun is banned there. A banned gun is no longer listed, and one already waiting from before the update is dropped. Banned parts on a listed gun still come off as before.

## 2.6.2

**New**
- **Buy only** (Bans tab, `sellBannedItems`): items or categories players can buy on the flea but not sell there. Beats Always allowed, so a game-banned item in both lists is buy-only. Applies straight away, no restart.
- **Sell only** (Bans tab, `buyBannedItems`): items or categories players can sell on the flea but nobody can buy there. No trader, generated or player offers show for them; a seller still sees their own. Applies straight away, no restart.

**Changes**
- Empty magazines come several to an offer: usually 2 to 10, often 5 or 10, sometimes just one (`itemsPerOffer.magazines`). Was 1 to 3, mostly 1. Superrare ones (drums and the like) stay 1 to 3. Loaded loose magazines are rarer as a result, since only single ones get rounds.
- Now and then someone dumps a heap of loose rounds: 3 in 100 ammo offers have 600 to 2,000 (`itemsPerOffer.ammoDumps`). The rest keep SPT's amounts, up to about 360.

**Fixes**
- Instant Insurance didn't return insured items with Better Flea installed. Better Flea's check for guns lost on death hooked the same part of SPT and could cut Instant Insurance out. It now hooks a different step.

## 2.6.1

**New**
- **High-pen ammo costs more** (Prices tab, `ammoPremium`, off): rounds over penetration 40 cost more, up to twice the price at penetration 60 and over. Ammo boxes go with the rounds in them. Works with Better Flea pricing and live prices.

**Changes**
- Fewer offers priced in dollars or euros: about 1 in 100 each, was 2 in 100 (`offerCurrency`). Existing configs keep their own numbers.
- A few more used meds: `meds.usedChance` 0.12 to 0.15, and meds counted in uses (CALOK-B, splints, TIFZ ResQ) are no longer cut further. About 1 in 7 is used, was 1 in 11. Existing configs keep their own number.

**Fixes**
- Used CALOK-Bs and splints almost never turned up on the flea (about 1 in 50 offers). The rule that keeps cheap used meds rare went by their low handbook price. It no longer applies to meds counted in uses.
- Used meds, food, fuel, repair kits and keys are always one per offer, packs included. A flipper's stack of 16 AFAKs all at 206/400 could turn up. The `usedMedStacks` setting is gone.
- Meds that look the same now cost the same. The game keeps hidden decimals (a CALOK-B at 1.45 of 3, an AFAK at 399.1 of 400), and flea and trader prices went by them. Now they go by what the game shows: a CALOK-B at 2.64 is priced as 2/3, an AFAK at 399.1 as 399. Needs the client plugin for trader prices.
- Your prices: items with no flea price at all (many the real flea bans, like 9x39 BP gs or the black Rys-T) started at a made-up 10,000 with no usual price next to them. They now start at the price the flea uses for them.

## 2.6.0

**Changes**
- **Reworked how buyers reach your offers.** Whether an offer sells is decided once, when you list it, so leaving it up longer doesn't help.
  - Guns and armour at the normal price sell in a few minutes, longer for dearer items. A LEDX takes about 9 minutes and a marked key about 30. Rare and superrare items wait a bit longer (`saleDelay.rareWaitMultiplier`, `superrareWaitMultiplier`).
  - Plain items sell as fast as they trade. Wires and bulbs go in under a minute, while a GPU or a defibrillator takes a few minutes.
  - Overpricing is judged in roubles. Each offer gets 12% of its normal price plus 8,000 roubles of room over normal (`saleDelay.overpriceRoubles`, never more than 40% of the price). Up to half that room it always sells, at the full room half the time, and past one and a half times the room it never sells. Dear items get less room and wait longer.
  - Gear (guns, armour, helmets, rigs with plates) gets more room: 20% of its normal price (`saleDelay.gearOverpricePercent`).
  - Guns, armour and anything with durability are no longer undercut.
- **Old overpricing** (Selling tab, `saleDelay.classicOverpricing`, off): goes back to 2.5.1's percentage rule. It's there if you want it, but there's little reason to use it.
- **The flip penalty is off by default** (`flipPenalty.enabled`). The 48-hour rule (anything bought in the last 48 hours never sells more than 15% over normal) now goes with it. When it's on, the Lookup tab says so and tags the offers it affects. If you changed this setting, yours is kept.
- **Sale odds are hidden by default.** Offers on the flea now say roughly how each one is priced: underpriced, priced well, a bit dear or overpriced. Admins can show the exact odds with Show exact sale odds (Debug tab, `showSaleOdds`).
- **Attachments added to a gun count for 70% of their price** (`guns.attachedPartPercent`). A gun's stock parts, sights, suppressors and loaded rounds count in full.
- **Worn armour keeps more of its value.** Armour, helmets, plates and inserts are never priced under 40% of a new one, however worn. The floor is 55% for class 5 and 65% for class 6, plus 5% more for rare parts and 10% more for superrare ones. A wrecked Killa helmet with its face shield went for about 50k and now goes for about 85k.
- **More bare plate carriers:** 40% of armour and rigs come with no plates (was 20%).
- Seller ratings mostly run up to 500 (was 300). Now and then a top seller goes up to 3,000.

**New**
- **Keys that open nothing** (Prices tab, `unusableKeys`): 24 keys with no use in the game are always listed new and cost 10% of their usual price, never under what a trader pays. The list includes the Health Resort room keys, several safe and car keys, both Pumping station keys and the Missam forklift key.
- **Helmets without their face shield** (25%) and **helmets with one added** (20%), priced to match.
- Debug tab: `saleSpeed` makes sales faster, for testing.
- The settings page is fully translated again.

**Fixes**
- A gun or armour offer whose sale was lost (the server stopped before the profile saved) never sold. Such offers are now rolled again once after a restart, and never more than once.
- Armour with class 5 or 6 plates in it (which the flea doesn't take) could be listed. It's now refused until they're taken out.
- A plain item listed over its normal price could still be bought by the flea's normal buyers, so a marked key a few percent over nearly always sold.
- Plain items listed for a barter never sold while buyers were on.
- Wrecked armour and helmets could never sell. Now they sell at a fair price, just slower.
- The found in raid barter settings showed as "Fir only" on the settings page.
- With the price multiplier or the wipe cycle on, a gun's normal price ignored them.

## 2.5.1

**New**
- **Trader sell price floor** (Prices tab, off by default): offers never go below what a trader sells the item for, plus a margin you set (0% = they can equal it), so nothing on the flea is cheaper than buying it from a trader. It works on its own, next to the existing price floor (what a trader pays). It counts every trader that sells the item for money, modded ones too, at any loyalty level, but not Fence or barter-only offers. A gun or armour a trader sells with parts is split over the parts by their handbook price. Worn items go down with their condition, and deals, quick sells and the price multiplier can't take an offer under it. Items no trader sells aren't affected. With it on, guns are at the trader price or more (they're normally priced a little under it).
- **Found in raid barters** (Market tab, Barter offers, off by default): other players' barter offers only take found in raid items as payment (money always pays). A sub-option, also off by default, does the same for trader barters, on the Flea Market and on the trader's own screen.
- **Notifications** (Selling tab, on by default): turn it off for no pop-ups and no Messenger messages about the flip penalty or a trader item that can't be listed.

**Changes**
- **Barter offers follow Better Flea's chance only** (Market tab, Barter offers). SPT's own flea barter chance (ragfair.json, or another mod that sets it) is now ignored, with a note in the server log when it was set. With Better Flea's at 0%, there are no barter offers.

**Fixes**
- **Barter offers asked far too little**: a 133k M4A1 for about 16k of barter items. A barter was valued at SPT's raw price, before Better Flea's gun prices. It's now valued at the item's normal price, as Price Index shows it.
- **Fewer log lines**: the BepInEx plugin no longer writes two lines to the game's log (`[REQUEST]` and `[REQUEST SUCCESSFUL]`) every time it checks the server for flea bans and level locks (every 30 seconds while the stash or flea is open). Failures still go in the log.
- Dollar and euro offers could sit a little under the price floor (35 USD, 4,235 roubles, against a 4,263 rouble floor): SPT's conversion rounds to the nearest dollar or euro. The floor now rounds up.
- Trying to buy an item on the flea below its unlock level (Item unlock levels) showed a "Critical error" and sent you back to the main menu. It's now a notification and you stay on the flea.
- The server log could fill with errors and stack traces for `/betterflea/client-data` ("session id provided was empty") when the game was left open over a server restart. That case now gets a normal answer.
- Item lookup said "(gun only)" next to the base price of armour, helmets and other items with a default build. It now says "(on its own)", with the default build's price "(with its default parts)".

## 2.5.0

**New**
- **Batch prices for Price Index**: `POST /betterflea/item-prices` prices up to 250 items in one request (each an item with its parts, as `/betterflea/item-price` takes), so Price Index can price a whole stash at login in a few requests instead of one per item. The answer is `{"Prices":[...]}` in the same order; an item it can't price gets 0. The single-item route is unchanged.
- **Stocks tab** on the settings page, which guests see too: how the flea's prices moved over 24 hours, 3 days or 7 days. A market index chart (the middle item's change), the biggest risers and crashers with small charts, the busiest items' hourly charts, a Watchlist (pick a loot rarity and a category, such as very rare guns or common ammo, sorted by rising, falling, dearest or most traded), what's on the flea by kind and how prices are drifting (pie charts), what players have bought up or flooded, their latest sales, and what might go up or come down (items under or over their normal price, which drift back). Click an item for Item lookup. Not logged in, Home and Stocks are two tabs.
- **Set sale times** (Selling tab, with Advanced settings on): set how long a player's offer takes to sell yourself, as a shortest and longest wait for common, rare and very rare items. Off by default. On, it replaces buyers, other sellers' offers and undercuts. Everything at once: all waits 0. Everything in an hour or more: shortest 60. **Sells whatever the price** makes any price sell; off, overpriced offers still sell less often and later.
- **Slower buyers by rarity** (Selling tab, Buyers, advanced): how many times longer buyers take for rare and very rare items than common ones. It was fixed at 1.5 and 3.
- **Every Better Flea price change, by category** (Economy tab, Better Flea pricing, See every change by category): each Bans-tab category with how many items it has, its typical change from SPT's own price and how many went up or down. Click one for its items, biggest rise first, in a list that scrolls, or search for any item or mod. Modded items show which mod adds them, and the ones Better Flea estimates are listed too.
- **Record price history** (Economy tab, on by default): turn it off to stop recording price history for the Lookup tab's chart, for anyone who'd rather the server didn't check every item's price every 15 minutes and save it. The Low memory flea style turns it off.
- **Flea access** (Selling tab): the level the Flea Market opens at, how many offers a player can have up, and how fast flea rep grows. Offer slots still go up with rep: a multiplier and extra slots change every rep step (2x = 8 at the start, 30 at the top, from SPT's 4 and 15). Players see a new level or slot count after logging in again. Left at the defaults, SPT's values (or another mod's) are kept.

**Changes**
- **Flea styles** brought up to date. The default, Balanced, is now called **Better Flea (recommended)**: Better Flea as it ships, with its own prices. **Rough market** also makes your own items sell slower, and **Flea sale** faster. **Low memory** also turns price history off. **Base SPT** also turns seller badges off, but keeps keys that open nothing new and cheap. Picking a style no longer resets Flea access (unlock level, offer slots, rep gain); Reset everything still does.
- Item lookup shows a gun's base price as the gun only, with its default build's base price (the gun and its parts) under it; the price list on the Economy tab shows the default build next to each gun too. A gun's base price is the bare gun because its parts are priced separately, which made guns look cheap.
- Modded items show which mod adds them, as a small tag after the name: in Item lookup (search and the item), the players' offers, the Stocks tab and the Economy tab's price list.
- The settings page says more clearly how Sale speed (the market works each sale out) and Set sale times (fixed waits you choose) differ.
- **Offers on the flea** on Home shows the whole flea, with how many offers are made right now underneath (the memory saver makes the rest when someone opens the item). It showed only the ones made.

**Fixes**
- **Your prices** for an item a mod adds late in startup were lost after a restart until you saved again: the item didn't exist yet when they were set. They're set again once every mod has loaded and once more a minute after the server is up (in case a mod adds or prices items even later), and the flea is remade if any weren't as set.
- Edit Build's list of parts to buy showed other sellers' offers as unavailable after a while, until a settings save remade the flea. SPT leaves ended offers up until 1,400 have ended, and Edit Build shows only the cheapest offer of each part, often an ended one. Ended offers are now left out of searches, and Edit Build fills the parts' offers first like a normal search.
- Settings in % from what something is worth (Gun offers, cheapest and most; Near-stock guns; the price spread) couldn't be set below 0 on the settings page.
- A gun could be listed with two stocks: a one-piece grip and stock (the ADAR's) in the grip slot, and a buffer tube with a stock too. Its conflict list only names base-game tubes, so a modded tube got past SPT's check.
- Better Flea pricing put four guns under what a trader sells them for, from their cheapest (stripped) listing: the SCAR-H X-17 (20,000, now 36,800), M1A (30,300, now 37,800), SIG MCX (26,700, now 30,700) and ADAR (14,300, now 18,100). A gun priced from its cheapest listing never goes under its trader price now.
- Better Flea pricing priced the dollar and euro (at a trader's rate, 165 and 188) in place of SPT's. Money keeps SPT's price again.
- **Your prices** did nothing for a gun a trader sells (an MP-18 set to 30,000 still went for about 7,000): guns are priced from the trader's price, and that won over the price you set. A price you set under Your prices is now the gun's price (or a part's), whatever traders sell it for.
- Pricing something with durability at 0 (a destroyed armour from a raid, hovered with Price Index or listed) put one "durability value is invalid, defaulting to 1" error per part in the server log, and priced it as new. It's now priced as next to worthless, with no error.
- A helmet or armour whose durability is all in its built-in inserts could be priced as infinite when Price Index asked for it: the request failed with a long "Error handling request: /betterflea/item-price" in the server log and Price Index showed no price. Its inserts now decide its condition, as on the flea.
- Your flea rating didn't change on the flea screen after a sale until you logged in again: SPT adds the rep but never tells the game. The new rating is now sent after each sale.
- Price history missed items whose flea ban was lifted after startup (BSG's banned items, or bans changed on the settings page): which items are recorded is now checked at every sample. Items with nothing in the last week are dropped from the file.
- Price history is saved once an hour instead of every 15 minutes, in a smaller format: a full week of every item on a big modded install is about 10 MB (it was about 17 MB). Files from 2.4.1 still load.
- Less console spam: SPT's "[Client Request]" line is no longer written for the plugins' own requests (/betterflea/item-price, client-data, item-levels, flip-notice), which came many times a minute. Every other request is still logged.

## 2.4.1

**New**
- **Lookup tab** on the settings page, right after Home: Item lookup and Offers on the flea moved here from the bottom of the Economy tab, and Offers on the flea has a Refresh button.
- **Price history** (Lookup tab, Item lookup): a stock chart for every item, an hourly candle of its normal price (open, high, low, close) with how many traded that hour, for the last day, three days or week. Volume is the whole market's trades by how busy the item is (wires and bolts about a hundred an hour, a LEDX a few) plus every real sale on the server; it's only shown, nothing else uses it. Players' listings of the item show as dashed lines and their sales as dots, with tables of both under the chart; pick a player to see only theirs. Recorded every 15 minutes from the first start on 2.4.1 and kept across restarts (data/price-history.bin, data/player-sales.json).
- **Prices by category** (Prices tab, under All flea prices): every kind of item from the Bans tab with its own multiplier, on top of All flea prices: rounds 0.8, guns 1.5, barter items 2. Other sellers' offers and the normal price your own listing is measured against both change, so sale speeds stay right. Trader prices don't. **Marked key price** is now its Marked keys row: a value you set there moves across once.

**Changes**
- Masks and hats with no armour (balaclavas, shemaghs, caps, beanies) were always one to an offer. Now and then (15% of their offers) they come 2 to 5 to an offer (**Several masks or hats**, Listings tab, Items per offer). Armoured helmets and masks are unchanged.
- **The Wipe Cycle is no longer experimental.** Its price curves are rebuilt from tarkov.dev's PvP price history back to 2022, four wipes with data from their first weeks, in place of the one snapshot they came from before. The whole market is about 1.6x at launch, back to normal by level 25, and about 1.3x late in a wipe (it was 1.85x, 0.9x mid-wipe and 1.05x late). Single items follow their own history less closely than before, since one item's early-wipe history is thin: a graphics card was 2.5x at launch, now about 0.95x; a military corrugated tube 4x in weeks 1 and 2, now 1.5x. How it's built: Research/wipe-cycle.md.

**Fixes**
- A player's offer that ended without selling (expired or taken down) wasn't given back: its items stayed on the flea side and the game said "Your offer is expired" at every login. SPT only returns ended player offers when it clears out expired offers, which waits until 1,400 have expired, and Better Flea takes most other sellers' offers down itself, so that rarely happened. An ended player offer now starts that clear-out straight away: the items come back by mail within seconds, as without Better Flea. Offers already stuck are returned the first time the server starts on 2.4.1.

## 2.4.0

**New**
- **Sale odds** (Economy tab): Item lookup shows how one of the item sells at prices from 10% under to twice its normal price: how often before the offer ends and the usual wait. **Offers on the flea** lists the players' offers that are up, when a buyer comes for each, and the same table for that exact item (its wear and plates), with its own price marked.
- **Mod items** (Bans tab) is now one card per mod: leave its items as the mod sets them, ban them, or allow them. Allow lets on the flea what the mod itself marks as not sellable there, like WTT-ContentBackport's Redut-M variants. For the whole mod, or per type under By type. Needs a server restart, like the other bans.
- **Languages**: the settings page in Russian, Chinese (Simplified), German, French, Spanish, Portuguese (Brazil), Polish, Japanese and Korean. Pick one at the top of the page; it starts in your browser's language. The in-game texts (flea-banned and trader tags, level locks) follow the game's own language setting. Item names come from the game's own text in that language; the changelog stays in English. The page footer now says who made it.
- **The market keeps moving**: the cheapest few offers of every item are bought and relisted by new sellers at the item's own pace, even for items nobody has open, so the top of a list stays freshly listed however long the server has been up. Wires turn over about every hour, a LEDX hardly ever. Setting on the Market tab (Other players).
- **Modded attachments** (Weapons tab): how often attachments from server mods turn up on other sellers' gun builds (100% = as often as a base-game part that fits as well), a switch per mod to keep its attachments off builds, and a switch to let modded parts marked as flea-banned go on builds. A switched-off mod's part is still used where a gun needs a part and nothing else fits, so a mod that depends on another (JSOC needs Epic's All in One) still gets built.
- **Your prices** (Economy tab): set an item's base price yourself, in place of Better Flea's, the live or SPT's. Mainly for a modded item its mod prices oddly. Search for the item, and it's added at its current base price to change from there. It's the base price, before multipliers and drift; not sure what to use? Look up a similar base-game item's base price and tweak it from there. Multipliers, drift and the Wipe Cycle still go on top, and traders don't change. Item lookup shows the price you set.
- **Troll prices** (Prices tab, Seller pricing): now and then someone lists an item at 5 to 15 times its price, like the 2,950,000 NL545s on the live flea. Nobody buys them; they sit at the end of the list. Gun lists get the most.
- **Big stacks** (Listings tab, Items per offer): now and then someone sells a big stack of full meds, food or drinks (30 IFAKs, 31 waters), or a flipper a stack of used medkits all with the same amount left. Factory guns as found now and then come 2 to 6 to an offer, only ever at 100/100. Rarely someone sells off a stored batch of one stim, 8 to 12 to an offer (**Stim batches**).
- **Repair kit bonuses:** now and then a gun, plate or helmet that has been repaired down (lower max) has a repair kit bonus, with the gold background. Very rare, and never on one at its full max.
- **Boss guns** (Condition tab, Guns): guns only bosses and their guards carry, which no trader sells (M60E6, PKP, Mk 43, AK-50), are mostly listed as the factory gun at full durability, as people farm the boss and list what they find. Guns anyone can get, like the SR-25, are as worn as before.
- **Helmet attachments** (Armor tab): about 1 helmet in 5 comes with something on it, like a Bastion's armor plate.
- **No floor for trader loops** (Prices tab, Advanced, **not supported**): some modded traders sell an item for less than another trader pays for it (Artem's SF High Cut, which Ragman buys back for more). Better Flea keeps every flea offer of it over what a trader pays, so the trader stays the cheapest. This lets those items (and what comes with them) go under it: worn ones get cheaper than a new one, and buying them on the flea to sell to a trader makes money. Only items where a trader already makes that possible are affected.

**Changes** (from a study of the live PvE flea; settings still at their old default move to the new one once, a value you changed is kept)
- Mechanical keys are mostly new (12% used, spread across the uses: a 40-use key can be anywhere from 1 to 39; half that for common keys, twice it for rare ones), and marked keys are nearly always used: one use left is the most common, then 2, 3, 4 and so on down to a few at 8. About 1 in 8 is new and 1 in 11 has 9 of 10 uses left, and marked keys have twice as many offers. A used key never asks more than a new one normally costs, so the dear end of a key's list is mostly new keys, with the odd used one from a chancer hoping a buyer doesn't check the uses. A one-use marked key costs 35% of a new one (was 20%).
- Meds (12% used, was 30%) and food and drink (8%, was 35%) are nearly always listed full.
- Offers are listed for 12 or 24 hours, as players list them, and big stacks (10 or more) often for days, up to 5. Most are found soon after they went up, so few show the red "under 10 hours" time. Settings on the Market tab (Offer length).
- Cheap meds are less often listed used: nobody bothers with a half-used AI-2 or Car. Under 30,000 handbook price, down to a fifth as often.
- Small meds (Ibuprofen, splints) are a bit more often listed used, and the nearly finished ones are mostly at 1 or 2 left.
- Helmets are rarely badly damaged, and a bit less often mint than other armor. Worn ones have a lowered max (80-98%).
- Helmets that are easy to come by now and then come 2-5 to an offer, only at max/max durability. Setting on the Listings tab.
- Sugar is a bit more often listed part-eaten than other food.
- The top of a list is mostly at 23h or 11h left: an offer a few percent over normal no longer ages like an overpriced one. Well overpriced offers and rare items (superrare, keys) still sit there longer. Freshness 6 to 20 (Market tab).
- Trader gun flips: now and then a gun a trader sells is listed as the exact factory gun at 100/100, 2-5 to an offer, like someone bought them to flip. Setting on the Listings tab.
- Helmets a boss or guard can wear: about 1 in 4 comes off one, with a good max but a low current, as they were shot until they dropped. Setting on the Armor tab.
- Edition badges are a little more common: Edge of Darkness 25% (was 20%), Unheard 20% (was 15%).
- Used meds, food, drinks and fuel are priced like live sellers price them: a used one costs about the same whatever is left, instead of following the amount. A used water is about a third under a full one, a part-full fuel can close to a full can, a used medkit 10 to 50% under. Set it per type with **Used price** and **Amount left counts** (Condition tab); 100% and 1 is SPT's old way.
- Only worn guns have a lowered max durability now, and most of them do, mostly just under full: 99, 98, 97 and so on down to 93, where a gun starts to jam and people sell it, with a few lower (was a quarter of all guns, anywhere between 55 and 95). Nearly half of those are listed straight after a repair, full to their new max (97/97). Fewer used guns are still at 100 max (85% of used guns have a lowered max, was 70%), and a near-stock gun that isn't new wears and gets repaired like any other. A gun nobody has used is at its full max. A gun with a build on it has always been used, so it's never listed as new: a meta or modded build is lightly worn (a few points under max), not 100/100.
- Most sellers type easy prices (75%, was 20%): 45,000, 44,900, 29,750, 45,999, and repeated digits like 44,444, 13,333 and 211,111, as common as round numbers. Overpriced offers ask up to 50% more (was 30%), so lists have a longer dear end.

**Fixes**
- The BepInEx plugin's ID is now `com.fums.betterflea`, the same as the server mod's, as the Forge checks. Its two icon settings (F12 menu) go back to their defaults once.
- **Live trader prices** paid Ref the same at every loyalty level. Like the live game, he now pays more as you level him: 40%, 45%, 45% and 50% of an item's base price (SPT's 50%, 56%, 56% and 62% with it off). SVM's default for Ref, the same at every level, no longer counts as a change of its own.
- **Your prices** (Economy tab) is made for long lists now. It had no limit, but with a hundred or more items it was hard to use: the add box sat under the whole list, an item added by pasting its ID showed the ID instead of its name, and picking a category or an item already in the list silently did nothing, which looked like a limit. Now the add box is at the top and only finds items (one you've already set shows your price, and picking it finds it in the list). **Paste a list** adds or updates many at once: one item per line, its ID and a price if you want one, and it says how many were added, updated or not found. **Copy the list** copies them all (ID, price, name) to paste on another server. The list is sorted by name, 50 to a page, with a filter, and each row shows the item's usual price and how far yours is from it. A filtered list can be removed in one go.
- Worn armour was priced by its current durability alone, so a plate that can only ever be repaired to 14 of 40 cost the same as one at 35, and a nearly empty plate with a good max was cheap enough to buy and repair for about 9k profit. Armour, plates and helmets now go mostly by their max durability (what they can be repaired to), and the current only for the repair still to pay. A Monoclete plate: 40/40 31.9k, 33/33 25.3k, 5/33 15.6k (was 12.6k), 8/14 7.3k (was 14.3k). Flea offers, your listings and Fence go by it; what traders pay doesn't change.
- Most helmets and body armour (vanilla and modded) keep their durability in built-in inserts, with none on the shell: the 6/14 you see is the inserts added up. SPT prices an offer by the shell's condition and skips the inserts, so a worn helmet cost what a new one does: Artem's SF High Cut at 6/14 was 70k, above Artem's 65k for a new one. These now go by their inserts' condition, the same way as other armour, on the flea, for your own listings and for the floor of what a trader pays: that helmet at 6/14 is now about 10k, at 35/47 about 51k.
- A wrecked helmet, armour or rig (under half a new one's worth, all its parts together: one far worse part pulls it down, but a good carrier with one bad plate isn't wrecked) is no longer listed at what it's worth, far under everything else: a 4/13 Bastion at 11k when the cheapest decent one is 39k. Like on the live flea, its seller goes a bit under the cheapest decent offer (3-15%), so it tops the list but is a poor deal. With no decent offer up, a bit under what those usually go for. Guns aren't affected.
- Your own wrecked armour or helmet is a hard sell: even at its normal price about 4 in 10 never sell, and the rest take three times as long. Over normal it's harder still, as for anything.
- An offer more than 15% over its normal price (expensivePercent) never sold. That's the trap a player falls into by going by the game's average, which is a new one's price: a worn Trooper with no plates (normal 47k) listed at 66k, a new one's price, sat there until it expired. Dearer offers now still sell, just later, like on the live flea: buyers keep coming and each is less likely to take it the dearer it is. For that 47k armour: 15-20% over in about an hour, 40% over (66k) in about 2 hours, 60% over in about 3.5 hours with 1 in 6 expiring first, 80% over 1 in 3 sell. Dearer items take longer, and a plain item (a GPU, meds) also loses buyers to cheaper offers of it. Twice the normal price or more never sells (**Never sells percent**, Selling tab). Something the player bought in the last 48 hours doesn't get this and still never sells past 15% over, so buying at normal and listing far over doesn't make money.
- The flip penalty (a longer wait for buyers after buying lots of one item and listing it straight away) is lighter, and no longer a hidden stat: at most 10 extra minutes (was 30), fading out over 30 minutes after buying (was 60), and the game now says when a listing has it: a pop-up as you list (with the client plugin) naming the item, how many you bought and how much longer buyers take, and a fuller message in the Messenger, including when listing it would carry no wait. Enough to put off flipping, not to stall a sale.
- A modded item a trader sells could be priced far under that trader's price, as its mod's own prices are only a guess: Eco's M1921 Thompson was 8.7k with its drum on the flea, while Prapor sells it at level 1 for 12k. A modded item a trader sells (guns, parts, ammo, gear; not Fence) is now worth at least 95% of the cheapest trader offer of it, as base-game items are, still capped at what 9 in 10 base-game items of its kind cost so a mod's trader asking silly money doesn't carry over. About 490 items with the test mods came up, mostly cheap parts and ammo a mod priced at a few hundred roubles (the Thompson is now 10.2k).
- The other way round, a modded item could be priced far over what a trader sells it for: Artem's Ops-Core SF High Cut helmets were about 164k on the flea (100k worn) while Artem sells them new for 65k. A modded item a trader sells is now worth at most what base-game items of its kind go for on the flea next to their trader price (1-2x): that helmet is now about 68k, and Artem's Black Hat 3k instead of 18.5k. About 200 modded items came down. Their parts, like an armour's soft inserts, keep their own price.
- On a fresh install, or after deleting `configs/weapons.jsonc`, the Weapons settings were all ignored and saving the Weapons tab did nothing: the file Better Flea wrote out had a missing comma, so it couldn't be read ("Could not read 'configs\weapons.jsonc', using defaults"). Fixed.
- Turning off **BSG's banned items** also let on the items mods keep off the flea themselves. It now lifts only the game's own bans (WTT ContentBackport's items count as the game's). To let a mod's banned items on, allow them under **Mod items** on the Flea tab.
- Turning off **BSG's banned items** let SPT list those items, but each still said it couldn't go on the flea: the game wouldn't let you list one, and it showed as flea banned (the game, the Better Flea plugin's icon, Price Index). Those items can now be listed too, and so can a helmet whose built-in insert was banned (the Champion's helmet). Quest items stay off, and so do mods' own bans unless you allow them under **Mod items**, and things nobody can sell anywhere: money, dogtags, secure containers, armbands, and anything the real game doesn't trade at all (prestige and Arena rewards). Restart the game after changing it.
- The developer's balaclava and SPT's other test and unreleased items (54, the ones SPT keeps out of the game) could be listed by a player who had one. They can't now.
- With **BSG's banned items** off, every server start read all other mods' files to find which mod each banned item came from, which can take up to 30 seconds with a lot of mods. It no longer does; only the **Mod items** settings and **Modded attachments** with a mod switched off need it.
- NPC sellers undercutting your listing now count everything in it (plates, inserts) when checking they aren't going under what a trader pays.
- SVM showed under **Mod items** as a mod with banned items: those were its pockets, which can never be on the flea. Only items the flea could have are counted now. Startup steps also guard against a fault with another mod's items, logging a warning instead of stopping the server.
- The AK-545 Mk.3 handguard was priced at about 81k, so an AK-545 with it sold or quick-sold far over its worth. It has only a handful of offers on the live flea, and their average was a few unsold high offers. Now 45k, about what the cheapest offers go for.
- Niche items were priced off a few silly listings, the same way as that handguard. Items that are rarely listed now go by their cheapest offers, not the average of what's sitting unsold. Weapons and weapon parts that are rarely listed are also kept close to what traders say they're worth. A stock part that comes on a gun a trader sells is worth no more than its share of that gun. About 1,000 items came down: an HK USP trigger was 30k and is now about 1.2k, a Vityaz metal skeleton stock 10k and now 3.6k, an AR-15 Soyuz-TM buffer tube 84k and now 2.9k. Well-traded items, ammo and flea-banned items are unchanged. Some guns cost a little more on their own, as their parts cost less.
- Glasses, a helmet or armour with nothing on it, or a gun with no parts, listed on its own never sold: the buyers skip anything with durability, and the sale roll left every single item to them. These now sell like other guns and armour: a few minutes at the normal price (longer the dearer it is), seconds when listed well under it.
- A gun, armour or anything else listed at a fair price (up to 5% over normal) now always sells in the end. These got one chance at a buyer when listed, so one at the normal price with a cheaper one listed alongside it sold only about a third of the time, and the rest sat until they expired. One that misses now gets another chance every few minutes to an hour, longer the dearer it is. Dearer offers get them too (see the overpriced offers fix above).
- A rare or very rare item priced 10% or more under normal (a quick sell) now sells at the buyer timer you set, like anything else, instead of waiting minutes. At a fair price it still takes a few minutes to find a buyer, and that wait now follows the buyer timer too (a slower timer, a longer wait).
- Modded items' prices make more sense. Better Flea used to scale a modded item's own flea price, so a mod that set it too high or too low passed that straight on: the JSOC GFR-X (listed by its mod at 10 times its handbook price) came out at 279k on its own, an M249 at 564k, a pistol grip at 54k, while parts a mod priced at just their handbook price came out far too cheap. Now each modded item is estimated from both its flea price and its handbook price, the one nearer what that kind of item costs in the base game is used, and it's never dearer than 9 in 10 base-game items of its kind (a mod that prices both high, like JSOC's 168k GFR-X upper receiver, now 49k). Tested with Eco's Attachment Emporium, WTT Armory and WTT Artem: half their items keep their price, and the odd ones come into line (the M249 at 362k, the pistol grip at 5.6k, a 16M item case at 1.6M).
- With a mod whose guns list parts from another mod that isn't installed (JSOC, for one), the server log filled with red "Could not add ... it does not exist in the item database!" errors at startup, and an offer could carry the missing part. Missing parts are now left off builds and offers.
- Other sellers' guns could come with a part that can't be on the flea: SPT's "M4A1 2017 New year" build has a PMAG D-60. Such parts now come off, and a named build that has one isn't listed.
- Modded attachments turned up on other sellers' gun builds about half as often as base-game ones that fit as well, because a part no trader sells counted as hard to get, and mods rarely add traders. They now count as easy to get. Modded scopes and dots also get the middle rating of base-game optics of their kind (a bit more if dearer, less if cheaper) instead of a low one. The usual rules still apply: zoom, the kind of gun, stats and price.
- The settings page rounded times to whole minutes or hours when their default was a whole number, so a wait under a minute couldn't be set. Part of a minute works now (0.5 = 30 seconds).
- Other sellers' guns could carry modded parts their mod marks as not sellable on the flea. They don't now. A part a gun needs to work is the exception when nothing that fits it can be on the flea (Eco's AK-105 Kochevnik only takes flea-banned grips), so those guns still work; Bans tab bans still count. Some mods mark parts a gun needs (WTT's FN F2000 top rail, so it never gets a scope): **Allow flea-banned modded parts** (Weapons tab, Modded attachments) lets builds use them.
- An item that one mod adds and another mod lists in its slots (JSOC listing Eco's parts) could be counted as the second mod's, so banning a mod's items on the Bans tab could miss some of them. An item now belongs to the mod that defines it.
- Modded guns whose scope has to go on a rail or iron sight that its mod made by copying a red dot (Eco's Bushmaster M17S: rear sight, then a picatinny rail, then the scope) never got a scope: Better Flea took the rail for the optic itself. A modded "optic" the game's handbook files under Mounts or Iron sights is now treated as a mount, and a slot that takes one counts as a place for a scope. Modded rifles now get optics as often as base-game ones.

## 2.3.1

**Changes**
- Flip penalty: the longest extra wait after buying lots of one item is 30 minutes (was 90). Left at 90 it moves to 30 once; a value you changed is kept.
- Ammo buyers also take 150 or 180 rounds at once (enough for a raid's worth of mags), not only 30, 60, 90, 120, 200 or the whole stack.

**Fixes**
- Flip penalty: only the items you bought wait now. Before, buying 11 wires held up every wire you listed, even ones you had for days. Items that stack, like ammo, still go by type, since a stack can be split or merged.

## 2.3.0

**New**
- Item lookup shows **Actual value**: what a new one sells for on the flea with every setting applied (the price multiplier, marked key multiplier, drift, Wipe Cycle and price floor). The base price above it is before any of those. SPT's own price is only shown when live prices change it.
- Item lookup has a **Refresh** button to get the item's prices again.
- **Better Flea pricing** (Economy tab, on by default): every base-game item starts from Better Flea's own fixed price instead of SPT's. It's built from a year of real PvP and PvE flea price history and trader prices, with junk listings and joke prices worked out, and it doesn't move: levels, multipliers, demand, drift and the Wipe Cycle still go on top. Think of it as a more reliable handbook. Modded items are estimated from similar base-game items (**Estimate modded items**), and the newer items WTT ContentBackport adds get Better Flea's price too (**WTT ContentBackport items**, on by default), and traders pay you what they do in the live game (**Live trader prices**, on by default: Therapist pays 51% of an item's base price instead of SPT's 63%, Fence 24% instead of 40%; a trader whose prices another mod like SVM has changed keeps that mod's prices). Live prices aren't used while it's on. How it's built is in the repo's Research folder.
- The settings page's Home tab recommends Price Index (item prices in game) and Flogger (quick sell), client mods that read Better Flea's own prices.
- Other mods can ask the server for an item's actual flea value (what Better Flea would sell it for). Price Index uses this to show Better Flea's prices. The README's "For mod developers" section explains how.
- **Undercutting sellers:** list something as the cheapest offer up and now and then another seller lists just under it a few minutes later (a rouble under, or down to a round number) and takes most of your buyers. The dearer your offer, the likelier: about 1 in 3 at the normal price, most of the time when overpriced. List well under the normal price and it sells before anyone bothers. Settings on the Selling tab (Undercutting sellers).
- **Supply and demand:** buy up an item and its next offers get dearer for a while (2% per offer bought, up to 30%, half of it gone after an hour). Sell a lot of one item and now and then its price drops a little (only what actually sells counts, so listing and pulling offers can't crash a price). A rise from buying never raises what your own listing is judged against, so buying an item up and selling it at the raised price doesn't pay. Settings on the Prices tab (Supply and demand).

**Changes**
- Gun prices: a gun's attachments are now worth what they sell for on their own (their flea price), so buying a gun and selling its parts one by one no longer makes money, and a gun with a Vudu on it costs about a Vudu more. Only the gun itself still goes by trader prices. Guns that are hard to unlock at a trader keep some of their flea price, since few players can buy them there. Each unlock is scored by how hard it really is: the quest it's locked behind (its level lock, every quest before it, PMC and boss kills, hard maps, found-in-raid hand-ins, skills) or a hidden trader like the BTR Driver or Lightkeeper. Very hard unlocks keep 90% of the gap between trader and flea price, hard ones half, medium ones a fifth, easy ones none. Loyalty 4 guns keep at least half and loyalty 3 guns a fifth. Guns locked behind event quests SPT never gives keep their full flea price, and a gun sold more easily somewhere else is priced by that. Modded quests and traders are scored the same way. All of it can be changed on the Prices tab (Gun prices); turn off **Parts at their flea price** to value attachments by trader prices too. Thanks to the Forge user who suggested it.
- Offers are priced to the rouble, not in whole-percent steps, so a list no longer has a dozen offers at exactly the same price, and now and then a seller lists a rouble under another the way people undercut. About 1 offer in 5 is an easy number to type instead, like 80,000, 79,999, 81,111 or 8,250, never more than 4% off its price (**Easy round prices** chance on the Prices tab, Sellers).
- Good deals are rare now, so you can't open the flea, buy something and sell it on for a profit whenever you like. SPT puts every offer anywhere from 20% under to 20% over normal, which left a 20% deal at the top of nearly every item's list; ordinary offers now go from 4% under to 15% over (**Price spread** on the Prices tab). Quick sells went from 3% of offers at 15-35% off to 0.4% at 10-25% off, gun build deals from 1 in 10 at 15-30% off to 1 in 20 at 20-35% off, plus a rarer **steal** (1 in 100 builds at 40-60% off, never below what traders pay for the parts plus 10%), and fair packs are 3-10% under the single offers instead of 8-20%. The deals that are left don't sit there: one 10% or more under normal is bought by someone else within 1-6 minutes of going up, so you have to be quick. New: now and then (about 1 in 150) someone lists a scoped gun build as if the scope weren't on it.
- Selling: buyers go down the list, like a real market. For the item you have open and every item you've listed, buyers keep turning up and buy from the top of the list: mostly the cheapest offer, sometimes one of the next few (nobody picks a pack or a barter first), if the price is one people pay. Refresh and the top offers shrink and go; yours sells once it's one of the cheapest. How busy an item is goes by what it is: its price, how rare it is and how many hideout builds, crafts and quests want it. Wires trade every few seconds, a LEDX every few minutes. Buyers mostly take one to three, so a stack counts down. Your offer at the top of the list at a fair price (at most 5% over normal) always sells within two minutes, whatever the item; much quicker for busy items. Items with uses (keys, meds, fuel) are compared with offers in the same condition, and wait a bit longer unless they're well under those. A bought offer is replaced by a new seller a few minutes later, not the moment you refresh. Guns and anything with durability (armour, helmets) are judged on their own, and so are packs: at the normal price they take 5-20 minutes to sell (longer for dear ones; a 500,000 gun about 10-45), never straight away; well under normal they go within a minute or two. Rare items wait a few minutes for their first buyer too (very rare ones 3-8), unless they're 15% or more under normal. The average price the game shows when you list is now Better Flea's normal price (it was the average of the offers up, about 5% over normal), so listing at the average is a fair price. Settings on the Selling tab (Buyers).
- Selling: buyers take what people actually buy at once, and come less often after each sale. A pile of one item sells a bit at a time: list 10 bundles of wires and maybe 2 go in the first while. Ammo goes in round lots (30, 60, 120, 200 or the whole stack), and a big stack usually sells most of the way.
- Selling: an offer now needs to be priced at the market to sell. Up to the normal price it sells as before; over it, fewer buyers bite, and past 15% over nobody does (was 30%, and anything up to 5% over sold like a normal one). If another seller already has the same item cheaper, only about a third of the buyers are left for yours, unless yours is well under the normal price.
- Selling: an offer with a low chance to sell (priced over normal) that does sell now finds its buyer any time up to 4 hours after listing, later on average the lower the chance. Before, it sold within the first hour or two or not at all. Setting **Slow sales: up to** on the Selling tab (Sale speed).
- Every gun gets 5-15 near-stock offers on top of the rest: the factory gun as it comes, now and then with a cheap red dot or holo added or no magazine, nothing else. Listed 3-15% under their value. Most are as new (someone selling on a drop, reward or raid find): 60% at full durability, the rest a few points under, 15 at most, never a lowered max.
- Players' saved builds turn up as other sellers' offers far less often (0.3% of a gun's offers, was 5%), and the same copied build (saved, meta or looted) isn't listed again for half an hour. Four of your own build on one list gave it away.
- Other sellers' flea ratings are higher: most are in double digits and about one in ten is in triple digits. Before, nearly half were under 1. Only the odd seller new to the flea is under 1 now.
- Settings still at an old default (quick sells, build deals, how fast deals sell, the most over normal an offer sells at) move to the new default once. Ones you changed are left alone.
- Gun prices: a worn gun is now worth less as a whole. Before, SPT's condition cut only applied to the receiver, so a worn gun with costly parts was barely cheaper. Now a gun at 70% durability is worth 70% of a new one, and at half durability half. Advanced setting **Value at half durability** on the Prices tab (Gun prices) changes how steep this is; 100 turns it off.

**Fixes**
- Items worth less than their handbook price were listed at about their handbook price (an LEDX at 970k when it's worth about 660k). SPT counted the BTR Driver, Lightkeeper and the Storyteller, who take no cut, as paying the full handbook price for everything, even what they don't buy. Only traders that buy an item count now.
- Live prices: an item whose live price was far from SPT's own kept SPT's price, even when SPT's was the wrong one. An FN SCAR-H X-17 stayed at 275k (it sells for 17k), so X-17 builds listed at 400k, and on PvE the M4A1 and AKM kept 133k. A live price far from SPT's is now kept if the handbook agrees with it.
- Item lookup priced a gun as the bare gun item (an M4A1 at 17k), not as a gun anyone would buy. It now shows the default build's value, and says when a live price was ignored instead of "the real flea doesn't sell it".
- "Normal" prices now match what SPT actually prices an offer at. SPT caps a weapon mod or electronic whose flea price is silly next to its handbook price (common with modded items), and never prices under what a trader pays; Better Flea's normal price didn't, so a modded muzzle with a 1.4M flea price and 42k offers counted as a 97% off deal. Other players were buying hundreds of these "deals" every few minutes, and a player could list one for far over its worth and have it sell as "normal".
- Gun offers are now always priced from what the gun is worth (its parts and condition): other sellers list them from 12% under to their value, a bit under as a rule (a bot's build isn't really worth full price), so relisting a bought gun at its value earns about what the listing fee takes (deals still turn up now and then). Guns drift with the market too, at 40% of a loose item's swing. Settings on the Prices tab (Gun prices). SPT's own price for a build could come out a third over its worth (most ASh-12 offers sat at 1.4-1.6 times their value) or next to nothing, and Better Flea only corrected it when it was too high in some cases.
- Ordinary gun offers listed 10-15% under their value counted as deals and were bought by someone else within minutes. Only a gun cheaper than the lowest normal gun offer (16% under by default) counts as a deal now.
- Gun offers in dollars or euros showed the rouble price as the dollar or euro amount (a 227k gun listed at 226,994 $).
- Startup no longer reads every server mod's files unless a mod ban is set (Mod items on the Bans tab). On servers with many big mods this could hold up loading for a long time. When it does read them, a mod whose files are too big or slow to read (over 20,000 files, 512 MB or 10 seconds), or can't be read at all, is skipped with a warning in the server log and shown as **Failed to load** on the Bans tab; its items can still be banned one by one or by type. Folder links inside mods are skipped.
- The red Flea banned icon now also shows on items the game itself won't let you list (the Death Shadow mask, many ammo boxes and plates), not only on items Better Flea or SPT bans. Things nobody expects to list get no icon: money, quest items, dogtags, armbands and secure containers.
- Better Flea pricing needs no internet: its prices are built into the mod. Only Live prices fetch from tarkov.dev. If Live prices are on but tarkov.dev can't be reached and no prices were saved yet (first start offline), Better Flea pricing is used instead of SPT's own prices, a warning goes in the server log and the Economy tab says so, and it tries again every 10 minutes.

## 2.2.0

**New**
- **Item unlock levels (off by default):** some items can only be bought and sold from a certain level (the M4A1 from 25, a graphics card from 40). Like live, an item's inspect window says "Unlocks on flea market: X Level", flea categories show a lock with the level they open at, offers you can't buy yet show locked, and items you can't sell yet are greyed out when adding an offer. Uses the real game's level for every item, kept up to date from tarkov.dev when Live prices are on. A modded item unlocks with the real items of its kind that are worth about the same, so a strong modded stim needs the level the strongest real stims need. Pick the new **Live progression** flea style, or turn it on in the Bans tab; selling can be left unlocked. With Advanced settings on, you can set your own level for any item or whole category.
- The default flea style, Live-like, is now called **Balanced**. It's live-like but has no item unlock levels or Wipe Cycle; **Live progression** turns both on and is the style closest to the live flea.
- **Seller badges:** like the live flea, some sellers have an Edge of Darkness (20%) or Unheard (15%) badge, and very rarely a Developer, Sherpa or Emissary one. The shares are on the Market tab.
- The trader item lock now remembers trader purchases while it's off too (and flea purchases, for "Lock flea purchases too"), so turning it on mid-wipe also locks what was bought before. An item is forgotten once its owner no longer has it, so the list stays small.
- Item lookup on the read-only page, so everyone can look up an item's prices.
- The read-only page shows when live prices were last updated.
- The orange trader icon is now on by default, so players see it as soon as the server turns the trader item lock on. The red flea banned icon stays off by default. Both can be changed in the F12 menu. If you already have the plugin, your current setting is kept.

**Fixes**
- A seller's rating could change from one offer to the next. Each seller name now keeps the same rating and badge on every offer, even after a restart.
- An overpriced listing could still sell straight away. Armour with one plate was judged against offers with full plates, so a 1-plate Zhuk at a full-plate price sold. The normal price for your listing now goes by what's actually in it: the item, its plates and parts, and their condition. A listing more than 30% over that price (expensivePercent) never sells, gun builds included.
- With Live prices on, guns got far too high a base price (the AKS-74U at 76,000 while its offers were 15,000). tarkov.dev's average for a gun counts every build listed, so guns now use the day's low price. Live prices are fetched again once after updating.
- Players under the flea's level could see offers from players with an Edge of Darkness or other badge.
- The Bans tab could credit another mod's items to SVM ("Other 2"). An item now only goes to a mod when that mod clearly adds it, and mods whose only items can never be on the flea (SVM's pockets) aren't listed.
- Banning or always allowing a whole category picked from the Bans tab search did nothing. Categories now work there, as well as single items.
- Items you ban had no red flea icon, and a player without the plugin could still list them. They now get the icon, and the server refuses the listing.
- The Save and Discard buttons jumped down while "Saved" showed, and "Log out admin" dropped to a second line when "Unsaved changes" showed. Messages now show under the bar, and nothing in the top bar moves any more.
- The flea icon on an equipped gun sat on top of its durability bar. It now sits next to the gun's mastery level, as it does in the inspect window.
- The red and orange flea icons often only showed after an item was moved. They now show on every item as soon as the plugin hears from the server.
- The flea icon's tooltip now has its heading (Flea banned, Bought from trader) in bold.
- The add-offer screen gave the game's own wording for items it can't list ("This item can't be sold at the Flea Market.") next to Better Flea's. Every reason now reads the same way: "Flea banned - cannot be listed", "Bought from trader - cannot be listed", "Contains ... - cannot be listed".
- The read-only page's "Updated X ago" for live prices was easy to miss. It now has its own line.
- The trader item lock could miss a purchase (an STM-9 bought from Skier wasn't locked) when the game sent it together with another action that gave a warning.
- "Lock flea purchases too" never locked anything: it looked for the wrong kind of purchase.
- After saving bans, levels or other settings that don't remake the flea, items stopped filling up when opened, so most showed only a few offers (often 15) instead of their full count (30 or more, 60 for guns). Items fill up again as before.
- The toy gun's 20x1mm disks were listed by the stack. They now come one or two at a time, like signal flares.
- With WTT-Armory installed, the server console could fill with "Could not add ... to cache, it does not exist in the item database!". Its M700XL lists parts from a mod that isn't installed, and Better Flea asked SPT about them when building one for the flea. Parts that aren't installed are now skipped.
- Which plates armour gets went by a carrier's price in roubles (40k to 400k), so it stopped working when prices change (Live prices, a price multiplier, or SPT's own price changes). It now goes by how the carrier ranks against other carriers with their default plates.

## 2.1.1

**New**
- **Admin login for the settings page:** the first person to open the page makes an admin account, and changing settings needs that login. It replaces SPT's web login and works the same on the server PC and from any other PC. You stay logged in for 7 days, even through server restarts.
- Everyone else gets a read-only page: the flea's stats and charts, the biggest price movers, and whether Live prices and Wipe Cycle are on or off.
- Forgot the password? Delete `SPT_Runtime/user/mods/BetterFlea/data/admin.json` and restart the server, then make a new account. Your settings are kept.

**Fixes**
- SVM (Server Value Modifier) failed to start with Better Flea installed.

## 2.1.0

**New**
- **Settings page in your browser:** open `https://127.0.0.1:6969/betterflea` on the server PC, or click it under Mod Pages in the SPT launcher. Every setting has a short note, a reset button, and sliders or +/- buttons. Nothing changes until you press Save, then the config files are updated (notes kept) and the changes apply straight away, apart from the bans.
- **Search:** finds any setting and takes you straight to it (press / to search).
- **Flea styles:** Live-like (the default), Base SPT (Better Flea's changes off), Rough market, Overpriced, Flea sale, Chaos, Random and Low memory.
- **Home tab:** offers on the flea and server memory over the last few hours, who's selling, the biggest price movers and what's new in this version.
- **Ban a mod's items:** the Bans tab lists the server mods that add items. Ban everything a mod adds, or only some types (its guns, its backpacks...).
- **All flea prices:** one setting makes every offer from other sellers dearer or cheaper. Trader prices don't change. The Overpriced and Flea sale styles use it.
- **Live prices (off by default):** the real flea's 24 hour average from tarkov.dev as every item's base price, from Live, PvE or Season. Saved, so an outage changes nothing. Modded items are moved onto the same scale using similar base-game items (can be turned off). Real-game items that mods add back, like content backports, aren't counted as modded. Junk averages (an item listed at a few roubles) are ignored.
- **Wipe Cycle (experimental, off by default):** prices follow how far into the wipe the players online are, shaped by how real flea prices moved through a wipe: hideout and quest items, guns by type, ammo by penetration, armour by class, stims. The Economy tab shows what it's doing right now and can preview any level.
- Seller ratings grow with the players online: mostly low up to level 15, mostly high by level 40.
- Saving remakes the flea's generated offers straight away, so changes show without waiting for old offers to expire. Settings that need a restart say so at the top of the page.
- Advanced settings are tucked away behind a switch. Banned and allowed items can be searched for by name.
- Switch whole sections off, and export your settings to a file and import them again.
- Shows whether there's a newer release on GitHub.
- Uses SPT's own web login: opens straight away on the server PC, SPT admin accounts anywhere else. `configs\web.jsonc` can turn the page off.
- Debug logging can now be switched on and off without a restart.

**Fixes**
- With player listings turned off, the client plugin greys out the sell button and shows a small warning instead of the error that sends you back to the menu.
- The client plugin no longer stops checking the server after one failed check (a server restart while the game was open), so turning listings back on shows up again.
- The Low memory style really is low now: about a third of the offers at startup (lists still fill up when opened), and memory is handed back sooner after browsing.
- Turning packs off now puts back SPT's own pack settings, and offers can be as short as SPT's 6 minutes, so Base SPT matches plain SPT.
- Picking a flea style no longer resets your bans.
- With offer counts turned off, money for sale was still cut down to almost nothing.
## 2.0.0

**Updating from 1.x:** extract the new zip over the old one. Your `config.jsonc` settings are copied into the new `configs\` folder on the first start and the old file is deleted.

### Highlights
- **Guns are listed the way players sell them.** Stripped, stock, ground loot, found, budget, modded and meta builds, broken-down and gutted guns, and guns looted off scavs, bosses and guards. Proper optics in the right places, matching colours, sensible mags, lasers on the side rails, and wear to match the build.
- **Gun prices make sense.** Flea guns are priced against what traders sell the same parts for, so a stock gun is around or under the trader's price. Nothing can be bought on the flea and sold to a trader for profit.
- **Your own guns turn up.** Builds you save can be listed by "someone who copied it", and a gun you die with can be listed later by whoever killed you.
- **Armour comes with real plates.** Both, one or none, mostly class 4, some class 3 or mixed, side plates now and then, and every condition from mint to obliterated.
- **A living market.** Offers last up to 24 hours, good deals get bought by other players, overpriced ones sit there, and now and then something is "sold before you".
- **Sellers feel like players.** Flea ratings up to 300 (flippers selling several of an item are usually high), some sellers overprice, the odd quick sell, rare barter offers, packs that are mostly scams, and very rarely a silly 60-item pack.
- **Selling depends on your price.** Undercut and it's gone in under a minute, the normal price takes a few minutes, overpriced barely sells. Good gun builds still sell now and then even when dear.
- **3 times the offers with about the same server memory.** Most offers are only made when someone looks at the item, and old ones are trimmed as you move on.
- **Settings split into a `configs\` folder**, one file per part of the mod.

### Gun offers
- Gun builds by tier: stripped, stock, ground loot (factory gun, 100/100 or just under), found, budget, modded, broken and gutted. Cheap guns lean stripped and broken, dear guns lean modded.
- Meta builds: the best build of each gun worked out from its stats, or your own build saved with a name starting "Meta".
- Looted builds: guns exactly as SPT's scavs, bosses and guards carry them.
- Optics placed like players do: main sight on the top rail, backup red dots next to magnified scopes, sensible zoom for the gun type.
- Lasers and lights go on the side rails, almost never on top in front of the scope.
- Some guns have rounds in the mag, always ammo the gun fires.
- Build deals: some guns listed below what their parts are worth.
- More gun offers: at least 60 per gun (30 for superrare guns), and more stock and ground-loot guns.

### Other offers
- Armour and rigs get realistic plates and condition. Helmets, face shields, masks and visors get condition too.
- Face shields, visors and night vision on helmets are sometimes listed flipped down.
- Loose magazines are sometimes loaded: full, half, a single round, or a scam with one good round on top of cheap ones.
- Full meds sometimes come several to an offer (up to 6). Used meds are always one per offer.
- Small meds (Ibuprofen, splints) are sometimes nearly finished. Big surgical kits wear down evenly.
- Repair kits are often listed worn down.
- Some fuel cans are listed empty: mostly the cheapest fuel, some priced like a full can.
- Now and then a pile of grenades or a handful of the same stim.
- Packs: about 3 in 100 offers on barter items, food, meds and fuel. Most are scams.
- Barter offers: about 1 in 200 offers asks for barter items people actually have, worth a bit less than cash.
- Fixed offers showing as "available in 00:00:00" and greyed out.

### Market
- Offers last 6 to 24 hours, and each one is found partway through its time.
- Simulated buyers: good deals sell fast, overpriced ones hardly ever.
- "Sold before you" on guns and barter items now and then.
- Seller ratings up to 300.
- Price drift up to 20%, saved through restarts.
- Sellers who overprice, and the odd quick sell. Never under the price floor.

### Player selling
- Sale speed depends on your price against the normal price (replaces the flat 2 to 20 minute wait).
- Flip penalty purchases are saved through a restart.

### Memory and speed
- Offers made on demand: most items start with 15% of their offers and fill up when someone looks.
- Only your last 4 lists stay filled. Unwatched items are trimmed after 2 minutes, with a hard cap on extra offers.
- Faster flea searches and category counts.

### Modded items
- Items are handled by their type, stats and price rather than a list of names, so modded guns, attachments, optics, armour, meds and traders are picked up too.
- The server log lists the other mods found and what Better Flea worked out from them.

### Saved through restarts (`data\` folder)
- Lost guns waiting to be listed, and ones already listed.
- Recent purchases for the flip penalty.
- Price drift.
- Purchase locks (as before).

### Settings
- Settings are now in `configs\` (flea, listings, condition, weapons, armor, market, prices, selling, debug).
- The old `config.jsonc` is copied over automatically and deleted.
- A deleted settings file is written back on the next start.
- Unknown or misspelt settings are named in the server log.

### Changed defaults
- `listings.multiplier` 2 → 3.
- `purchaseLock` is now off by default.
- The plugin's item icons are now off by default. Turn them on in the F12 menu (BepInEx configuration manager) or in `BepInEx\config\com.fums.betterflea.client.cfg`.

### Removed
- `missingPartsChance` and `maxMissingParts`. Broken-down and gutted guns cover this now.

## 1.0.0
- First release.
