"""Every trader barter against the price index: can a player buy the inputs on the flea, barter, and sell the reward
for a sure profit?
    python -I Research/tools/barter_check.py <SPT_Data/database> [out.tsv]

Inputs are costed at the cheapest condition the generated flea sells them in (barters don't check durability or
uses): keys at one use left, armour at its worn floor, meds/fuel/repair kits nearly empty. Columns:
    cost       inputs at that cheapest price (normal price if the item is flea-banned: raid loot only)
    trader     best trader buy price of the reward
    flea       reward's normal price (index)
    toTrader   trader - cost   (sure money, no flea involved)
    toFlea     flea - cost
"""
import csv, json, os, sys
DB = sys.argv[1]
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
J = lambda *p: json.load(open(os.path.join(DB, *p), encoding="utf-8"))
ITEMS, LOC = J("templates", "items.json"), J("locales", "global", "en.json")
HB = {i["Id"]: i["Price"] for i in J("templates", "handbook.json")["Items"]}
IDX = json.load(open(os.path.join(ROOT, "Prices", "price-index.json")))["Prices"]
SELL = {r["id"]: float(r["best trader buys at"] or 0) for r in
        csv.DictReader(open(os.path.join(ROOT, "Research", "price-index-blend.tsv"), encoding="utf-8"), delimiter="\t")}
MONEY = {"5449016a4bdc2d6f028b456f": 1, "5696686a4bdc2da3298b456a": HB.get("5696686a4bdc2da3298b456a", 140),
         "569668774bdc2da2298b4568": HB.get("569668774bdc2da2298b4568", 155)}
name = lambda t: LOC.get(t + " Name", t)


def parents(t):
    while t in ITEMS:
        yield t
        t = ITEMS[t].get("_parent")


KEY, KEYCARD, MEDKIT, FUEL, REPAIR, ARMOR_PLATE = ("5c99f98d86f7745c314214b3", "5c164d2286f774194c5e69fa",
    "5448f39d4bdc2d0a728b4568", "5d650c3e815116009f6201d2", "616eb7aea207f41933308f46", "644120aa86ffbe10ee032b6f")
MARKED = {t for t in ITEMS if "marked" in name(t).lower() and KEY in parents(t)}
ARMORISH = {"5448e54d4bdc2dcc718b4568", "5a341c4086f77401f2541505", "5448e5284bdc2dcb718b4567", ARMOR_PLATE,
            "57bef4c42459772e8d35a53b", "65649eb40bf0ed77b8044453"}


def price(t):
    return IDX.get(t) or HB.get(t) or 0


def cheapest(t):
    """Price of the cheapest condition our flea lists t in, and why."""
    p = price(t); ps = set(parents(t)); props = ITEMS.get(t, {}).get("_props", {})
    if t in MONEY:
        return MONEY[t], ""
    if not props.get("CanSellOnRagfair", True):
        return p, "flea-banned"
    if t in MARKED and props.get("MaximumNumberOfUsage", 1) > 1:
        return p * 0.40, "1 use left"
    if KEYCARD in ps and props.get("MaximumNumberOfUsage", 1) > 1:
        return p * 0.20, "1 use left"
    if KEY in ps and props.get("MaximumNumberOfUsage", 1) > 1:
        return p * 0.25, "1 use left"
    if MEDKIT in ps and props.get("MaxHpResource", 0) > 1:
        return p / props["MaxHpResource"], "nearly empty"
    if FUEL in ps:
        return p * 0.8 * 0.33, "empty"
    if REPAIR in ps:
        return p * 0.05, "nearly empty"
    if ps & ARMORISH and (int(props.get("armorClass") or 0) > 0 or any("plate" in s.get("_name", "").lower() or "soft_armor" in s.get("_name", "").lower() for s in props.get("Slots", []))):
        c = int(props.get("armorClass") or 0)
        return p * (0.65 if c >= 6 else 0.55 if c == 5 else 0.40), "worn"
    if "5422acb9af1c889c16000029" in ps:
        return p * 0.6, "worn"
    return p, ""


rows = []
for tid in os.listdir(os.path.join(DB, "traders")):
    try:
        a, base = J("traders", tid, "assort.json"), J("traders", tid, "base.json")
    except FileNotFoundError:
        continue
    tname = base.get("nickname", tid)
    lls = [l.get("minLevel", 1) for l in base.get("loyaltyLevels", [])]
    kids = {}
    for it in a.get("items", []):
        kids.setdefault(it.get("parentId"), []).append(it)
    byid = {it["_id"]: it for it in a.get("items", [])}
    for aid, schemes in a.get("barter_scheme", {}).items():
        it = byid.get(aid)
        if not it or it.get("parentId") != "hideout":
            continue
        for scheme in schemes:
            if all(p["_tpl"] in MONEY for p in scheme):
                continue
            cost, notes, needs = 0, [], []
            for p in scheme:
                if p.get("level") or p.get("side"):
                    notes.append("dogtag")
                c, why = cheapest(p["_tpl"])
                cost += c * p["count"]
                needs.append(f"{p['count']:g}x {name(p['_tpl'])}" + (f" ({why})" if why else ""))
            tree, stack = [it], []
            while stack or tree:
                x = tree.pop() if tree else None
                if x is None:
                    break
                stack.append(x)
                tree.extend(kids.get(x["_id"], []))
            flea = sum(price(x["_tpl"]) for x in stack)
            trader = sum(SELL.get(x["_tpl"], 0) for x in stack)
            ll = a.get("loyal_level_items", {}).get(aid, 1)
            lvl = lls[ll - 1] if 0 < ll <= len(lls) else 1
            lim = (it.get("upd") or {}).get("BuyRestrictionMax")
            rows.append([tname, ll, lvl, name(it["_tpl"]), it["_tpl"], "; ".join(needs), round(cost), round(trader),
                         round(flea), round(trader - cost), round(flea - cost), round(flea / cost, 2) if cost else "",
                         lim or "", " ".join(sorted(set(notes)))])
rows.sort(key=lambda r: -(r[10]))
out = sys.argv[2] if len(sys.argv) > 2 else os.path.join(ROOT, "Research", "barter-check.tsv")
with open(out, "w", encoding="utf-8", newline="") as f:
    w = csv.writer(f, delimiter="\t")
    w.writerow(["by", "LL", "level", "reward", "id", "inputs (cheapest condition)", "cost", "traderPays", "flea",
                "toTrader", "toFlea", "flea/cost", "limit", "notes"])
    w.writerows(rows)
print(len(rows), "barters ->", out)
