"""キャラの立ち絵を作り直すための仕事表（Codex 用）を作る。

    python3 DevTools/ArtPrompts/char_jobs.py inoue

prompts_data.py のキャラの決まり（見た目・表情・ポーズ・崩れやすいところ）から、
DevTools/ArtPrompts/char_jobs/<id>.json と <id>.md を作る。
Codex（PC）には「DevTools/ArtPrompts/char_jobs/<id>.md を読んで、その通りに作って」と頼む。

- 今の立ち絵（Assets/Art/Characters/<id>/）は見本として読むだけ。上書きしない
- できた絵は Art/Source/characters_v2/<id>/ に置く。本人が気に入ったら、import_art.py で取り込む
- 2026-12-17：まず井上だけで試す。絵柄が決まったら、ほかの子にも広げる
"""
import json
import sys
from pathlib import Path

import prompts_data as P

ROOT = Path(__file__).resolve().parents[2]

# 表には出ているが、prompts_data にプロンプトが無い絵（データでは使っている）
EXTRA = {
    # 2026-12-17：水色と白だけで少し冷たいので、差し色を1つ足した案（本人「差し色足した案もあげておいて」）。
    # ほかのヒロインの色（めあ＝ピンク、るん＝パステル水色、井上＝紺、なーちゃん＝黄色）とかぶらない、うすい紫にした
    "ribbon": [
        ("accent_normal", "差し色の案A：ヘアピンだけうすい紫（今の水色版は残す）", "normal",
         "Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and "
         "art style. Change only one small detail: the small hair clip above her ribbon becomes a soft lavender color "
         "(a gentle pastel purple) and takes the shape of a small music note. Everything else, including the cyan hair "
         "ribbon, the cyan inner hair color and the sky-blue hoodie, stays exactly as it is. Plain solid light gray "
         "background."),
        ("accent2_normal", "差し色の案B：ヘアピンと袖の音符をうすい紫", "normal",
         "Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and "
         "art style. Change only two small details to a soft lavender color (a gentle pastel purple): the small hair "
         "clip above her ribbon becomes a lavender music-note-shaped clip, and the small music-note print on her hoodie "
         "sleeve becomes lavender. Everything else, including the cyan hair ribbon, the cyan inner hair color and the "
         "sky-blue hoodie, stays exactly as it is. Plain solid light gray background."),
        # 案Bは紫がうすく小さくて目立たなかった（2026-12-17）。顔の近くで形も大きい、髪のリボンを濃いめの紫にする
        ("accent3_normal", "差し色の案C：髪のリボンを濃いめの紫（いちばん目立つ）", "normal",
         "Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and "
         "art style. Change only the color of the thin ribbon tied in a small bow on one side of her hair: make it a "
         "clear, medium violet purple (richer and more saturated than lavender, clearly purple at a glance, not pink, "
         "not blue). Make the bow slightly bigger so it stands out next to her face, with its two short tails hanging "
         "down. Everything else, including the cyan hair clip, the cyan inner hair color, the white headphones and the "
         "sky-blue hoodie, stays exactly as it is. Plain solid light gray background."),
        # 案Cは紫が強すぎ、白いシャツでおへそが隠れた（本人「ちょっと主張しすぎるか、あとおへそ見えなくなってる」）
        ("accent4_normal", "差し色の案D：リボンを少しおさえた紫＋おへそが見える丈", "normal",
         "Edit the attached image. Keep the same face, hair, pose, framing, colors and art style. Change only two "
         "things. 1) The thin ribbon tied in a small bow on one side of her hair becomes a soft, muted violet purple: "
         "clearly purple, but gentle and a little dusty, between pale lavender and vivid violet, keeping the bow its "
         "original small size. 2) Remove the white shirt or top under the hoodie completely: the cropped sky-blue "
         "hoodie now ends just above her navel, showing a little of her bare midriff between the hoodie hem and the "
         "skirt belt. Everything else, including the cyan hair clip, the cyan inner hair color, the white headphones, "
         "the sky-blue hoodie and the navy skirt, stays exactly as it is. Plain solid light gray background."),
        # 案Dはおへそが見えすぎた（本人「少し肌が見えるくらいかな」）。案Dの絵を元に、丈だけ少しのばす
        ("accent5_normal", "差し色の案E：案Dの丈を少しのばす（少し肌が見えるくらい）", "accent4_normal",
         "Edit the attached image. Keep everything exactly the same: same face, hair, purple hair ribbon, outfit, "
         "pose, framing, colors and art style. Change only the length of the sky-blue hoodie: make its hem a little "
         "longer so it ends just above the skirt's white belt, leaving only a thin strip of bare skin (about two "
         "fingers wide) between the hoodie and the skirt. Her navel is no longer visible. Do not add any shirt or top "
         "under the hoodie. Plain solid light gray background."),
    ],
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
                      " || one hand lightly touching the hair at her ear, the other holding her notebook at her side"
                      " || " + P.KEEP_DETAILS["inoue"])),
    ],
}


