#!/usr/bin/env python3
"""デートの小さいイベント（"type": "dateSub"）を、台本のテキストから作る。

    python3 DevTools/DateSubs/build.py

- 台本は同じフォルダの <子>.txt（mea・run・ribbon・inoue・nana）
- events.json の dateSub のイベントを全部作り直し、会話を dialogues/dlg_date_<id>.json に書く
- タイトルは DevTools/EventBook/titles.json に入れる
- 背景の「[新しい背景]」は、まだ絵が無いので今ある背景で代わりにしているところ。一覧を bg_needed.md に書く

書き方（1本ずつ）:

    === mea_01 読みの練習①：人間観察
    req: flag1 flag2        （flagsRequired。省略可）
    forb: flag3             （flagsForbidden）
    place: riverbank        （その行き先でだけ出る。省くとどこでも）
    pri: 1                  （優先度。大きいほど先）
    affmin: 50              （好感度がこれ以上のときだけ出る。イチャイチャ寄りの話。2026-12-19）
    set: flag4              （見たら立つフラグ）
    stamina: -5             （体力。ふつうのデートの分に足す）
    dialogue: dlg_xxx       （今ある会話をそのまま使うとき。本文は書かない）
    type: romance           （小さいイベントではなく、その行き先で必ず起きるイベントにする。海など。place も書く）
    aff: 6                  （type: romance のときの好感度。経験値は exp: 9 で、グー・チョキ・パーに3等分）
    ---
    @street_square                背景（次のノードから）。「@今の背景 [描く背景]」「@背景 dash」も書ける
    +call=mea                     次のノードに付ける項目（call など）
    mea casual_smile: セリフ       話す人・表情・文
    player: セリフ
    ~                             時間がたつ（"timePass": true）。「~crash」のように動きも書ける
    player: なんて言う？
      * 選択肢の文 -> a +2          選択肢（行き先のラベルと、好感度）
    :a                            次のノードのラベル
    end                           直前のノードで会話を終える
"""
import json
import pathlib
import re

ROOT = pathlib.Path(__file__).resolve().parents[2]
HERE = pathlib.Path(__file__).resolve().parent
DATA = ROOT / "Assets/StreamingAssets/Data"
HEROINES = ["mea", "run", "ribbon", "inoue", "nana"]
LIVELY = {"denkigai", "game_center", "street_square", "anime_shop", "live_house", "maid_cafe", "family_restaurant"}


def parse(path, heroine):
    subs = []
    cur = None
    for raw in path.read_text(encoding="utf-8").splitlines():
        line = raw.rstrip()
        if not line.strip() or line.lstrip().startswith("//"):
            continue
        if line.startswith("=== "):
            key, title = line[4:].split(" ", 1)
            cur = {"key": key, "title": title.strip(), "meta": {}, "body": [], "in_body": False}
            assert key.startswith(heroine + "_"), key
            subs.append(cur)
            continue
        if line == "---":
            cur["in_body"] = True
            continue
        if not cur["in_body"]:
            k, v = line.split(":", 1)
            cur["meta"][k.strip()] = v.strip()
        else:
            cur["body"].append(line)
    return subs


SPEAKER = re.compile(r"^([a-z_]+)(?: ([a-z_]+))?: (.+)$")
CHOICE = re.compile(r"^\s+\* (.+?) -> ([a-z0-9_]+)(?: ([+-]\d+))?$")


def build_dialogue(sub, heroine, bg_needed):
    nodes = []
    pending = {}
    label = None
    count = 0
    first = True
    planned = None
    for line in sub["body"]:
        if line.startswith("@"):
            m = re.match(r"^@([a-z_]+)(?: \[([a-z_]+)\])?(?: (dash))?$", line)
            assert m, (sub["key"], line)
            pending["background"] = m.group(1)
            if first:
                planned = m.group(2)
            if m.group(2):
                bg_needed.setdefault(m.group(2), []).append((sub["key"], sub["title"], m.group(1)))
            if m.group(3):
                pending["transition"] = "dash"
            continue
        if line.startswith("+"):
            k, v = line[1:].split("=", 1)
            pending[k] = v
            continue
        if line.startswith(":"):
            label = line[1:]
            continue
        if line == "end":
            nodes[-1]["end"] = True
            continue
        m = CHOICE.match(line)
        if m:
            choice = {"text": m.group(1), "next": m.group(2)}
            if m.group(3):
                choice["effects"] = {"affection": {heroine: int(m.group(3))}}
            nodes[-1].setdefault("choices", []).append(choice)
            continue
        count += 1
        node = {"id": label or "n%d" % count}
        label = None
        if line.startswith("~"):
            node["timePass"] = line[1:] or True
        elif line.startswith("notice: "):
            node["notice"] = True
            node["text"] = line[len("notice: "):]
        else:
            m = SPEAKER.match(line)
            assert m, (sub["key"], line)
            node["speaker"] = m.group(1)
            if m.group(2):
                node["expression"] = m.group(2)
            node["text"] = m.group(3)
        node.update(pending)
        pending = {}
        if first:
            assert "background" in node, sub["key"] + " の最初に背景が無い"
            # にぎやかな場所は date_lively、河原・夜・部屋・閉じ込めなど落ち着いた場面は date
            lively = node["background"] in LIVELY and not planned
            node["music"] = "date_lively" if lively else "date"
            first = False
        nodes.append(node)
    assert nodes, sub["key"]
    return {"id": "dlg_date_" + sub["key"], "nodes": nodes}


