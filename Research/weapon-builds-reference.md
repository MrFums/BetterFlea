# Weapon build reference (EFT 0.16.9.5, SPT 4.1.6)

Generated from the game data in the clean install by `Research/tools/weapon_reference.py`. Re-run it after a game or SPT update.
Modded weapons are not included: mods add them when the server starts, so they aren't in these files.

## How guns are built in this version

- **164 weapons** in the game data, including flare guns and launchers that can't be built.
- **The barrel sets the build** on guns that have a barrel part. It carries the muzzle (and on many guns the gas block, front sight or foregrip), so swapping it changes what can go on the front of the gun. 92 guns have a barrel part; 68 of them have more than one barrel to choose from.
- **Where the barrel sits decides the build order.** On the gun itself (MDR, SA-58, Glocks, shotguns), or on the receiver (AR-15 family, SCAR, AUG, MCX, SR-25, MPX): there the receiver is chosen first, then the barrel and handguard on it.
- **Guns with no barrel part** (AKs, VAL/VSS, MP5, MP7, PP-19 and others) have the barrel built in. Their build is set by the handguard, gas tube, dust cover, muzzle and stock.
- **Muzzle position:** on barrel: 63, on the gun: 46, none: 40, on receiver: 4.
- **Optics** go on a top rail (receiver, dust cover or the gun), on a mount on that rail, or on a side rail of the handguard. The AR-15 carry handle sits in the rear sight slot and has its own small scope slot.
- **Handguard length vs barrel:** the game gives each part a size (`ExtraSizeLeft`). On the M4A1: 10.3" barrel 2, 13.7"–18" barrels 3, 20" barrel 4; short handguards (4"–12") 1, mid 2, long (13.5"–15.8") 3. A handguard bigger than the barrel sticks out past it.
- **Conflicts:** many barrels list handguards they can't take (`ConflictingItems`), e.g. the AR-15 18" and 20" barrels each list 7. SPT's compatibility check enforces these.

## Layouts

| Layout | Count | Weapons |
|---|---|---|
| barrel on the gun | 69 | 590A1, 9A-91, AA-12 Gen 1, AA-12 Gen 2, AK-50, AVT-40, DVL-10, Desert Eagle L5, Desert Eagle L5, Desert Eagle L6, Desert Eagle L6, Desert Eagle Mk XIX, FN 5-7, FN 5-7 FDE, G36, Glock 17, Glock 18C, Glock 19X, KS-23M, M1911A1, M1A, M3 Super 90, M45A1, M60E6, M60E6, M700, M870, M9A3, MDR, MDR, MP-133, MP-153, MP-155, MP-18, MP-43-1C, MTs-255-12, Mk 43 Mod 1, Mosin Infantry, Mosin Sniper, OP-SKS, P226R, P90, PKM, PKP, PKTM, PL-15, PPSh41, RFB, RPD, RPDN, RPK-16, RSASS, SA58, SKS, SVDS, SVT-40, Sawed-off, T-5000M, TT, TT Gold, UMP 45, USP .45, UZI, UZI PRO Pistol, UZI PRO SMG, VPO-215 Gornostay, VSK-94, Vector .45ACP, Vector 9x19 |
| no barrel part | 61 | AGS-30, AK-101, AK-102, AK-103, AK-104, AK-105, AK-12, AK-545, AK-545 Short, AK-74, AK-74M, AK-74N, AKM, AKMN, AKMS, AKMSN, AKS-74, AKS-74N, AKS-74U, AKS-74UB, AKS-74UN, APB, APS, AS VAL, ASh-12, Blicky, CR 200DS, CR 50DS, FN40GL, MP-443 Grach, MP5, MP5K-N, MP7A1, MP7A2, MP9, MP9-N, MSGL, NSV Utyos, PB, PM, PM (t), PP-19-01, PP-9 Klin, PP-91 Kedr, PP-91-01 Kedr-B, RD-704, RSh-12, RShG-2, SR-1MP, SR-2M, SR-3M, SV-98, Saiga-12K, Saiga-12K FA, Saiga-9, TOZ-106, VPO-101 Vepr-Hunter, VPO-136 Vepr-KM, VPO-209, VSS Vintorez, Velociraptor .300 BLK |
| barrel on the receiver | 22 | ADAR 2-15, AUG A1, AUG A3, AUG A3, G28, HK 416A5, M4A1, MCX .300 BLK, MPX, Mk 16, Mk 16, Mk 17, Mk 17, Mk-18 Mjölnir, Mk47, Model 1, SPEAR 6.8, SR-25, STM-9, TRG M10, TX-15 DML, X-17 |
| not buildable | 11 | Blue, FN40GL, FN40GL, Firework, Flare, Green, Master Hand, Red, S-Yellow, SP-81, Yellow |
| barrel on the AXMC upper (pistol grip slot) | 1 | AXMC |

## Weapons

### Assault rifles

#### ADAR 2-15 5.56x45 carbine (ADAR 2-15)

Caliber: 556x45NATO · factory build price: 39,420 ₽ · id `5c07c60e0db834002330051f`

**Barrel:** on the receiver, 7 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AR-15 10.3" | 10.2" | 19,118 ₽ | -7 | -2% | muzzle (34), gas block (5) |
| BA Hanson 13.7" | 13.7" | 24,567 ₽ | -12 | -3% | muzzle (34), gas block (4), launcher (1) |
| AR-15 14.5" | 14.6" | 24,567 ₽ | -14 | -3% | muzzle (34), gas block (5), launcher (1) |
| ADAR 16" **(factory)** | 16.0" | 16,200 ₽ | -15 | -4% | muzzle (34), gas block (5) |
| BA Hanson 16" | 16.0" | 31,567 ₽ | -15 | -5% | muzzle (34), gas block (2) |
| AR-15 18" | 18.0" | 31,567 ₽ | -22 | -5% | muzzle (34), gas block (5) |
| AR-15 20" | 20.0" | 36,567 ₽ | -29 | -6% | muzzle (34), gas block (5) |

**Other main parts:** receiver 7 (on the gun); handguard 35 (on the receiver); gas block 5 (on the receiver → barrel); stock 15 (on the gun); pistol grip 30 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 34 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71).

**Factory build:**

```
mod_charge: ADAR  [11 options (required)]
mod_magazine: GEN M3  [20 options]
mod_pistol_grip: ADAR wood  [30 options (required)]
mod_reciever: ADAR  [7 options (required)]
  mod_barrel: ADAR 16"  [7 options (required)]
    mod_gas_block: M4A1  [5 options (required)]
    mod_muzzle: ADAR  [34 options]
  mod_handguard: ADAR wood  [35 options (required)]
mod_stock: ADAR  [15 options (required)]
```

#### ASh-12 12.7x55 assault rifle (ASh-12)

Caliber: 127x55 · factory build price: 113,705 ₽ · id `5cadfbf7ae92152ac412eeef`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** handguard 38 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the gun, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (70); scope: `mod_scope` (63).

**Factory build:**

```
mod_handguard: ASh-12  [38 options]
  mod_foregrip: ASh-12  [37 options]
mod_magazine: ASh-12  [2 options]
mod_muzzle: ASh-12  [2 options]
mod_scope: ASh-12 CH  [70 options]
mod_sight_front: ASh-12 FS  [9 options]
```

#### Aklys Defense Velociraptor .300 Blackout assault rifle (Velociraptor .300 BLK)

Caliber: 762x35 · factory build price: 119,642 ₽ · id `674d6121c09f69dfb201a888`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 5 (on the gun); handguard 1 (on the gun); pistol grip 26 (on the gun); magazine 3 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount_000` (16); gun: `mod_scope` (22); scope: `mod_scope` (2).

**Factory build:**

```
mod_handguard: Vel HG  [1 options (required)]
mod_magazine: C-10 AK  [3 options]
mod_pistol_grip: MFT47  [26 options (required)]
mod_reciever: RD-704 DC  [5 options]
mod_scope: RM33  [22 options]
  mod_scope: RMR  [2 options]
mod_stock_000: Zhukov-S  [14 options]
```

#### CMMG Mk47 Mutant 7.62x39 assault rifle (Mk47)

Caliber: 762x39 · factory build price: 106,051 ₽ · id `606587252535c57a13424cfd`

**Barrel:** on the receiver, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk47 254mm **(factory)** | 10.0" | 26,300 ₽ | -7 | -2% | muzzle (25), gas block (2) |
| Mk47 409mm | 16.1" | 29,567 ₽ | -19 | -4% | muzzle (25), gas block (2) |

**Other main parts:** receiver 1 (on the gun); handguard 7 (on the receiver); gas block 2 (on the receiver → barrel); pistol grip 28 (on the gun); magazine 16 (on the gun).

**Muzzle:** on the receiver → barrel, 25 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_001` (4); receiver → handguard: `mod_scope` (1).

**Factory build:**

```
mod_charge: Mk47 Ambi  [1 options (required)]
mod_magazine: GEN M3  [16 options]
mod_pistol_grip: MOE AR15  [28 options (required)]
mod_reciever: Mk47 Resolute  [1 options (required)]
  mod_barrel: Mk47 254mm  [2 options (required)]
    mod_gas_block: CMMG  [2 options (required)]
    mod_muzzle: SV Brake  [25 options]
  mod_handguard: MK3 RML9  [7 options (required)]
    mod_sight_front: MBUS FS  [9 options]
  mod_sight_rear: MBUS RS  [11 options]
mod_stock_001: CMMG  [16 options (required)]
  mod_stock_000: RipStock  [28 options]
```

#### Colt M4A1 5.56x45 assault rifle (M4A1)

Caliber: 556x45NATO · factory build price: 64,191 ₽ · id `5447a9cd4bdc2dbd208b4567`

**Barrel:** on the receiver, 7 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AR-15 10.3" | 10.2" | 19,118 ₽ | -7 | -2% | muzzle (34), gas block (5) |
| BA Hanson 13.7" | 13.7" | 24,567 ₽ | -12 | -3% | muzzle (34), gas block (4), launcher (1) |
| AR-15 14.5" **(factory)** | 14.6" | 24,567 ₽ | -14 | -3% | muzzle (34), gas block (5), launcher (1) |
| ADAR 16" | 16.0" | 16,200 ₽ | -15 | -4% | muzzle (34), gas block (5) |
| BA Hanson 16" | 16.0" | 31,567 ₽ | -15 | -5% | muzzle (34), gas block (2) |
| AR-15 18" | 18.0" | 31,567 ₽ | -22 | -5% | muzzle (34), gas block (5) |
| AR-15 20" | 20.0" | 36,567 ₽ | -29 | -6% | muzzle (34), gas block (5) |

**Other main parts:** receiver 7 (on the gun); handguard 35 (on the receiver); gas block 5 (on the receiver → barrel); stock 15 (on the gun); pistol grip 30 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 34 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → rear sight: `mod_scope` (4).

**Factory build:**

```
mod_charge: AR-15  [11 options (required)]
mod_magazine: STANAG  [20 options]
mod_pistol_grip: A2  [30 options (required)]
mod_reciever: M4A1  [7 options (required)]
  mod_barrel: AR-15 14.5"  [7 options (required)]
    mod_gas_block: M4A1  [5 options (required)]
    mod_muzzle: USGI A2  [34 options]
  mod_handguard: M4 Carbine  [35 options (required)]
    mod_handguard: M4 Carbine  [1 options]
  mod_sight_rear: CHandle  [11 options]
mod_stock: Carbine  [15 options (required)]
  mod_stock_000: M4SS  [28 options]
```

#### DS Arms SA58 7.62x51 assault rifle (SA58)

Caliber: 762x51 · factory build price: 101,968 ₽ · id `5b0bbe4e5acfc40dc528a72d`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| SA58 11" **(factory)** | 11.0" | 21,337 ₽ | -8 | -2% | muzzle (26) |
| SA58 16" | 16.0" | 23,397 ₽ | -18 | -6% | muzzle (26) |
| SA58 21" | 21.0" | 33,060 ₽ | -28 | -8% | muzzle (26) |

**Other main parts:** receiver 2 (on the gun); handguard 8 (on the gun); stock 6 (on the gun); pistol grip 3 (on the gun); magazine 6 (on the gun).

**Muzzle:** on the barrel, 26 options (with the factory parts).

**Optics and rails (factory build):** handguard: `mod_mount` (8); receiver: `mod_scope` (70).

**Factory build:**

```
mod_barrel: SA58 11"  [3 options (required)]
  mod_muzzle: SA58 3-pr.  [26 options]
mod_handguard: SA58 4Rail  [8 options (required)]
mod_magazine: SA58/FAL  [6 options]
mod_pistol_grip: SAW SA58  [3 options (required)]
mod_reciever: SA58 ED  [2 options]
mod_sight_rear: SA58 Holland  [1 options]
mod_stock: SA58 adpt.  [6 options]
  mod_stock_000: Carbine  [16 options]
    mod_stock_000: MOE  [28 options]
      mod_stock: MOE RBP  [1 options]
```

#### Desert Tech MDR 5.56x45 assault rifle (MDR)

Caliber: 556x45NATO · factory build price: 101,509 ₽ · id `5c488a752e221602b412af63`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MDR 556 16" **(factory)** | 16.0" | 37,267 ₽ | -6 | -9% | muzzle (34) |

**Other main parts:** handguard 2 (on the gun); pistol grip 2 (on the gun); magazine 19 (on the gun).

**Muzzle:** on the barrel, 34 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (69); handguard: `mod_mount_000` (9); handguard: `mod_mount_001` (3); handguard: `mod_mount_002` (4).

**Factory build:**

```
mod_barrel: MDR 556 16"  [1 options (required)]
  mod_muzzle: MDR 556  [34 options]
mod_handguard: MDR  [2 options (required)]
mod_magazine: GEN M3  [19 options]
mod_pistol_grip: MDR  [2 options (required)]
```

#### Desert Tech MDR 7.62x51 assault rifle (MDR)

Caliber: 762x51 · factory build price: 131,834 ₽ · id `5dcbd56fdbd3d91b3e5468d5`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MDR 762 16" **(factory)** | 16.0" | 49,267 ₽ | -6 | -10% | muzzle (23) |

**Other main parts:** handguard 2 (on the gun); pistol grip 2 (on the gun); magazine 6 (on the gun).

**Muzzle:** on the barrel, 23 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (69); handguard: `mod_mount_000` (9); handguard: `mod_mount_001` (3); handguard: `mod_mount_002` (4).

**Factory build:**

```
mod_barrel: MDR 762 16"  [1 options (required)]
  mod_muzzle: MDR 762  [23 options]
mod_handguard: MDR Black  [2 options (required)]
mod_magazine: PMAG 7.62  [6 options]
mod_pistol_grip: MDR Black  [2 options (required)]
```

#### FN SCAR-H 7.62x51 assault rifle (Mk 17)

Caliber: 762x51 · factory build price: 119,963 ₽ · id `6183afd850224f204c1da514`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk17 13" | 13.0" | 42,200 ₽ | -6 | -3% | muzzle (26), front sight (1) |
| Mk17 16" | 16.0" | 38,000 ₽ | -13 | -6% | muzzle (26), front sight (1) |
| Mk17 20" **(factory)** | 20.0" | 44,500 ₽ | -22 | -10% | muzzle (25), front sight (1) |

**Other main parts:** receiver 2 (on the gun); stock 5 (on the gun); pistol grip 28 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the receiver → barrel, 25 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver: `mod_mount_000` (7); receiver: `mod_mount_001` (5); receiver: `mod_mount_002` (1); receiver → mount: `mod_mount` (1).

**Factory build:**

```
mod_charge: SCAR CH  [1 options (required)]
mod_magazine: Mk17  [2 options]
mod_pistol_grip: A2  [28 options (required)]
mod_reciever: Mk17  [2 options (required)]
  mod_barrel: Mk17 20"  [3 options (required)]
    mod_muzzle: SCAR-SD 762  [25 options]
    mod_sight_front: SCAR FS  [1 options]
  mod_mount_000: SCAR bott.  [7 options (required)]
  mod_mount_001: SCAR side  [5 options]
  mod_sight_rear: SCAR RS  [12 options]
mod_stock: SCAR fold.  [5 options (required)]
  mod_stock_001: SCAR retr.  [4 options (required)]
    mod_stock: SCAR rbp  [1 options]
  mod_stock_002: SCAR  [2 options]
```

#### FN SCAR-H 7.62x51 assault rifle (FDE) (Mk 17)

Caliber: 762x51 · factory build price: 118,149 ₽ · id `6165ac306ef05c2ce828ef74`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk17 13" | 13.0" | 42,200 ₽ | -6 | -3% | muzzle (26), front sight (1) |
| Mk17 16" **(factory)** | 16.0" | 38,000 ₽ | -13 | -6% | muzzle (26), front sight (1) |
| Mk17 20" | 20.0" | 44,500 ₽ | -22 | -10% | muzzle (25), front sight (1) |

**Other main parts:** receiver 2 (on the gun); stock 5 (on the gun); pistol grip 28 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the receiver → barrel, 26 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver: `mod_mount_000` (7); receiver: `mod_mount_001` (5); receiver: `mod_mount_002` (1); receiver → mount: `mod_mount` (1).

**Factory build:**

```
mod_charge: SCAR CH  [1 options (required)]
mod_magazine: Mk17  [2 options]
mod_pistol_grip: ECS FDE  [28 options (required)]
mod_reciever: Mk17  [2 options (required)]
  mod_barrel: Mk17 16"  [3 options (required)]
    mod_muzzle: SCAR-SD 762  [26 options]
    mod_sight_front: SCAR FS  [1 options]
  mod_mount_000: SCAR bott.  [7 options (required)]
  mod_mount_001: SCAR side  [5 options]
  mod_sight_rear: SCAR RS  [12 options]
mod_stock: SCAR fold.  [5 options (required)]
  mod_stock_001: SCAR retr.  [4 options (required)]
    mod_stock: SCAR rbp  [1 options]
  mod_stock_002: SCAR  [2 options]
```

#### FN SCAR-H X-17 7.62x51 assault rifle (X-17)

