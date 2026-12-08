"""docs のサブイベント案・アーツ案から、選ぶためのページ（picker.html）を作る。

    python3 DevTools/Planning/build_picker.py

元は docs/date-events.md・docs/side-events.md・docs/arts-plan.md。案を直したら、これを動かしてページを作り直す。
"""
import json
import pathlib
import re

ROOT = pathlib.Path(__file__).resolve().parents[2]
DOCS = ROOT / "docs"
HERE = pathlib.Path(__file__).resolve().parent

CHARS = {
    "めあ": ("mea", "#E85A9B"), "るい": ("rui", "#4FA8DB"), "りぼん": ("ribbon", "#12A9C4"),
    "井上": ("inoue", "#3A5296"), "なーちゃん": ("nana", "#E0A100"),
    "あき": ("aki", "#7A7A3A"), "フライ": ("fly", "#D93A2B"), "ワフワフさん": ("wafu", "#8A6A4A"), "エドガー": ("edgar", "#3E9E2A"),
    "グー": ("gu", "#D93A2B"), "チョキ": ("choki", "#D99A00"), "パー": ("pa", "#2D6FD0"),
}


def cells(line):
    return [c.strip() for c in line.strip().strip("|").split("|")]


def tags(text):
    """「明かされる前 ☆（3のあと） 🔗 しゃる」のような欄を、札のリストにする。"""
    names = {"☆": "連続", "🔗": "つながる", "🎁": "ごほうび"}
    out = []
    parts = re.split(r"([☆🔗🎁])", text)
    plain = parts[0].strip()
    if plain:
        out.append(["いつ", plain])
    for mark, rest in zip(parts[1::2], parts[2::2]):
        out.append([names[mark], rest.strip().strip("（）()")])
    return out


def sections(path):
    """## 見出しごとに、表の行（番号つき）を集める。"""
    groups, cur = [], None
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.startswith("## "):
            head = line[3:]
            name = re.split(r"[（(]", head, maxsplit=1)[0].strip()
            if name in CHARS:
                note = head[len(name):].strip()
                cur = {"name": name, "key": CHARS[name][0], "color": CHARS[name][1], "note": note.strip("（）：:"), "items": []}
                groups.append(cur)
            else:
                cur = None
        elif cur is not None and line.startswith("|") and not line.startswith("|---"):
            c = cells(line)
            if c and c[0] and c[0] not in ("", "枠"):
                cur["items"].append(c)
    return groups


def date_like(path, kind):
    out = []
    for g in sections(path):
        items = []
        for c in g["items"]:
            if not c[0].isdigit():
                continue
            items.append({"id": f"{kind}:{g['key']}:{c[0]}", "no": int(c[0]), "name": c[1], "body": c[2], "tags": tags(c[3] if len(c) > 3 else "")})
        out.append({"name": g["name"], "key": g["key"], "color": g["color"], "note": g["note"], "items": items})
    return out


def arts(path):
    out = []
    for g in sections(path):
        items = []
        for i, c in enumerate(g["items"], 1):
            star = c[1].startswith("★")
            items.append({"id": f"art:{g['key']}:{i}", "no": i, "slot": c[0], "name": c[1].lstrip("★"), "now": star,
                          "power": c[2], "cost": c[3], "wait": c[4], "body": c[5], "get": c[6]})
        out.append({"name": g["name"], "key": g["key"], "color": g["color"], "note": g["note"], "items": items})
    return out


data = {
    "date": date_like(DOCS / "date-events.md", "date"),
    "side": date_like(DOCS / "side-events.md", "side"),
    "art": arts(DOCS / "arts-plan.md"),
}
counts = {k: sum(len(g["items"]) for g in v) for k, v in data.items()}
assert counts["date"] == 100 and counts["side"] == 40 and counts["art"] == 45, counts

template = (HERE / "picker_template.html").read_text(encoding="utf-8")
html = template.replace("/*DATA*/null", json.dumps(data, ensure_ascii=False, separators=(",", ":")))
(HERE / "picker.html").write_text(html, encoding="utf-8")
print("picker.html", counts)
