"""Blends the old price index with the live PvE flea captures, item by item, so no single odd listing can set a price.
    python -I Research/tools/blend_index.py <export folder> <rescrape _merged.json>

The old index (Research/price-index-2026-11.json) is the base, and stays unless live clearly says otherwise. Each
capture day gives a cheap end: the median of the cheapest quarter of the item's good offers (90% condition or better,
single offers), or of the cheaper half when it has under 4. Days: 12 Dec (both runs, each offer once) and 13 Dec (the
rescrape).

An item moves to live only when all of these hold:
    enough offers: 8+ each day and 25+ in all (weapon parts 40+), or 60+ on the one day it was listed (loose rounds
        25+, never weapon parts)
    the days agree: within 1.4x of each other (if not, it stays)
    a clear difference: live is under 0.8x or over 1.25x the old price
Then its price is live: the geometric mean of the two days' cheap ends. Past double or half the old price it takes the
lower day, and only with 60+ offers (rounds 25+) and days within 1.3x; otherwise it stops at double or half.

A rise also needs the PvP flea (tarkov.dev, Research/pvp-flea-2026-12-13.json) to back it: PvE runs 2-3x over PvP on
rare items. With no PvP price (or under 5 offers), or PvP at or under the old price, the item keeps its old price;
otherwise it rises no further than the PvP 24h average. A fall the same way: PvP at or over 0.8x the old price
(or no PvP) keeps the old price, otherwise it falls no further than PvP. Plate carriers are left out of the fall
rule (live lists them bare; their price here is the bare carrier). Loose rounds are exempt: ammo should cost more on the flea than
at a high-level trader.

Offers that vanished between two captures are not used: a pulled listing looks the same as a sale, and pricey
listings get pulled most.

Weapon parts never rise past 3x the best trader's buy price (or their old price, if that is higher). Nothing goes
under the best trader's buy price. An ammo pack is its rounds. Guns keep the old price (live gun offers are builds).
Barter inputs on the flea cost at least what a trader pays for the reward, and half its flea price (guns: trader price).
Prices set by hand after a review (Research/tools/blend-overrides.json) win over every rule. Items a trader sells keep
their live price here; the mod holds them near the trader's price at runtime (Prices/TraderFlip.cs).

Writes Prices/price-index.json and Research/price-index-blend.tsv (every item, with the evidence).
"""
import collections
import math
import csv
import gzip
import json
import os
import statistics
import sys
import time

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
EXPORT = sys.argv[1]
RESCRAPE = sys.argv[2]
with open(os.path.join(ROOT, "Research", "pvp-flea-2026-12-13.json"), encoding="utf-8") as f:
    PVP = json.load(f)["items"]
RUN1, RUN2 = "2026-12-12T19-09-44Z", "2026-12-12T20-56-44Z"


def meta(name):
    with open(os.path.join(EXPORT, "meta", "1.3.5.1.48982", name), encoding="utf-8") as f:
        data = json.load(f)
    return data.get("data", data)


ITEMS, HANDBOOK, LOCALE = meta("items.json"), meta("handbook.json"), meta("locale_en.json")
CATEGORY = {c["Id"]: c.get("ParentId") for c in HANDBOOK["Categories"]}
PLACE = {i["Id"]: i["ParentId"] for i in HANDBOOK["Items"]}
WEAPON_PARTS = "5b5f71a686f77447ed5636ab"
AMMO_BOX = "543be5cb4bdc2deb348b4568"
AMMO = "5485a8684bdc2da71d8b4567"


def chain(tpl):
    c = PLACE.get(tpl)
    while c:
        yield c
        c = CATEGORY.get(c)


def top(tpl):
    last = None
    for last in chain(tpl):
        pass
    return last


def name(tpl):
    return LOCALE.get(f"{tpl} Name", tpl)


with open(os.path.join(ROOT, "Research", "price-index-2026-11.json"), encoding="utf-8") as f:
    index = json.load(f)
OLD = dict(index["Prices"])
with open(os.path.join(ROOT, "Prices", "price-index.json"), encoding="utf-8") as f:
    SHIPPED = json.load(f)["Prices"]
