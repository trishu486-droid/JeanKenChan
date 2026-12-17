#!/usr/bin/env python3
"""イベント台本（全イベントの条件と会話の一覧）を作る。

    python3 DevTools/EventBook/build.py

events.json・dates.json・dialogues/*.json から DevTools/EventBook/events.html を作る。
イベントや会話を直したら、もう一度実行してアーティファクトを公開し直す。
"""
import glob
import hashlib
import html
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "Assets" / "StreamingAssets" / "Data"
OUT = Path(__file__).resolve().parent / "events.html"


def load(name):
    return json.loads((DATA / name).read_text(encoding="utf-8"))


EVENTS = load("events.json")
for _ev in EVENTS:  # 会話の候補（dialoguePool）は、1つ目を代表にして、全部を並べて見せる
    if _ev.get("dialoguePool"):
        _ev["dialogueId"] = _ev["dialoguePool"][0]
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

# タブ：メインストーリー → 彼女 → 友だち → 主人公だけ（2026-12-12 本人）。ヒロインの無いイベントの持ち主は owners.json
GROUPS = [
    ("main", "メイン"), ("ribbon", "りぼん"), ("nana", "なーちゃん"), ("mea", "めあ"), ("inoue", "井上"), ("run", "るん"),
    ("aki", "あき"), ("shal", "しゃる"), ("edgar", "エドガー"), ("fly", "フライ"), ("wafuwafu", "ワフワフさん"),
    ("player", "主人公"), ("dates", "デート（いつでも）"), ("epilogue", "エピローグ"),
]
OWNERS = {}
for _g, _ids in json.loads((Path(__file__).parent / "owners.json").read_text(encoding="utf-8")).items():
    if not _g.startswith("_"):
        for _id in _ids:
            OWNERS[_id] = _g
GROUP_LABEL = dict(GROUPS)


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




def short(text, n=24):
    return text if len(text) <= n else text[:n] + "…"


def first_text(did):
    d = DIALOGUES.get(did)
    if not d:
        return "（会話なし）"
    for n in d["nodes"]:
        if n.get("text"):
            return n["text"].replace("\n", " ")
    return ""


def group_of(ev):
    if ev.get("heroine"):
        return ev["heroine"]
    return OWNERS.get(ev["id"], "player")


def who_of(ev):
    return GROUP_LABEL.get(group_of(ev), group_of(ev))


# ---------------------------------------------------------------------
# フラグ → どこで立つか（イベントの結果・勝ち負け・会話の選択肢）
# ---------------------------------------------------------------------
BY_ID = {ev["id"]: ev for ev in EVENTS}
OWNER = {}  # 会話 id → それを流すイベント id（デートの会話は "date:<heroine>"）
for _ev in EVENTS:
    for _k in ("dialogueId", "winDialogueId", "loseDialogueId"):
        if _ev.get(_k):
            OWNER.setdefault(_ev[_k], _ev["id"])
    for _d in _ev.get("dialoguePool") or []:
        OWNER.setdefault(_d, _ev["id"])
for _dt in DATES:
    OWNER.setdefault(_dt["callDialogueId"], "date:" + _dt["heroine"])
    for _s in _dt["spots"]:
        if _s.get("dialogueId"):
            OWNER.setdefault(_s["dialogueId"], "date:" + _dt["heroine"])

SETTERS = {}  # flag → [(イベント id か "date:..." か None, どうすると立つか)]


def _add_setter(flag, owner, how):
    SETTERS.setdefault(flag, [])
    if (owner, how) not in SETTERS[flag]:
        SETTERS[flag].append((owner, how))


for _ev in EVENTS:
    for _key, _how in (("effects", ""), ("onWin", "で勝つ"), ("onLose", "で負ける")):
        for _f in (_ev.get(_key) or {}).get("setFlags", []):
            _add_setter(_f, _ev["id"], _how)
for _d in DIALOGUES.values():
    for _n in _d["nodes"]:
        for _c in _n.get("choices") or []:
            for _f in (_c.get("effects") or {}).get("setFlags", []):
                _add_setter(_f, OWNER.get(_d["id"]), "で「" + _c["text"] + "」を選ぶ")

USERS = {}  # flag → それを前提にしているイベント id
for _ev in EVENTS:
    for _f in _ev["conditions"]["flagsRequired"]:
        USERS.setdefault(_f, []).append(_ev["id"])

# 起きる順の目安：いちばん早くて何日目のどのきっかけで起きるか。
# dayMin と、前提のイベントの日（その日の後のきっかけなら同じ日、そうでなければ次の日）から決める。好感度は見ていない
TIMING_ORDER = {"before": 0, None: 1, "date": 1, "after": 2}
FOLLOW_FROM = {ev["followUpBattle"]: ev for ev in EVENTS if ev.get("followUpBattle")}
EARLIEST = {i: (ev.get("dayMin") or 1, TIMING_ORDER.get(ev.get("timing"), 1)) for i, ev in BY_ID.items()}
for _ in range(100):
    _changed = False
    for _i, _ev in BY_ID.items():
        _t = TIMING_ORDER.get(_ev.get("timing"), 1)
        _best = (_ev.get("dayMin") or 1, _t)
        for _f in _ev["conditions"]["flagsRequired"]:
            _cands = []
            for _s, _how in SETTERS.get(_f, [(None, "")]):
                if _s not in BY_ID:
                    _cands.append((1, _t))
                    continue
                _sd, _st = EARLIEST[_s]
                same_scene = FOLLOW_FROM.get(_i) is BY_ID[_s]
                _cands.append((_sd, _t) if same_scene or _st < _t else (_sd + 1, _t))
            _best = max(_best, min(_cands))
        if _best != EARLIEST[_i]:
            EARLIEST[_i] = _best
            _changed = True
    if not _changed:
        break


# ---- 改行（ゲームの Core/Text/Kinsoku.Apply と同じ決まり。2026-12-09） ----
# 句読点などは行の頭に来ない・開きかっこは行の終わりに来ない・句読点のあとの3字は切らずに次の行へ送る。
# かたまりを white-space:nowrap の span で包む（ゲームの <nobr> と同じ）
NOT_AT_LINE_START = ("、。，．,.！？!?‼⁇）)］]｝}」』】〕〉》〙〗’”…‥ー〜～・：；:;"
                     "ぁぃぅぇぉっゃゅょゎゕゖァィゥェォッャュョヮヵヶㇰㇱㇲㇳㇴㇵㇶㇷㇸㇹㇺㇻㇼㇽㇾㇿ々ゝゞヽヾ")
NOT_AT_LINE_END = "（(［[｛{「『【〔〈《〘〖‘“"
BREAK_AFTER = "、。，．,.！？!?‼⁇」』）)"
KEEP_AFTER_BREAK = 3


def kinsoku_units(line):
    """1行（改行なし）を、途中で改行してはいけないかたまりに分ける（Kinsoku.Apply の <nobr> と同じ）。"""
    units = []
    for c in line:
        if units and (c in NOT_AT_LINE_START or units[-1][-1] in NOT_AT_LINE_END):
            units[-1] += c
        else:
            units.append(c)
    grouped = []
    i = 0
    while i < len(units):
        unit = units[i]
        if grouped and grouped[-1][-1] in BREAK_AFTER:
            while len(unit) < KEEP_AFTER_BREAK and unit[-1] not in BREAK_AFTER and i + 1 < len(units):
                i += 1
                unit += units[i]
        grouped.append(unit)
        i += 1
    return grouped


def kinsoku(text):
    """文を、ゲームと同じところでだけ改行される HTML にする（エスケープもする）。選択肢などに使う。"""
    return "<br>".join("".join(e(u) if len(u) == 1 else f'<span class="nb">{e(u)}</span>' for u in kinsoku_units(line))
                       for line in str(text).split("\n"))


# ---- ゲームの会話の欄と同じ改行（2026-12-09 本人「今のゲームのありのままで出して欲しい」） ----
# Assets/UI/Dialogue/DialogueScreen.uss の .dlg-window / .dlg-message / .dlg-face に合わせる（1920x1080 の画面での大きさ）。
# 同じフォント（M PLUS Rounded 1c Medium・40px）で字の幅をはかって、Kinsoku のかたまりを切らずに行を詰める。
# 主人公のセリフは顔のアイコンが出るので、そのぶん狭い。{player} は名前を決めないときの「主人公」で数える
GAME_FONT_PATH = ROOT / "Assets" / "Fonts" / "MPLUSRounded1c-Medium.ttf"
GAME_FONT_SIZE = 40
GAME_WINDOW = 1640                       # 1920 - 左右 140
GAME_TEXT_WIDTH = GAME_WINDOW - 76 - 70  # 左右の余白をのぞいた文の幅 1494
GAME_FACE = 170 + 40                     # 顔のアイコンと、文とのすき間
GAME_TEXT_HEIGHT = 270 - 48 - 36         # 窓の高さから上下の余白をのぞいた高さ 186
GAME_PLAYER_NAME = "主人公"
_GAME_FONT = None


