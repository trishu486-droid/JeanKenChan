#!/usr/bin/env python3
"""イベント台本（全イベントの条件と会話の一覧）を作る。

    python3 DevTools/EventBook/build.py

events.json・dates.json・dialogues/*.json から DevTools/EventBook/events.html を作る。
イベントや会話を直したら、もう一度実行してアーティファクトを公開し直す。
"""
import glob
import html
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "Assets" / "StreamingAssets" / "Data"
OUT = Path(__file__).resolve().parent / "events.html"


def load(name):
    return json.loads((DATA / name).read_text(encoding="utf-8"))


EVENTS = load("events.json")
DATES = load("dates.json")
CHARS = {c["id"]: c["name"] for c in load("characters.json")}
PLACES = {p["id"]: p["name"] for p in load("places.json")}
ENEMIES = {e["id"]: e["name"] for e in load("enemies.json")}
DIALOGUES = {}
for _p in sorted(glob.glob(str(DATA / "dialogues" / "*.json"))):
    _d = json.loads(Path(_p).read_text(encoding="utf-8"))
    DIALOGUES[_d["id"]] = _d

# 背景の id → 名前（場所の一覧に無いもの）
BACKGROUNDS = {
    "room": "主人公の部屋（朝）", "room_night": "主人公の部屋（夜）", "street_square": "駅前広場",
    "denkigai": "デンキ街", "denkigai_night": "デンキ街（夜）", "riverbank": "河原", "touge": "峠",
    "touge_night": "峠（夜）", "game_center": "ゲーセン", "anime_shop": "アニメショップ", "maid_cafe": "メイドカフェ",
    "junk_shop": "ジャンク屋", "live_house": "ライブハウス", "family_restaurant": "ファミレス",
    "hospital_room": "病室", "arena": "大会の会場", "denkigai_alley": "デンキ街の路地裏",
    "detention_room": "留置所の面会室", "junk_shop_night": "ジャンク屋（夜）", "prologue_rain": "雨の夜（一枚絵）",
    "riverbank_night": "河原（夜）", "mansion": "お屋敷", "mea_room": "めあの部屋", "gym": "ジム", "stadium": "スタジアム",
}
EXPRESSIONS = {
    "normal": "通常", "smile": "笑顔", "sad": "悲しみ", "angry": "怒り", "surprised": "驚き", "blush": "照れ",
    "serious": "真剣", "troubled": "困り", "forced": "作り笑い", "eyesclosed": "目を閉じる", "tearsmile": "泣き笑い",
    "chibi": "ちび", "blank": "無表情", "calm": "穏やか", "cold": "冷たい", "grin": "にやり", "happy": "うれしい",
    "shock": "ショック", "shy": "はにかみ", "smirk": "薄笑い", "sweat": "あせり", "tired": "疲れ", "wink": "ウインク",
    "staff_normal": "店員の服・通常",
}
for _k, _v in list(EXPRESSIONS.items()):
    EXPRESSIONS["casual_" + _k] = "私服・" + _v
    EXPRESSIONS["hospital_" + _k] = "入院着・" + _v
TYPES = {"story": "ストーリー", "romance": "恋愛", "training": "トレーニング"}
TIMINGS = {
    "before": ("強制①", "朝・行動の前に起きる"),
    "after": ("強制②", "夜・行動のあとに起きる"),
    None: ("行動", "その場所を行き先に選んだとき"),
    "date": ("デート", ""),
}
WEEKDAYS = "月火水木金土日"
WD = ["mon", "tue", "wed", "thu", "fri", "sat", "sun"]
START_WEEKDAY = 3  # 1日目＝8/1（木）。GameRules.StartWeekday

# エピローグはまだ仕組みが無い（handoff の 24・25・27）。流す条件のフラグ
EPILOGUES = {
    "dlg_epilogue_nana_true": "couple_nana", "dlg_epilogue_nana_normal": "nana_hospital（couple_nana が無い）",
    "dlg_epilogue_nana_bad": "nana_bad", "dlg_epilogue_mea_true": "couple_mea", "dlg_epilogue_mea_bad": "mea_bad",
    "dlg_epilogue_inoue_happy": "couple_inoue", "dlg_epilogue_inoue_normal": "inoue_rival",
    "dlg_epilogue_inoue_bad": "inoue_bad",
}

