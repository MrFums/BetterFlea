"""Writes Research/weapon-builds-reference.md: how every weapon in the game data can be built.

Reads the clean install's SPT database (EFT 0.16.9.5 / SPT 4.1.6). Run with:
    python -I Research/tools/weapon_reference.py [path-to-SPT_Data/database] [output.md]
Modded weapons are added by mods at server start, so they are not in these files and not covered.
"""
import json
import os
import re
import sys
from collections import Counter, defaultdict

def _spt_db():
    # The SPT install named in the repo's gitignored spt-path.txt, else the current folder
    p = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "spt-path.txt")
    root = open(p, encoding="utf-8").read().strip() if os.path.exists(p) else "."
    return os.path.join(root, "SPT_Runtime", "SPT_Data", "database")


DB = sys.argv[1] if len(sys.argv) > 1 else _spt_db()
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "weapon-builds-reference.md")


def load(path):
    with open(os.path.join(DB, path), encoding="utf-8") as f:
        return json.load(f)


ITEMS = load("templates/items.json")
LOCALE = load("locales/global/en.json")
GLOBALS = load("globals.json")
PRICE = {e["Id"]: e["Price"] for e in load("templates/handbook.json")["Items"]}
WEAPON = "5422acb9af1c889c16000029"

CLASS_TITLES = {
    "AssaultRifle": "Assault rifles", "AssaultCarbine": "Assault carbines", "MarksmanRifle": "Marksman rifles",
    "SniperRifle": "Bolt-action and sniper rifles", "Smg": "SMGs", "Shotgun": "Shotguns", "MachineGun": "Machine guns",
    "Pistol": "Pistols", "Revolver": "Revolvers", "GrenadeLauncher": "Grenade launchers and flare guns",
    "RocketLauncher": "Rocket launchers",
}
SLOT_WORDS = {
    "mod_barrel": "barrel", "mod_reciever": "receiver", "mod_handguard": "handguard", "mod_gas_block": "gas block",
    "mod_muzzle": "muzzle", "mod_muzzle_000": "muzzle", "mod_muzzle_001": "muzzle 2", "mod_stock": "stock",
    "mod_pistol_grip": "pistol grip", "mod_pistolgrip": "pistol grip", "mod_magazine": "magazine",
    "mod_scope": "scope", "mod_mount": "mount", "mod_sight_front": "front sight", "mod_sight_rear": "rear sight",
    "mod_foregrip": "foregrip", "mod_launcher": "launcher", "mod_tactical": "tactical", "mod_bipod": "bipod",
    "mod_charge": "charging handle", "mod_catch": "catch", "mod_hammer": "hammer", "mod_trigger": "trigger",
    "mod_equipment": "equipment", "mod_nvg": "NVG",
}


def word(slot):
    if slot in SLOT_WORDS:
        return SLOT_WORDS[slot]
    base = re.sub(r"_\d+$", "", slot)
    return SLOT_WORDS.get(base, slot.replace("mod_", "").replace("_", " "))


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


def slots(tpl):
    out = []
    for slot in props(tpl).get("Slots", []) or []:
        filters = slot.get("_props", {}).get("filters") or [{}]
        allowed = [t for t in (filters[0].get("Filter") or []) if t in ITEMS]
        out.append({"name": slot.get("_name"), "required": bool(slot.get("_required")), "allowed": allowed})
    return out


def slot_of(parent_tpl, slot_name):
    return next((s for s in slots(parent_tpl) if s["name"] == slot_name), None)


def inches(tpl):
    text = f"{raw(tpl)} {short(tpl)}"
    mm = re.search(r"(\d{3})\s*mm", text)
    if mm:
        return round(int(mm.group(1)) / 25.4, 1)
    inch = re.search(r"(\d{1,2}(?:[.,]\d{1,2})?)\s*(?:\"|inch)", text)
    if inch:
        return float(inch.group(1).replace(",", "."))
    return None


def money(v):
    return f"{int(round(v)):,} ₽" if v else "—"


