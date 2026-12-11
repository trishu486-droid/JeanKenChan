"""アーツの能力一覧のページ（arts_stats.html）を作る。

    python3 DevTools/ArtsStats/build.py

- 技名・色・効果は DevTools/ArtsBook/arts.json
- 威力・メモリ・休み・ゲージは DevTools/ArtsStats/stats.json（試案）
- weapons.json にある9個（arts.json の "old" の名前）は、weapons.json の値を使う（今のゲームの値）
- 日本語名の案は DevTools/ArtsStats/names_ja.json（2つずつ）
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
        "effect": effect_text(a), "ja": NAMES_JA[a["id"]], "img": thumb(a["id"]), "now": now, **s,
    })

assert len(rows) == 45
data = json.dumps(rows, ensure_ascii=False).replace("<", "\\u003c")
html = (HERE / "template.html").read_text().replace("/*DATA*/[]", data)
(HERE / "arts_stats.html").write_text(html)
print("wrote DevTools/ArtsStats/arts_stats.html", len(html) // 1024, "KB")