GROUPS = [
    ("story", "物語"), ("ribbon", "りぼん"), ("nana", "なーちゃん"), ("mea", "めあ"), ("inoue", "井上"),
    ("run", "るん"), ("training", "トレーニング"), ("dates", "デート（いつでも）"), ("epilogue", "エピローグ"),
]


def e(text):
    return html.escape(str(text), quote=True)


def day_label(day):
    if day is None:
        return ""
    month, dom = (8, day) if day <= 31 else (9, day - 31)
    return f"{day}日目（{month}/{dom} {WEEKDAYS[(day - 1 + START_WEEKDAY) % 7]}）"


def name_of(cid):
    return CHARS.get(cid, cid)


def place_of(pid):
    return PLACES.get(pid) or BACKGROUNDS.get(pid) or pid


# フラグ → どこで立つか
FLAG_SOURCES = {}


def _add_source(flag, where):
    FLAG_SOURCES.setdefault(flag, [])
    if where not in FLAG_SOURCES[flag]:
        FLAG_SOURCES[flag].append(where)


for _ev in EVENTS:
    for _key, _label in (("effects", ""), ("onWin", "（勝ち）"), ("onLose", "（負け）")):
        for _f in (_ev.get(_key) or {}).get("setFlags", []):
            _add_source(_f, _ev["id"] + _label)
for _d in DIALOGUES.values():
    for _n in _d["nodes"]:
        for _c in _n.get("choices") or []:
            for _f in (_c.get("effects") or {}).get("setFlags", []):
                _add_source(_f, _d["id"] + "の選択肢")


# 起きる順番の目安：いちばん早くて何日目のどのきっかけで起きるか。
# dayMin と、必要なフラグを立てるイベントの日（その日の後のきっかけなら同じ日、そうでなければ次の日）から決める。
# 好感度の条件は見ていないので、ヒロインの後のほうのイベントは、実際にはもっと遅くなる
TIMING_ORDER = {"before": 0, None: 1, "date": 1, "after": 2}
_OWNER = {}
for _ev in EVENTS:
    for _k in ("dialogueId", "winDialogueId", "loseDialogueId"):
        if _ev.get(_k):
            _OWNER.setdefault(_ev[_k], _ev["id"])
_SETTERS = {}
for _ev in EVENTS:
    for _key in ("effects", "onWin", "onLose"):
        for _f in (_ev.get(_key) or {}).get("setFlags", []):
            _SETTERS.setdefault(_f, set()).add(_ev["id"])
for _d in DIALOGUES.values():
    for _n in _d["nodes"]:
        for _c in _n.get("choices") or []:
            for _f in (_c.get("effects") or {}).get("setFlags", []):
                _SETTERS.setdefault(_f, set()).add(_OWNER.get(_d["id"], "*"))
_BY_ID = {ev["id"]: ev for ev in EVENTS}
EARLIEST = {i: (ev.get("dayMin") or 1, TIMING_ORDER.get(ev.get("timing"), 1)) for i, ev in _BY_ID.items()}
for _ in range(100):
    _changed = False
    for _i, _ev in _BY_ID.items():
        _t = TIMING_ORDER.get(_ev.get("timing"), 1)
        _best = (_ev.get("dayMin") or 1, _t)
        for _f in _ev["conditions"]["flagsRequired"]:
            _cands = []
            for _s in _SETTERS.get(_f, {"*"}):
                if _s not in _BY_ID:
                    _cands.append((1, _t))  # デートの会話など、日にちの決まりが無いところで立つ
                    continue
                _sd, _st = EARLIEST[_s]
                _cands.append((_sd, _t) if _st < _t else (_sd + 1, _t))
            _best = max(_best, min(_cands))
        if _best != EARLIEST[_i]:
            EARLIEST[_i] = _best
            _changed = True
    if not _changed:
        break

PERIODS = [(1, 7, "1週目"), (8, 14, "2週目"), (15, 21, "3週目"), (22, 28, "4週目"), (29, 35, "5週目"),
           (36, 42, "6週目"), (43, 49, "7週目"), (50, 56, "8週目"), (57, 60, "最後の週")]


def period_of(day):
    for lo, hi, label in PERIODS:
        if lo <= day <= hi:
            return lo, hi, label
    return PERIODS[-1]


