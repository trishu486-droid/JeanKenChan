"""キャラの立ち絵を作り直すための仕事表（Codex 用）を作る。

    python3 DevTools/ArtPrompts/char_jobs.py            # 全員の表と、一覧（char_jobs/README.md）を作る
    python3 DevTools/ArtPrompts/char_jobs.py --status   # PC で：どこまでできたかを出す（out の絵があるか見る）

prompts_data.py のキャラの決まり（見た目・表情・ポーズ・崩れやすいところ）から、
DevTools/ArtPrompts/char_jobs/<id>.json と <id>.md を作る。

- 2026-12-17：りぼん（白髪・水色パーカー・紫のリボン）で絵柄が決まった。ほかの子は、その絵を絵柄の基準として貼る
- 今の立ち絵（Assets/Art/Characters/<id>/）は、見た目（髪型・服・色）の見本として読むだけ。上書きしない
- できた絵は Art/Source/characters_v2/<id>/ に置く。本人が気に入ったら、import_art.py で取り込む
- Codex には1枚ずつ作らせて、本人が見て「OK」なら次の番号へ進む
"""
import json
import sys
from pathlib import Path

import prompts_data as P

ROOT = Path(__file__).resolve().parents[2]
BRANCH = "claude/project-thread-o6zmas"
# 絵柄の基準（りぼんの案E。本人が決めた絵）
ANCHOR = "Art/Source/characters_v2/ribbon/ribbon_normal.png"
ANCHOR_FROM = "Art/Source/characters_v2/ribbon/ribbon_accent5_normal.png"
# 進める順番（ヒロイン → 主人公と友だち → 脇役 → 人でないもの）
ORDER = ["ribbon", "inoue", "mea", "nana", "run", "rui", "hero", "aki", "shal", "koyama", "champion", "prince",
         "kazumi", "fly", "master", "edgar", "yankee", "otaku", "clerk", "bonbori", "balloongirl",
         "wafuwafu", "suzu", "alien"]

# 表には出ているが、prompts_data にプロンプトが無い絵（データでは使っている）
EXTRA = {
    # りぼんの差し色は、案A〜E（うすい紫のヘアピン → 濃い紫のリボン → おへそ → 丈）をためして、案Eに決めた（2026-12-17）
    "inoue": [
        ("noglasses", "メガネなし（山場のあと・決勝）", "normal",
         "Edit the attached image. Keep the same character exactly: same face, hair, outfit, pose, framing, colors and "
         "art style. Only change: she is no longer wearing her glasses at all (remove them completely, no marks left "
         "on her face), so her calm, sharp deep-blue eyes are fully visible. Her free hand that was pushing up the "
         "glasses now rests lightly at her collar. A quiet, open, slightly softer look. Keep these details unchanged: "
         + "deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; navy cardigan over a white blouse "
         "with a navy ribbon tie; dark pleated midi skirt; sheer black tights; brown loafers; exactly one small leather "
         "shoulder bag. Plain solid light gray background."),
        ("shy", "照れ（小さく照れる。メガネあり）", "normal",
         P.expression("her", "a small, shy smile, cheeks lightly flushed, glancing away"
                      " || one hand lightly touching the hair at her ear, the other holding her paperback book (navy cover, green ribbon bookmark) at her side"
                      " || " + P.KEEP_DETAILS["inoue"])),
    ],
}


RUI_SWIM_KEEP = ("short black hair above the collar; light-blue eyes with star-shaped highlights; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it; small silver star earrings; charcoal long-sleeved zip-up rash guard with mint-green zipper and side lines; black knee-length board shorts with mint-green drawstrings; white slides; clearly male, not a girl")