def main():
    events_path = DATA / "events.json"
    events = json.loads(events_path.read_text(encoding="utf-8"))
    events = [e for e in events if not e["id"].startswith("ev_date_")]
    titles_path = ROOT / "DevTools/EventBook/titles.json"
    titles = json.loads(titles_path.read_text(encoding="utf-8"))
    titles = {k: v for k, v in titles.items() if not k.startswith("ev_date_")}
    dialogue_dir = DATA / "dialogues"
    keep = set()
    bg_needed = {}
    total = 0
    for heroine in HEROINES:
        for sub in parse(HERE / (heroine + ".txt"), heroine):
            meta = sub["meta"]
            ev = {"id": "ev_date_" + sub["key"], "type": meta.get("type", "dateSub"), "heroine": heroine, "timing": "date"}
            assert ev["type"] in ("dateSub", "romance"), sub["key"]
            assert ev["type"] == "dateSub" or "place" in meta, sub["key"] + "：type: romance には place が要る"
            if "place" in meta:
                ev["place"] = meta["place"]
            if "pri" in meta:
                ev["priority"] = int(meta["pri"])
            ev["conditions"] = {
                "flagsRequired": meta.get("req", "").split(),
                "flagsForbidden": meta.get("forb", "").split(),
                "affectionMin": int(meta["affmin"]) if "affmin" in meta else None,
            }
            if "dialogue" in meta:
                assert not sub["body"], sub["key"]
                ev["dialogueId"] = meta["dialogue"]
                assert (dialogue_dir / (meta["dialogue"] + ".json")).exists(), meta["dialogue"]
            else:
                dlg = build_dialogue(sub, heroine, bg_needed)
                ev["dialogueId"] = dlg["id"]
                keep.add(dlg["id"] + ".json")
                (dialogue_dir / (dlg["id"] + ".json")).write_text(
                    json.dumps(dlg, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            effects = {}
            if "set" in meta:
                effects["setFlags"] = meta["set"].split()
            if "stamina" in meta:
                effects["stamina"] = int(meta["stamina"])
            if "aff" in meta:
                effects["affection"] = {heroine: int(meta["aff"])}
            if "exp" in meta:
                n = int(meta["exp"])
                effects["train"] = [{"hand": h, "exp": n // 3 + (1 if i < n % 3 else 0)} for i, h in enumerate(["gu", "choki", "pa"])]
            if effects:
                ev["effects"] = effects
            events.append(ev)
            titles[ev["id"]] = sub["title"]
            total += 1
    for old in dialogue_dir.glob("dlg_date_*.json"):
        if old.name not in keep:
            old.unlink()
            meta = old.with_suffix(".json.meta")
            if meta.exists():
                meta.unlink()
    events_path.write_text(json.dumps(events, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    titles_path.write_text(json.dumps(titles, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")

    lines = ["# 小さいイベントで、まだ絵の無い背景（build.py が作る）", "",
             "今は「代わり」の背景で出している。絵ができたら台本の `[ ]` を外して、その背景にする。", "",
             "| 描く背景 | 使うイベント | 今の代わり |", "|---|---|---|"]
    for bg, uses in sorted(bg_needed.items(), key=lambda kv: -len(kv[1])):
        names = "<br>".join("%s %s" % (k, t) for k, t, _ in uses)
        subs_ = sorted({s for _, _, s in uses})
        lines.append("| `%s`（%d本） | %s | %s |" % (bg, len(uses), names, "・".join(subs_)))
    (HERE / "bg_needed.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("小さいイベント", total, "本。まだ絵の無い背景", len(bg_needed), "種類")


if __name__ == "__main__":
    main()
