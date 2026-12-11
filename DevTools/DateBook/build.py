"""デートのサブイベント候補のページ（date_book.html）を作る。

    python3 DevTools/DateBook/build.py

- 候補は docs/date-events.md の表（「## 名前（説明）」の下の | 番号 | 名前 | 中身 | 印 |）から読む
- 「## 仕組みの案」と「## まだ決めていないこと」の箇条書きも、ページの上に出す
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
    assert sum(i["g"] == g["key"] for i in items) == 20, g["name"]
data = json.dumps({"girls": girls, "items": items, "plan": plan, "open": open_q}, ensure_ascii=False).replace("<", "\\u003c")
html = (HERE / "template.html").read_text().replace("/*DATA*/{}", data)
(HERE / "date_book.html").write_text(html)
print("wrote DevTools/DateBook/date_book.html", len(html) // 1024, "KB,", len(items), "候補")