def game_font():
    global _GAME_FONT
    if _GAME_FONT is None:
        from PIL import ImageFont
        _GAME_FONT = ImageFont.truetype(str(GAME_FONT_PATH), GAME_FONT_SIZE)
    return _GAME_FONT


def game_max_lines():
    ascent, descent = game_font().getmetrics()
    return GAME_TEXT_HEIGHT // (ascent + descent)


SAFETY = GAME_FONT_SIZE * 0.3  # Kinsoku.SafetyEm と同じ。ずれで早く折り返されないための余白


def balanced_breaks(units, widths, capacity):
    """Kinsoku.BalancedBreaks と同じ。行数がいちばん少なく、句読点で切れる数がいちばん多く、行の余りの2乗がいちばん小さい切り方。
    いまの折り返し（上から詰める）より句読点で切れる数が増えるときだけ、切る場所（かたまりの番号。その手前で改行）を返す。"""
    n = len(units)
    if n < 2 or max(widths) > capacity:
        return []
    prefix = [0.0]
    for w in widths:
        prefix.append(prefix[-1] + w)
    if prefix[n] <= capacity:
        return []
    greedy, start = [], 0
    for i in range(1, n):
        if prefix[i + 1] - prefix[start] > capacity:
            greedy.append(i)
            start = i
    # ここで切るときの点：文の終わり（。！？）は3、読点などは1、それ以外は0（Kinsoku.BreakScore と同じ）
    punct = lambda b: 3 if units[b - 1][-1] in "。！？!?‼⁇．." else (1 if units[b - 1][-1] in BREAK_AFTER else 0)
    greedy_punct = sum(punct(b) for b in greedy)
    INF = float("inf")
    best = [(INF, 0, 0.0)] * (n + 1)   # (行数, -句読点の数, 余りの2乗)
    best[0] = (0, 0, 0.0)
    frm = [0] * (n + 1)
    for i in range(1, n + 1):
        for j in range(i):
            width = prefix[i] - prefix[j]
            if width > capacity or best[j][0] == INF:
                continue
            last = i == n
            cand = (best[j][0] + 1, best[j][1] - (0 if last else punct(i)),
                    best[j][2] + (0 if last else (capacity - width) ** 2))
            if cand[:2] < best[i][:2] or (cand[:2] == best[i][:2] and cand[2] < best[i][2] - 1e-9):
                best[i], frm[i] = cand, j
    if best[n][0] == INF or best[n][0] > len(greedy) + 1 or -best[n][1] <= greedy_punct:
        return []
    out, i = [], frm[n]
    while i > 0:
        out.insert(0, i)
        i = frm[i]
    return out


def game_lines(text, face=False):
    """ゲームの会話の欄で出る行に分ける（Kinsoku.Apply(text, 幅) と同じ：行数が変わらないなら句読点で改行する）。"""
    width = GAME_TEXT_WIDTH - (GAME_FACE if face else 0)
    font = game_font()
    out = []
    for line in str(text).replace("{player}", GAME_PLAYER_NAME).split("\n"):
        units = kinsoku_units(line)
        widths = [font.getlength(u) for u in units]
        breaks = balanced_breaks(units, widths, width - SAFETY)
        if breaks:
            edges = [0] + breaks + [len(units)]
            out.extend("".join(units[edges[k]:edges[k + 1]]) for k in range(len(edges) - 1))
            continue
        cur = ""
        for unit in units:
            if cur and font.getlength(cur + unit) > width:
                out.append(cur)
                cur = ""
            while font.getlength(unit) > width:  # 1かたまりが1行より長いときは字で切る
                cut = len(unit)
                while cut > 1 and font.getlength(unit[:cut]) > width:
                    cut -= 1
                out.append(unit[:cut])
                unit = unit[cut:]
            cur += unit
        out.append(cur)
    return out


def embed_game_font(page):
    """ゲームの窓の字は、端末に入っている丸い字で出す（ネットからフォントを読まない）。
    2026-12-11：Google Fonts の M PLUS Rounded 1c だと、スマホのアプリで窓の字が出なかった。
    使う字だけをページに埋めこんでも、出たり出なかったりした。行の折り返しは M PLUS の幅で計算してあるが、
    全角の字は幅が同じなので、ほかの丸い字でもずれない"""
    page = page.replace("&family=M+PLUS+Rounded+1c:wght@500;800", "")
    page = page.replace('font-family:"M PLUS Rounded 1c",sans-serif',
                        'font-family:"Hiragino Maru Gothic ProN","Hiragino Sans","Yu Gothic UI","Meiryo",sans-serif')
    assert "M PLUS Rounded" not in page
    return page


def game_window(text, name=None, face=False):
    lines = game_lines(text, face)
    over = len(lines) > game_max_lines()
    body = "".join(f'<span class="gl">{e(l)}</span>' for l in lines)
    plate = f'<span class="gn">{e(name)}</span>' if name else ""
    warn = f'<span class="gover">{len(lines)}行：窓に入るのは{game_max_lines()}行まで</span>' if over else ""
    return (f'<div class="gw{" face" if face else ""}{" over" if over else ""}">{plate}'
            + ('<i class="gface" aria-hidden="true"></i>' if face else "")
            + f'<div class="gt">{body}</div>{warn}</div>')


def ev_link(owner, how=""):
    """前提のイベントを「だれ『最初の一文』（○日目以降）で勝つ」のように、押すと飛べる形で"""
    if owner and owner.startswith("date:"):
        return f'<span class="ref">{e(name_of(owner[5:]))}とのデート{e(how)}</span>'
    if owner not in BY_ID:
        return f'<span class="ref">（どこかの会話）{e(how)}</span>'
    ev = BY_ID[owner]
    return (f'<a class="ref" href="#{e(owner)}"><i class="dot g-{e(group_of(ev))}"></i>{e(who_of(ev))}'
            f'「{e(short(first_text(ev["dialogueId"]), 22))}」<small class="refday">{EARLIEST[owner][0]}日目〜</small></a>'
            f'<span class="how">{e(how)}</span>')


def flag_needs(flag):
    """フラグが立つ条件を読める形で。立つところが複数なら「どれか」"""
    src = SETTERS.get(flag)
    if not src:
        return f'<code>{e(flag)}</code>（立つところが見つからない）'
    items = [ev_link(o, h) for o, h in src]
    return items[0] if len(items) == 1 else "どれか：" + " ／ ".join(items)


def when_text(ev):
    dmin, dmax = ev.get("dayMin"), ev.get("dayMax")
    if dmin and dmax and dmin == dmax:
        text = day_label(dmin) + "だけ"
    else:
        text = day_label(EARLIEST[ev["id"]][0]) + " 以降"
        if dmax:
            text += "・" + day_label(dmax) + " まで"
    if ev.get("weekdays"):
        text += "　" + "・".join(WEEKDAYS[WD.index(w)] for w in ev["weekdays"]) + "曜だけ"
    if ev.get("everyDays", 1) > 1:
        text += f"　{ev['everyDays']}日おき"
    return text


def day_short(ev):
    dmin, dmax = ev.get("dayMin"), ev.get("dayMax")
    d = EARLIEST[ev["id"]][0]
    month, dom = (8, d) if d <= 31 else (9, d - 31)
    fixed = dmin and dmax and dmin == dmax
    return f'<b>{d}日目{"" if fixed else "〜"}</b><small>{month}/{dom}（{WEEKDAYS[(d - 1 + START_WEEKDAY) % 7]}）</small>'


HAND_NAME = {"gu": "グー", "choki": "チョキ", "pa": "パー"}
ABILITY_NAMES = {a["id"]: a["name"] for a in load("abilities.json")}
WEAPON_NAMES = {w["id"]: w["name"] for w in load("weapons.json")}


