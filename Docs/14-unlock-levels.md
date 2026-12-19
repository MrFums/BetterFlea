# Item unlock levels

[Back to the guide](README.md)

Some items can only be bought and sold on the flea from a set player level: the M4A1 from level 25, a graphics card
from 40. On by default. Turn it off with `itemUnlockLevels` on the [Bans tab](02-settings-reference.md#bans-tab), and
every item opens with the flea.

## It's the game's own

SPT 4.1's game didn't have this, so Better Flea 2.x made its own. SPT 5.0's game does, with the live game's levels, so
Better Flea 3 uses that and its own version is gone. Better Flea only has the on/off switch
(`RagfairMinUserLevelByCategory` in the game's globals).

- **Levels:** an item can have one, and so can every handbook category above it. The highest one counts.
- **Modded items:** the level of the handbook category the mod put them in, or the item's own if the mod sets
  `RagfairLevelToTrade` on it.
- **Guns and ammo packs** go by the gun or pack itself, not the parts or rounds in it. Armour plates inside armour
  count too.
- **Trader offers** are never locked by this.

## What players see

All of it comes from the game, with or without Better Flea's plugin:

- flea categories and items show a lock and their level;
- an offer you can't buy yet says LOCKED;
- you can't list an item you couldn't buy, and the add-offer window says from which level you can;
- an item's inspect window says the level it unlocks at.

The server checks buying and listing too. In co-op, each player sees their own levels.

Changing the switch applies to the server straight away. Players see it the next time they log in.

## Coming from Better Flea 2.x

The old `levelLock` settings are ignored: your own levels, levels for modded items by price, and selling below the
level are gone. Item unlock levels start switched on, whatever `levelLock.enabled` was.
