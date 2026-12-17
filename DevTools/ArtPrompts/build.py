#!/usr/bin/env python3
"""prompts_data.py から、仕様書（docs/art-direction.md）とスマホ用のページ（prompts.html）を作る。

    python3 DevTools/ArtPrompts/build.py
"""
import html
import pathlib
import sys

sys.dont_write_bytecode = True
HERE = pathlib.Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import prompts_data as P  # noqa: E402

ROOT = HERE.parents[1]
DOC = ROOT / "docs" / "art-direction.md"
PAGE = HERE / "prompts.html"


def char_main(c):
    return P.character_prompt(c["pose"], c["body"], base=c.get("base", False), pos=c["pos"],
                              nonhuman=c.get("nonhuman", False), child=c.get("child", False))


# ----------------------------------------------------------------- Markdown
def build_markdown():
    out = []
    w = out.append
    w("# 絵の方向性と、生成プロンプト\n")
    w("> プロンプトの原本は `DevTools/ArtPrompts/prompts_data.py`。直したら `python3 DevTools/ArtPrompts/build.py` で\n"
      "> この文書とスマホ用のページ（`DevTools/ArtPrompts/prompts.html`）が作り直される。\n")
    w("## 方向性\n")
    w("- **キャラはアニメ調のイラスト、背景はアニメ寄りのリアル調**")
    w("  - 背景は表情差分が要らないので、AI でもリアル寄りが安定する。夏の空気（日差し・夕焼け・ネオン）を背景で出す")
    w("  - キャラは差分の一貫性が要るので、シンプルなアニメ塗りで安定させる")
    w("- **キャラの絵柄**：線ははっきり、影は1段のアニメ塗り、彩度高めの夏色。6.5頭身前後の大人の体型")
    w("- **重い場面は絵柄を変えず、時間帯と色温度で落とす**（夕方・夜・雨）")
    w("- **バトル画面だけ2〜3頭身のちびキャラ**。背景はぼかして、集中線や色の帯を重ねた抽象的なものにする\n")
    w("### キャラのイメージカラーとワンポイント\n")
    w("装飾は少なめにして特徴を1つだけ持たせる。AI で同じキャラを安定させやすく、そのまま伏線にもなる。\n")
    w("| | イメージカラー | ワンポイント |")
    w("|---|---|---|")
    for c in P.CHARACTERS:
        w("| " + c["name"] + " | " + c["color"][0] + " | " + c["point"] + " |")
    w("")
    w("### 気をつけること\n")
    w("- リアルな背景にキャラが**浮いて見えないように**：背景を少しぼかす、キャラに時間帯の色を乗せる、背景の細かさを少し落とす")
    w("- **看板の文字**：AI は読めない変な文字を出しがち。後から消すか描き直す")
    w("- **実在の場所・店に似せない**：架空の町にして、ロゴは使わない")
    w("- **昼と夜で同じ場所に見えるように**：昼夜どちらも出る場所（デンキ街など）は、昼の絵を元に夜版を作る\n")
    w("### 枚数の目安\n")
    w("1日1行動で昼夜の区別は無いので、基本は**1か所1枚**（その場所らしい時間帯で）。デンキ街のような場所だけ昼夜2枚。合わせて**20枚前後**。夕方や雨は必要な場面だけ足す。\n")
    w("---\n")
    w("## プロンプト（Gemini 向け）\n")
    w("英語の方が指示どおりに出やすいので英語で書いている。\n")
    w("### 手順\n")
    for i, step in enumerate(P.WORKFLOW, 1):
        w(str(i) + ". " + step)
    w("")
    w("### 共通の部分\n")
    w("絵柄の指定（全キャラ共通。各プロンプトに含まれている）:\n")
    w("```\n" + P.STYLE + "\n```\n")
    w("見本に合わせる一文（りぼん以外のプロンプトの先頭に入っている）:\n")
    w("```\n" + P.STYLE_REF + "\n```\n")
    w("表情差分の型（最後の部分を入れ替える。男性キャラは `her` を `his` に）:\n")
    w("```\n" + P.expression("her", "a small, shy smile") + "\n```\n")
    w("### キャラ\n")
    for c in P.CHARACTERS:
        w("#### " + c["name"] + "（" + c["full"] + ("・" + str(c["age"]) if c["age"] else "") + "）\n")
        w("- " + c["role"])
        w("- イメージカラー：" + c["color"][0])
        w("- ワンポイント：" + c["point"])
        if c.get("note"):
            w("- " + c["note"])
        w("")
        w("```\n" + char_main(c) + "\n```\n")
        for label, text in c["extras"]:
            w("**" + label + "**\n")
            w("```\n" + text + "\n```\n")
        if c["expressions"]:
            w("表情差分:\n")
        for label, text in c["expressions"]:
            w("- " + label + "：`" + P.expression(c["pos"], text) + "`")
        w("")
        if c["chibi"] and not _real(sid(c) + "_chibi"):
            keep, hand = c["chibi"]
            w("バトル用ちびキャラ（" + P.HAND_LABEL[hand] + "）:\n")
            w("```\n" + P.chibi(c["pos"], keep, hand) + "\n```\n")
    w("### タイトル・メニューの背景（書き下ろし）\n")
    for sc in P.KEY_ART:
        w("#### " + sc["title"] + "\n")
        w("貼るもの：" + sc["attach"] + "\n")
        w("```\n" + P.screen_prompt(sc) + "\n```\n")
        if sc["note"]:
            w(sc["note"] + "\n")
    w("### 背景\n")
    w("共通の決まり：人物なし、看板は読める文字・ロゴなし、16:9。\n")
    for label, _id, text, note in P.BACKGROUNDS:
        w("#### " + label + "\n")
        full = text if text.startswith("Turn this") else P.BG_STYLE + " " + text
        w("```\n" + full + "\n```\n")
        if note:
            w(note + "\n")
    w("### 画面イメージ\n")
    w("タイトル：" + P.TITLE + "。主人公は顔を見せない。バトルは格闘ゲーム風。日常画面は主人公の部屋。まず「日常・夜」を作り、気に入った1枚を「UIの見本」として毎回貼る。\n")
    for item in P.SCREEN_TIPS:
        w("- " + item)
    w("")
    for group, items in P.SCREEN_GROUPS:
        w("#### " + group + "\n")
        for sc in items:
            w("##### " + sc["title"] + "\n")
            if sc["attach"]:
                w("貼るもの：" + sc["attach"] + "\n")
            w("```\n" + P.screen_prompt(sc) + "\n```\n")
            if sc["note"]:
                w(sc["note"] + "\n")
    w("### 曲（BGM）\n")
    for item in P.MUSIC_TIPS:
        w("- " + item)
    w("")
    for group, items in P.MUSIC_GROUPS:
        w("#### " + group + "\n")
        for mu in items:
            w("##### " + mu["scene"] + "（" + mu["title"] + "）\n")
            w("```\n" + P.music_prompt(mu) + "\n```\n")
            for alt in mu.get("alts") or ():
                w("\n別の案 " + alt[0] + "：\n\n```\n" + P.music_alt_prompt(mu, alt) + "\n```\n")
            if mu["note"]:
                w(mu["note"] + "\n")
    w("#### ジングル・効果音（Claude が作る）\n")
    for name, when in P.JINGLES:
        w("- " + name + "：" + when)
    w("")
    w("### 仕上げ\n")
    for label, text, note in P.FINISHING:
        w("#### " + label + "\n")
        w("```\n" + text + "\n```\n")
        w(note + "\n")
    w("### 見るポイント\n")
    for item in P.CHECKS:
        w("- " + item)
    w("")
    w("### コツ\n")
    for item in P.TIPS:
        w("- " + item)
    w("")
    return "\n".join(out)


