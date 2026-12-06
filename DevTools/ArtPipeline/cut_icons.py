"""Gemini で描いてもらったボタンのアイコンの一覧から、色のカードを除いて絵だけを1つずつ切り抜く。

PC 側の DevTools/Mockups/icons/cut_icons.ps1 をもとに Python にしたもの（スマホ側で使う）。
カードの色の面の内側だけを残すので、カードのふちに触れる絵（鎖など）も切れない。絵の大きさで縮尺を決める。
使い方: python3 DevTools/ArtPipeline/cut_icons.py <一覧の画像> <名前1,名前2,...> [--fill 0.86] [--shadow 14]
  → Assets/Art/UI/Icons/icon_<名前>.png（256x256、透明な背景）。元の画像は Art/Source/ui/icons_<名前1>.<拡張子> に残す。
並び順は、上の段から、左から。
"""
import argparse
import shutil
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from scipy.spatial import ConvexHull
from scipy import ndimage

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Assets" / "Art" / "UI" / "Icons"
SRC = ROOT / "Art" / "Source" / "ui"
SIZE = 256


def kind(px):
    """0 = 白い地・クリーム（絵の中身）, 1 = 黒い線, 2 = それ以外（カードの色）"""
    r, g, b = px[..., 0], px[..., 1], px[..., 2]
    mx = px.max(axis=2)
    k = np.full(r.shape, 2, np.int8)
    cream = (r >= 180) & (g >= 170) & (b >= 130) & (r - b <= 100) & (r - g <= 45)
    k[cream] = 0
    k[mx < 62] = 1
    return k


def find_tiles(px):
    mn, mx = px.min(axis=2), px.max(axis=2)
    paper = (mn > 205) & (mx - mn < 30)
    lab, n = ndimage.label(~paper)
    tiles = []
    for sl in ndimage.find_objects(lab):
        h, w = sl[0].stop - sl[0].start, sl[1].stop - sl[1].start
        if w > 150 and h > 150:
            tiles.append((sl[1].start, sl[0].start, w, h))
    return tiles


def cut(px, tile, fill):
    x0, y0, w, h = tile
    sub = px[y0:y0 + h, x0:x0 + w]
    k = kind(sub)
    # カードの色（いちばん多い色）
    q = (sub[..., 0] >> 4).astype(int) << 8 | (sub[..., 1] >> 4).astype(int) << 4 | (sub[..., 2] >> 4).astype(int)
    vals, counts = np.unique(q[k == 2], return_counts=True)
    best = vals[counts.argmax()]
    card = np.array([((best >> 8) & 15) * 16 + 8, ((best >> 4) & 15) * 16 + 8, (best & 15) * 16 + 8])
    near = ((sub.astype(int) - card) ** 2).sum(axis=2) < 60 * 60
    # カードの色につながっている「それ以外」の色を、カードとして消す
    lab, _ = ndimage.label(k == 2)
    seeds = np.unique(lab[near & (k == 2)])
    gone = np.isin(lab, seeds[seeds > 0])
    # カードの色の面の内側（凸包）だけを残す。カードの黒いふちと影、白い地はその外にある。
    # 鎖のようにカードのふちまで届く絵も、内側の部分は残る
    ys, xs = np.nonzero(gone)
    hull = ConvexHull(np.column_stack([xs, ys]))
    mask = Image.new("L", (w, h), 0)
    ImageDraw.Draw(mask).polygon([(float(xs[i]), float(ys[i])) for i in hull.vertices], fill=255)
    inside = ndimage.binary_erosion(np.asarray(mask) > 0, iterations=3)
    lab, n = ndimage.label(~gone & inside, structure=np.ones((3, 3)))
    sizes = ndimage.sum(np.ones_like(lab), lab, range(n + 1))
    keep = np.isin(lab, [i for i in range(1, n + 1) if sizes[i] >= 80])
    # 絵の真ん中を中心に切り出す。決まった縮尺（カードの幅 × span）だと、はみ出す絵があるので、
    # 絵の大きいほうの辺が切り出す四角の fill（既定 0.86）になるようにする
    ys, xs = np.nonzero(keep)
    side = int(max(xs.max() - xs.min(), ys.max() - ys.min()) / fill)
    ox = (xs.min() + xs.max()) // 2 - side // 2
    oy = (ys.min() + ys.max()) // 2 - side // 2
    out = np.zeros((side, side, 4), np.uint8)
    rim = ndimage.binary_dilation(keep, structure=np.ones((3, 3))) & ~keep
    sxs = np.arange(ox, ox + side)
    valid = (sxs >= 0) & (sxs < w)
    sx = sxs[valid]
    for yy in range(side):
        sy = oy + yy
        if sy < 0 or sy >= h:
            continue
        dst = out[yy, valid]
        kk, rr = keep[sy, sx], rim[sy, sx]
        dst[kk, :3] = sub[sy, sx][kk]
        dst[kk, 3] = 255
        # ふちを1つ分だけ、半分すけた黒でなめらかにする
        dst[rr] = (21, 20, 27, 130)
        out[yy, valid] = dst
    return Image.fromarray(out, "RGBA").resize((SIZE, SIZE), Image.LANCZOS)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("src")
    ap.add_argument("names")
    ap.add_argument("--fill", type=float, default=0.86)
    ap.add_argument("--shadow", type=int, default=14)
    a = ap.parse_args()
    names = a.names.split(",")
    px = np.asarray(Image.open(a.src).convert("RGB"))
    tiles = find_tiles(px)
    if len(tiles) != len(names):
        sys.exit("カードが %d 個見つかった（%d 個のはず）" % (len(tiles), len(names)))
    row_h = tiles[0][3]
    tiles.sort(key=lambda t: (round(t[1] / row_h), t[0]))
    OUT.mkdir(parents=True, exist_ok=True)
    for name, (x, y, w, h) in zip(names, tiles):
        img = cut(px, (x, y, w - a.shadow, h - a.shadow), a.fill)
        dst = OUT / ("icon_" + name + ".png")
        img.save(dst)
        print("icon", name, "->", dst.relative_to(ROOT))
    SRC.mkdir(parents=True, exist_ok=True)
    keep = SRC / ("icons_" + names[0] + Path(a.src).suffix.lower())
    shutil.copyfile(a.src, keep)
    print("source ->", keep.relative_to(ROOT))


if __name__ == "__main__":
    main()
