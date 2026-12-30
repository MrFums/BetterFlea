"""Writes Research/attachment-stats.md: every weapon attachment's ergonomics, recoil, price and where it comes from.

This is the tally the random weapon builds are scored with (Offers/BuildQuality.cs). The optic preference table is
read straight from BuildQuality.cs, so the two can't drift apart.

Reads the clean install's SPT database (EFT 0.16.9.5 / SPT 4.1.6). Run with:
    python -I Research/tools/attachment_stats.py [path-to-SPT_Data/database] [output.md]
"""
import json
import os
import re
import sys
from collections import defaultdict

HERE = os.path.dirname(os.path.abspath(__file__))
def _spt_db():
    # The SPT install named in the repo's gitignored spt-path.txt, else the current folder
    p = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "spt-path.txt")
    root = open(p, encoding="utf-8").read().strip() if os.path.exists(p) else "."
    return os.path.join(root, "SPT_Runtime", "SPT_Data", "database")


DB = sys.argv[1] if len(sys.argv) > 1 else _spt_db()
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, "..", "attachment-stats.md")
QUALITY_CS = os.path.join(HERE, "..", "..", "Offers", "BuildQuality.cs")


def load(path):
    with open(os.path.join(DB, path), encoding="utf-8") as f:
        return json.load(f)


ITEMS = load("templates/items.json")
LOCALE = load("locales/global/en.json")
PRICE = {e["Id"]: e["Price"] for e in load("templates/handbook.json")["Items"]}
MOD = "5448fe124bdc2da5018b4567"
MONEY = {"5449016a4bdc2d6f028b456f", "5696686a4bdc2da3298b456a", "569668774bdc2da2298b4568"}
FENCE = "579dc571d53a0658a154fbec"
OPTICS = {"55818ae44bdc2dde698b456c", "55818add4bdc2d5b648b456f", "55818ad54bdc2ddc698b4569", "55818acf4bdc2dde698b456b", "55818aeb4bdc2ddc698b456a"}
SPECIAL_SCOPE = "55818aeb4bdc2ddc698b456a"


def name(tpl):
    return LOCALE.get(f"{tpl} Name") or ITEMS.get(tpl, {}).get("_name", tpl)


def short(tpl):
    return LOCALE.get(f"{tpl} ShortName") or name(tpl)


def raw(tpl):
    return ITEMS.get(tpl, {}).get("_name", tpl)


def props(tpl):
    return ITEMS.get(tpl, {}).get("_props", {}) or {}


def ancestors(tpl):
    chain, node = [], ITEMS.get(tpl, {}).get("_parent")
    while node and node in ITEMS and node not in chain:
        chain.append(node)
        node = ITEMS[node].get("_parent")
    return chain


def class_name(tpl):
    return ITEMS.get(ITEMS.get(tpl, {}).get("_parent"), {}).get("_name", "?")


def cell(text):
    return str(text).replace("|", "/")


# Where each item comes from: the best of trader cash, trader barter, quest-locked; otherwise found only. Fence skipped.
RANK = {"cash": 0, "barter": 1, "quest": 2}
SOURCE = {}
for trader in os.listdir(os.path.join(DB, "traders")):
    folder = os.path.join(DB, "traders", trader)
    if trader == FENCE or not os.path.exists(os.path.join(folder, "assort.json")):
        continue
    nick = load(f"traders/{trader}/base.json").get("nickname", trader)
    assort = load(f"traders/{trader}/assort.json")
    quest = set()
    if os.path.exists(os.path.join(folder, "questassort.json")):
        for group in load(f"traders/{trader}/questassort.json").values():
            quest.update(group.keys())
    for item in assort.get("items", []):
        if item.get("parentId") != "hideout":
            continue
        schemes = assort.get("barter_scheme", {}).get(item["_id"], [])
        kind = "quest" if item["_id"] in quest else "cash" if any(all(c["_tpl"] in MONEY for c in s) for s in schemes) else "barter"
        level = assort.get("loyal_level_items", {}).get(item["_id"], 1)
        known = SOURCE.get(item["_tpl"])
        if known is None or (RANK[kind], level) < (RANK[known[0]], known[2]):
            SOURCE[item["_tpl"]] = (kind, nick, level)


def source_text(tpl):
    found = SOURCE.get(tpl)
    if found is None:
        return "found only"
    kind, nick, level = found
    return f"{nick} LL{level}" + {"cash": "", "barter": " barter", "quest": " (quest)"}[kind]


# The optic preference table, read from BuildQuality.cs.
RULES = []
with open(QUALITY_CS, encoding="utf-8") as f:
    block = f.read().split("OpticRules =", 1)[1].split("];", 1)[0]
for key, rating, kind, budget in re.findall(r'\("([^"]+)",\s*([\d.]+),\s*OpticKind\.(\w+),\s*(true|false)\)', block):
    RULES.append((key, float(rating), kind, budget == "true"))