DEFAULT = {}
for preset in GLOBALS["ItemPresets"].values():
    if preset.get("_encyclopedia"):
        DEFAULT[preset["_encyclopedia"]] = preset


class Factory:
    """The weapon's default preset as a tree: each item knows its parent template and slot."""

    def __init__(self, tpl):
        self.preset = DEFAULT.get(tpl)
        self.items = self.preset["_items"] if self.preset else []
        self.by_id = {i["_id"]: i for i in self.items}
        self.children = defaultdict(list)
        for i in self.items:
            if i.get("parentId") in self.by_id:
                self.children[i["parentId"]].append(i)
        self.root = self.by_id.get(self.preset["_parent"]) if self.preset else None

    def path(self, item):
        parts = []
        while item and item.get("slotId") and item.get("parentId") in self.by_id:
            parts.append(item["slotId"])
            item = self.by_id[item["parentId"]]
        return list(reversed(parts))

    def find(self, slot_name):
        return [i for i in self.items if i.get("slotId") == slot_name]

    def price(self):
        return sum(PRICE.get(i["_tpl"], 0) for i in self.items)


def describe_path(path):
    if not path:
        return "the gun"
    return " → ".join(word(p) for p in path)


def first_slot_anywhere(tpl, factory, slot_name):
    """Where a slot first appears: on the gun, or on a factory part (path), with its option count."""
    s = slot_of(tpl, slot_name)
    if s:
        return [], s
    for item in factory.items:
        s = slot_of(item["_tpl"], slot_name)
        if s:
            return factory.path(item) + [], s
    return None, None


