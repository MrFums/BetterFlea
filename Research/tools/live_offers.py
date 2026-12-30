"""Writes Research/_live/live-offers.json.gz: every player listing from the live flea captures, small enough to measure
and tune by. Not part of the mod. Run with:
    python -I Research/tools/live_offers.py <export folder> [game version]

Takes each item's offers from the newest run whose `coverage` includes its category (see COVERAGE). No seller names or
ids go in: a seller is a number with a rating and a badge. Text players typed (tags, map notes) is left out.
"""
import collections
import glob
import gzip
import json
import os
import sys

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
EXPORT = sys.argv[1]
VERSION = sys.argv[2] if len(sys.argv) > 2 else "1.3.5.1.48982"
# Runs that only cover some top categories. Any other run covers everything.
COVERAGE = {"2026-12-12T20-56-44Z": {"Weapons", "Gear", "Barter items", "Keys"}}
CURRENCY = {"5449016a4bdc2d6f028b456f": 0, "5696686a4bdc2da3298b456a": 1, "569668774bdc2da2298b4568": 2}
TYPED = {"Tag", "Map", "Dogtag", "Lockable", "RecodableComponent"}


def lines(path):
    with gzip.open(path, "rt", encoding="utf-8") as f:
        return [json.loads(line) for line in f]


def load(name):
    with open(os.path.join(EXPORT, "meta", VERSION, name), encoding="utf-8") as f:
        data = json.load(f)
    return data.get("data", data)


ITEMS, HANDBOOK, LOCALE = load("items.json"), load("handbook.json"), load("locale_en.json")
PARENT = {c["Id"]: c.get("ParentId") for c in HANDBOOK["Categories"]}
PLACE = {i["Id"]: i["ParentId"] for i in HANDBOOK["Items"]}


def top(tpl):
    here = PLACE.get(tpl)
    while here and PARENT.get(here):
        here = PARENT[here]
    return LOCALE.get(here, here)


class Table:
    """Each distinct value once, referred to by number."""

    def __init__(self):
        self.rows, self.index = [], {}

    def add(self, value):
        key = json.dumps(value, sort_keys=True)
        if key not in self.index:
            self.index[key] = len(self.rows)
            self.rows.append(value)
        return self.index[key]


tpls, slots, upds, trees, sellers = Table(), Table(), Table(), Table(), []
seller_index = {}


def clean(upd, root):
    upd = {k: v for k, v in (upd or {}).items() if k not in TYPED}
    count = int(float(upd.get("StackObjectsCount", 1)))
    if root or count == 1:
        upd.pop("StackObjectsCount", None)
    else:
        upd["StackObjectsCount"] = count
    buff = upd.get("Buff")
    if buff:
        # Two spellings on live; SPT reads one.
        upd["Buff"] = {"Rarity": str(buff.get("Rarity", "Common")).capitalize(), "BuffType": buff["BuffType"],
                       "Value": float(buff["Value"]), "ThresholdDurability": float(buff["ThresholdDurability"])}
    return upds.add(upd) if upd else -1


def tree(items):
    if len(items) == 1:
        return -1
    children = collections.defaultdict(list)
    for item in items[1:]:
        children[item["parentId"]].append(item)
    order, place, rows = [items[0]], {items[0]["_id"]: 0}, []
    for item in order:
        for child in children[item["_id"]]:
            place[child["_id"]] = len(order)
            order.append(child)
            row = [tpls.add(child["_tpl"]), place[item["_id"]], slots.add(child["slotId"]), clean(child.get("upd"), False)]
            if isinstance(child.get("location"), int):
                row.append(child["location"])
            rows.append(row)
    assert len(order) == len(items), items[0]["_id"]
    return trees.add(rows)


def seller(user):
    if user["key"] not in seller_index:
        seller_index[user["key"]] = len(sellers)
        sellers.append([round(user["rating"], 2), user["selectedMemberCategory"], int(user["isRatingGrowing"])])
    return seller_index[user["key"]]


