"""効果音をコードで作る（外の素材は使わない）。

    python3 DevTools/Audio/make_sfx.py <出力フォルダ>

1つの音に何案か作る（<id>_<案>.wav）。決まった案は Assets/Audio/SE/<id>.wav に置く。
44.1kHz・16bit・モノラル。
"""
import sys
import wave
from pathlib import Path

import numpy as np

SR = 44100


def t_of(sec):
    return np.arange(int(SR * sec)) / SR


def midi(n):
    return 440.0 * 2 ** ((n - 69) / 12)


def osc(freq, sec, kind="sine", phase=None):
    """freq は数か、サンプルごとの配列（音程が動く音）"""
    n = int(SR * sec)
    f = np.full(n, freq, float) if np.isscalar(freq) else np.asarray(freq, float)[:n]
    ph = 2 * np.pi * np.cumsum(f) / SR
    if kind == "sine":
        return np.sin(ph)
    if kind == "tri":
        return 2 / np.pi * np.arcsin(np.sin(ph))
    if kind == "square":  # 角を少し丸めた矩形（耳に痛くしない）
        return np.tanh(4 * np.sin(ph))
    if kind == "pulse":
        return np.tanh(5 * (np.sin(ph) + 0.5))
    raise ValueError(kind)


def env(sec, attack=0.004, decay=0.15, hold=0.0):
    t = t_of(sec)
    a = np.clip(t / max(attack, 1e-4), 0, 1)
    d = np.where(t < attack + hold, 1.0, np.exp(-(t - attack - hold) / max(decay, 1e-4)))
    e = a * d
    tail = min(len(e), int(SR * 0.004))  # 最後はプツッと切れないように
    e[-tail:] *= np.linspace(1, 0, tail)
    return e


def tone(note, sec, kind="sine", attack=0.003, decay=0.12, vib=0.0, vib_rate=6.0, harm=None):
    f = midi(note) if note > 20 else note
    freq = f * (1 + vib * np.sin(2 * np.pi * vib_rate * t_of(sec)))
    s = osc(freq, sec, kind)
    for mult, amp in (harm or []):
        s = s + amp * osc(freq * mult, sec, "sine")
    return s * env(sec, attack, decay)


def bell(note, sec, decay=0.5):
    f = midi(note)
    s = np.zeros(int(SR * sec))
    for mult, amp, dk in ((1, 1, 1), (2.76, .45, .5), (5.4, .25, .3), (8.93, .12, .2)):
        s += amp * osc(f * mult, sec) * env(sec, 0.002, decay * dk)
    return s


def marimba(note, sec=0.35):
    f = midi(note)
    s = osc(f, sec) * env(sec, 0.002, 0.16) + 0.35 * osc(f * 4, sec) * env(sec, 0.001, 0.03)
    return s


def seq(parts, total=None):
    """parts = [(開始秒, 音), ...]"""
    end = max(st + len(x) / SR for st, x in parts)
    out = np.zeros(int(SR * (total or end)) + 1)
    for st, x in parts:
        i = int(SR * st)
        j = min(len(out), i + len(x))
        out[i:j] += x[: j - i]
    return out


def glide(f0, f1, sec, curve="exp"):
    t = np.linspace(0, 1, int(SR * sec))
    return f0 * (f1 / f0) ** t if curve == "exp" else f0 + (f1 - f0) * t


def noise(sec, seed=1):
    return np.random.default_rng(seed).uniform(-1, 1, int(SR * sec))


def lowpass(x, cutoff):
    a = np.exp(-2 * np.pi * cutoff / SR)
    y = np.empty_like(x)
    acc = 0.0
    for i, v in enumerate(x):
        acc = (1 - a) * v + a * acc
        y[i] = acc
    return y


def room(x, mix=0.18, sec=0.25):
    """軽い残響（くし形フィルタ4本）"""
    out = np.concatenate([x, np.zeros(int(SR * sec))])
    wet = np.zeros_like(out)
    for ms, g in ((29.7, .5), (37.1, .46), (41.1, .43), (43.7, .4)):
        d = int(SR * ms / 1000)
        buf = out.copy()
        for i in range(d, len(buf)):
            buf[i] += g * buf[i - d]
        wet += buf - out
    return out + mix * wet / 4


