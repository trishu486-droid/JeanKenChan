"""アーツの能力一覧のページ（arts_stats.html）を作る。

    python3 DevTools/ArtsStats/build.py

- 技名・色・効果は DevTools/ArtsBook/arts.json
- 威力・メモリ・休み・ゲージは DevTools/ArtsStats/stats.json（試案）
- weapons.json にある9個（arts.json の "old" の名前）は、weapons.json の値を使う（今のゲームの値）
- 日本語名の案は DevTools/ArtsStats/names_ja.json（2つずつ）
- 入手方法の案は DevTools/ArtsStats/obtain.json（レベルアップかイベントか。手ごとに8個と7個）
- 絵は Assets/Art/UI/Arts/art_<id>.png を小さくして埋めこむ
"""
import base64
import io
import json
import re
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
HERE = Path(__file__).resolve().parent
ARTS = json.loads((ROOT / "DevTools/ArtsBook/arts.json").read_text())
STATS = json.loads((HERE / "stats.json").read_text())
NAMES_JA = json.loads((HERE / "names_ja.json").read_text())
WEAPONS = {w["name"]: w for w in json.loads((ROOT / "Assets/StreamingAssets/Data/weapons.json").read_text())}
OBTAIN_PLAN = json.loads((HERE / "obtain.json").read_text())
OBTAIN = {"initial": "最初から", "levelUp": "Lv{level}で覚える"}


def thumb(art_id):
    p = ROOT / "Assets/Art/UI/Arts" / ("art_" + art_id + ".png")
    if not p.exists():
        return ""
    im = Image.open(p).convert("RGBA").resize((168, 168), Image.LANCZOS)
    buf = io.BytesIO()
    im.save(buf, "WEBP", quality=72)
    return "data:image/webp;base64," + base64.b64encode(buf.getvalue()).decode()


def effect_text(a):
    e = re.sub(r"（新しい効果）", "", a["effect"]).strip()
    if e.startswith("なし"):
        return ""
    return e


rows = []
for a in ARTS:
    s = dict(STATS[a["id"]])
    w = WEAPONS.get(a["old"]) if a.get("old") else None
    now = None
    if w:
        s = {"power": w["power"], "cost": w["cost"]}
        if w["slot"] == "sub":
            s["cooldown"] = w.get("cooldown", 0)
        if w["slot"] == "special":
            s["gauge"] = w.get("gaugeCost", 100)
        ob = w.get("obtain", {})
        now = {"name": w["name"], "obtain": OBTAIN.get(ob.get("type"), "").format(level=ob.get("level", ""))}
    rows.append({
        "id": a["id"], "hand": a["hand"], "slot": a["slot"], "attr": a["attr"], "name": a["name"],
        "effect": effect_text(a), "ja": NAMES_JA[a["id"]], "img": thumb(a["id"]), "now": now, "ob": OBTAIN_PLAN[a["id"]], **s,
    })

assert len(rows) == 45
for h in ("gu", "choki", "pa"):
    mine = [r for r in rows if r["hand"] == h]
    lv = sorted(r["ob"].get("level", 1) for r in mine if r["ob"]["type"] != "event")
    assert lv == [1, 2, 3, 5, 6, 7, 9, 12], (h, lv)
    assert sum(r["ob"]["type"] == "event" for r in mine) == 7, h
for r in rows:
    if r["now"] and r["ob"]["type"] != "event":
        want = "最初から" if r["ob"]["type"] == "initial" else "Lv%dで覚える" % r["ob"]["level"]
        assert r["now"]["obtain"] == want, (r["id"], r["now"]["obtain"], want)
data = json.dumps(rows, ensure_ascii=False).replace("<", "\\u003c")

# ---- チャーム一覧（暫定）----
ROOT = HERE.parents[1]
ABIL = json.loads((ROOT / "Assets/StreamingAssets/Data/abilities.json").read_text())
CPLAN = json.loads((HERE / "charms_plan.json").read_text())
TITLES = json.loads((ROOT / "DevTools/EventBook/titles.json").read_text())


def charm_obtain(a):
    if a["id"] in CPLAN["obtain"]:
        return CPLAN["obtain"][a["id"]]
    ob = a.get("obtain") or {}
    if ob.get("type") == "initial":
        return "最初から"
    ev = ob.get("eventId")
    return TITLES.get(ev, ev) if ev else "イベント（どこかはまだ決めていない）"


charms = []
for a in ABIL:
    charms.append({"id": a["id"], "name": a["name"], "cost": a.get("cost"), "desc": a["description"],
                   "ob": charm_obtain(a), "g": CPLAN["heroine"].get(a["id"], ""), "now": True})
for a in CPLAN["new"]:
    charms.append({"id": a["id"], "name": a["name"], "cost": a["cost"], "desc": a["description"],
                   "ob": charm_obtain(a), "g": a["heroine"], "now": False})
ids = {c["id"] for c in charms}
assert len(ids) == len(charms), "charms_plan.json の new に、もう abilities.json にあるチャームが入っている"
for f, t in CPLAN["evolve"]:
    assert f in ids and t in ids, (f, t)
cdata = json.dumps({"list": charms, "evolve": CPLAN["evolve"]}, ensure_ascii=False).replace("<", "\\u003c")
html = (HERE / "template.html").read_text().replace("/*DATA*/[]", data).replace("/*CHARMS*/{}", cdata)
(HERE / "arts_stats.html").write_text(html)
print("wrote DevTools/ArtsStats/arts_stats.html", len(html) // 1024, "KB")
