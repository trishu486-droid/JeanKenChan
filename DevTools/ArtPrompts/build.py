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
        if c["chibi"]:
            keep, hand = c["chibi"]
            w("バトル用ちびキャラ（" + P.HAND_LABEL[hand] + "）:\n")
            w("```\n" + P.chibi(c["pos"], keep, hand) + "\n```\n")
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


def build_html():
    nav = ['<a class="chip" href="#how">手順</a>', '<a class="chip" href="#standing">立ち絵だけ</a>',
           '<a class="chip" href="#common">共通</a>']
    for c in P.CHARACTERS:
        nav.append('<a class="chip" href="#' + c["id"] + '"><i style="background:' + c["color"][1] + '"></i>'
                   + esc(c["name"]) + '</a>')
    nav += ['<a class="chip" href="#bg">背景</a>', '<a class="chip" href="#screens">画面</a>', '<a class="chip" href="#music">曲</a>', '<a class="chip" href="#finish">仕上げ</a>',
            '<a class="chip" href="#check">見るポイント</a>']

    cards = []
    for c in P.CHARACTERS:
        k = c["id"]
        parts = ['<section class="card" id="' + k + '">',
                 '<header class="card-head"><span class="swatch" style="background:' + c["color"][1] + '"></span>'
                 '<div class="who"><h3>' + esc(c["name"]) + '<small>' + esc(c["full"]) + (('・' + str(c["age"])) if c["age"] else '') + '</small></h3>'
                 '<p class="role">' + esc(c["role"]) + '</p></div>' + done_box(k) + '</header>',
                 '<dl class="facts"><div><dt>イメージカラー</dt><dd>' + esc(c["color"][0]) + '</dd></div>'
                 '<div><dt>ワンポイント</dt><dd>' + esc(c["point"]) + '</dd></div></dl>']
        how = "新しい会話で、そのまま送る（この子が見本になる）" if c.get("base") else "新しい会話で、りぼんの見本の画像を貼ってから送る"
        parts.append('<p class="how">' + esc(how) + '</p>')
        parts.append(prompt_block("p-" + k, char_main(c), "立ち絵"))
        for i, (label, text) in enumerate(c["extras"]):
            parts.append(prompt_block("x-" + k + "-" + str(i), text, label))
        rows = []
        for i, (label, text) in enumerate(c["expressions"]):
            full = P.expression(c["pos"], text)
            rows.append('<li><div class="ex-text"><b>' + esc(label) + '</b><span>' + esc(" ／ ".join(text.split(" || ")[:2])) + '</span></div>'
                        '<button type="button" class="copy small" data-copy-text="' + esc(full) + '" data-copy-name="'
                        + esc(c["name"] + "の「" + label + "」") + '">コピー</button></li>')
        if rows:
            parts.append('<div class="ex"><h4>表情差分<span>立ち絵と同じ会話で、1つずつ</span></h4><ul>' + "".join(rows) + '</ul></div>')
        if c["chibi"]:
            keep, hand = c["chibi"]
            parts.append(prompt_block("c-" + k, P.chibi(c["pos"], keep, hand), "バトル用ちびキャラ（" + P.HAND_LABEL[hand] + "）"))
        if c.get("note"):
            parts.append('<p class="note">' + esc(c["note"]) + '</p>')
        parts.append('</section>')
        cards.append("".join(parts))

    bgs = []
    for label, k, text, note in P.BACKGROUNDS:
        full = text if text.startswith("Turn this") else P.BG_STYLE + " " + text
        bgs.append('<section class="card bg" id="bg-' + k + '"><header class="card-head"><div class="who"><h3>'
                   + esc(label) + '</h3></div>' + done_box("bg-" + k) + '</header>'
                   + prompt_block("b-" + k, full) + ('<p class="note">' + esc(note) + '</p>' if note else '') + '</section>')

    scr = []
    nscreens = 0
    for group, items in P.SCREEN_GROUPS:
        scr.append('<h3 class="sub">' + esc(group) + '</h3>')
        for sc in items:
            nscreens += 1
            k = "ui-" + sc["key"]
            attach = ('<p class="how">貼るもの：' + esc(sc["attach"]) + '</p>') if sc["attach"] else \
                '<p class="how">何も貼らずに送る</p>'
            scr.append('<section class="card" id="' + k + '"><header class="card-head"><div class="who"><h3>'
                       + esc(sc["title"]) + '</h3></div>' + done_box(k) + '</header>' + attach
                       + prompt_block("u-" + sc["key"], P.screen_prompt(sc))
                       + ('<p class="note">' + esc(sc["note"]) + '</p>' if sc["note"] else '') + '</section>')
    scrtips = "".join('<li>' + esc(t) + '</li>' for t in P.SCREEN_TIPS)

    mus = []
    nmusic = 0
    for group, items in P.MUSIC_GROUPS:
        mus.append('<h3 class="sub">' + esc(group) + '</h3>')
        for mu in items:
            nmusic += 1
            k = "mu-" + mu["key"]
            meta = "曲名：" + mu["title"] + ("　／　ループ" if mu["loop"] else "　／　ループしない")
            mus.append('<section class="card" id="' + k + '"><header class="card-head"><div class="who"><h3>'
                       + esc(mu["scene"]) + '</h3></div>' + done_box(k) + '</header>'
                       + '<p class="how">' + esc(meta) + '</p>'
                       + prompt_block("m-" + mu["key"], P.music_prompt(mu))
                       + ('<p class="note">' + esc(mu["note"]) + '</p>' if mu["note"] else '') + '</section>')
    mustips = "".join('<li>' + esc(t) + '</li>' for t in P.MUSIC_TIPS)
    jingles = "".join('<li><b>' + esc(n) + '</b>：' + esc(w_) + '</li>' for n, w_ in P.JINGLES)

    fin = []
    for i, (label, text, note) in enumerate(P.FINISHING):
        fin.append('<section class="card"><header class="card-head"><div class="who"><h3>' + esc(label)
                   + '</h3></div></header>' + prompt_block("f-" + str(i), text) + '<p class="note">' + esc(note) + '</p></section>')

    steps = "".join('<li>' + esc(s) + '</li>' for s in P.WORKFLOW)
    names = {c["id"]: c["name"] for c in P.CHARACTERS}
    standing = "".join(
        '<li><a href="#' + cid + '">' + esc(names[cid]) + '</a>' + ('<span>' + esc(note) + '</span>' if note else '')
        + '</li>' for cid, note in P.STANDING_ORDER)
    checks = "".join('<li>' + esc(s) + '</li>' for s in P.CHECKS)
    tips = "".join('<li>' + esc(s) + '</li>' for s in P.TIPS)

    return TEMPLATE.format(
        nav="".join(nav), steps=steps, standing=standing,
        style=prompt_block("s-style", P.STYLE, "絵柄の指定（各プロンプトに入っている）"),
        styleref=prompt_block("s-ref", P.STYLE_REF, "見本に合わせる一文（りぼん以外の先頭に入っている）"),
        exp=prompt_block("s-exp", P.expression("her", "a small, shy smile"), "表情差分の型"),
        cards="".join(cards), bgs="".join(bgs), fin="".join(fin), checks=checks, tips=tips,
        screens="".join(scr), scrtips=scrtips,
        music="".join(mus), mustips=mustips, jingles=jingles, muscount=nmusic, title=esc(P.TITLE), scrcount=nscreens,
        uistyle=prompt_block("s-ui", P.UI_STYLE, "画面の共通指定（各プロンプトに入っている）"),
        count=len(P.CHARACTERS), bgcount=len(P.BACKGROUNDS),
    )