def finish(x, peak=0.8):
    x = x - lowpass(x, 25)  # 直流を抜く（矩形波の片寄り）
    n = int(SR * 0.003)
    x[:n] *= np.linspace(0, 1, n)
    x[-n:] *= np.linspace(1, 0, n)
    m = np.max(np.abs(x)) or 1
    return x / m * peak


# ---------------------------------------------------------------- 音
def cursor():
    return {
        "a": finish(tone(88, 0.07, "sine", decay=0.025), 0.55),  # ピッ（やわらかい）
        "b": finish(seq([(0, tone(86, 0.05, "tri", decay=0.02)), (0.035, tone(93, 0.08, "tri", decay=0.035))]), 0.55),  # ピロン
        "c": finish(tone(84, 0.05, "square", decay=0.018), 0.4),  # ピッ（ゲーム機っぽい）
    }


def boke():
    # A：ひゅるる〜（スライドホイッスルが下がる）
    f = glide(1900, 380, 0.7) * (1 + 0.012 * np.sin(2 * np.pi * 9 * t_of(0.7)))
    a = osc(f, 0.7) * env(0.7, 0.01, 0.6, hold=0.35)
    # B：ぼよよ〜ん（バネ）
    tb = t_of(0.75)
    fb = 210 * (1 + 0.45 * np.sin(2 * np.pi * 11 * tb) * np.exp(-tb / 0.3))
    b = (osc(fb, 0.75, "tri") + 0.3 * osc(fb * 2, 0.75)) * env(0.75, 0.003, 0.32)
    # C：ぽわわ〜ん（気の抜けた音）
    tc = t_of(0.9)
    fc = glide(midi(67), midi(60), 0.9) * (1 + 0.035 * np.sin(2 * np.pi * 7 * tc))
    c = (osc(fc, 0.9) + 0.5 * osc(fc * 1.008, 0.9) + 0.2 * osc(fc * 2, 0.9)) * env(0.9, 0.02, 0.5, hold=0.2)
    # D：チーン（しらけた空気）
    d = bell(81, 1.4, decay=0.7)
    return {"a": finish(room(a), .5), "b": finish(b, .75), "c": finish(room(c), .7), "d": finish(room(d, .25), .6)}


def idea():
    # A：ピコーン
    a = seq([(0, tone(84, 0.07, "square", decay=0.04)),
             (0.07, tone(96, 0.6, "square", decay=0.22, vib=0.006, vib_rate=7))])
    # B：キラリン（上がる分散和音＋きらきら）
    notes = [79, 84, 88, 91, 96, 100]
    b = seq([(i * 0.035, tone(n, 0.5, "sine", decay=0.18, harm=[(2, .25)])) for i, n in enumerate(notes)])
    sp = noise(0.5, 3) * env(0.5, 0.01, 0.15)
    sp = sp - lowpass(sp, 6000)
    b = seq([(0, b), (0.12, 0.25 * sp)])
    # C：ピーン（鈴）
    c = seq([(0, bell(93, 0.9, 0.45)), (0.05, 0.6 * bell(100, 0.9, 0.35))])
    return {"a": finish(room(a), .55), "b": finish(room(b, .25), .7), "c": finish(room(c, .2), .65)}


def lime():
    # A：ポロロン（マリンバの4音を2回）
    motif = [(0, 84), (0.12, 88), (0.24, 91), (0.36, 88)]
    a = seq([(st + rep * 0.75, marimba(n)) for rep in (0, 1) for st, n in motif])
    # B：ブルル＋ピロピロ（バイブと短い呼び出し）
    vib = noise(0.35, 5)
    vib = lowpass(vib, 180) * (0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 22 * t_of(0.35)))) * env(0.35, 0.01, 0.3, hold=0.25)
    ring = seq([(i * 0.09, tone(n, 0.09, "tri", decay=0.05)) for i, n in enumerate([88, 91, 88, 91])])
    b = seq([(0, 3 * vib), (0.42, ring), (0.9, 3 * vib), (1.32, ring)])
    # C：ポコン♪（短い通知）
    c = seq([(0, marimba(79, 0.3)), (0.09, marimba(86, 0.45))])
    return {"a": finish(room(a, .15), .7), "b": finish(b, .7), "c": finish(room(c, .15), .7)}


