"""横に何コマか並んだ絵（アニメ用のコマ）を切り分けて取り込む。

    python3 DevTools/ArtPipeline/import_sheet.py <manifest.json>

manifest.json の形:
    {"sheets": [
       {"character": "player", "name": "run", "src": "path/to/sheet.jpg",
        "count": 2,          # 横に並んだコマの数（等分に切る）
        "use": [1],          # 取り込むコマ（1 から）。省くと全部
        "flip": true,        # 左右を反転する（右向きにしたいとき）
        "keepEnclosed": false,  # すき間の背景を消さない（白い服や枕が欠けるとき）
        "floorShadow": true}    # ベッドの下などの床の影（薄い灰色）を消す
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


def main(manifest_path):
    manifest = json.loads(Path(manifest_path).read_text(encoding="utf-8"))
    for sheet in manifest["sheets"]:
        cid, name, src = sheet["character"], sheet["name"], Path(sheet["src"])
        keep = ROOT / "Art" / "Source" / "characters" / f"{cid}_{name}_sheet{src.suffix.lower()}"
        keep.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, keep)

        whole = Image.open(src).convert("RGB")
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

        # コマごとに、絵の左下をそろえて同じ大きさで切る（コマの中で少しずれて描かれていても、切り替えたときに動かない）
        boxes = [f.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox() for f in frames]
        width = max(b[2] - b[0] for b in boxes) + MARGIN * 2
        height = max(b[3] - b[1] for b in boxes) + MARGIN * 2
        out_dir = ROOT / "Assets" / "Art" / "Characters" / cid
        out_dir.mkdir(parents=True, exist_ok=True)
        for number, (frame, box) in enumerate(zip(frames, boxes), start=1):
            dest = out_dir / f"{cid}_{name}{number}.png"
            left, bottom = box[0] - MARGIN, box[3] + MARGIN
            frame.crop((left, bottom - height, left + width, bottom)).save(dest, optimize=True)
            print("frame", cid, name, number, "->", dest.relative_to(ROOT))


if __name__ == "__main__":
    main(sys.argv[1])