def weapon_section(tpl, stats):
    f = Factory(tpl)
    cls = ITEMS[ITEMS[tpl]["_parent"]]["_name"]
    p = props(tpl)
    lines = [f"#### {name(tpl)} ({short(tpl)})", ""]
    facts = [f"Caliber: {p.get('ammoCaliber', '—').replace('Caliber', '')}"]
    if f.preset:
        facts.append(f"factory build price: {money(f.price())}")
    facts.append(f"id `{tpl}`")
    lines.append(" · ".join(facts))
    lines.append("")

    top = slots(tpl)
    if not top and not f.preset:
        lines.append("Not buildable: no attachment slots.")
        stats["layout"]["not buildable"].append(short(tpl))
        return lines

    # Barrel
    barrel_items = f.find("mod_barrel")
    barrel_parent, barrel_slot, barrel_path = None, None, None
    if barrel_items:
        bi = barrel_items[0]
        barrel_parent = f.by_id[bi["parentId"]]["_tpl"]
        barrel_slot = slot_of(barrel_parent, "mod_barrel")
        barrel_path = f.path(bi)
    elif slot_of(tpl, "mod_barrel"):
        barrel_parent, barrel_slot, barrel_path = tpl, slot_of(tpl, "mod_barrel"), ["mod_barrel"]
    else:
        # No factory build: look one level down (e.g. receivers that hold the barrel).
        for s in top:
            holder = next((o for o in s["allowed"] if slot_of(o, "mod_barrel")), None)
            if holder:
                barrel_parent, barrel_slot, barrel_path = holder, slot_of(holder, "mod_barrel"), [s["name"], "mod_barrel"]
                break

    if barrel_slot:
        where = "on the gun" if len(barrel_path) == 1 else f"on the {describe_path(barrel_path[:-1])}"
        if len(barrel_path) == 1:
            layout = "barrel on the gun"
        elif barrel_path[0] == "mod_reciever":
            layout = "barrel on the receiver"
        else:
            layout = f"barrel on the {short(barrel_parent)} ({word(barrel_path[0])} slot)"
            where = f"on the {short(barrel_parent)}, which sits in the {word(barrel_path[0])} slot"
        stats["layout"][layout].append(short(tpl))
        factory_barrel = barrel_items[0]["_tpl"] if barrel_items else None
        options = barrel_slot["allowed"]
        stats["barrels"].append(len(options))
        lines.append(f"**Barrel:** {where}, {len(options)} option{'s' if len(options) != 1 else ''}"
                     f"{' (required)' if barrel_slot['required'] else ''}. The barrel decides what goes on the front of the gun.")
        lines.append("")
        lines.append("| Barrel | Length | Price | Ergo | Recoil | Carries |")
        lines.append("|---|---|---|---|---|---|")
        for b in sorted(options, key=lambda t: (inches(t) or 0, raw(t))):
            bp = props(b)
            carries = ", ".join(f"{word(s['name'])} ({len(s['allowed'])})" for s in slots(b)) or "nothing"
            length = f"{inches(b)}\"" if inches(b) else "—"
            mark = " **(factory)**" if b == factory_barrel else ""
            lines.append(f"| {short(b)}{mark} | {length} | {money(PRICE.get(b))} | {bp.get('Ergonomics', 0):g} | {bp.get('Recoil', 0):g}% | {carries} |")
        lines.append("")
    else:
        stats["layout"]["no barrel part"].append(short(tpl))
        lines.append("**Barrel:** no barrel part. The barrel is part of the gun, so the build is set by the other parts below.")
        lines.append("")

    # Main parts that change the build: receiver, handguard, gas block, stock, with counts and where they sit.
    main = []
    for slot_name in ("mod_reciever", "mod_handguard", "mod_gas_block", "mod_stock", "mod_pistol_grip", "mod_magazine"):
        path, s = first_slot_anywhere(tpl, f, slot_name)
        if s and s["allowed"]:
            where = "gun" if not path else describe_path(path)
            main.append(f"{word(slot_name)} {len(s['allowed'])} (on the {where})")
    if main:
        lines.append("**Other main parts:** " + "; ".join(main) + ".")
        lines.append("")

    # Muzzle: where it goes on the factory build.
    muzzle_path, muzzle_slot = None, None
    for item in [f.root] + f.items if f.root else []:
        for mn in ("mod_muzzle", "mod_muzzle_000"):
            s = slot_of(item["_tpl"], mn)
            if s:
                muzzle_path, muzzle_slot = (f.path(item) if item is not f.root else []), s
                break
        if muzzle_slot:
            break
    if not f.root:
        mp, ms = first_slot_anywhere(tpl, f, "mod_muzzle")
        muzzle_path, muzzle_slot = mp, ms
    if muzzle_slot:
        on = "the gun" if not muzzle_path else f"the {describe_path(muzzle_path)}"
        stats["muzzle"]["on " + ("the gun" if not muzzle_path else word(muzzle_path[-1]))] += 1
        lines.append(f"**Muzzle:** on {on}, {len(muzzle_slot['allowed'])} options (with the factory parts).")
    else:
        stats["muzzle"]["none"] += 1
        lines.append("**Muzzle:** no muzzle slot.")
    lines.append("")

    # Optics: every scope or mount slot on the factory build, with where it is.
    optics = []
    seen = set()
    for item in ([f.root] if f.root else []) + f.items:
        for s in slots(item["_tpl"]):
            if s["name"].startswith(("mod_scope", "mod_mount")) and s["allowed"]:
                where = "gun" if item is f.root else describe_path(f.path(item))
                key = (where, s["name"])
                if key in seen:
                    continue
                seen.add(key)
                optics.append(f"{where}: `{s['name']}` ({len(s['allowed'])})")
    if optics:
        lines.append("**Optics and rails (factory build):** " + "; ".join(optics[:8]) + ("; …" if len(optics) > 8 else "") + ".")
        lines.append("")

    # Factory build tree.
    if f.root:
        lines.append("**Factory build:**")
        lines.append("")
        lines.append("```")

        def walk(item, depth):
            for child in sorted(f.children.get(item["_id"], []), key=lambda c: c.get("slotId") or ""):
                if child.get("slotId", "").startswith(("cartridges", "patron_in_weapon", "camora")):
                    continue
                s = slot_of(item["_tpl"], child.get("slotId")) or {"allowed": [], "required": False}
                req = " (required)" if s["required"] else ""
                lines.append(f"{'  ' * depth}{child.get('slotId')}: {short(child['_tpl'])}  [{len(s['allowed'])} options{req}]")
                walk(child, depth + 1)

        walk(f.root, 0)
        lines.append("```")
    else:
        lines.append("_No factory build in the game data._")
    lines.append("")
    return lines


