"""Gemini などで作った画像を、ゲームの決まった場所に取り込む。

    python3 DevTools/ArtPipeline/import_art.py <manifest.json>

manifest.json の形:
    {"characters": {"ribbon": "path/to/ribbon.jpg", ...},
     "backgrounds": {"denkigai": "path/to/day.jpg", ...},
     "concepts": {"battle": "path/to/battle.jpg", ...},
     "ui": {"lime_phone": "path/to/phone.jpg"},   # UI の部品。まわりの背景だけ透明にして（中の白は残す）、絵のまわりで切る
     "variants": {"ribbon": {"smile": "path/to/smile.jpg", "staff_normal": "...", "chibi": "..."}},
     "arts": {"rapid_blow": "path/to/rapid_blow.jpg"},   # アーツの絵。背景ごと 1024 の正方形にして、ふちを丸くぼかす
     "keepEnclosed": [],   # すき間の背景を消さないキャラ（灰色の服が欠けてしまうとき）
     "tightBackground": [],   # 白い服・薄い色の髪が背景といっしょに消えてしまうキャラ（背景とみなす色の差を TIGHT_NEAR にする）
     "trimVariants": []}   # 透明な余白を切りつめる差分の名前（たぬきの顔 "tanuki" など。TRIM_MARGIN だけ残す）

- 元の画像が Art/Source/ の中にあるとき（characters_v2 など）は、そのまま使ってコピーしない
- 元の画像は Art/Source/ に残す（作り直すときのため。Unity には読み込ませない）
- 元の画像がはじめから透明な背景（四すみが透明な PNG）なら、切り抜かずにそのまま使う（2026-12-18 からの絵はこれ）
- キャラは灰色の背景を透明にして Assets/Art/Characters/<id>/<id>_normal.png に置く（画像の大きさはそのまま）
- 背景は PNG にして Assets/Art/Backgrounds/<id>.png に置く
- 画面イメージ（見た目の参考）は Art/Concept/ に置く
- UI の部品は Assets/Art/UI/<id>.png に置く（スマホの白い画面のように、囲まれた白は消さない）
- アーツの絵は背景を残したまま、ふちを丸くぼかして Assets/Art/UI/Arts/art_<id>.png に置く（1024×1024、枠なし）
"""
import json
import shutil
import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = Path(__file__).resolve().parents[2]

# 背景とみなす色の差（0〜255）。これより近い色が、外側からつながっていれば背景
NEAR = 24
# ここまで離れたら完全に不透明。NEAR との間はなめらかに透ける（ふちの灰色を残さない）
FAR = 70
# キャラの内側に閉じた背景のすき間（脚のあいだ、腕と体のあいだなど）も消す。
# 背景の色にほぼ同じ（差が4以下）で、ある程度大きいかたまりだけ。これより緩めると灰色の服（りぼんのパーカー）まで消える。
# 灰色の服が欠けるキャラは、manifest の keepEnclosed に入れるとすき間を消さない
ENCLOSED_NEAR = 4
# tightBackground のキャラで、外からつながる背景とみなす色の差（白いパーカーや水色の髪に穴があかないように）
TIGHT_NEAR = 8
TIGHT_GROW = 0
# trimVariants で残す透明な余白
TRIM_MARGIN = 8
ENCLOSED_MIN_AREA = 800
# アーツの絵の大きさ（正方形）と、まわりに残す透明な余白
ARTS_SIZE = 1024
# アーツの絵のふちのぼかし。まん中からの距離（ふちの中点 = 1）で、ここまでは不透明、ここで完全に透明
ARTS_FADE_START = 0.55
ARTS_FADE_END = 0.98


def arts_fade_mask():
    """丸くふちをぼかすアルファ（中心は不透明、角は透明。なめらかに変わる）。"""
    y, x = np.mgrid[0:ARTS_SIZE, 0:ARTS_SIZE] / (ARTS_SIZE - 1) * 2 - 1
    t = np.clip((ARTS_FADE_END - np.sqrt(x * x + y * y)) / (ARTS_FADE_END - ARTS_FADE_START), 0, 1)
    return Image.fromarray((t * t * (3 - 2 * t) * 255).astype(np.uint8))
# 外周の薄い枠線を消す幅と、残す不透明さ（0〜1）
EDGE = 4
EDGE_KEEP = 0.8