def train_text(t):
    """経験値（と、あれば他の伸び）を「どの手にいくつ」で書く。手を省くと3つの手すべて、top はいちばん勝った手。"""
    hand = t.get("hand")
    if hand is None:
        who = "グー・チョキ・パー それぞれ"
    elif hand == "top":
        who = "いちばん多く勝った手"
    else:
        who = HAND_NAME.get(hand, hand)
    parts = []
    if t.get("exp"):
        parts.append(f"経験値 +{t['exp']}")
    for key, label in (("cost", "メモリ"), ("critical", "会心"), ("attack", "攻撃"), ("haste", "先手")):
        if t.get(key):
            parts.append(f"{label} +{t[key]}")
    return f"<b>{e(who)}</b>：" + "・".join(parts) if parts else ""


def effects_list(fx, self_id=None):
    if not fx:
        return []
    out = []
    for hid, v in (fx.get("affection") or {}).items():
        out.append(f"{e(name_of(hid))}の好感度 {v:+d}")
    if fx.get("unlockAffectionMeter"):
        out.append(f"{e(name_of(fx['unlockAffectionMeter']))}の好感度メーターが見えるようになる")
    if fx.get("stamina"):
        out.append(f"体力 <b>{fx['stamina']:+d}</b>")
    train = fx.get("train") or []
    for t in (train if isinstance(train, list) else [train]):
        tt = train_text(t)
        if tt:
            out.append(tt)
    for g in fx.get("grantAbilities") or []:
        out.append("チャームをもらう：<b>" + e(ABILITY_NAMES.get(g, g)) + "</b>")
    for g in fx.get("grantWeapons") or []:
        out.append("アーツをもらう：<b>" + e(WEAPON_NAMES.get(g, g)) + "</b>")
    nexts = []
    for f in fx.get("setFlags") or []:
        for u in USERS.get(f, []):
            if u != self_id and u not in nexts:
                nexts.append(u)
    if nexts:
        out.append("次につながる：" + " ／ ".join(ev_link(u) for u in nexts))
    return out


MINIGAMES = {m["id"]: m for m in json.loads((ROOT / "Assets/StreamingAssets/Data/minigames.json").read_text(encoding="utf-8"))}
def PIECE_NAME(m, i):
    return name_of(m["pieces"][i]["character"])


RANK_OF_FLAG = {r["flag"]: (m, r) for m in MINIGAMES.values() for r in m["ranks"] if r.get("flag")}


def node_cond(n):
    parts = []
    for f in n.get("flagsRequired") or []:
        if f in RANK_OF_FLAG:
            m, r = RANK_OF_FLAG[f]
            parts.append(f'{e(m["name"])}で {e(PIECE_NAME(m, r["minPiece"]))}まで作れたら（{e(r["id"].upper())}）')
            continue
        parts.append("このあとなら " + flag_needs(f))
    for f in n.get("flagsForbidden") or []:
        parts.append("このあとでなければ " + flag_needs(f))
    return ('<div class="ncond">' + "<br>".join(parts) + "</div>") if parts else ""


def render_dialogue(did, label=None, self_id=None):
    d = DIALOGUES.get(did)
    if d is None:
        return f'<p class="miss">会話 {e(did)} が見つからない</p>'
    targets = {n.get("next") for n in d["nodes"]} | {c.get("next") for n in d["nodes"] for c in (n.get("choices") or [])}
    rows = []
    for n in d["nodes"]:
        if n.get("background"):
            rows.append(f'<div class="scene">場面：{e(place_of(n["background"]))}</div>')
        rows.append(node_cond(n))
        anchor = f'<span class="nid">{e(n["id"])}</span>' if n["id"] in targets else ""
        lk = f' data-k="{e(did)}:{e(n["id"])}"'
        pen = '<button class="pen" type="button" aria-label="この行にメモ" hidden>✎</button>'
        call = '<span class="tag">LIME の通話</span>' if n.get("call") else ""
        sp = n.get("speaker")
        if sp:
            expr = n.get("expression")
            ex = f'<span class="expr">{e(EXPRESSIONS.get(expr, expr))}</span>' if expr else ""
            rows.append(f'<div class="gmsg"{lk}>{anchor}{pen}<div class="gmeta">{call}{ex}</div>'
                        + game_window(n["text"], name_of(sp), face=(sp == "player")) + '</div>')
        elif n.get("notice"):
            rows.append(f'<div class="gmsg notice"{lk}>{anchor}{pen}<div class="gmeta">{call}<span class="tag">お知らせ（ピンポーン）</span></div>'
                        + game_window("（" + n["text"] + "）") + '</div>')
        elif n.get("text"):
            rows.append(f'<div class="gmsg"{lk}>{anchor}{pen}<div class="gmeta">{call}</div>' + game_window(n["text"]) + '</div>')
        elif n.get("timePass"):
            _tp = n["timePass"]
            _tpm = {"yawn": "ロゴの左であくび", "crash": "走ってきてロゴにぶつかって転ぶ", "pull": "縄でロゴを引っぱる", "tail": "ロゴの横でしっぽをふる",
                    "bite": "ロゴの端の字をかじる"}.get(_tp, "動きはおまかせ") if isinstance(_tp, str) else "動きはおまかせ"
            rows.append(f'<div class="gmsg"{lk}>{anchor}{pen}<div class="gmeta"><span class="tag">時間の経過（白い枠の中で、ちびすずがロゴにからむ：{_tpm}）</span></div>'
                        + game_window("・・・・・・") + '</div>')
        if n.get("minigame"):
            m = MINIGAMES.get(n["minigame"], {"name": n["minigame"], "ranks": []})
            chain = " → ".join(name_of(p["character"]) for p in m.get("pieces", []))
            rows.append(f'<div class="scene">ミニゲーム「{e(m["name"])}」を遊ぶ（{e(chain)}。どこまで作れたかで景品と次の一言が変わる）</div>')
        if n.get("choices"):
            items = []
            for c in n["choices"]:
                fx = effects_list(c.get("effects"), self_id)
                items.append(f'<li><span class="pick">{kinsoku(c["text"])}</span>'
                             + (f' <span class="jump">→ {e(c["next"])}</span>' if c.get("next") else "")
                             + (f'<span class="fx">{"・".join(fx)}</span>' if fx else "") + "</li>")
            rows.append('<ul class="choices">' + "".join(items) + "</ul>")
        if n.get("next"):
            rows.append(f'<div class="scene">→ {e(n["next"])} へ飛ぶ</div>')
    head = f'<div class="dhead">{e(label) if label else "会話"}<code>{e(did)}</code></div>'
    return '<div class="dlg">' + head + "".join(rows) + "</div>"


def search_text(dids):
    parts = []
    for did in dids:
        for n in DIALOGUES.get(did, {}).get("nodes", []):
            parts.append(n.get("text", ""))
            parts.append(name_of(n["speaker"]) if n.get("speaker") else "")
    return " ".join(parts)


def conds_html(rows):
    return '<dl class="conds">' + "".join(f"<dt>{k}</dt><dd>{v}</dd>" for k, v in rows if v) + "</dl>"


# 一覧に出すタイトル（ページ用。ゲームには出ない）。2026-12-09 本人「タイトルつけて欲しい」
TITLES = json.loads((Path(__file__).resolve().parent / "titles.json").read_text(encoding="utf-8"))


def sig_of(*parts):
    """中身の印。確認のチェックを付けたあとに中身が変わったら、ページで知らせる"""
    return hashlib.sha1(json.dumps(parts, ensure_ascii=False, sort_keys=True).encode("utf-8")).hexdigest()[:12]


def row_html(anchor, g, who, tlabel, day_html, title, place, aff, search, body, sig):
    return (f'<details class="ev" id="{e(anchor)}" data-g="{e(g)}" data-t="{e(tlabel)}" data-s="{e(title + " " + search)}" data-sig="{e(sig)}">'
            f'<summary><button class="chk" type="button" role="checkbox" aria-checked="false" aria-label="確認した" hidden></button>'
            f'<span class="day">{day_html}</span><span class="tm tm-{e(tlabel)}">{e(tlabel)}</span>'
            f'<span class="who-chip g-{e(g)}">{e(who)}</span><span class="ttl">{e(title)}</span>'
            f'<span class="pl">{e(place)}</span><span class="af">{e(aff)}</span><span class="mc" hidden></span></summary>'
            f'<div class="open g-line-{e(g)}">{body}<div class="memo" hidden><div class="mlist"></div>'
            f'<button class="mbtn" type="button">✎ このイベントにメモ</button></div>'
            f'<div class="cwrap"><button class="cbtn" type="button">▲ このイベントを閉じる</button></div></div></details>')


