"""ジェットコースターの音を、本人が選んだ素材から作る。

    python3 DevTools/Audio/make_coaster.py <電車通過2.mp3> <maou_se_voice_human02.mp3> <出力先のフォルダ>

- se_coaster_up_mix.wav：効果音ラボ「電車通過2」の頭の4.5秒（カタカタ上っていく感じ）。3.3秒から1.2秒でフェードアウト
- se_coaster_scream_mix.wav：魔王魂の叫び声（1人分）を、高さ・出だし・左右・大きさをずらして8人分に重ねた「キャー」
"""
import subprocess, sys
from pathlib import Path
import numpy as np
import soundfile as sf

RATE = 44100

def load(p):
    r = subprocess.run(["ffmpeg", "-v", "error", "-i", str(p), "-ac", "2", "-ar", str(RATE), "-f", "f32le", "-"],
                       capture_output=True, check=True)
    return np.frombuffer(r.stdout, "<f4").reshape(-1, 2).astype(np.float64)

def coaster_up(src):
    x = load(src)[: int(4.5 * RATE)].copy()
    a, b = int(3.3 * RATE), len(x)
    x[a:b] *= np.linspace(1, 0, b - a)[:, None]
    return x

# (高さの倍率, 出だしの遅れ秒, 大きさ, 左右 -1..1)
VOICES = [(1.00, 0.00, 1.00, 0.0), (0.86, 0.10, 0.75, -0.5), (1.14, 0.04, 0.70, 0.45),
          (0.93, 0.22, 0.65, 0.7), (1.24, 0.16, 0.55, -0.7), (0.80, 0.30, 0.60, 0.25),
          (1.07, 0.08, 0.65, -0.25), (1.32, 0.27, 0.45, 0.85)]

def scream(src):
    m = load(src).mean(axis=1)
    out = np.zeros((int(2.4 * RATE), 2))
    for rate, delay, gain, pan in VOICES:
        n = int(len(m) / rate)
        v = np.interp(np.arange(n) * rate, np.arange(len(m)), m) * gain   # 速く読むと高く短く
        s = int(delay * RATE)
        n = min(n, len(out) - s)
        l, r = np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4)
        out[s:s + n, 0] += v[:n] * l * 1.41
        out[s:s + n, 1] += v[:n] * r * 1.41
    return out / np.abs(out).max() * 0.9

if __name__ == "__main__":
    dst = Path(sys.argv[3]); dst.mkdir(parents=True, exist_ok=True)
    sf.write(dst / "se_coaster_up_mix.wav", coaster_up(sys.argv[1]), RATE, subtype="PCM_16")
    sf.write(dst / "se_coaster_scream_mix.wav", scream(sys.argv[2]), RATE, subtype="PCM_16")
