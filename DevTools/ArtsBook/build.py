"""アーツの試案のページ（arts_book.html）の中の技の一覧を、arts.json から書き直す。

    python3 DevTools/ArtsBook/build.py

arts.json はプロンプト（DevTools/ArtPrompts/prompts_data.py のアーツの絵）と同じデータ。
技を直したら arts.json を直して、これと DevTools/ArtPrompts/build.py の両方を流す。
"""
import json
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent
SLOT = {"main": "m", "sub": "s", "special": "sp"}


def main():
    data = json.loads((HERE / "arts.json").read_text(encoding="utf-8"))
    rows = [[a["hand"], SLOT[a["slot"]], a["attr"], a["name"], a["old"], a["effect"], a["image"], a["camera"], a["pose"]] for a in data]
    body = "const A=[\n" + ",\n".join(json.dumps(r, ensure_ascii=False) for r in rows) + "\n];"
    page = HERE / "arts_book.html"
    html = page.read_text(encoding="utf-8")
    html, count = re.subn(r"const A=\[\n.*?\n\];", lambda _: body, html, flags=re.S)
    assert count == 1
    page.write_text(html, encoding="utf-8")
    print("wrote", page.relative_to(HERE.parents[1]), len(rows))


if __name__ == "__main__":
    main()
