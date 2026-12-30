# Settings reference

[Back to the guide](README.md)

Every setting, tab by tab. Each tab is one file in `configs/`, and the names in `code` are the keys in that file, so
you can find a setting by searching for its key on the settings page or in the file. Defaults are what ships.

Chances run from 0 (never) to 1 (always): 0.25 is 25%. Percents are percents: 10 is 10%.

**Contents:** [Bans](#bans-tab) · [Listings](#listings-tab) · [Condition](#condition-tab) · [Weapons](#weapons-tab) ·
[Armour](#armour-tab) · [Market](#market-tab) · [Prices](#prices-tab) · [Selling](#selling-tab) ·
[Economy](#economy-tab) · [Debug](#debug-tab) · [Web](#web)

---

## Bans tab

`configs/flea.jsonc`. What can be bought and sold on the flea. **Bans need a server restart, and a game restart for
players**, because the game reads which items can be sold only when it starts.

| Setting | Default | What it does |
|---|---|---|
| `enableBsgBlacklist` | on | Keep BSG's own flea bans (M995, Bitcoins, LEDX and so on). Off lifts them so they can be listed and bought. Some things stay off whatever you pick: quest items, money, dogtags, secure containers, armbands, SPT's dev and test items, and anything the real game can't trade at all. Mods' own bans stay too, unless you allow them under Base game and mods. |
| `bannedCategories` | all off | Take a whole kind of item off the flea: guns, throwables, melee, rounds, ammo boxes, magazines, sights, suppressors, other weapon parts, body armour, armoured rigs, chest rigs, backpacks, plates, headwear, helmet parts, face covers, eyewear, headphones, armbands, containers, mechanical keys, marked keys, keycards, medkits, bandages and splints, painkillers, stims, food and drink, barter items, info items, maps, posters, special equipment. Each item is in exactly one of these. |
| `bannedItems` | none | Single items (or SPT category ids) that are never on the flea. Search by name on the page. |
| `allowedItems` | none | Single items that are always on the flea, even when their kind is banned above. "Ban all guns except the Mosin" is a banned category plus one allowed item. |
| `sellBannedItems` | none | Items (or SPT category ids) players can buy on the flea but not sell there. Beats `allowedItems`, so a BSG-banned item in both is buy-only. Applies straight away, no restart. |
| `buyBannedItems` | none | Items (or SPT category ids) players can sell on the flea but nobody can buy there: trader, generated and other players' offers are hidden (a seller still sees their own). Applies straight away, no restart. |
| `bannedModItems` | none | **Base game and mods**: ban the base game's items or what another server mod adds, everything (`["all"]`) or some kinds (`["weapons.guns"]`), by list: `"Vanilla"` for the base game, or the mod's name. The page lists the base game first, then one card per mod that adds items. Open a list, then a category, then its items. |
| `allowedModItems` | none | The other way round: let on the flea items the game or a mod itself keeps off it. Everything, or some kinds. For the base game this never lets on quest items, money, dogtags, secure containers, armbands or what the real game can't trade; allow one of those on its own if you want it. |
| `modItemOverrides` | none | One item at a time, from the same tree: `"ban"` or `"allow"` by item id, under its list (`{ "Vanilla": { "<id>": "ban" } }`). An item beats its category, and a category beats the whole list. "Allow" also beats the game's or the mod's own ban. A list, category or item changed from its default shows in green with a dot, also while it's closed. |
| `itemUnlockLevels` | on | SPT 5.0. The game's own item unlock levels: some items can only be bought and sold from a set level (the M4A1 from 25, a graphics card from 40). Modded items go by their handbook category. Off: every item opens with the flea. Players see a change the next time they log in. See [Item unlock levels](14-unlock-levels.md). |
| `unlockLevels` | none | SPT 5.0. **Unlock level by category**: your own level for a flea category or an item, instead of the game's (`{ "5b5f78fc86f77409407a7f90": 30 }` = assault rifles from 30). The nearest one to the item wins. The page lists every category with its level now. Needs `itemUnlockLevels` on. Works on the server straight away; players see it after restarting the game. |
| `levelLock.enabled` | off | SPT 4.1. Item unlock levels, like live: some items can only be bought and sold from a set level (the M4A1 from 25, a graphics card from 40). The real game's levels. With the plugin, items show their level when inspected and flea categories show a lock. |
| `levelLock.allowSellingBelowLevel` | off | SPT 4.1. Let players list items they can't buy yet. |
| `levelLock.moddedItems` | on | SPT 4.1. Modded items unlock with the base-game items of their kind worth about the same. A strong modded stim needs the level the strongest real stims need. |
| `levelLock.levels` | none | SPT 4.1. Your own levels by item or category id. `0` = no level. An item's own level beats its category's. Advanced. |

**Recipes**
- *Hardcore, no guns or armour on the flea:* ban `weapons.guns`, `gear.bodyArmor`, `gear.armoredRigs`.
- *Only one gun allowed:* ban `weapons.guns`, then add that gun to allowed items.
- *A mod's items are too strong to buy:* Base game and mods, that mod's card, Ban all. Or open a category and ban only that.
- *A mod keeps its own items off the flea and you want them on:* Base game and mods, that mod's card, Allow all.
- *No guns but one:* Base game, Guns, Ban; then open Guns and set that gun to Allow.
- *One base-game item off the flea:* Base game, its category, that item, Ban.

---

## Listings tab

`configs/listings.jsonc`. How many offers the server makes, how many items each holds, and which currency it asks
for. Only generated offers; players' own are untouched.

### How many offers

| Setting | Default | What it does |
|---|---|---|
| `listings.enabled` | on | Off = SPT's own counts (7 to 30 offers per item). |
| `listings.multiplier` | 1.5 | Offers per item. 1 = about as many as on live, 1.5 = half as many again (a fuller flea), 0 = no generated offers (traders only), 10 at most. |
| `listings.popularitySpread` | 0.6 | How uneven the counts are from item to item. 0 = even, 1 = some items have piles of offers and others one or two. |
| `listings.itemPatterns` | true | Each item as on the live PvE flea: how many offers it has, how often it's used and how much is left, and how often several go up in one offer. Items the capture didn't see, or off: the settings here and in condition.jsonc decide. |
| `listings.currencyMultiplier` | 0.02 | Offers selling money itself (dollars, euros). Live almost never has these. 0 = none. |
| `listings.categoryMultipliers` | set for most kinds | More or fewer for a kind of item, on top of everything. Gun parts 0.34, guns 1.15, barter items 1.92, medkits 2.6: what the live flea has, with `itemPatterns` on. |
| `listings.minimumOffers` | all 8, guns 20 | The fewest offers a kind gets, whatever the multipliers say. |
| `listings.superrareMinimumOffers` | all 3 | Used instead of the minimum for superrare items, so they stay rare. |
| `listings.rarityMultipliers` | common 0.8, rare 1, superrare 1.25 | More or fewer by rarity. Live, what's worth more gets listed more. |

### Offers made on demand (memory)

Making every offer up front would take far more memory. Better Flea makes a share at startup and the rest
when a player opens a category or searches. Players see the same flea either way.

| Setting | Default | What it does |
|---|---|---|
| `listings.onDemand.enabled` | on | Off = every offer made at startup. Needs a restart. |
| `startShare` | 0.15 | Share of each item's offers made at startup. |
| `minStartOffers` | 3 | Every item starts with at least this many. |
| `keepPages` | 4 | Only the last this many lists you opened stay filled. |
| `keepSeconds` | 120 | An item nobody has looked at for this long goes back to its start share. |
| `maxExtraOffers` | 15000 | The most on-demand offers at once. Past it, the longest-unseen items go back first. |
| `maxItemsPerSearch` | 400 | A search over more items than this (a whole top category) shows what's there without filling it all. |

### Items per offer

How many of an item one offer holds, as on the live flea. `single` is the chance of just one; the
rest run up to `max`, and a lower `falloff` makes big amounts rarer.

| Setting | Default | What it does |
|---|---|---|
| `itemsPerOffer.enabled` | on | Off = SPT's own amounts. |
| `armoredRigsSingle` | on | Armoured rigs always one per offer. |
| `bulk` | single 0.4, up to 35, falloff 0.8 | Common small barter items: bulbs, wires, bolts. Falloff: lower = more single-item offers. |
| `stock` | single 0.5, up to 12, falloff 0.8 | Rare small barter items, common meds, food, weapon parts. |
| `few` | single 0.75, up to 10, falloff 0.7 | Very rare or big items and all gear: GPUs, LEDX, rigs. |
| `signalFlares` | up to 2 | Signal flares and toy gun disks. |
| `ammoBoxes` | single 0.7, up to 8 | Ammo boxes. |
| `magazines` | single 0.3, up to 10 | Empty magazines: usually several, often 5 or 10. Superrare ones count as rare and big. |
| `ammoRounds` | typical 115, spread 2.1, up to 25,000 | Loose rounds: half the offers have fewer than typical. Spread 0 = all alike, 2 = from a handful to thousands. |
| `hoards` | 7%, 10 to 150 | A big pile of something small: magazines, barter goods, parts. |
| `ammoDumps` | off, 600 to 2000 | An extra chance of a heap of rounds. |
| `grenadeWeights` | 19, 10, 8, 6, 10, ... | Chance weights for 1, 2, 3... grenades per offer. |
| `fullMedWeights` | 45, 14, 8, 5, 11, ... | Chance weights for 1, 2, 3... full meds, food or drinks per offer. |
| `grenadeBulk`, `stimBulk`, `stimBatch` | 42%, 45%, 15% | a pile of grenades, a handful of one stim, or a whole stored batch. |
| `fullStacks` | 12% | Now and then a big stack of full meds, food or drinks (an IFAK x30). |
| `stockGunStacks` | 12% | Factory guns as found, several to an offer (a boss farmer's haul). |
| `helmetStacks` | 5% | Easy-to-get helmets at full durability, several to an offer. |
| `traderGunStacks` | 2% | A trader's gun bought to flip, at 100/100, several to an offer. |

### Currency

`offerCurrency`: roubles 96.8, dollars 2.4, euros 0.8. Only the ratios matter. SPT's own is 78 / 14 / 8. 0 = never.

---

## Condition tab

`configs/condition.jsonc`. Partly used keys, meds, food, fuel, repair kits and guns. (Armour is on the Armour tab.)
Less left means cheaper. See [Armour and condition](05-armour-and-condition.md) for how the price follows condition.

| Setting | Default | What it does |
|---|---|---|
| `fullCondition` | off | Everything on the flea is at full condition: guns, armour, plates and helmets undamaged, keys, meds, food, fuel and repair kits full. Builds and missing parts stay random. Guns you lost, and what players and traders list, keep their wear. While it's on, the settings below and the damage ones on the Armour tab do nothing. |

### Keys

| Setting | Mechanical | Marked | Keycards | What it does |
|---|---|---|---|---|
| `usedChance` | 0.3 | 0.88 | 0.4 | Share of offers that are partly used. |
| `usesLeftFalloff` | 0.7 | 0.6 | 0.9 | Under 1 = more keys with few uses left. 1 = any number left. Over 1 = most only a few uses down. |
| `oneUsePricePercent` | 25 | 40 | 20 | A key with one use left costs this % of a new one. |
| `usedChanceByRarity` | common 0.5, rare 1, superrare 2 | | | Mechanical keys: used chance by rarity. Cheap keys are bought for one quest and sold on unused. |
| `oneDownChance` | | 0.1 | | Marked keys used once and sold on (9/10). |

### Meds, food, fuel and repair kits

| Setting | Meds | Food | Fuel | Repair kits | What it does |
|---|---|---|---|---|---|
| `usedChance` | 0.15 | 0.08 | 0.5 | 0.55 | Share of offers that are partly used. |
| `lowAmountBias` | 1.3 | 1.3 | 1.5 | 2 | 1 = any amount left. Higher = more that are low. Never under about 15% left. |
| `usedPricePercent` | 100 | 95 | 80 | 100 | A used one's price, in % of a full one. |
| `amountPriceWeight` | 1 | 0.05 | 0.67 | 1 | How much the amount left counts on top. 0 = a used one costs the same whatever is left; 1 = the price follows the amount. `100` and `1` together are SPT's own way. |
| `emptyChance` | | | 0.06 | | Fuel cans listed empty... |
| `emptyScamChance` | | | 0.3 | | ...and the share of those priced like a full can. |

The defaults follow the live flea of December 2026: an empty fuel can asks about a quarter of a full one and a half-full
one about half, meds go by what's left, and food and drink hardly drop. They also set what your own used items are worth.

### Guns

| Setting | Default | What it does |
|---|---|---|
| `wornChanceByRarity` | common 0.9, rare 0.65, superrare 0.35 | Share of guns a little below max. |
| `maxWear` | 40 | How far below max a worn gun can be. Most are only a few points down. |
| `lowMaxChance` | 0.75 | Share of worn guns whose max was lowered by repairs. |
| `lowMaxMin`, `lowMaxMax` | 85 to 99 | The lowered max, mostly near the top. |
| `repairBuffChance` | 0.13 | A repaired gun now and then has a repair kit bonus (the gold background). |
| `bossGunGroundShare` | 0.6 | Boss-only guns (M60E6, PKP, Mk 43, AK-50): share listed as found, factory gun at 97-100/100. |
| `bossGunWear` | 0.15 | How worn the rest are. |
| `wearByBuild` | meta 0.5 ... broken 2.0 | How worn each build tier is. Broken-down and stripped guns had a hard life; meta builds were looked after. |

---

## Weapons tab

`configs/weapons.jsonc`. How gun offers are built. The full story is in [Guns and attachments](04-guns-and-attachments.md).

### Builds

| Setting | Default | What it does |
|---|---|---|
| `presets.showCustomBuilds` | on | Custom builds can be listed, not only SPT's default builds. |
| `customBuildChance` | 0.15 | Share of custom builds kept, so they stay rare. |
| `randomBuildChance` | 1.0 | Share of guns listed as one of Better Flea's build tiers. The rest are SPT's factory builds. |
| Tiers: `stripped`, `stock`, `found`, `modded`, `broken`, `gutted`, `budget`, `ground` | see file | Each gun offer is one tier, picked by `weight` for cheap guns and `dearWeight` for dear ones. Each tier has chances for each kind of part (`scope`, `suppressor`, `muzzle`, `grip`, `stock`, `magazine`, `other`), `factory` (chance a part is the factory one), `barrelSwap`, `stripMin`/`stripMax` (parts sold off before listing), `statFocus` (how much the build cares about good parts), `colourMatch`, `bestOf` (builds tried, best kept) and `goodMagazineChance`. |
| `loadedMagazineChance` | 0.45 | Chance a listed gun has some rounds in its mag. |
| `buildStyles` | ergo 0.45, hybrid 0.4, recoil 0.15 | What builds aim for. |
| `metaBuildChance` | 0.3 | Share of modded listings that are the gun's meta build, copied part for part. Save a build in the game's Builds screen with a name starting "Meta" and that exact build is used. |
| `lootedBuildChance` | 0.2 | Share of found listings that are a gun as a scav, boss or guard carries it. |
| `buildDealChance` | 0.05 | Share of built guns (and plated armour) listed as a deal, 20-35% under their parts. Never under what traders pay for the parts plus 10%. |
| `buildStealChance` | 0.01 | A rarer, deeper deal, 40-60% off. |
| `nearStockMin`, `nearStockMax` | 1 to 4 | Extra near-stock offers per gun: the factory gun, now and then with a cheap red dot. |
| `forgotScopeChance` | 0.007 | A scoped build listed as if the scope weren't on it. |
| `brokenMaxParts`, `brokenPriceBias` | 3, 2 | Broken-down guns: most main parts off, and how much they lean to cheap guns. |
| `maxTacticalDevices` ... `emptyRingsChance` | see file | Lights and lasers, empty mounts left after a scope was sold, scope rings on rifles with no optic. |
| `backupSightChance` | 0.25 | A 3x+ scope also gets a small backup red dot. |
| `tanBuildChance` | 0.15 | Chance a build is tan. Otherwise the first coloured part sets the colour. |
| `maxAttachmentDepth` | 5 | How deep parts nest. An AR needs 5 for a scope on a handguard rail. |

### Players' own guns

| Setting | Default | What it does |
|---|---|---|
| `playerGuns.savedBuildChance` | 0.003 | Share of a gun's offers that are one of the players' saved builds of it. An easter egg. |
| `lostGunChance` | 0.35 | Chance a gun you die with turns up on the flea... |
| `lostGunMinMinutes`, `lostGunMaxMinutes` | 5 to 30 | ...this long after the raid... |
| `killerAsSeller` | on | ...listed under your killer's name. |
| `scopeStripChance`, `suppressorStripChance` | 0.3, 0.25 | Chance the scope or suppressor was sold off first. |

### Modded attachments

| Setting | Default | What it does |
|---|---|---|
| `moddedParts.percent` | 100 | How often a modded part is picked against a base-game part that fits as well. 0 = never. |
| `disabledMods` | none | Mods whose parts stay off builds. Still used where nothing else fits a part the gun needs. |
| `allowFleaBannedParts` | off | Let modded parts their mod bans from the flea go on builds. Some mods ban parts a gun needs (WTT's F2000 top rail: no scope without it). |

---

## Armour tab

`configs/armor.jsonc`. Plates and condition for armour, rigs, helmets and their parts. Replaces SPT's own random
plate removal.

| Setting | Default | What it does |
|---|---|---|
| `enabled` | on | Off = SPT's own plates and condition. |
| `plates` | both 0.31, front 0.1, back 0.02, none 0.57 | Which front and back plates armour comes with. Live, most armour is sold without plates. |
| `rigPlates`, `rigDamage` | none 0.81, both 0.17; 0.05 | The same for armoured rigs, and how often a rig, loose plate or face shield is wrecked against other armour. |
| `mixedClassChance` | 0.2 | One class 3 and one class 4 plate. |
| `class3Chance` | 0.15 | Both class 3 (old or budget kit). |
| `sidePlateChance` | 0.28 | Armour that takes side plates has them. |
| `bestKitChance` | 0.05 | Class 4 front and back plus class 6 sides, all mint. The dearest there is. |
| `flippedDownChance` | 0.3 | A face shield, visor or night vision listed flipped down. |
| `helmetAttachmentChance` | 0.2 | A helmet comes with something on it (not a face shield). |
| `noFaceShieldChance` | 0.25 | A helmet that normally has a face shield (Killa's) is listed without it, priced to match. |
| `noFaceShieldScamChance` | 0.1 | Of those, the share priced as if the face shield were still on. |
| `faceShieldChance` | 0.2 | A helmet that comes without a face shield (an Altyn, a Rys-T, a FAST) is listed with one that fits it. |
| `helmetDamage` | 0.65 | Helmets are rarely wrecked. 1 = as damaged as other armour. |
| `bossHelmetChance` | 0.25 | A helmet bosses wear sometimes comes off one: good max, low current. |
| `repairBuffChance` | 0.02 | A repaired piece now and then has a repair kit bonus. |
| `conditionByRarity` | see file | Mint, worn, destroyed (15-35% left with a good max) and obliterated (max worn down too), by rarity. About 1 in 4 is badly damaged, as on live. |

Class 5 and 6 front and back plates are flea-banned in this game version, so front and back plates on offers are class
3 or 4. Side plates can be class 5 or 6.

---

## Market tab

`configs/market.jsonc`. How the market behaves over time.

| Setting | Default | What it does |
|---|---|---|
| `offerExpiry.minMinutes`, `maxMinutes` | 360 to 7200 | Shortest and longest an offer is up. |
| `offerExpiry.hours` | 12 h | How long people list for, by weight. |
| `hoursPerExtraItem` | 3 | Live rule: 3 more hours per extra item (or full stack of rounds), up to 5 days. |
| `longStackMin`, `longChance` | 10, 0 | Extra chance a stack of 10 or more is up for days. |
| `freshness` | 20 | 1 = offers found anywhere in their time; higher = most only just listed, so few show the red "under 10 hours". |
| `simulatedSales.enabled` | on | Other players buy offers, which come off the market and are replaced. |
| `everyMinutes` | 5 | How often those buyers come round. |
| `normalSellChancePerHour` | 0.09 | An offer at the normal price sells within an hour this often (live: 9%). |
| `topSellChancePerHour` | 0.5 | The cheapest few offers of every item sell and are relisted this often, so the top of a list stays fresh. |
| `dealSpeedup` | 1.5 | A deal 20% under normal sells this many times as fast; 20% over, this many times slower. |
| `dealGoneMinMinutes`, `dealGoneMaxMinutes` | 10 to 90 | A deal 10% or more under normal is bought by someone else this soon. Spot it quickly. |
| `soldBeforeYouChance` | 0.05 | Buying a gun or barter item from another seller fails now and then: "sold before you". Never on trader offers. |
| `barterOffers.chance` | 0 | A seller wants items instead of money, items people actually carry. Offers under 20,000 stay money. |
| `barterOffers.valueMin`, `valueMax` | 0.85 to 0.97 | What the asked-for items are worth against the normal price. |
| `barterOffers.firOnly` | off | Other players' barter offers only take found in raid items as payment. Money always pays. |
| `barterOffers.firOnlyTraderBarters` | off | Needs `firOnly`. Trader barters only take found in raid items too, on the flea and on the trader's own screen. |
| `barterOffers.dogtagChance` | 0.25 | Share of barter offers that want PMC dogtags of a level or higher instead of items (mostly level 15 and up), as on live. 0 = never. |
| `barterOffers.dogtagMinRoubles` | 25000 | Only offers worth at least this ask for dogtags. |
| `regularSellers.enabled` | on | Sellers who stay around: regulars with high ratings, each dealing in one or two kinds of item and pricing them their own way. See [How the market works](12-market.md#regular-sellers). |
| `regularSellers.count`, `chance` | 30, 0.08 | How many regulars, and the share of the offers of what they deal in that are theirs. |
| `marketEvents.enabled` | off | Market events (the Chaos style turns it on): now and then part of the market moves for a few hours. See [How the market works](12-market.md#market-events). |
| `marketEvents.chancePerHour`, `maxActive` | 0.1, 2 | Chance per hour a new event starts (about one every ten hours), and the most at once. |
| `marketEvents.minHours`, `maxHours` | 3 to 10 | How long an event lasts. |
| `marketEvents.strength` | 1 | Size of the price swings: 0.5 = half, 2 = double. |
| `marketEvents.disabled` | none | Events that never happen, by id. The page has a switch for each. |
| `sellerRating` | see file | Ratings next to generated sellers. Everyday players up to 75, regulars (20%) up to 350, a few into the thousands (top 10,000), and new sellers (15%) near zero (-0.4 to 1). Unheard sellers run higher, plain accounts lower. |
| `sellerBadges` | EoD 0.22, Unheard 0.33, special 0.001 | Edition badges next to sellers' names. Each seller keeps its badge and rating on every offer. |
| `packs.chancePercent` | 0 | Several of an item you must buy together. |
| `packs.min`, `max` | 2 to 10 | Items in a pack. |
| `packs.scamChance` | 0.6 | Share of packs priced 2-25% over buying them one by one. Do the maths. |
| `packs.hugeChance` | 0.02 | A silly-sized pack (50 to 80). |

---

## Prices tab

`configs/prices.jsonc`. The prices of generated offers. Trader prices never change. The full pipeline is in
[How prices work](03-how-prices-work.md).

| Setting | Default | What it does |
|---|---|---|
| `priceMultiplier` | 1.0 | Every generated offer. 1.5 = 50% dearer. The simplest way to make the flea harder or easier. |
| `categoryMultipliers` | all 1 | **Prices by category**: every kind of item from the Bans tab with its own multiplier, on top of the price multiplier: `ammo.rounds` 0.8, `weapons.guns` 1.5, `other.barterItems` 2. Changes other sellers' offers and the normal price your listing is measured against. Traders unchanged. An item or category ID works in the file too. |
| `unusableKeys.enabled` | on | **Keys that open nothing**: the door or safe is always open, or gone (Tushonkapedia's list; the live game's map data on tarkov.dev has no lock for any of the doors). They're always listed new, since nobody can have used one, and cost `pricePercent` of their usual price, never under what a trader pays (`floor`). |
| `unusableKeys.pricePercent` | 100 | What those keys cost, in % of their usual price. |
| `unusableKeys.keys` | 24 keys | Every key with no use: the ten Health Resort room keys on Shoreline, the Gas station, Store, Weapon and Weather station safe keys, the Folding car, VAZ and Yotota car keys, both Pumping station keys, the Pinewood hotel room 206 key, the Unity Credit Bank archive room key, the RB-PP key and the Missam forklift key. Add any key a map mod leaves without a use. |
| `floor.enabled` | on | No generated offer under the most a trader pays for the item, so nobody buys on the flea to sell to a trader. |
| `floor.marginPercent` | 10 | The cheapest offer is this % over that trader price. |
| `floor.logTraderProfitLoops` | off | Log the items one trader sells for less than another pays. |
| `traderFlip.enabled` | on | With `foundInRaidOnly` off, the flea price of anything a trader sells for money (roubles, dollars, euros; not GP coins; not guns, priced by `guns`) stays near the trader's price: the trader's price (dollars and euros at what a trader sells them for) plus the share of the rest its unlock keeps (`guns.fleaShareByLoyalty` / `fleaShareByDifficulty`), or `allowancePerRestock` ÷ buy limit if more, at most `maxPerRestock` ÷ buy limit. Built-in inserts and an ammo box's rounds count with the item. The easiest trader that sells it decides. The data folder's `trader-flip.json` lists what it lowered. |
| `traderFlip.allowancePerRestock` | 10000 | Roubles an item's whole stock may make per restock anyway (a limit-1 item keeps up to this much). Unlimited stock gets none. |
| `traderFlip.maxPerRestock` | 30000 | The most an item's whole stock can make per restock, whatever its unlock. |
| `traderSellFloor.enabled` | off | No generated offer under what a trader sells the item for (any trader that sells it for roubles, dollars or euros, modded ones too, any loyalty level; not Fence, not GP coins). A gun or armour sold with parts is split over the parts by handbook price. Worn items go down with condition. Items no trader sells aren't affected. Works next to `floor`; the higher one wins. |
| `traderSellFloor.marginPercent` | 0 | The cheapest offer is this % over that trader price. 0 = it can equal it. |
| `floor.ignoreForTraderLoops` | off | **Not supported.** No floor for those items (and their parts), so their offers can go under what a trader pays. Worn ones get cheaper than a new one from the trader, and buying on the flea to sell to a trader then makes money. Only items where traders already make that possible are affected. |
| `drift.enabled` | on | Prices wander a little over time, per item. Only new offers get the new price. |
| `drift.maxDriftPercent`, `stepPercent`, `updateMinutes` | 30, 5, 45 | How far, how big a step, how often. Moves are slow, so a price is often 10-15% off yesterday's (as on live) but hardly changes within an hour. Your own listings are measured against the drifted price, so it can't be played. |
| `sellers.overpriceChance` | 0.28 | An offer asks too much... |
| `sellers.wornOverpriceChance` | 0.3 | ...worn items more often, priced as if in better shape. |
| `sellers.overpriceMinPercent`, `MaxPercent`, `overpriceGunMaxPercent` | 10 to 200, guns 250 | How much too much. Mostly a little; now and then double. |
| `sellers.quickSellChance` | 0.004 | Someone sells one cheap to be rid of it, 10-25% under. Never under the floor. Kept rare: a cheap offer is a deal for whoever finds it, and many would be free money (buy and relist). |
| `sellers.roundPriceChance` | 0.9 | Sellers type easy numbers (45,000, 44,900, 44,444, 44,888, 49,999) instead of exact prices. |
| `sellers.trollChance`, `trollGunChance` | 0.012, 0.07 | A joke price nobody pays, 4 to 20 times normal, at the end of the list. Guns get the most. |
| `spread.minPercent`, `maxPercent` | -4 to +35 | How far an ordinary offer strays from normal: hardly under it (so offers can't be bought and relisted at a profit), up to a third over. Most land near normal. |
| `demand.enabled` | on | Buying up an item's offers makes its next ones dearer; selling a lot of one item now and then makes it a little cheaper. Only real sales count. |
| `demand.buyRisePercent`, `maxRisePercent` | 2, 30 | Rise per offer bought, and the most. |
| `demand.floodChance`, `floodDropPercent`, `maxDropPercent` | 0.15, 3, 15 | Drops from selling a lot. |
| `demand.recoverMinutes` | 60 | Half the change wears off in this long. |
| `guns.enabled` | on | Price guns against what traders sell them for, not the sum of their parts' flea prices. [Details](04-guns-and-attachments.md#how-a-gun-is-priced) |
| `guns.traderPricePercent` | 95 | A part a trader sells is worth this % of the trader's price. |
| `guns.partsAtFleaPrice` | on | A gun's parts go by their own flea price; only the gun itself goes by trader prices. |
| `guns.attachedPartPercent` | 70 | With the above: an added part on a gun is worth this % of its own flea price. The gun's default parts, sights, scopes, suppressors, tactical devices and loaded rounds keep 100%. |
| `guns.fleaShareByLoyalty` | LL3 0.2, LL4 0.5 | Share of the flea price kept over the trader price, by the loyalty the part needs. |
| `guns.fleaShareByDifficulty` | medium 0.2, hard 0.5, very hard 0.9 | The same by how hard its quest unlock is. [The quest tree](06-quest-tree.md) |
| `guns.priceAtHalfDurabilityPercent` | 50 | A gun at half durability is worth this % of a new one. 50 = straight line. SPT's own is about 71. |
| `guns.offerMinPercent`, `offerMaxPercent` | -30 to +20 | Where other sellers list guns against their value. |
| `guns.stockOfferMinPercent`, `stockOfferMaxPercent` | -30 to +20 | The same for near-stock guns. |

---

## Selling tab

`configs/selling.jsonc`. Players selling their own items. The full story is in [Selling on the flea](07-selling.md).

| Setting | Default | What it does |
|---|---|---|
| `enabled` | on | Off = players can't sell on the flea at all. |
| `foundInRaidOnly` | off | Only found-in-raid items can be sold. Off, like live. |
| `saleDelay.enabled` | on | How fast a listing sells depends on its price against normal. Off = SPT's own sale rolls. |
| `saleDelay.minMinutes`, `maxMinutes` | 2 to 8 | Only with buyers off: wait for a plain item at the normal price. With buyers on, the buyers decide. Advanced. |
| `saleDelay.noDelayChance` | 0.1 | Only with buyers off: chance of no wait for a plain item at or under normal. Advanced. |
| `saleDelay.uniqueMinMinutes` | 1 | Usual wait for a gun, armour or anything with durability at the normal price at 20,000 roubles or less, times the square root of how many times dearer it is (about 2.3 minutes at 110,000, 4 at 340,000). A dear plain item that seldom trades (a GPU, a LEDX) waits the same; a busy one (wires) only seconds. Each wait is random around it, most between half and twice it. |
| `saleDelay.uniqueMaxMinutes` | 60 | The usual wait at the normal price is never longer than this. A marked key takes about 30 minutes. |
| `saleDelay.rareWaitMultiplier`, `superrareWaitMultiplier` | 1.25, 1.5 | A rare or superrare item (the game's rarity) waits this many times as long at the normal price: a LEDX about 9 minutes, an 8,250,000 marked key about 30. Advanced. |
| `saleDelay.slowSaleMaxHours` | 4 | Only with buyers off: a pile priced over normal that does sell finds its buyer any time up to this long after listing. |
| `saleDelay.expensivePercent` | 15 | Room over normal: 0.8 x this share of the normal price (12%), plus `overpriceRoubles`. Up to half the room over it always sells, at the whole room half the time, from one and a half times the room never; decided once per listing. An item you bought lately never sells past this much over. [Details](07-selling.md#how-likely-it-sells) |
| `saleDelay.overpriceRoubles` | 8,000 | The rest of the room over normal, in roubles, so a few thousand over on a cheap item hardly matters. |
| `saleDelay.overpriceRoublesMaxPercent` | 40 | The room in roubles is never more than this share of the normal price. Advanced. |
| `saleDelay.overpriceDearShrink` | 0.2 | Over 100,000 roubles the room's share of the normal price is (100,000 / normal) to this power times as big: 8% on a LEDX, 5% on a marked key. 0 = off. Advanced. |
| `saleDelay.overpriceWaitMinutes` | 30 | Usual extra wait for an offer a whole room over normal, where it sells half the time; x^1.5 times this, x being how many rooms over. Advanced. |
| `saleDelay.dearFromRoubles` | 100,000 | From this normal price an item counts as dear (`overpriceDearShrink`, `overpriceDearSlowdown`). Advanced. |
| `saleDelay.gearOverpricePercent` | 20 | Room over normal for gear, in % of its normal price: guns, armour, helmets, rigs with plates, anything with durability or with parts in it. Its value hangs on parts, plates and wear, so nobody knows it to the rouble. Single items (wires, a LEDX, a key) get 0.8 × `expensivePercent` instead. |
| `saleDelay.gearDearFromRoubles` | 300,000 | Gear dearer than this gets less of that room, by (this / normal)^`overpriceDearShrink`. Advanced. |
| `saleDelay.classicOverpricing` | off | Not recommended. On: 2.5.1's percent rule in place of the room over normal: the same share of the price for every item, no rouble room, no gear room, and buyers keep looking until the offer ends, so a 12 hour offer 40% over still sells most of the time. Only for anyone who preferred how 2.5.1 felt. |
| `saleDelay.wreckedWaitMultiplier` | 3 | Wrecked armour or a wrecked helmet waits this many times as long for its buyer. Advanced. |
| `saleDelay.cheaperWaitMultiplier` | 2 | A single thing with durability listed on its own (glasses, a bare helmet, a plate) that another seller has cheaper waits this many times as long. Guns and gear with parts or plates in them aren't compared. Advanced. |
| `saleDelay.overpriceDearSlowdown` | 0.4 | Over 100,000 roubles an offer over normal waits (normal / 100,000) to this power times as long: twice on a LEDX, 6 times on a marked key. 0 = off. Advanced. |
| `saleDelay.neverSellsPercent` | 100 | Safety cap: this far over normal nothing sells. 100 = twice the normal price. At the defaults nothing sells past 78% over anyway. |
| `buyers.enabled` | on | Buyers go down the list, cheapest first. |
| `buyers.minMinutes`, `maxMinutes` | 0.05 to 0.2 | Time between buyers for an item of about 20,000 roubles; dearer, rarer and less-wanted items wait longer. |
| `buyers.slowdown`, `recoverMinutes` | 1.1, 10 | Each sale from your offer makes the next buyer a little slower, and it wears off. A pile sells a bit at a time. |
| `buyers.wholeOfferChance` | 0.08 | A buyer takes another seller's whole offer. |
| `buyers.relistMinMinutes`, `relistMaxMinutes` | 1 to 5 | A bought offer is replaced this long later. |
| `buyers.rarityMultipliers` | Common 1, Rare 1.5, Superrare 3 | Buyers take this many times longer for a rare item than a common one. 1 = no longer. Advanced. |
| `saleTime.enabled` | off | Set sale times: a player's offer sells after a wait set per rarity, in place of buyers, other sellers' offers and undercuts. Advanced. [Details](07-selling.md#set-sale-times) |
| `saleTime.ignorePrice` | off | On: sells in its time whatever the price. Off: over normal it sells less often and later, far enough over never. |
| `saleTime.commonMinMinutes`, `commonMaxMinutes` | 0 to 1 | Wait for a common item. 0 and 0 = straight away. The defaults are about what an item at the normal price takes with set sale times off. |
| `saleTime.rareMinMinutes`, `rareMaxMinutes` | 1 to 3 | Wait for a rare item. |
| `saleTime.superrareMinMinutes`, `superrareMaxMinutes` | 3 to 8 | Wait for a very rare item. |
| `fleaAccess.unlockLevel` | 15 | Player level the Flea Market opens at (SPT's is 15). [Details](07-selling.md#flea-access) |
| `fleaAccess.repGainMultiplier` | 1 | Flea rep from each sale x this. SPT: +0.02 per 100,000 roubles sold. |
| `fleaAccess.extraOfferSlots` | 0 | Added to each rep step's offer slots, after the multiplier. Never under 1. |
| `fleaAccess.offerSlotsMultiplier` | 1 | Each flea rep step's offer slots x this (SPT: 4 at the start, 15 at rep 1000). |
| `fleaAccess.listingFeeMultiplier` | 1 | The game's listing fee x this (SPT 5.0: 5% of the item's worth + 5% of the price asked; 4.1: 3% + 3%). 0 = no fee. [Details](07-selling.md#flea-access) |
| `undercut.enabled` | on | When yours is the cheapest offer, now and then another seller lists just under it and takes most of your buyers. Never for guns, armour or anything with durability. |
| `undercut.chanceAtNormal`, `chanceWhenDear` | 0.35, 0.8 | How often, at the normal price and at `expensivePercent` over. |
| `undercut.safeBelowPercent` | 10 | This far under normal you're hardly ever undercut. |
| `undercut.minMinutes`, `maxMinutes`, `buyersLeft` | 1 to 10, 0.15 | When it happens, and the share of buyers you keep. |
| `flipPenalty.enabled` | off | Buy many of one item and list them straight away: buyers take longer. Also, anything bought in the last 48 hours (a part in it too, like one plate) never sells more than 15% over normal; its offers show a Flip penalty tag on the Lookup tab. |
| `flipPenalty.windowMinutes`, `freePurchases`, `purchasesForMaxPenalty`, `maxExtraMinutes` | 30, 2, 10, 10 | Purchases within 30 minutes count; 2 are free; at 10 the extra wait is the full 10 minutes. |
| `flipPenalty.countFleaPurchases`, `fenceMultiplier` | on, 3 | Flea purchases count too; one item from Fence counts as three. |
| `purchaseLock.enabled` | off | Items bought from a trader (Fence too) can never be sold on the flea. Parts on a bought gun too. Stackable items aren't locked. Purchases are remembered while it's off, so turning it on mid-wipe locks what was bought before. |
| `purchaseLock.includeFleaPurchases` | off | Lock items bought from other players on the flea too. |
| `notifications` | on | Off: no pop-ups and no Messenger messages about the flip penalty or a trader item that can't be listed. Needs the 2.5.1 plugin. |
| `listingLimits` | on | Live's per-item listing limits, from the game's own data: at most 5 graphics cards, LEDX, Labs keycards and some other valuables listed at once, 1 case, keycard or rare key. The server checks them as the game's add-offer window does, so quick-sell mods can't go round them. Other sellers' offers keep to them too. Off: no limits anywhere; players restart their game to see it. See [Selling](07-selling.md#listing-limits). |

---

## Economy tab

`configs/economy.jsonc`, plus the price index and Wipe Cycle status. The tools are on their own **Lookup** tab, right
after Home: **Item lookup** (any item's prices, its sale odds, its price history as an hourly stock chart with players'
listings and sales, and its price through a wipe) and **Offers on the flea** (every player's offer that's up, with its
odds, and a Refresh button). The **Stocks** tab shows the whole market from the same price history: a market index,
risers and crashers, the busiest items, a Watchlist by rarity and category, drift and demand, and the players' latest sales.

With Better Flea pricing on, **See every change by category** lists every item it prices against SPT's own price:
each Bans-tab category with its item count, typical change and how many went up or down. Click a category for its
items in a scrolling list, biggest rise first, or search for an item or a mod. Modded items show the mod that adds
them.

| Setting | Default | What it does |
|---|---|---|
| `betterFleaPricing.enabled` | on | Every base-game item starts from Better Flea's own fixed price instead of SPT's. Built from years of real flea prices; doesn't move. [How it's built](../Research/price-index.md) |
| `betterFleaPricing.estimateModdedItems` | on | Modded items get a price on the same scale, from similar base-game items. |
| `betterFleaPricing.contentBackport` | on | The base-game items WTT ContentBackport adds get Better Flea's price too. |
| `betterFleaPricing.liveTraderPrices` | on | Traders pay what they do live (since patch 1.1): Prapor 40%, Therapist 51%, Ragman 50%, Ref 40-50% by loyalty level. Off = SPT 4.1's own, which are the 0.16.9 numbers (Therapist 63%). A trader another mod changed keeps that mod's prices. [Details](03-how-prices-work.md#what-traders-pay) |
| `livePrices.enabled` | off | Every item starts from today's real flea price (tarkov.dev's 24-hour average) instead. Not used while Better Flea pricing is on. |
| `livePrices.gameMode` | live | `live` (PvP), `pve` or `season`. |
| `livePrices.refreshHours` | 24 | How often new prices are fetched. They're saved, so a tarkov.dev outage uses the last ones. |
| `livePrices.useEveryPrice` | off | Uses every live price, however odd. Off: Better Flea's own price is used when fewer than 5 are listed, or the live price is over 4x or under a quarter of its own. [Details](03-how-prices-work.md#live-prices) |
| `livePrices.estimateModdedItems` | on | As above. |
| `wipeCycle.enabled` | off | Prices follow how far into the wipe the players online are, shaped by how real flea prices moved through a wipe: everything dear at the start, hideout and early quest items dear before people get to them, the best gear dear late on. |
| `wipeCycle.strength` | 1.0 | Size of the swings. |
| `wipeCycle.levelStep` | 3 | Prices move every this many levels. |
| `wipeCycle.cooldownMinutes` | 30 | After the flea's level changes it stays put this long, so swapping profiles can't be used to flip. |
| `wipeCycle.endLevel` | 60 | About where a wipe "ends". |
| `wipeCycle.prestige` | add | A prestiged player counts as late wipe (`add`) or a fresh wipe (`reset`). |
| `wipeCycle.level` | 0 | For testing: pretend the players are this level. 0 = the highest level online. |
| `wipeCycle.playerNeeds` | on | What the players on the server still need for their next hideout upgrades and their quests costs more (+10% a player, up to +25%) and sells faster. Counts anyone who played in the last day. |
| `wipeCycle.scarceEarly` | on | Early in the wipe, fewer offers of late-wipe gear (class 5 and 6 armour, the best ammo and guns, dear stims, graphics cards), filling up by about level 35. |
| `wipeCycle.buildsFollowWipe` | on | Early in the wipe guns are mostly stock and stripped with few modded builds; more modded ones later. |
| `recordPriceHistory` | on | Check every item's price every 15 minutes and keep a week of it in `data/price-history.bin` for the Lookup tab's price chart. Saved once an hour, about 10 MB on a big install. Off: nothing recorded or saved; history already saved stays and shows again once it's on. The Low memory flea style turns it off. |
| `eventPrices.enabled` | off | Experimental. While SPT has a seasonal event running, prices follow it: the event's quest items dearer, items that only drop during it cheaper, warm hats dearer at Christmas. Back to normal when it ends. See [Event prices](03-how-prices-work.md#event-prices). |
| `eventPrices.questItemMultiplier` | 1.4 | Items the running event's quests ask you to hand over or its hideout crafts use. |
| `eventPrices.feedsMultiplier` | 1.15 | What goes into a trader barter or a hideout craft that makes one of those. |
| `eventPrices.eventItemMultiplier` | 0.75 | Items that only drop while the event runs. |
| `eventPrices.winterWearMultiplier` | 1.5 | Warm hats while Christmas runs. |
| `eventPrices.winterWearItems` | 12 hats | Which hats and balaclavas count as warm. |
| `priceOverrides` | none | **Your prices**: your own base price for an item, in roubles. Replaces Better Flea's, the live or SPT's; multipliers, drift and the Wipe Cycle still go on top. Mainly for a modded item its mod prices oddly. Search to add, or paste a list of ids and prices. |

Better Flea pricing and live prices aren't meant to run together; with Better Flea pricing on, live prices are ignored.

---

## Debug tab

`configs/debug.jsonc`. `debugLogging` (off): write a lot of extra lines to the server log, including every sale
roll. Only for testing or a bug report.

`saleSpeed` (1): every wait before a player's offer sells is this many times shorter, so a sell test that takes hours
takes minutes (at 20, a 30-minute sale comes in 90 seconds). Whether an offer sells doesn't change, and the sale odds
tables show the shorter waits too. Only for testing; leave it at 1 to play.

`showSaleOdds` (off): the settings page shows exactly how often and how fast an offer sells at each price (Item lookup,
and every player's offer). It counts as a cheat, since a player who can see it prices right up to the limit. Off, each
player's offer only says roughly how it's priced.

## Web

`configs/web.jsonc`. `enabled` (on): the settings page. Off = no page; edit the files and restart instead. Not shown
on the page itself.