def cutout(src, remove_enclosed=True, flood_near=NEAR, enclosed_min_area=ENCLOSED_MIN_AREA):
    """flood_near：外からつながる背景とみなす色の差。白っぽい服や薄い髪が背景に近いときは小さくする（ふちのぼかしは NEAR のまま）。"""
    img = np.asarray(Image.open(src).convert("RGB")).astype(np.float32)
    h, w, _ = img.shape
    border = np.concatenate([img[0], img[-1], img[:, 0], img[:, -1]])
    bg = np.median(border, axis=0)
    dist = np.abs(img - bg).max(axis=2)

    near = dist < flood_near
    labels, _ = ndimage.label(near)
    edge_labels = np.unique(np.concatenate([labels[0], labels[-1], labels[:, 0], labels[:, -1]]))
    background = np.isin(labels, edge_labels[edge_labels > 0])
    if flood_near < NEAR and TIGHT_GROW:
        # 狭くしたぶん、キャラのまわりのぼんやりした明るいもや（AI の絵に多い）が残る。
        # ふちから TIGHT_GROW ピクセルまでだけ、NEAR まで背景を広げる。
        # 2026-12-17：30 にしたら、りぼんの水色パーカーの袖・白いかばんのふちまで消えた（本人が PC で確認）。
        # 欠けるよりもやが少し残るほうがよいので 0（広げない）にした
        background = ndimage.binary_dilation(background, iterations=TIGHT_GROW, mask=dist < NEAR)

    # 閉じたすき間：とても背景に近い色の、ある程度大きなかたまり
    very_near = dist < ENCLOSED_NEAR
    gap_labels, count = ndimage.label(very_near & ~background)
    if remove_enclosed and count:
        sizes = ndimage.sum(np.ones_like(dist), gap_labels, index=np.arange(1, count + 1))
        for index, size in enumerate(sizes, start=1):
            if size >= enclosed_min_area:
                background |= gap_labels == index

    alpha = np.ones((h, w), np.float32)
    alpha[background] = 0.0
    # ふち：背景のすぐ外側の数ピクセルは、色の差に応じて半透明にする
    band = ndimage.binary_dilation(background, iterations=3) & ~background
    soft = np.clip((dist - NEAR) / (FAR - NEAR), 0.0, 1.0)
    alpha[band] = np.minimum(alpha[band], soft[band])

    # Gemini の編集画像は、ふちに薄い線（枠）が残ることがある。暗い背景に置くと縦線に見えるので、
    # 外周 EDGE ピクセルのうち半透明のものは消す（キャラ本体が端に触れているところは不透明なので残る）
    frame = np.zeros((h, w), bool)
    frame[:EDGE] = frame[-EDGE:] = True
    frame[:, :EDGE] = frame[:, -EDGE:] = True
    alpha[frame & (alpha < EDGE_KEEP)] = 0.0

    # 半透明のふちから背景の灰色を抜く（暗い背景に置いたときに白っぽく縁取られないように）
    a = alpha[..., None]
    safe = np.where(a > 0.01, a, 1.0)
    rgb = np.where(a > 0.01, (img - (1.0 - a) * bg) / safe, 0.0)
    rgb = np.clip(rgb, 0, 255)
    out = np.dstack([rgb, alpha * 255.0]).astype(np.uint8)
    return Image.fromarray(out, "RGBA")


def keep_source(src, keep):
    """元の画像を Art/Source/ に残す。すでに Art/Source/ の中にあるならそのまま。"""
    if (ROOT / "Art" / "Source") in src.resolve().parents:
        return
    keep.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(src, keep)


def already_transparent(src):
    """はじめから背景が透明な PNG（四すみが透明）なら、そのアルファを使う（切り抜かない）。"""
    img = Image.open(src)
    if img.mode != "RGBA":
        return None
    a = np.asarray(img)[..., 3]
    if max(a[0, 0], a[0, -1], a[-1, 0], a[-1, -1]) > 0:
        return None
    # 不透明のところが 254 などで止まっている絵があるので、ほぼ不透明は 255 にする
    a = np.where(a >= 250, 255, a).astype(np.uint8)
    out = np.asarray(img).copy()
    out[..., 3] = a
    return Image.fromarray(out, "RGBA")


def char_cutout(manifest, cid, src, name="normal"):
    done = already_transparent(src)
    if done is not None:
        return done
    """keepEnclosed にはキャラ（ribbon）・差分の名前（tanuki）・その2つ（ribbon_chibi）のどれでも書ける。
    enclosedMinArea でキャラごとに、消すすき間の大きさの下限を変えられる（白い髪やフリルに穴があくとき大きくする）。"""
    keys = {cid, name, cid + "_" + name}
    return cutout(src, remove_enclosed=not keys & set(manifest.get("keepEnclosed", [])),
                  flood_near=TIGHT_NEAR if cid in manifest.get("tightBackground", []) else NEAR,
                  enclosed_min_area=manifest.get("enclosedMinArea", {}).get(cid, ENCLOSED_MIN_AREA))


