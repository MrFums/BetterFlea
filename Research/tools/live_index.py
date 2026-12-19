"""Moves the price index onto the live captures (the normal price: what selling, buyers and the Lookup tab go by).
    python -I Research/tools/live_index.py <export folder>

For an item with live offers, the price is what its offers sell at:

    live  = sum(chance * price) / sum(chance)

over its single (not pack) offers in good condition (90% or better), where chance is how often an offer that cheap among
the item's offers is gone within an hour (GONE, measured between two captures). Dear and joke offers hardly sell, so they
hardly count. Few offers say less, so the old index is mixed in:

    price = live^w * (old * r)^(1 - w),   w = n / (n + 4)

n = offers counted, r = how far live sits from the old index for that kind of item (median, 0.5 to 3). An item with no
offers is old * r. Items that can't go on the flea keep the old price. Never under the best a trader pays for it.
A gun: its factory build's live price less the build's parts at their index prices, and at least 15% of the build.
When the parts alone cost more than the whole gun sells for, FactoryParts has the share of their price they count at.

Reads Research/price-index-2026-11.json (the old index) and writes Prices/price-index.json and
Research/price-index-live.tsv.
"""
import collections
import csv
import gzip
import json
import os
import statistics
import sys
import time

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
EXPORT = sys.argv[1]
GONE = [0.65, 0.40, 0.29, 0.17, 0.08, 0.06, 0.03, 0.01, 0.01, 0.01]
RATE = None


def meta(name):
    with open(os.path.join(EXPORT, "meta", "1.3.5.1.48982", name), encoding="utf-8") as f:
        data = json.load(f)
    return data.get("data", data)


ITEMS, HANDBOOK, LOCALE, GLOBALS = meta("items.json"), meta("handbook.json"), meta("locale_en.json"), meta("globals.json")
PRESETS = (GLOBALS.get("ItemPresets") or GLOBALS["config"]["ItemPresets"])
BOOK = {i["Id"]: i["Price"] for i in HANDBOOK["Items"]}
PLACE = {i["Id"]: i["ParentId"] for i in HANDBOOK["Items"]}
RATE = [1, BOOK["5696686a4bdc2da3298b456a"], BOOK["569668774bdc2da2298b4568"]]
with gzip.open(os.path.join(ROOT, "Research", "_live", "live-offers.json.gz"), "rt", encoding="utf-8") as f:
    LIVE = json.load(f)
with open(os.path.join(ROOT, "Research", "price-index-2026-11.json"), encoding="utf-8") as f:
    index = json.load(f)
with open(os.path.join(ROOT, "Research", "price-index.tsv"), encoding="utf-8") as f:
    SELL = {r["id"]: float(r["best trader sell"] or 0) for r in csv.DictReader(f, delimiter="\t")}
OLD = dict(index["Prices"])


def is_gun(tpl):
    return "weapFireType" in ITEMS[tpl]["_props"]


def condition(tpl, upd):
    p = ITEMS[tpl]["_props"]
    share = lambda left, full: left / full if full else 1
    if "Repairable" in upd:
        return share(upd["Repairable"]["Durability"], p.get("MaxDurability"))
    if "Key" in upd and p.get("MaximumNumberOfUsage"):
        return 1 - upd["Key"].get("NumberOfUsages", 0) / p["MaximumNumberOfUsage"]
    if "MedKit" in upd:
        return share(upd["MedKit"]["HpResource"], p.get("MaxHpResource"))
    if "FoodDrink" in upd:
        return share(upd["FoodDrink"]["HpPercent"], p.get("MaxResource"))
    if "Resource" in upd:
        return share(upd["Resource"].get("Value", 0), p.get("MaxResource"))
    if "RepairKit" in upd:
        return share(upd["RepairKit"]["Resource"], p.get("MaxRepairResource"))
    return 1


def worn_inserts(tree):
    for part in LIVE["trees"][tree] if tree >= 0 else []:
        upd = LIVE["upds"][part[3]] if part[3] >= 0 else {}
        if "Repairable" in upd and condition(LIVE["tpls"][part[0]], upd) < 0.9:
            return True
    return False


def cost(row):
    return sum(count * RATE[currency] for count, currency in [(row[0], row[1])] + (row[10] if len(row) > 10 else []))