with open(os.path.join(ROOT, "Research", "price-index.tsv"), encoding="utf-8") as f:
    SELL = {r["id"]: float(r["best trader sell"] or 0) for r in csv.DictReader(f, delimiter="\t")}


def offers(run):
    with gzip.open(os.path.join(EXPORT, "pve", run, "offers.jsonl.gz"), "rt", encoding="utf-8") as f:
        for line in f:
            yield json.loads(line)


def condition(item):
    p = ITEMS[item["_tpl"]]["_props"]
    upd = item.get("upd") or {}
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


def good(offer):
    if offer.get("isTrader") or (offer.get("user") or {}).get("memberType") == 4 or offer.get("sellInOnePiece") and offer.get("quantity", 1) > 1:
        return False
    return all(condition(item) >= 0.9 for item in offer["items"] if item["_tpl"] in ITEMS
               and (item is offer["items"][0] or "Repairable" in (item.get("upd") or {})))


days = [collections.defaultdict(dict), collections.defaultdict(dict)]
for run in (RUN1, RUN2):
    for o in offers(run):
        if o["items"][0]["_tpl"] in ITEMS and good(o):
            days[0][o["items"][0]["_tpl"]][o["_id"]] = o["requirementsCost"]
with open(RESCRAPE, encoding="utf-8") as f:
    for o in json.load(f)["offers"]:
        if o["items"][0]["_tpl"] in ITEMS and good(o):
            days[1][o["items"][0]["_tpl"]][o["_id"]] = o["requirementsCost"]