def flag_html(flag):
    src = FLAG_SOURCES.get(flag)
    tip = "立つところ：" + "、".join(src) if src else "立つところが見つからない"
    return f'<code title="{e(tip)}">{e(flag)}</code>'


def effects_text(fx, heroine=None):
    if not fx:
        return []
    out = []
    for hid, v in (fx.get("affection") or {}).items():
        out.append(f"{name_of(hid)}の好感度 {v:+d}")
    if fx.get("unlockAffectionMeter"):
        out.append(f"{name_of(fx['unlockAffectionMeter'])}の好感度メーターが見えるようになる")
    if fx.get("stamina"):
        out.append(f"体力 {fx['stamina']:+d}")
    if fx.get("train"):
        out.append("経験値")
    for key, label in (("grantAbilities", "チャーム"), ("grantWeapons", "アーツ")):
        if fx.get(key):
            out.append(label + "：" + "、".join(fx[key]))
    if fx.get("setFlags"):
        out.append("フラグ：" + " ".join(flag_html(f) for f in fx["setFlags"]))
    if fx.get("clearFlags"):
        out.append("消すフラグ：" + " ".join(flag_html(f) for f in fx["clearFlags"]))
    return out


def render_dialogue(did, label=None):
    d = DIALOGUES.get(did)
    if d is None:
        return f'<p class="miss">会話 {e(did)} が見つからない</p>'
    targets = {n.get("next") for n in d["nodes"]} | {c.get("next") for n in d["nodes"] for c in (n.get("choices") or [])}
    rows = []
    for n in d["nodes"]:
        if n.get("background"):
            rows.append(f'<div class="scene">場面：{e(place_of(n["background"]))}</div>')
        if n.get("music"):
            rows.append(f'<div class="scene">曲：{e(n["music"])}</div>')
        cond = ""
        if n.get("flagsRequired"):
            cond += '<span class="cond">条件 ' + " ".join(flag_html(f) for f in n["flagsRequired"]) + "</span>"
        if n.get("flagsForbidden"):
            cond += '<span class="cond">ないとき ' + " ".join(flag_html(f) for f in n["flagsForbidden"]) + "</span>"
        anchor = f'<span class="nid">{e(n["id"])}</span>' if n["id"] in targets else ""
        sp = n.get("speaker")
        call = '<span class="tag">LIME の通話</span>' if n.get("call") else ""
        if sp:
            expr = n.get("expression")
            expr_html = f'<span class="expr">{e(EXPRESSIONS.get(expr, expr))}</span>' if expr else ""
            rows.append(f'<div class="line">{anchor}<b class="who">{e(name_of(sp))}</b>'
                        f'<p>{cond}{call}{e(n["text"])}{expr_html}</p></div>')
        else:
            rows.append(f'<div class="line nar">{anchor}<b class="who"></b><p>{cond}{call}{e(n["text"])}</p></div>')
        if n.get("choices"):
            items = []
            for c in n["choices"]:
                fx = effects_text(c.get("effects"))
                items.append(f'<li><span class="pick">{e(c["text"])}</span>'
                             + (f' <span class="jump">→ {e(c["next"])}</span>' if c.get("next") else "")
                             + (f'<span class="fx">{"・".join(fx)}</span>' if fx else "") + "</li>")
            rows.append('<ul class="choices">' + "".join(items) + "</ul>")
        if n.get("next"):
            rows.append(f'<div class="scene">→ {e(n["next"])} へ</div>')
    head = f'<div class="dhead">{e(label) + "　" if label else ""}<code>{e(did)}</code></div>'
    return '<div class="dlg">' + head + "".join(rows) + "</div>"


def first_text(did):
    d = DIALOGUES.get(did)
    if not d:
        return ""
    for n in d["nodes"]:
        if n.get("text"):
            t = n["text"].replace("\n", " ")
            return t if len(t) <= 40 else t[:40] + "…"
    return ""


def group_of(ev):
    if ev.get("heroine"):
        return ev["heroine"]
    return "training" if ev["type"] == "training" else "story"


def search_text(dids):
    parts = []
    for did in dids:
        for n in DIALOGUES.get(did, {}).get("nodes", []):
            parts.append(n.get("text", ""))
            parts.append(name_of(n["speaker"]) if n.get("speaker") else "")
    return " ".join(parts)