# ----------------------------------------------------------------- HTML
def esc(text):
    return html.escape(text, quote=True)


def prompt_block(key, text, label=None):
    head = '<div class="pb-head"><span class="pb-label">' + esc(label) + '</span>' if label else '<div class="pb-head"><span class="pb-label"></span>'
    return (
        '<div class="pb">' + head +
        '<button type="button" class="copy" data-copy-from="' + key + '">コピー</button></div>'
        '<pre id="' + key + '">' + esc(text) + '</pre></div>'
    )


def done_box(key):
    return ('<label class="done"><input type="checkbox" id="done-' + key + '" data-done="' + key + '">'
            '<span>作った</span></label>')


# ----------------------------------------------------------------- 進み具合（取り込んだファイルから自動で判定）
import re  # noqa: E402

CHAR_DIR = ROOT / "Assets" / "Art" / "Characters"
BG_DIR = ROOT / "Assets" / "Art" / "Backgrounds"
MUSIC_DIR = ROOT / "Assets" / "Audio" / "Music"
REAL_MIN = 50_000  # これより小さい画像は仮画像
_CHAR_FILES = {f.stem: f.stat().st_size for f in CHAR_DIR.rglob("*.png")} if CHAR_DIR.exists() else {}


def _real(stem):
    return _CHAR_FILES.get(stem, 0) >= REAL_MIN


def sid(c):
    return P.EXPRESSION_ID.get(c["id"], c["id"])


def label_key(label):
    m = re.search(r"（([a-z_]+)）$", label)
    return m.group(1) if m else None


def exp_done(c, label):
    k = label_key(label)
    if not k:
        return None
    if sid(c) + "_" + k in getattr(P, "REDO_EXPRESSIONS", ()):
        return False  # 取り込み済みでも、作り直すもの
    return _real(sid(c) + "_" + k) or _real(k)