def cheap_end(ps):
    ps = sorted(ps)
    if len(ps) < 3:
        return None
    return statistics.median(ps[:len(ps) // 4] if len(ps) >= 4 else ps[:2])


def day_prices(tpl):
    return [list(day.get(tpl, {}).values()) for day in days]


def plated(tpl):
    return any("plate" in (s.get("_name") or "").lower() for s in ITEMS[tpl]["_props"].get("Slots", []))


def blend(tpl, old):
    per_day = day_prices(tpl)
    counts = [len(ps) for ps in per_day]
    n = sum(counts)
    ends = [cheap_end(ps) for ps in per_day]
    have = [c for c in ends if c]
    if not have:
        return old, "old (" + ("no offers" if not n else "few offers") + ")", n, have
    part = WEAPON_PARTS in chain(tpl)
    # Loose rounds: listed by the thousand, so one day with plenty of offers is enough.
    ammo = ITEMS[tpl]["_parent"] == AMMO
    if len(have) == 2:
        if min(counts) < 8 or n < (40 if part else 25):
            return old, "old (few offers)", n, have
        spread = max(have) / min(have)
        if spread > 1.4:
            return old, "old (days disagree)", n, have
        live, how = statistics.geometric_mean(have), "live"
    else:
        if part or n < (25 if ammo else 60):
            return old, "old (few offers)", n, have
        live, how, spread = have[0], "live, one day", 1.0
    if 0.8 * old <= live <= 1.25 * old:
        return old, "old (live agrees)", n, have
    price = live
    if not (0.5 * old <= live <= 2 * old):
        # More than double or half: the lower day, and only with overwhelming evidence; otherwise it stops at
        # double or half.
        price = min(have)
        if not (n >= (25 if ammo else 60) and spread <= 1.3):
            price = min(max(price, old / 2), old * 2)
            how += ", held to " + ("2x" if price < live else "half")
        else:
            how += ", lower day"
    if price > old and not ammo:
        # PvE runs well above PvP on rare items (fewer sellers, more money). A rise needs the PvP flea to back it.
        ref = PVP.get(tpl)
        if not ref or ref[2] < 5 or ref[0] <= old:
            return old, "old (PvP doesn't back the rise)", n, have
        if ref[0] < price:
            price, how = ref[0], how + ", PvP backs only this much"
    if price < old and not ammo and not plated(tpl):
        # A fall needs the PvP flea too: PvE was simply cheaper on those days for many scopes, stims and suppressors.
        # Plate carriers are left out: live lists them bare, and their price here is the bare carrier.
        ref = PVP.get(tpl)
        if not ref or ref[2] < 5 or ref[0] >= old * 0.8:
            return old, "old (PvP doesn't back the fall)", n, have
        if ref[0] > price:
            price, how = ref[0], how + ", PvP backs only this much"
    if part and SELL.get(tpl, 0) > 0 and price > max(old, 3 * SELL[tpl]):
        price, how = max(old, 3 * SELL[tpl]), how + ", parts ceiling"
    return price, how, n, have


rows, out = [], {}
for tpl, old in OLD.items():
    if tpl not in ITEMS:
        out[tpl] = old
        continue
    props = ITEMS[tpl]["_props"]
    on_flea = props.get("CanSellOnRagfair", True) or any(tpl in day for day in days)
    if "weapFireType" in props or not on_flea or old <= 0:
        price, how, n, ends = old, "old (gun)" if "weapFireType" in props else "old (not on flea)", 0, []
    else:
        price, how, n, ends = blend(tpl, old)
    price = max(price, SELL.get(tpl, 0))
    out[tpl] = price
    d12, d13 = (cheap_end(ps) for ps in day_prices(tpl))
    n12, n13 = (len(ps) for ps in day_prices(tpl))
    rows.append([tpl, name(tpl), LOCALE.get(f"{top(tpl)} Name", ""), old, price, SHIPPED.get(tpl), how, n12, n13, d12, d13,
                 SELL.get(tpl) or None, (PVP.get(tpl) or [None])[0]])

# New items: on the flea but not in the old index (the server would fall back to the handbook: RDA-78 vaccine at 700k
# against 2.9M on the PvP flea). They take the PvP 24h average, with 5+ PvP offers.
for tpl, item in ITEMS.items():
    if tpl in out or item.get("_type") != "Item" or not item["_props"].get("CanSellOnRagfair"):
        continue
    ref = PVP.get(tpl)
    if not ref or ref[2] < 5:
        continue
    out[tpl] = float(ref[0])
    d12, d13 = (cheap_end(ps) for ps in day_prices(tpl))
    n12, n13 = (len(ps) for ps in day_prices(tpl))
    rows.append([tpl, name(tpl), LOCALE.get(f"{top(tpl)} Name", ""), None, out[tpl], SHIPPED.get(tpl), "new item: PvP 24h avg",
                 n12, n13, d12, d13, SELL.get(tpl) or None, ref[0]])

# Barters: inputs bought on the flea must cost at least what the reward is worth, or a player buys them, barters and
# sells the reward for a sure profit. Both live fleas price barter inputs at about 0.75x the reward (25 Silver Badges
# against the Dorm 314 key: PvE 4.1M v 5.6M, PvP 1.95M v 2.57M), so inputs are raised to 0.75x the reward's flea
# price, and to at least what a trader pays for the reward. Guns count only the trader price (their flea value is a
# sum of parts). Barters with a dogtag or a flea-banned input are left alone: their inputs come from raids.
def _spt_db():
    # The SPT install named in the repo's gitignored spt-path.txt, else the current folder
    p = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "spt-path.txt")
    root = open(p, encoding="utf-8").read().strip() if os.path.exists(p) else "."
    return os.path.join(root, "SPT_Runtime", "SPT_Data", "database")


DB = os.environ.get("SPT_DB") or _spt_db()
MONEY = {"5449016a4bdc2d6f028b456f": 1}
for cur in ("5696686a4bdc2da3298b456a", "569668774bdc2da2298b4568"):
    MONEY[cur] = next((i["Price"] for i in HANDBOOK["Items"] if i["Id"] == cur), 0)
barters = []
for tid in sorted(os.listdir(os.path.join(DB, "traders"))):
    path = os.path.join(DB, "traders", tid, "assort.json")
    if not os.path.exists(path):
        continue
    with open(path, encoding="utf-8") as f:
        assort = json.load(f)
    kids = collections.defaultdict(list)
    for it in assort.get("items", []):
        kids[it.get("parentId")].append(it)
    for it in kids["hideout"]:
        tree, todo = [], [it]
        while todo:
            x = todo.pop()
            tree.append(x["_tpl"])
            todo.extend(kids.get(x["_id"], []))
        for scheme in assort.get("barter_scheme", {}).get(it["_id"], []):
            ins = [(p["_tpl"], p["count"]) for p in scheme if p["_tpl"] not in MONEY]
            if not ins or any(p.get("level") or p.get("side") for p in scheme):
                continue
            if any(not ITEMS.get(t, {}).get("_props", {}).get("CanSellOnRagfair") for t, _ in ins):
                continue
            for t, _ in ins:
                # A flea item missing from the index (thin PvP, e.g. Blood sample): starts at the handbook price.
                if t not in out:
                    out[t] = float(next((i["Price"] for i in HANDBOOK["Items"] if i["Id"] == t), 0))
                    ref = PVP.get(t)
                    rows.append([t, name(t), LOCALE.get(f"{top(t)} Name", ""), None, out[t], SHIPPED.get(t),
                                 "new item: handbook", 0, 0, None, None, SELL.get(t) or None, ref[0] if ref else None])
            money = sum(MONEY[p["_tpl"]] * p["count"] for p in scheme if p["_tpl"] in MONEY)
            barters.append((tree, ins, money))
floored = {}
for _ in range(5):
    for tree, ins, money in barters:
        props = ITEMS.get(tree[0], {}).get("_props", {})
        flea = sum(out.get(t, 0) for t in tree)
        target = sum(SELL.get(t, 0) for t in tree)
        if "weapFireType" not in props and props.get("CanSellOnRagfair"):
            target = max(target, 0.5 * flea)
        cost = money + sum(out[t] * c for t, c in ins)
        if cost >= target * 0.999:
            continue
        f = (target - money) / (cost - money)
        for t, _ in ins:
            out[t] *= f
            floored[t] = name(tree[0])
for row in rows:
    if row[0] in floored:
        row[6] += f", barter floor ({floored[row[0]]})"
print("barter floor raised", len(floored), "items")

# An ammo pack is its rounds.
for row in rows:
    tpl = row[0]
    if ITEMS[tpl]["_parent"] == AMMO_BOX:
        slot = (ITEMS[tpl]["_props"].get("StackSlots") or [{}])[0]
        rounds = slot.get("_max_count", 0)
        filters = slot.get("_props", {}).get("filters", [{}])[0].get("Filter", [])
        if rounds and filters and filters[0] in out:
            out[tpl] = row[4] = max(row[4], rounds * out[filters[0]])
            row[6] = f"its {rounds} rounds"

sig = lambda p: float(f"{p:.3g}") if p else p
for tpl in out:
    # Rounding never takes an item under what a trader pays for it.
    out[tpl] = max(sig(out[tpl]), float(math.ceil(SELL.get(tpl, 0))))
# Prices set by hand after a review win over every rule, never under what a trader pays.
with open(os.path.join(ROOT, "Research", "tools", "blend-overrides.json"), encoding="utf-8") as f:
    HAND = {tpl: price for tpl, price in json.load(f).items() if not tpl.startswith("_") and tpl in out}
for tpl, price in HAND.items():
    out[tpl] = max(float(price), float(math.ceil(SELL.get(tpl, 0))))
for row in rows:
    row[4] = out[row[0]]
    if row[0] in HAND:
        row[6] = "set by hand (review)"

index["Prices"] = out
index["Fetched"] = int(time.time())
with open(os.path.join(ROOT, "Prices", "price-index.json"), "w", encoding="utf-8") as f:
    json.dump(index, f, separators=(",", ":"))
with open(os.path.join(ROOT, "Research", "price-index-blend.tsv"), "w", encoding="utf-8", newline="") as f:
    w = csv.writer(f, delimiter="\t")
    w.writerow(["id", "item", "category", "old", "blended", "previous index", "how", "offers 12 Dec", "offers 13 Dec", "live 12 Dec",
                "live 13 Dec", "best trader buys at", "PvP 24h avg"])
    for row in sorted(rows, key=lambda r: r[1]):
        w.writerow([round(x) if isinstance(x, float) else x for x in row])

hows = collections.Counter(r[6].split(" (")[0].split(",")[0] for r in rows)
print(dict(hows), "items", len(rows))