def stat_up():
    # A：上がる分散和音（ド・ミ・ソ・ド）
    a = seq([(i * 0.06, tone(n, 0.35, "square", decay=0.12)) for i, n in enumerate([72, 76, 79, 84])]
            + [(0.24, tone(88, 0.5, "sine", decay=0.25))])
    # B：シュイーン＋ピン（上がるスイープ）
    f = glide(400, 2400, 0.28)
    sw = osc(f, 0.28, "tri") * env(0.28, 0.01, 1.0, hold=0.2)
    b = seq([(0, 0.6 * sw), (0.26, bell(96, 0.7, 0.35)), (0.26, 0.5 * tone(84, 0.5, "sine", decay=0.2))])
    # C：テレレッ↑（はずむ3音）
    c = seq([(0, tone(79, 0.09, "pulse", decay=0.05)), (0.08, tone(83, 0.09, "pulse", decay=0.05)),
             (0.16, tone(86, 0.4, "pulse", decay=0.16, vib=0.005))])
    return {"a": finish(room(a), .55), "b": finish(room(b, .2), .85), "c": finish(room(c), .5)}


def stat_down():
    # A：下がる3音（短調）
    a = seq([(i * 0.11, tone(n, 0.3, "square", decay=0.12)) for i, n in enumerate([67, 63, 58])]
            + [(0.33, tone(55, 0.55, "tri", decay=0.3, vib=0.01, vib_rate=5))])
    # B：ひゅ〜ん↓（しぼむ）
    f = glide(900, 140, 0.6) * (1 + 0.02 * np.sin(2 * np.pi * 8 * t_of(0.6)))
    b = (osc(f, 0.6, "tri") + 0.3 * osc(f * 0.5, 0.6)) * env(0.6, 0.01, 0.4, hold=0.15)
    # C：ブブッ（低いブザー）
    c = seq([(0, tone(43, 0.13, "square", decay=0.1)), (0.17, tone(40, 0.3, "square", decay=0.15))])
    c = lowpass(c, 1400)
    return {"a": finish(room(a), .5), "b": finish(b, .65), "c": finish(c, .7)}


SOUNDS = {
    "se_cursor": cursor,
    "se_boke": boke,
    "se_idea": idea,
    "se_lime": lime,
    "se_stat_up": stat_up,
    "se_stat_down": stat_down,
}


# ---------------------------------------------------------------- ピコピコ（携帯ゲーム機の音源っぽく）
FRAME = 1 / 60  # 音量は1/60秒ごとに16段で変わる（昔のゲーム機の音源の鳴り方）


def pulse(freq, sec, duty=0.25):
    n = int(SR * sec)
    f = np.full(n, freq, float) if np.isscalar(freq) else np.asarray(freq, float)[:n]
    ph = np.cumsum(f) / SR
    return np.where(ph % 1 < duty, 1.0, -1.0)


def chip_env(sec, decay=0.1, hold=0.0):
    t = t_of(sec)
    e = np.floor(t / FRAME) * FRAME  # 1/60秒ごとの段
    e = np.where(e < hold, 1.0, np.exp(-(e - hold) / max(decay, 1e-4)))
    return np.round(e * 15) / 15


def chip(note, sec, duty=0.25, decay=0.08, hold=0.0, vib=0.0):
    f = midi(note) * (1 + vib * np.sin(2 * np.pi * 7 * t_of(sec)))
    return pulse(f, sec, duty) * chip_env(sec, decay, hold)


