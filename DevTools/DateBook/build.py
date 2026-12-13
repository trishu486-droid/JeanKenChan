"""デートのサブイベント候補のページ（date_book.html）を作る。

    python3 DevTools/DateBook/build.py

- 候補は docs/date-events.md の表（「## 名前（説明）」の下の | 番号 | 名前 | 中身 | 印 |）から読む
- 「## 仕組みの案」と「## まだ決めていないこと」の箇条書きも、ページの上に出す
- そのあとに「会話あり」の候補を足す：ゲームから外したイベント（DevTools/OnHold/date_candidates/）と、
  今のデート（dates.json）の会話。番号は 21 から
- 本人が選んだもの（使う／保留／使わない）とメモは、ページのデータ（picks・notes）に残る
"""
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
HERE = Path(__file__).resolve().parent
MD = (ROOT / "docs/date-events.md").read_text()
KEYS = {"めあ": "mea", "るい": "run", "りぼん": "ribbon", "井上": "inoue", "なーちゃん": "nana"}

girls, items, plan, open_q = [], [], [], []
cur = None
section = None
for line in MD.splitlines():
    m = re.match(r"^## (.+)$", line)
    if m:
        head = m.group(1)
        section = head
        cur = None
        for name, key in KEYS.items():
            if head.startswith(name):
                desc = re.search(r"（(.+)）", head)
                cur = {"key": key, "name": name, "desc": desc.group(1) if desc else "", "note": ""}
                girls.append(cur)
        continue
    if cur:
        row = re.match(r"^\|\s*(\d+)\s*\|\s*(.+?)\s*\|\s*(.+?)\s*\|\s*(.*?)\s*\|$", line)
        if row:
            n, name, body, tag = row.groups()
            items.append({"id": f"{cur['key']}_{int(n):02d}", "g": cur["key"], "n": int(n),
                          "name": name, "body": body, "tag": tag})
        elif line.strip() and not line.startswith("|") and not line.startswith("---") and not cur["note"]:
            cur["note"] = line.strip()
    elif section == "仕組みの案" and line.startswith("- "):
        plan.append(line[2:].replace("**", ""))
    elif section == "まだ決めていないこと" and line.startswith("- "):
        open_q.append(line[2:].replace("**", ""))

assert len(girls) == 5, [g["name"] for g in girls]
for g in girls:
    assert sum(i["g"] == g["key"] and i["n"] <= 20 for i in items) == 20, g["name"]

# ---- 会話あり（ゲームから外したイベントと、今のデートの会話）----
DATA = ROOT / "Assets/StreamingAssets/Data"
HOLD = ROOT / "DevTools/OnHold/date_candidates"
CHARS = {c["id"]: c["name"] for c in json.loads((DATA / "characters.json").read_text())}
PLACES = {p["id"]: p["name"] for p in json.loads((DATA / "places.json").read_text())}
PLACES.update({"denkigai": "デンキ街", "riverbank": "河原", "street_square": "駅前広場"})
HEROINE_OF = {"mea": "mea", "run": "run", "rui": "run", "ribbon": "ribbon", "inoue": "inoue", "nana": "nana"}


def dialogue(did):
    for d in (HOLD / "dialogues", DATA / "dialogues"):
        f = d / f"{did}.json"
        if f.exists():
            return json.loads(f.read_text())
    raise SystemExit(f"会話が見つからない: {did}")


def lines_of(did):
    out = []
    for n in dialogue(did)["nodes"]:
        who = "" if n.get("notice") or n.get("timePass") else CHARS.get(n.get("speaker"), n.get("speaker") or "")
        text = n.get("text") or ("（時間がたつ）" if n.get("timePass") else "")
        ch = [c["text"] for c in n.get("choices") or []]
        if text or ch:
            out.append({"w": who, "t": text, "c": ch})
    return out


num = {g["key"]: 20 for g in girls}


def add(g, name, body, tag, src, dids):
    num[g] += 1
    items.append({"id": f"{g}_{num[g]:02d}", "g": g, "n": num[g], "name": name, "body": body, "tag": tag,
                  "src": src, "conv": [{"id": d, "lines": lines_of(d)} for d in dids]})


HOLD_TITLES = json.loads((HOLD / "titles.json").read_text())
for ev in sorted(json.loads((HOLD / "events.json").read_text()), key=lambda e: e["id"]):
    g = HEROINE_OF[ev["heroine"]]
    if ev.get("timing") == "after":
        where = "その日の行動のあと"
    elif ev.get("timing") == "date":
        where = "デートで" + PLACES.get(ev["place"], ev["place"])
    else:
        where = PLACES.get(ev.get("place"), ev.get("place")) + "に通う"
    dids = [d for d in (ev.get("dialogueId"), ev.get("winDialogueId"), ev.get("loseDialogueId")) if d]
    body = f"{where}。ゲームから外したイベント（{ev['id']}）"
    if ev.get("battle"):
        body += "。バトルあり（勝ち・負けの会話つき）"
    add(g, HOLD_TITLES[ev["id"]], body, "会話あり・イベントから移した", "moved", dids)
for dt in json.loads((DATA / "dates.json").read_text()):
    g = HEROINE_OF[dt["heroine"]]
    for sp in dt["spots"]:
        if sp.get("dialogueId"):
            add(g, f"今のデート：{PLACES.get(sp['place'], sp['place'])}", f"いまゲームに入っているデートの会話（{sp['dialogueId']}）",
                "会話あり・今のデート", "date", [sp["dialogueId"]])
data = json.dumps({"girls": girls, "items": items, "plan": plan, "open": open_q}, ensure_ascii=False).replace("<", "\\u003c")
html = (HERE / "template.html").read_text().replace("/*DATA*/{}", data)
(HERE / "date_book.html").write_text(html)
print("wrote DevTools/DateBook/date_book.html", len(html) // 1024, "KB,", len(items), "候補")
