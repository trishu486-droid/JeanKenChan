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
# 彼女ごとの5枚（2026-12-19 本人が選んだ）。序盤・夏祭り・海・デートの小さいイベント・クライマックス。表のいちばん上に出す
HEROINE_CG = {
    "cg_ribbon_neighbor": [c("ribbon_normal")],
    "cg_ribbon_festival": [c("ribbon_normal")],
    "cg_ribbon_beach": [c("ribbon_swim_normal")],
    "cg_ribbon_movie": [c("ribbon_eyesclosed")],
    "cg_ribbon_number1": [c("ribbon_smile")],
    "cg_ribbon_cosplay": [c("ribbon_normal")],
    "cg_mea_costume": [c("mea_normal")],
    "cg_nana_courtyard": [c("nana_hospital_smile")],
    "cg_nana_festival": [c("nana_smile")],
    "cg_nana_beach": [c("nana_swim_smile")],
    "cg_nana_couple": [c("nana_hospital_tearsmile")],
    "cg_nana_maid": [c("nana_maid_smile"), c("mea_smile")],
    "cg_mea_beach": [c("mea_swim_smile")],
    "cg_mea_festival": [c("mea_casual_smile")],
    "cg_mea_suzu": [c("mea_casual_smile"), c("suzu_normal"), c("shal_smile")],
    "cg_mea_discharge": [c("mea_casual_smile")],
    "cg_mea_cheki": [c("mea_smile")],
    "cg_inoue_beach": [c("inoue_swim_normal")],
    "cg_inoue_festival": [c("inoue_normal")],
    "cg_inoue_towel": [c("inoue_blush")],
    "cg_inoue_aan": [c("inoue_blush")],
    "cg_inoue_confess": [c("inoue_noglasses"), c("inoue_shy")],
    "cg_rui_goods": [c("rui_surprised"), c("otaku_angry")],
    "cg_rui_festival": [c("rui_smile")],
    "cg_run_beach": [c("run_swim_smile")],
    "cg_rui_outside": [c("rui_sad")],
    "cg_rui_cap": [c("rui_smile")],
}

# 男友だちと大会（2026-12-19 本人：前のおすすめのまま）
FRIEND_CG = {
    "cg_aki_match": [c("aki_serious")],
    "cg_shal_stream": [c("shal_smile")],
    "cg_fly_dawn": [c("fly_smile")],
    "cg_prince_entrance": [c("prince_normal")],
    "cg_kazumi_semi": [c("kazumi_normal")],
    "cg_champion_finals": [c("champion_calm"), c("prince_smile"), c("aki_grin")],
}

# ほかのイベントCG
CG = {
    "cg_wafu_meet": [c("wafuwafu_normal"), c("girl_normal")],
    "cg_run_reveal": [c("run_surprised"), c("rui_surprised")],
    "cg_tanuki_alley": [c("wafuwafu_blank")],
    "cg_wafu_news": [c("wafuwafu_blank")],
    "cg_interrogation": [c("wafuwafu_inner")],
    "cg_antenna": [],
    "cg_koyama_touge": [c("koyama_blank")],
    "cg_champion_cup": [c("champion_normal")],
    "cg_end_true": [c("wafuwafu_happy"), c("girl_happy")],
}
# 映像の中で作るもの（movie_jobs.md）：cg_run_private_live（引退ライブ k3）・cg_inoue_finals（決勝の井上 k4）・cg_mea_rescue（屋敷 k4）・cg_alien（宇宙人 k4b）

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
    for key, refs in list(HEROINE_CG.items()) + list(FRIEND_CG.items()) + list(CG.items()):
        s = screens[key]
        for p in refs:
            if not (ROOT / p).exists():
                raise SystemExit("見つからない: " + p)
        jobs.append({"id": key, "group": "heroine" if key in HEROINE_CG else ("friend" if key in FRIEND_CG else "other"), "title": s["title"], "refs": refs,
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
        jobs.append({"id": key, "group": "bg", "title": "背景：" + label, "refs": refs, "out": out, "prompt": full})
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
        "- 引退ライブ（cg_run_private_live）・決勝の井上（cg_inoue_finals）・屋敷の窓（cg_mea_rescue）・宇宙人（cg_alien）は、映像の仕事表（`movie_jobs.md`）で作る",
        "- 表は3つに分かれている：「彼女のCG」「男友だちと大会のCG」「ほかのCG」「背景」。頼まれた分だけ作る",
        "- 最後の「背景：」の絵は人物なし。`refs` に前の背景の out があるときは、その絵ができてから貼って作る（同じ浜に見えるように）",
        "",
    ]
    heads = {"heroine": "# 彼女のCG（1人5枚。2026-12-19 本人が選んだ）", "friend": "# 男友だちと大会のCG（2026-12-19）", "other": "# ほかのCG",
             "bg": "# 背景"}
    group = None
    for j in jobs:
        if j["group"] != group:
            group = j["group"]
            lines += [heads[group], ""]
        lines += ["## " + j["id"] + "：" + j["title"], "",
                  "- refs: " + ("、".join("`" + r + "`" for r in j["refs"]) or "なし"),
                  "- out: `" + j["out"] + "`", "", "```", j["prompt"], "```", ""]
    (ROOT / "DevTools/ArtPrompts/cg_jobs.md").write_text("\n".join(lines), encoding="utf-8")
    print("wrote cg_jobs.json / cg_jobs.md (", len(jobs), "枚 )")


if __name__ == "__main__":
    main()