def arp(notes, step, duty=0.25, decay=0.05, last=None):
    """速い分散和音。last=(秒, 減衰) で最後の音だけ伸ばす"""
    parts = []
    for i, n in enumerate(notes):
        sec, dk = (last if (last and i == len(notes) - 1) else (step * 1.6, decay))
        parts.append((i * step, chip(n, sec, duty, dk)))
    return seq(parts)


def chip_finish(x, peak=0.5):
    return finish(lowpass(x, 9000), peak)


def chip_cursor():
    return {"p": chip_finish(chip(100, 0.045, 0.125, 0.018), 0.38),
            "q": chip_finish(seq([(0, chip(95, 0.03, 0.125, 0.02)), (0.022, chip(100, 0.04, 0.125, 0.018))]), 0.38)}


def chip_boke():
    # ピロロロ↓（速く下がっていく）
    p = arp([91, 89, 87, 85, 83, 81, 79, 77, 75, 73], 0.035, 0.25, 0.05, last=(0.25, 0.1))
    # ポヨン（低い2音が跳ねる）
    f = np.concatenate([glide(midi(60), midi(67), 0.08), glide(midi(67), midi(55), 0.22)])
    q = pulse(f, 0.3, 0.5) * chip_env(0.3, 0.12, 0.08)
    return {"p": chip_finish(p, .45), "q": chip_finish(q, .36)}


def chip_idea():
    # ピロリロリーン（上がる分散和音から、ふるえる高い音）
    p = arp([84, 88, 91, 96, 91, 96], 0.032, 0.125, 0.05, last=(0.45, 0.18))
    q = seq([(0, chip(91, 0.06, 0.25, 0.05)), (0.06, chip(103, 0.5, 0.25, 0.2, hold=0.08, vib=0.008))])
    return {"p": chip_finish(p, .42), "q": chip_finish(q, .4)}


def chip_lime():
    trill = arp([88, 84] * 4, 0.045, 0.25, 0.06)
    p = seq([(0, trill), (0.55, trill)])
    q = seq([(0, chip(91, 0.07, 0.125, 0.06)), (0.08, chip(96, 0.07, 0.125, 0.06)), (0.16, chip(100, 0.3, 0.125, 0.12))])
    return {"p": chip_finish(p, .42), "q": chip_finish(q, .42)}


def chip_up():
    # テレレ・テーン（速く上がって、キラッと伸ばす）
    p = arp([79, 83, 86, 91], 0.04, 0.25, 0.05, last=(0.4, 0.16))
    p = seq([(0, p), (0.12, 0.35 * chip(103, 0.3, 0.125, 0.08))])
    q = seq([(0, chip(84, 0.06, 0.5, 0.05)), (0.06, chip(91, 0.06, 0.5, 0.05)), (0.12, chip(96, 0.35, 0.25, 0.15, vib=0.006))])
    return {"p": chip_finish(p, .42), "q": chip_finish(q, .42)}


def chip_down():
    p = arp([76, 72, 69, 64], 0.07, 0.5, 0.06, last=(0.35, 0.15))
    f = glide(midi(70), midi(50), 0.4)
    q = pulse(f, 0.4, 0.5) * chip_env(0.4, 0.2, 0.1)
    return {"p": chip_finish(p, .42), "q": chip_finish(q, .34)}


CHIP = {"se_cursor": chip_cursor, "se_boke": chip_boke, "se_idea": chip_idea,
        "se_lime": chip_lime, "se_stat_up": chip_up, "se_stat_down": chip_down}


def write(path, x):
    data = (np.clip(x, -1, 1) * 32767).astype("<i2")
    with wave.open(str(path), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(data.tobytes())


def main(out):
    out = Path(out)
    out.mkdir(parents=True, exist_ok=True)
    for sid, make in SOUNDS.items():
        for key, x in {**make(), **CHIP[sid]()}.items():
            write(out / f"{sid}_{key}.wav", x)
            print(sid, key, f"{len(x) / SR:.2f}s")


if __name__ == "__main__":
    main(sys.argv[1])