def render_event(ev):
    g = group_of(ev)
    timing = ev.get("timing")
    tlabel, tnote = TIMINGS.get(timing, (timing, ""))
    if timing == "date":
        tnote = "その子をデートに誘ったとき（電話）" if not ev.get("place") else "その子とのデートの行き先で"
    dmin, dmax = ev.get("dayMin"), ev.get("dayMax")
    if not dmin and not dmax:
        when = "日にちの決まりなし（フラグしだい）"
    elif dmin and dmax and dmin == dmax:
        when = day_label(dmin)
    else:
        when = (day_label(dmin) if dmin else "最初から") + " 〜 " + (day_label(dmax) if dmax else "最後まで")
    if ev.get("weekdays"):
        when += "　" + "・".join(WEEKDAYS[WD.index(w)] for w in ev["weekdays"]) + "曜だけ"
    if ev.get("everyDays", 1) > 1:
        when += f"　{ev['everyDays']}日おき"
    cond = ev.get("conditions") or {}
    dl = [("いつ", e(when)), ("早くて", e(day_label(EARLIEST[ev["id"]][0]) + "（目安。好感度は見ていない）")), ("きっかけ", f'<span class="tm tm-{e(tlabel)}">{e(tlabel)}</span> {e(tnote)}')]
    if ev.get("place"):
        dl.append(("どこ", e(place_of(ev["place"]))))
    elif timing in (None,):
        dl.append(("どこ", "どこでも"))
    if cond.get("affectionMin") is not None:
        dl.append(("好感度", f"{e(name_of(ev.get('heroine')))} {cond['affectionMin']} 以上"))
    if cond.get("flagsRequired"):
        dl.append(("必要なフラグ", " ".join(flag_html(f) for f in cond["flagsRequired"])))
    if cond.get("flagsForbidden"):
        dl.append(("起きないフラグ", " ".join(flag_html(f) for f in cond["flagsForbidden"])))
    extra = []
    if ev.get("repeatable"):
        extra.append("何度でも起きる")
    if ev.get("endsDay"):
        extra.append("その日の行動を使い切る")
    extra.append(f"優先度 {ev.get('priority', 0)}")
    dl.append(("ほか", e("・".join(extra))))
    foes = ev.get("battles") or ([ev["battle"]] if ev.get("battle") else [])
    if foes:
        dl.append(("バトル", e("→".join(ENEMIES.get(f, f) for f in foes))
                   + (" <b>負けたらゲームオーバー</b>" if ev.get("gameOverOnLose") else "")))
    if ev.get("battlePool"):
        dl.append(("バトル", "だれか1人：" + e("・".join(ENEMIES.get(f, f) for f in ev["battlePool"]))))
    if ev.get("playAs"):
        dl.append(("操作", e(ENEMIES.get(ev["playAs"], ev["playAs"])) + " で戦う"))
    for key, label in (("effects", "結果"), ("onWin", "勝ったら"), ("onLose", "負けたら")):
        fx = effects_text(ev.get(key))
        if fx:
            dl.append((label, "<br>".join(fx)))
    dids = [ev["dialogueId"]] + [ev[k] for k in ("winDialogueId", "loseDialogueId") if ev.get(k)]
    body = render_dialogue(ev["dialogueId"])
    if ev.get("winDialogueId"):
        body += render_dialogue(ev["winDialogueId"], "勝ったとき")
    if ev.get("loseDialogueId"):
        body += render_dialogue(ev["loseDialogueId"], "負けたとき")
    who = name_of(ev["heroine"]) if ev.get("heroine") else TYPES.get(ev["type"], ev["type"])
    eday = EARLIEST[ev["id"]][0]
    if dmin and dmax and dmin == dmax:
        soonest = day_label(dmin)
    else:
        soonest = "早くて " + day_label(eday) + ("・何度でも" if ev.get("repeatable") else "")
    return (f'<article class="ev" data-g="{e(g)}" data-t="{e(tlabel)}" data-s="{e(ev["id"] + " " + search_text(dids))}" id="{e(ev["id"])}">'
            f'<header><span class="who-chip g-{e(g)}">{e(who)}</span><span class="tm tm-{e(tlabel)}">{e(tlabel)}</span>'
            f'<span class="day">{e(soonest)}</span>'
            f'<h3>{e(first_text(ev["dialogueId"]))}</h3><code class="eid">{e(ev["id"])}</code></header>'
            '<details open><summary>条件と会話</summary><div class="cols"><dl>'
            + "".join(f"<dt>{k}</dt><dd>{v}</dd>" for k, v in dl)
            + f'</dl><div class="script">{body}</div></div></details></article>')


