"""選んだ効果音を、ゲームで使える形にして取り込む。

    python3 DevTools/Audio/import_se.py <se_manifest.json>

やること（1つずつ）:
- 元のファイルを Art/Source/audio/<id>.<拡張子> に残す
- 頭の無音を切る（鳴り始めが遅れないように）。loop でなければ、後ろの無音も切って短く消す
- 音量をそろえる（いちばん大きい 0.4 秒の平均の大きさを group ごとの目安に合わせる。ピークは -1dB まで）
- 左右がほぼ同じ音はモノラルにする
- 効果音は Assets/Audio/SE/<id>.wav、背景の音（ambience）は Assets/Audio/Ambience/<id>.ogg に書き出す
- 背景の音（ambience）は、終わりと頭を重ねて、ループしてもつなぎ目が聞こえないようにする
"""
import json
import shutil
import subprocess
import sys
from pathlib import Path

import numpy as np
import soundfile as sf

ROOT = Path(__file__).resolve().parents[2]
RATE = 44100
# いちばん大きい 0.4 秒の大きさ（dBFS）の目安
TARGET = {"ui": -20.0, "se": -15.0, "ambience": -24.0}
PEAK_LIMIT = -1.0
LEAD_DB = -50.0   # これより小さい頭の部分は無音とみなす
TAIL_DB = -60.0   # これより小さい後ろの部分は切る
TAIL_FADE = 0.03
XFADE = 2.0       # ループの重ね（秒）


def load(path):
    r = subprocess.run(["ffmpeg", "-v", "error", "-i", str(path), "-ac", "2", "-ar", str(RATE),
                        "-f", "f32le", "-"], capture_output=True, check=True)
    return np.frombuffer(r.stdout, "<f4").reshape(-1, 2).astype(np.float64)


def db(v):
    return 20 * np.log10(max(v, 1e-9))


def momentary_max(x):
    m = x.mean(axis=1)
    w = int(0.4 * RATE)
    if len(m) <= w:
        return db(np.sqrt(np.mean(m ** 2)))
    c = np.concatenate([[0.0], np.cumsum(m ** 2)])
    return db(np.sqrt(((c[w:] - c[:-w]) / w).max()))


def prepare(sound, src):
    x = load(src)
    loop = sound.get("loop", False)
    group = sound.get("group", "se")
    level = np.abs(x).max(axis=1)

    if not loop:
        on = np.where(level > 10 ** (LEAD_DB / 20))[0]
        start = max(0, on[0] - int(0.005 * RATE))
        x = x[start:]

    gain = TARGET[group] - momentary_max(x)
    gain = min(gain, PEAK_LIMIT - db(np.abs(x).max()))
    x = x * 10 ** (gain / 20)

    if not loop:
        level = np.abs(x).max(axis=1)
        on = np.where(level > 10 ** (TAIL_DB / 20))[0]
        x = x[:on[-1] + 1]
        n = min(int(TAIL_FADE * RATE), len(x))
        x[-n:] *= np.linspace(1, 0, n)[:, None]
        n = min(int(0.002 * RATE), len(x))
        x[:n] *= np.linspace(0, 1, n)[:, None]
    elif group == "ambience":
        n = int(XFADE * RATE)
        head, body, tail = x[:n], x[n:-n], x[-n:]
        t = np.linspace(0, np.pi / 2, n)[:, None]
        x = np.concatenate([body, tail * np.cos(t) + head * np.sin(t)])

    side = np.sqrt(np.mean((x[:, 0] - x[:, 1]) ** 2)) / (np.sqrt(np.mean(x.mean(axis=1) ** 2)) + 1e-9)
    if side < 0.1:
        x = x.mean(axis=1, keepdims=True)
    return x, gain


def main(manifest_path):
    manifest = json.loads(Path(manifest_path).read_text(encoding="utf-8"))
    for sound in manifest["sounds"]:
        sid, src = sound["id"], Path(sound["src"])
        keep = ROOT / "Art" / "Source" / "audio" / f"{sid}{src.suffix.lower()}"
        keep.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, keep)

        x, gain = prepare(sound, src)
        if sound.get("group") == "ambience":
            dest = ROOT / "Assets" / "Audio" / "Ambience" / f"{sid}.ogg"
            dest.parent.mkdir(parents=True, exist_ok=True)
            tmp = dest.with_suffix(".tmp.wav")
            sf.write(tmp, x, RATE, subtype="PCM_16")
            subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(tmp), "-c:a", "libvorbis", "-q:a", "5",
                            str(dest)], check=True)
            tmp.unlink()
        else:
            dest = ROOT / "Assets" / "Audio" / "SE" / f"{sid}.wav"
            dest.parent.mkdir(parents=True, exist_ok=True)
            sf.write(dest, x, RATE, subtype="PCM_16")
        print(f"{sid:18s} {len(x) / RATE:6.2f}s {'mono' if x.shape[1] == 1 else 'stereo':6s} "
              f"gain {gain:+5.1f}dB -> {dest.relative_to(ROOT)}")


if __name__ == "__main__":
    main(sys.argv[1])
