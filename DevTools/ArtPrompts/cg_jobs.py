"""イベントCG（物語の山場の一枚絵）を、ChatGPT（Dots）にまとめて作ってもらうための仕事表を作る。

    python3 DevTools/ArtPrompts/cg_jobs.py

prompts_data.py のプロンプトから、DevTools/ArtPrompts/cg_jobs.json と cg_jobs.md を作る。
Dots には「GitHub の trishu486-droid/JeanKenChan の、このブランチの DevTools/ArtPrompts/cg_jobs.md を読んで、その通りに作って」と頼む。
貼る絵（refs）はリポジトリの中のパスで書くので、1枚ずつ貼らなくてよい。
できた絵は Art/Source/backgrounds/<id>.png に置かれるので、import_art.py の "backgrounds" で取り込む。
"""
import json
from pathlib import Path

import prompts_data as pd

ROOT = Path(__file__).resolve().parents[2]
CH = "Assets/Art/Characters/"


def c(name):
    return CH + name.split("_")[0] + "/" + name + ".png"


# 一枚絵ごとの「貼る絵」。prompts_data.py の attach と同じもので、プロンプトに出てくる順（first / second attached image の順）。
# 主人公とあきは、プロンプトの文で描き方を書いてあるので貼らない
CG = {
    "cg_wafu_meet": [c("wafuwafu_normal"), c("girl_normal")],
    "cg_run_reveal": [c("run_surprised"), c("rui_surprised")],
    "cg_tanuki_alley": [c("wafuwafu_blank")],
    "cg_wafu_news": [c("wafuwafu_blank")],
    "cg_interrogation": [c("wafuwafu_inner")],
    "cg_antenna": [],
    "cg_koyama_touge": [c("koyama_blank")],
    "cg_alien": [c("alien_normal"), c("koyama_sad")],
    "cg_champion_cup": [c("champion_normal")],
    "cg_prince_entrance": [c("prince_normal")],
    "cg_inoue_finals": [c("inoue_noglasses")],
    "cg_inoue_confess": [c("inoue_noglasses"), c("inoue_shy")],
    "cg_ribbon_number1": [c("ribbon_smile")],
    "cg_nana_couple": [c("nana_hospital_tearsmile")],
    "cg_mea_rescue": [c("mea_surprised"), c("master_smile"), c("suzu_normal")],
    "cg_end_true": [c("wafuwafu_happy"), c("girl_happy")],
}
# cg_run_private_live（引退ライブ）は、映像の仕事表（movie_jobs.md の run_live / k3）で作る

# 背景（2026-12-17 海のデートで足した分）。CG のあとに同じ表で作る。refs は先に作る背景の out でもよい
BG = {
    "beach": [],
    "beach_evening": ["Art/Source/backgrounds/beach.png"],
}


def all_screens():
    for _, items in pd.SCREEN_GROUPS:
        for s in items:
            yield s


def main():
    screens = {s["key"]: s for s in all_screens()}
    jobs = []
    for key, refs in CG.items():
        s = screens[key]
        for p in refs:
            if not (ROOT / p).exists():
                raise SystemExit("見つからない: " + p)
        jobs.append({"id": key, "title": s["title"], "refs": refs,
                     "out": "Art/Source/backgrounds/" + key + ".png", "prompt": pd.screen_prompt(s)})
    outs = {j["out"] for j in jobs}
    bgs = {k: (label, text) for label, k, text, note in pd.BACKGROUNDS}
    for key, refs in BG.items():
        label, text = bgs[key]
        for p in refs:
            if p not in outs and not (ROOT / p).exists():
                raise SystemExit("見つからない: " + p)
        full = text if text.startswith("Turn this") else pd.BG_STYLE + " " + text
        out = "Art/Source/backgrounds/" + key + ".png"
        outs.add(out)
        jobs.append({"id": key, "title": "背景：" + label, "refs": refs, "out": out, "prompt": full})
    (ROOT / "DevTools/ArtPrompts/cg_jobs.json").write_text(
        json.dumps(jobs, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    lines = [
        "# イベントCGと背景の仕事表（ChatGPT の Dots 用）",
        "",
        "このファイルは `python3 DevTools/ArtPrompts/cg_jobs.py` が作る。手で直さない。",
        "",
        "## お願い",
        "",
        "- 絵のファイル（.png）は Git LFS に入っている。開くと中身のない小さいファイルに見えるときは、`git lfs pull` で取ってきてから使う",
        "- 下の表を上から順に、画像生成で1枚ずつ作る。`refs` のファイルを参考の絵として渡し、`prompt` をそのまま使う（英語のまま、言いかえない）",
        "- `refs` は、プロンプトに出てくる順（first attached image、second attached image …）に並んでいる。この順のまま渡す。`refs` が空の絵は、何も貼らずに作る",
        "- できた絵は `out` に PNG で保存する（16:9 の横長）。前にあった絵は上書きせず、`_old` を付けて残す",
        "- 人物の顔・髪・服が `refs` の立ち絵と違ったり、手や足がくずれていたら、作り直す",
        "- 主人公（player_normal）は黒髪で、前髪で目が見えない。目は描かない",
        "- 絵の中に字・ロゴを入れない（看板・うちわ・テレビの画面も、形だけ）",
        "- 全部できたら止まって、本人に見せる。できた絵は本人がダウンロードできるようにする。ゲームへの取り込みはしない",
        "- `Assets/Scripts/Game/` とデータのファイルは触らない。git の commit と push はしない",
        "- 引退ライブ（cg_run_private_live）は、映像の仕事表（`movie_jobs.md` の run_live / k3）で作る",
        "- 最後の「背景：」の絵は人物なし。`refs` に前の背景の out があるときは、その絵ができてから貼って作る（同じ浜に見えるように）",
        "",
    ]
    for j in jobs:
        lines += ["## " + j["id"] + "：" + j["title"], "",
                  "- refs: " + ("、".join("`" + r + "`" for r in j["refs"]) or "なし"),
                  "- out: `" + j["out"] + "`", "", "```", j["prompt"], "```", ""]
    (ROOT / "DevTools/ArtPrompts/cg_jobs.md").write_text("\n".join(lines), encoding="utf-8")
    print("wrote cg_jobs.json / cg_jobs.md (", len(jobs), "枚 )")


if __name__ == "__main__":
    main()