def render_date(dt):
    h = dt["heroine"]
    dl = [("きっかけ", '<span class="tm tm-デート">デート</span> LIME でデートに誘ったとき（行動を1回使う）')]
    if dt.get("requiredFlags"):
        dl.append(("必要なフラグ", " ".join(flag_html(f) for f in dt["requiredFlags"])))
    if dt.get("forbiddenFlags"):
        dl.append(("起きないフラグ", " ".join(flag_html(f) for f in dt["forbiddenFlags"])))
    dl.append(("行き先", "<br>".join(f"{e(place_of(s['place']))}：好感度 +{s.get('affection', 0)}・経験値 {s.get('exp', 0)}"
                                    for s in dt["spots"])))
    dl.append(("ほか", "その子と行き先のイベント（デート）があれば、こちらの会話より先にそれが起きる"))
    body = render_dialogue(dt["callDialogueId"], "誘う電話")
    dids = [dt["callDialogueId"]]
    for s in dt["spots"]:
        body += render_dialogue(s["dialogueId"], place_of(s["place"]))
        dids.append(s["dialogueId"])
    return (f'<article class="ev" data-g="dates" data-t="デート" data-s="{e(search_text(dids))}" id="date_{e(h)}">'
            f'<header><span class="who-chip g-{e(h)}">{e(name_of(h))}</span><span class="tm tm-デート">デート</span>'
            f'<span class="day">いつでも</span><h3>{e(name_of(h))}とのふつうのデート</h3></header>'
            '<details open><summary>条件と会話</summary><div class="cols"><dl>'
            + "".join(f"<dt>{k}</dt><dd>{v}</dd>" for k, v in dl)
            + f'</dl><div class="script">{body}</div></div></details></article>')


def render_epilogue(did):
    dl = [("いつ", "夏休みが終わったあと（エピローグ）"), ("流す条件", flag_html(EPILOGUES[did].split("（")[0]) + e(
        "（" + EPILOGUES[did].split("（", 1)[1] if "（" in EPILOGUES[did] else "")),
          ("ほか", "エピローグの仕組みはまだ無い。会話だけ先に書いてある")]
    return (f'<article class="ev" data-g="epilogue" data-t="エピローグ" data-s="{e(did + " " + search_text([did]))}" id="{e(did)}">'
            f'<header><span class="who-chip g-epilogue">エピローグ</span><span class="day">夏のあと</span>'
            f'<h3>{e(first_text(did))}</h3><code class="eid">{e(did)}</code></header>'
            '<details open><summary>条件と会話</summary><div class="cols"><dl>'
            + "".join(f"<dt>{k}</dt><dd>{v}</dd>" for k, v in dl)
            + f'</dl><div class="script">{render_dialogue(did)}</div></div></details></article>')


