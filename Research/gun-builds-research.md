# EFT gun builds: research notes

**WARNING: not valid for the game we run (EFT 0.16.9.5).** Most sources here describe patch 1.0 and later, where guns were reworked heavily. Do not use their tiers, build numbers or prices for BetterFlea. The part and weapon values SPT loads from its own item data (`SPT_Data/database/templates/items.json`) are what the 0.16.9.5 server uses, so trust those instead.

Written for: the BetterFlea developer, for working out which attachments and builds belong in each flea tier (Stripped, Stock, Found, Modded).
Status: partial. Tier lists and per-gun build cards were found. Full attachment lists for every gun were not found in any source.

Patch context: the sources mix patch 1.0, 1.1 and 1.2. Stats change between patches, so re-check any number against the game data before using it.

---

## 1. Community tier lists

### RankedMeta, PvP kits, Patch 1.2.0 (last changed 2026-10-07)
Source: https://rankedmeta.com/tarkov/meta-guns (JSON board: https://rankedmeta.com/api/board/tarkov/meta-guns)
Caveat: 48 votes from 8 voters. Small sample.

- **S:** M4A1 (6), HK 416A5 (10), Mk47 (5), SVDS (6), RD-704 (3), TX-15 DML (5), AK-12 (7)
- **A:** P90 (5), AS VAL (5), SR-25 (5), MP7A2 (7), MP7A1 (4), AXMC (7), AK-103 (5), MDR (5), VSS Vintorez (4), AK-74M (4), PP-91 Kedr (7), Saiga-12K (5)
- **B:** RSASS (5), Howa Type 20 (5), AK-105 (6), SV-98 (6), QBZ-191 (6), Mosin Sniper (6), Vector .45ACP (4), AKM (7), M700 (6), M1A (6), SKS (9), MP-153 (6), AUG A3 (8), KS-23M (7), DVL-10 (3), MP-133 (6)
- **C:** Vector 9x19 (5), Mk-18 Mjolnir (6), STM-9 (6), RPD (4), PKM (5), 9A-91 (6), ADAR 2-15 (8), G36 (5), MP5 (5), PKP (6), Saiga-9 (7)

### Leprestore, patch 1.1.5 (updated 2026-09-25)
Source: https://leprestore.com/guides/eft/escape-from-tarkov-weapon-tier-list/
- S tier adds AK-12 and RD-704 to HK 416A5, DT MDR 7.62x51, MK47 Mutant.
- Notes: HK 416A5 needs handguard, grip and muzzle device to cut recoil. Suppressing it costs ergonomics. DT MDR needs little modding. MK47 is heavy and loses ergonomics with a full build. AK-12 has wide modding and low recoil once built. RD-704 same. M4A1 needs more attachments. AUG A3 is flat-shooting with little investment. SA-58 has configurable barrels. SR-25 is a heavy, expensive DMR. TX-15 DML is a budget semi-auto. SKS/OP-SKS should be scoped. AK-105 is the budget meta pick. AS VAL is strong inside about 80 m.

### DTG Reviews, May 2026
Source: https://www.dtgre.com/2026/05/escape-from-tarkov-best-weapons-2026-meta-guide.html
- Ranks NL545 first; DT MDR second; MCX SPEAR (.277) third.
- Also says the meta has moved away from rigid best-in-slot builds, and that muzzle brakes beat suppressors on many AK platforms.
- Other tiers: HK 416A5 A, SIG MCX A, AK-74N and AK-105 B (budget), Steyr AUG A3 B.

---

## 2. Build cards (recoil / ergonomics / price)

Source: https://tarkovkit.com/en/builds. These cards show recoil as "vertical/horizontal" as displayed. The page does not say which number is which. Price is in roubles at the time of the page. Attachment lists are behind per-build links that weren't read.

| Weapon | Caliber | Recoil (as shown) | Ergo | Price | Recoil reduction shown |
|---|---|---|---|---|---|
| M4A1 | 5.56x45 | 47/136 | 40 | 697K | 60% less |
| AK-74N | 5.45x39 | 53/134 | 60 | 331K | 45% less |
| HK 416A5 | 5.56x45 | 59/168 | 43 | 466K | 53% less |
| MDR | 5.56x45 | 58/191 | 52 | 197K | 27% less |
| AKM | 7.62x39 | 66/162 | 54 | 344K | 46% less |
| AK-12 | 5.45x39 | 55/165 | 65 | 271K | 45% less |

Other build data points found in search summaries (not verified against the page):
- HK 416A5 high-budget guide: recoil 37, ergo 74, about 260K. A commenter could only reach ergo 46 and vertical recoil 44 with those parts, so treat this as outdated.
- HK 416A5 low-budget guide: recoil 55, ergo 56.
- HK 416A5 (Tarkovkit): recoil 59/168, ergo 43.
- MDR (Tarkovkit): recoil 58/191, ergo 52, about 257K. Note that this card says 197K above, so the price differs between sources or times.
- AK-12 (Tarkovkit): recoil 55/165, ergo 65, about 239K.
- M4A1 quest requirements: durability 60, ergo 37+, recoil under 300, sight range 800+, weight 3.8 kg or less. Needs a suppressor and a 60-round magazine.
- M4A1 community: 71 ergo with 50 vertical recoil (player build, unverified).
- M4A1 quest ready build: ergo 46, recoil 66/191, 4.07 kg.