def sale_price(prices):
    prices = sorted(prices)
    chance = [GONE[min(9, i * 10 // len(prices))] for i in range(len(prices))]
    return sum(c * p for c, p in zip(chance, prices)) / sum(chance)


def good(tpl):
    rows = []
    for row in LIVE["items"].get(tpl, {}).get("o", []):
        upd = LIVE["upds"][row[8]] if row[8] >= 0 else {}
        if not row[3] and condition(tpl, upd) >= 0.9 and not worn_inserts(row[9]):
            rows.append(row)
    return rows


live, counted = {}, {}
for tpl in OLD:
    if tpl in ITEMS and not is_gun(tpl):
        prices = [cost(row) for row in good(tpl)]
        if prices:
            live[tpl], counted[tpl] = sale_price(prices), len(prices)

by_kind, by_all = collections.defaultdict(list), []
for tpl, price in live.items():
    if counted[tpl] >= 8 and OLD[tpl] > 0:
        by_kind[PLACE.get(tpl)].append(price / OLD[tpl])
        by_all.append(price / OLD[tpl])
everything = statistics.median(by_all)


def ratio(tpl):
    seen = by_kind.get(PLACE.get(tpl), [])
    return min(3, max(0.5, statistics.median(seen) if len(seen) >= 5 else everything))


def rounded(price):
    return float(f"{price:.3g}")


prices, rows = {}, []
for tpl, old in OLD.items():
    if tpl not in ITEMS or is_gun(tpl):
        continue
    if tpl in live:
        w = counted[tpl] / (counted[tpl] + 4)
        price, how = live[tpl] ** w * (max(1, old) * ratio(tpl)) ** (1 - w), "live"
    elif ITEMS[tpl]["_props"].get("CanSellOnRagfair"):
        price, how = old * ratio(tpl), "no offers"
    else:
        price, how = old, "not sellable"
    prices[tpl] = rounded(max(price, SELL.get(tpl, 0)))
    rows.append((tpl, old, prices[tpl], counted.get(tpl, 0), how))

# New items the old index didn't have.
for tpl in LIVE["items"]:
    if tpl not in OLD and not is_gun(tpl) and (found := good(tpl)):
        prices[tpl] = rounded(sale_price([cost(row) for row in found]))
        rows.append((tpl, 0, prices[tpl], len(found), "new"))

factory = {}
for preset in PRESETS.values():
    if preset.get("_encyclopedia"):
        root = preset["_parent"]
        factory[preset["_encyclopedia"]] = sorted(i["_tpl"] for i in preset["_items"] if i["_id"] != root
                                                  and i.get("slotId") not in ("cartridges", "patron_in_weapon"))
GUNS = sorted({t for t in list(OLD) + list(LIVE["items"]) if t in ITEMS and is_gun(t)})
gun_ratio = []
gun_live = {}
for tpl in GUNS:
    parts = factory.get(tpl)
    found = []
    for row in good(tpl):
        tree = LIVE["trees"][row[9]] if row[9] >= 0 else []
        fitted = sorted(LIVE["tpls"][p[0]] for p in tree if LIVE["slots"][p[2]] != "cartridges" and "patron" not in LIVE["slots"][p[2]])
        if parts is not None and fitted == parts:
            found.append(cost(row))
    if found:
        gun_live[tpl] = (sale_price(found), len(found))
        old_build = OLD.get(tpl, 0) + sum(OLD.get(p, 0) for p in parts)
        if len(found) >= 5 and tpl in OLD and old_build:
            gun_ratio.append(gun_live[tpl][0] / old_build)
guns = statistics.median(gun_ratio)
shares = {}
for tpl in GUNS:
    parts = factory.get(tpl, [])
    old_build = OLD.get(tpl, 0) + sum(OLD.get(p, 0) for p in parts)
    build, n = gun_live.get(tpl, (old_build * guns, 0))
    if n and tpl in OLD:
        w = n / (n + 4)
        build = build ** w * (old_build * guns) ** (1 - w)
    if not build:
        continue
    price = max(build - sum(prices.get(p, 0) for p in parts), build * 0.15, SELL.get(tpl, 0))
    loose = sum(prices.get(p, 0) for p in parts)
    if loose and price + loose > build * 1.02:
        shares[tpl] = round(max(0, build - price) / loose, 3)
    prices[tpl] = rounded(price)
    rows.append((tpl, OLD.get(tpl, 0), prices[tpl], n, f"gun, factory build {build:,.0f}"))

# Anything only the old index knows (another mod's backports).
for tpl, old in OLD.items():
    prices.setdefault(tpl, old)

index["Prices"] = {tpl: int(p) if p == int(p) else p for tpl, p in sorted(prices.items())}
index["FactoryParts"] = shares
index["Fetched"] = int(time.time())
with open(os.path.join(ROOT, "Prices", "price-index.json"), "w", encoding="utf-8", newline="\n") as f:
    json.dump(index, f, separators=(",", ":"))
with open(os.path.join(ROOT, "Research", "price-index-live.tsv"), "w", encoding="utf-8", newline="\n") as f:
    f.write("id\titem\told\tnew\toffers counted\thow\n")
    for tpl, old, new, n, how in sorted(rows, key=lambda r: LOCALE.get(r[0] + " Name", r[0])):
        f.write(f"{tpl}\t{LOCALE.get(tpl + ' Name', tpl).strip()}\t{old:g}\t{new:g}\t{n}\t{how}\n")
moved = sorted(new / old for _, old, new, n, how in rows if old and how == "live")
print(f"{len(prices)} prices, {len(live)} from live offers, {len(gun_live)} guns; live/old median {statistics.median(moved):.2f}, "
      f"10% {moved[len(moved) // 10]:.2f}, 90% {moved[len(moved) * 9 // 10]:.2f}; guns x{guns:.2f}")
print("new:", [LOCALE.get(r[0] + " ShortName") for r in rows if r[4] == "new"])