# るい（るんの素顔）は prompts_data にキャラとして無いので、ここで決まりを書く（docs/decisions.md「るい（るんの素顔）の見た目」）
RUI = dict(
    id="rui", name="るい", full="月島 瑠偉（るんの素顔）", age=20, role="るんの素顔。オフの日のアイドルの変装",
    color=("チャコールと水色", "#3A3F47"), point="るんと同じ星のハイライトの水色の目と泣きぼくろ。黒い野球帽とマスク。差し色はるんと同じ銀（星のピアス）",
    pos="his", expressions=[], chibi=None,
    # 2026-12-17：海のデート（外で会って正しく答えたあと）。男の水着だけは落ち着かない、女の子のはもう着ない →「どっちでもない、僕の水着」
    extras=[("水着：海のデート。通常の立ち絵を貼って（swim_normal）",
             "Edit the attached image. Keep the same person exactly: same gentle but clearly male face, light-blue eyes "
             "with star-shaped highlights, the one tiny round mole below the eye, short black hair, small silver star "
             "earrings, body proportions, art style, and full-body framing at the same size. He is a 20-year-old man with a "
             "slender build. Remove the cap and the mask. Change only his outfit to beachwear: a charcoal long-sleeved "
             "zip-up rash guard zipped up to the chest, with a mint-green zipper and thin mint-green lines down the sides, "
             "black knee-length board shorts with mint-green drawstrings, and white slides. Change the pose to standing a "
             "little shyly, one hand holding the opposite elbow, a soft, slightly nervous smile. No logos, no text. Plain "
             "solid light gray background."),
            ("水着：笑顔（swim_smile）", P.expression("his", "a bright, relaxed, happy smile || "
             "one hand raised in a small wave, the other hand at his side || " + RUI_SWIM_KEEP)),
            ("水着：照れ（swim_blush）", P.expression("his", "blushing and looking away, embarrassed but happy || "
             "rubbing the back of his neck with one hand || " + RUI_SWIM_KEEP)),
            ("水着：驚き（swim_surprised）", P.expression("his", "surprised, eyes wide open || "
             "both hands raised in front of his chest, leaning back slightly || " + RUI_SWIM_KEEP))],
    pose="standing casually, one hand in the pocket of his hoodie, the other hand lightly touching the brim of his cap.",
    body=("the off-duty, real self of the idol in the third attached image: a gentle-faced but clearly male 20-year-old "
          "with short black hair above the collar, the same light-blue eyes with star-shaped highlights and exactly one "
          "tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture "
          "as the viewer sees it (a simple dot, not a tear shape). Dressed like an idol hiding on a day off: a black "
          "baseball cap worn low, a black face mask pulled down to his chin, small silver star earrings (the same silver accent as the idol), an oversized "
          "charcoal hoodie with mint-green drawstrings, loose black pants and white sneakers with mint-green soles. "
          "No long hair, no leggings, not a girl."),
)


def jobs_for(cid):
    c = RUI if cid == "rui" else next(x for x in P.CHARACTERS if x["id"] == cid)
    fid = P.EXPRESSION_ID.get(cid, cid)  # ファイルの名前（主人公は player、風船の女の子は girl）
    src = "Assets/Art/Characters/" + fid + "/"
    out = "Art/Source/characters_v2/" + fid + "/"
    jobs = []

    def add(key, title, refs, prompt, note=""):
        name = fid + "_" + key
        jobs.append({"id": name, "title": title, "refs": refs, "out": out + name + ".png",
                     "old": src + name + ".png", "prompt": prompt, "note": note})

    # 1. 通常の立ち絵
    new_normal = out + fid + "_normal.png"
    if cid == "ribbon":
        # 案Eの絵が基準。2026-12-17 本人「りぼんはもうちょっとだけ胸を大きくしたい」ので、体型だけ直す
        add("normal", "通常の立ち絵（案Eの絵から、体型だけ少し直す）", [ANCHOR_FROM],
            "Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors "
            "and art style. She is an adult woman in her twenties. Change only her figure slightly: give her a moderately "
            "full, natural bust in proportion to her body (only slightly fuller than now), with the hoodie fitting "
            "naturally over it. Keep her slender waist and long slim legs. Plain solid light gray background.",
            "案Eの絵を貼って、体型だけ直す。ほかの子の絵柄の基準にもなる1枚")
    else:
        base = P.character_prompt(c["pose"], c["body"], base=True, pos=c["pos"],
                                  nonhuman=c.get("nonhuman", False), child=c.get("child", False))
        old = src + fid + "_normal.png"
        has_old = (ROOT / old).exists()
        who = {"her": "her", "his": "him"}.get(c["pos"], "it")
        lead = ("The first attached image is the art-style reference: match its art style exactly (the same thin, "
                "colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a "
                "light glow, the same amount of fine detail in the clothes, and the same plain light gray background "
                "and full-body framing). Do not copy that girl's face, hair, outfit or body shape: "
                "the body shape and bust size must follow the written description below, not the reference image. ")
        if has_old:
            lead += ("The second attached image shows this character's design: keep the same hairstyle, outfit, "
                     "accessories and colors as in it, but redraw " + who + " completely from scratch in the new art "
                     "style; do not keep the old picture's art style, line weight, shading or face. ")
        lead += ("Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or "
                 "accents), with light, airy colors.\n\n")
        if cid == "rui":
            lead += "The third attached image is the same person as an idol, for the face, eye color and mole. "
        add("normal", "通常の立ち絵（ほかの絵は全部これを元にする）", [ANCHOR] + ([old] if has_old else [])
            + (["Art/Source/characters_v2/run/run_normal.png"] if cid == "rui" else []),
            lead + base, "いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう")

    # 2. 表情差分
    for label, text in c["expressions"]:
        key = label[label.rindex("（") + 1:-1]
        add(key, label, [new_normal], P.expression(c["pos"], text))
    for key, title, ref, prompt in EXTRA.get(cid, []):
        add(key, title, [out + cid + "_" + ref + ".png"], prompt)

    # 3. そのほか（服違い・10歳のころ など）。
    #    「X_normal」や「通常の立ち絵を貼って」の絵がその服の元。同じ頭（X_）の絵は、その元の絵を貼る
    heads = {}
    for label, text in c["extras"]:
        key = label[label.rindex("（") + 1:-1]
        head = key.split("_")[0] if "_" in key else None
        if head and head in heads:
            ref = heads[head]
        else:
            ref = new_normal
            if head:
                heads[head] = out + fid + "_" + key + ".png"
        add(key, label, [ref], text)

    # 3b. 今の絵にはあるが、プロンプトが無い表情（ワフワフさんの表情など）。今の絵を見本にして、同じ表情とポーズにする
    have = {j["id"] for j in jobs} | {fid + "_chibi", fid + "_tanuki"}
    for f in sorted((ROOT / src).glob(fid + "_*.png")):
        if f.stem in have or f.stem.endswith(("1", "2", "3")):
            continue  # 数字で終わるのはジムの特訓などのコマ（この表では作らない）
        old = src + f.name
        add(f.stem[len(fid) + 1:], "今の絵と同じ表情・ポーズ（" + f.stem[len(fid) + 1:] + "）", [new_normal, old],
            "Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, "
            "outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, "
            "the body pose and the hand gestures to match the second attached image as closely as possible. Do not "
            "copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light "
            "gray background.", "プロンプトが無い絵なので、今の絵を見本にしている")

    # 4. バトル用のちびと、たぬきゲームの顔
    if c.get("chibi"):
        keep, hand = c["chibi"]
        add("chibi", "バトル用ちびキャラ（" + P.HAND_LABEL[hand] + "）", [new_normal], P.chibi(c["pos"], keep, hand),
            "白い背景")
    t = [s for _, g in P.SCREEN_GROUPS for s in g if s["key"] == "tanuki_" + cid]
    if t:
        add("tanuki", "たぬきゲームの顔", [out + cid + "_chibi.png"], P.screen_prompt(t[0]), "白い背景。顔だけ")
    return c, jobs