TEMPLATE = """<title>ジャンブレ！ 絵プロンプト</title>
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
</style>

<div class="wrap">
  <header>
    <h1>ジャンブレ！ 絵プロンプト</h1>
    <p class="lede">Gemini で立ち絵・背景を作るためのプロンプト集。キャラ {count} 人、背景 {bgcount} か所、画面 {scrcount} 枚、曲 {muscount} 曲。「コピー」を押して、そのまま貼り付けて使う。</p>
  </header>

  <nav class="jump" aria-label="ページ内の移動"><div class="chips">{nav}</div></nav>

  <section class="group" id="how">
    <h2>手順</h2>
    <ol class="steps">{steps}</ol>
  </section>

  <section class="group" id="standing">
    <h2>まず通常立ち絵だけ作る</h2>
    <p>1人ごとに新しい会話で、各キャラのいちばん上の「立ち絵」のプロンプトを送る。りぼん以外は、りぼんの完成版を貼ってから。作ったら各カードの「作った」にチェック。</p>
    <ol class="standing">{standing}</ol>
  </section>

  <section class="group" id="common">
    <h2>共通の部分</h2>
    <p>下のキャラのプロンプトには、すでに含まれている。単体で使いたいときのために置いてある。</p>
    {style}
    {styleref}
    {exp}
  </section>

  <section class="group" id="chars">
    <h2>キャラ</h2>
    {cards}
  </section>

  <section class="group" id="bg">
    <h2>背景</h2>
    <p>人物なし、看板は読める文字・ロゴなし、16:9。昼を作ったら、同じ会話で夜版にする。</p>
    {bgs}
  </section>

  <section class="group" id="screens">
    <h2>画面イメージ</h2>
    <p>ゲーム画面のコンセプト画 {scrcount} 枚分。タイトルは「{title}」。主人公は顔を見せない（後ろ姿など）。バトルは格闘ゲーム風。</p>
    <ul class="plain">{scrtips}</ul>
    {uistyle}
    {screens}
  </section>

  <section class="group" id="music">
    <h2>曲（BGM）</h2>
    <p>Gemini（音楽生成）と Suno のどちらでも使える、{muscount} 曲分のプロンプト。全曲に共通の音の方向性が最後に入っている。</p>
    <ul class="plain">{mustips}</ul>
    {music}
    <h3 class="sub">ジングル・効果音（Claude が作る）</h3>
    <ul class="plain">{jingles}</ul>
  </section>

  <section class="group" id="finish">
    <h2>仕上げ</h2>
    {fin}
  </section>

  <section class="group" id="check">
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
}})();
</script>
"""


if __name__ == "__main__":
    DOC.write_text(build_markdown(), encoding="utf-8")
    PAGE.write_text(build_html(), encoding="utf-8")
    print("wrote", DOC.relative_to(ROOT))
    print("wrote", PAGE.relative_to(ROOT))
