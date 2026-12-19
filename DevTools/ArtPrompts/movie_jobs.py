"""映像の一枚絵を、Codex にまとめて作ってもらうための仕事表を作る。

    python3 DevTools/ArtPrompts/movie_jobs.py

prompts_data.py のプロンプトから、DevTools/ArtPrompts/movie_jobs.json と movie_jobs.md を作る。
1枚ごとの枠を Dots などの AI に貼る（参考の絵は GitHub のパスで書く）。
貼る絵（refs）はリポジトリの中のパスで書くので、1枚ずつ貼らなくてよい。
"""
import json
from pathlib import Path

import prompts_data as pd

ROOT = Path(__file__).resolve().parents[2]
CH = "Assets/Art/Characters/"
BG = "Assets/Art/Backgrounds/"
PLAYER = CH + "player/player_normal.png"
REPO = "trishu486-droid/JeanKenChan"
BRANCH = "claude/project-thread-t0a6ps"

# 一枚絵ごとの「貼る絵」と「できた絵の置き場所」。refs の中の k〜 は、先に作った一枚絵（上から順に作る）
# 2026-12-19 本人が決めた映像：りぼん＝河川敷、なーちゃん＝病室の前、めあ＝屋敷の門の前のすず、井上＝決勝の相手は井上、るい＝引退ライブ
MOVIES = {
    "alien_invasion": {
        "mv_alien_k1a": [CH + "koyama/koyama_sad.png"],
        "mv_alien_k1b": ["k1a"],
        "mv_alien_k2a": [],
        "mv_alien_k2b": ["k2a", CH + "alien/alien_normal.png"],
        "mv_alien_k3a": [PLAYER],
        "mv_alien_k3b": ["k3a"],
        "cg_alien": [CH + "alien/alien_normal.png", CH + "koyama/koyama_sad.png"],
        "mv_alien_k4a": ["k4b"],
    },
    "mea_rescue": {
        "mv_mea_k1": [BG + "mansion.png", CH + "master/master_smile.png", CH + "suzu/suzu_normal.png", PLAYER],
        "mv_mea_k2": [PLAYER],
        "cg_mea_rescue": [CH + "mea/mea_surprised.png", CH + "master/master_smile.png", CH + "suzu/suzu_normal.png"],
        "mv_mea_k3": ["k4"],
    },
    "inoue_finals": {
        "mv_inoue_k1a": [],
        "mv_inoue_k1b": ["k1a"],
        "mv_inoue_k2a": [CH + "inoue/inoue_noglasses.png"],
        "mv_inoue_k2b": ["k2a"],
        "mv_inoue_k3a": [CH + "inoue/inoue_normal.png"],
        "mv_inoue_k3b": ["k3a", CH + "inoue/inoue_noglasses.png"],
        "cg_inoue_finals": [CH + "inoue/inoue_noglasses.png"],
        "mv_inoue_k4a": ["k4b"],
    },
    "run_live": {
        "mv_rui_k1": [BG + "live_house.png", PLAYER],
        "mv_rui_k2a": [CH + "run/run_normal.png"],
        "mv_rui_k2b": ["k2a", CH + "run/run_normal.png"],
        "cg_run_private_live": [CH + "run/run_normal.png", PLAYER],
        "mv_rui_k4": [CH + "run/run_normal.png"],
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
OUT_NAME = {"cg_run_private_live": "k3", "cg_mea_rescue": "k4", "cg_inoue_finals": "k4b", "cg_alien": "k4b"}


# 紙芝居（2026-12-19 本人：動画AIはやめて、一枚絵をズーム・パン・フェードでつないで映像にする。Codex が作る）
# 1行＝1枚：(絵, 秒, 動き, 次の絵へのつなぎ)。動きの % は絵の大きさ（100% = 絵の全体）
KAMISHIBAI_RULES = [
    "1920x1080、30fps、H.264 の mp4。音は付けない（音はゲームで入れる）",
    "一枚絵は 16:9 のまま使い、黒い帯や切れ目を出さない。ズームは必ず 100% 以上（絵の外が見えないように）",
    "動きはゆっくり、なめらかに（ffmpeg の zoompan を使うなら、先に絵を 4 倍に大きくしてから動かし、最後に 1920x1080 に縮める。そうしないと画面がガタガタする）",
    "動きの始めと終わりは、ふわっと（ease-in-out）。急に止まったり、急に動き出したりしない",
    "「フェード」は前の絵と次の絵を重ねて入れかえる（クロスフェード）。「カット」はすぐ切りかえる。「白フラッシュ」は一瞬だけ白くして切りかえる",
    "最後の絵は、最後のコマで必ず 100%（絵の全体）・中央にもどして止める。ゲームの会話の画面に、つなぎ目なく戻るため",
    "絵に字・ロゴ・字幕を足さない。色や明るさは変えない（フェードと白フラッシュだけ）",
]
KAMISHIBAI = {
    "alien_invasion": [
        ("k1a", 2.5, "100% → 104%。主人公の背中に向かって、ゆっくり寄る", "フェード 1.0 秒"),
        ("k1b", 2.0, "104% → 108%。上の空の光の輪に向かって寄る", "白フラッシュ 0.2 秒"),
        ("k2a", 1.5, "100% → 103%。光の柱を見上げたまま", "フェード 0.8 秒"),
        ("k2b", 2.0, "103% → 110%。光の中の影に向かって寄る", "カット"),
        ("k3a", 1.0, "100% → 102%。ほとんど止まったまま", "フェード 0.4 秒"),
        ("k3b", 1.5, "102% → 106%。光るロボの目に向かって寄る", "白フラッシュ 0.3 秒"),
        ("k4a", 2.0, "108% → 104%。ゆっくり引く", "フェード 0.8 秒"),
        ("k4b", 3.0, "104% → 100%。ゆっくり引いて、最後は絵の全体で 0.8 秒止める", "（終わり）"),
    ],
    "inoue_finals": [
        ("k1a", 2.5, "100% → 108%。舞台の真ん中に向かって、ゆっくり寄る", "フェード 0.8 秒"),
        ("k1b", 2.0, "108% → 114%。奥の通路の光に向かって、さらに寄る", "白フラッシュ 0.2 秒"),
        ("k2a", 2.0, "100% → 104%。真ん中の人影に向かって、ほんの少し寄る", "フェード 1.0 秒"),
        ("k2b", 2.0, "104% → 110%。人影に向かって寄る（近づいてくるように見せる）", "カット"),
        ("k3a", 1.5, "100% → 102%。ほとんど止まったまま", "フェード 0.4 秒"),
        ("k3b", 2.0, "102% → 108%。目に向かって、ゆっくり寄る", "白フラッシュ 0.2 秒"),
        ("k4a", 1.0, "106% → 104%。少しだけ引く", "フェード 0.5 秒"),
        ("k4b", 3.0, "104% → 100%。ゆっくり引いて、最後は絵の全体で 0.8 秒止める", "（終わり）"),
    ],
}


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
        "# 映像の一枚絵の仕事表",
        "",
        "このファイルは `python3 DevTools/ArtPrompts/movie_jobs.py` が作る。手で直さない。",
        "",
        "1枚ごとのコードの枠を、そのまま Dots などの AI に貼る。参考の絵は GitHub のパスで書いてあるので、絵を貼らなくてよい。",
        "",
        "2026-12-19：立ち絵を新しい絵柄にしたので、前に作った一枚絵は使わず、5本とも全部作り直す（前の絵は `_old` を付けて残す）。顔・髪・服・色は、貼る立ち絵（今の絵）に合わせる。",
        "`Art/Source/movie/...` の参考の絵は、前の行で作った絵。リポジトリに無いときは、その絵だけ貼る。",
        "",
    ]
    for j in jobs:
        refs = []
        for n, r in enumerate(j["refs"], 1):
            if r.startswith("Art/Source/"):
                refs.append(str(n) + ". " + r + " (the picture you made in the earlier step; if it is not in the repository, I will attach it)")
            else:
                refs.append(str(n) + ". " + r)
        head = ("Make one image. Reference images are in the GitHub repository " + REPO + ", branch " + BRANCH
                + ". The image files are stored with Git LFS, so fetch the real files (git lfs pull), not the small pointer files. "
                + "Use these files as the attached images, in this order (\"the attached image\" means number 1, "
                + "\"the second attached image\" means number 2, and so on):\n" + "\n".join(refs)
                + "\nGive me the finished image as a 16:9 PNG named " + j["out"].rsplit("/", 1)[1]
                + ". Do not change anything in the repository.")
        lines += ["## " + j["movie"] + " / " + j["id"] + "：" + j["title"], "",
                  "保存先：`" + j["out"] + "`", "", "```", head, "", j["prompt"], "```", ""]
    # 紙芝居（一枚絵をつないで映像にする）
    lines += ["# 紙芝居（一枚絵が全部できてから、つないで映像にする）", "",
              "動画のAIは使わない。一枚絵をズーム・パン・フェードでつないで、1本の映像にする。", "", "決まり：", ""]
    lines += ["- " + r for r in KAMISHIBAI_RULES] + [""]
    for movie, shots in KAMISHIBAI.items():
        folder = "Art/Source/movie/" + movie + "/"
        total = sum(sec for _, sec, _, _ in shots)
        lines += ["## " + movie + "（約" + str(round(total)) + "秒）", "",
                  "保存先：`" + folder + movie + ".mp4`", "",
                  "| 順 | 絵 | 秒 | 動き | 次へのつなぎ |", "|---|---|---|---|---|"]
        for n, (img, sec, move, tr) in enumerate(shots, 1):
            lines.append("| " + str(n) + " | `" + folder + img + ".png` | " + str(sec) + " | " + move + " | " + tr + " |")
        lines.append("")
    # 動画のプロンプト（動画のAIを使うときだけ。今は使わない）
    lines += ["# 動画のAIのプロンプト（今は使わない。紙芝居にした。2026-12-19）", ""]
    for movie in MOVIES:
        vids = [sc for k, sc in screens.items() if sc["kind"] == "art" and "_v" in k
                and k.startswith("mv_" + {"run_live": "rui", "ribbon_found": "ribbon", "nana_hospital": "nana", "mea_rescue": "mea", "inoue_finals": "inoue", "alien_invasion": "alien"}[movie] + "_v")]
        for sc in vids:
            lines += ["## " + movie + " / " + sc["key"].rsplit("_", 1)[1] + "：" + sc["title"], "",
                      "使う一枚絵：" + (sc["attach"] or ""), "", "```", sc["body"], "```", ""]
    (ROOT / "DevTools/ArtPrompts/movie_jobs.md").write_text("\n".join(lines), encoding="utf-8")
    print("wrote movie_jobs.json / movie_jobs.md (", len(jobs), "枚 )")


if __name__ == "__main__":
    main()