def char_status(c):
    """(通常立ち絵があるか, まだ無いものの一覧)"""
    main = _real(sid(c) + "_normal")
    missing = [] if main else ["立ち絵"]
    for label, _ in list(c["expressions"]) + list(c["extras"]):
        if exp_done(c, label) is False:
            missing.append(label)
    if c["chibi"] and not _real(sid(c) + "_chibi"):
        missing.append("ちびキャラ")
    return main, missing


def bg_done(k):
    f = BG_DIR / (k + ".png")
    return f.exists() and f.stat().st_size >= REAL_MIN


def music_done(k):
    return (MUSIC_DIR / (k + ".mp3")).exists()


def screen_done(sc):
    if sc.get("redo"):
        return False  # 作り直し中（ファイルはあるが、まだ出し直す）
    files = re.findall(r"([A-Za-z]+/[A-Za-z0-9_/]+\.png)", sc["note"] or "")
    return bool(files) and all((ROOT / "Assets" / "Art" / f).exists() for f in files)


def badge(done, todo_text="まだ"):
    if done:
        return '<span class="badge ok">取り込み済み</span>'
    return '<span class="badge todo">' + esc(todo_text) + '</span>'


def card(key, title, body, done, todo_text="まだ", head_extra="", sub=""):
    """完了したものは畳んでおく"""
    return ('<details class="card" id="' + key + '"' + ('' if done else ' open') + '>'
            '<summary class="card-head">' + head_extra + '<div class="who"><h3>' + title + '</h3>' + sub + '</div>'
            + badge(done, todo_text) + '</summary><div class="card-body">' + body + '</div></details>')


def screen_card(sc, prefix, open_=False):
    k = prefix + sc["key"]
    attach = ('<p class="how">貼るもの：' + esc(sc["attach"]) + '</p>') if sc["attach"] else '<p class="how">何も貼らずに送る</p>'
    return ('<details class="card" id="' + k + '"' + (' open' if open_ else '') + '><summary class="card-head"><div class="who"><h3>' + esc(sc["title"])
            + '</h3></div>' + done_box(k) + '</summary><div class="card-body">' + attach
            + prompt_block("u-" + sc["key"], P.screen_prompt(sc))
            + ('<p class="note">' + esc(sc["note"]) + '</p>' if sc["note"] else '') + '</div></details>')