---

## 3. Preset builds (Patch 1.0 era)

Source: https://tarkov101.com/presets. About 47 presets and 26 gunsmith quest entries. Most entries only have an image and a blurb.

End-game:
- HK 416A5: suppressed, 20-inch barrel, XPS3 holo, 40-round mag. Ergo 47, vertical recoil 62.
- SIG MCX SPEAR 6.8x51: suppressed, Vudu 1-6x, 1500 sight range, ergo 49.
- AS VAL 9x39: integrally suppressed.
- M60E6 (FDE): 12.8 kg, ergo 13, 100-round box.
- SA-58 (7.62x51, DS Arms): end-game build.
- Desert Tech MDR 7.62: suppressed, Vudu 1-6x, 1500 sight range, 6.2 kg.
- HK 416A5 drum: suppressed, 60-round PMAG D60, ergo 27, 5.5 kg.

Wipe-start (level 2 traders):
- Kel-Tec RFB, HK MP5 (Navy 3-round burst), SIG MPX, HK UMP 45 (suppressed, ergo 42, vertical recoil 45), PP-91-01 Kedr-B (1.7 kg, suppressed), M4A1 beginner (stock furniture, iron carry handle, 2.78 kg).

Other:
- ASh-12: 6.6 kg, ergo 57.
- SVDS (Killa farm, holo): ergo 44.
- AK-74 (red hex): ergo 61, vertical recoil 58.
- M4A1 v2: vertical recoil 33, ergo 49, 3.8 kg (screenshot from patch 0.13.5).
- M4A1 space gun: suppressed, sight range 1000, vertical recoil 33, ergo 17.

Quest-only parts named: Fortis Shift tactical foregrip (AKM quest), L3Harris AN/PEQ-15 (AS VAL quest), SureFire SOCOM556-RC2 suppressor (Gunsmith Master part 1).

---

## 4. Part stats (game values)

Sources: https://tarkovforge.com/attachments (partial read, offsets 0 to 200000 of 238363 characters).

Scopes and sights:
- Razor HD Gen.2 (6x): ergo -4, price 184,537
- 1P59 3-10 (10x): ergo -8, price 10,755
- PSO-1 (4x): ergo -7, price 20,269
- EKP-8-18 reflex: ergo -2, price 15,999
- CompM4 reflex: ergo -2, price 15,819

Muzzles and suppressors:
- AK-74M flash hider: ergo -0.5, recoil -5%, price 9,999
- Reactor (5.45x39): ergo -4, recoil -8%, price 18,377
- DGNAK47B: ergo -4, recoil -11%, price 20,708
- AK-12 silencer: ergo -12, recoil -5%, price 72,330
- Hexagon AK-74 silencer: ergo -5, recoil -1%, price 33,675

Magazines (AK):
- AK-103 30-round: ergo -2, price 8,166
- GEN M3 AK-74 30-round: ergo -1, price 18,298

Gas blocks (ergo change, recoil change):
- LoPro: +1, -3%
- GS-6: -2, -4%
- KAC: -1, -2%
- DHP: -2, -2.5%
- Sentry 7: -0.5, -1%
- Mk12 Gen.1: +0.5, -1.5%
- RGBlock: recoil -2%
- MCX mid: -6, -3.5%

Handguards (ergo change, recoil change):
- TROY FLR: +17, -0.5%
- VS Combo: +17, -0.5%
- M1-B: +13, -0.5%
- MOD*X: +10, -3%
- Micron (MDR): +12, -1%
- AK-12 HG: +15
- MOE 870: +15

Not yet read: grips, foregrips, stocks, mounts and most muzzle devices (tarkovforge offset 200000 onward).

---

## 5. What we still need

1. Full attachment lists for every gun. None of the sources above gives them in text. The Tarkovkit "See build" pages and the wiki gunsmith pages are the likely next step, but the wiki returned HTTP 402 and the build site doesn't list parts on the card.
2. Grip, foregrip, stock and mount stats (tarkovforge, offset 200000 onward).
3. Which recoil number on the build cards is vertical and which is horizontal.

## 6. Recommendation for BetterFlea

The game data is more reliable than these web sources. SPT's item records hold each part's ergonomics, recoil and weight. I checked three parts directly: AFG M-LOK foregrip (ergo 7, recoil -2, weight 0.042), Micron-style scope base (ergo 0, recoil 0, weight 0.094), and DT MDR 406mm barrel (ergo -6, recoil -9, weight 0.509). I have not yet compared these with the tarkovforge figures, so do not assume they match. The part scores in code should keep coming from the game data. Use this file for tier ordering and targets only, and check the rankings against the game data before shipping.