def optic_rating(tpl):
    for key, rating, kind, budget in RULES:
        if key.lower() in raw(tpl).lower():
            return rating, kind, budget
    return (0.2, "Special", False) if SPECIAL_SCOPE in ancestors(tpl) else (0.4, "Dot", False)


def zoom(tpl):
    modes = props(tpl).get("Zooms") or [[1]]
    return max([z for mode in modes for z in mode] or [1])


mods = [t for t, it in ITEMS.items() if it.get("_type") == "Item" and MOD in ancestors(t)]
by_class = defaultdict(list)
for t in mods:
    by_class[class_name(t)].append(t)

GROUPS = [
    ("Stocks and buffer tubes", ["Stock"]), ("Pistol grips", ["PistolGrip"]), ("Handguards", ["Handguard"]),
    ("Foregrips", ["Foregrip"]), ("Barrels", ["Barrel"]), ("Receivers and slides", ["Receiver"]),
    ("Gas blocks", ["Gasblock"]), ("Muzzle devices", ["FlashHider", "MuzzleCombo"]), ("Suppressors", ["Silencer"]),
    ("Charging handles", ["Charge"]), ("Magazines", ["Magazine", "CylinderMagazine", "SpringDrivenCylinder"]),
    ("Tactical devices", ["TacticalCombo", "Flashlight"]), ("Bipods", ["Bipod"]), ("Iron sights", ["IronSight"]),
    ("Mounts and rails", ["Mount"]), ("Other parts", ["AuxiliaryMod", "Launcher"]),
]

out = []
w = out.append
w("# Attachment stats and build scoring")
w("")
w("_Generated by `Research/tools/attachment_stats.py` from the game data (EFT 0.16.9.5). Don't edit by hand._")
w("")
w("Every weapon attachment in the game: what it adds to ergonomics, what it does to recoil, its handbook price, and")
w("where you get it. The random flea builds (`Offers/BuildQuality.cs`) are scored with exactly these numbers.")
w("")
w("## How a build is scored")
w("")
w("- **Ergonomics** of a gun = the gun's own ergonomics + every part's ergonomics. Higher is better.")
w("- **Recoil** of a gun = its base vertical and horizontal recoil × (1 + the sum of every part's recoil % / 100).")
w("  Parts with a negative recoil % (stocks, muzzle brakes, suppressors) lower it. Lower is better.")
w("- Each build has a **style**: ergo (85% ergonomics, 15% recoil), hybrid (50/50) or recoil (15/85). Ergo and hybrid")
w("  builds are much more common (`buildStyles` in config: 45% / 40% / 15%).")
w("- When a part is picked, every part that fits the slot is scored against the others for the build's style. How")
w("  hard a build leans on the best-scoring parts is the tier's `statFocus` (stripped 0, stock 0.5, found 1.5,")
w("  modded 4). Modded builds also make 3 complete builds (`bestOf`) and keep the one that scores best:")
w("  `score = ergo weight × total ergonomics − recoil weight × total recoil %`.")
w("- **Where a part comes from** counts too, more on higher tiers: a part a trader sells for money is what most")
w("  players run, even when a found-only part is slightly better. Trader cash 1.0, barter 0.85, quest-locked 0.6,")
w("  found only 0.45 (raised to the power statFocus / 2).")
w("- **Colour**: the first coloured part (tan/FDE, black, olive) sets the build's colour; on higher tiers other parts")
w("  follow it (`colourMatch`: found 0.6, modded 0.95). Some found and modded builds start out tan.")
w("- **Optics** are chosen by how much players like them (table below), not by their stats, then the mounts they need")
w("  are found. Higher tiers lean hard on the top of the table; Russian reflexes show up mostly on lower tiers.")
w("")

