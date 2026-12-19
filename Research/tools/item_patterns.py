"""Per-item patterns of the live PvE flea, for the generator to roll from (never a copy of any listing).
    python -I Research/tools/item_patterns.py <export folder>

For every item with offers in the captures (both runs, traders and packs left out):
    p   how listed it is against the other items of its handbook category (offers / the category's mean, times 1.2);
        0.1 for items searched for that had no offers
For items with 12 or more offers:
    m   share of full offers with more than one item
    u   share of offers that are used (uses or resource left under full)    } items with uses: meds, food, keys,
    um  share of used offers with more than one item                         } keycards, fuel, repair kits
    l   uses left as a share of full, for used offers: p10, p25, p50, p75, p90

Writes Offers/item-patterns.json.
"""
import collections
import gzip
import json
import os
import statistics
import sys

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
EXPORT = sys.argv[1]
RUNS = ["2026-12-12T19-09-44Z", "2026-12-12T20-56-44Z"]


def meta(name):
    with open(os.path.join(EXPORT, "meta", "1.3.5.1.48982", name), encoding="utf-8") as f:
        data = json.load(f)
    return data.get("data", data)


ITEMS, HANDBOOK = meta("items.json"), meta("handbook.json")
CATEGORY = {c["Id"]: c.get("ParentId") for c in HANDBOOK["Categories"]}
PLACE = {i["Id"]: i["ParentId"] for i in HANDBOOK["Items"]}


def top(tpl):
    c = PLACE.get(tpl)
    while CATEGORY.get(c):
        c = CATEGORY[c]
    return c


def left(tpl, upd):
    p = ITEMS[tpl]["_props"]
    if p.get("MaximumNumberOfUsage"):
        m = p["MaximumNumberOfUsage"]
        return (m - (upd.get("Key") or {}).get("NumberOfUsages", 0)) / m, m
    for kind, value, full in (("MedKit", "HpResource", "MaxHpResource"), ("FoodDrink", "HpPercent", "MaxResource"),
                              ("RepairKit", "Resource", "MaxRepairResource"), ("Resource", "Value", "MaxResource")):
        is_kind = {"MedKit": "543be5664bdc2dd4348b4569", "FoodDrink": "543be6674bdc2df1348b4569", "RepairKit": "616eb7aea207f41933308f46",
                   "Resource": "5d650c3e815116009f6201d2"}[kind] in ancestors(tpl)
        if p.get(full) and p[full] > 1 and is_kind:
            return (upd.get(kind) or {}).get(value, p[full]) / p[full], p[full]
    return None


def ancestors(tpl):
    out = []
    while tpl:
        out.append(tpl)
        tpl = ITEMS.get(tpl, {}).get("_parent")
    return out


# Each offer once: the second run is the later look at the categories it covered, the first run for the rest.
offers = {}
for run in RUNS:
    with gzip.open(os.path.join(EXPORT, "pve", run, "offers.jsonl.gz"), "rt", encoding="utf-8") as f:
        for line in f:
            o = json.loads(line)
            if not o["isTrader"] and not (o["sellInOnePiece"] and o["quantity"] > 1) and o["items"][0]["_tpl"] in ITEMS:
                offers[o["_id"]] = o

by = collections.defaultdict(list)
for o in offers.values():
    by[o["items"][0]["_tpl"]].append(o)

counts = {t: len(v) for t, v in by.items()}
per_cat = collections.defaultdict(list)
for t, n in counts.items():
    per_cat[top(t)].append(n)
# Scaled so a category's items average 1.2, what the random popularity roll averages: the listing settings stay right.
cat_mean = {c: statistics.mean(v) / 1.2 for c, v in per_cat.items()}

out = {}
for t, v in by.items():
    row = {"p": round(counts[t] / max(1, cat_mean.get(top(t), 1)), 3)}
    if len(v) >= 12:
        states = [left(t, o["items"][0].get("upd") or {}) for o in v]
        full = [o for o, s in zip(v, states) if not s or s[0] >= 0.999]
        used = [(o, s[0]) for o, s in zip(v, states) if s and s[0] < 0.999]
        if full:
            row["m"] = round(sum(o["quantity"] > 1 for o in full) / len(full), 3)
        if any(states):
            row["u"] = round(len(used) / len(v), 3)
            if used:
                row["um"] = round(sum(o["quantity"] > 1 for o, _ in used) / len(used), 3)
                shares = sorted(s for _, s in used)
                row["l"] = [round(shares[min(len(shares) - 1, int(len(shares) * q))], 3) for q in (0.1, 0.25, 0.5, 0.75, 0.9)]
    out[t] = row

# Searched for and not one offer: hardly anyone sells these.
with gzip.open(os.path.join(ROOT, "Research", "_live", "live-offers.json.gz"), "rt", encoding="utf-8") as f:
    for t in json.load(f).get("none", []):
        out.setdefault(t, {"p": 0.1, "z": 1})

# Gun parts: how often live players fit each part when they build a gun, against the other parts of its kind (all
# lights, all foregrips). The builder multiplies its own choice by this, so builds lean to the parts players use
# (a Surefire X400, a Magpul rail) while staying random.
MOD = "5448fe124bdc2da5018b4567"
added = collections.Counter()
for run in RUNS[:1]:
    with gzip.open(os.path.join(EXPORT, "pve", run, "builds.jsonl.gz"), "rt", encoding="utf-8") as f:
        for line in f:
            b = json.loads(line)
            if b["kind"] == "weapon":
                for part in b["partsAdded"]:
                    added[part["tpl"]] += 1
by_kind = collections.defaultdict(list)
for t, item in ITEMS.items():
    if item.get("_type") == "Item" and MOD in ancestors(t):
        by_kind[item["_parent"]].append(t)
for kind, tpls in by_kind.items():
    total = sum(added[t] for t in tpls)
    if total < 20:
        continue
    mean = total / len(tpls)
    for t in tpls:
        out.setdefault(t, {})["w"] = round(min(4.0, max(0.4, ((added[t] + 0.5) / (mean + 0.5)) ** 0.5)), 2)

with open(os.path.join(ROOT, "Offers", "item-patterns.json"), "w", encoding="utf-8") as f:
    json.dump({"Captured": "2026-12-12", "Items": out}, f, separators=(",", ":"), sort_keys=True)
print(len(out), "items,", sum("u" in r for r in out.values()), "with used patterns,", sum("m" in r for r in out.values()), "with stack patterns")