def render_event(ev):
    g = group_of(ev)
    timing = ev.get("timing")
    tlabel, tnote = TIMINGS.get(timing, (timing, ""))
    if ev["id"] in FOLLOW_FROM:
        parent = FOLLOW_FROM[ev["id"]]
        tlabel = TIMINGS[parent.get("timing")][0]
        tnote = f'「{TITLES.get(parent["id"], parent["id"])}」の会話直後、条件に合うとその場で勝負'
    if timing == "date":
        tnote = "その子をデートに誘ったとき（LIME の電話）" if not ev.get("place") else "その子とのデートの行き先で"
        if ev.get("type") == "dateSub":
            tnote = ("デートの小さいイベント（ルートの話が無い日に、出せるものから1つ。1週間に4回まで・くりこしあり）"
                     + ("。この行き先でだけ" if ev.get("place") else "。行き先はどこでも"))
    cond = ev.get("conditions") or {}
    who = who_of(ev)
    kind = {"romance": "恋愛", "story": "物語", "training": "トレーニング", "dateSub": "デートの小さいイベント"}.get(ev["type"], ev["type"])
    rows = [("だれの", f'<span class="who-chip g-{e(g)}">{e(who)}</span>' + (f"（{e(kind)}）" if ev.get("heroine") else "")),
            ("いつ", e(when_text(ev))),
            ("きっかけ", f'<span class="tm tm-{e(tlabel)}">{e(tlabel)}</span> {e(tnote)}'),
            ("どこ", e(place_of(ev["place"])) if ev.get("place") else ("どこでも" if timing is None else ""))]
    if cond.get("affectionMin") is not None:
        rows.append(("好感度", f"{e(name_of(ev.get('heroine')))}の好感度が <b>{cond['affectionMin']}</b> 以上"))
    # プロローグで立つフラグ（tutorial_done など）は、2日目からはいつも立っているので書かない
    pre = [flag_needs(f) for f in cond.get("flagsRequired") or []
           if ev["id"] == "ev_prologue" or [o for o, _ in SETTERS.get(f, [])] != ["ev_prologue"]]
    if pre:
        rows.append(("前提", "<br>".join("・" + p + " のあと" for p in pre)))
    once, block = False, []
    for f in cond.get("flagsForbidden") or []:
        if any(o == ev["id"] for o, _ in SETTERS.get(f, [])):
            once = True
            others = [(o, h) for o, h in SETTERS[f] if o != ev["id"]]
            if others:
                block.append(" ／ ".join(ev_link(o, h) for o, h in others))
            continue
        block.append(flag_needs(f))
    if block:
        rows.append(("起きない", "<br>".join("・" + b + " のあと" for b in block)))
    foes = ev.get("battles") or ([ev["battle"]] if ev.get("battle") else [])
    if foes:
        rows.append(("バトル", e(" → ".join(ENEMIES.get(f, f) for f in foes))
                     + (' <b class="red">負けたらゲームオーバー</b>' if ev.get("gameOverOnLose") else "")))
    if ev.get("battlePool"):
        rows.append(("バトル", "だれか1人：" + e("・".join(ENEMIES.get(f, f) for f in ev["battlePool"]))))
    if ev.get("playAs"):
        rows.append(("操作", e(ENEMIES.get(ev["playAs"], ev["playAs"])) + " で戦う"))
    for key, label in (("effects", "結果"), ("onWin", "勝ったら"), ("onLose", "負けたら")):
        fx = effects_list(ev.get(key), ev["id"])
        if fx:
            rows.append((label, "<br>".join(fx)))
    extra = ["何度でも起きる" if ev.get("repeatable") else ("1回だけ" if once else "")]
    if ev.get("endsDay"):
        extra.append("その日の行動を使い切る")
    rows.append(("ほか", e("・".join(x for x in extra if x))))
    pool = ev.get("dialoguePool") or []
    dids = (pool or [ev["dialogueId"]]) + [ev[k] for k in ("winDialogueId", "loseDialogueId") if ev.get(k)]
    if pool:
        body = "".join(render_dialogue(d, f"ランダム（{i}/{len(pool)}）", ev["id"]) for i, d in enumerate(pool, 1))
    else:
        body = render_dialogue(ev["dialogueId"], None, ev["id"]) if ev["dialogueId"] else ""
    if ev.get("winDialogueId"):
        body += render_dialogue(ev["winDialogueId"], "勝ったとき", ev["id"])
    if ev.get("loseDialogueId"):
        body += render_dialogue(ev["loseDialogueId"], "負けたとき", ev["id"])
    flags = (cond.get("flagsRequired") or []) + (cond.get("flagsForbidden") or [])
    raw = f'<p class="raw">データ：<code>{e(ev["id"])}</code>' + (
        "　フラグ " + " ".join(f"<code>{e(f)}</code>" for f in flags) if flags else "") + "</p>"
    aff = f"♥{cond['affectionMin']}" if cond.get("affectionMin") is not None else ""
    place = place_of(ev["place"]) if ev.get("place") else ("どこでも" if timing is None else "")
    title = TITLES.get(ev["id"]) or (first_text(ev["dialogueId"]) if ev["dialogueId"] else place + "でバトル（会話なし）")
    return row_html(ev["id"], g, who, tlabel, day_short(ev), title, place, aff,
                    ev["id"] + " " + search_text(dids), conds_html(rows) + body + raw,
                    sig_of(ev, [DIALOGUES.get(d) for d in dids]))


def render_date(dt):
    h = dt["heroine"]
    rows = [("だれの", f'<span class="who-chip g-{e(h)}">{e(name_of(h))}</span>（デート）'),
            ("いつ", "いつでも（前提がそろってから）"),
            ("きっかけ", '<span class="tm tm-デート">デート</span> LIME でデートに誘ったとき（行動を1回使う）')]
    if dt.get("requiredFlags"):
        rows.append(("前提", "<br>".join("・" + flag_needs(f) + " のあと" for f in dt["requiredFlags"])))
    if dt.get("forbiddenFlags"):
        rows.append(("起きない", "<br>".join("・" + flag_needs(f) + " のあと" for f in dt["forbiddenFlags"])))
    rows.append(("行き先", "<br>".join(f"{e(place_of(s['place']))}：好感度 +{s.get('affection', 0)}・経験値 {s.get('exp', 0)}（グー・チョキ・パーにばらけて入る）・体力 {s.get('stamina', 10):+d}"
                                     for s in dt["spots"])))
    rows.append(("ほか", "その子と行き先のデートのイベントがあれば、こちらより先にそれが起きる。"
                         "その次に、デートの小さいイベント（1週間に4回まで・くりこしあり）。どれも無ければ、会話なしのふつうのデート"))
    body = render_dialogue(dt["callDialogueId"], "誘う電話")
    dids = [dt["callDialogueId"]]
    for s in dt["spots"]:
        if s.get("dialogueId"):
            body += render_dialogue(s["dialogueId"], place_of(s["place"]))
            dids.append(s["dialogueId"])
    return row_html("date_" + h, "dates", name_of(h), "デート", "<b>いつでも</b>", name_of(h) + "とのふつうのデート",
                    "", "", search_text(dids), conds_html(rows) + body, sig_of(dt, [DIALOGUES.get(d) for d in dids]))


def render_epilogue(did):
    flag = EPILOGUES[did].split("（")[0]
    rest = "（" + EPILOGUES[did].split("（", 1)[1] if "（" in EPILOGUES[did] else ""
    rows = [("いつ", "夏休みが終わったあと（エピローグ）"), ("流す条件", flag_needs(flag) + " のあと" + e(rest)),
            ("ほか", "エピローグの仕組みはまだ無い。会話だけ先に書いてある")]
    return row_html(did, "epilogue", "エピローグ", "エピローグ", "<b>夏のあと</b>", TITLES.get(did) or first_text(did), "", "",
                    did + " " + search_text([did]), conds_html(rows) + render_dialogue(did), sig_of(EPILOGUES[did], DIALOGUES.get(did)))


PERIODS = [(1, 7, "1週目"), (8, 14, "2週目"), (15, 21, "3週目"), (22, 28, "4週目"), (29, 35, "5週目"),
           (36, 42, "6週目"), (43, 49, "7週目"), (50, 56, "8週目"), (57, 60, "最後の週")]


