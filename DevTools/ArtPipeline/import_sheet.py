"""横に何コマか並んだ絵（アニメ用のコマ）を切り分けて取り込む。

    python3 DevTools/ArtPipeline/import_sheet.py <manifest.json>

manifest.json の形:
    {"sheets": [
       {"character": "player", "name": "run", "src": "path/to/sheet.jpg",
        "count": 2,          # 横に並んだコマの数（等分に切る）
        "use": [1],          # 取り込むコマ（1 から）。省くと全部
        "flip": true,        # 左右を反転する（右向きにしたいとき）
        "keepEnclosed": false,  # すき間の背景を消さない（白い服や枕が欠けるとき）
        "floorShadow": true,    # ベッドの下などの床の影（薄い灰色）を消す
        "clearDivider": true,   # コマのあいだの縦の仕切り線を消す
        "align": "overlap",     # コマの位置合わせ。"bbox"（既定。絵の左下をそろえる）か "overlap"（重なりがいちばん大きくなるようにずらす）
        "frame": 2}             # 1コマだけの絵を、すでにある <name>1 に合わせて <name>2 として足す（大きさと置き場所を合わせる）
    ]}

- 元の画像は Art/Source/characters/<character>_<name>_sheet.<拡張子> に残す
- 出力は Assets/Art/Characters/<character>/<character>_<name><番号>.png
- コマは全部同じ大きさで、絵の左下をそろえて切り出す（重ねて切り替えてもずれない）
"""
import json
import shutil
import sys
import tempfile
from pathlib import Path

import numpy as np
from PIL import Image

from import_art import ROOT, cutout

MARGIN = 16


def remove_floor_shadow(img):
    """いちばん下の横に長い線（ベッドの枠の下のふちなど）より下の、薄い灰色を消す。"""
    a = np.asarray(img).copy()
    rgb = a[..., :3].astype(int)
    alpha = a[..., 3]
    opaque = alpha > 128
    cols = np.where(opaque.any(axis=0))[0]
    if len(cols) == 0:
        return img
    width = cols.max() - cols.min()
    dark = (rgb.min(axis=2) < 130) & opaque
    rows = np.where(dark.sum(axis=1) > width * 0.4)[0]
    if len(rows) == 0:
        return img
    y0 = rows.max()
    light_gray = (rgb.min(axis=2) > 195) & (rgb.max(axis=2) - rgb.min(axis=2) < 20)
    below = np.zeros_like(light_gray)
    below[y0 + 1:] = True
    a[..., 3] = np.where(below & light_gray, 0, alpha)
    return Image.fromarray(a, "RGBA")


def clear_divider(whole):
    """上から下まで続く濃い縦線（コマの仕切り）を白で塗る。"""
    a = np.asarray(whole).copy()
    dark = a.min(axis=2) < 110
    cols = np.where(dark.mean(axis=0) > 0.9)[0]
    for x in cols:
        a[:, max(0, x - 3):x + 4] = 255
    return Image.fromarray(a, "RGB")


def best_shift(ref, mov, scale=4):
    """mov をどれだけずらすと ref といちばん重なるか（縮めた不透明部分の相互相関で探す）。"""
    def small(img):
        m = np.asarray(img.getchannel("A").reduce(scale)) > 128
        return m.astype(np.float32)
    a, b = small(ref), small(mov)
    h, w = max(a.shape[0], b.shape[0]) * 2, max(a.shape[1], b.shape[1]) * 2
    fa, fb = np.fft.rfft2(a, (h, w)), np.fft.rfft2(b, (h, w))
    corr = np.fft.irfft2(fa * np.conj(fb), (h, w))
    y, x = np.unravel_index(np.argmax(corr), corr.shape)
    if y > h // 2:
        y -= h
    if x > w // 2:
        x -= w
    return int(x * scale), int(y * scale)


