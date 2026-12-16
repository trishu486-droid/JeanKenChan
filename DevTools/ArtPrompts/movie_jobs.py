"""映像の一枚絵を、Codex にまとめて作ってもらうための仕事表を作る。

    python3 DevTools/ArtPrompts/movie_jobs.py

prompts_data.py のプロンプトから、DevTools/ArtPrompts/movie_jobs.json と movie_jobs.md を作る。
Codex（PC）には「DevTools/ArtPrompts/movie_jobs.md を読んで、その通りに作って」と頼む。
貼る絵（refs）はリポジトリの中のパスで書くので、1枚ずつ貼らなくてよい。
"""
import json
from pathlib import Path

import prompts_data as pd

ROOT = Path(__file__).resolve().parents[2]
CH = "Assets/Art/Characters/"
BG = "Assets/Art/Backgrounds/"
PLAYER = CH + "player/player_normal.png"

# 一枚絵ごとの「貼る絵」と「できた絵の置き場所」。refs の中の k〜 は、先に作った一枚絵
MOVIES = {
    "run_live": {
        "mv_rui_k1": [BG + "live_house.png", PLAYER],
        "mv_rui_k2a": [CH + "run/run_normal.png"],
        "mv_rui_k2b": ["k2a", CH + "run/run_normal.png"],
        "cg_run_private_live": [CH + "run/run_normal.png", "k1", PLAYER],
        "mv_rui_k4": ["k3"],
    },
    "ribbon_found": {
        "mv_ribbon_k1": [PLAYER],
        "mv_ribbon_k2": [BG + "riverbank_night.png", CH + "ribbon/ribbon_surprised.png", PLAYER],
        "mv_ribbon_k3": [CH + "ribbon/ribbon_surprised.png"],
        "mv_ribbon_k4a": [CH + "ribbon/ribbon_surprised.png", BG + "riverbank_night.png"],
        "mv_ribbon_k4b": ["k4a", CH + "ribbon/ribbon_surprised.png"],
    },
    "nana_hospital": {
        "mv_nana_k1": [BG + "hospital_room.png"],
        "mv_nana_k2a": [PLAYER],
        "mv_nana_k2b": ["k2a"],
        "mv_nana_k3": ["k1", PLAYER],
    },
}
OUT_NAME = {"cg_run_private_live": "k3"}


def all_screens():
    for _, items in pd.SCREEN_GROUPS:
        for s in items:
            yield s


def main():
    screens = {s["key"]: s for s in all_screens()}
    jobs = []
    for movie, cuts in MOVIES.items():
        folder = "Art/Source/movie/" + movie + "/"
        for key, refs in cuts.items():
            s = screens[key]
            name = OUT_NAME.get(key, key.rsplit("_", 1)[1])
            paths = [folder + r + ".png" if not r.endswith(".png") else r for r in refs]
            for p in paths:
                if not p.startswith("Art/Source/") and not (ROOT / p).exists():
                    raise SystemExit("見つからない: " + p)
            jobs.append({"movie": movie, "id": name, "title": s["title"], "refs": paths,
                         "out": folder + name + ".png", "prompt": pd.screen_prompt(s)})
    (ROOT / "DevTools/ArtPrompts/movie_jobs.json").write_text(
        json.dumps(jobs, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    lines = [
        "# 映像の一枚絵の仕事表（Codex 用）",
        "",
        "このファイルは `python3 DevTools/ArtPrompts/movie_jobs.py` が作る。手で直さない。",
        "",
        "## Codex へのお願い",
        "",
        "- 下の表を上から順に、画像生成（$imagegen）で1枚ずつ作る。`refs` のファイルを参考の絵として渡し、`prompt` をそのまま使う",
        "- `refs` にある `Art/Source/movie/...` の絵は、同じ表の前の行で作った絵。先に作ってから使う",
        "- できた絵は `out` に PNG で保存する（16:9 の横長）。前にあった絵は上書きせず、`_old` を付けて残す",
        "- 人物の顔・髪・服が `refs` の立ち絵と違ったり、手や足がくずれていたら、作り直す",
        "- 主人公（player_normal）は黒髪で、前髪で目が見えない。目は描かない",
        "- 絵ができたら、動画はまだ作らずに止まって、本人に見せる",
        "- `Assets/Scripts/Game/` とデータのファイルは触らない。git の commit と push はしない",
        "",
    ]
    for j in jobs:
        lines += ["## " + j["movie"] + " / " + j["id"] + "：" + j["title"], "",
                  "- refs: " + "、".join("`" + r + "`" for r in j["refs"]),
                  "- out: `" + j["out"] + "`", "", "```", j["prompt"], "```", ""]
    (ROOT / "DevTools/ArtPrompts/movie_jobs.md").write_text("\n".join(lines), encoding="utf-8")
    print("wrote movie_jobs.json / movie_jobs.md (", len(jobs), "枚 )")


if __name__ == "__main__":
    main()