def jobs_for(cid):
    c = next(x for x in P.CHARACTERS if x["id"] == cid)
    src = "Assets/Art/Characters/" + cid + "/"
    out = "Art/Source/characters_v2/" + cid + "/"
    jobs = []

    def add(key, title, refs, prompt, note=""):
        name = cid + "_" + key
        jobs.append({"id": name, "title": title, "refs": refs, "out": out + name + ".png",
                     "old": src + name + ".png", "prompt": prompt, "note": note})

    # 1. 通常の立ち絵：今の絵は見た目の見本。絵柄はプロンプトの STYLE で新しく描く
    base = P.character_prompt(c["pose"], c["body"], base=True, pos=c["pos"])
    # 2026-12-17：絵柄そのものを今っぽいギャルゲー絵に変える。今の絵は見た目（髪型・服・色）の見本だけにする
    redraw = ("Use the attached image only as a reference for this character's design: hairstyle, outfit, accessories "
              "and colors. Redraw her completely from scratch in the new art style described below. Do not keep the "
              "old picture's art style, line weight, shading or face; this must look like a different, more modern "
              "artist drew it.\n\n")
    add("normal", "通常の立ち絵（ほかの絵は全部これを元にする）", [src + cid + "_normal.png"], redraw + base,
        "いちばん大事な1枚。できたら、ほかを作る前に止まって本人に見せる")
    new_normal = out + cid + "_normal.png"

    # 2. 表情差分
    for label, text in c["expressions"]:
        key = label[label.rindex("（") + 1:-1]
        add(key, label, [new_normal], P.expression(c["pos"], text))
    for key, title, ref, prompt in EXTRA.get(cid, []):
        add(key, title, [out + cid + "_" + ref + ".png"], prompt)

    # 3. そのほか（10歳のころ など）。「上の〜を作った会話で」のものは、1つ前の絵を貼る
    prev = None
    for label, text in c["extras"]:
        key = label[label.rindex("（") + 1:-1]
        ref = new_normal if prev is None or "通常の立ち絵" in label else prev
        add(key, label, [ref], text)
        if "会話で" not in label:
            prev = out + cid + "_" + key + ".png"  # 「上の〜を作った会話で」の絵は、その元の絵を貼る

    # 4. バトル用のちびと、たぬきゲームの顔
    if c.get("chibi"):
        keep, hand = c["chibi"]
        add("chibi", "バトル用ちびキャラ（" + P.HAND_LABEL[hand] + "）", [new_normal], P.chibi(c["pos"], keep, hand),
            "白い背景")
    t = [s for _, g in P.SCREEN_GROUPS for s in g if s["key"] == "tanuki_" + cid]
    if t:
        add("tanuki", "たぬきゲームの顔", [out + cid + "_chibi.png"], P.screen_prompt(t[0]), "白い背景。顔だけ")
    return c, jobs


def main():
    cid = sys.argv[1] if len(sys.argv) > 1 else "inoue"
    c, jobs = jobs_for(cid)
    d = ROOT / "DevTools/ArtPrompts/char_jobs"
    d.mkdir(exist_ok=True)
    (d / (cid + ".json")).write_text(json.dumps(jobs, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    keep = P.KEEP_DETAILS.get(cid, "")
    lines = [
        "# " + c["name"] + "の立ち絵の作り直し（Codex 用の仕事表）",
        "",
        "このファイルは `python3 DevTools/ArtPrompts/char_jobs.py " + cid + "` が作る。手で直さない。",
        "",
        "## キャラの決まり",
        "",
        "- " + c["full"] + "（" + str(c["age"]) + "）。" + c["role"],
        "- イメージカラー：" + c["color"][0] + "（" + c["color"][1] + "）",
        "- ワンポイント：" + c["point"],
        "- 崩れやすいので必ず守るところ：" + keep,
        "- 中身は全部架空。実在のキャラ・ブランドに似せない。絵の中に字・ロゴを入れない",
        "",
        "## Codex へのお願い",
        "",
        "- 絵のファイル（.png）は Git LFS に入っている。中身のない小さいファイルに見えるときは `git lfs pull` してから使う",
        "- 下の表を上から順に、画像生成で1枚ずつ作る。`refs` の絵を参考に渡し、`prompt` を英語のまま使う",
        "- `refs` の `Art/Source/characters_v2/...` は、この表の前の行で作った絵。先に作ってから使う",
        "- **1枚目（通常の立ち絵）ができたら、いったん止まって本人に見せる。** 本人がよいと言ってから残りを作る",
        "- できた絵は `out` に PNG で保存する（縦長 2:3、背景は無地の明るい灰色。ちびとたぬきの顔は白）",
        "- 今の絵（`old`）は見本として見るだけ。上書きしない",
        "- 絵柄は今の絵とわざと変える（今っぽいギャルゲーの絵。線が細く、色がやわらかく、目のハイライトが多い）。今の絵は髪型・服・色の見本\n- 2枚目からは、顔・髪・服・色が新しい通常の立ち絵とずれたり、手や足がくずれたら作り直す",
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
        lines += ["", "```", j["prompt"], "```", ""]
    (d / (cid + ".md")).write_text("\n".join(lines), encoding="utf-8")
    print("wrote char_jobs/" + cid + ".md (", len(jobs), "枚 )")


if __name__ == "__main__":
    main()