Caliber: 762x51 · id `676176d362e0497044079f4c`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk17 13" | 13.0" | 42,200 ₽ | -6 | -3% | muzzle (26), front sight (1) |
| Mk17 16" | 16.0" | 38,000 ₽ | -13 | -6% | muzzle (26), front sight (1) |
| Mk17 20" | 20.0" | 44,500 ₽ | -22 | -10% | muzzle (25), front sight (1) |

**Other main parts:** receiver 2 (on the gun); stock 5 (on the gun); pistol grip 28 (on the gun); magazine 6 (on the gun).

**Muzzle:** no muzzle slot.

_No factory build in the game data._

#### FN SCAR-L 5.56x45 assault rifle (Mk 16)

Caliber: 556x45NATO · factory build price: 93,163 ₽ · id `6184055050224f204c1da540`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk16 10" | 10.0" | 30,500 ₽ | -5 | -2% | muzzle (35), front sight (1) |
| Mk16 14" | 14.0" | 24,000 ₽ | -13 | -4% | muzzle (35), front sight (1) |
| Mk16 18" **(factory)** | 18.0" | 32,000 ₽ | -19 | -6% | muzzle (35), front sight (1) |

**Other main parts:** receiver 2 (on the gun); stock 5 (on the gun); pistol grip 28 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 35 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver: `mod_mount_000` (7); receiver: `mod_mount_001` (5); receiver: `mod_mount_002` (1); receiver → mount: `mod_mount` (1).

**Factory build:**

```
mod_charge: SCAR CH  [1 options (required)]
mod_magazine: Mk16  [20 options]
mod_pistol_grip: A2  [28 options (required)]
mod_reciever: Mk16  [2 options (required)]
  mod_barrel: Mk16 18"  [3 options (required)]
    mod_muzzle: Mk16 556  [35 options]
    mod_sight_front: SCAR FS  [1 options]
  mod_mount_000: SCAR bott.  [7 options (required)]
  mod_mount_001: SCAR side  [5 options]
  mod_sight_rear: SCAR RS  [12 options]
mod_stock: SCAR fold.  [5 options (required)]
  mod_stock_001: SCAR retr.  [4 options (required)]
    mod_stock: SCAR rbp  [1 options]
  mod_stock_002: SCAR  [2 options]
```

#### FN SCAR-L 5.56x45 assault rifle (FDE) (Mk 16)

Caliber: 556x45NATO · factory build price: 88,349 ₽ · id `618428466ef05c2ce828f218`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk16 10" | 10.0" | 30,500 ₽ | -5 | -2% | muzzle (35), front sight (1) |
| Mk16 14" **(factory)** | 14.0" | 24,000 ₽ | -13 | -4% | muzzle (35), front sight (1) |
| Mk16 18" | 18.0" | 32,000 ₽ | -19 | -6% | muzzle (35), front sight (1) |

**Other main parts:** receiver 2 (on the gun); stock 5 (on the gun); pistol grip 28 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 35 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver: `mod_mount_000` (7); receiver: `mod_mount_001` (5); receiver: `mod_mount_002` (1); receiver → mount: `mod_mount` (1).

**Factory build:**

```
mod_charge: SCAR CH  [1 options (required)]
mod_magazine: Mk16  [20 options]
mod_pistol_grip: ECS FDE  [28 options (required)]
mod_reciever: Mk16  [2 options (required)]
  mod_barrel: Mk16 14"  [3 options (required)]
    mod_muzzle: Mk16 556  [35 options]
    mod_sight_front: SCAR FS  [1 options]
  mod_mount_000: SCAR bott.  [7 options (required)]
  mod_mount_001: SCAR side  [5 options]
  mod_sight_rear: SCAR RS  [12 options]
mod_stock: SCAR fold.  [5 options (required)]
  mod_stock_001: SCAR retr.  [4 options (required)]
    mod_stock: SCAR rbp  [1 options]
  mod_stock_002: SCAR  [2 options]
```

#### HK 416A5 5.56x45 assault rifle (HK 416A5)

Caliber: 556x45NATO · factory build price: 88,157 ₽ · id `5bb2475ed4351e00853264e3`

**Barrel:** on the receiver, 5 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 416 10.6" | 10.4" | 21,130 ₽ | -5 | -1% | muzzle (26), gas block (1) |
| 416 11" | 11.0" | 24,130 ₽ | -8 | -2% | muzzle (34), gas block (1) |
| 416 14.5" **(factory)** | 14.5" | 27,400 ₽ | -15 | -3% | muzzle (34), gas block (1) |
| 416 16.5" | 16.5" | 33,500 ₽ | -20 | -5% | muzzle (34), gas block (1) |
| 416 20" | 19.9" | 37,700 ₽ | -30 | -7% | muzzle (33), gas block (1) |

**Other main parts:** receiver 1 (on the gun); handguard 8 (on the receiver); gas block 1 (on the receiver → barrel); stock 7 (on the gun); pistol grip 28 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 34 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → handguard: `mod_scope` (1).

**Factory build:**

```
mod_charge: Ext. Latch  [11 options (required)]
mod_magazine: HK Steel  [20 options]
mod_pistol_grip: Battle Grip  [28 options (required)]
mod_reciever: 416A5  [1 options (required)]
  mod_barrel: 416 14.5"  [5 options (required)]
    mod_gas_block: 416A5  [1 options (required)]
    mod_muzzle: USGI A2  [34 options]
  mod_handguard: 416 4Rail  [8 options (required)]
  mod_sight_rear: 416A5 RS  [11 options]
mod_stock: Enhanced Tube  [7 options (required)]
  mod_stock_000: Slim Line  [28 options]
```

#### HK G36 5.56x45 assault rifle (G36)

Caliber: 556x45NATO · factory build price: 74,250 ₽ · id `623063e994fc3f7b302a9696`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| G36 228mm | 9.0" | 14,000 ₽ | -8 | -2% | muzzle (37), gas block (1) |
| G36 318mm | 12.5" | 16,500 ₽ | -12 | -3% | muzzle (37), gas block (1) |
| G36 480mm **(factory)** | 18.9" | 18,600 ₽ | -16 | -4% | muzzle (37), gas block (1) |

**Other main parts:** handguard 5 (on the gun); gas block 1 (on the barrel); stock 4 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the barrel, 37 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (2); gun: `mod_scope` (4); scope: `mod_scope` (2).

**Factory build:**

```
mod_barrel: G36 480mm  [3 options (required)]
  mod_gas_block: G36 block  [1 options (required)]
  mod_muzzle: G36 long  [37 options]
mod_handguard: G36 6-vent  [5 options (required)]
mod_magazine: G36  [17 options]
mod_mount: G36 std.  [2 options (required)]
mod_scope: HKV 3x  [4 options]
  mod_scope: RV  [2 options]
mod_stock: G36  [4 options]
```

#### Kalashnikov AK-101 5.56x45 assault rifle (AK-101)

