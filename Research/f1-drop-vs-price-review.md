# F-1 (Reduced delay): does how often it drops argue for a lower price?

Review drafted 14 Dec 2026. Nothing in the mod was changed.

## Short answer

**No. The data doesn't back a lower price, and I was wrong to suggest 50k.** I recommend keeping it at about 130k.

1. **Live drops it just as often as SPT does.** In 20 live Shoreline raids (30 Nov and 1 Dec) there were 0.50 a raid,
   against 0.51 in SPT 5.0. SPT 5.0's loot was dumped from live raids, so for nearly every item SPT's drop rate is live's
   drop rate (section 1). That means live's price already counts how common it is.
2. **It's the best grenade you can buy on the flea.** It has a 1.5 s fuse and 90 fragments. The two better ones (RGN,
   RGO) are flea-banned, in live and in Better Flea alike. Players pay for that, not for scarcity.
3. **PvE live pays about the same:** 116k year median, against 130k on PvP. PvE has the same loot and no PvP, so it's
   the closest thing to SPT, and it doesn't support 50k.
4. **Other things that drop a lot, have little use and cost a lot follow the same pattern** (section 3). There are only
   about ten, and each is priced by live, which drops it as often as SPT.
5. **LootBlend changes nothing here** (section 4). The F-1 drops 6.25 → 6.18, and the list in section 3 is the same.

Correction to what I said before: one quest does take it. Ironclad Proof needs 10 found-in-raid grenades of any of 10
kinds, and this is one of them.

## Your decision

| Option | Price | What backs it |
|---|--:|---|
| **A. Keep (recommended)** | 130,000 | Live PvP year median; the index's own rule |
| B. PvE year median | ~116,000 | The live mode closest to SPT (no PvP) |
| C. Set by hand | 50,000 | Nothing in the data; only "it feels high" |

The server currently has it at 155,772 after drift; its cheapest offer is 160k.

---

## 1. SPT drops what live drops

These are 20 live Shoreline raids (`lootdumps-user/input/shoreline`) compared with SPT 5.0's own Shoreline loot files.
They count the same thing: items lying loose or in containers, but not ammo inside magazines.

- 550 items drop at least 0.5 times a raid. Across them, the median of live ÷ SPT is **0.99**. In 80% of them live
  is between 0.73× and 1.28× of SPT.
- F-1 (Reduced delay): live 0.50, SPT 0.51. Plain F-1: live 0.65, SPT 0.51.
- Of all items worth 10k or more, the largest gap is the Weapon parts barter item (live drops it 2.4× as often). Nothing
  worth 10k or more drops far more often in SPT than on live.

This is only Shoreline. The PC, which has the dumps for other maps, was off.

## 2. The grenades side by side

Drops are counted over one raid on each of the 13 maps, from SPT's loot files (loose loot and containers). Bots aren't
counted. "Server" is the price on the 6970 server now.

| Grenade | Fuse | Fragments | Drops (5.0 / LootBlend) | Flea | Server | PvE year | PvP year |
|---|--:|--:|--:|---|--:|--:|--:|
| **F-1 (Reduced delay)** | **1.5 s** | 90 | 6.25 / 6.18 | yes | **155,772** | 115,718 | 130,117 |
| F-1 | 3.5 s | 90 | 6.70 / 6.72 | yes (Prapor 11,424) | 15,560 | 13,241 | 19,119 |
| VOG-25 Khattabka | 2 s | 35 | 13.02 / 13.09 | yes | 38,124 | 54,683 | 41,846 |
| VOG-17 Khattabka | 3 s | 100 | 12.31 / 12.63 | yes | 28,971 | 22,286 | 27,355 |
| RGD-5 | 3.5 s | 70 | 13.42 / 13.49 | yes (Prapor 14,750) | 15,311 | 22,964 | 18,309 |
| M67 | 5 s | 75 | 26.95 / 26.91 | yes | 18,335 | 26,881 | 21,777 |
| V40 Mini | 3 s | 25 | 25.39 / 26.29 | yes | 15,830 | 26,372 | 16,001 |
| RGN (impact) | | 75 | 20.28 / 20.16 | **banned** | | | |
| RGO (impact) | | 85 | 6.67 / 6.85 | **banned** | | | |

The F-1 (Reduced delay) drops about as often as the plain F-1 and the RGO, and less than every other frag grenade. Its
price comes from being the best frag grenade on the flea.