def period_of(day):
    for lo, hi, label in PERIODS:
        if lo <= day <= hi:
            return lo, hi, label
    return PERIODS[-1]


def main():
    # 起きる順（いちばん早い日 → 朝・行動・夜 → events.json の順）に並べて、週ごとに区切る
    order = sorted(EVENTS, key=lambda ev: (EARLIEST[ev["id"]], EVENTS.index(ev)))
    sections = []
    counts = {g: 0 for g, _ in GROUPS}
    current = None
    for ev in order:
        lo, hi, label = period_of(EARLIEST[ev["id"]][0])
        if current != label:
            m1, d1 = (8, lo) if lo <= 31 else (9, lo - 31)
            m2, d2 = (8, hi) if hi <= 31 else (9, hi - 31)
            sections.append((f"{label}<small>{lo}〜{hi}日目（{m1}/{d1}〜{m2}/{d2}）</small>", []))
            current = label
        sections[-1][1].append(render_event(ev))
        counts[group_of(ev)] += 1
    sections.append(("デート<small>いつでも</small>", [render_date(dt) for dt in DATES]))
    counts["dates"] = len(DATES)
    eps = [render_epilogue(did) for did in EPILOGUES if did in DIALOGUES]
    sections.append(("エピローグ<small>夏のあと</small>", eps))
    counts["epilogue"] = len(eps)
    chips = '<button class="chip on" data-f="all">すべて</button>' + "".join(
        f'<button class="chip" data-f="{g}"><i class="dot g-{g}"></i>{e(label)}<span>{counts[g]}</span></button>'
        for g, label in GROUPS if counts[g])
    tchips = '<button class="chip on" data-t="all">すべて</button>' + "".join(
        f'<button class="chip" data-t="{t}">{t}</button>' for t in ("強制①", "行動", "強制②", "デート", "エピローグ"))
    body = "".join(f'<section class="grp"><h2>{title}</h2>{"".join(items)}</section>' for title, items in sections if items)
    lines = sum(len(d["nodes"]) for d in DIALOGUES.values())
    page = TEMPLATE.replace("%CHIPS%", chips).replace("%TCHIPS%", tchips).replace("%SECTIONS%", body) \
        .replace("%NEV%", str(len(EVENTS))).replace("%NDLG%", str(len(DIALOGUES))).replace("%NLINES%", str(lines))
    missing = [ev["id"] for ev in EVENTS if ev["id"] not in TITLES] + [d for d in EPILOGUES if d not in TITLES]
    if missing:
        print("タイトルが無い（titles.json に足す）:", " ".join(missing))
    page = embed_game_font(page)
    OUT.write_text(page, encoding="utf-8")
    print("wrote", OUT.relative_to(ROOT), f"{len(page) // 1024} KB")