Caliber: 556x45NATO · factory build price: 45,102 ₽ · id `5ac66cb05acfc40198510a10`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 7 (on the gun); pistol grip 25 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 8 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74M  [32 options (required)]
mod_magazine: 6L29  [3 options]
mod_muzzle: AK-101  [8 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: AK-74M DC  [7 options]
mod_sight_rear: AK-74M RS  [7 options]
mod_stock: AK-74M  [7 options]
```

#### Kalashnikov AK-102 5.56x45 assault rifle (AK-102)

Caliber: 556x45NATO · factory build price: 61,049 ₽ · id `5ac66d015acfc400180ae6e4`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 4 (on the gun); stock 7 (on the gun); pistol grip 25 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 8 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [4 options (required)]
  mod_handguard: AK-74M  [32 options (required)]
mod_magazine: 6L29  [3 options]
mod_muzzle: AK-102  [8 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: AK-74M DC  [7 options]
mod_sight_rear: AK-105 RS  [7 options]
mod_stock: AK-74M  [7 options]
```

#### Kalashnikov AK-103 7.62x39 assault rifle (AK-103)

Caliber: 762x39 · factory build price: 43,877 ₽ · id `5ac66d2e5acfc43b321d4b53`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 7 (on the gun); pistol grip 25 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 11 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74M  [32 options (required)]
mod_magazine: AK-103  [17 options]
mod_muzzle: AK-103  [11 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: AK-74M DC  [7 options]
mod_sight_rear: AK-74M RS  [7 options]
mod_stock: AK-74M  [7 options]
```

#### Kalashnikov AK-104 7.62x39 assault rifle (AK-104)

Caliber: 762x39 · factory build price: 49,438 ₽ · id `5ac66d725acfc43b321d4b60`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 4 (on the gun); stock 7 (on the gun); pistol grip 25 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 11 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [4 options (required)]
  mod_handguard: AK-74M  [32 options (required)]
mod_magazine: AK-103  [17 options]
mod_muzzle: AK-104  [11 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: AK-74M DC  [7 options]
mod_sight_rear: AK-105 RS  [7 options]
mod_stock: AK-74M  [7 options]
```

#### Kalashnikov AK-105 5.45x39 assault rifle (AK-105)

Caliber: 545x39 · factory build price: 40,452 ₽ · id `5ac66d9b5acfc4001633997a`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 4 (on the gun); stock 7 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [4 options (required)]
  mod_handguard: AK-74M  [32 options (required)]
mod_magazine: 6L23  [12 options]
mod_muzzle: AK-105  [14 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: AK-74M DC  [7 options]
mod_sight_rear: AK-105 RS  [7 options]
mod_stock: AK-74M  [7 options]
```

#### Kalashnikov AK-12 5.45x39 assault rifle (AK-12)

Caliber: 545x39 · factory build price: 78,397 ₽ · id `6499849fc93611967b034949`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gun); handguard 1 (on the gun); gas block 1 (on the gun); stock 28 (on the stock); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 2 options (with the factory parts).

**Optics and rails (factory build):** handguard: `mod_mount_001` (1); receiver: `mod_scope` (71).

**Factory build:**

```
mod_gas_block: AK-12 gas  [1 options (required)]
mod_handguard: AK-12 HG  [1 options (required)]
  mod_mount_001: RPK-16 rail  [1 options]
mod_magazine: AK-12 old  [12 options]
mod_muzzle: AK-12 MB  [2 options]
mod_pistol_grip: AK-12  [25 options (required)]
mod_reciever: AK-12 DC  [1 options]
  mod_sight_rear: AK-12 RSM  [2 options]
    mod_sight_rear: AK-12 RS  [5 options]
mod_stock_001: AK-12 BT  [6 options]
  mod_stock: AK-12  [28 options]
```

#### Kalashnikov AK-74 5.45x39 assault rifle (AK-74)

Caliber: 545x39 · factory build price: 31,476 ₽ · id `5bf3e03b0db834001d2c4a9c`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 14 (on the gun); pistol grip 26 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74 wood  [32 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: AK-74  [14 options]
mod_pistol_grip: AKS-74U bak.  [26 options (required)]
mod_reciever: AK-74 DC  [7 options]
mod_sight_rear: AK-74 RS  [7 options]
mod_stock: AK-74 wood  [14 options]
```

#### Kalashnikov AK-74M 5.45x39 assault rifle (AK-74M)

Caliber: 545x39 · factory build price: 35,813 ₽ · id `5ac4cd105acfc40016339859`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 7 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74M  [32 options (required)]
mod_magazine: 6L23  [12 options]
mod_muzzle: AK-74M  [14 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: AK-74M DC  [7 options]
mod_sight_rear: AK-74M RS  [7 options]
mod_stock: AK-74M  [7 options]
```

#### Kalashnikov AK-74N 5.45x39 assault rifle (AK-74N)

Caliber: 545x39 · factory build price: 32,898 ₽ · id `5644bd2b4bdc2d3b4c8b4572`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 14 (on the gun); pistol grip 26 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74 wood  [32 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: AK-74  [14 options]
mod_pistol_grip: AK-74 bak.  [26 options (required)]
mod_reciever: AK-74 DC  [7 options]
mod_sight_rear: AK-74 RS  [7 options]
mod_stock: AK-74 wood  [14 options]
```

#### Kalashnikov AKM 7.62x39 assault rifle (AKM)

Caliber: 762x39 · factory build price: 39,512 ₽ · id `59d6088586f774275f37482f`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 14 (on the gun); pistol grip 26 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 16 options (with the factory parts).

**Factory build:**

```
mod_gas_block: AKM gas  [8 options (required)]
  mod_handguard: AKM wood  [32 options (required)]
mod_magazine: AK55  [17 options]
mod_muzzle: AKM  [16 options]
mod_pistol_grip: AKM bak.  [26 options (required)]
mod_reciever: AKM DC  [7 options]
mod_sight_rear: AKM RS  [4 options]
mod_stock: AKM wood  [14 options]
```

#### Kalashnikov AKMN 7.62x39 assault rifle (AKMN)

Caliber: 762x39 · factory build price: 44,213 ₽ · id `5a0ec13bfcdbcb00165aa685`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 14 (on the gun); pistol grip 26 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 16 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AKM gas  [8 options (required)]
  mod_handguard: AKM wood  [32 options (required)]
mod_magazine: 6L10  [17 options]
mod_muzzle: AKM  [16 options]
mod_pistol_grip: AKM bak.  [26 options (required)]
mod_reciever: AKM DC  [7 options]
mod_sight_rear: AKM RS  [4 options]
mod_stock: AKM wood  [14 options]
```

#### Kalashnikov AKMS 7.62x39 assault rifle (AKMS)

Caliber: 762x39 · factory build price: 38,415 ₽ · id `59ff346386f77477562ff5e2`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 1 (on the stock akms); magazine 17 (on the gun).

**Muzzle:** on the gun, 16 options (with the factory parts).

**Factory build:**

```
mod_gas_block: AKM gas  [8 options (required)]
  mod_handguard: AKM wood  [32 options (required)]
mod_magazine: AKMS al.  [17 options]
mod_muzzle: AKM  [16 options]
mod_pistol_grip_akms: AKM wood  [25 options (required)]
mod_reciever: AKM DC  [7 options]
mod_sight_rear: AKM RS  [4 options]
mod_stock_akms: AKMS  [3 options]
```

#### Kalashnikov AKMSN 7.62x39 assault rifle (AKMSN)

Caliber: 762x39 · factory build price: 39,507 ₽ · id `5abcbc27d8ce8700182eceeb`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 1 (on the stock akms); magazine 17 (on the gun).

**Muzzle:** on the gun, 16 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_001` (19).

**Factory build:**

```
mod_gas_block: AKM gas  [8 options (required)]
  mod_handguard: AKM wood  [32 options (required)]
mod_magazine: AKMS al.  [17 options]
mod_muzzle: VPO-136  [16 options]
mod_pistol_grip_akms: AKM wood  [25 options (required)]
mod_reciever: AKM DC  [7 options]
mod_sight_rear: AKM RS  [4 options]
mod_stock_akms: AKMSN  [3 options]
```

#### Kalashnikov AKS-74 5.45x39 assault rifle (AKS-74)

Caliber: 545x39 · factory build price: 33,098 ₽ · id `5bf3e0490db83400196199af`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74 wood  [32 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: AK-74  [14 options]
mod_pistol_grip: AKS-74U bak.  [25 options (required)]
mod_reciever: AK-74 DC  [7 options]
mod_sight_rear: AK-74 RS  [7 options]
mod_stock: AKS-74  [4 options]
```

#### Kalashnikov AKS-74N 5.45x39 assault rifle (AKS-74N)

Caliber: 545x39 · factory build price: 34,928 ₽ · id `5ab8e9fcd8ce870019439434`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AK-74 gas  [8 options (required)]
  mod_handguard: AK-74 wood  [32 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: AK-74  [14 options]
mod_pistol_grip: AKS-74U bak.  [25 options (required)]
mod_reciever: AK-74 DC  [7 options]
mod_sight_rear: AK-74 RS  [7 options]
mod_stock: AKS-74  [4 options]
```

#### Kalashnikov AKS-74U 5.45x39 assault rifle (AKS-74U)

Caliber: 545x39 · factory build price: 22,573 ₽ · id `57dc2fa62459775949412633`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 3 (on the gun); handguard 5 (on the gas block); gas block 1 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_mount_000` (1).

**Factory build:**

```
mod_gas_block: AKS-74U gas  [1 options (required)]
  mod_handguard: AKS-74U  [5 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: AKS-74U  [14 options]
mod_pistol_grip: AKS-74U bak.  [25 options (required)]
mod_reciever: AKS-74U DC  [3 options]
mod_stock: AKS-74U  [4 options]
```

#### Kalashnikov AKS-74UB 5.45x39 assault rifle (AKS-74UB)

Caliber: 545x39 · factory build price: 64,978 ₽ · id `5839a40f24597726f856b511`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 3 (on the gun); handguard 5 (on the gas block); gas block 1 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 13 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19).

**Factory build:**

```
mod_gas_block: AKS-74U gas  [1 options (required)]
  mod_handguard: AKS-74U  [5 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: PBS-4  [13 options]
mod_pistol_grip: AK-74 bak.  [25 options (required)]
mod_reciever: AKS-74UB DC  [3 options]
mod_stock: AKS-74U  [4 options]
```

#### Kalashnikov AKS-74UN 5.45x39 assault rifle (AKS-74UN)

Caliber: 545x39 · factory build price: 28,300 ₽ · id `583990e32459771419544dd2`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 3 (on the gun); handguard 5 (on the gas block); gas block 1 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19); receiver: `mod_mount_000` (1).

**Factory build:**

```
mod_gas_block: AKS-74U gas  [1 options (required)]
  mod_handguard: AKS-74U  [5 options (required)]
mod_magazine: 6L20  [12 options]
mod_muzzle: AKS-74U  [14 options]
mod_pistol_grip: AK-74 bak.  [25 options (required)]
mod_reciever: AKS-74U DC  [3 options]
mod_stock: AKS-74U  [4 options]
```

#### Lone Star TX-15 DML 5.56x45 carbine (TX-15 DML)

Caliber: 556x45NATO · factory build price: 196,220 ₽ · id `5d43021ca4b9362eab4b5e25`

**Barrel:** on the receiver, 7 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AR-15 10.3" | 10.2" | 19,118 ₽ | -7 | -2% | muzzle (34), gas block (5) |
| BA Hanson 13.7" | 13.7" | 24,567 ₽ | -12 | -3% | muzzle (34), gas block (4), launcher (1) |
| AR-15 14.5" | 14.6" | 24,567 ₽ | -14 | -3% | muzzle (34), gas block (5), launcher (1) |
| ADAR 16" | 16.0" | 16,200 ₽ | -15 | -4% | muzzle (34), gas block (5) |
| BA Hanson 16" | 16.0" | 31,567 ₽ | -15 | -5% | muzzle (34), gas block (2) |
| AR-15 18" **(factory)** | 18.0" | 31,567 ₽ | -22 | -5% | muzzle (34), gas block (5) |
| AR-15 20" | 20.0" | 36,567 ₽ | -29 | -6% | muzzle (34), gas block (5) |

**Other main parts:** receiver 7 (on the gun); handguard 28 (on the receiver); gas block 5 (on the receiver → barrel); stock 15 (on the gun); pistol grip 31 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 34 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → handguard: `mod_scope` (1); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_002` (4); receiver → handguard: `mod_mount_003` (4); receiver → handguard: `mod_mount_004` (5); receiver → handguard: `mod_mount_001` (2).

**Factory build:**

```
mod_charge: Raptor  [11 options (required)]
mod_magazine: GEN M3  [20 options]
mod_pistol_grip: MOE AR15  [31 options (required)]
mod_reciever: TX15 LW  [7 options (required)]
  mod_barrel: AR-15 18"  [7 options (required)]
    mod_gas_block: MK12  [5 options (required)]
    mod_muzzle: 223CB  [34 options]
      mod_muzzle: Ultra 5  [1 options]
  mod_handguard: Ion Lite  [28 options (required)]
    mod_foregrip: M-LOK 4.1"  [9 options]
    mod_mount_004: M-LOK 2.5"  [5 options]
mod_stock: Carbine  [15 options (required)]
  mod_stock_000: PRS GEN3  [28 options]
```

#### Master Hand (Master Hand)

Caliber: 9x18PM · id `5ae083b25acfc4001a5fc702`

Not buildable: no attachment slots.
#### Molot Arms VPO-136 Vepr-KM 7.62x39 carbine (VPO-136 Vepr-KM)

Caliber: 762x39 · factory build price: 27,128 ₽ · id `59e6152586f77473dc057aa1`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 14 (on the gun); pistol grip 26 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 15 options (with the factory parts).

**Factory build:**

```
mod_gas_block: Molot gas  [8 options (required)]
  mod_handguard: VPO-136  [32 options (required)]
mod_magazine: AK al.  [17 options]
mod_muzzle: VPO-136  [15 options]
mod_pistol_grip: Molot bak.  [26 options (required)]
mod_reciever: Molot DC  [7 options]
mod_sight_rear: AKM RS  [3 options]
mod_stock: VPO-136  [14 options]
```

#### Molot Arms VPO-209 .366 TKM carbine (VPO-209)

Caliber: 366TKM · factory build price: 29,730 ₽ · id `59e6687d86f77411d949b251`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 7 (on the gun); handguard 32 (on the gas block); gas block 8 (on the gun); stock 14 (on the gun); pistol grip 26 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 2 options (with the factory parts).

**Factory build:**

```
mod_gas_block: Molot gas  [8 options (required)]
  mod_handguard: VPO-209  [32 options (required)]
mod_magazine: AK al.  [17 options]
mod_muzzle: VPO-209  [2 options]
mod_pistol_grip: Molot bak.  [26 options (required)]
mod_reciever: Molot DC  [7 options]
mod_sight_rear: VPO-209 RS  [2 options]
mod_stock: VPO-209  [14 options]
```

#### Radian Weapons Model 1 FA 5.56x45 assault rifle (Model 1)

Caliber: 556x45NATO · factory build price: 168,870 ₽ · id `6895bb82c4519957df062f82`

**Barrel:** on the receiver, 7 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AR-15 10.3" | 10.2" | 19,118 ₽ | -7 | -2% | muzzle (34), gas block (5) |
| BA Hanson 13.7" | 13.7" | 24,567 ₽ | -12 | -3% | muzzle (34), gas block (4), launcher (1) |
| AR-15 14.5" | 14.6" | 24,567 ₽ | -14 | -3% | muzzle (34), gas block (5), launcher (1) |
| ADAR 16" | 16.0" | 16,200 ₽ | -15 | -4% | muzzle (34), gas block (5) |
| BA Hanson 16" **(factory)** | 16.0" | 31,567 ₽ | -15 | -5% | muzzle (34), gas block (2) |
| AR-15 18" | 18.0" | 31,567 ₽ | -22 | -5% | muzzle (34), gas block (5) |
| AR-15 20" | 20.0" | 36,567 ₽ | -29 | -6% | muzzle (34), gas block (5) |

**Other main parts:** receiver 7 (on the gun); handguard 31 (on the receiver); gas block 2 (on the receiver → barrel); stock 15 (on the gun); pistol grip 30 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 34 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → handguard: `mod_scope` (1); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_001` (4); receiver → handguard: `mod_mount_002` (5).

**Factory build:**

```
mod_charge: Raptor-SD  [11 options (required)]
mod_magazine: GEN M3  [20 options]
mod_pistol_grip: MOE AR15  [30 options (required)]
mod_reciever: Model 1  [7 options (required)]
  mod_barrel: BA Hanson 16"  [7 options (required)]
    mod_gas_block: MK12  [2 options (required)]
    mod_muzzle: Aeroknox  [34 options]
  mod_handguard: Radian 14"  [31 options (required)]
    mod_sight_front: MBUS FS  [9 options]
  mod_sight_rear: MBUS RS  [11 options]
mod_stock: ARE  [15 options (required)]
  mod_stock_000: MOE  [28 options]
```

#### Rifle Dynamics RD-704 7.62x39 assault rifle (RD-704)

Caliber: 762x39 · factory build price: 102,338 ₽ · id `628a60ae6b1d481ff772e9c8`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 8 (on the gun); gas block 1 (on the gun); stock 18 (on the stock); pistol grip 26 (on the gun); magazine 17 (on the gun).

**Muzzle:** on the gun, 23 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19); gas block: `mod_mount_000` (1); gas block: `mod_mount_001` (2).

**Factory build:**

```
mod_gas_block: ION Lite 9"  [1 options (required)]
mod_magazine: AK55  [17 options]
mod_muzzle: Keymount  [23 options]
mod_pistol_grip: TD BG  [26 options (required)]
mod_reciever: RD-704 DC  [8 options]
mod_sight_rear: V2 ERS  [7 options]
mod_stock_000: AKtoM4  [14 options]
  mod_stock: Carbine  [18 options]
    mod_stock_000: SBA3  [28 options]
```

#### SAG AK-545 5.45x39 carbine (AK-545)

Caliber: 545x39 · factory build price: 78,320 ₽ · id `628b5638ad252a16da6dd245`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gas block → handguard); handguard 1 (on the gas block); gas block 1 (on the gun); stock 28 (on the stock); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gas block → handguard: `mod_mount_000` (3); gas block → handguard: `mod_mount_001` (3); gas block → handguard: `mod_scope` (1); gas block → handguard → receiver: `mod_scope` (70).

**Factory build:**

```
mod_gas_block: Mk.2.1  [1 options (required)]
  mod_handguard: SAG Mk.3  [1 options (required)]
    mod_reciever: AK-545 DC  [1 options]
      mod_sight_rear: AK-545 RS  [1 options]
mod_magazine: 6L23  [12 options]
mod_muzzle: AK-74M  [14 options]
mod_pistol_grip: AK-EPG  [25 options (required)]
mod_stock_000: SAG tube  [1 options]
  mod_stock: M4SS  [28 options]
```

#### SAG AK-545 Short 5.45x39 carbine (AK-545 Short)

Caliber: 545x39 · factory build price: 88,904 ₽ · id `628b9c37a733087d0d7fe84b`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gas block → handguard); handguard 1 (on the gas block); gas block 1 (on the gun); stock 28 (on the stock); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the gun, 14 options (with the factory parts).

**Optics and rails (factory build):** gas block → handguard: `mod_mount_000` (3); gas block → handguard: `mod_mount_001` (3); gas block → handguard: `mod_scope` (1); gas block → handguard → receiver: `mod_scope` (70).

**Factory build:**

```
mod_gas_block: Mk.2.1  [1 options (required)]
  mod_handguard: SAG Mk.3  [1 options (required)]
    mod_reciever: AK-545 DC  [1 options]
      mod_sight_rear: AK-545 RS  [1 options]
mod_magazine: 6L23  [12 options]
mod_muzzle: PWS CQB 74  [14 options]
mod_pistol_grip: AK-EPG  [25 options (required)]
mod_stock_000: SAG tube  [1 options]
  mod_stock: M4SS  [28 options]
```

#### SIG MCX .300 Blackout assault rifle (MCX .300 BLK)

Caliber: 762x35 · factory build price: 82,202 ₽ · id `5fbcc1d9016cce60e8341ab3`

**Barrel:** on the receiver, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MCX 6.75" | 6.7" | 16,118 ₽ | -4 | -3% | muzzle (4), gas block (1) |
| MCX 9" **(factory)** | 9.0" | 19,418 ₽ | -6 | -5% | muzzle (3), gas block (1) |

**Other main parts:** receiver 1 (on the gun); handguard 2 (on the receiver); gas block 1 (on the receiver → barrel); stock 8 (on the gun); pistol grip 28 (on the gun); magazine 20 (on the gun).

**Muzzle:** on the receiver → barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (70); receiver: `mod_mount` (1); receiver → handguard: `mod_mount_000` (5); receiver → handguard: `mod_mount_001` (5).

**Factory build:**

```
mod_charge: MCX  [1 options (required)]
mod_magazine: STANAG  [20 options]
mod_pistol_grip: MCX  [28 options (required)]
mod_reciever: MCX GEN1  [1 options (required)]
  mod_barrel: MCX 9"  [2 options (required)]
    mod_gas_block: MCX block  [1 options (required)]
    mod_muzzle: T-LOK  [3 options]
      mod_muzzle_000: TPB 762  [3 options]
  mod_handguard: MCX 8"  [2 options (required)]
    mod_sight_front: MCX FS  [9 options]
  mod_sight_rear: MCX RS  [9 options]
mod_stock: SIG TSFS  [8 options]
```

#### SIG MCX-SPEAR 6.8x51 assault rifle (SPEAR 6.8)

Caliber: 68x51 · factory build price: 219,734 ₽ · id `65290f395ae2ae97b80fdf2d`

**Barrel:** on the receiver, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| SPEAR 13" **(factory)** | 13.0" | 24,272 ₽ | -6 | -5% | muzzle (1), gas block (1) |

**Other main parts:** receiver 1 (on the gun); handguard 1 (on the receiver); gas block 1 (on the receiver → barrel); stock 1 (on the stock); pistol grip 28 (on the gun); magazine 6 (on the gun).

**Muzzle:** on the receiver → barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver: `mod_mount` (1); receiver → scope: `mod_scope` (7); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_001` (4); receiver → handguard: `mod_mount_002` (4).

**Factory build:**

```
mod_charge: SPEAR  [1 options (required)]
mod_magazine: L7AWM  [6 options]
mod_pistol_grip: SIG RAPG  [28 options (required)]
mod_reciever: SPEAR 6.8  [1 options (required)]
  mod_barrel: SPEAR 13"  [1 options (required)]
    mod_gas_block: SPEAR gas  [1 options (required)]
    mod_muzzle: CLQD  [1 options]
      mod_muzzle: SLX68  [1 options]
  mod_handguard: SPEAR 11"  [1 options (required)]
  mod_scope: ALPHA4  [71 options]
    mod_scope: TANGO6T  [7 options]
mod_stock_000: SIG LSHA  [8 options]
  mod_stock: SIG LPT  [1 options]
    mod_stock_000: MOE SL-K  [28 options]
```

#### Steyr AUG A1 5.56x45 assault rifle (AUG A1)

Caliber: 556x45NATO · factory build price: 67,697 ₽ · id `62e7c4fba689e8c9c50dfc38`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| A1 16" | 16.4" | 28,500 ₽ | -14 | -4% | muzzle (5), foregrip (3) |
| A3 16" | 16.4" | 33,000 ₽ | -14 | -4% | muzzle (5), foregrip (3) |
| A1 20" **(factory)** | 20.0" | 25,567 ₽ | -18 | -6% | muzzle (5), muzzle 2 (1), foregrip (3) |

**Other main parts:** receiver 2 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the receiver → barrel, 5 options (with the factory parts).

**Factory build:**

```
mod_charge: AUG A1  [2 options (required)]
mod_magazine: AUG  [3 options]
mod_reciever: STG77 1.5x  [2 options (required)]
  mod_barrel: A1 20"  [3 options (required)]
    mod_foregrip: AUG  [3 options]
    mod_muzzle_000: A1FH 5.56  [5 options]
```

#### Steyr AUG A3 5.56x45 assault rifle (AUG A3)

Caliber: 556x45NATO · factory build price: 80,667 ₽ · id `63171672192e68c5460cebc5`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| A1 16" | 16.4" | 28,500 ₽ | -14 | -4% | muzzle (5), foregrip (3) |
| A3 16" | 16.4" | 33,000 ₽ | -14 | -4% | muzzle (5), foregrip (3) |
| A1 20" **(factory)** | 20.0" | 25,567 ₽ | -18 | -6% | muzzle (5), muzzle 2 (1), foregrip (3) |

**Other main parts:** receiver 3 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the receiver → barrel, 5 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_mount` (3); receiver → mount: `mod_scope` (7).

**Factory build:**

```
mod_charge: AUG A3  [2 options (required)]
mod_magazine: AUG  [3 options]
mod_reciever: AUG A3  [3 options (required)]
  mod_barrel: A1 20"  [3 options (required)]
    mod_foregrip: AUG  [3 options]
    mod_muzzle_000: A3FH 5.56  [5 options]
  mod_mount: A3M1 1.5x  [3 options]
```

#### Steyr AUG A3 5.56x45 assault rifle (Black) (AUG A3)

Caliber: 556x45NATO · factory build price: 88,235 ₽ · id `6718817435e3cfd9550d2c27`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| A1 16" | 16.4" | 28,500 ₽ | -14 | -4% | muzzle (5), foregrip (3) |
| A3 16" **(factory)** | 16.4" | 33,000 ₽ | -14 | -4% | muzzle (5), foregrip (3) |
| A1 20" | 20.0" | 25,567 ₽ | -18 | -6% | muzzle (5), muzzle 2 (1), foregrip (3) |

**Other main parts:** receiver 3 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the receiver → barrel, 5 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_mount` (3); receiver → mount: `mod_scope` (7).

**Factory build:**

```
mod_charge: AUG A3  [2 options (required)]
mod_magazine: AUG  [3 options]
mod_reciever: AUG A3  [3 options (required)]
  mod_barrel: A3 16"  [3 options (required)]
    mod_foregrip: AUG  [3 options]
    mod_muzzle: A3FH 5.56  [5 options]
  mod_mount: A3M1 1.5x  [3 options]
```

### Assault carbines

#### AS VAL 9x39 special assault rifle (AS VAL)

Caliber: 9x39 · factory build price: 104,536 ₽ · id `57c44b372459772d2b39b8ce`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 2 (on the gun); stock 1 (on the gun); pistol grip 3 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_004` (16); gun: `mod_mount_000` (6); muzzle: `mod_mount_000` (3).

**Factory build:**

```
mod_handguard: VSS/VAL  [2 options (required)]
mod_magazine: 6L25  [4 options]
mod_muzzle: VAL  [2 options (required)]
  mod_sight_rear: VAL RS  [2 options]
mod_pistol_grip: VAL  [3 options (required)]
mod_reciever: VAL  [2 options]
mod_stock: VAL  [1 options]
```

#### KBP 9A-91 9x39 compact assault rifle (9A-91)

Caliber: 9x39 · factory build price: 37,878 ₽ · id `644674a13d52156624001fbc`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 9A-91 **(factory)** | 7.1" | 7,800 ₽ | 0 | -2% | muzzle (2), handguard (2) |
| VSK-94 | 7.1" | 7,900 ₽ | 0 | -2% | muzzle (2), handguard (2) |

**Other main parts:** handguard 2 (on the barrel); pistol grip 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (18).

**Factory build:**

```
mod_barrel: 9A-91  [2 options (required)]
  mod_handguard: 9A-91  [2 options (required)]
  mod_muzzle: 9A-91  [2 options (required)]
mod_magazine: 9A-91  [1 options]
mod_pistol_grip: 9A-91 PG  [1 options (required)]
mod_stock_000: 9A-91  [1 options]
```

#### KBP VSK-94 9x39 rifle (VSK-94)

Caliber: 9x39 · factory build price: 55,230 ₽ · id `645e0c6b3b381ede770e1cc9`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 9A-91 | 7.1" | 7,800 ₽ | 0 | -2% | muzzle (2), handguard (2) |
| VSK-94 **(factory)** | 7.1" | 7,900 ₽ | 0 | -2% | muzzle (2), handguard (2) |

**Other main parts:** handguard 2 (on the barrel); stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (18); barrel → muzzle: `mod_mount` (1).

**Factory build:**

```
mod_barrel: VSK-94  [2 options (required)]
  mod_handguard: VSK-94  [2 options (required)]
  mod_muzzle: 9A-91  [2 options (required)]
mod_magazine: 9A-91  [1 options]
mod_stock: VSK-94  [1 options (required)]
```

#### Molot Arms Simonov OP-SKS 7.62x39 carbine (OP-SKS)

Caliber: 762x39 · factory build price: 34,970 ₽ · id `587e02ff24597743df3deaeb`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| OP-SKS 520mm **(factory)** | 20.5" | 3,920 ₽ | -8 | -8% | mount (2), mount (1), muzzle (2) |
| SKS 520mm | 20.5" | 3,920 ₽ | -8 | -8% | mount (2), mount (1), muzzle (2) |

**Other main parts:** receiver 3 (on the gun); gas block 2 (on the barrel → mount); stock 5 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (2); barrel: `mod_mount_000` (2); barrel: `mod_mount_001` (1); barrel → mount → gas block: `mod_mount_000` (5).

**Factory build:**

```
mod_barrel: OP-SKS 520mm  [2 options (required)]
  mod_mount_000: OP-SKS UB  [2 options (required)]
    mod_gas_block: OP-SKS gas  [2 options (required)]
      mod_mount_000: OP-SKS cover  [5 options]
    mod_sight_rear: SKS RS  [1 options]
mod_magazine: SKS int.  [4 options]
mod_reciever: OP-SKS DC  [3 options (required)]
mod_stock: OP-SKS Wood  [5 options (required)]
```

#### Molot Arms VPO-101 Vepr-Hunter 7.62x51 carbine (VPO-101 Vepr-Hunter)

Caliber: 762x51 · factory build price: 46,001 ₽ · id `5c501a4d2e221602b412b540`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gun); gas block 1 (on the gun); stock 2 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (21).

**Factory build:**

```
mod_gas_block: 101 gas  [1 options (required)]
mod_magazine: VPO-101  [2 options]
mod_reciever: VPO-101  [1 options]
mod_sight_rear: 101 RS  [2 options]
mod_stock: VPO-101  [2 options (required)]
```

#### SR-3M 9x39 compact assault rifle (SR-3M)

Caliber: 9x39 · factory build price: 100,408 ₽ · id `651450ce0e00edc794068371`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 3 (on the gun); stock 1 (on the gun); pistol grip 3 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_004` (15); gun: `mod_mount_000` (5); handguard: `mod_mount` (2).

**Factory build:**

```
mod_foregrip: SR-3M  [2 options]
mod_handguard: SR-3M  [3 options (required)]
mod_magazine: SR3M.130  [4 options]
mod_pistol_grip: VAL  [3 options (required)]
mod_reciever: VAL  [2 options]
mod_stock: VAL  [1 options]
```

#### TOZ Simonov SKS 7.62x39 carbine (SKS)

Caliber: 762x39 · factory build price: 34,305 ₽ · id `574d967124597745970e7c94`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| OP-SKS 520mm | 20.5" | 3,920 ₽ | -8 | -8% | mount (2), mount (1), muzzle (2) |
| SKS 520mm **(factory)** | 20.5" | 3,920 ₽ | -8 | -8% | mount (2), mount (1), muzzle (2) |

**Other main parts:** receiver 3 (on the gun); gas block 2 (on the barrel → mount); stock 5 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** barrel: `mod_mount_000` (2); barrel: `mod_mount_001` (1); barrel → mount → gas block: `mod_mount_000` (5).

**Factory build:**

```
mod_barrel: SKS 520mm  [2 options (required)]
  mod_mount_000: SKS UB  [2 options (required)]
    mod_gas_block: SKS gas  [2 options (required)]
      mod_mount_000: SKS cover  [5 options]
    mod_sight_rear: SKS RS  [1 options]
mod_magazine: SKS int.  [4 options]
mod_reciever: SKS DC  [3 options (required)]
mod_stock: 56-A-231 Sb.5  [5 options (required)]
```

#### Tokarev AVT-40 7.62x54R automatic rifle (AVT-40)

Caliber: 762x54R · factory build price: 41,062 ₽ · id `6410733d5dd49d77bd07847e`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| SVT 625mm **(factory)** | 24.6" | 3,920 ₽ | -7 | -10% | muzzle (1), rear sight (1) |

**Other main parts:** receiver 1 (on the gun); stock 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Factory build:**

```
mod_barrel: SVT 625mm  [1 options (required)]
  mod_muzzle: SVT  [1 options (required)]
    mod_sight_front: SVT FS  [1 options]
  mod_sight_rear: SVT RS  [1 options]
mod_magazine: AVT  [2 options]
mod_reciever: SVT  [1 options (required)]
mod_stock: AVT wood  [1 options (required)]
```

#### Tokarev SVT-40 7.62x54R rifle (SVT-40)

Caliber: 762x54R · factory build price: 41,062 ₽ · id `643ea5b23db6f9f57107d9fd`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| SVT 625mm **(factory)** | 24.6" | 3,920 ₽ | -7 | -10% | muzzle (1), rear sight (1) |

**Other main parts:** receiver 1 (on the gun); stock 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (1).

**Factory build:**

```
mod_barrel: SVT 625mm  [1 options (required)]
  mod_muzzle: SVT  [1 options (required)]
    mod_sight_front: SVT FS  [1 options]
  mod_sight_rear: SVT RS  [1 options]
mod_magazine: SVT 10  [2 options]
mod_reciever: SVT  [1 options (required)]
mod_stock: AVT wood  [1 options (required)]
```

### Marksman rifles

#### HK G28 7.62x51 marksman rifle (G28)

Caliber: 762x51 · factory build price: 283,494 ₽ · id `6176aca650224f204c1da3fb`

**Barrel:** on the receiver, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 417 16.5" **(factory)** | 16.6" | 29,000 ₽ | -13 | -6% | muzzle (25), gas block (1) |

**Other main parts:** receiver 1 (on the gun); handguard 2 (on the receiver); gas block 1 (on the receiver → barrel); stock 1 (on the gun); pistol grip 28 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the receiver → barrel, 25 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → scope: `mod_scope_000` (4); receiver → scope: `mod_scope_001` (9); receiver → scope: `mod_scope_002` (9); receiver → scope → scope: `mod_scope` (1); receiver → handguard: `mod_scope` (1).

**Factory build:**

```
mod_charge: 417 E1  [1 options (required)]
mod_magazine: 417 7.62  [2 options]
mod_pistol_grip: Battle Grip  [28 options (required)]
mod_reciever: G28  [1 options (required)]
  mod_barrel: 417 16.5"  [1 options (required)]
    mod_gas_block: 417  [1 options (required)]
    mod_muzzle: Prolong  [25 options]
      mod_muzzle: G28 QD  [1 options]
  mod_handguard: 417 Ext. FF  [2 options (required)]
    mod_foregrip: Sturmgriff  [37 options]
  mod_scope: RN 34mm ET  [71 options]
    mod_scope_000: PM II 3-20x50  [4 options]
    mod_scope_001: T-1 Sun  [9 options]
      mod_scope: T-1  [1 options]
  mod_sight_rear: 416A5 RS  [11 options]
mod_stock: G28/417  [1 options (required)]
  mod_stock_000: HK Adj.  [2 options]
    mod_stock_000: HK Cheek  [1 options]
```

#### Kel-Tec RFB 7.62x51 rifle (RFB)

Caliber: 762x51 · factory build price: 63,388 ₽ · id `5f2a9575926fd9352339381f`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| RFB 18" **(factory)** | 18.0" | 15,700 ₽ | -11 | -6% | muzzle (2), mount (1) |

**Other main parts:** handguard 1 (on the gun); magazine 5 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1); barrel: `mod_mount` (1); handguard: `mod_mount_000` (1); mount: `mod_scope` (71).

**Factory build:**

```
mod_barrel: RFB 18"  [1 options (required)]
  mod_muzzle: RFB thr.  [2 options]
mod_handguard: RFB  [1 options (required)]
  mod_mount_000: RFB  [1 options]
mod_magazine: SA58/FAL  [5 options]
mod_mount: RFB rail  [1 options]
  mod_sight_front: KAC FS  [8 options]
  mod_sight_rear: KAC RS  [10 options]
```

#### Knight's Armament Company SR-25 7.62x51 marksman rifle (SR-25)

Caliber: 762x51 · factory build price: 104,149 ₽ · id `5df8ce05b11454561e39243b`

**Barrel:** on the receiver, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| SR-25 16" **(factory)** | 16.0" | 28,700 ₽ | -12 | -5% | muzzle (25), gas block (3) |
| SR-25 20" | 20.0" | 35,600 ₽ | -21 | -9% | muzzle (25), gas block (3) |

**Other main parts:** receiver 1 (on the gun); handguard 7 (on the receiver); gas block 3 (on the receiver → barrel); stock 7 (on the gun); pistol grip 28 (on the gun); magazine 6 (on the gun).

**Muzzle:** on the receiver → barrel, 25 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → handguard: `mod_scope` (1); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_002` (5); receiver → handguard: `mod_mount_001` (4).

**Factory build:**

```
mod_charge: KAC  [2 options (required)]
mod_magazine: KAC 7.62  [6 options]
mod_pistol_grip: A2  [28 options (required)]
mod_reciever: SR-25  [1 options (required)]
  mod_barrel: SR-25 16"  [2 options (required)]
    mod_gas_block: KAC  [3 options (required)]
    mod_muzzle: KAC QDC  [25 options]
  mod_handguard: URX4 14.5"  [7 options (required)]
    mod_sight_front: KAC MFS  [9 options]
  mod_sight_rear: KAC MRS  [12 options]
mod_stock: Carbine  [7 options (required)]
  mod_stock_000: SOPMOD  [28 options]
```

#### Remington R11 RSASS 7.62x51 marksman rifle (RSASS)

Caliber: 762x51 · factory build price: 155,588 ₽ · id `5a367e5dc4a282000e49738f`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AR-10 18" | 18.0" | 39,137 ₽ | -13 | -5% | muzzle (25), gas block (3) |
| AR-10 22" **(factory)** | 22.0" | 47,834 ₽ | -22 | -9% | muzzle (25), gas block (3) |

**Other main parts:** handguard 7 (on the gun); gas block 3 (on the barrel); stock 11 (on the gun); pistol grip 27 (on the gun); magazine 6 (on the gun).

**Muzzle:** on the barrel, 25 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (69); handguard: `mod_scope` (1); handguard: `mod_mount_000` (1); handguard: `mod_mount_001` (1); handguard: `mod_mount_002` (1); handguard: `mod_mount_003` (1); handguard: `mod_mount_004` (1).

**Factory build:**

```
mod_barrel: AR-10 22"  [2 options (required)]
  mod_gas_block: GS-6  [3 options (required)]
  mod_muzzle: 51T 762  [25 options]
mod_handguard: RSASS  [7 options (required)]
mod_magazine: PMAG 7.62  [6 options]
mod_pistol_grip: MIAD  [27 options (required)]
mod_stock: Colt A2  [11 options (required)]
  mod_stock: PRS GEN2  [3 options]
```

#### SVDS 7.62x54R sniper rifle (SVDS)

Caliber: 762x54R · factory build price: 86,141 ₽ · id `5c46fbd72e2216398b5a8c9c`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| SVD 565mm **(factory)** | 22.2" | 24,400 ₽ | -10 | -7% | muzzle (1), gas block (1), mount (1) |

**Other main parts:** receiver 2 (on the gun); handguard 3 (on the mount); gas block 1 (on the barrel); stock 2 (on the gun); pistol grip 2 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (16); gun: `mod_mount_001` (2); gun: `mod_mount_002` (5); barrel: `mod_mount` (1).

**Factory build:**

```
mod_barrel: SVD 565mm  [1 options (required)]
  mod_gas_block: SVDS gas  [1 options (required)]
  mod_muzzle: SVDS  [1 options]
    mod_sight_front: SVDS FS  [1 options]
mod_magazine: SVD  [2 options]
mod_mount_001: SVDS UB  [2 options (required)]
  mod_handguard: SVDS  [3 options (required)]
  mod_sight_rear: SVDS RS  [2 options]
mod_pistol_grip: SVDS  [2 options (required)]
mod_reciever: SVDS  [2 options (required)]
mod_stock: SVDS  [2 options]
```

#### SWORD International Mk-18 .338 LM marksman rifle (Mk-18 Mjölnir)

Caliber: 86x70 · factory build price: 220,562 ₽ · id `5fc22d7c187fea44d52eda44`

**Barrel:** on the receiver, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mk-18 24" **(factory)** | 24.0" | 63,567 ₽ | -12 | -4% | muzzle (3), gas block (1) |

**Other main parts:** receiver 1 (on the gun); handguard 1 (on the receiver); gas block 1 (on the receiver → barrel); pistol grip 28 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the receiver → barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); receiver → handguard: `mod_scope` (1); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_002` (5); receiver → handguard: `mod_mount_001` (4).

**Factory build:**

```
mod_magazine: Mk-18  [1 options]
mod_pistol_grip: OMRG BLK  [28 options (required)]
mod_reciever: Mk-18  [1 options (required)]
  mod_barrel: Mk-18 24"  [1 options (required)]
    mod_gas_block: Mk18 block  [1 options (required)]
    mod_muzzle: AC-858  [3 options]
  mod_handguard: Mk-18 18"  [1 options (required)]
mod_stock_001: Carbine  [11 options (required)]
  mod_stock_000: B5 CPS  [28 options]
```

#### Springfield Armory M1A 7.62x51 rifle (M1A)

Caliber: 762x51 · factory build price: 68,584 ₽ · id `5aafa857e5b5b00018480968`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| M1A 16" **(factory)** | 16.1" | 15,600 ₽ | -12 | -5% | muzzle (2) |
| M1A 22" | 22.0" | 24,457 ₽ | -17 | -9% | muzzle (27) |

**Other main parts:** stock 4 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (2); stock: `mod_mount` (4); stock → mount: `mod_scope` (38).

**Factory build:**

```
mod_barrel: M1A 16"  [2 options (required)]
  mod_muzzle: SOCOM16 M1A  [2 options (required)]
    mod_sight_front: .125 Blade  [2 options]
mod_magazine: M1A  [4 options]
mod_sight_rear: M14 RS  [1 options]
mod_stock: SOCOM16  [4 options (required)]
  mod_mount: SOCOM16  [4 options]
```

#### TheAKGuy AK-50 .50 BMG sniper rifle (AK-50)

Caliber: 127x99 · id `67d0576f29f580ebc10efd08`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AK-50 24" | 24.1" | 76,435 ₽ | -12 | -6% | muzzle (1), gas block (1) |

**Other main parts:** receiver 1 (on the gun); pistol grip 24 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

_No factory build in the game data._

#### VSS Vintorez 9x39 special sniper rifle (VSS Vintorez)

Caliber: 9x39 · factory build price: 97,872 ₽ · id `57838ad32459774a17445cd2`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 2 (on the gun); stock 1 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (6); gun: `mod_mount_004` (16); muzzle: `mod_mount_000` (3).

**Factory build:**

```
mod_handguard: VSS/VAL  [2 options (required)]
mod_magazine: 6L24  [4 options]
mod_muzzle: VSS  [2 options (required)]
  mod_sight_rear: VSS RS  [2 options]
mod_reciever: VSS  [2 options]
mod_stock: VSS wood  [1 options (required)]
```

### Bolt-action and sniper rifles

#### Accuracy International AXMC .338 LM bolt-action sniper rifle (AXMC)

Caliber: 86x70 · factory build price: 160,550 ₽ · id `627e14b21713922ded6f2c15`

**Barrel:** on the AXMC upper, which sits in the pistol grip slot, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AXMC 20" .308 | 20.0" | 22,200 ₽ | -11 | -4% | muzzle (26) |
| AXMC 24" .308 | 24.0" | 25,400 ₽ | -14 | -9% | muzzle (26) |
| AXMC 26" .308 | 26.0" | 25,400 ₽ | -14 | -9% | muzzle (26) |
| AXMC .338LM 28" **(factory)** | 27.0" | 58,000 ₽ | -18 | -5% | muzzle (5) |

**Other main parts:** receiver 2 (on the pistol grip); handguard 1 (on the pistol grip → receiver); stock 1 (on the pistol grip); pistol grip 2 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the pistol grip → receiver → receiver → barrel, 5 options (with the factory parts).

**Optics and rails (factory build):** pistol grip → receiver → handguard: `mod_mount_000` (1); pistol grip → receiver → handguard: `mod_mount_001` (2); pistol grip → receiver → handguard: `mod_mount_002` (2); pistol grip → receiver → handguard: `mod_mount_003` (3); pistol grip → receiver → receiver: `mod_scope` (71).

**Factory build:**

```
mod_charge: AXMC .338LM  [2 options (required)]
mod_magazine: AXMC 338LM  [2 options]
mod_pistol_grip: AXMC PG  [2 options (required)]
  mod_reciever: AXMC .338LM  [2 options (required)]
    mod_foregrip: AXMC pad  [1 options (required)]
    mod_handguard: AX 16"  [1 options (required)]
      mod_mount_000: AXMC top  [1 options]
      mod_mount_001: AXMC short  [2 options]
      mod_mount_002: AXMC short  [2 options]
      mod_mount_003: AXMC med  [3 options]
    mod_reciever: AXMC upper  [1 options (required)]
      mod_barrel: AXMC .338LM 28"  [4 options (required)]
        mod_muzzle: TMB 338LM  [5 options]
          mod_muzzle: AXMC thr.  [2 options]
  mod_stock: AXMC  [1 options]
```

#### Lobaev Arms DVL-10 7.62x51 bolt-action sniper rifle (DVL-10)

Caliber: 762x51 · factory build price: 104,143 ₽ · id `588892092459774ac91d4b11`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| DVL-10 500mm | 19.7" | 34,672 ₽ | -10 | -4% | muzzle (1), bipod (1) |
| DVL-10 M2 660mm **(factory)** | 26.0" | 37,600 ₽ | -13 | -5% | muzzle (1), handguard (1) |

**Other main parts:** handguard 1 (on the barrel); stock 1 (on the gun); pistol grip 14 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (70).

**Factory build:**

```
mod_barrel: DVL-10 M2 660mm  [2 options (required)]
  mod_handguard: DVL-10 M2  [1 options (required)]
  mod_muzzle: DVL-10 M2  [1 options (required)]
mod_magazine: DVL-10  [1 options]
mod_pistol_grip: OMRG OD  [14 options (required)]
mod_stock: Lobaev  [1 options]
```

#### Molot Arms VPO-215 Gornostay .366 TKM bolt-action rifle (VPO-215 Gornostay)

Caliber: 366TKM · factory build price: 17,700 ₽ · id `5de652c31b7e3716273428be`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 215 600mm **(factory)** | 23.6" | 5,100 ₽ | -8 | -7% | muzzle (2) |

**Other main parts:** stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 2 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1); mount: `mod_scope` (69).

**Factory build:**

```
mod_barrel: 215 600mm  [1 options (required)]
  mod_muzzle: 215 thr.  [2 options]
mod_magazine: VPO-215  [1 options]
mod_mount: 215 rail  [1 options]
mod_stock: VPO-215  [1 options (required)]
```

#### Mosin 7.62x54R bolt-action rifle (Infantry) (Mosin Infantry)

Caliber: 762x54R · factory build price: 21,433 ₽ · id `5bfd297f0db834001a669119`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mosin 200mm | 7.9" | 2,100 ₽ | -2 | 0% | nothing |
| Mosin 220mm | 8.7" | 7,350 ₽ | -1 | -1% | muzzle (1), rear sight (2) |
| Mosin 514mm | 20.2" | 3,920 ₽ | -8 | -8% | front sight (1), rear sight (1), muzzle (7) |
| Mosin 730mm **(factory)** | 28.7" | 4,401 ₽ | -13 | -10% | front sight (1), rear sight (3), muzzle (7) |

**Other main parts:** stock 8 (on the gun); pistol grip 1 (on the stock); magazine 2 (on the gun).

**Muzzle:** on the barrel, 7 options (with the factory parts).

**Factory build:**

```
mod_barrel: Mosin 730mm  [4 options (required)]
  mod_sight_front: Mosin FS  [1 options]
  mod_sight_rear: Mosin RS  [3 options]
mod_magazine: Mosin  [2 options]
mod_stock: Mosin inf. stock  [8 options (required)]
```

#### Mosin 7.62x54R bolt-action rifle (Sniper) (Mosin Sniper)

Caliber: 762x54R · factory build price: 25,812 ₽ · id `5ae08f0a5acfc408fb1398a1`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Mosin 200mm | 7.9" | 2,100 ₽ | -2 | 0% | nothing |
| Mosin 220mm | 8.7" | 7,350 ₽ | -1 | -1% | muzzle (1), rear sight (2) |
| Mosin 514mm | 20.2" | 3,920 ₽ | -8 | -8% | front sight (1), rear sight (1), muzzle (7) |
| Mosin 730mm **(factory)** | 28.7" | 4,401 ₽ | -13 | -10% | front sight (1), rear sight (3), muzzle (7) |

**Other main parts:** stock 8 (on the gun); pistol grip 1 (on the stock); magazine 2 (on the gun).

**Muzzle:** on the barrel, 7 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_barrel: Mosin 730mm  [4 options (required)]
  mod_sight_front: Mosin FS  [1 options]
  mod_sight_rear: Mosin RS  [3 options]
mod_magazine: Mosin  [2 options]
mod_stock: Mosin stock  [8 options (required)]
```

#### ORSIS T-5000M 7.62x51 bolt-action sniper rifle (T-5000M)

Caliber: 762x51 · factory build price: 85,018 ₽ · id `5df24cf80dee1b22f862e9bc`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| T-5000M 660mm **(factory)** | 26.0" | 17,672 ₽ | -10 | -5% | muzzle (21) |

**Other main parts:** handguard 1 (on the stock); stock 1 (on the gun); pistol grip 1 (on the stock); magazine 1 (on the gun).

**Muzzle:** on the barrel, 21 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1); stock → handguard: `mod_mount_000` (2); stock → handguard: `mod_mount_001` (2); stock → handguard: `mod_mount_002` (2); stock → handguard: `mod_mount_003` (1); mount: `mod_scope` (71).

**Factory build:**

```
mod_barrel: T-5000M 660mm  [1 options (required)]
  mod_muzzle: T-5000M  [21 options]
mod_magazine: T-5000M  [1 options]
mod_mount: T-5000M  [1 options]
mod_stock: T-5000M body  [1 options (required)]
  mod_handguard: T-5000M  [1 options (required)]
    mod_foregrip: T-5000M pad  [1 options (required)]
    mod_mount_000: ORSIS med.  [2 options]
    mod_mount_001: ORSIS med.  [2 options]
    mod_mount_002: ORSIS long  [2 options]
    mod_mount_003: ORSIS med.  [1 options]
  mod_pistol_grip: T-5000M  [1 options (required)]
  mod_stock_axis: T-5000M  [1 options (required)]
```

#### Remington Model 700 7.62x51 bolt-action sniper rifle (M700)

Caliber: 762x51 · factory build price: 50,550 ₽ · id `5bfea6e90db834001b7347f3`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| M700 20" | 20.0" | 22,800 ₽ | -10 | -4% | muzzle (28) |
| M700 20" **(factory)** | 20.0" | 22,200 ₽ | -11 | -4% | muzzle (28) |
| M700 26" | 26.0" | 25,400 ₽ | -14 | -9% | nothing |
| M700 26" | 26.0" | 25,900 ₽ | -14 | -9% | nothing |

**Other main parts:** stock 5 (on the gun); magazine 9 (on the gun).

**Muzzle:** on the barrel, 28 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (4).

**Factory build:**

```
mod_barrel: M700 20"  [4 options (required)]
  mod_muzzle: M700 thr.  [28 options]
mod_magazine: Wyatt  [9 options]
mod_stock: Overmolded Ghillie  [5 options (required)]
```

#### SV-98 7.62x54R bolt-action sniper rifle (SV-98)

Caliber: 762x54R · factory build price: 41,776 ₽ · id `55801eed4bdc2d89578b4588`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 2 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the gun, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (70).

**Factory build:**

```
mod_magazine: SV-98  [1 options]
mod_muzzle: SV98 MD  [3 options]
mod_sight_rear: SV98 RS  [1 options]
mod_stock: SV98 wood  [2 options (required)]
  mod_bipod: SV-98  [1 options]
mod_tactical: SV98 HR  [1 options]
```

#### Sako TRG M10 .338 LM bolt-action sniper rifle (TRG M10)

Caliber: 86x70 · factory build price: 170,919 ₽ · id `673cab3e03c6a20581028bc1`

**Barrel:** on the receiver, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| M10 20" .338LM | 20.0" | 63,500 ₽ | -11 | -4% | muzzle (9) |
| M10 23.5" .338LM **(factory)** | 23.5" | 61,000 ₽ | -18 | -7% | muzzle (9) |
| M10 27" .338LM | 27.0" | 63,000 ₽ | -23 | -10% | muzzle (9) |

**Other main parts:** receiver 1 (on the gun); handguard 3 (on the receiver); stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the receiver → barrel, 9 options (with the factory parts).

**Optics and rails (factory build):** stock: `mod_mount_000` (1); receiver: `mod_mount` (1); receiver → handguard: `mod_mount_000` (2); receiver → handguard: `mod_mount_001` (2); receiver → mount: `mod_scope` (71).

**Factory build:**

```
mod_charge: M10 .338LM  [1 options (required)]
mod_magazine: M10 .338  [1 options]
mod_reciever: M10 .338LM  [1 options (required)]
  mod_barrel: M10 23.5" .338LM  [3 options (required)]
    mod_muzzle: TRG .338  [9 options]
  mod_handguard: M10 15"  [3 options (required)]
    mod_foregrip: M10 pad  [1 options (required)]
    mod_mount_000: TRG short  [2 options]
    mod_mount_001: TRG short  [2 options]
  mod_mount: M10 SM  [1 options]
mod_stock: TRG M10  [1 options (required)]
```

### SMGs

#### B&T MP9 9x19 submachine gun (MP9)

Caliber: 9x19PARA · factory build price: 28,368 ₽ · id `5e00903ae9dc277128008b87`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); stock 1 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (1); receiver: `mod_scope` (68); receiver: `mod_mount` (1).

**Factory build:**

```
mod_charge: MP9 CH  [1 options (required)]
mod_magazine: MP9  [4 options]
mod_mount_000: MP9 bottom  [1 options]
mod_reciever: MP9  [2 options (required)]
  mod_sight_rear: MP9 RS  [1 options]
mod_stock: MP9  [1 options]
```

#### B&T MP9-N 9x19 submachine gun (MP9-N)

Caliber: 9x19PARA · factory build price: 35,260 ₽ · id `5de7bd7bfd6b4e6e2276dc25`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); stock 1 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (69); receiver: `mod_mount` (1).

**Factory build:**

```
mod_charge: MP9 CH  [1 options (required)]
mod_foregrip: MP9 VFG  [1 options]
mod_magazine: MP9  [4 options]
mod_reciever: MP9-N  [2 options (required)]
  mod_mount: MP9 side  [1 options]
  mod_sight_rear: MP9 RS  [1 options]
mod_stock: MP9  [1 options]
```

#### FN P90 5.7x28 submachine gun (P90)

Caliber: 57x28 · factory build price: 104,150 ₽ · id `5cc82d76e24e8d00134b4b83`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| P90 10.5" **(factory)** | 10.4" | 19,600 ₽ | -3 | -5% | muzzle (1) |
| P90 16" | 16.0" | 22,300 ₽ | -13 | -13% | nothing |

**Other main parts:** receiver 3 (on the gun); stock 2 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_mount_000` (2); receiver: `mod_mount_001` (1); receiver: `mod_mount_002` (1).

**Factory build:**

```
mod_barrel: P90 10.5"  [2 options (required)]
  mod_muzzle: P90  [1 options]
mod_charge: P90  [2 options (required)]
mod_magazine: P90  [1 options]
mod_reciever: P90  [3 options (required)]
  mod_mount_000: Ring Sight  [2 options]
  mod_mount_001: P90 side  [1 options]
  mod_mount_002: P90 side  [1 options]
mod_stock: P90  [2 options (required)]
  mod_stock_000: P90 butt  [2 options (required)]
```

#### HK MP5 9x19 submachine gun (Navy 3 Round Burst) (MP5)

Caliber: 9x19PARA · factory build price: 41,548 ₽ · id `5926bb2186f7744b1c6c6e60`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 4 (on the receiver); stock 3 (on the receiver); magazine 3 (on the gun).

**Muzzle:** on the receiver, 2 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_mount` (2).

**Factory build:**

```
mod_charge: MP5 CH  [1 options (required)]
mod_magazine: MP5  [3 options]
mod_reciever: MP5  [2 options (required)]
  mod_handguard: MP5WT  [4 options (required)]
  mod_muzzle: MP5 3Lug  [2 options (required)]
  mod_sight_rear: Drum  [1 options]
  mod_stock: MP5A2  [3 options (required)]
```

#### HK MP5K 9x19 submachine gun (MP5K-N)

Caliber: 9x19PARA · factory build price: 24,670 ₽ · id `5d2f0d8048f0356c925bc3b0`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gun); handguard 1 (on the receiver); stock 1 (on the receiver); magazine 3 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** receiver: `mod_mount` (1).

**Factory build:**

```
mod_charge: MP5K CH  [1 options (required)]
mod_magazine: MP5  [3 options]
mod_reciever: MP5K  [1 options (required)]
  mod_handguard: MP5K  [1 options (required)]
  mod_sight_rear: Drum  [1 options]
  mod_stock: EndCap  [1 options (required)]
```

#### HK MP7A1 4.6x30 submachine gun (MP7A1)

Caliber: 46x30 · factory build price: 52,741 ₽ · id `5ba26383d4351e00334c93d9`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 2 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (53).

**Factory build:**

```
mod_magazine: MP7  [3 options]
mod_muzzle: MP7A1  [1 options]
mod_sight_front: MP7 FS  [8 options]
mod_sight_rear: MP7 RS  [8 options]
mod_stock: A1  [2 options (required)]
```

#### HK MP7A2 4.6x30 submachine gun (MP7A2)

Caliber: 46x30 · factory build price: 53,682 ₽ · id `5bd70322209c4d00d7167b8f`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 2 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (53).

**Factory build:**

```
mod_magazine: MP7  [3 options]
mod_muzzle: MP7A1  [1 options]
mod_sight_front: MP7 FS  [8 options]
mod_sight_rear: MP7 RS  [8 options]
mod_stock: A2  [2 options (required)]
```

#### HK UMP .45 ACP submachine gun (UMP 45)

Caliber: 1143x23ACP · factory build price: 45,839 ₽ · id `5fc3e272f8b6a877a729eac5`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| UMP-45 8" **(factory)** | 7.9" | 6,900 ₽ | -6 | -5% | muzzle (1) |
| UMP-45 8" thr. | 8.0" | 7,600 ₽ | -5 | -5% | muzzle (3) |

**Other main parts:** stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (53); gun: `mod_mount_000` (1); gun: `mod_mount_001` (1); gun: `mod_mount_002` (1).

**Factory build:**

```
mod_barrel: UMP-45 8"  [2 options (required)]
mod_magazine: UMP 45  [1 options]
mod_mount_000: UMP bott  [1 options]
mod_mount_001: UMP side  [1 options]
mod_mount_002: UMP side  [1 options]
mod_stock: UMP  [1 options]
```

#### IWI UZI 9x19 submachine gun (UZI)

Caliber: 9x19PARA · factory build price: 29,498 ₽ · id `66992b349950f5f4cd06029f`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| UZI 238mm | 9.4" | 6,454 ₽ | -3 | -1% | muzzle 2 (11), muzzle (1) |
| UZI 259mm **(factory)** | 10.2" | 5,153 ₽ | -3 | -3% | muzzle (4) |
| UZI 409mm | 16.1" | 6,536 ₽ | -5 | -5% | muzzle (3) |

**Other main parts:** handguard 3 (on the gun); stock 5 (on the gun); pistol grip 1 (on the gun); magazine 9 (on the gun).

**Muzzle:** on the barrel, 4 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (1); gun: `mod_mount_001` (1).

**Factory build:**

```
mod_barrel: UZI 259mm  [3 options (required)]
  mod_muzzle: UZI BRN  [4 options (required)]
mod_handguard: UZI HG  [3 options (required)]
mod_magazine: UZI  [9 options]
mod_pistol_grip: UZI PG  [1 options (required)]
mod_stock: Type 5  [5 options]
```

#### IWI UZI PRO Pistol 9x19 submachine gun (UZI PRO Pistol)

Caliber: 9x19PARA · factory build price: 31,291 ₽ · id `6680304edadb7aa61d00cef0`

**Barrel:** on the gun, 5 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PRO 114mm **(factory)** | 4.5" | 4,325 ₽ | -1 | 0% | nothing |
| PA 114mm | 4.5" | 7,573 ₽ | -1 | 0% | muzzle 2 (8) |
| PRO 170mm | 6.7" | 5,673 ₽ | -2 | -3% | nothing |
| PRO 210mm | 8.3" | 6,573 ₽ | -2.5 | -4% | nothing |
| PRO 240mm | 9.4" | 6,872 ₽ | -3 | -5% | nothing |

**Other main parts:** receiver 1 (on the gun); stock 5 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (57).

**Factory build:**

```
mod_barrel: PRO 114mm  [5 options (required)]
mod_magazine: UZI PRO  [3 options]
mod_muzzle_000: PRO BRN  [1 options (required)]
mod_reciever: PRO DC  [1 options (required)]
mod_stock: PRO plate  [5 options]
```

#### IWI UZI PRO SMG 9x19 submachine gun (UZI PRO SMG)

Caliber: 9x19PARA · factory build price: 35,531 ₽ · id `668e71a8dadf42204c032ce1`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PRO 170mm **(factory)** | 6.7" | 5,673 ₽ | -2 | -3% | nothing |
| PRO 210mm | 8.3" | 6,573 ₽ | -2.5 | -4% | nothing |
| PRO 240mm | 9.4" | 6,872 ₽ | -3 | -5% | nothing |

**Other main parts:** receiver 1 (on the gun); stock 5 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (1); receiver: `mod_scope` (57).

**Factory build:**

```
mod_barrel: PRO 170mm  [3 options (required)]
mod_magazine: UZI PRO  [3 options]
mod_muzzle_000: PRO BRN  [1 options (required)]
mod_reciever: PRO DC  [1 options (required)]
mod_stock: PRO plate  [5 options]
```

#### PP-19-01 Vityaz 9x19 submachine gun (PP-19-01)

Caliber: 9x19PARA · factory build price: 24,671 ₽ · id `59984ab886f7743e98271174`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 25 (on the gas block); gas block 3 (on the gun); stock 3 (on the gun); pistol grip 25 (on the gun); magazine 5 (on the gun).

**Muzzle:** on the gun, 7 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (17).

**Factory build:**

```
mod_gas_block: 19-01 gas  [3 options (required)]
  mod_handguard: AK-74M  [25 options (required)]
mod_magazine: PP-19-01  [5 options]
mod_muzzle: PP-19-01  [7 options]
mod_pistol_grip: PP-19-01  [25 options (required)]
mod_reciever: Vityaz  [2 options]
mod_sight_rear: PP-19-01  [1 options]
mod_stock: PP-19-01  [3 options]
```

#### PP-9 Klin 9x18PMM submachine gun (PP-9 Klin)

Caliber: 9x18PMM · factory build price: 28,656 ₽ · id `57f4c844245977379d5c14d1`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_magazine: PP-91  [2 options]
mod_pistol_grip: PP-91  [1 options (required)]
```

#### PP-91 Kedr 9x18PM submachine gun (PP-91 Kedr)

Caliber: 9x18PM · factory build price: 23,042 ₽ · id `57d14d2524597714373db789`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_magazine: PP-91  [2 options]
mod_pistol_grip: PP-91  [1 options (required)]
```

#### PP-91-01 Kedr-B 9x18PM submachine gun (PP-91-01 Kedr-B)

Caliber: 9x18PM · factory build price: 44,225 ₽ · id `57f3c6bd24597738e730fa2f`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Factory build:**

```
mod_magazine: PP-91  [2 options]
mod_muzzle: Kedr thr.  [1 options (required)]
  mod_muzzle: PP9101  [1 options (required)]
mod_pistol_grip: PP-91  [1 options (required)]
```

#### PPSh-41 7.62x25 submachine gun (PPSh41)

Caliber: 762x25TT · factory build price: 24,402 ₽ · id `5ea03f7400685063ec28bfa8`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PPSh-41 **(factory)** | 10.6" | 8,200 ₽ | -5 | -3% | nothing |

**Other main parts:** receiver 1 (on the gun); stock 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: PPSh-41  [1 options (required)]
mod_magazine: PPSh  [2 options]
mod_reciever: PPSh41  [1 options (required)]
mod_stock: PPSh41  [1 options (required)]
```

#### SIG MPX 9x19 submachine gun (MPX)

Caliber: 9x19PARA · factory build price: 52,751 ₽ · id `58948c8e86f77409493f7266`

**Barrel:** on the receiver, 8 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MPX 4.5" | 4.5" | 3,800 ₽ | -2 | 0% | muzzle (8) |
| MPX-SD 4.75" | 4.8" | 4,321 ₽ | -2 | 0% | muzzle (1) |
| MPX 6.5" | 6.5" | 5,174 ₽ | -3 | -1% | muzzle (8) |
| MPX-SD 6.5" | 6.5" | 5,619 ₽ | -3 | -2% | muzzle (1) |
| MPX-SD 6.75" | 6.7" | 5,017 ₽ | -3 | -2% | muzzle (1) |
| MPX 8" **(factory)** | 8.0" | 6,574 ₽ | -6 | -3% | muzzle (8) |
| MPX 10.5" | 10.4" | 8,174 ₽ | -9 | -4% | muzzle (7) |
| MPX 14" | 14.0" | 12,380 ₽ | -14 | -7% | muzzle (8) |

**Other main parts:** receiver 1 (on the gun); handguard 11 (on the receiver); stock 9 (on the gun); pistol grip 29 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the receiver → barrel, 8 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (70); receiver → handguard: `mod_mount_000` (1); receiver → handguard: `mod_mount_001` (1); receiver → handguard: `mod_mount_002` (1).

**Factory build:**

```
mod_charge: MPX 2x  [4 options (required)]
mod_magazine: MPX  [4 options]
mod_pistol_grip: MCX  [29 options (required)]
mod_reciever: MPX GEN1  [1 options (required)]
  mod_barrel: MPX 8"  [8 options (required)]
    mod_muzzle: MPX A2  [8 options]
  mod_handguard: MPX GEN1 6"  [11 options (required)]
    mod_mount_000: MPX 2"  [1 options]
    mod_mount_001: MPX 4"  [1 options]
    mod_mount_002: MPX 2"  [1 options]
    mod_sight_front: MPX FS  [8 options]
  mod_sight_rear: MPX RS  [8 options]
mod_stock: SIG CTS  [9 options]
```

#### SR-2M Veresk 9x21 submachine gun (SR-2M)

Caliber: 9x21 · factory build price: 43,977 ₽ · id `62e14904c2699c0ec93adc47`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gun); handguard 2 (on the gun); stock 2 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the gun, 2 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_mount` (2); handguard: `mod_mount_000` (2); handguard: `mod_mount_001` (2).

**Factory build:**

```
mod_handguard: SR-2M  [2 options (required)]
  mod_mount_001: SR-2M short  [2 options]
mod_magazine: SR-2M  [2 options]
mod_muzzle: SR-2M  [2 options (required)]
mod_pistolgrip: SR-2M  [2 options (required)]
mod_reciever: SR-2M  [1 options (required)]
mod_stock: SR-2M  [2 options]
```

#### Saiga-9 9x19 carbine (Saiga-9)

Caliber: 9x19PARA · factory build price: 18,780 ₽ · id `59f9cabd86f7743a10721f46`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 25 (on the gas block); gas block 3 (on the gun); stock 3 (on the gun); pistol grip 25 (on the gun); magazine 5 (on the gun).

**Muzzle:** on the gun, 7 options (with the factory parts).

**Factory build:**

```
mod_gas_block: 19-01 gas  [3 options (required)]
  mod_handguard: AK-74M  [25 options (required)]
mod_magazine: Sb.7  [5 options]
mod_muzzle: Saiga-9  [7 options]
mod_pistol_grip: PP-19-01  [25 options (required)]
mod_reciever: Vityaz  [2 options]
mod_sight_rear: PP-19-01  [1 options]
mod_stock: PP-19-01  [3 options]
```

#### Soyuz-TM STM-9 Gen.2 9x19 carbine (STM-9)

Caliber: 9x19PARA · factory build price: 50,406 ₽ · id `60339954d62c9b14ed777c06`

**Barrel:** on the receiver, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| STM-9 10.5" **(factory)** | 10.5" | 7,000 ₽ | -10 | -4% | muzzle (6) |
| STM-9 12" | 12.0" | 7,500 ₽ | -12 | -5% | muzzle (6) |
| STM-9 14" | 14.0" | 10,000 ₽ | -15 | -8% | muzzle (6) |
| STM-9 16" | 16.0" | 12,500 ₽ | -19 | -10% | muzzle (6) |

**Other main parts:** receiver 1 (on the gun); handguard 13 (on the receiver); pistol grip 30 (on the gun); magazine 7 (on the gun).

**Muzzle:** on the receiver → barrel, 6 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (70); receiver → handguard: `mod_mount_000` (4); receiver → handguard: `mod_mount_001` (4).

**Factory build:**

```
mod_charge: MASP  [11 options (required)]
mod_magazine: Big Stick  [7 options]
mod_pistol_grip: DLG123  [30 options (required)]
mod_reciever: STM-9  [1 options (required)]
  mod_barrel: STM-9 10.5"  [4 options (required)]
    mod_muzzle: STM9 MB  [6 options]
  mod_handguard: STM 9"  [13 options (required)]
mod_stock_001: STM Tube  [14 options (required)]
  mod_stock_000: GL-CORE  [28 options]
mod_tactical_000: STM9 mwell  [2 options]
```

#### TDI KRISS Vector Gen.2 .45 ACP submachine gun (Vector .45ACP)

Caliber: 1143x23ACP · factory build price: 57,186 ₽ · id `5fb64bc92b1b027b1f50bcf2`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Vector .45 5" **(factory)** | 5.5" | 8,900 ₽ | 0 | -3% | muzzle (3) |
| Vector .45 6" | 6.7" | 10,700 ₽ | -2 | -4% | muzzle (3) |

**Other main parts:** stock 2 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (53); gun: `mod_mount` (2); gun: `mod_mount_001` (1); gun: `mod_mount_002` (1).

**Factory build:**

```
mod_barrel: Vector .45 5"  [2 options (required)]
  mod_muzzle: Vector thr.  [3 options]
mod_magazine: Glock .45  [2 options]
mod_mount: Vector Bottom  [2 options]
mod_mount_001: Vector side  [1 options]
mod_mount_002: Vector side  [1 options]
mod_sight_front: Defiance FS  [7 options]
mod_sight_rear: Defiance RS  [7 options]
mod_stock: Vector fold.  [2 options]
```

#### TDI KRISS Vector Gen.2 9x19 submachine gun (Vector 9x19)

Caliber: 9x19PARA · factory build price: 52,562 ₽ · id `5fc3f2d5900b1d5091531e57`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| Vector 9x19 5" **(factory)** | 5.5" | 8,200 ₽ | 0 | -3% | muzzle (7) |
| Vector 9x19 6" | 6.7" | 9,700 ₽ | -2 | -4% | muzzle (5) |

**Other main parts:** stock 2 (on the gun); magazine 7 (on the gun).

**Muzzle:** on the barrel, 7 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (53); gun: `mod_mount` (2); gun: `mod_mount_001` (1); gun: `mod_mount_002` (1).

**Factory build:**

```
mod_barrel: Vector 9x19 5"  [2 options (required)]
  mod_muzzle: Vector thr.  [7 options]
mod_magazine: Glock 9x19  [7 options]
mod_mount: Vector Bottom  [2 options]
mod_mount_001: Vector side  [1 options]
mod_mount_002: Vector side  [1 options]
mod_sight_front: Defiance FS  [7 options]
mod_sight_rear: Defiance RS  [7 options]
mod_stock: Vector fold.  [2 options]
```

### Shotguns

#### Benelli M3 Super 90 12ga dual-mode shotgun (M3 Super 90)

Caliber: 12g · factory build price: 39,752 ₽ · id `6259b864ebedf17603599e88`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| M3 500mm **(factory)** | 19.7" | 13,500 ₽ | -8 | -7% | muzzle (3), mount (2) |

**Other main parts:** handguard 1 (on the gun); stock 2 (on the gun); pistol grip 1 (on the stock); magazine 5 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1); barrel: `mod_mount` (2); mount: `mod_scope` (50).

**Factory build:**

```
mod_barrel: M3 500mm  [1 options (required)]
mod_charge: M3  [1 options (required)]
mod_handguard: M3 std  [1 options (required)]
mod_magazine: M3x5  [5 options (required)]
mod_mount: M3 top  [1 options]
mod_sight_rear: M3 GR  [1 options]
mod_stock: M3 tel.  [2 options (required)]
  mod_pistol_grip: M3 PGrip  [1 options (required)]
```

#### MP-133 12ga pump-action shotgun (MP-133)

Caliber: 12g · factory build price: 22,732 ₽ · id `54491c4f4bdc2db1078b4568`

**Barrel:** on the gun, 12 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MP133 510mm **(factory)** | 20.1" | 4,006 ₽ | -5 | -3% | muzzle (3) |
| MP133 510mm rib | 20.1" | 4,020 ₽ | -3 | -3% | muzzle (3), mount (2) |
| MP133 540mm | 21.3" | 3,900 ₽ | -6 | -3.5% | muzzle (3) |
| MP133 540mm rib | 21.3" | 4,200 ₽ | -5 | -3.5% | muzzle (3), mount (2) |
| MP133 610mm | 24.0" | 4,902 ₽ | -7 | -4% | muzzle (3) |
| MP133 610mm rib | 24.0" | 5,103 ₽ | -6 | -4% | muzzle (3), mount (2) |
| MP133 660mm | 26.0" | 5,005 ₽ | -12 | -6% | muzzle (3) |
| MP133 660mm rib | 26.0" | 5,501 ₽ | -10 | -6% | muzzle (3), mount (2) |
| MP133 710mm | 28.0" | 6,123 ₽ | -13 | -9% | muzzle (3) |
| MP133 710mm rib | 28.0" | 6,958 ₽ | -12 | -9% | muzzle (3), mount (2) |
| MP133 750mm | 29.5" | 7,062 ₽ | -19 | -10% | muzzle (3) |
| MP133 750mm rib | 29.5" | 7,680 ₽ | -17 | -10% | muzzle (3), mount (2) |

**Other main parts:** handguard 2 (on the gun); stock 4 (on the gun); magazine 7 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_001` (1); gun: `mod_mount_000` (1).

**Factory build:**

```
mod_barrel: MP133 510mm  [12 options (required)]
mod_handguard: MP133 beech  [2 options (required)]
mod_magazine: MP-133x6  [7 options (required)]
mod_stock: 133/153 wood  [4 options (required)]
```

#### MP-153 12ga semi-automatic shotgun (MP-153)

Caliber: 12g · factory build price: 28,029 ₽ · id `56dee2bdd2720bc8328b4567`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MP153 610mm | 24.0" | 7,180 ₽ | -7 | -4% | muzzle (3), mount (2) |
| MP153 660mm | 26.0" | 7,179 ₽ | -12 | -6% | muzzle (3), mount (2) |
| MP153 710mm | 28.0" | 7,481 ₽ | -16 | -9% | muzzle (3), mount (2) |
| MP153 750mm **(factory)** | 29.5" | 7,619 ₽ | -20 | -10% | muzzle (3), mount (2) |

**Other main parts:** handguard 1 (on the gun); stock 4 (on the gun); magazine 7 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1); gun: `mod_mount_000` (1); barrel: `mod_mount` (2).

**Factory build:**

```
mod_barrel: MP153 750mm  [4 options (required)]
mod_handguard: MP153 Poly  [1 options (required)]
mod_magazine: MP153x4  [7 options (required)]
mod_stock: 133/153 plastic  [4 options (required)]
```

#### MP-155 12ga semi-automatic shotgun (MP-155)

Caliber: 12g · factory build price: 30,255 ₽ · id `606dae0ab0e443224b421bb7`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MP155 510mm **(factory)** | 20.1" | 7,006 ₽ | -5 | -3% | muzzle (3) |

**Other main parts:** handguard 2 (on the gun); stock 2 (on the gun); magazine 8 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (2).

**Factory build:**

```
mod_barrel: MP155 510mm  [1 options (required)]
mod_handguard: MP155 walnut  [2 options (required)]
mod_magazine: MP155x6  [8 options (required)]
mod_stock: 155 walnut  [2 options (required)]
```

#### MP-18 7.62x54R single-shot rifle (MP-18)

Caliber: 762x54R · factory build price: 15,300 ₽ · id `61f7c9e189e6fb1a5e3ea78d`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MP18 600mm **(factory)** | 23.6" | 4,100 ₽ | -13 | -8% | handguard (2), scope (2) |

**Other main parts:** handguard 2 (on the barrel); stock 2 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** barrel: `mod_scope` (2).

**Factory build:**

```
mod_barrel: MP18 600mm  [1 options (required)]
  mod_handguard: MP-18 wood  [2 options (required)]
mod_stock: MP18 wood  [2 options (required)]
```

#### MP-43 12ga sawed-off double-barrel shotgun (Sawed-off)

Caliber: 12g · factory build price: 9,674 ₽ · id `64748cb8de82c85eaf0a273a`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MP-43 310mm **(factory)** | 12.2" | 1,831 ₽ | 3 | 0% | nothing |

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: MP-43 310mm  [1 options (required)]
```

#### MP-43-1C 12ga double-barrel shotgun (MP-43-1C)

Caliber: 12g · factory build price: 10,500 ₽ · id `5580223e4bdc2d1c128b457f`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MP-43 510mm | 20.1" | 2,800 ₽ | -5 | -5% | nothing |
| MP-43 725mm **(factory)** | 28.5" | 3,500 ₽ | -9 | -12% | nothing |
| MP-43 750mm | 29.5" | 4,100 ₽ | -11 | -14% | nothing |

**Other main parts:** stock 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: MP-43 725mm  [3 options (required)]
mod_stock: 43-1C butt  [1 options]
```

#### MPS Auto Assault-12 Gen 1 12ga automatic shotgun (AA-12 Gen 1)

Caliber: 12g · factory build price: 68,338 ₽ · id `66ffa9b66e19cc902401c5e8`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AA-12 330mm **(factory)** | 13.0" | 9,487 ₽ | 0 | -2% | nothing |
| AA-12 342mm | 13.5" | 10,473 ₽ | -1 | -3% | muzzle (1) |
| AA-12 417mm | 16.4" | 14,468 ₽ | -4 | -5% | muzzle (1), mount (1) |
| AA-12 457mm | 18.0" | 15,987 ₽ | -6 | -6% | mount (1) |

**Other main parts:** stock 3 (on the gun); magazine 2 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: AA-12 330mm  [4 options (required)]
mod_magazine: AA-12  [2 options]
mod_stock: AA-12  [3 options (required)]
```

#### MPS Auto Assault-12 Gen 2 12ga automatic shotgun (AA-12 Gen 2)

Caliber: 12g · factory build price: 71,794 ₽ · id `67124dcfa3541f2a1f0e788b`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| AA-12 330mm | 13.0" | 9,487 ₽ | 0 | -2% | nothing |
| AA-12 342mm **(factory)** | 13.5" | 10,473 ₽ | -1 | -3% | muzzle (1) |
| AA-12 417mm | 16.4" | 14,468 ₽ | -4 | -5% | muzzle (1), mount (1) |
| AA-12 457mm | 18.0" | 15,987 ₽ | -6 | -6% | mount (1) |

**Other main parts:** stock 3 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (25).

**Factory build:**

```
mod_barrel: AA-12 342mm  [4 options (required)]
  mod_muzzle: AA-12 cap  [1 options]
mod_magazine: AA-12  [2 options]
mod_stock: AA-12  [3 options (required)]
```

#### Mossberg 590A1 12ga pump-action shotgun (590A1)

Caliber: 12g · factory build price: 30,104 ₽ · id `5e870397991fd70db46995c8`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 590 20" **(factory)** | 20.0" | 9,800 ₽ | -8 | -6% | front sight (1) |

**Other main parts:** handguard 2 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (2).

**Factory build:**

```
mod_barrel: 590 20"  [1 options (required)]
  mod_sight_front: 590 GR FS  [1 options]
mod_handguard: 590 SFeed  [2 options (required)]
mod_magazine: 590A1x8  [1 options (required)]
mod_mount: 590 GR RS  [2 options]
mod_stock: 590A1  [3 options (required)]
```

#### Remington Model 870 12ga pump-action shotgun (M870)

Caliber: 12g · factory build price: 29,498 ₽ · id `5a7828548dc32e5a9c28b516`

**Barrel:** on the gun, 5 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| M870 325mm | 12.8" | 5,593 ₽ | 2 | -1% | scope (1) |
| M870 355mm | 14.0" | 3,676 ₽ | -3 | -2% | nothing |
| M870 508mm FS | 20.0" | 7,403 ₽ | -7 | -6% | muzzle (2), mount (2) |
| M870 508mm **(factory)** | 20.0" | 10,378 ₽ | -8 | -6% | muzzle (3), mount (2) |
| M870 660mm | 26.0" | 14,215 ₽ | -12 | -9% | mount (2), scope (1) |

**Other main parts:** handguard 3 (on the gun); stock 5 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (2); barrel: `mod_mount` (2).

**Factory build:**

```
mod_barrel: M870 508mm  [5 options (required)]
mod_handguard: 870 SFeed  [3 options (required)]
mod_magazine: M870x4  [3 options (required)]
mod_stock: M870 SPS  [5 options (required)]
```

#### Saiga-12K 12ga automatic shotgun (Saiga-12K FA)

Caliber: 12g · factory build price: 175,866 ₽ · id `674fe9a75e51f1c47c04ec23`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 6 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 5 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19); gun: `mod_mount_001` (1); handguard: `mod_mount` (1); handguard → mount: `mod_scope` (1); handguard → mount: `mod_mount` (1); handguard → mount → mount: `mod_scope` (68); handguard → mount → mount → scope: `mod_scope` (3); handguard → mount → mount → scope → scope: `mod_scope` (2).

**Factory build:**

```
mod_handguard: Titan Quad Rail  [6 options (required)]
  mod_foregrip: KAC VFG  [36 options]
  mod_mount: Titan QRTC  [1 options]
    mod_mount: Titan TR  [1 options]
      mod_scope: QRP2  [68 options]
        mod_scope: SS  [3 options]
          mod_scope: CompM4  [2 options]
      mod_sight_rear: Chaos RS  [11 options]
    mod_sight_front: Chaos FS  [9 options]
mod_magazine: MD Arms  [4 options]
mod_muzzle: MClaw  [5 options]
mod_pistol_grip: SG-M2  [25 options (required)]
mod_reciever: SOK-12 ZC  [2 options]
mod_stock: AKTS AK74  [4 options]
  mod_stock: BUS  [28 options]
```

#### Saiga-12K ver.10 12ga semi-automatic shotgun (Saiga-12K)

Caliber: 12g · factory build price: 24,354 ₽ · id `576165642459773c7a400233`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 2 (on the gun); handguard 6 (on the gun); stock 4 (on the gun); pistol grip 25 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the gun, 5 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (19); gun: `mod_mount_001` (1).

**Factory build:**

```
mod_handguard: SOK-12  [6 options (required)]
mod_magazine: Sb.5  [4 options]
mod_muzzle: SOK-12 thr.  [5 options]
mod_pistol_grip: AK-74 poly  [25 options (required)]
mod_reciever: SOK-12 DC  [2 options]
mod_sight_rear: SOK12 RS  [2 options]
mod_stock: SOK-12 AK  [4 options]
```

#### TOZ KS-23M 23x75mm pump-action shotgun (KS-23M)

Caliber: 23x75 · factory build price: 31,591 ₽ · id `5e848cc2988a8701445df1e8`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| KS23 510mm | 20.1" | 8,100 ₽ | -4 | -4% | nothing |
| KS23 700mm **(factory)** | 27.6" | 7,403 ₽ | -10 | -8% | nothing |

**Other main parts:** handguard 1 (on the gun); stock 2 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_scope` (1).

**Factory build:**

```
mod_barrel: KS23 700mm  [2 options (required)]
mod_handguard: KS23M  [1 options (required)]
mod_magazine: KS-23Mx3  [1 options (required)]
mod_stock: KS23 wood  [2 options (required)]
```

#### TOZ-106 20ga bolt-action shotgun (TOZ-106)

Caliber: 20g · factory build price: 6,742 ₽ · id `5a38e6bac4a2826c6e06d79b`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 3 (on the gun); pistol grip 1 (on the stock); magazine 3 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount_000` (1).

**Factory build:**

```
mod_magazine: 20-01 Sb.3x2  [3 options]
mod_stock: TOZ106  [3 options (required)]
  mod_pistol_grip: TOZ106  [1 options (required)]
```

### Machine guns

#### AGS-30 30x29mm automatic grenade launcher (AGS-30)

Caliber: 30x29 · id `5d52cc5ba4b9367408500062`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

_No factory build in the game data._

#### Degtyarev RPD 7.62x39 machine gun (RPD)

Caliber: 762x39 · factory build price: 66,097 ₽ · id `6513ef33e06849f06c0957ca`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| RPD 350mm | 13.8" | 8,824 ₽ | -3 | -2% | muzzle (1) |
| RPD 520mm **(factory)** | 20.5" | 10,382 ₽ | -11 | -4% | bipod (1), muzzle (1) |

**Other main parts:** handguard 1 (on the gun); stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Factory build:**

```
mod_barrel: RPD 520mm  [2 options (required)]
  mod_bipod: RPD  [1 options]
  mod_muzzle: RPD thr.  [1 options]
mod_handguard: RPD wood  [1 options (required)]
mod_magazine: Buben  [1 options]
mod_sight_rear: RPD RS  [1 options]
mod_stock: RPD wood  [1 options (required)]
  mod_pistolgrip: RPD PG  [1 options (required)]
```

#### Degtyarev RPDN 7.62x39 machine gun (RPDN)

Caliber: 762x39 · factory build price: 67,228 ₽ · id `65268d8ecb944ff1e90ea385`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| RPD 350mm | 13.8" | 8,824 ₽ | -3 | -2% | muzzle (1) |
| RPD 520mm **(factory)** | 20.5" | 10,382 ₽ | -11 | -4% | bipod (1), muzzle (1) |

**Other main parts:** handguard 1 (on the gun); stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (16).

**Factory build:**

```
mod_barrel: RPD 520mm  [2 options (required)]
  mod_bipod: RPD  [1 options]
  mod_muzzle: RPD thr.  [1 options]
mod_handguard: RPD wood  [1 options (required)]
mod_magazine: Buben  [1 options]
mod_sight_rear: RPD RS  [1 options]
mod_stock: RPD wood  [1 options (required)]
  mod_pistolgrip: RPD PG  [1 options (required)]
```

#### Kalashnikov PKM 7.62x54R machine gun (PKM)

Caliber: 762x54R · factory build price: 114,263 ₽ · id `64637076203536ad5600c990`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PKM 658mm **(factory)** | 25.9" | 17,350 ₽ | -11 | -7% | muzzle (3) |
| PKP 658mm | 25.9" | 34,364 ₽ | -8.5 | -8.5% | nothing |

**Other main parts:** handguard 1 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 3 options (with the factory parts).

**Factory build:**

```
mod_barrel: PKM 658mm  [2 options (required)]
  mod_muzzle: PKM  [3 options]
mod_bipod: PK  [1 options]
mod_magazine: PK  [1 options]
mod_pistolgrip: PK  [25 options (required)]
mod_sight_rear: PK RS  [1 options]
mod_stock: PKM  [3 options]
```

#### Kalashnikov PKP 7.62x54R infantry machine gun (PKP)

Caliber: 762x54R · factory build price: 143,432 ₽ · id `64ca3d3954fc657e230529cc`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PKM 658mm | 25.9" | 17,350 ₽ | -11 | -7% | muzzle (3) |
| PKP 658mm **(factory)** | 25.9" | 34,364 ₽ | -8.5 | -8.5% | nothing |

**Other main parts:** handguard 1 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_scope` (15).

**Factory build:**

```
mod_barrel: PKP 658mm  [2 options (required)]
mod_bipod: PK  [1 options]
mod_magazine: PK  [1 options]
mod_pistolgrip: PK  [25 options (required)]
mod_sight_rear: PK RS  [1 options]
mod_stock: PKP  [3 options]
```

#### Kalashnikov PKTM 7.62x54R Modernized Tank Machine Gun (PKTM)

Caliber: 762x54R · id `657857faeff4c850222dff1b`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PKM 658mm | 25.9" | 17,350 ₽ | -11 | -7% | muzzle (3) |
| PKP 658mm | 25.9" | 34,364 ₽ | -8.5 | -8.5% | nothing |

**Other main parts:** handguard 1 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

_No factory build in the game data._

#### NSV Utyos 12.7x108 heavy machine gun (NSV Utyos)

Caliber: 545x39 · id `5cdeb229d7f00c000e7ce174`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

_No factory build in the game data._

#### RPK-16 5.45x39 light machine gun (RPK-16)

Caliber: 545x39 · factory build price: 63,976 ₽ · id `5beed0f50db834001c062b12`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| RPK-16 15" **(factory)** | 14.6" | 12,200 ₽ | -2 | -3% | muzzle (9) |
| RPK-16 22" | 21.7" | 17,300 ₽ | -11 | -7% | muzzle (9) |

**Other main parts:** receiver 1 (on the gun); handguard 1 (on the gun); stock 26 (on the stock); pistol grip 25 (on the gun); magazine 12 (on the gun).

**Muzzle:** on the barrel, 9 options (with the factory parts).

**Optics and rails (factory build):** receiver: `mod_scope` (71); handguard: `mod_mount_000` (1); handguard: `mod_mount_001` (1); handguard: `mod_scope` (21).

**Factory build:**

```
mod_barrel: RPK-16 15"  [2 options (required)]
  mod_muzzle: RPK-16  [9 options]
mod_handguard: RPK-16  [1 options (required)]
  mod_mount_000: RPK-16 rail  [1 options]
  mod_mount_001: RPK-16 rail  [1 options]
mod_pistol_grip: AK-12  [25 options (required)]
mod_reciever: RPK-16  [1 options]
  mod_sight_rear: RPK16 RS base  [1 options]
    mod_sight_rear: RPK-16 RS  [6 options]
mod_stock_001: RPK-16 tube  [3 options]
  mod_stock: AK-12  [26 options]
```

#### U.S. Ordnance M60E4 7.62x51 light machine gun (Mk 43 Mod 1)

Caliber: 762x51 · factory build price: 143,717 ₽ · id `65fb023261d5829b2d090755`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| E4 458mm **(factory)** | 18.0" | 31,251 ₽ | -10 | -7% | muzzle (16), front sight (2) |
| E6 458mm | 18.0" | 31,623 ₽ | -9 | -7% | muzzle (27), front sight (2) |
| E4 475mm | 18.7" | 41,251 ₽ | -13 | -10% | muzzle (27), front sight (2) |
| E3 584mm | 23.0" | 36,754 ₽ | -16 | -13% | muzzle (27), front sight (2) |

**Other main parts:** handguard 3 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 16 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (67).

**Factory build:**

```
mod_barrel: E4 458mm  [4 options (required)]
  mod_muzzle: M60E3  [16 options]
  mod_sight_front: E4 FS  [2 options]
mod_bipod: M60  [1 options]
mod_handguard: E4 Mod 1  [3 options (required)]
mod_magazine: Assault Box  [1 options]
mod_pistolgrip_000: E4 TG  [3 options (required)]
  mod_pistolgrip_001: E4 PG  [3 options (required)]
mod_sight_rear: M60 RS  [1 options]
mod_stock: E4 BS  [3 options (required)]
```

#### U.S. Ordnance M60E6 7.62x51 light machine gun (M60E6)

Caliber: 762x51 · factory build price: 158,583 ₽ · id `661ceb1b9311543c7104149b`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| E4 458mm | 18.0" | 31,251 ₽ | -10 | -7% | muzzle (16), front sight (2) |
| E6 458mm **(factory)** | 18.0" | 31,623 ₽ | -9 | -7% | muzzle (27), front sight (2) |
| E4 475mm | 18.7" | 41,251 ₽ | -13 | -10% | muzzle (27), front sight (2) |
| E3 584mm | 23.0" | 36,754 ₽ | -16 | -13% | muzzle (27), front sight (2) |

**Other main parts:** handguard 3 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 27 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (67).

**Factory build:**

```
mod_barrel: E6 458mm  [4 options (required)]
  mod_muzzle: M60E6  [27 options]
  mod_sight_front: E4 FS  [2 options]
mod_bipod: M60  [1 options]
mod_handguard: M60E6  [3 options (required)]
mod_magazine: Assault Box  [1 options]
mod_pistolgrip_000: E6 TG  [3 options (required)]
  mod_pistolgrip_001: E6 PG  [3 options (required)]
mod_sight_rear: M60 RS  [1 options]
mod_stock: E6 BS  [3 options (required)]
```

#### U.S. Ordnance M60E6 7.62x51 light machine gun (FDE) (M60E6)

Caliber: 762x51 · factory build price: 200,411 ₽ · id `661cec09b2c6356b4d0c7a36`

**Barrel:** on the gun, 4 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| E4 458mm | 18.0" | 31,251 ₽ | -10 | -7% | muzzle (16), front sight (2) |
| E6 458mm | 18.0" | 31,623 ₽ | -9 | -7% | muzzle (27), front sight (2) |
| E4 475mm **(factory)** | 18.7" | 41,251 ₽ | -13 | -10% | muzzle (27), front sight (2) |
| E3 584mm | 23.0" | 36,754 ₽ | -16 | -13% | muzzle (27), front sight (2) |

**Other main parts:** handguard 3 (on the gun); stock 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 27 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_scope` (67).

**Factory build:**

```
mod_barrel: E4 475mm  [4 options (required)]
  mod_muzzle: M60E6  [27 options]
  mod_sight_front: E6 FS  [2 options]
mod_handguard: E4 Mod 1  [3 options (required)]
mod_magazine: Assault Box  [1 options]
mod_pistolgrip_000: E6 TG  [3 options (required)]
  mod_pistolgrip_001: E6 PG  [3 options (required)]
mod_scope: SpecterDR  [67 options]
mod_sight_rear: M60 RS  [1 options]
mod_stock: E6 BS  [3 options (required)]
```

### Pistols

#### 20x1mm toy gun (Blicky)

Caliber: 20x1mm · factory build price: 25,456 ₽ · id `66015072e9f84d5680039678`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_magazine: Drum  [1 options (required)]
```

#### Beretta M9A3 9x19 pistol (M9A3)

Caliber: 9x19PARA · factory build price: 12,675 ₽ · id `5cadc190ae921500103bb3b6`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| M9A3 thr. **(factory)** | 5.0" | 1,660 ₽ | -4 | -3% | muzzle (5) |

**Other main parts:** receiver 1 (on the gun); pistol grip 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the barrel, 5 options (with the factory parts).

**Factory build:**

```
mod_barrel: M9A3 thr.  [1 options (required)]
  mod_muzzle: M9A3 thr.  [5 options]
mod_magazine: M9A3  [2 options]
mod_pistol_grip: M9A3  [1 options (required)]
mod_reciever: M9A3  [1 options (required)]
  mod_sight_front: M9A3 FS  [1 options]
  mod_sight_rear: M9A3 RS  [2 options]
```

#### Colt M1911A1 .45 ACP pistol (M1911A1)

Caliber: 1143x23ACP · factory build price: 14,323 ₽ · id `5e81c3cbac2bb513793cdc75`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 1911 127mm **(factory)** | 5.0" | 1,700 ₽ | -5 | -3% | nothing |
| 1911 NM | 5.0" | 3,100 ₽ | -3 | -3% | nothing |
| 1911 thr. | 5.6" | 3,200 ₽ | -4 | -3% | muzzle (1) |

**Other main parts:** receiver 2 (on the gun); pistol grip 3 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the receiver, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (1); gun: `mod_mount_001` (1).

**Factory build:**

```
mod_barrel: 1911 127mm  [3 options (required)]
mod_catch: 1911 SS  [3 options (required)]
mod_hammer: 1911 ham.  [5 options (required)]
mod_magazine: 1911  [3 options]
mod_pistol_grip: 1911  [3 options (required)]
mod_reciever: 1911 slide  [2 options (required)]
  mod_sight_front: 1911 FS  [1 options]
  mod_sight_rear: 1911 RS  [1 options]
mod_trigger: 1911 trig.  [3 options (required)]
```

#### Colt M45A1 .45 ACP pistol (M45A1)

Caliber: 1143x23ACP · factory build price: 21,108 ₽ · id `5f36a0e5fbf956000b716b65`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 1911 127mm | 5.0" | 1,700 ₽ | -5 | -3% | nothing |
| 1911 NM **(factory)** | 5.0" | 3,100 ₽ | -3 | -3% | nothing |
| 1911 thr. | 5.6" | 3,200 ₽ | -4 | -3% | muzzle (1) |

**Other main parts:** receiver 2 (on the gun); pistol grip 1 (on the gun); magazine 4 (on the gun).

**Muzzle:** on the receiver, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount_000` (11).

**Factory build:**

```
mod_barrel: 1911 NM  [3 options (required)]
mod_catch: M45A1 SL  [3 options (required)]
mod_hammer: M45A1 ham.  [4 options (required)]
mod_magazine: Wilson  [4 options]
mod_pistol_grip: M45A1  [1 options (required)]
mod_reciever: M45A1 slide  [2 options (required)]
  mod_sight_front: M45 Lomount  [1 options]
  mod_sight_rear: M45 Lomount  [1 options]
mod_trigger: M45A1 trig.  [3 options (required)]
```

#### FN Five-seveN MK2 5.7x28 pistol (FN 5-7)

Caliber: 57x28 · factory build price: 27,788 ₽ · id `5d3eb3b0a4b93615055e84d2`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 5-7 barrel **(factory)** | 4.7" | 3,980 ₽ | 0 | -3% | nothing |
| 5-7 thr. | 4.7" | 4,200 ₽ | 0 | -3% | muzzle (1) |

**Other main parts:** receiver 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: 5-7 barrel  [2 options (required)]
mod_magazine: 5-7  [1 options]
mod_reciever: 5-7  [1 options (required)]
  mod_sight_front: 5-7 FS  [1 options]
  mod_sight_rear: 5-7 RS  [2 options]
```

#### FN Five-seveN MK2 5.7x28 pistol (FDE) (FN 5-7 FDE)

Caliber: 57x28 · factory build price: 65,948 ₽ · id `5d67abc1a4b93614ec50137f`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| 5-7 barrel | 4.7" | 3,980 ₽ | 0 | -3% | nothing |
| 5-7 thr. **(factory)** | 4.7" | 4,200 ₽ | 0 | -3% | muzzle (1) |

**Other main parts:** receiver 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Factory build:**

```
mod_barrel: 5-7 thr.  [2 options (required)]
  mod_muzzle: SFN-57  [1 options]
mod_magazine: 5-7  [1 options]
mod_reciever: 5-7  [1 options (required)]
  mod_sight_front: 5-7 FS  [1 options]
  mod_sight_rear: 5-7 RS  [2 options]
```

#### Glock 17 9x19 pistol (Glock 17)

Caliber: 9x19PARA · factory build price: 13,862 ₽ · id `5a7ae0c351dfba0017554310`

**Barrel:** on the gun, 5 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| G AW thr. | 4.5" | 7,948 ₽ | -4 | -4% | muzzle (12) |
| G DD thr. | 4.5" | 5,965 ₽ | -5 | -3% | muzzle (12) |
| G17 comp | 4.5" | 1,888 ₽ | -5 | -5% | nothing |
| G17 **(factory)** | 4.5" | 1,563 ₽ | -5 | -3% | nothing |
| G SAI | 4.5" | 11,356 ₽ | -3 | -8% | muzzle (12) |

**Other main parts:** receiver 9 (on the gun); stock 1 (on the gun); pistol grip 1 (on the gun); magazine 7 (on the gun).

**Muzzle:** on the receiver, 1 options (with the factory parts).

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_barrel: G17  [5 options (required)]
mod_magazine: Glock 9x19  [7 options]
mod_reciever: G17  [9 options (required)]
  mod_sight_front: Glock FS  [5 options]
  mod_sight_rear: Glock RS  [5 options]
```

#### Glock 18C 9x19 machine pistol (Glock 18C)

Caliber: 9x19PARA · factory build price: 27,528 ₽ · id `5b1fa9b25acfc40018633c01`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| G18C comp **(factory)** | 4.5" | 3,184 ₽ | -5 | -6% | nothing |

**Other main parts:** receiver 1 (on the gun); stock 1 (on the gun); pistol grip 1 (on the gun); magazine 7 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_barrel: G18C comp  [1 options (required)]
mod_magazine: Glock 9x19  [7 options]
mod_reciever: G18C  [1 options (required)]
  mod_sight_front: Glock FS  [5 options]
  mod_sight_rear: Glock RS  [5 options]
```

#### Glock 19X 9x19 pistol (Glock 19X)

Caliber: 9x19PARA · factory build price: 19,150 ₽ · id `63088377b5cd696784087147`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| G19X **(factory)** | 4.0" | 2,300 ₽ | -5 | -3% | nothing |

**Other main parts:** receiver 1 (on the gun); pistol grip 1 (on the gun); magazine 8 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_barrel: G19X  [1 options (required)]
mod_magazine: G19X  [8 options]
mod_reciever: G19X  [1 options (required)]
  mod_sight_front: G19X FS  [5 options]
  mod_sight_rear: G19X RS  [5 options]
```

#### HK USP .45 ACP pistol (USP .45)

Caliber: 1143x23ACP · factory build price: 20,250 ₽ · id `6193a720f8ee7e52e42109ed`

**Barrel:** on the gun, 5 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| USP45 std **(factory)** | 4.4" | 2,500 ₽ | -4 | -2% | nothing |
| USP45T | 5.1" | 2,900 ₽ | -3 | -2% | muzzle (2) |
| USP45EX | 5.2" | 3,600 ₽ | -4 | -2.5% | nothing |
| USP45EL | 6.0" | 4,500 ₽ | -6 | -3% | nothing |
| USP45M | 6.0" | 6,000 ₽ | -7 | -4% | nothing |

**Other main parts:** receiver 5 (on the gun); magazine 3 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount_000` (3).

**Factory build:**

```
mod_barrel: USP45 std  [5 options (required)]
mod_catch: USP SLock  [1 options (required)]
mod_hammer: USP ham.  [1 options (required)]
mod_magazine: USP45  [3 options]
mod_reciever: USP45  [5 options (required)]
  mod_sight_front: USP FS  [2 options]
  mod_sight_rear: USP RS  [3 options]
mod_trigger: USP trig.  [1 options (required)]
```

#### Lebedev PL-15 9x19 pistol (PL-15)

Caliber: 9x19PARA · factory build price: 16,639 ₽ · id `602a9740da11d6478d5a06dc`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| PL-15 **(factory)** | 4.4" | 2,563 ₽ | -5 | -3% | nothing |
| PL-15 thr. | 4.4" | 4,948 ₽ | -4 | -3% | muzzle (5) |

**Other main parts:** receiver 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: PL-15  [2 options (required)]
mod_magazine: PL-15  [1 options]
mod_reciever: PL-15 slide  [1 options (required)]
  mod_sight_front: PL-15 FS  [2 options]
  mod_sight_rear: PL-15 RS  [2 options]
```

#### Magnum Research Desert Eagle L5 .357 pistol (Desert Eagle L5)

Caliber: 9x33R · factory build price: 49,898 ₽ · id `669fa409933e898cce0c2166`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| L5 127mm **(factory)** | 5.0" | 1,957 ₽ | -2 | -2% | front sight (1), scope (14) |

**Other main parts:** receiver 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** barrel: `mod_scope` (14).

**Factory build:**

```
mod_barrel: L5 127mm  [1 options (required)]
  mod_sight_front: DE FS  [1 options]
mod_magazine: DE  [1 options]
mod_pistolgrip: DE RGFG  [2 options (required)]
mod_reciever: L5 .357  [1 options (required)]
  mod_sight_rear: DE RS  [1 options]
```

#### Magnum Research Desert Eagle L5 .50 AE pistol (Desert Eagle L5)

Caliber: 127x33 · factory build price: 50,745 ₽ · id `669fa3f88abd2662d80eee77`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| L5 127mm **(factory)** | 5.0" | 1,933 ₽ | -2 | -1% | front sight (1), scope (14) |

**Other main parts:** receiver 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** barrel: `mod_scope` (14).

**Factory build:**

```
mod_barrel: L5 127mm  [1 options (required)]
  mod_sight_front: DE FS  [1 options]
mod_magazine: DE  [1 options]
mod_pistolgrip: DE RGFG  [2 options (required)]
mod_reciever: L5 .50  [1 options (required)]
  mod_sight_rear: DE RS  [1 options]
```

#### Magnum Research Desert Eagle L6 .50 AE pistol (Desert Eagle L6)

Caliber: 127x33 · factory build price: 53,101 ₽ · id `669fa39b48fc9f8db6035a0c`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| L6 152mm **(factory)** | 6.0" | 2,423 ₽ | -3 | -3.5% | front sight (1), scope (25) |
| L6 152mm | 6.0" | 3,452 ₽ | -3 | -3.5% | front sight (1), scope (25) |
| XIX 152mm | 6.0" | 2,725 ₽ | -4 | -3% | front sight (1), scope (25) |

**Other main parts:** receiver 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** barrel: `mod_scope` (25).

**Factory build:**

```
mod_barrel: L6 152mm  [3 options (required)]
  mod_sight_front: DE FS  [1 options]
mod_magazine: DE  [1 options]
mod_pistolgrip: DE RGFG  [2 options (required)]
mod_reciever: L6 slide  [3 options (required)]
  mod_sight_rear: DE RS  [1 options]
```

#### Magnum Research Desert Eagle L6 .50 AE pistol (WTS) (Desert Eagle L6)

Caliber: 127x33 · factory build price: 60,074 ₽ · id `669fa3d876116c89840b1217`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| L6 152mm | 6.0" | 2,423 ₽ | -3 | -3.5% | front sight (1), scope (25) |
| L6 152mm **(factory)** | 6.0" | 3,452 ₽ | -3 | -3.5% | front sight (1), scope (25) |
| XIX 152mm | 6.0" | 2,725 ₽ | -4 | -3% | front sight (1), scope (25) |

**Other main parts:** receiver 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** barrel: `mod_scope` (25).

**Factory build:**

```
mod_barrel: L6 152mm  [3 options (required)]
  mod_sight_front: DE FS  [1 options]
mod_magazine: DE  [1 options]
mod_pistolgrip: DE RGFG  [2 options (required)]
mod_reciever: L6 slide  [3 options (required)]
  mod_sight_rear: DE RS  [1 options]
```

#### Magnum Research Desert Eagle Mk XIX .50 AE pistol (Desert Eagle Mk XIX)

Caliber: 127x33 · factory build price: 55,804 ₽ · id `668fe5a998b5ad715703ddd6`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| L6 152mm | 6.0" | 2,423 ₽ | -3 | -3.5% | front sight (1), scope (25) |
| L6 152mm | 6.0" | 3,452 ₽ | -3 | -3.5% | front sight (1), scope (25) |
| XIX 152mm **(factory)** | 6.0" | 2,725 ₽ | -4 | -3% | front sight (1), scope (25) |

**Other main parts:** receiver 3 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** barrel: `mod_scope` (25).

**Factory build:**

```
mod_barrel: XIX 152mm  [3 options (required)]
  mod_sight_front: DE FS  [1 options]
mod_magazine: DE  [1 options]
mod_pistolgrip: DE RG  [2 options (required)]
mod_reciever: XIX slide  [3 options (required)]
  mod_sight_rear: DE RS  [1 options]
```

#### Makarov PM (t) 9x18PM pistol (PM (t))

Caliber: 9x18PM · factory build price: 10,708 ₽ · id `579204f224597773d619e051`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gun); magazine 3 (on the gun).

**Muzzle:** on the gun, 5 options (with the factory parts).

**Factory build:**

```
mod_magazine: PM  [3 options]
mod_pistolgrip: PM bak.  [5 options (required)]
mod_reciever: PM  [1 options (required)]
  mod_sight_rear: PM RS  [1 options]
```

#### Makarov PM 9x18PM pistol (PM)

Caliber: 9x18PM · factory build price: 9,288 ₽ · id `5448bd6b4bdc2dfc2f8b4569`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** receiver 1 (on the gun); magazine 3 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_magazine: PM  [3 options]
mod_pistolgrip: PM bak.  [5 options (required)]
mod_reciever: PM  [1 options (required)]
  mod_sight_rear: PM RS  [1 options]
```

#### PB 9x18PM silenced pistol (PB)

Caliber: 9x18PM · factory build price: 23,169 ₽ · id `56e0598dd2720bb5668b45a6`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** magazine 2 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Factory build:**

```
mod_magazine: PM  [2 options]
mod_muzzle: PB supp.  [1 options]
mod_pistolgrip: PB bak.  [1 options (required)]
```

#### SIG P226R 9x19 pistol (P226R)

Caliber: 9x19PARA · factory build price: 15,213 ₽ · id `56d59856d2720bd8418b456a`

**Barrel:** on the gun, 2 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| P226 112mm **(factory)** | 4.4" | 1,563 ₽ | -5 | -3% | nothing |
| P226 thr. | 4.4" | 1,562 ₽ | -4 | -3% | muzzle (6) |

**Other main parts:** receiver 5 (on the gun); pistol grip 7 (on the gun); magazine 2 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_barrel: P226 112mm  [2 options (required)]
mod_magazine: P226  [2 options]
mod_pistol_grip: P226 blk  [7 options (required)]
mod_reciever: P226R  [5 options (required)]
  mod_sight_front: P226 FS  [2 options]
  mod_sight_rear: P226 RS  [4 options]
```

#### Serdyukov SR-1MP Gyurza 9x21 pistol (SR-1MP)

Caliber: 9x21 · factory build price: 20,798 ₽ · id `59f98b4986f7746f546d2cef`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (2).

**Factory build:**

```
mod_magazine: SR-1MP  [1 options]
```

#### Stechkin APB 9x18PM silenced machine pistol (APB)

Caliber: 9x18PM · factory build price: 27,802 ₽ · id `5abccb7dd8ce87001773e277`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 1 (on the gun); pistol grip 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Factory build:**

```
mod_magazine: APS  [1 options]
mod_muzzle: APB  [1 options]
mod_pistol_grip: APS bak.  [1 options (required)]
mod_sight_front: APS FS  [1 options]
mod_sight_rear: APB RS  [2 options]
mod_stock: APB  [1 options]
```

#### Stechkin APS 9x18PM machine pistol (APS)

Caliber: 9x18PM · factory build price: 14,554 ₽ · id `5a17f98cfcdbcb0980087290`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 1 (on the gun); pistol grip 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_magazine: APS  [1 options]
mod_pistol_grip: APS bak.  [1 options (required)]
mod_sight_front: APS FS  [1 options]
mod_sight_rear: APS RS  [2 options]
```

#### TT-33 7.62x25 TT pistol (TT)

Caliber: 762x25TT · factory build price: 7,517 ₽ · id `571a12c42459771f627b58a0`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| TT 116mm **(factory)** | 4.6" | 1,165 ₽ | -4 | -3% | nothing |
| TT thr. | 4.6" | 2,149 ₽ | -5 | -3.25% | muzzle (1) |
| TT gilded | 4.6" | 9,386 ₽ | -4 | -3% | nothing |

**Other main parts:** pistol grip 5 (on the gun); magazine 2 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Factory build:**

```
mod_barrel: TT 116mm  [3 options (required)]
mod_magazine: tt-105  [2 options]
mod_pistol_grip: TT grips  [5 options (required)]
```

#### TT-33 7.62x25 TT pistol (Golden) (TT Gold)

Caliber: 762x25TT · factory build price: 47,887 ₽ · id `5b3b713c5acfc4330140bd8d`

**Barrel:** on the gun, 3 options (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| TT 116mm | 4.6" | 1,165 ₽ | -4 | -3% | nothing |
| TT thr. | 4.6" | 2,149 ₽ | -5 | -3.25% | muzzle (1) |
| TT gilded **(factory)** | 4.6" | 9,386 ₽ | -4 | -3% | nothing |

**Other main parts:** pistol grip 5 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the gun, 1 options (with the factory parts).

**Factory build:**

```
mod_barrel: TT gilded  [3 options (required)]
mod_magazine: tt-105  [1 options]
mod_pistol_grip: TT swag  [5 options (required)]
```

#### Yarygin MP-443 Grach 9x19 pistol (MP-443 Grach)

Caliber: 9x19PARA · factory build price: 12,675 ₽ · id `576a581d2459771e7b1bc4f1`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 1 (on the gun); magazine 2 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_mount` (1).

**Factory build:**

```
mod_magazine: MP-443  [2 options]
mod_pistol_grip: MP443  [1 options (required)]
```

### Revolvers

#### Chiappa Rhino 200DS 9x19 revolver (CR 200DS)

Caliber: 9x19PARA · factory build price: 7,852 ₽ · id `624c2e8614da335f1e034d8c`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 2 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_magazine: CR cyl.  [1 options (required)]
mod_pistol_grip: CR wood  [2 options (required)]
mod_sight_front: CR FS  [2 options]
```

#### Chiappa Rhino 50DS .357 revolver (CR 50DS)

Caliber: 9x33R · factory build price: 13,399 ₽ · id `61a4c8884f95bc3b2c5dc96f`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 2 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Factory build:**

```
mod_magazine: CR cyl.  [1 options (required)]
mod_pistol_grip: CR wood  [2 options (required)]
mod_sight_front: CR FS  [2 options]
mod_sight_rear: CR RS  [2 options]
```

#### MTs-255-12 12ga shotgun (MTs-255-12)

Caliber: 12g · factory build price: 22,556 ₽ · id `60db29ce99594040e04c4a27`

**Barrel:** on the gun, 1 option (required). The barrel decides what goes on the front of the gun.

| Barrel | Length | Price | Ergo | Recoil | Carries |
|---|---|---|---|---|---|
| MTs-255 755mm rib **(factory)** | 29.7" | 6,280 ₽ | -18 | -10% | muzzle (1), mount (2) |

**Other main parts:** handguard 1 (on the gun); stock 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** on the barrel, 1 options (with the factory parts).

**Optics and rails (factory build):** barrel: `mod_mount` (2).

**Factory build:**

```
mod_barrel: MTs-255 755mm rib  [1 options (required)]
  mod_muzzle: MTs choke  [1 options]
mod_handguard: MTs-255 beech  [1 options (required)]
mod_magazine: 255 cyl.  [1 options (required)]
mod_stock: MTs-255 wood  [1 options (required)]
```

#### Milkor M32A1 MSGL 40mm grenade launcher (MSGL)

Caliber: 40x46 · factory build price: 255,718 ₽ · id `6275303a9f372d6ea97f9ec7`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** stock 27 (on the gun); pistol grip 13 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_scope` (1); scope: `mod_scope` (1).

**Factory build:**

```
mod_magazine: MSGL  [1 options (required)]
mod_pistol_grip: ECS FDE  [13 options (required)]
mod_scope: M2A1  [1 options]
mod_stock: M4SS  [27 options (required)]
```

#### RSh-12 12.7x55 revolver (RSh-12)

Caliber: 127x55 · factory build price: 38,343 ₽ · id `633ec7c2a6918cb895019c6c`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 1 (on the gun); magazine 1 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_scope` (31).

**Factory build:**

```
mod_magazine: RSh12 cyl.  [1 options (required)]
mod_pistol_grip: RSh-12  [1 options (required)]
```

### Grenade launchers and flare guns

#### FN40GL Mk2 40mm grenade launcher (FN40GL)

Caliber: 40x46 · factory build price: 111,599 ₽ · id `5e81ebcd8e146c7080625e15`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Other main parts:** pistol grip 15 (on the gun).

**Muzzle:** no muzzle slot.

**Optics and rails (factory build):** gun: `mod_scope` (1).

**Factory build:**

```
mod_pistol_grip: ECS FDE  [15 options (required)]
```

#### FN40GL Mk2 grenade launcher (FN40GL)

Caliber: 40mmRU · id `639af924d0446708ee62294e`

Not buildable: no attachment slots.
#### FN40GL Mk2 grenade launcher (FN40GL)

Caliber: 40x46 · id `639c3fbbd0446708ee622ee9`

Not buildable: no attachment slots.
#### ROP-30 reactive flare cartridge (White) (Flare)

Caliber: 26x75 · id `62178be9d0050232da3485d9`

Not buildable: no attachment slots.
#### RSP-30 reactive signal cartridge (Blue) (Blue)

Caliber: 26x75 · id `66d98233302686954b0c6f81`

Not buildable: no attachment slots.
#### RSP-30 reactive signal cartridge (Firework) (Firework)

Caliber: 26x75 · id `675ea3d6312c0a5c4e04e317`

Not buildable: no attachment slots.
#### RSP-30 reactive signal cartridge (Green) (Green)

Caliber: 26x75 · id `6217726288ed9f0845317459`

Not buildable: no attachment slots.
#### RSP-30 reactive signal cartridge (Red) (Red)

Caliber: 26x75 · id `62178c4d4ecf221597654e3d`

Not buildable: no attachment slots.
#### RSP-30 reactive signal cartridge (Special Yellow) (S-Yellow)

Caliber: 26x75 · id `66d9f1abb16d9aacf5068468`

Not buildable: no attachment slots.
#### RSP-30 reactive signal cartridge (Yellow) (Yellow)

Caliber: 26x75 · id `624c0b3340357b5f566e8766`

Not buildable: no attachment slots.
#### ZiD SP-81 26x75 signal pistol (SP-81)

Caliber: 26x75 · id `620109578d82e67e7911abf2`

Not buildable: no attachment slots.
### Rocket launchers

#### RShG-2 72.5mm rocket launcher (RShG-2)

Caliber: 725 · factory build price: 42,500 ₽ · id `676bf44c5539167c3603e869`

**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.

**Muzzle:** no muzzle slot.

**Factory build:**

```
```