def main(manifest_path):
    manifest = json.loads(Path(manifest_path).read_text(encoding="utf-8"))
    for cid, src in manifest.get("characters", {}).items():
        src = Path(src)
        keep_source(src, ROOT / "Art" / "Source" / "characters" / (cid + src.suffix.lower()))
        dest = ROOT / "Assets" / "Art" / "Characters" / cid / (cid + "_normal.png")
        dest.parent.mkdir(parents=True, exist_ok=True)
        char_cutout(manifest, cid, src).save(dest, optimize=True)
        print("character", cid, "->", dest.relative_to(ROOT))
    # 表情差分・服違い・ちびキャラ： {"ribbon": {"smile": "path", "staff_normal": "path", "chibi": "path"}}
    for cid, variants in manifest.get("variants", {}).items():
        for name, src in variants.items():
            src = Path(src)
            keep_source(src, ROOT / "Art" / "Source" / "characters" / (cid + "_" + name + src.suffix.lower()))
            dest = ROOT / "Assets" / "Art" / "Characters" / cid / (cid + "_" + name + ".png")
            dest.parent.mkdir(parents=True, exist_ok=True)
            img = char_cutout(manifest, cid, src, name)
            if name in manifest.get("trimVariants", []):
                box = img.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
                img = img.crop((max(0, box[0] - TRIM_MARGIN), max(0, box[1] - TRIM_MARGIN),
                                min(img.width, box[2] + TRIM_MARGIN), min(img.height, box[3] + TRIM_MARGIN)))
            img.save(dest, optimize=True)
            print("variant", cid, name, "->", dest.relative_to(ROOT))
    for bid, src in manifest.get("backgrounds", {}).items():
        src = Path(src)
        keep_source(src, ROOT / "Art" / "Source" / "backgrounds" / (bid + src.suffix.lower()))
        dest = ROOT / "Assets" / "Art" / "Backgrounds" / (bid + ".png")
        Image.open(src).convert("RGB").save(dest, optimize=True)
        print("background", bid, "->", dest.relative_to(ROOT))
    for uid, src in manifest.get("ui", {}).items():
        src = Path(src)
        keep = ROOT / "Art" / "Source" / "ui" / (uid + src.suffix.lower())
        keep.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, keep)
        img = cutout(src, remove_enclosed=False)
        box = img.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
        margin = 8
        img = img.crop((max(0, box[0] - margin), max(0, box[1] - margin),
                        min(img.width, box[2] + margin), min(img.height, box[3] + margin)))
        dest = ROOT / "Assets" / "Art" / "UI" / (uid + ".png")
        dest.parent.mkdir(parents=True, exist_ok=True)
        img.save(dest, optimize=True)
        print("ui", uid, img.size, "->", dest.relative_to(ROOT))
    # アーツの絵（ジャケッチの詳細の大きな絵）： {"rapid_blow": "path"}
    # 明るいカットイン風の背景ごと使う（切り抜かない）。正方形に切って 1024 にし、ふちを丸くぼかして透明にする（枠なし）。
    # 本人「背景が暗いとわからない」→ 明るい背景のまま、まわりだけ画面になじませる
    for aid, src in manifest.get("arts", {}).items():
        src = Path(src)
        keep = ROOT / "Art" / "Source" / "arts" / (aid + src.suffix.lower())
        keep.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, keep)
        img = Image.open(src).convert("RGBA")
        side = min(img.size)
        left, top = (img.width - side) // 2, (img.height - side) // 2
        img = img.crop((left, top, left + side, top + side)).resize((ARTS_SIZE, ARTS_SIZE), Image.LANCZOS)
        img.putalpha(arts_fade_mask())
        dest = ROOT / "Assets" / "Art" / "UI" / "Arts" / ("art_" + aid + ".png")
        dest.parent.mkdir(parents=True, exist_ok=True)
        img.save(dest, optimize=True)
        print("art", aid, img.size, "->", dest.relative_to(ROOT))
    for name, src in manifest.get("concepts", {}).items():
        src = Path(src)
        dest = ROOT / "Art" / "Concept" / (name + src.suffix.lower())
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, dest)
        print("concept", name, "->", dest.relative_to(ROOT))


if __name__ == "__main__":
    main(sys.argv[1])