def build_html():
    todo_chars, cards, char_nav = [], [], []
    done_chars = 0
    for c in P.CHARACTERS:
        k = c["id"]
        main, missing = char_status(c)
        done = not missing
        done_chars += done
        if done:
            continue
        char_nav.append('<a class="chip" href="#' + k + '"><i style="background:' + c["color"][1] + '"></i>'
                        + esc(c["name"]) + ('<b class="tick">✓</b>' if done else '') + '</a>')
        if missing:
            todo_chars.append('<li><a href="#' + k + '">' + esc(c["name"]) + '</a><span>' + esc("、".join(missing)) + '</span></li>')
        parts = ['<dl class="facts"><div><dt>イメージカラー</dt><dd>' + esc(c["color"][0]) + '</dd></div>'
                 '<div><dt>ワンポイント</dt><dd>' + esc(c["point"]) + '</dd></div></dl>']
        how = "新しい会話で、そのまま送る（この子が見本になる）" if c.get("base") else "新しい会話で、りぼんの見本の画像を貼ってから送る"
        parts.append('<p class="how">' + esc(how) + '</p>')
        if not main:
            parts.append(prompt_block("p-" + k, char_main(c), "立ち絵"))
        else:
            parts[-1] = '<p class="how">立ち絵は取り込み済み。残りは立ち絵を作った会話で（無ければ新しい会話に立ち絵を貼って）送る</p>'
        for i, (label, text) in enumerate(c["extras"]):
            if exp_done(c, label):
                continue
            parts.append(prompt_block("x-" + k + "-" + str(i), text, label))
        rows = []
        for i, (label, text) in enumerate(c["expressions"]):
            full = P.expression(c["pos"], text)
            st = exp_done(c, label)
            if st:
                continue
            rows.append('<li><div class="ex-text"><b>' + esc(label)
                        + '</b><span>' + esc(" ／ ".join(text.split(" || ")[:2])) + '</span></div>'
                        '<button type="button" class="copy small" data-copy-text="' + esc(full) + '" data-copy-name="'
                        + esc(c["name"] + "の「" + label + "」") + '">コピー</button></li>')
        if rows:
            parts.append('<div class="ex"><h4>表情差分<span>立ち絵と同じ会話で、1つずつ。まだのものだけ</span></h4><ul>' + "".join(rows) + '</ul></div>')
        if c["chibi"] and not _real(sid(c) + "_chibi"):
            keep, hand = c["chibi"]
            parts.append(prompt_block("c-" + k, P.chibi(c["pos"], keep, hand), "バトル用ちびキャラ（" + P.HAND_LABEL[hand] + "）"))
        if c.get("note"):
            parts.append('<p class="note">' + esc(c["note"]) + '</p>')
        sub = '<p class="role">' + esc(c["full"]) + (('・' + str(c["age"])) if c["age"] else '') + '　' + esc(c["role"]) + '</p>'
        cards.append(card(k, esc(c["name"]), "".join(parts), done, ("あと " + str(len(missing)) + " 枚") if main else "まだ",
                          '<span class="swatch" style="background:' + c["color"][1] + '"></span>', sub))

    key_cards = [screen_card(sc, "ka-", open_=True) for sc in P.KEY_ART]

    todo_bgs, bgs = [], []
    done_bgs = 0
    for label, k, text, note in P.BACKGROUNDS:
        full = text if text.startswith("Turn this") else P.BG_STYLE + " " + text
        d = bg_done(k)
        done_bgs += d
        if d:
            continue
        todo_bgs.append('<li><a href="#bg-' + k + '">' + esc(label) + '</a></li>')
        bgs.append(card("bg-" + k, esc(label), prompt_block("b-" + k, full) + ('<p class="note">' + esc(note) + '</p>' if note else ''), d))

    scr = []
    nscreens = 0
    for group, items in P.SCREEN_GROUPS:
        left = [sc for sc in items if not screen_done(sc)]
        if left:
            scr.append('<h3 class="sub">' + esc(group) + '</h3>')
        for sc in left:
            nscreens += 1
            scr.append(screen_card(sc, "ui-"))
    scrtips = "".join('<li>' + esc(t) + '</li>' for t in P.SCREEN_TIPS)

    todo_mus, mus = [], []
    nmusic = done_mus = 0
    for group, items in P.MUSIC_GROUPS:
        if any(not music_done(mu["key"]) for mu in items):
            mus.append('<h3 class="sub">' + esc(group) + '</h3>')
        for mu in items:
            nmusic += 1
            k = "mu-" + mu["key"]
            d = music_done(mu["key"])
            done_mus += d
            if d:
                continue
            todo_mus.append('<li><a href="#' + k + '">' + esc(mu["scene"]) + '</a></li>')
            meta = "曲名：" + mu["title"] + "　／　ゲームでの名前：" + mu["key"] + ("　／　ループ" if mu["loop"] else "　／　ループしない")
            alts = "".join(prompt_block("m-" + mu["key"] + "-" + str(i), P.music_alt_prompt(mu, a), a[0])
                           for i, a in enumerate(mu.get("alts") or ()))
            mus.append(card(k, esc(mu["scene"]), '<p class="how">' + esc(meta) + '</p>' + prompt_block("m-" + mu["key"], P.music_prompt(mu), "本命" if alts else None)
                            + ('<p class="note">' + esc(mu["note"]) + '</p>' if mu["note"] else '') + alts, d))
    mustips = "".join('<li>' + esc(t) + '</li>' for t in P.MUSIC_TIPS)
    jingles = "".join('<li><b>' + esc(n) + '</b>：' + esc(w_) + '</li>' for n, w_ in P.JINGLES)

    fin = []
    for i, (label, text, note) in enumerate(P.FINISHING):
        fin.append('<section class="card plain"><div class="card-head"><div class="who"><h3>' + esc(label)
                   + '</h3></div></div>' + prompt_block("f-" + str(i), text) + '<p class="note">' + esc(note) + '</p></section>')

    steps = "".join('<li>' + esc(s) + '</li>' for s in P.WORKFLOW)
    checks = "".join('<li>' + esc(s) + '</li>' for s in P.CHECKS)
    tips = "".join('<li>' + esc(s) + '</li>' for s in P.TIPS)
    key_todo = "".join('<li><a href="#ka-' + sc["key"] + '">' + esc(sc["title"]) + '</a><span>書き下ろし</span></li>' for sc in P.KEY_ART)

    def progress(label, done, total):
        pct = round(100 * done / total) if total else 0
        return ('<div class="prog"><div class="prog-top"><b>' + label + '</b><span>' + str(done) + ' / ' + str(total)
                + '</span></div><div class="bar"><i style="width:' + str(pct) + '%"></i></div></div>')

    return TEMPLATE.format(
        progress=progress("キャラ（差分まで全部）", done_chars, len(P.CHARACTERS)) + progress("背景", done_bgs, len(P.BACKGROUNDS))
        + progress("曲", done_mus, nmusic),
        todo_chars="".join(todo_chars) or "<li>なし</li>", todo_bgs=key_todo + ("".join(todo_bgs)),
        todo_mus="".join(todo_mus) or "<li>なし</li>",
        charnav="".join(char_nav), steps=steps,
        style=prompt_block("s-style", P.STYLE, "絵柄の指定（各プロンプトに入っている）"),
        styleref=prompt_block("s-ref", P.STYLE_REF, "見本に合わせる一文（りぼん以外の先頭に入っている）"),
        exp=prompt_block("s-exp", P.expression("her", "a small, shy smile"), "表情差分の型"),
        cards="".join(cards), keyart="".join(key_cards), bgs="".join(bgs), fin="".join(fin), checks=checks, tips=tips,
        screens="".join(scr), scrtips=scrtips, music="".join(mus), mustips=mustips, jingles=jingles,
        title=esc(P.TITLE), uistyle=prompt_block("s-ui", P.UI_STYLE, "画面の共通指定（各プロンプトに入っている）"),
    )