def main():
    # 起きる順（早くて何日目 → 朝・行動・夜 → events.json の順）に並べて、週ごとに区切る
    order = sorted(EVENTS, key=lambda ev: (EARLIEST[ev["id"]], EVENTS.index(ev)))
    sections_list = []  # (見出し, [html])
    counts = {g: 0 for g, _ in GROUPS}
    current = None
    for ev in order:
        lo, hi, label = period_of(EARLIEST[ev["id"]][0])
        if current != label:
            m1, d1 = (8, lo) if lo <= 31 else (9, lo - 31)
            m2, d2 = (8, hi) if hi <= 31 else (9, hi - 31)
            sections_list.append((f"{label}<small>{lo}〜{hi}日目（{m1}/{d1}〜{m2}/{d2}）</small>", []))
            current = label
        sections_list[-1][1].append(render_event(ev))
        counts[group_of(ev)] += 1
    sections_list.append(("デート（いつでも）", [render_date(dt) for dt in DATES]))
    counts["dates"] = len(DATES)
    eps = [render_epilogue(did) for did in EPILOGUES if did in DIALOGUES]
    sections_list.append(("エピローグ（夏のあと）", eps))
    counts["epilogue"] = len(eps)
    chips = '<button class="chip on" data-f="all">すべて</button>' + "".join(
        f'<button class="chip g-{g}" data-f="{g}">{e(label)}<span>{counts[g]}</span></button>' for g, label in GROUPS if counts[g])
    tchips = '<button class="chip on" data-t="all">すべて</button>' + "".join(
        f'<button class="chip" data-t="{t}">{t}</button>' for t in ("強制①", "強制②", "行動", "デート", "エピローグ"))
    sections = "".join(f'<section class="grp"><h2>{title}</h2>{"".join(items)}</section>'
                       for title, items in sections_list if items)
    lines = sum(len(d["nodes"]) for d in DIALOGUES.values())
    page = TEMPLATE.replace("%CHIPS%", chips).replace("%TCHIPS%", tchips).replace("%SECTIONS%", sections) \
        .replace("%NEV%", str(len(EVENTS))).replace("%NDLG%", str(len(DIALOGUES))).replace("%NLINES%", str(lines))
    OUT.write_text(page, encoding="utf-8")
    print("wrote", OUT.relative_to(ROOT), f"{len(page) // 1024} KB")