## 3. Other items that drop a lot, have little use and cost a lot (SPT 5.0, no LootBlend)

**How they were picked.** Each item's price is set against what BSG's handbook values it at. That markup is then
compared with items of the same kind that drop about as often (×0.5–×2). Kept: items that drop at least once over a
13-map round, are at least 3× their peers' markup, and that few quests, crafts, hideout upgrades or barters use. Ammo
packs were left out, because they're priced by their rounds.

| Item | Drops (13 maps) | Live / SPT, Shoreline | Used by | Server | PvE year | PvP year |
|---|--:|--:|---|--:|--:|--:|
| Altyn helmet cover (Black) | 3.43 | 0.40 / 0.45 | nothing | 108,464 | 133,582 | 117,004 |
| Altyn helmet cover (Olive Drab) | 3.62 | 0.40 / 0.53 | nothing | 43,937 | 94,843 | 67,324 |
| Team Wendy EXFIL helmet cover (MultiCam Black) | 3.43 | 0.50 / 0.51 | nothing | 41,651 | 107,419 | 41,321 |
| GP-7 gas mask | 6.71 | 0.90 / 0.92 | 1 quest, 1 craft | 79,577 | 97,560 | 70,721 |
| RayBench Hipster Reserve sunglasses | 1.83 | 0.25 / 0.22 | 1 quest | 48,139 | 40,521 | 25,287 |
| Respirator | 4.14 | 0.55 / 0.61 | quests | 42,501 | 42,160 | 18,097 |
| Santa hat | 3.51 | 0.90 / 0.48 | nothing | 21,878 | 12,241 | 21,858 |
| Ded Moroz hat | 3.48 | 0.25 / 0.48 | nothing | 13,452 | 13,030 | 13,554 |
| UNV DLOC-IRD sight mount | 1.68 | 0.05 / 0.18 | nothing (Jaeger barter) | 70,363 | 138,640 | 97,093 |
| **F-1 (Reduced delay)** | 6.25 | 0.50 / 0.51 | 1 quest (any of 10) | 155,772 | 115,718 | 130,117 |

All of these drop about as often on live as in SPT, and live still pays a lot for them. Cosmetic covers and hats, and
gear players like, are worth what players pay for them, whatever their drop rate. None is out of line with live PvE,
so I see none to change. The F-1 belongs in this group.

The same check also caught two items that are fine: the AR-10 Lancer L7AWM magazine (Peacekeeper sells it for $58,
and the trader-flip rule already brings it down to 26,652 on the server) and the Silver Badge (160k, set by hand
earlier, in line with both capture days of 162k and 178k).

## 4. With LootBlend

- The section 3 list is the same with LootBlend's loot; only the order shifts a little.
- Only 9 items worth 10k or more drop 25% more or less often with LootBlend. None of them needs a price change:

| Item | 5.0 → LootBlend (13 maps) | Index |
|---|--:|--:|
| NPP KlASS Kora-Kulon body armor (Black) | 2.25 → 1.21 | 41,900 |
| AR-15 Daniel Defense RIS III 12.5 lower handguard | 1.58 → 2.57 | 11,900 |
| 26x75mm flare cartridge (White) | 0.35 → 0.78 | 13,100 |
| 6B2 body armor (Flora) | 2.15 → 3.15 | 20,000 |
| SSSh-94 SFERA-S helmet | 1.31 → 1.00 | 22,500 |
| Serdyukov SR-1MP Gyurza pistol | 1.43 → 1.13 | 15,100 |
| ZSh-1-2M helmet (Black cover) | 1.28 → 1.00 | 37,500 |
| NPP KlASS Condor glasses | 1.35 → 1.07 | 20,100 |
| IOTV Gen4 (Assault Kit, MultiCam) | 0.33 → 0.25 | 88,900 |

LootBlend brings rare items back to live 1.x's level and keeps 5.0's totals. A raid's loot value moves by ±1%
(`LootBlend/tools/changes.md`). It doesn't change how common anything is by enough to move a price.

## Limits

- The live comparison is Shoreline only: 20 raids from two days.
- The "13 maps" count treats each map the same; real players spend more time on some maps than others.
- Bot loot isn't counted. Partisan is the only bot that carries the F-1 (Reduced delay).
- The scripts are in this session's scratchpad (`drops/collect.py`, `peers.py`, `live_shore.py`, `blendcmp.py`,
  `pve.py`), which gets cleared. Say if you want them kept in `Research/tools`.