def place(frames, offsets):
    """ずらした位置でまとめて、全コマが入る同じ大きさの窓で切る。"""
    boxes = []
    for f, (dx, dy) in zip(frames, offsets):
        b = f.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
        boxes.append((b[0] + dx, b[1] + dy, b[2] + dx, b[3] + dy))
    left = min(b[0] for b in boxes) - MARGIN
    top = min(b[1] for b in boxes) - MARGIN
    right = max(b[2] for b in boxes) + MARGIN
    bottom = max(b[3] for b in boxes) + MARGIN
    out = []
    for f, (dx, dy) in zip(frames, offsets):
        canvas = Image.new("RGBA", (right - left, bottom - top), (0, 0, 0, 0))
        canvas.paste(f, (dx - left, dy - top), f)
        out.append(canvas)
    return out


def match_existing(frame, existing):
    """すでにあるコマ（existing）と同じ大きさの絵にする。絵の高さをそろえ、下と横のまん中を合わせる。"""
    eb = existing.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
    fb = frame.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
    part = frame.crop(fb)
    k = (eb[3] - eb[1]) / part.height
    part = part.resize((max(1, round(part.width * k)), eb[3] - eb[1]), Image.LANCZOS)
    canvas = Image.new("RGBA", existing.size, (0, 0, 0, 0))
    cx = (eb[0] + eb[2]) // 2
    canvas.paste(part, (cx - part.width // 2, eb[3] - part.height), part)
    return canvas


def main(manifest_path):
    manifest = json.loads(Path(manifest_path).read_text(encoding="utf-8"))
    for sheet in manifest["sheets"]:
        cid, name, src = sheet["character"], sheet["name"], Path(sheet["src"])
        tail = f"{sheet['frame']}" if "frame" in sheet else "_sheet"
        keep = ROOT / "Art" / "Source" / "characters" / f"{cid}_{name}{tail}{src.suffix.lower()}"
        keep.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, keep)

        whole = Image.open(src).convert("RGB")
        if sheet.get("clearDivider"):
            whole = clear_divider(whole)
        count = sheet.get("count", 2)
        cell = whole.width // count
        use = sheet.get("use", list(range(1, count + 1)))
        frames = []
        with tempfile.TemporaryDirectory() as tmp:
            for index in use:
                part = Path(tmp) / f"{index}.png"
                whole.crop(((index - 1) * cell, 0, index * cell, whole.height)).save(part)
                img = cutout(part, remove_enclosed=not sheet.get("keepEnclosed", False))
                if sheet.get("floorShadow"):
                    img = remove_floor_shadow(img)
                if sheet.get("flip"):
                    img = img.transpose(Image.FLIP_LEFT_RIGHT)
                frames.append(img)

        out_dir = ROOT / "Assets" / "Art" / "Characters" / cid
        out_dir.mkdir(parents=True, exist_ok=True)

        if "frame" in sheet:
            # 1コマだけ足す：すでにある <name>1 に大きさと置き場所を合わせる
            existing = Image.open(out_dir / f"{cid}_{name}1.png").convert("RGBA")
            dest = out_dir / f"{cid}_{name}{sheet['frame']}.png"
            match_existing(frames[0], existing).save(dest, optimize=True)
            print("frame", cid, name, sheet["frame"], "->", dest.relative_to(ROOT))
            continue

        if sheet.get("align") == "overlap":
            offsets = [(0, 0)] + [best_shift(frames[0], f) for f in frames[1:]]
            print("shift", cid, name, offsets)
            outs = place(frames, offsets)
        else:
            # コマごとに、絵の左下をそろえて同じ大きさで切る（コマの中で少しずれて描かれていても、切り替えたときに動かない）
            boxes = [f.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox() for f in frames]
            width = max(b[2] - b[0] for b in boxes) + MARGIN * 2
            height = max(b[3] - b[1] for b in boxes) + MARGIN * 2
            outs = []
            for frame, box in zip(frames, boxes):
                left, bottom = box[0] - MARGIN, box[3] + MARGIN
                outs.append(frame.crop((left, bottom - height, left + width, bottom)))
        for number, img in enumerate(outs, start=1):
            dest = out_dir / f"{cid}_{name}{number}.png"
            img.save(dest, optimize=True)
            print("frame", cid, name, number, img.size, "->", dest.relative_to(ROOT))

if __name__ == "__main__":
    main(sys.argv[1])
