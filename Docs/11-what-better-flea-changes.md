# What Better Flea changes in SPT

[Back to the guide](README.md)

For mod authors and anyone chasing a clash between mods. Better Flea changes SPT in three ways: Harmony patches on
SPT's own methods, changes to SPT's data and config while the server runs, and its own HTTP routes. Nothing is written
to SPT's files or to player profiles.

If your mod patches or replaces the same methods, the two can fight. The usual symptom is that whichever mod loads last
wins that feature.

## Server patches

| SPT method | Kind | What Better Flea does there |
|---|---|---|
| `RagfairPriceService.Load` | Postfix | Swaps in the base prices (price index, live prices or your prices), estimates modded items, sets trader cuts |
| `RagfairPriceService.GetDynamicItemPrice` | Postfix | The price pipeline for generated offers: drift, demand, floor, spread, multipliers, Wipe Cycle |
| `TraderHelper.GetHighestSellToTraderPrice` | Prefix | Counts only traders that actually buy the item (SPT counted traders that pay nothing) |
| `ItemHelper.GetRepairableItemQualityValue` | Postfix | Armour condition by max and current durability. Used by the flea, player listings and Fence; not by trader buy prices |
| `RagfairServerHelper.GetOfferCountByBaseType` | Postfix | How many offers each item gets |
| `RagfairServerHelper.CalculateDynamicStackCount` | Postfix | How many items are in one offer |
| `RagfairOfferGenerator.CreateOffersFromAssort` | Prefix, postfix | Custom builds, and tracking which offers come from which trader assort entry |
| `RagfairOfferGenerator.CreateSingleOfferForItem` | Prefix | Builds each gun offer in one of the build tiers |
| `RagfairOfferGenerator.CreateAndAddFleaOffer` | Prefix, postfix | Final pricing of each offer, and when it was listed and how long it runs |
| `RagfairOfferGenerator.RandomiseOfferItemUpdProperties` | Postfix | Condition: used keys, meds, food, fuel; worn guns, armour, plates and helmets |
| `RagfairOfferGenerator.CreateBarterBarterScheme` | Prefix | SPT's own barter roll always gives money; Better Flea makes its barters itself |
| `RagfairOfferHolder.AddOffer` | Prefix, postfix | Offers made on demand, and the memory cap |
| `RagfairOfferHelper.GetValidOffers` | Prefix | Makes the searched items' offers when someone looks, and only checks those |
| `RagfairCategoriesService.GetCategoriesFromOffers` | Prefix | Category counts include offers not made yet |
| `RagfairOfferHelper.PassesSearchFilterCriteria` | Postfix | Hides player offers from players under the flea's level, badges or not |
| `RagfairController.GetItemMinAvgMaxFleaPriceValues` | Postfix | The average the game shows when you list becomes Better Flea's normal price |
| `RagfairController.GetOffers` | Postfix | SPT 4.1. Item unlock levels: marks locked offers on the page, for that player only |
| `RagfairController.AddPlayerOffer` | Prefix, postfix | Selling rules (off, found in raid, bans, locks, unlock levels on 4.1, listing limits) and the listing's context for sale speed and undercuts |
| `RagfairSellHelper.CalculateSellChance` | Prefix | Sale chance by price against normal |
| `RagfairSellHelper.RollForSale` | Prefix, postfix | When buyers come, and how many each takes |
| `RagfairOfferHelper.IncreaseProfileRagfairRating` | Prefix, postfix | Flea rep gain multiplier, and sends the new rating to the game (SPT never does, so it only showed after logging in again) |
| `RagfairOfferHelper.CompleteOffer` | Prefix | Demand: a lot sold of one item can lower its price |
| `TradeHelper.BuyItem` | Prefix, postfix | Demand from buying, the flip penalty, the 48-hour rule and the trader item lock (three patches) |
| `TradeController.ConfirmRagfairTrading` | Prefix | "Sold before you", item unlock levels on buying (SPT 4.1) and found in raid barters |
| `TradeController.ConfirmTrading` | Prefix | Found in raid trader barters on the trader's own screen (off by default) |
| `RagfairOfferService.EnoughExpiredOffersExistToProcess` | Postfix | Starts SPT's clean-up of expired offers as soon as a player's offer has ended, so its items come back. SPT waits for 1,400 expired offers, which Better Flea's market rarely reaches |
| `LocationLifecycleService.HandlePostRaidPmc` | Prefix | Remembers guns players die with, for the flea |
| `ProfileActivityService.SetActivityTimestamp` | Postfix | Who is online, for the Wipe Cycle |
| `SptLoggerMiddleware.LogRequest` | Prefix | Leaves the plugins' own requests (item-price, client-data, flip-notice, and item-levels on 4.1) out of SPT's "[Client Request]" log |