TEMPLATE = """<title>ジャンブレ！イベント台本</title>
<meta name="claude:viewport-fit-sides" content="cover">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link href="https://fonts.googleapis.com/css2?family=Zen+Kaku+Gothic+New:wght@400;700;900&display=swap" rel="stylesheet">
<style>
/* VOICE work: 台本の資料
   IDEA 撮影現場の台本：左に条件の香盤、右にセリフ
   PICTURE 上の絞り込みの帯（だれ・きっかけ・検索）がそのまま一覧の地図
   COLOUR 白地、墨の黒、じゃんけんの赤を1色、ヒロインごとの小さな色
   TYPE Zen Kaku Gothic New 900 の見出し + 同 400 の本文
   LAYOUT PC は条件 1/3・会話 2/3、スマホは縦に積む */
:root{color-scheme:light dark;--bg:light-dark(#ffffff,#121212);--ink:light-dark(#141414,#ececec);--mute:light-dark(#6b6b6b,#9a9a9a);--rule:light-dark(#e2e2e2,#2c2c2c);--panel:light-dark(#f6f5f2,#1b1b1b);--red:light-dark(#d6281f,#ff6a5e)}
:root[data-theme=light]{color-scheme:light}:root[data-theme=dark]{color-scheme:dark}
*{box-sizing:border-box;min-width:0}
body{background:var(--bg);color:var(--ink);font:16px/1.65 "Zen Kaku Gothic New","Hiragino Sans","Noto Sans JP",sans-serif;margin:0;overflow-x:clip}
.band{padding-left:max(5vw,16px,env(safe-area-inset-left,0px));padding-right:max(5vw,16px,env(safe-area-inset-right,0px))}
.top{padding-block:28px 12px;max-width:1240px;margin:0 auto}
h1{font-weight:900;font-size:clamp(30px,5vw,46px);line-height:1.1;letter-spacing:-.02em;margin:0 0 6px}
h1 b{color:var(--red)}
.lead{color:var(--mute);margin:0;font-size:15px}
.bar{position:sticky;top:env(safe-area-inset-top,0px);z-index:5;background:var(--bg);border-bottom:1px solid var(--rule);padding-block:10px}
body::before{content:"";position:fixed;inset:0 0 auto 0;height:env(safe-area-inset-top,0px);background:var(--bg);z-index:6}
.bar .in{max-width:1240px;margin:0 auto;display:flex;flex-wrap:wrap;gap:6px;align-items:center}
.chip{font:inherit;font-size:14px;border:1px solid var(--rule);background:var(--bg);color:var(--ink);border-radius:999px;padding:5px 12px;cursor:pointer;min-height:34px}
.chip span{color:var(--mute);margin-left:5px;font-size:12px}
.chip.on{background:var(--ink);color:var(--bg);border-color:var(--ink)}
.chip.on span{color:inherit;opacity:.7}
.row2{margin-top:6px}
#q{font:inherit;font-size:16px;border:1px solid var(--rule);border-radius:8px;padding:6px 10px;background:var(--bg);color:var(--ink);flex:1 1 220px;min-height:36px}
.legend{max-width:1240px;margin:0 auto;padding-block:16px;display:grid;grid-template-columns:repeat(auto-fit,minmax(14em,1fr));gap:8px 24px;font-size:14px;color:var(--mute)}
.legend b{color:var(--ink)}
main{max-width:1240px;margin:0 auto;padding-bottom:64px}
.grp h2{font-weight:900;font-size:28px;margin:40px 0 8px;padding-bottom:6px;border-bottom:3px solid var(--ink)}
.grp h2 small{font-size:15px;font-weight:700;color:var(--mute);margin-left:12px}
.ev{border-bottom:1px solid var(--rule);padding-block:16px}
.ev header{display:flex;flex-wrap:wrap;align-items:baseline;gap:6px 10px}
.ev h3{font-size:18px;font-weight:700;margin:0;flex:1 1 16em;line-height:1.4}
.eid,.dhead code{font-size:12px;color:var(--mute);font-family:ui-monospace,Menlo,monospace}
.day{font-size:14px;color:var(--mute);white-space:nowrap}
.who-chip{font-size:13px;font-weight:700;border-radius:4px;padding:1px 8px;color:#fff;background:#555;white-space:nowrap}
.g-story{background:#3a3a3a}.g-ribbon{background:#d2457f}.g-nana{background:#c98a00}.g-mea{background:#9b4fc0}.g-inoue{background:#2f6fb8}.g-run{background:#e0601b}.g-training{background:#2e8b57}.g-dates{background:#c4456b}.g-epilogue{background:#6d6d6d}
.chip.g-story,.chip.g-ribbon,.chip.g-nana,.chip.g-mea,.chip.g-inoue,.chip.g-run,.chip.g-training,.chip.g-dates,.chip.g-epilogue{background:var(--bg);color:var(--ink)}
.chip.on.g-story,.chip.on.g-ribbon,.chip.on.g-nana,.chip.on.g-mea,.chip.on.g-inoue,.chip.on.g-run,.chip.on.g-training,.chip.on.g-dates,.chip.on.g-epilogue{color:#fff}
.chip.on.g-story{background:#3a3a3a}.chip.on.g-ribbon{background:#d2457f}.chip.on.g-nana{background:#c98a00}.chip.on.g-mea{background:#9b4fc0}.chip.on.g-inoue{background:#2f6fb8}.chip.on.g-run{background:#e0601b}.chip.on.g-training{background:#2e8b57}.chip.on.g-dates{background:#c4456b}.chip.on.g-epilogue{background:#6d6d6d}
.tm{font-size:13px;font-weight:700;border:1.5px solid currentColor;border-radius:4px;padding:0 6px;white-space:nowrap}
.tm-強制①{color:var(--red)}.tm-強制②{color:light-dark(#2a4fb0,#7fa2ff)}.tm-行動{color:light-dark(#2e7d32,#7bd17f)}.tm-デート{color:light-dark(#c4456b,#ff8fb0)}
details summary{cursor:pointer;color:var(--mute);font-size:13px;margin-top:6px}
.cols{display:grid;gap:12px 28px;margin-top:8px}
@media(min-width:820px){.cols{grid-template-columns:minmax(0,1fr) minmax(0,2fr)}}
dl{margin:0;display:grid;grid-template-columns:max-content minmax(0,1fr);gap:4px 12px;font-size:14px;background:var(--panel);border-radius:8px;padding:12px;align-self:start}
dt{color:var(--mute);white-space:nowrap}
dd{margin:0;overflow-wrap:anywhere}
code{font-family:ui-monospace,Menlo,monospace;font-size:12.5px;background:var(--panel);border:1px solid var(--rule);border-radius:4px;padding:0 4px;overflow-wrap:anywhere}
dl code{background:var(--bg)}
.dlg+.dlg{margin-top:14px;padding-top:10px;border-top:1px dashed var(--rule)}
.dhead{font-weight:700;font-size:14px;margin-bottom:4px}
.line{display:grid;grid-template-columns:6.5em minmax(0,1fr);gap:10px;padding-block:3px;position:relative}
.line p{margin:0}
.who{font-weight:700;text-align:right;font-size:15px}
.nar p{color:var(--mute)}
.expr{font-size:12px;color:var(--mute);margin-left:6px;white-space:nowrap}
.nid{position:absolute;left:0;top:5px;font-size:11px;color:var(--red);font-family:ui-monospace,Menlo,monospace}
.scene{font-size:13px;color:var(--mute);margin:8px 0 4px 7.1em;border-left:3px solid var(--rule);padding-left:8px}
.cond{font-size:12px;color:var(--red);margin-right:6px}
.tag{font-size:12px;border:1px solid var(--rule);border-radius:4px;padding:0 5px;margin-right:6px;color:var(--mute)}
.choices{margin:4px 0 6px 7.1em;padding:8px 12px;list-style:none;border:1.5px solid var(--red);border-radius:8px}
.choices li{padding-block:2px}
.pick{font-weight:700}.pick::before{content:"▶ ";color:var(--red)}
.jump{font-size:12px;color:var(--red);font-family:ui-monospace,Menlo,monospace}
.fx{display:block;font-size:13px;color:var(--mute);margin-left:1.2em}
.miss{color:var(--red)}
.empty{color:var(--mute);padding:40px 0}
@media(max-width:600px){.bar .in{flex-wrap:nowrap;overflow-x:auto;scrollbar-width:none}.chip{flex:none}.legend{grid-template-columns:minmax(0,1fr)}.line{grid-template-columns:minmax(0,1fr);gap:0}.who{text-align:left;font-size:14px}.scene,.choices{margin-left:0}.nid{position:static;display:block}}
</style>

<div class="band"><div class="top">
<h1>ジャンブレ！<b>イベント台本</b></h1>
<p class="lead">イベント %NEV% 個・会話 %NDLG% 本・セリフ %NLINES% 行。ゲームのデータ（events.json・dates.json・dialogues）から作った一覧。</p>
</div></div>
<div class="bar band"><div class="in">%CHIPS%</div><div class="in row2">%TCHIPS%</div><div class="in row2"><input id="q" type="search" placeholder="セリフ・名前・id で探す"></div></div>
<div class="band"><div class="legend">
<div><b>強制①</b>：朝、その日の行動の前に起きる</div>
<div><b>強制②</b>：夜、その日の行動のあとに起きる</div>
<div><b>行動</b>：その場所を行き先に選んだときに起きる（1日の行動を使う）</div>
<div><b>デート</b>：LIME で誘ったとき・デートの行き先で起きる</div>
<div style="grid-column:1/-1"><b>並び</b>：起きる順の目安。「早くて○日目」は、日にちの条件と、必要なフラグを立てるイベントの順から出した、いちばん早い日。同じ日は 朝（強制①）→ 行動 → 夜（強制②）。好感度の条件は見ていないので、ヒロインの後のほうのイベントは実際にはもっと遅くなる</div>\n<div style="grid-column:1/-1"><b>フラグ</b>にさわる（長押し）と、どこで立つかが出る。赤い小さな id は、選択肢で飛ぶ先</div>
</div></div>
<main class="band">%SECTIONS%<p class="empty" id="none" hidden>当てはまるイベントがありません。</p></main>
<script>
{
const st={g:"all",t:"all",q:""};
const evs=[...document.querySelectorAll(".ev")];
const grps=[...document.querySelectorAll(".grp")];
function apply(){
  const q=st.q.trim();let n=0;
  for(const a of evs){const ok=(st.g==="all"||a.dataset.g===st.g)&&(st.t==="all"||a.dataset.t===st.t)&&(!q||a.dataset.s.includes(q));a.hidden=!ok;if(ok)n++;}
  for(const s of grps){s.hidden=![...s.querySelectorAll(".ev")].some(a=>!a.hidden);}
  document.getElementById("none").hidden=n>0;
}
document.querySelectorAll(".chip[data-f]").forEach(b=>b.addEventListener("click",()=>{st.g=b.dataset.f;document.querySelectorAll(".chip[data-f]").forEach(x=>x.classList.toggle("on",x===b));apply();}));
document.querySelectorAll(".chip[data-t]").forEach(b=>b.addEventListener("click",()=>{st.t=b.dataset.t;document.querySelectorAll(".chip[data-t]").forEach(x=>x.classList.toggle("on",x===b));apply();}));
document.getElementById("q").addEventListener("input",ev=>{st.q=ev.target.value;apply();});
}
</script>
"""

if __name__ == "__main__":
    main()