TEMPLATE = """<title>ジャンブレ！ プロンプト集</title>
<meta name="claude:search" content="ゲームの立ち絵・背景・イベント絵などを画像生成AIで作るためのプロンプトをまとめたページ。キャラや場所ごとに英語のプロンプトをコピーして使い、できた絵の進み具合も見られる。絵のプロンプト集、アートの指示書。">
<meta name="claude:viewport-fit-sides" content="cover">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=M+PLUS+Rounded+1c:wght@700;800&family=JetBrains+Mono:wght@400;600&display=swap">
<style>
/* 1列の読み物。上に行き先のチップを固定し、キャラごとにカードで区切る。プロンプトは等幅で折り返す */
:root {{
  --bg: #F3F6FA; --surface: #FFFFFF; --ink: #17202D; --muted: #5A6577; --line: #D9E1EC;
  --accent: #1E6BD6; --code: #EDF2F8; --ok: #1F8A4C;
  --font-display: "M PLUS Rounded 1c", "Hiragino Maru Gothic ProN", "Hiragino Sans", sans-serif;
  --font-body: "Hiragino Sans", "Noto Sans JP", "Yu Gothic", system-ui, sans-serif;
  --font-mono: "JetBrains Mono", ui-monospace, "SFMono-Regular", Menlo, monospace;
}}
@media (prefers-color-scheme: dark) {{
  :root:not([data-theme="light"]) {{
    --bg: #0D121B; --surface: #151C28; --ink: #E5EAF2; --muted: #9AA5B8; --line: #263043;
    --accent: #6FA7FF; --code: #0F1622; --ok: #5BD28F; color-scheme: dark;
  }}
}}
:root[data-theme="dark"] {{
  --bg: #0D121B; --surface: #151C28; --ink: #E5EAF2; --muted: #9AA5B8; --line: #263043;
  --accent: #6FA7FF; --code: #0F1622; --ok: #5BD28F; color-scheme: dark;
}}
* {{ box-sizing: border-box; }}
body {{
  background: var(--bg); color: var(--ink); font-family: var(--font-body); font-size: 15px; line-height: 1.7;
  padding-left: max(16px, env(safe-area-inset-left, 0px)); padding-right: max(16px, env(safe-area-inset-right, 0px));
}}
body::before {{ content: ""; position: fixed; inset: 0 0 auto; height: env(safe-area-inset-top, 0px); z-index: 10; background: var(--bg); }}
.wrap {{ max-width: 760px; margin: 0 auto; padding-block: 20px 96px; display: grid; grid-template-columns: minmax(0, 1fr); gap: 28px; }}
h1, h2, h3, h4 {{ font-family: var(--font-display); text-wrap: balance; margin: 0; }}
h1 {{ font-size: 1.7rem; line-height: 1.3; }}
h2 {{ font-size: 1.25rem; }}
ol.standing {{ margin: 0; padding-left: 1.4em; display: grid; gap: 6px; }}
ol.standing span {{ color: var(--muted); font-size: 0.85rem; margin-left: 8px; }}
h3.sub {{ margin: 10px 0 0; font-size: 1.05rem; color: var(--muted); }}
h3 {{ font-size: 1.1rem; }}
.lede {{ color: var(--muted); margin: 6px 0 0; }}
nav.jump {{
  min-width: 0; position: sticky; top: env(safe-area-inset-top, 0px); z-index: 5; background: var(--bg);
  margin-inline: calc(-1 * max(16px, env(safe-area-inset-left, 0px))); padding: 8px max(16px, env(safe-area-inset-left, 0px));
  border-bottom: 1px solid var(--line);
}}
.chips {{ display: flex; gap: 6px; overflow-x: auto; scrollbar-width: none; }}
.chips::-webkit-scrollbar {{ display: none; }}
.chip {{
  flex: none; display: inline-flex; align-items: center; gap: 6px; padding: 4px 12px; border-radius: 999px;
  background: var(--surface); border: 1px solid var(--line); color: var(--ink); text-decoration: none; font-size: 0.85rem;
}}
.chip i {{ width: 9px; height: 9px; border-radius: 50%; display: inline-block; }}
.chip:focus-visible, button:focus-visible, input:focus-visible {{ outline: 2px solid var(--accent); outline-offset: 2px; }}
section.group {{ display: grid; grid-template-columns: minmax(0, 1fr); gap: 14px; scroll-margin-top: 64px; min-width: 0; }}
section.group > p {{ margin: 0; color: var(--muted); }}
ol.steps {{ margin: 0; padding-left: 1.4em; display: grid; gap: 6px; }}
.card {{
  background: var(--surface); border: 1px solid var(--line); border-radius: 14px; padding: 16px;
  display: grid; grid-template-columns: minmax(0, 1fr); gap: 12px; scroll-margin-top: 64px; min-width: 0;
}}
.card-head {{ display: flex; align-items: flex-start; gap: 12px; }}
.swatch {{ flex: none; width: 34px; height: 34px; border-radius: 10px; margin-top: 2px; }}
.who {{ flex: 1; min-width: 0; }}
.who h3 small {{ font-family: var(--font-body); font-weight: 400; font-size: 0.8rem; color: var(--muted); margin-left: 8px; }}
.role {{ margin: 2px 0 0; color: var(--muted); font-size: 0.85rem; }}
.done {{ flex: none; display: inline-flex; align-items: center; gap: 4px; font-size: 0.8rem; color: var(--muted); cursor: pointer; }}
.done input {{ width: 18px; height: 18px; accent-color: var(--ok); }}
.card.is-done .who h3 {{ color: var(--muted); }}
.facts {{ margin: 0; display: grid; gap: 4px; }}
.facts div {{ display: grid; grid-template-columns: 7.5em 1fr; gap: 8px; }}
.facts dt {{ color: var(--muted); font-size: 0.8rem; letter-spacing: 0.04em; }}
.facts dd {{ margin: 0; min-width: 0; }}
.how {{ margin: 0; font-size: 0.85rem; color: var(--accent); }}
.note {{ margin: 0; font-size: 0.85rem; color: var(--muted); }}
.pb {{ border: 1px solid var(--line); border-radius: 10px; overflow: hidden; min-width: 0; }}
.pb-head {{ display: flex; align-items: center; justify-content: space-between; gap: 8px; padding: 6px 8px 6px 12px; background: var(--code); border-bottom: 1px solid var(--line); }}
.pb-label {{ font-size: 0.8rem; color: var(--muted); }}
pre {{
  margin: 0; padding: 12px; background: var(--code); font-family: var(--font-mono); font-size: 0.78rem; line-height: 1.6;
  white-space: pre-wrap; overflow-wrap: anywhere; max-height: 15.5em; overflow-y: auto;
}}
button.copy {{
  font: inherit; font-size: 0.8rem; font-weight: 600; padding: 4px 14px; border-radius: 8px; cursor: pointer;
  border: 1px solid var(--accent); background: var(--surface); color: var(--accent);
}}
button.copy.copied {{ background: var(--accent); color: var(--surface); }}
button.copy.small {{ padding: 3px 10px; }}
.ex h4 {{ font-size: 0.95rem; display: flex; flex-wrap: wrap; align-items: baseline; gap: 8px; margin-bottom: 6px; }}
.ex h4 span {{ font-family: var(--font-body); font-weight: 400; font-size: 0.78rem; color: var(--muted); }}
.ex ul {{ list-style: none; margin: 0; padding: 0; display: grid; gap: 6px; }}
.ex li {{ display: flex; align-items: center; gap: 10px; padding: 8px 10px; border-radius: 8px; background: var(--code); }}
.ex-text {{ flex: 1; min-width: 0; display: grid; }}
.ex-text b {{ font-size: 0.85rem; }}
.ex-text span {{ font-family: var(--font-mono); font-size: 0.72rem; color: var(--muted); overflow-wrap: anywhere; }}
ul.plain {{ margin: 0; padding-left: 1.2em; display: grid; gap: 4px; }}
.toast {{
  position: fixed; left: 50%; transform: translateX(-50%); bottom: calc(16px + env(safe-area-inset-bottom, 0px));
  background: var(--ink); color: var(--bg); padding: 8px 16px; border-radius: 999px; font-size: 0.85rem;
  max-width: calc(100% - 32px); text-align: center; z-index: 20;
}}
@media (prefers-reduced-motion: no-preference) {{ html {{ scroll-behavior: smooth; }} }}

/* タブ */
nav.tabs {{
  position: sticky; top: env(safe-area-inset-top, 0px); z-index: 5; background: var(--bg);
  margin-inline: calc(-1 * max(16px, env(safe-area-inset-left, 0px))); padding: 8px max(16px, env(safe-area-inset-left, 0px));
  border-bottom: 1px solid var(--line); display: flex; gap: 6px; overflow-x: auto; scrollbar-width: none;
}}
nav.tabs::-webkit-scrollbar {{ display: none; }}
nav.tabs button {{
  flex: none; font: inherit; font-family: var(--font-display); font-size: 0.9rem; padding: 6px 14px; border-radius: 999px;
  border: 1px solid var(--line); background: var(--surface); color: var(--ink); cursor: pointer;
}}
nav.tabs button[aria-selected="true"] {{ background: var(--accent); border-color: var(--accent); color: var(--surface); }}
.tab[hidden] {{ display: none; }}
.chips {{ flex-wrap: wrap; }}
.tick {{ color: var(--ok); font-size: 0.8rem; }}
details.card > summary {{ list-style: none; cursor: pointer; }}
details.card > summary::-webkit-details-marker {{ display: none; }}
details.card > summary::after {{ content: "＋"; flex: none; color: var(--muted); margin-left: 4px; }}
details.card[open] > summary::after {{ content: "－"; }}
.card-body {{ display: grid; grid-template-columns: minmax(0, 1fr); gap: 12px; min-width: 0; }}
.badge {{ flex: none; font-size: 0.75rem; padding: 2px 10px; border-radius: 999px; white-space: nowrap; margin-top: 2px; }}
.badge.ok {{ background: color-mix(in srgb, var(--ok) 16%, transparent); color: var(--ok); }}
.badge.todo {{ background: color-mix(in srgb, var(--accent) 14%, transparent); color: var(--accent); }}
.ex li.is-done {{ opacity: 0.6; }}
.todo-list {{ margin: 0; padding-left: 1.2em; display: grid; gap: 6px; }}
.todo-list span {{ display: block; color: var(--muted); font-size: 0.8rem; }}
.todo-list a {{ color: var(--accent); }}
.prog {{ display: grid; gap: 4px; }}
.prog-top {{ display: flex; justify-content: space-between; font-size: 0.9rem; }}
.prog-top span {{ color: var(--muted); font-variant-numeric: tabular-nums; }}
.bar {{ height: 8px; border-radius: 999px; background: var(--code); overflow: hidden; }}
.bar i {{ display: block; height: 100%; background: var(--ok); border-radius: 999px; }}
</style>

<div class="wrap">
  <header>
    <h1>ジャンブレ！ 絵と曲のプロンプト</h1>
    <p class="lede">Gemini（絵）と Suno（曲）に貼るためのプロンプト集。上のタブで分けてある。取り込み済みのものは自動で畳んである。</p>
  </header>

  <nav class="tabs" aria-label="タブ">
    <button type="button" data-tab="todo">やること</button>
    <button type="button" data-tab="chars">キャラ</button>
    <button type="button" data-tab="bg">背景</button>
    <button type="button" data-tab="screens">画面イメージ</button>
    <button type="button" data-tab="music">曲</button>
    <button type="button" data-tab="howto">手順・コツ</button>
  </nav>

  <section class="group tab" data-tab="todo">
    <h2>進み具合</h2>
    <p>取り込んだファイルから自動で数えている（仮画像は数えない）。</p>
    {progress}
    <h2>まだ無い絵</h2>
    <h3 class="sub">キャラ</h3>
    <ul class="todo-list">{todo_chars}</ul>
    <h3 class="sub">背景</h3>
    <ul class="todo-list">{todo_bgs}</ul>
    <h2>まだ無い曲</h2>
    <ul class="todo-list">{todo_mus}</ul>
  </section>

  <section class="group tab" data-tab="chars" hidden>
    <h2>キャラ</h2>
    <p>1人ごとに新しい会話で「立ち絵」を送り、同じ会話で表情差分を1つずつ。りぼん以外は、りぼんの完成版を貼ってから。</p>
    <div class="chips">{charnav}</div>
    {cards}
  </section>

  <section class="group tab" data-tab="bg" hidden>
    <h2>タイトル・メニューの背景（書き下ろし）</h2>
    <p>使い回しではない、タイトルとメニュー専用の背景。キャラ入り。文字やボタンは入れない（Unity で上に載せる）。</p>
    {keyart}
    <h2>場所の背景</h2>
    <p>人物なし、看板は読める文字・ロゴなし、16:9。昼を作ったら、同じ会話で夜版にする。</p>
    {bgs}
  </section>

  <section class="group tab" data-tab="screens" hidden>
    <h2>画面イメージ</h2>
    <p>ゲーム画面の雰囲気を見るためのコンセプト画（素材ではない）。タイトルは「{title}」。作ったら「作った」にチェック（この端末にだけ残る）。</p>
    <ul class="plain">{scrtips}</ul>
    {uistyle}
    {screens}
  </section>

  <section class="group tab" data-tab="music" hidden>
    <h2>曲（BGM）</h2>
    <ul class="plain">{mustips}</ul>
    {music}
    <h3 class="sub">ジングル・効果音（Claude が作る）</h3>
    <ul class="plain">{jingles}</ul>
  </section>

  <section class="group tab" data-tab="howto" hidden>
    <h2>手順</h2>
    <ol class="steps">{steps}</ol>
    <h2>共通の部分</h2>
    <p>各プロンプトには、すでに含まれている。単体で使いたいときのために置いてある。</p>
    {style}
    {styleref}
    {exp}
    <h2>仕上げ</h2>
    {fin}
    <h2>見るポイント</h2>
    <ul class="plain">{checks}</ul>
    <h2>コツ</h2>
    <ul class="plain">{tips}</ul>
  </section>
</div>

<div class="toast" id="toast" hidden></div>

<script>
(function () {{
  var toast = document.getElementById("toast");
  var timer = null;
  function show(message) {{
    toast.textContent = message;
    toast.hidden = false;
    clearTimeout(timer);
    timer = setTimeout(function () {{ toast.hidden = true; }}, 1800);
  }}
  function selectText(el) {{
    var range = document.createRange();
    range.selectNodeContents(el);
    var sel = window.getSelection();
    sel.removeAllRanges();
    sel.addRange(range);
  }}
  function flash(button) {{
    button.classList.add("copied");
    button.textContent = "コピーした";
    setTimeout(function () {{ button.classList.remove("copied"); button.textContent = "コピー"; }}, 1500);
  }}
  document.addEventListener("click", function (event) {{
    var button = event.target.closest("button.copy");
    if (!button) return;
    var source = button.getAttribute("data-copy-from");
    var el = source ? document.getElementById(source) : null;
    var text = el ? el.textContent : button.getAttribute("data-copy-text");
    var name = button.getAttribute("data-copy-name");
    var done = function () {{ flash(button); show(name ? name + "をコピーしました" : "コピーしました"); }};
    var fail = function () {{
      if (el) {{ selectText(el); show("選択しました。長押しでコピーしてください"); }}
      else {{ show("コピーできませんでした"); }}
    }};
    try {{
      if (navigator.clipboard && navigator.clipboard.writeText) {{
        navigator.clipboard.writeText(text).then(done, fail);
      }} else {{ fail(); }}
    }} catch (e) {{ fail(); }}
  }});

  // 「作った」は、この端末のブラウザにだけ覚えておく
  var KEY = "jakechan-prompts-done";
  var state = {{}};
  try {{ state = JSON.parse(localStorage.getItem(KEY) || "{{}}") || {{}}; }} catch (e) {{ state = {{}}; }}
  document.querySelectorAll("input[data-done]").forEach(function (box) {{
    var id = box.getAttribute("data-done");
    var card = box.closest(".card");
    box.checked = !!state[id];
    if (card) card.classList.toggle("is-done", box.checked);
    box.addEventListener("change", function () {{
      state[id] = box.checked;
      if (card) card.classList.toggle("is-done", box.checked);
      try {{ localStorage.setItem(KEY, JSON.stringify(state)); }} catch (e) {{}}
    }});
  }});

  // タブの切り替え。ページ内リンクは、行き先のタブを開いてから移動する
  var tabs = document.querySelectorAll("nav.tabs button");
  function openTab(name, target) {{
    tabs.forEach(function (t) {{ t.setAttribute("aria-selected", t.dataset.tab === name ? "true" : "false"); }});
    document.querySelectorAll(".tab").forEach(function (s) {{ s.hidden = s.dataset.tab !== name; }});
    try {{ localStorage.setItem("jakechan-prompts-tab", name); }} catch (e) {{}}
    if (target) {{
      if (target.tagName === "DETAILS") target.open = true;
      target.scrollIntoView();
    }} else {{ window.scrollTo(0, 0); }}
  }}
  tabs.forEach(function (t) {{ t.addEventListener("click", function () {{ openTab(t.dataset.tab); }}); }});
  document.addEventListener("click", function (event) {{
    var a = event.target.closest('a[href^="#"]');
    if (!a) return;
    var target = document.getElementById(a.getAttribute("href").slice(1));
    if (!target) return;
    event.preventDefault();
    var tab = target.closest(".tab");
    openTab(tab ? tab.dataset.tab : "todo", target);
  }});
  var first = "todo";
  try {{ first = localStorage.getItem("jakechan-prompts-tab") || "todo"; }} catch (e) {{}}
  if (!document.querySelector('.tab[data-tab="' + first + '"]')) first = "todo";
  openTab(first);
}})();
</script>
"""


if __name__ == "__main__":
    DOC.write_text(build_markdown(), encoding="utf-8")
    PAGE.write_text(build_html(), encoding="utf-8")
    print("wrote", DOC.relative_to(ROOT))
    print("wrote", PAGE.relative_to(ROOT))
