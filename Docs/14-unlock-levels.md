# Item unlock levels

[Back to the guide](README.md)

Some items can only be bought and sold on the flea from a set player level: the M4A1 from level 25, a graphics card
from 40.

SPT 5.0's game has this built in and SPT 4.1's doesn't, so on 4.1 Better Flea does it itself. They work differently, so
each has its own part here:

- [SPT 5.0](#spt-50): on by default, `itemUnlockLevels` on the [Bans tab](02-settings-reference.md#bans-tab) turns it off.
- [SPT 4.1](#spt-41): off by default. The **Live progression** flea style turns it on, or `levelLock.enabled` on the
  [Bans tab](02-settings-reference.md#bans-tab).

## SPT 5.0

### It's the game's own

SPT 5.0's game has these levels itself, the same ones as live. Better Flea has the on/off switch
(`RagfairMinUserLevelByCategory` in the game's globals) and lets you change the levels.

- **Levels:** an item can have one, and so can every handbook category above it. The highest one counts.
- **Modded items:** the level of the handbook category the mod put them in, or the item's own if the mod sets
  `RagfairLevelToTrade` on it.
- **Guns and ammo packs** go by the gun or pack itself, not the parts or rounds in it. Armour plates inside armour
  count too.
- **Trader offers** are never locked by this.

### Your own levels

**Unlock level by category** on the [Bans tab](02-settings-reference.md#bans-tab) (`unlockLevels`) lists the flea's
categories with the level each opens at. They start at the game's levels.

- Open a category for the ones inside it, and for the items with a level of their own (a graphics card is 40 while
  Electronics is 20).
- A category's level counts for everything in it, those items too, except what you set inside it. Electronics at 30
  puts graphics cards at 30 as well, unless you give graphics cards their own level.
- "mixed" means the things inside open at different levels. Type a level there to give them all the same one.
- Nothing opens before the flea itself does (level 15, or your **Flea unlock level**). The highest you can set is 79.
- The × puts back the game's level.

Any other item can have a level too, by id in `configs/flea.jsonc`:
`"unlockLevels": { "544fb45d4bdc2dee738b4568": 20 }` (Salewa from 20).

The server uses new levels as soon as you save. The game reads them when it starts, so until a player restarts it, it
still shows the old ones.

### What players see

All of it comes from the game, with or without Better Flea's plugin:

- flea categories and items show a lock and their level;
- an offer you can't buy yet says LOCKED;
- you can't list an item you couldn't buy, and the add-offer window says from which level you can;
- an item's inspect window says the level it unlocks at.

The server checks buying and listing too. In co-op, each player sees their own levels.

Turning the switch on or off applies to the server straight away. Players see it the next time they log in.

### Coming from SPT 4.1

The old `levelLock` settings are ignored: levels for modded items by price and selling below the level are gone. Levels
you set there aren't carried over, set them again under **Unlock level by category**. Item unlock levels start switched on, whatever `levelLock.enabled` was.

## SPT 4.1

![Item unlock level in the inspect window](../imageExamples/levelinspect.jpg)

*An item's inspect window says the level it unlocks at.*

![Locked categories and offers](../imageExamples/levellock.jpg)

*Flea categories show the level they open at, and offers you can't buy yet show locked. Shown on a low-level profile.*

### Where the levels come from

- **Base-game items:** the real game's levels (`minLevelForFlea` from tarkov.dev), shipped with the mod and updated
  whenever live prices are fetched.
- **Modded items** (`levelLock.moddedItems`, on): the level of the base-game items of the same kind that are worth
  about the same. On the real flea, levels follow price closely within a kind, so price stands in for how good an item
  is: a strong modded stim unlocks with the strongest real stims, a weak one with the weak ones. If a mod's own
  category has too few base-game items, the wider kind above it is used. An item with no price gets the level most items
  of its kind need.
- **Your own levels** (`levelLock.levels`, advanced): by item or by category id. `0` = no level. An item's own level
  beats its category's, and a handbook category beats an item type.

### Buying and selling

- An offer you can't buy yet shows as locked, named "Unlock level: X", for you only. In co-op, each player sees their
  own levels.
- The game won't buy a locked offer, and the server checks too.
- **Selling:** like live, you can't list an item you can't buy yet, unless `allowSellingBelowLevel` is on. Only the item
  you list counts, not what's in or on it.
- When building a gun from the flea, a locked part is left out instead of offered.

### Why not SPT's own

SPT has a built-in version (`tieredFlea` in `ragfair.json`), but it copies every offer on the flea for every search.
Better Flea looks only at the page of offers a player is shown, and copies only the locked ones, for that player alone.
That's cheaper, and safe in co-op.

### What the plugin shows

With the plugin, items show their unlock level when inspected, flea categories show a lock and the level they open at,
and locked offers show locked. Without it, the server still enforces the levels; players just don't see why.

### For other mods

`GET /betterflea/item-levels` gives every item's level, and `/betterflea/client-data` says whether levels are on and the
player's level. See [API](09-api.md#item-unlock-levels-spt-41).