runs = []
for folder in sorted(glob.glob(os.path.join(EXPORT, "pve", "20*")), reverse=True):
    runs.append((COVERAGE.get(os.path.basename(folder)), lines(os.path.join(folder, "offers.jsonl.gz")),
                 lines(os.path.join(folder, "pages.jsonl.gz")), os.path.basename(folder), folder))

source = {}
for tpl in ITEMS:
    source[tpl] = next(i for i, run in enumerate(runs) if run[0] is None or top(tpl) in run[0])

offers, trader = collections.defaultdict(list), collections.Counter()
searched = {}
for i, (_, found, pages, _, _) in enumerate(runs):
    for offer in found:
        tpl = offer["items"][0]["_tpl"]
        if source[tpl] == i and tpl not in CURRENCY and offer["quantity"] > 0:
            if offer["isTrader"]:
                trader[tpl] += 1
            else:
                offers[tpl].append(offer)
    for page in pages:
        tpl = page["selectedCategory"]
        if source.get(tpl) == i:
            searched[tpl] = max(searched.get(tpl, 0), page["offersCount"])

# What the category tree says is up, for the items the capture has nothing of.
tree_counts = {}
for i, (_, _, _, _, folder) in enumerate(runs):
    with open(os.path.join(folder, "categories.json"), encoding="utf-8") as f:
        for seen in json.load(f):
            for tpl, count in seen["categories"].items():
                if source.get(tpl) == i:
                    tree_counts[tpl] = count

out, missed, short = {}, {}, {}
for tpl, found in sorted(offers.items()):
    found.sort(key=lambda o: o["requirementsCost"] / (o["quantity"] if o["sellInOnePiece"] else 1))
    rows = []
    for place, offer in enumerate(found):
        pay = [[r["count"], CURRENCY[r["_tpl"]]] for r in offer["requirements"]]
        row = [pay[0][0], pay[0][1], offer["quantity"], int(offer["sellInOnePiece"]), offer["endTime"] - offer["startTime"],
               max(300, offer["endTime"] - offer["seenAt"]), seller(offer["user"]), min(9, place * 10 // len(found)),
               clean(offer["items"][0].get("upd"), True), tree(offer["items"])]
        if len(pay) > 1:
            row.append(pay[1:])
        rows.append(row)
    count = max(len(rows), searched.get(tpl, 0) - trader[tpl])
    if count > len(rows):
        short[LOCALE.get(tpl + " ShortName", tpl)] = (len(rows), count)
    out[tpl] = {"n": count, "o": rows}

sellable = {t for t, i in ITEMS.items() if i.get("_type") == "Item" and i["_props"].get("CanSellOnRagfair")}
none = []
for tpl in sorted(sellable - set(out)):
    if tree_counts.get(tpl, 0) > trader[tpl]:
        missed[tpl] = tree_counts[tpl] - trader[tpl]
    else:
        none.append(tpl)

data = {"captured": runs[-1][3][:10], "mode": "pve", "tpls": tpls.rows, "slots": slots.rows, "upds": upds.rows,
        "trees": trees.rows, "sellers": sellers, "items": out, "missed": missed, "none": none}
raw = json.dumps(data, separators=(",", ":")).encode()
path = os.path.join(ROOT, "Research", "_live", "live-offers.json.gz")
with open(path, "wb") as f:
    f.write(gzip.compress(raw, 9, mtime=0))
print(f"{sum(len(v['o']) for v in out.values())} offers of {len(out)} items, {len(sellers)} sellers, {len(trees.rows)} builds, "
      f"{len(raw) / 1e6:.1f} MB, {os.path.getsize(path) / 1e6:.2f} MB packed")
print("more up than captured:", short)
print("up but not captured:", {LOCALE.get(t + " ShortName", t): n for t, n in missed.items()})
print("none up:", len(none))