## Data and config changed while the server runs

| What | Where | Why |
|---|---|---|
| Flea prices | `templates.Prices` (SPT's `prices.json` in memory) | Base prices from the price index, live prices or your prices |
| Trader cuts | Each trader's `loyaltyLevels[].buy_price_coef` | Live trader prices (not for a trader another mod changed) |
| Per-item flea multipliers | `ragfair.json` `dynamic.itemPriceMultiplier` in memory | Prices by category. What was applied last is taken back out first, so SPT's own entries and other mods' stay |
| `CanSellOnRagfair` | Item templates | Lifting BSG's bans properly, keeping never-sold items and SPT's dev items off |
| Flea blacklist | `ragfair.json` `dynamic.blacklist.custom` in memory | Banned categories, items and mod items. Not SPT's item blacklist (`ItemConfig`), which would also change bot loot |
| BSG blacklist switch | `ragfair.json` `dynamic.blacklist.enableBsgList` in memory | The BSG's banned items setting |
| Banned item types | `ragfair.json` `dynamic.blacklist.customItemCategoryList` in memory | SPT 5.0. Loose rounds taken off it. SPT bans them all this way; the live flea sells them |
| Item unlock levels | `globals` `RagFair.RagfairMinUserLevelByCategory` | SPT 5.0. Set to off only while `itemUnlockLevels` is off. Put back once it's on |
| Unlock level by category | `RagfairLevelToTrade` on handbook categories and items | SPT 5.0. Only in the main categories you change something in. Put back when you remove your levels |
| Flea unlock level | `globals` `RagFair.minUserLevel` | Flea access, only while it isn't 15. Put back once it is, so another mod's level stays |
| Offer slots | `globals` `RagFair.maxActiveOfferCount` | Flea access, only while the multiplier or extra slots are changed. Put back the same way |
| Listing fee | `globals` `RagFair.communityItemTax`, `communityRequirementTax` | Flea access, only while the listing fee multiplier isn't 1. Put back once it is, so another mod's fee stays |
| Listing limits | `globals` `RagFair.ItemRestrictions` | Emptied only while Listing limits like live is off, so the game doesn't check them either. Put back when it's on again. Better Flea also checks them on the server in its `RagfairController.AddPlayerOffer` prefix |

## HTTP routes

`/betterflea` (the settings page and its `/betterflea/api/...`), and `/betterflea/item-price`,
`/betterflea/client-data` and `/betterflea/flip-notice`, plus `/betterflea/item-levels` on SPT 4.1. See [API](09-api.md).

## Client plugin patches

| Game method | What the plugin does |
|---|---|
| `Item.CanSellOnRagfair`, `CompoundItem.CanSellOnRagfair`, `AmmoBox.CanSellOnRagfair` (getters) | The game, and mods that ask it, see the server's bans and locks |
| `RagFair.CanBeSelectedAtRagfair` | Greys items out in the add-offer screen with Better Flea's reason |
| `RagFair.AddOffer` | Stops a listing the server would refuse with a small warning, quick-sell mods included. Keeps a quick-sell mod's stack to what fits under the listing limits |
| `ClientBackendSession.ApplyProfileChanges` | After a purchase, asks the server again (something may now be locked) |
| `ItemView.SetQuestItemViewPanel`, `QuestItemViewPanel.Show` | The flea-banned and bought-from-trader icons |
| `ItemSpecificationPanel.RecreateAttributeBars` | SPT 4.1. The unlock level line in the inspect window |
| `NodeBaseView.OffersCountUpdatedHandler`, `SelectView`, `DeselectView` | SPT 4.1. The lock and level on flea categories |

## Working alongside Better Flea

- **Reading Better Flea's prices:** call the [item price route](09-api.md#item-price) instead of SPT's price tables.
  It includes everything the flea does.
- **Changing prices yourself:** Better Flea reads base prices through SPT's own `RagfairPriceService.GetFleaPriceForItem`,
  so a price your mod sets in `templates.Prices` after Better Flea's `RagfairPriceService.Load` postfix is the base
  price it uses, with its pipeline on top. Players can also set prices with Your prices (Economy tab).
- **Changing trader cuts:** Better Flea notices cuts another mod changed from SPT's defaults and leaves those traders
  alone, as long as your change is in place when the server loads prices.
- **Adding flea bans:** set `CanSellOnRagfair: false` on your items. Better Flea treats it as your ban.