HOWTO = [
    "## 進め方（1枚ずつ、本人が見て OK なら次へ）",
    "",
    "1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる",
    "2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる",
    "3. だめなら「やり直し」を貼って、気になる所を一言そえる",
    "4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ",
    "",
]


def paste_texts(cid, fid):
    md = "DevTools/ArtPrompts/char_jobs/" + cid + ".md"
    return [
        "**最初に送る文**", "", "```",
        "ブランチ " + BRANCH + " を pull して、git lfs pull もして。",
        md + " を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。",
        "```", "",
        "**OK のときに送る文**", "", "```",
        "OK。" + md + " で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。",
        "```", "",
        "**やり直しのときに送る文**（「」の中を書きかえる）", "", "```",
        "やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」",
        "```", "",
    ]


def write_one(cid):
    c, jobs = jobs_for(cid)
    fid = P.EXPRESSION_ID.get(cid, cid)
    d = ROOT / "DevTools/ArtPrompts/char_jobs"
    d.mkdir(exist_ok=True)
    (d / (cid + ".json")).write_text(json.dumps(jobs, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    keep = P.KEEP_DETAILS.get(P.EXPRESSION_ID.get(cid, cid), "") or P.KEEP_DETAILS.get(cid, "")
    lines = [
        "# " + c["name"] + "の立ち絵の作り直し（Codex 用の仕事表）",
        "",
        "このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。",
        "",
    ] + HOWTO + paste_texts(cid, fid) + [
        "## キャラの決まり",
        "",
        "- " + c["full"] + (("（" + str(c["age"]) + "）") if c.get("age") else "") + "。" + c["role"],
        "- イメージカラー：" + c["color"][0] + "（" + c["color"][1] + "）",
        "- ワンポイント：" + c["point"],
    ] + (["- 崩れやすいので必ず守るところ：" + keep] if keep else []) + [
        "- 中身は全部架空。実在のキャラ・ブランドに似せない。絵の中に字・ロゴを入れない",
        "",
        "## Codex へのお願い",
        "",
        "- 絵のファイル（.png）は Git LFS に入っている。中身のない小さいファイルに見えるときは `git lfs pull` してから使う",
        "- **1回に1枚だけ作って、止まって本人に見せる。** 本人が OK と言うまで次の番号に進まない",
        "- `refs` の絵を、書いてある順に参考として渡し、`prompt` を英語のまま使う（言いかえない）",
        "- 絵柄の基準は `" + ANCHOR + "`（りぼん）。線の細さ・色・目・髪・服の描きこみをこの絵にそろえる",
        "- `refs` の `Art/Source/characters_v2/...` は、この表の前の番号で作った絵",
        "- できた絵は `out` に PNG で保存する（縦長 2:3、背景は無地の明るい灰色。ちびとたぬきの顔は白）。同じ名前の絵があるときは、前の絵に `_old` を付けて残す",
        "- 今の絵（`old`）は見本として見るだけ。上書きしない",
        "- 2番からは、顔・髪・服・色が新しい通常の立ち絵（1番）とずれたり、手や足がくずれたら作り直す",
        "- ゲームへの取り込み、`Assets/` の中の変更、git の commit と push はしない",
        "",
        "## 表（" + str(len(jobs)) + "枚）",
        "",
    ]
    for i, j in enumerate(jobs, 1):
        lines += ["### " + str(i) + ". " + j["id"] + "：" + j["title"], "",
                  "- refs: " + "、".join("`" + r + "`" for r in j["refs"]),
                  "- out: `" + j["out"] + "`",
                  "- old（今の絵・見本）: " + ("`" + j["old"] + "`" if (ROOT / j["old"]).exists() else "なし（新しく作る）")]
        if j["note"]:
            lines.append("- メモ：" + j["note"])
        lines.append("")
        if j["prompt"]:
            lines += ["```", j["prompt"], "```", ""]
    (d / (cid + ".md")).write_text("\n".join(lines), encoding="utf-8")
    return c, jobs


def status():
    total = done = 0
    for cid in ORDER:
        _, jobs = jobs_for(cid)
        n = sum(1 for j in jobs if (ROOT / j["out"]).exists())
        nxt = next((i for i, j in enumerate(jobs, 1) if not (ROOT / j["out"]).exists()), None)
        total += len(jobs); done += n
        first = "1番あり" if (ROOT / jobs[0]["out"]).exists() else "1番まだ"
        print(f"{cid:12s} {first}  {n:3d}/{len(jobs):3d}  " + ("おわり" if nxt is None else "次は " + str(nxt) + "番"))
    print(f"ぜんぶで {done}/{total}")


def main():
    if "--status" in sys.argv:
        status()
        return
    missing = [c["id"] for c in P.CHARACTERS if c["id"] not in ORDER] + [x for x in ORDER if x != "rui" and x not in {c["id"] for c in P.CHARACTERS}]
    assert not missing, missing
    rows = []
    total = 0
    for n, cid in enumerate(ORDER, 1):
        c, jobs = write_one(cid)
        total += len(jobs)
        rows.append("| " + str(n) + " | [" + c["name"] + "](" + cid + ".md) | " + str(len(jobs)) + " | " + c["color"][0] + " |")
    readme = [
        "# 立ち絵の作り直し：一覧と順番",
        "",
        "このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。",
        "",
        "- 絵柄の基準：りぼんの通常の立ち絵（`" + ANCHOR + "`。案E `" + ANCHOR_FROM + "` から体型だけ直した1枚。まだ無ければ ribbon.md の1番を先に作る）",
        "- **進める順番（2026-12-17 本人「まとめてでいいよ」）**：まず全員の1番（通常の立ち絵）だけを、下の表の順に作る。全員そろったら、表情や服違い（2番から）をキャラごとにまとめて作る",
        "- どちらも1枚ずつ。本人が見て OK なら次へ",
        "",
        "**1番（通常の立ち絵）を順に作るときに送る文**",
        "",
        "```",
        "ブランチ " + BRANCH + " を pull して、git lfs pull もして。",
        "DevTools/ArtPrompts/char_jobs/README.md の表を上から見て、1番の out の絵がまだ無いキャラの1番を1枚だけ作って止まって見せて。作り方はそのキャラの表の「Codex へのお願い」の通りに。",
        "```",
        "",
        "OK なら同じ文をもう一度貼る。やり直しは「やり直し。さっきの絵を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」」",
        "",
        "**全員そろったあと（表情や服違い）**：各キャラの表の頭の「OK のときに送る文」を使う",
        "",
        "- どこまでできたかは、PC で `python3 DevTools/ArtPrompts/char_jobs.py --status`（out の絵があるかを見る）",
        "- Codex に「今どこまで？」と聞くときは「python3 DevTools/ArtPrompts/char_jobs.py --status を流して教えて」",
        "- 1人ぶん終わったら、次のキャラの表の「最初に送る文」を貼る",
        "- 町の人（野良の相手）や元カノ・刑事などは、まだこの表に入れていない",
        "",
        "| 順 | キャラ | 枚数 | イメージカラー |",
        "|---|---|---|---|",
    ] + rows + ["", "ぜんぶで " + str(total) + " 枚", ""]
    (ROOT / "DevTools/ArtPrompts/char_jobs/README.md").write_text("\n".join(readme), encoding="utf-8")
    print("wrote char_jobs/*.md (", len(ORDER), "人,", total, "枚 )")


if __name__ == "__main__":
    main()