# Optic preferences
w("## Optic preferences")
w("")
w("Rating 0-1, how much players like the sight. Optics that suit the gun only: red dots on pistols, up to 4x on SMGs")
w("and shotguns, up to 8x on rifles, machine guns and marksman rifles (an SR-25 runs a 1-6x or 1-8x), anything on")
w("bolt-action sniper rifles.")
w("")
w("Players want a **1x setting**. An optic that starts at 2.5x or more (ACOG, PSO, a 3x prism) is used about 8% as")
w("often as its rating says; a 2x prism like the Compact 2x32 is fine. Only bolt-action sniper rifles take sniper")
w("scopes (about 35% as often as their rating), and even there an LPVO is the usual pick.")
w("**Budget** sights (EXPS3, 553, MRS, OKP-7, PK-06, PS-320...) are common on lower tiers and half as likely on modded")
w("builds. A small backup red dot only goes next to a main scope of 3x or more.")
w("")
w("How well each kind suits each group of guns (1 = no lean either way). Big-bore means 7.62 and full-power calibres")
w("(AKM, Mk47 Mutant, the 7.62 MDR, SA-58) and every marksman rifle:")
w("")
w("| Kind | Big-bore | 5.56/5.45 rifles | Bolt-action | SMGs | Shotguns | Pistols |")
w("|---|---|---|---|---|---|---|")
w("| LPVO (1-6x, 1-8x) | 3 | 1.3 | 2 | 0.5 | 0.5 | 0.1 |")
w("| Specter DR | 0.75 | 0.75 | 1 | 3 | 1 | 0.1 |")
w("| Holo (EOTech) | 0.4 | 1 | 0.3 | 1 | 1 | 0.1 |")
w("| HHS-1 | 0.5 | 1.8 | 0.3 | 1 | 1 | 0.1 |")
w("| Red dot | 0.5 | 1 | 0.3 | 1 | 1 | 0.1 |")
w("| Small red dot (RMR, T-1) | 1 | 1 | 1 | 1 | 1 | 1 |")
w("| Prism (Compact 2x32) | 1 | 1 | 0.3 | 2 | 1 | 0.1 |")
w("| PK-120 | 1 | 1 | 1 | 1 | 2.5 | 0.1 |")
w("| Thermal | 1 | 0.2 | 1 | 0.2 | 0.2 | 0.1 |")
w("")
w("A small red dot as the only sight on anything but a pistol counts 0.3 on top of this.")
w("")
w("Scope mounts: Nightforce rings are the high-tier pick (3x as likely on modded builds); mounts with extra slots for")
w("a red dot (JP, Recknagel, AR-PEPR) are the easy pick on lower tiers (1.5x).")
w("")
w("| Optic | Short | Kind | Zoom | 1x | Rating | Budget | Ergo | Price | Source |")
w("|---|---|---|---|---|---|---|---|---|---|")
optics = [t for t in mods if set(ancestors(t)) & OPTICS and class_name(t) not in ("NightVision", "ThermalVision")]
for t in sorted(optics, key=lambda t: (-optic_rating(t)[0], raw(t))):
    rating, kind, budget = optic_rating(t)
    one_x = any(z <= 1 for mode in (props(t).get("Zooms") or [[1]]) for z in mode)
    w(f"| {cell(name(t))} | {cell(short(t))} | {kind} | {zoom(t):g}x | {'yes' if one_x else 'no'} | {rating:.2f} | {'yes' if budget else ''} "
      f"| {props(t).get('Ergonomics', 0):g} | {PRICE.get(t, 0):,} ₽ | {source_text(t)} |")
w("")

# Best trader-bought parts
w("## Best trader parts by type")
w("")
w("The parts most builds end up with: the best ergonomics and the best recoil among parts a trader sells for money.")
w("")
for title, classes in GROUPS:
    parts = [t for c in classes for t in by_class.get(c, []) if SOURCE.get(t, ("",))[0] == "cash"]
    if not parts:
        continue
    best_ergo = sorted(parts, key=lambda t: (-(props(t).get("Ergonomics") or 0), props(t).get("Recoil") or 0))[:5]
    best_recoil = sorted(parts, key=lambda t: (props(t).get("Recoil") or 0, -(props(t).get("Ergonomics") or 0)))[:5]
    w(f"**{title}**: ergo " + ", ".join(f"{cell(short(t))} ({props(t).get('Ergonomics', 0):+g})" for t in best_ergo)
      + "; recoil " + ", ".join(f"{cell(short(t))} ({props(t).get('Recoil', 0):+g}%)" for t in best_recoil))
    w("")

# Full tables
w("## Every attachment")
w("")
w("Sorted best ergonomics first, then best recoil. Recoil is a percentage change.")
w("")
for title, classes in GROUPS:
    parts = [t for c in classes for t in by_class.get(c, [])]
    if not parts:
        continue
    w(f"### {title} ({len(parts)})")
    w("")
    w("| Part | Short | Ergo | Recoil % | Price | Source | Flea |")
    w("|---|---|---|---|---|---|---|")
    for t in sorted(parts, key=lambda t: (-(props(t).get("Ergonomics") or 0), props(t).get("Recoil") or 0, raw(t))):
        p = props(t)
        w(f"| {cell(name(t))} | {cell(short(t))} | {p.get('Ergonomics', 0):g} | {p.get('Recoil', 0):g} | {PRICE.get(t, 0):,} ₽ "
          f"| {source_text(t)} | {'yes' if p.get('CanSellOnRagfair', True) else 'no'} |")
    w("")

with open(OUT, "w", encoding="utf-8") as f:
    f.write("\n".join(out))
print(f"wrote {OUT}: {len(mods)} attachments, {len(optics)} optics, {len(RULES)} optic rules")