def main():
    weapon_ids = [t for t, it in ITEMS.items() if it.get("_type") == "Item" and WEAPON in ancestors(t)]
    stats = {"layout": defaultdict(list), "barrels": [], "muzzle": Counter()}
    by_class = defaultdict(list)
    for tpl in weapon_ids:
        by_class[ITEMS[ITEMS[tpl]["_parent"]]["_name"]].append(tpl)

    sections = []
    for cls in sorted(by_class, key=lambda c: list(CLASS_TITLES).index(c) if c in CLASS_TITLES else 99):
        sections.append(f"### {CLASS_TITLES.get(cls, cls)}")
        sections.append("")
        for tpl in sorted(by_class[cls], key=lambda t: name(t)):
            sections.extend(weapon_section(tpl, stats))

    multi = sum(1 for n in stats["barrels"] if n >= 2)
    head = [
        "# Weapon build reference (EFT 0.16.9.5, SPT 4.1.6)",
        "",
        "Generated from the game data in the clean install by `Research/tools/weapon_reference.py`. Re-run it after a game or SPT update.",
        "Modded weapons are not included: mods add them when the server starts, so they aren't in these files.",
        "",
        "## How guns are built in this version",
        "",
        f"- **{len(weapon_ids)} weapons** in the game data, including flare guns and launchers that can't be built.",
        f"- **The barrel sets the build** on guns that have a barrel part. It carries the muzzle (and on many guns the gas block, front sight or foregrip), so swapping it changes what can go on the front of the gun. {len(stats['barrels'])} guns have a barrel part; {multi} of them have more than one barrel to choose from.",
        "- **Where the barrel sits decides the build order.** On the gun itself (MDR, SA-58, Glocks, shotguns), or on the receiver (AR-15 family, SCAR, AUG, MCX, SR-25, MPX): there the receiver is chosen first, then the barrel and handguard on it.",
        "- **Guns with no barrel part** (AKs, VAL/VSS, MP5, MP7, PP-19 and others) have the barrel built in. Their build is set by the handguard, gas tube, dust cover, muzzle and stock.",
        "- **Muzzle position:** " + ", ".join(f"{k}: {v}" for k, v in stats["muzzle"].most_common()) + ".",
        "- **Optics** go on a top rail (receiver, dust cover or the gun), on a mount on that rail, or on a side rail of the handguard. The AR-15 carry handle sits in the rear sight slot and has its own small scope slot.",
        "- **Handguard length vs barrel:** the game gives each part a size (`ExtraSizeLeft`). On the M4A1: 10.3\" barrel 2, 13.7\"–18\" barrels 3, 20\" barrel 4; short handguards (4\"–12\") 1, mid 2, long (13.5\"–15.8\") 3. A handguard bigger than the barrel sticks out past it.",
        "- **Conflicts:** many barrels list handguards they can't take (`ConflictingItems`), e.g. the AR-15 18\" and 20\" barrels each list 7. SPT's compatibility check enforces these.",
        "",
        "## Layouts",
        "",
        "| Layout | Count | Weapons |",
        "|---|---|---|",
    ]
    for layout, names in sorted(stats["layout"].items(), key=lambda kv: -len(kv[1])):
        head.append(f"| {layout} | {len(names)} | {', '.join(sorted(names))} |")
    head.append("")
    head.append("## Weapons")
    head.append("")

    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(head + sections))
    print(f"wrote {OUT}: {len(weapon_ids)} weapons")


main()