TEMPLATE = """<title>ジャンブレ！イベント台本</title>
<meta name="claude:search" content="恋愛アドベンチャーゲームのイベント台本を、キャラごとのタブで読めるページ。ゲーム画面のような会話の窓でセリフを流し読みし、行ごと・イベントごとにメモを書いたり確認のチェックを付けたりできる。シナリオの台本ビューア。">
<meta name="claude:viewport-fit-sides" content="cover">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link href="https://fonts.googleapis.com/css2?family=Zen+Kaku+Gothic+New:wght@400;700;900&family=M+PLUS+Rounded+1c:wght@500;800&display=swap" rel="stylesheet">
<style>
/* VOICE work: 台本の資料
   IDEA 年表：1イベント1行の香盤表。押すとその行の下に条件と台本が開く
   PICTURE 週ごとの年表そのもの。日にち・きっかけ・だれ・最初の一文が1行にそろう
   COLOUR 白地、墨の黒、じゃんけんの赤、ヒロインごとの色
   TYPE Zen Kaku Gothic New 900 の見出し + 同 400 の本文
   LAYOUT PC は1行に6列、スマホは2段。開くと条件の札、その下に吹き出しの会話 */
:root{color-scheme:light dark;--bg:light-dark(#ffffff,#121212);--ink:light-dark(#141414,#ececec);--mute:light-dark(#6b6b6b,#9a9a9a);--rule:light-dark(#e4e4e4,#2c2c2c);--panel:light-dark(#f5f4f0,#1c1c1c);--red:light-dark(#d6281f,#ff6a5e);--blue:light-dark(#3b4bd6,#8a96ff);--green:light-dark(#2e8b57,#5fcf8e)}
:root[data-theme=light]{color-scheme:light}:root[data-theme=dark]{color-scheme:dark}
*{box-sizing:border-box;min-width:0}
body{background:var(--bg);color:var(--ink);font:15px/1.65 "Zen Kaku Gothic New","Hiragino Sans","Noto Sans JP",sans-serif;margin:0;overflow-x:clip}
.band{padding-left:max(5vw,16px,env(safe-area-inset-left,0px));padding-right:max(5vw,16px,env(safe-area-inset-right,0px))}
.top{padding-block:28px 12px;max-width:1240px;margin:0 auto}
h1{font-weight:900;font-size:clamp(30px,5vw,44px);line-height:1.1;letter-spacing:-.02em;margin:0 0 6px}
h1 b{color:var(--red)}
.lead{color:var(--mute);margin:0;font-size:14px}
.bar{position:sticky;top:env(safe-area-inset-top,0px);z-index:5;background:var(--bg);border-bottom:1px solid var(--rule);padding-block:8px}
body::before{content:"";position:fixed;inset:0 0 auto 0;height:env(safe-area-inset-top,0px);background:var(--bg);z-index:6}
.bar .in{max-width:1240px;margin:0 auto;display:flex;flex-wrap:wrap;gap:6px;align-items:center}
.bar .in+.in{margin-top:6px}
.chip{font:inherit;font-size:13px;border:1px solid var(--rule);background:var(--bg);color:var(--ink);border-radius:999px;padding:4px 11px;cursor:pointer;min-height:32px;display:inline-flex;align-items:center;gap:5px;white-space:nowrap;flex:none}
.chip span{color:var(--mute);font-size:12px}
.chip.on{background:var(--ink);color:var(--bg);border-color:var(--ink)}
.chip.on span{color:inherit;opacity:.7}
.dot{display:inline-block;width:9px;height:9px;border-radius:2px;flex:none}
#q{font:inherit;font-size:16px;border:1px solid var(--rule);border-radius:8px;padding:5px 10px;background:var(--bg);color:var(--ink);flex:1 1 200px;min-height:34px}
.btn{white-space:nowrap;flex:none;font:inherit;font-size:13px;border:0;background:none;color:var(--mute);cursor:pointer;text-decoration:underline;padding:4px 6px}
.legend{max-width:1240px;margin:0 auto;padding-block:12px 0;font-size:13px;color:var(--mute);display:flex;flex-wrap:wrap;gap:4px 18px}
.legend b{color:var(--ink)}
main{max-width:1240px;margin:0 auto;padding-bottom:64px}
.grp h2{font-weight:900;font-size:20px;margin:28px 0 0;padding-bottom:4px;border-bottom:2px solid var(--ink);display:flex;gap:12px;align-items:baseline}
.grp h2 small{font-size:13px;font-weight:700;color:var(--mute)}
.ev{border-bottom:1px solid var(--rule)}
.ev summary{list-style:none;display:grid;grid-template-columns:28px 5.2em 4.4em 6.2em minmax(0,1fr) 9.5em 3.2em;gap:10px;align-items:center;padding:7px 8px;cursor:pointer}
.ev summary::-webkit-details-marker{display:none}
.chk{width:26px;height:26px;border:2px solid var(--mute);border-radius:6px;background:none;padding:0;cursor:pointer;display:grid;place-items:center;font:inherit;color:#fff}
.chk[hidden]{display:block;visibility:hidden}
.chk[aria-checked=true]{background:var(--green);border-color:var(--green)}
.chk[aria-checked=true]::after{content:"✓";font-weight:900;font-size:15px;line-height:1}
.chk.stale{background:none;border-color:#d98a00}.chk.stale::after{content:"!";color:#d98a00}
.chk:focus-visible{outline:2px solid var(--blue);outline-offset:2px}
.ev.done .ttl{color:var(--mute)}
#chkBar{font-size:13px;color:var(--mute)}
#chkBar[hidden]{display:none}
#chkCount{font-weight:700;color:var(--ink)}
.ev summary:hover,.ev[open] summary{background:var(--panel)}
.day{line-height:1.25;font-variant-numeric:tabular-nums}
.day b{font-weight:900;display:block;white-space:nowrap}
.day small{font-size:11px;color:var(--mute);white-space:nowrap}
.ttl{white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.ev[open] .ttl{white-space:normal;font-weight:700}
.pl,.af{font-size:13px;color:var(--mute);white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.af{color:var(--red);font-weight:700}
.tm{font-size:12px;font-weight:700;border:1.5px solid currentColor;border-radius:4px;padding:0 5px;white-space:nowrap;justify-self:start}
.tm-強制①{color:var(--red)}.tm-強制②{color:var(--blue)}.tm-行動{color:var(--green)}.tm-デート{color:#c4456b}.tm-エピローグ{color:var(--mute)}
.who-chip{font-size:12px;font-weight:700;border-radius:4px;padding:1px 7px;color:#fff;white-space:nowrap;justify-self:start;overflow:hidden;text-overflow:ellipsis;max-width:100%}
.g-main{background:#3a3a3a}.g-aki{background:#5a7d2a}.g-shal{background:#c2563e}.g-edgar{background:#4a9a8f}.g-fly{background:#6b5b95}.g-wafuwafu{background:#8a6a3f}.g-player{background:#2e8b57}.g-ribbon{background:#d2457f}.g-nana{background:#c98a00}.g-mea{background:#9b4fc0}.g-inoue{background:#2f6fb8}.g-run{background:#e0601b}.g-training{background:#2e8b57}.g-dates{background:#c4456b}.g-epilogue{background:#6d6d6d}
.open{border-left:4px solid var(--ink);margin:0 0 14px 8px;padding:10px 4px 4px 18px}
.g-line-ribbon{border-color:#d2457f}.g-line-nana{border-color:#c98a00}.g-line-mea{border-color:#9b4fc0}.g-line-inoue{border-color:#2f6fb8}.g-line-run{border-color:#e0601b}.g-line-main{border-color:#3a3a3a}.g-line-aki{border-color:#5a7d2a}.g-line-shal{border-color:#c2563e}.g-line-edgar{border-color:#4a9a8f}.g-line-fly{border-color:#6b5b95}.g-line-wafuwafu{border-color:#8a6a3f}.g-line-player{border-color:#2e8b57}.g-line-dates{border-color:#c4456b}.g-line-epilogue{border-color:#6d6d6d}
.conds{display:grid;grid-template-columns:max-content minmax(0,1fr);gap:5px 14px;margin:0 0 14px;padding:12px 14px;background:var(--panel);border-radius:8px;font-size:14px}
.conds dt{color:var(--mute);font-size:13px;white-space:nowrap}
.conds dd{margin:0}
.red{color:var(--red)}
a.ref{color:var(--ink);text-decoration:underline;text-decoration-color:color-mix(in srgb,var(--ink) 30%,transparent);text-underline-offset:3px}
a.ref .dot{margin-right:4px;vertical-align:0}
.how{color:var(--red);font-weight:700}
.refday{font-size:11px;color:var(--mute);margin-left:3px;text-decoration:none;display:inline-block}
.dlg+.dlg{margin-top:14px;padding-top:10px;border-top:1px dashed var(--rule)}
.dhead{font-size:13px;font-weight:700;color:var(--mute);margin-bottom:4px;display:flex;gap:8px;align-items:baseline}
.dhead code,.raw code,.nid{font-family:ui-monospace,Menlo,monospace;font-size:11.5px;color:var(--mute)}
.msg{display:grid;grid-template-columns:6em minmax(0,1fr);gap:10px;margin:6px 0;position:relative}
.msg b{font-size:13px;text-align:right;padding-top:6px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.nb{white-space:nowrap}
.gmsg{position:relative;margin:10px 0 6px}
.gmsg.notice .gt{color:#5fd068}
.gmsg .nid{position:absolute;right:0;top:-2px;margin:0}
.gmeta{font-size:11px;color:var(--mute);min-height:12px}
.gw{--u:var(--gu,calc(min(100vw - 80px,1100px) / 1640));position:relative;display:flex;box-sizing:border-box;min-height:calc(var(--u) * 270);margin-top:calc(var(--u) * 34);
 padding:calc(var(--u) * 48) calc(var(--u) * 70) calc(var(--u) * 36) calc(var(--u) * 76);background:#15141b;color:#fff4dc;
 border:2px solid #000;border-radius:3px;box-shadow:3px 3px 0 rgba(0,0,0,.3)}
.gt{font-family:"M PLUS Rounded 1c",sans-serif;font-weight:500;font-size:calc(var(--u) * 40);line-height:calc(var(--u) * 56)}
.gl{display:block;white-space:nowrap}
.gface{flex:none;width:calc(var(--u) * 170);height:calc(var(--u) * 170);margin-right:calc(var(--u) * 40);border-radius:50%;background:#28253a;border:2px solid #fff4dc;box-sizing:border-box}
.gn{position:absolute;left:calc(var(--u) * 56);top:calc(var(--u) * -34);background:#fff4dc;color:#15141b;font-family:"M PLUS Rounded 1c",sans-serif;font-weight:800;
 font-size:calc(var(--u) * 34);line-height:calc(var(--u) * 62);padding:0 calc(var(--u) * 40) 0 calc(var(--u) * 44);white-space:nowrap}
.gw.over{outline:3px solid var(--red);outline-offset:2px}
.gover{position:absolute;right:6px;bottom:3px;font-size:11px;font-weight:700;color:#ff9a8a}

.msg p{margin:0;line-break:strict;background:var(--panel);border-radius:4px 14px 14px 14px;padding:6px 12px}
.expr{font-size:11px;color:var(--mute);margin-left:8px;white-space:nowrap}
.nar{color:var(--mute);font-size:14px;margin:10px 0 10px 7em}
.scene{font-size:12px;color:var(--mute);margin:12px 0 4px 7em;border-left:3px solid var(--rule);padding-left:8px}
.ncond{font-size:12px;color:var(--red);margin:8px 0 2px 7em}
.ncond a.ref{font-size:12px}
.tag{font-size:11px;border:1px solid var(--rule);border-radius:4px;padding:0 5px;margin-right:6px;color:var(--mute)}
.choices{margin:6px 0 10px 7em;padding:8px 12px;list-style:none;border:1.5px solid var(--red);border-radius:8px}
.choices li{padding-block:3px}
.pick{font-weight:700}.pick::before{content:"▶ ";color:var(--red)}
.jump{font-size:11px;color:var(--red);font-family:ui-monospace,Menlo,monospace}
.fx{display:block;font-size:13px;color:var(--mute);margin-left:1.2em}
.nid{display:block;margin-left:7em}
.msg .nid{position:absolute;left:0;top:-14px;margin:0}
.raw{font-size:12px;color:var(--mute);margin:14px 0 0}
.miss{color:var(--red)}
.empty{color:var(--mute);padding:40px 0}
.ev.flash summary{outline:2px solid var(--red)}
.pen{position:absolute;right:0;bottom:-6px;z-index:1;width:34px;height:34px;border:1px solid var(--rule);border-radius:50%;background:var(--bg);color:var(--mute);font-size:16px;cursor:pointer;padding:0}
.pen[hidden]{display:none}
.mc{position:absolute;right:8px;top:-7px;font-size:11px;font-weight:700;color:#fff;background:#d98a00;border-radius:999px;padding:0 7px;white-space:nowrap;line-height:18px}
.mc[hidden]{display:none}
.ev summary{position:relative}
.memo{margin:16px 0 4px;padding-top:10px;border-top:1px dashed var(--rule)}
.memo[hidden]{display:none}
.cwrap{display:flex;justify-content:flex-end;margin:12px 0 4px}
.cbtn{font:inherit;font-size:14px;font-weight:700;border:1px solid var(--ink);border-radius:8px;background:var(--panel);color:var(--ink);padding:8px 16px;cursor:pointer;min-height:40px}
.mbtn{font:inherit;font-size:14px;border:1px solid var(--rule);border-radius:8px;background:var(--panel);color:var(--ink);padding:8px 14px;cursor:pointer;min-height:40px}
.note{background:#fff6dd;color:#3a2c00;border-left:4px solid #d98a00;border-radius:6px;padding:7px 10px;margin:6px 0;font-size:14px;display:flex;gap:8px;align-items:flex-start}
.note.inline{margin-top:12px}
.note .nt{flex:1;min-width:0;white-space:pre-wrap;overflow-wrap:anywhere}
.note .nq{display:block;font-size:12px;color:#7a6a3a;margin-bottom:2px}
.note .nr{display:block;font-size:13px;color:#245c2e;margin-top:4px}
.note.done{background:var(--panel);color:var(--mute);border-left-color:var(--green)}
.note.done .nt{text-decoration:line-through}
.note.done .nr{text-decoration:none}
.note .nx{flex:none;font:inherit;font-size:12px;border:1px solid #d9b45a;background:none;color:#7a5a00;border-radius:6px;padding:4px 8px;cursor:pointer;min-height:32px}
.comp{margin:12px 0 10px;display:grid;gap:6px}
.comp textarea{font:inherit;font-size:16px;line-height:1.5;border:1.5px solid #d98a00;border-radius:8px;padding:8px 10px;background:var(--bg);color:var(--ink);min-height:84px;resize:vertical;width:100%;box-sizing:border-box}
.comp .cb{display:flex;gap:8px;align-items:center;flex-wrap:wrap}
.comp .cb button{font:inherit;font-size:14px;border-radius:8px;padding:7px 16px;cursor:pointer;min-height:40px;border:1px solid var(--rule);background:var(--bg);color:var(--ink)}
.comp .cb .save{background:#d98a00;border-color:#d98a00;color:#fff;font-weight:700}
.comp .cq{font-size:12px;color:var(--mute)}
@media (prefers-color-scheme: dark){:root:not([data-theme="light"]) .note:not(.done){background:#3a2f12;color:#f3e6c2}:root:not([data-theme="light"]) .note .nq{color:#c9b47a}:root:not([data-theme="light"]) .note .nr{color:#8fd19a}:root:not([data-theme="light"]) .note .nx{color:#f0d28a}}
@media(max-width:760px){
 .ev summary{grid-template-columns:28px 4.6em auto auto minmax(0,1fr);row-gap:2px}
 .chk{grid-row:1/span 2}
 .ttl{grid-column:3/-1;grid-row:2}
 .pl{grid-column:5;grid-row:1;justify-self:end;max-width:100%;min-width:0}
 .af{display:none}
 .open{margin-left:0;padding-left:12px}
 .msg{grid-template-columns:minmax(0,1fr);gap:0}.msg b{text-align:left;padding:0}
 .nar,.scene,.choices,.ncond,.nid{margin-left:0}
 .conds{grid-template-columns:minmax(0,1fr);gap:0}.conds dd{margin-bottom:6px}
 .bar .in{flex-wrap:nowrap;overflow-x:auto;scrollbar-width:none}
}
</style>

<div class="band"><div class="top">
<h1>ジャンブレ！<b>イベント台本</b></h1>
<p class="lead">イベント %NEV% 個・会話 %NDLG% 本・セリフ %NLINES% 行。ゲームのデータ（events.json・dates.json・dialogues）から作った一覧。起きる順に並べてある。</p>
</div></div>
<div class="bar band"><div class="in">%CHIPS%</div><div class="in">%TCHIPS%</div><div class="in"><input id="q" type="search" placeholder="セリフ・名前・id で探す"><button class="btn" id="openAll">すべて開く</button><button class="btn" id="closeAll">すべて閉じる</button></div><div class="in" id="chkBar" hidden><button class="chip" id="onlyTodo" aria-pressed="false">未確認だけ</button><span id="chkCount"></span><span id="chkNote"></span><button class="chip" id="onlyMemo" aria-pressed="false" hidden>メモのあるイベント <span id="memoCount">0</span></button></div></div>
<div class="band"><div class="legend">
<span><b>強制①</b> 朝、行動の前</span><span><b>行動</b> その場所を行き先に選んだとき</span><span><b>強制②</b> 夜、行動のあと</span><span><b>デート</b> LIME で誘ったとき・行き先で</span>
<span><b>○日目〜</b> いちばん早く起きる日（日にちの条件と、前提のイベントの順から。好感度は見ていないので、ヒロインの後のほうは実際にはもっと遅い）</span>
<span><b>メモ</b> セリフの右下の ✎ か、イベントのいちばん下の「このイベントにメモ」から書く（キーボードのマイクで話してもいい）。チャットで「メモ見て」と送ると、まとめて直す。直したものは線で消えて、返事が付く</span>
<span><b>前提</b>の下線の付いたイベントを押すと、そのイベントへ飛ぶ</span>
<span><b>会話の窓</b> ゲームの会話の欄と同じ形・同じ字の大きさの比率で、ゲームと同じところで改行（主人公のセリフは顔が出るぶん狭い。名前は「主人公」で数える）。赤いふちは窓に入りきらない長さ。スマホは横向きにすると読みやすい</span>
</div></div>
<main class="band">%SECTIONS%<p class="empty" id="none" hidden>当てはまるイベントがありません。</p></main>
<script>
{
const st={g:"all",t:"all",q:"",todo:false,memo:false};
const evs=[...document.querySelectorAll(".ev")];
const grps=[...document.querySelectorAll(".grp")];
function apply(){
  const q=st.q.trim();let n=0;
  for(const a of evs){const ok=(!st.todo||!a.classList.contains("done"))&&(!st.memo||a.classList.contains("hasmemo"))&&(st.g==="all"||a.dataset.g===st.g)&&(st.t==="all"||a.dataset.t===st.t)&&(!q||a.dataset.s.includes(q));a.hidden=!ok;if(ok)n++;}
  for(const s of grps){s.hidden=![...s.querySelectorAll(".ev")].some(a=>!a.hidden);}
  document.getElementById("none").hidden=n>0;
}
function pick(sel,key){document.querySelectorAll(sel).forEach(b=>b.addEventListener("click",()=>{st[key]=b.dataset[key==="g"?"f":"t"];document.querySelectorAll(sel).forEach(x=>x.classList.toggle("on",x===b));apply();}));}
pick(".chip[data-f]","g");pick(".chip[data-t]","t");
document.getElementById("q").addEventListener("input",ev=>{st.q=ev.target.value;apply();});
document.getElementById("openAll").addEventListener("click",()=>evs.forEach(a=>{if(!a.hidden)a.open=true;}));
document.getElementById("closeAll").addEventListener("click",()=>evs.forEach(a=>a.open=false));
// ゲームの窓の大きさ：窓の幅の 1/1640 を --gu にする（2026-12-11。container query の単位だと、iPhone で開いたあと字がしばらく出なかった）
function fitWin(d){const g=d.querySelector(".gmsg");if(!g)return;const w=g.clientWidth;if(w)d.style.setProperty("--gu",(w/1640)+"px");}
document.addEventListener("toggle",ev=>{const d=ev.target;if(d.matches&&d.matches("details.ev")&&d.open)fitWin(d);},true);
let fitT=0;addEventListener("resize",()=>{clearTimeout(fitT);fitT=setTimeout(()=>evs.forEach(d=>{if(d.open)fitWin(d);}),100);});
evs.forEach(d=>{if(d.open)fitWin(d);});
document.addEventListener("click",ev=>{const c=ev.target.closest(".cbtn");if(!c)return;const d=c.closest("details.ev");if(!d)return;
  d.open=false;const r=d.getBoundingClientRect();if(r.top<0||r.top>innerHeight)d.scrollIntoView({block:"start"});});
document.addEventListener("click",ev=>{
  const a=ev.target.closest("a.ref");if(!a)return;
  const t=document.getElementById(a.getAttribute("href").slice(1));if(!t)return;
  ev.preventDefault();
  if(t.hidden){st.g="all";st.t="all";st.q="";document.getElementById("q").value="";document.querySelectorAll(".chip").forEach(x=>x.classList.toggle("on",x.dataset.f==="all"||x.dataset.t==="all"));apply();}
  t.open=true;t.scrollIntoView({block:"start",behavior:matchMedia("(prefers-reduced-motion: reduce)").matches?"auto":"smooth"});
  t.classList.add("flash");setTimeout(()=>t.classList.remove("flash"),1500);
});
// 確認のチェック（2026-12-09 本人「このイベントは確認したっていうのがわかるチェックボックスが欲しい」）。
// db の checks/<行の id> に、チェックした時点の中身の印（sig）を残す。そのあと中身が変わったら「!」にする（押すと確認しなおし）
(async()=>{
  let db=null;
  try{db=await window.claude?.use?.("db");}catch(err){db=null;}
  if(!db)return;
  const col=db.collection("checks");
  const state=new Map();let ready=false;const busy=new Set();
  const noteEl=document.getElementById("chkNote");const note=t=>{noteEl.textContent=t;};
  function paint(){
    let done=0,stale=0;
    for(const a of evs){
      const c=state.get(a.id),b=a.querySelector(".chk");
      const on=!!c,old=on&&c.sig!==a.dataset.sig;
      b.setAttribute("aria-checked",on&&!old?"true":"false");b.classList.toggle("stale",old);
      b.title=old?"確認したあとに中身が変わった（押すと確認しなおし）":on?"確認した":"まだ確認していない";
      a.classList.toggle("done",on&&!old);
      if(on&&!old)done++;if(old)stale++;
    }
    document.getElementById("chkCount").textContent="確認 "+done+" / "+evs.length+(stale?"（変わった "+stale+"）":"");
    apply();
  }
  const timer=setTimeout(()=>note("確認の記録をまだ読み込めていません"),10000);
  col.onSnapshot(snap=>{
    state.clear();snap.docs.forEach(d=>state.set(d.id,d.data()));
    if(!snap.metadata.fromCache){clearTimeout(timer);note("");}
    if(!ready){ready=true;document.querySelectorAll(".chk").forEach(b=>b.hidden=false);document.getElementById("chkBar").hidden=false;}
    paint();
  },()=>{clearTimeout(timer);note("確認の記録を読み込めませんでした");});
  document.addEventListener("click",async ev=>{
    const b=ev.target.closest(".chk");if(!b)return;
    ev.preventDefault();ev.stopPropagation();
    const a=b.closest(".ev");if(!ready||busy.has(a.id))return;
    busy.add(a.id);
    const c=state.get(a.id),ref=col.doc(a.id);
    try{
      if(c&&c.sig===a.dataset.sig)await ref.delete();
      else await ref.set({sig:a.dataset.sig,at:new Date().toISOString()});
    }catch(err){note(err&&err.code==="invalid_argument"?"この画面からは保存できません":"保存できませんでした。もう一度押してください");}
    finally{busy.delete(a.id);}
  },true);
  document.getElementById("onlyTodo").addEventListener("click",ev=>{
    st.todo=!st.todo;ev.currentTarget.classList.toggle("on",st.todo);ev.currentTarget.setAttribute("aria-pressed",String(st.todo));apply();
  });
})();
// メモ（2026-12-10 本人「アーティファクト見ながら、ここをこうして欲しいって手で打ってるのがめんどくさい」）。
// db の notes/<id> に {ev, line, quote, text, at, done, reply}。Claude が読んで直し、done と reply を書く
(async()=>{
  let db=null;
  try{db=await window.claude?.use?.("db");}catch(err){db=null;}
  if(!db)return;
  const col=db.collection("notes");
  const notes=new Map();let ready=false;
  const byId=id=>document.getElementById(id);
  function lineText(g){const w=g.querySelector(".gw");if(!w)return "";const n=w.querySelector(".gn");const t=w.querySelector(".gt");return ((n?n.textContent+"「":"")+(t?t.textContent:"")+(n?"」":"")).replace(/\\s+/g,"");}
  function noteEl(d,showQuote){
    const box=document.createElement("div");box.className="note"+(d.done?" done":"");
    const t=document.createElement("span");t.className="nt";
    if(showQuote&&d.quote){const q=document.createElement("span");q.className="nq";q.textContent="▶ "+d.quote.slice(0,40)+(d.quote.length>40?"…":"");t.appendChild(q);}
    t.appendChild(document.createTextNode(d.text||""));
    if(d.reply){const r=document.createElement("span");r.className="nr";r.textContent="→ "+d.reply;t.appendChild(r);}
    box.appendChild(t);
    if(!d.done){const x=document.createElement("button");x.type="button";x.className="nx";x.textContent="消す";x.dataset.del=d.id;box.appendChild(x);}
    return box;
  }
  function paint(){
    document.querySelectorAll(".note.inline").forEach(n=>n.remove());
    let open=0;
    for(const a of evs){
      const list=a.querySelector(".mlist");if(!list)continue;
      list.textContent="";
      const mine=[...notes.values()].filter(d=>d.ev===a.id).sort((x,y)=>String(x.at||"").localeCompare(String(y.at||"")));
      const live=mine.filter(d=>!d.done).length;open+=live;
      for(const d of mine){
        list.appendChild(noteEl(d,!!d.line));
        if(d.line){
          const g=[...a.querySelectorAll(".gmsg")].find(x=>x.dataset.k===d.line);
          if(g){let last=g;while(last.nextElementSibling&&last.nextElementSibling.classList.contains("inline"))last=last.nextElementSibling;const n=noteEl(d,false);n.classList.add("inline");last.after(n);}
        }
      }
      const mc=a.querySelector(".mc");mc.hidden=!live;mc.textContent="メモ "+live;
      a.classList.toggle("hasmemo",live>0);
    }
    byId("memoCount").textContent=open;
    apply();
  }
  let comp=null;
  function closeComp(){if(comp){comp.remove();comp=null;}}
  function openComp(a,g,after){
    closeComp();
    comp=document.createElement("div");comp.className="comp";
    if(g){const q=document.createElement("div");q.className="cq";const lt=lineText(g);q.textContent="この行へのメモ："+lt.slice(0,30)+(lt.length>30?"…":"");comp.appendChild(q);}
    const ta=document.createElement("textarea");ta.placeholder="直してほしいこと（キーボードのマイクで話してもいい）";comp.appendChild(ta);
    const cb=document.createElement("div");cb.className="cb";
    const sv=document.createElement("button");sv.type="button";sv.className="save";sv.textContent="保存";
    const cn=document.createElement("button");cn.type="button";cn.textContent="やめる";
    const msg=document.createElement("span");msg.className="cq";
    cb.append(sv,cn,msg);comp.appendChild(cb);
    after.after(comp);ta.focus();
    cn.addEventListener("click",closeComp);
    sv.addEventListener("click",async()=>{
      const text=ta.value.trim();if(!text){ta.focus();return;}
      sv.disabled=true;msg.textContent="保存中…";
      const id=new Date().toISOString().replace(/[^0-9]/g,"")+Math.random().toString(36).slice(2,6);
      const doc={ev:a.id,text,at:new Date().toISOString(),done:false};
      if(g){doc.line=g.dataset.k;doc.quote=lineText(g);}
      try{await col.doc(id).set(doc);closeComp();}
      catch(err){sv.disabled=false;msg.textContent=err&&err.code==="invalid_argument"?"この画面からは保存できません":"保存できませんでした。もう一度押してください";}
    });
  }
  col.onSnapshot(snap=>{
    notes.clear();snap.docs.forEach(d=>notes.set(d.id,Object.assign({id:d.id},d.data())));
    if(!ready){ready=true;document.querySelectorAll(".pen,.memo,#onlyMemo").forEach(b=>b.hidden=false);}
    paint();
  },()=>{});
  document.addEventListener("click",async ev=>{
    const pen=ev.target.closest(".pen");
    if(pen){ev.preventDefault();const g=pen.closest(".gmsg");let last=g;while(last.nextElementSibling&&last.nextElementSibling.classList.contains("inline"))last=last.nextElementSibling;openComp(g.closest(".ev"),g,last);return;}
    const mb=ev.target.closest(".mbtn");
    if(mb){ev.preventDefault();openComp(mb.closest(".ev"),null,mb.previousElementSibling);return;}
    const x=ev.target.closest(".nx");
    if(x){ev.preventDefault();
      if(x.dataset.sure!=="1"){x.dataset.sure="1";x.textContent="ほんとに消す";setTimeout(()=>{x.dataset.sure="";x.textContent="消す";},3000);return;}
      try{await col.doc(x.dataset.del).delete();}catch(err){x.textContent="消せませんでした";}
    }
  });
  byId("onlyMemo").addEventListener("click",ev=>{
    st.memo=!st.memo;ev.currentTarget.classList.toggle("on",st.memo);ev.currentTarget.setAttribute("aria-pressed",String(st.memo));
    if(st.memo)evs.forEach(a=>{if(a.classList.contains("hasmemo"))a.open=true;});
    apply();
  });
})();
}
</script>
"""

if __name__ == "__main__":
    main()
