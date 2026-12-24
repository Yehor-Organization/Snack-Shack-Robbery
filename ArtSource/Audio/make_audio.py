"""Composes and records all music and sounds of Snack Shack Robbery into Assets/Resources/Audio.
Run with Blender, which brings numpy and an Ogg writer:
    blender-launcher --background --python ArtSource/Audio/make_audio.py -- [names]
"""
import os, sys, math, traceback
import numpy as np
import aud

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "..", "Assets", "Resources", "Audio")
R = 44100
rng = np.random.default_rng(7)
hz = lambda n: 440.0 * 2 ** ((n - 69) / 12)
T = lambda s: np.arange(int(s * R)) / R


# ---------------------------------------------------------------- tools
def band(x, lo=None, hi=None, soft=.35):
    """Filters in one go, with soft edges. Wraps round, so loops stay loops."""
    F = np.fft.rfft(x); f = np.fft.rfftfreq(len(x), 1 / R); g = np.ones_like(f)
    if lo: g *= 1 / (1 + (lo / np.maximum(f, 1)) ** (2 / soft))
    if hi: g *= 1 / (1 + (f / hi) ** (2 / soft))
    return np.fft.irfft(F * g, len(x))

def noise(s): return rng.uniform(-1, 1, int(s * R))
def env(n, a, d, power=1.0):
    t = np.arange(n) / R
    return np.minimum(1, t / max(a, 1e-4)) * np.exp(-t / d) ** power
def fade(x, a=.004, b=.02):
    n, m = int(a * R), int(b * R)
    if n: x[:n] *= np.linspace(0, 1, n)
    if m: x[-m:] *= np.linspace(1, 0, m)
    return x
def norm(x, peak=.89): return x / max(1e-9, np.abs(x).max()) * peak


# ---------------------------------------------------------------- instruments: (note, seconds) -> mono
def pizz(n, s=.5):
    t = T(max(s, .5)); f = hz(n); return fade(sum(np.sin(2 * np.pi * f * k * t) / k ** 1.4 * np.exp(-t * (4.5 + 3.2 * k)) for k in range(1, 9)) + .15 * band(noise(len(t) / R), 200, 1500) * np.exp(-t * 90))
def bass(n, s=.5):
    t = T(s + .15); f = hz(n)
    x = sum(np.sin(2 * np.pi * f * k * t * (1 + .0002 * k)) / k ** 1.25 * np.exp(-t * (1.8 + 1.7 * k)) for k in range(1, 8)) + .12 * band(noise(len(t) / R), 300, 1800) * np.exp(-t * 110)
    return fade(x * np.where(t > s, np.exp(-(t - s) * 40), 1))
def vibe(n, s=1.6):
    t = T(2.2); f = hz(n); return fade((np.sin(2 * np.pi * f * t) + .28 * np.sin(2 * np.pi * f * 3.98 * t) * np.exp(-t * 9) + .1 * np.sin(2 * np.pi * f * 9.8 * t) * np.exp(-t * 30)) * np.exp(-t * 2.0) * (1 + .22 * np.sin(2 * np.pi * 5.2 * t)))
def marimba(n, s=.6):
    t = T(.9); f = hz(n); return fade((np.sin(2 * np.pi * f * t) + .35 * np.sin(2 * np.pi * f * 3.93 * t) * np.exp(-t * 22) + .1 * np.sin(2 * np.pi * f * 9.2 * t) * np.exp(-t * 60)) * np.exp(-t * 7))
def rhodes(n, s=1.5):
    t = T(s + .5); f = hz(n); x = np.sin(2 * np.pi * f * t + 1.1 * np.exp(-t * 3.5) * np.sin(2 * np.pi * f * t) + .30 * np.exp(-t * 14) * np.sin(2 * np.pi * f * 14 * t))
    return fade(x * np.exp(-t * 1.1) * (1 + .12 * np.sin(2 * np.pi * 4.1 * t)) * np.where(t > s, np.exp(-(t - s) * 9), 1))
def organ(n, s=1.0):
    t = T(s + .08); f = hz(n); x = sum(a * np.sin(2 * np.pi * f * k * t + .06 * np.sin(2 * np.pi * 6.1 * t) * k) for k, a in ((.5, .6), (1, 1), (2, .55), (3, .35), (4, .2), (6, .12)))
    return fade(x * .5, .015, .07)
def harpsi(n, s=.7):
    t = T(1.1); f = hz(n); return fade(sum(np.sin(2 * np.pi * f * k * t) / k ** .75 * np.exp(-t * (3 + 1.1 * k)) for k in range(1, 18) if f * k < 15000) * .6)
def twang(n, s=.9):
    t = T(1.5); f = hz(n) * (1 + .006 * np.exp(-t * 12)); ph = 2 * np.pi * np.cumsum(f) / R
    return fade(sum(np.sin(ph * k) * abs(math.sin(k * .55)) / k ** .8 * np.exp(-t * (1.6 + .8 * k)) for k in range(1, 15)) * (1 + .25 * np.sin(2 * np.pi * 6.4 * t)) * .7)
def lead(n, s=1.0, wide=.011):
    """A wobbly theremin."""
    t = T(s + .25); f = hz(n) * (1 + wide * np.minimum(1, t * 3) * np.sin(2 * np.pi * 5.6 * t)) * (1 - .03 * np.exp(-t * 14)); ph = 2 * np.pi * np.cumsum(f) / R
    return fade((np.sin(ph) + .16 * np.sin(2 * ph) + .05 * np.sin(3 * ph)) * np.minimum(1, t / .09), .02, .22)
def whistle(n, s=.7):
    x = lead(n, s, .006); return x + band(noise(len(x) / R), hz(n) * .8, hz(n) * 1.3)[:len(x)] * .06 * np.minimum(1, T(len(x) / R)[:len(x)] / .05)
def saws(f, t, cut, voices=(-.004, 0, .005)):
    x = np.zeros_like(t)
    for v in voices:
        ph = 2 * np.pi * f * (1 + v) * t + v * 900
        for k in range(1, int(min(26, 9000 / f)) + 1): x += np.sin(ph * k) / k * np.exp(-(k * f / cut) ** 1.3)
    return x / len(voices)
def strings(n, s=2.0, cut=1700): t = T(s + .35); return fade(saws(hz(n), t, cut) * np.minimum(1, t / .22), .01, .34)
def stab(n, s=.16, cut=2600): t = T(s + .06); return fade(saws(hz(n), t, cut, (-.003, .003)) * np.exp(-t * 6), .006, .05)
def pad(n, s=4.0): t = T(s + .8); return fade(saws(hz(n), t, 900 + 0 * hz(n), (-.007, 0, .008)) * np.minimum(1, t / .7) * (1 + .15 * np.sin(2 * np.pi * .3 * t)), .02, .78)
def blip(n, s=.2): t = T(s + .12); f = hz(n); return fade(sum(np.sin(2 * np.pi * f * k * t) / k for k in (1, 3, 5)) * np.exp(-t * 11) * .8)

def kick(): t = T(.32); return fade(np.sin(2 * np.pi * np.cumsum(46 + 95 * np.exp(-t * 38)) / R) * np.exp(-t * 13) + .25 * band(noise(.32), 1500, 5000) * np.exp(-t * 220))
def snare(): t = T(.24); return fade(.5 * np.sin(2 * np.pi * 185 * t) * np.exp(-t * 28) + band(noise(.24), 900, 9000) * np.exp(-t * 20))
def hat(open_=False): d = .22 if open_ else .07; t = T(d); return fade(band(noise(d), 7000, 15000) * np.exp(-t * (14 if open_ else 60)), .001)
def brush(): t = T(.22); return fade(band(noise(.22), 2600, 9500) * np.sin(np.pi * np.minimum(1, t / .22)) ** 2 * .7)
def snap(): t = T(.14); x = band(noise(.14), 1500, 3600); return fade(x * (np.exp(-t * 85) + .55 * np.exp(-np.maximum(0, t - .011) * 95) * (t > .011)) * 2)
def bongo(hi=True): t = T(.26); f = 330 if hi else 215; return fade(np.sin(2 * np.pi * np.cumsum(f * (1 + .25 * np.exp(-t * 45))) / R) * np.exp(-t * (24 if hi else 17)) + .2 * band(noise(.26), 1200, 5000) * np.exp(-t * 130))
def shaker(): t = T(.09); return fade(band(noise(.09), 4500, 12000) * np.sin(np.pi * t / .09))
def tom(): t = T(.5); return fade(np.sin(2 * np.pi * np.cumsum(82 * (1 + .5 * np.exp(-t * 20))) / R) * np.exp(-t * 8))


# ---------------------------------------------------------------- a piece of tape that is a loop
class Tape:
    def __init__(self, bpm, bars, swing=.5):
        self.beat = 60 / bpm; self.bars = bars; self.n = int(round(bars * 4 * self.beat * R)); self.swing = swing
        self.dry = np.zeros((self.n, 2)); self.wet = np.zeros((self.n, 2))
    def put(self, beat, sound, loud=.3, pan=0.0, room=.25, human=.006):
        whole, part = math.floor(beat), beat - math.floor(beat)
        if abs(part - .5) < .01: part = self.swing
        at = int(((whole + part) * self.beat + rng.uniform(0, human)) * R)
        idx = (at + np.arange(len(sound))) % self.n; a = (pan + 1) * math.pi / 4; x = sound * loud * rng.uniform(.9, 1.06)
        for ch, g in enumerate((math.cos(a), math.sin(a))):
            np.add.at(self.dry[:, ch], idx, x * g); np.add.at(self.wet[:, ch], idx, x * g * room)
    def mix(self, length=1.6, bright=5200, peak=.80, drive=1.0):
        out = np.zeros_like(self.dry)
        for ch in (0, 1):
            t = np.arange(self.n) / R; tail = rng.normal(0, 1, self.n) * np.exp(-t * 6.9 / length) * (t > .012); tail = band(tail, 180, bright); tail /= math.sqrt((tail ** 2).sum())
            out[:, ch] = band(self.dry[:, ch] + np.fft.irfft(np.fft.rfft(self.wet[:, ch]) * np.fft.rfft(tail), self.n), 32, 16000)
        out = out / np.abs(out).max(); out = np.tanh(out * (1 + drive)) / math.tanh(1 + drive)
        return out * peak

def write(name, x, quality=112000):
    x = np.asarray(x, dtype=np.float32)
    if x.ndim == 1: x = x[:, None]
    x = np.ascontiguousarray(x); os.makedirs(OUT, exist_ok=True); path = os.path.abspath(os.path.join(OUT, name + ".ogg"))
    aud.Sound.buffer(x, R).write(path, R, x.shape[1], aud.FORMAT_FLOAT32, aud.CONTAINER_OGG, aud.CODEC_VORBIS, quality if x.shape[1] == 2 else 80000)
    return "%s %.1fs peak %.2f rms %.3f %dKB" % (name, len(x) / R, np.abs(x).max(), math.sqrt((x ** 2).mean()), os.path.getsize(path) // 1024)


# ---------------------------------------------------------------- music. All sneaking themes: D minor, 104 bpm, 16 bars, so layers fit
CH = [(38, (50, 53, 57, 59)), (38, (50, 53, 57, 60)), (43, (50, 53, 55, 58)), (43, (50, 52, 55, 58)), (38, (50, 53, 57, 59)), (46, (50, 53, 56, 58)), (45, (49, 52, 55, 57)), (38, (50, 53, 57, 59))]
WALK = {38: (0, 7, 9, 10), 43: (0, 3, 7, 6), 46: (0, 4, 7, 10), 45: (0, 4, 7, -4)}
# (beat, note, length) over eight bars, full of holes to creep through
TUNE_A = [(0, 74, .5), (1.5, 77, .4), (2, 76, .4), (2.5, 75, .4), (3, 74, .9), (6.5, 69, .4), (7, 72, .4), (7.5, 73, .4), (8, 74, 1.2), (10.5, 79, .4), (11, 77, .8), (13.5, 74, .4), (14, 75, .4), (14.5, 74, .4), (15, 70, .9),
          (16, 74, .5), (17.5, 77, .4), (18, 81, .4), (18.5, 80, .4), (19, 79, .9), (21, 77, .5), (22.5, 74, .4), (23, 72, .8), (24.5, 73, .4), (25, 76, .5), (26.5, 79, .4), (27, 76, .5), (28, 74, 1.4)]
TUNE_B = [(1, 81, .4), (1.5, 80, .4), (2, 81, .8), (4.5, 77, .4), (5, 74, .8), (8.5, 82, .4), (9, 81, .4), (9.5, 79, .4), (10, 77, .4), (10.5, 76, .4), (11, 74, .9), (16, 69, .4), (16.5, 72, .4), (17, 74, .4), (17.5, 77, .4), (18, 81, 1.2),
          (20.5, 80, .4), (21, 77, .8), (24, 76, .4), (24.5, 79, .4), (25, 82, .4), (25.5, 81, .4), (26, 79, .4), (26.5, 76, .4), (27, 73, .8), (29, 74, .3), (29.5, 74, .3), (30, 86, .9)]

def sneak(style):
    tape = Tape(104, 16, .64); say = tape.put
    kit = dict(jazz=(bass, vibe, 0), spooky=(pizz, lead, -12), western=(bass, twang, -12), tropic=(marimba, marimba, 0), space=(blip, blip, 0), grand=(pizz, harpsi, 0))[style]
    for bar in range(16):
        root, chord = CH[bar % 8]; b = bar * 4; nxt = CH[(bar + 1) % 8][0]
        line = [root + k for k in WALK[root]]; line[3] = nxt + (1 if bar % 2 else -1)
        if style in ("jazz", "western", "grand"):
            for i, n in enumerate(line):
                if style == "western" and i % 2: n = root + (7 if i == 1 else -5)
                say(b + i, kit[0](n - (0 if style == "jazz" else 0), .42), .50, -.05, .08)
                if style == "jazz" and i == 3 and bar % 2: say(b + 3.5, kit[0](nxt, .2), .28, -.05, .08)
        elif style == "spooky":
            for i in (0, 2.5): say(b + i, bass(root, .6), .44, 0, .3)
            for i in range(8): say(b + i * .5, pizz(chord[(i * 3) % 4] + 12, .3), .13, (-1) ** i * .5, .6)
        elif style == "tropic":
            for i, n in ((0, 0), (1.5, 7), (2.5, 12), (3.5, 7)): say(b + i, bass(root + n - (12 if n == 12 else 0), .3), .42, 0, .1)
            for i, k in ((.5, 1), (1, 2), (2, 3), (2.5, 1), (3, 2)): say(b + i, marimba(chord[k] + 12), .15, .4, .3)
        else:
            for i in (0, 1.5, 3): say(b + i, bass(root, .35), .40, 0, .2)
            for i in range(8): say(b + i * .5, blip(chord[i % 4] + (24 if i % 3 == 0 else 12), .1), .085, math.sin(i * 1.3) * .7, .8)
        # Chords
        if style == "jazz":
            for n in chord: say(b + (1.5 if bar % 2 else 2.5), rhodes(n + 12, .25), .085, .3, .3)
        if style in ("spooky", "space"):
            for n in chord: say(b, (organ if style == "spooky" else pad)(n + (0 if style == "spooky" else 12), 3.7 * tape.beat), .050 if style == "spooky" else .10, .1, .7)
        if style == "western":
            for i in (1, 3):
                for k, n in enumerate(chord): say(b + i + k * .015, twang(n + 12, .1) * np.exp(-T(1.5) * 9), .085, .35, .25)
        if style == "grand":
            for i in (1, 2, 3):
                for n in chord[1:]: say(b + i, pizz(n + 12, .2), .10, .4, .4)
            if bar % 4 == 3: [say(b + 2 + k * .25, harpsi(chord[k % 4] + 24), .08, -.4, .4) for k in range(8)]
        # Rhythm
        if style in ("jazz", "grand", "space"):
            for i in (1, 3): say(b + i, snap(), .34 if style != "space" else .16, .25, .45)
        if style == "jazz":
            for i in range(4): say(b + i, brush(), .10, -.3, .1); say(b + i + .5, hat(), .045, .35, .1)
        if style in ("western", "tropic"):
            for i in range(8): say(b + i * .5, shaker(), .12 if i % 2 else .20, -.4, .15)
        if style == "western":
            for i in (0, 1.5, 2, 3.5): say(b + i, bongo(i in (1.5, 3.5)), .13, .5, .2)
        if style == "tropic":
            for i, h in ((0, 0), (1, 1), (1.5, 1), (2.5, 0), (3, 1), (3.5, 1)): say(b + i, bongo(h), .22, -.2, .25)
        if style == "spooky" and bar % 2 == 0: say(b, tom(), .30, 0, .7)
    for part, tune in ((0, TUNE_A), (32, TUNE_B)):
        for beat, n, s in tune:
            voice = kit[1]
            if style == "western" and part: say(part + beat, whistle(n + 0, s * tape.beat + .1), .16, -.2, .6); continue
            loud = dict(jazz=.24, spooky=.13, western=.20, tropic=.27, space=.13, grand=.17)[style]
            say(part + beat, voice(n + kit[2], s * tape.beat + (.15 if style == "spooky" else 0)), loud, -.2, .5 if style != "tropic" else .3)
            if style == "space": say(part + beat + .75, voice(n + 12, .1), loud * .35, .6, .8)
    return tape.mix(dict(jazz=1.3, spooky=3.4, western=1.8, tropic=1.0, space=3.6, grand=2.2)[style], 4200 if style == "spooky" else 6500)

def tense():
    """Laid over any sneaking theme when somebody is looking for you."""
    tape = Tape(104, 16, .5); say = tape.put
    for bar in range(16):
        root = CH[bar % 8][0]; b = bar * 4
        for i in range(8): say(b + i * .5, stab(root + (1 if i == 7 else 0), .12, 1300), .26 if i % 4 == 0 else .15, -.25, .2)
        for i, h in ((0, 0), (.75, 1), (1.5, 1), (2, 0), (2.75, 1), (3.25, 1), (3.5, 0)): say(b + i, bongo(h), .26, .35, .25)
        for i in range(16): say(b + i * .25, shaker(), .13 if i % 4 else .22, -.5, .1)
        if bar % 2 == 0:
            for n in (root + 36, root + 37): say(b, strings(n, 7 * tape.beat, 2600) * (1 + .5 * np.sin(2 * np.pi * 11 * T(7 * tape.beat + .35))), .035, .2, .7)
        if bar % 4 == 3: say(b + 2, tom(), .5, 0, .5); say(b + 3, tom(), .6, 0, .5)
    return tape.mix(1.8, 5000)

def chase():
    tape = Tape(152, 24, .5); say = tape.put; roots = [38, 38, 41, 36, 38, 38, 34, 33]
    riff = [(0, 74), (.5, 74), (1.5, 77), (2, 76), (2.5, 74), (3.5, 72)]; answer = [(0, 74), (.75, 77), (1.5, 79), (2.5, 80), (3, 81)]
    for bar in range(24):
        root = roots[bar % 8]; b = bar * 4; minor = root in (38, 33, 41 - 0) and root != 41
        for i in range(8): say(b + i * .5, bass(root + (12 if i % 4 == 3 else 7 if i % 4 == 2 else 0), .17), .44, 0, .05)
        for i in (0, 2): say(b + i, kick(), .75, 0, .05)
        if bar % 2: say(b + 2.5, kick(), .6, 0, .05)
        for i in (1, 3): say(b + i, snare(), .40, .05, .25)
        for i in range(8): say(b + i * .5, hat(i % 8 == 7), .13 if i % 2 else .19, .4, .08)
        third = 3 if root in (38, 33) else 4
        for i in ((0, 1.5) if bar % 2 == 0 else (0, .5, 2.5)):
            for n in (0, third, 7, 10): say(b + i, stab(root + 24 + n, .13, 3000), .105, -.35, .3)
        if bar % 8 < 6 or bar >= 16:
            for i, n in (riff if bar % 2 == 0 else answer): say(b + i, stab(n + (12 if bar >= 16 else 0), .17, 3800), .19, .25, .35)
        if bar % 8 == 7: [say(b + 2 + k * .25, snare(), .22 + k * .035, 0, .2) for k in range(8)]
        for i in range(4): say(b + i, bongo(i % 2 == 0), .16, -.5, .2); say(b + i + .75, bongo(True), .12, -.5, .2)
    return tape.mix(1.1, 7000, .84, 1.6)

def home():
    tape = Tape(78, 16, .60); say = tape.put
    prog = [(41, (57, 60, 64, 67)), (40, (55, 59, 62, 66)), (38, (53, 57, 60, 64)), (43, (53, 57, 59, 64)), (36, (55, 59, 62, 64)), (45, (55, 60, 61, 64)), (38, (53, 57, 60, 64)), (43, (53, 56, 59, 63))]
    tune = [(0, 76, 1), (1.5, 79, .5), (2, 76, 1), (3.5, 74, .5), (4, 71, 2), (8.5, 72, .5), (9, 74, .5), (9.5, 77, .5), (10, 76, 1.5), (12, 74, 1), (13.5, 71, .5), (16, 79, 1), (17.5, 76, .5), (18, 74, 1), (20, 73, 1), (21.5, 76, .5), (22, 81, 1.5), (24, 77, 1), (25.5, 76, .5), (26, 74, 1), (28.5, 75, .5), (29, 74, .5), (30, 71, 1.5)]
    for bar in range(16):
        root, chord = prog[bar % 8]; b = bar * 4
        say(b, bass(root, 1.1), .46, 0, .08); say(b + 2.5, bass(root + 7, .5), .34, 0, .08)
        if bar % 2: say(b + 3.5, bass(root - 5 if root > 40 else root + 5, .25), .26, 0, .08)
        for k, n in enumerate(chord):
            say(b + k * .02, rhodes(n, 1.7 * tape.beat), .15, -.25, .3); say(b + 2.5 + k * .02, rhodes(n, 1.1 * tape.beat), .105, -.25, .3)
        say(b, kick(), .50, 0, .1); say(b + 2.5, kick(), .36, 0, .1)
        for i in (1, 3): say(b + i, snap(), .28, .1, .35); say(b + i, brush(), .20, .1, .2)
        for i in range(8): say(b + i * .5, hat(), .045 if i % 2 else .075, .4, .1)
    for part in (0, 32):
        for beat, n, s in tune:
            if part and int(beat) % 8 == 4: continue
            say(part + beat, vibe(n + (0 if part == 0 else (12 if beat > 16 else 0))), .15, .3, .5)
    crackle = np.zeros(tape.n); crackle[rng.integers(0, tape.n, 420)] = rng.uniform(-1, 1, 420); crackle = band(crackle, 900, 7000)
    x = tape.mix(1.7, 4200, .80, .6); return np.clip(np.stack([band(x[:, c], None, 7500) for c in (0, 1)], 1) + (norm(crackle, .02) + .0035 * band(noise(tape.n / R + .01)[:tape.n], 200, 3000))[:, None], -1, 1)


# ---------------------------------------------------------------- backgrounds: loops, stereo
def loop(seconds, *layers):
    n = int(seconds * R); out = np.zeros((n, 2))
    for make in layers:
        for ch in (0, 1): out[:, ch] += make(n)
    return out
def scatter(n, make, times, loud, base=None):
    """Drops short sounds around a loop, each somewhere else between left and right."""
    out = np.zeros((n, 2)) if base is None else base
    for _ in range(times):
        x = make(); at = rng.integers(0, n); a = rng.uniform(.1, 1.45); idx = (at + np.arange(len(x))) % n
        g = loud * rng.uniform(.3, 1); np.add.at(out[:, 0], idx, x * math.cos(a) * g); np.add.at(out[:, 1], idx, x * math.sin(a) * g)
    return out
def slow(n, times, low=0.0, power=1.0):
    """Swells that fit a whole number of times into the loop."""
    t = np.arange(n) / n; return low + (1 - low) * (.5 + .5 * np.sin(2 * np.pi * (times * t + rng.uniform()))) ** power
wash = lambda lo, hi, times=3, low=.4, power=1: (lambda n: norm(band(rng.normal(0, 1, n), lo, hi), 1) * slow(n, times, low, power))

def gull_(): t = T(.55); f = 1500 + 700 * np.sin(np.pi * t / .55) ** .7; ph = 2 * np.pi * np.cumsum(f * (1 + .02 * np.sin(2 * np.pi * 28 * t))) / R; return fade((np.sin(ph) + .5 * np.sin(2 * ph) + .25 * np.sin(3 * ph)) * np.sin(np.pi * t / .55) ** .6, .02, .1)
def gulls(): x = np.concatenate([np.concatenate([gull_() * (1 - .15 * k), np.zeros(int(.09 * R))]) for k in range(3)]); return x
def drip(): t = T(.12); f = rng.uniform(900, 1900); return fade(np.sin(2 * np.pi * np.cumsum(f * (1 + 1.4 * t / .12)) / R) * np.exp(-t * 42))
def pop(): d = rng.uniform(.004, .02); t = T(.05); return fade(band(noise(.05), 800, 6000) * np.exp(-t / d))
def murmur():
    """One far-off voice saying nothing at all."""
    parts, base = [], rng.choice([105, 130, 185, 220])
    for _ in range(rng.integers(3, 8)):
        s = rng.uniform(.09, .2); t = T(s); f = base * rng.uniform(.9, 1.2) * (1 - .15 * t / s); f1, f2 = rng.choice([(700, 1200), (400, 2000), (500, 900), (300, 2300)]); x = np.zeros_like(t); ph = 2 * np.pi * np.cumsum(f) / R
        for k in range(1, 22): x += np.sin(ph * k) / k ** .6 * (np.exp(-((k * base - f1) / 160) ** 2) + .6 * np.exp(-((k * base - f2) / 260) ** 2) + .05)
        parts += [fade(x * np.sin(np.pi * t / s) ** .5, .01, .02), np.zeros(int(rng.uniform(.01, .07) * R))]
    return norm(np.concatenate(parts), 1)
def frog(): t = T(.22); return fade(np.sin(2 * np.pi * 420 * t) * (.5 + .5 * np.sign(np.sin(2 * np.pi * 34 * t))) * np.sin(np.pi * t / .22))
def jungle_bird(): t = T(.5); return fade(np.sin(2 * np.pi * np.cumsum(1900 + 900 * np.sin(2 * np.pi * rng.uniform(3, 9) * t) * np.exp(-t * 3)) / R) * np.sin(np.pi * t / .5) ** .5)
def clank(): t = T(.7); f = rng.uniform(300, 700); return fade(sum(np.sin(2 * np.pi * f * k * t) * np.exp(-t * (6 + 3 * k)) for k in (1, 2.76, 5.4, 8.9)) * .4)
def creak(): s = rng.uniform(.5, 1.1); t = T(s); f = 90 + 60 * np.sin(np.pi * t / s); return fade(band(np.sign(np.sin(2 * np.pi * np.cumsum(f) / R)), 400, 2500) * np.sin(np.pi * t / s), .05, .1)
def owl(): t = T(.45); a = np.sin(2 * np.pi * (350 - 25 * t) * t) * np.sin(np.pi * t / .45); return np.concatenate([a, np.zeros(int(.12 * R)), a * .7])
def beep(): t = T(.12); return fade(np.sin(2 * np.pi * rng.choice([880, 1175, 1568]) * t) * .7, .005, .03)
def horn_far(): t = T(.5); return fade(band((np.sign(np.sin(2 * np.pi * 415 * t)) + np.sign(np.sin(2 * np.pi * 523 * t))) * .5, 200, 1200), .03, .12)
def splash(): t = T(.6); return fade(band(noise(.6), 500, 4500) * np.exp(-t * 7) * np.minimum(1, t / .03))
def dish(): t = T(.3); f = rng.uniform(2300, 4200); return fade((np.sin(2 * np.pi * f * t) + .6 * np.sin(2 * np.pi * f * 1.53 * t)) * np.exp(-t * 22))

def amb(name):
    if name == "sea": return scatter(int(16 * R), gulls, 3, .06, loop(16, wash(120, 900, 2, .12, 1.6), lambda n: .5 * wash(1500, 7000, 2, .02, 3)(n)))
    if name == "city": return scatter(int(16 * R), horn_far, 3, .05, loop(16, wash(45, 260, 3, .5), lambda n: .22 * wash(400, 1800, 4, .1, 2)(n)))
    if name == "crowd": return scatter(int(14 * R), dish, 9, .03, scatter(int(14 * R), murmur, 90, .20, loop(14, lambda n: .10 * wash(200, 1500, 2, .7)(n))))
    if name == "machines":
        n = int(12 * R); t = np.arange(n) / R; x = loop(12, lambda n: .5 * wash(60, 500, 6, .6)(n)); x += (.35 * np.sin(2 * np.pi * 50 * t) + .15 * np.sin(2 * np.pi * 100 * t) + .06 * np.sin(2 * np.pi * 150 * t))[:, None]
        return scatter(n, clank, 14, .12, x)
    if name == "jungle": return scatter(int(15 * R), jungle_bird, 11, .12, scatter(int(15 * R), frog, 12, .07, loop(15, lambda n: .22 * wash(3500, 8000, 5, .5)(n), lambda n: .18 * wash(200, 900, 2, .5)(n))))
    if name == "fire": return scatter(int(10 * R), pop, 150, .8, loop(10, lambda n: .35 * wash(60, 700, 7, .5)(n)))
    if name == "spooky": return scatter(int(18 * R), creak, 4, .06, scatter(int(18 * R), owl, 2, .13, loop(18, wash(180, 420, 2, .15, 2), lambda n: .35 * wash(700, 1000, 3, .0, 3)(n))))
    if name == "cave": return scatter(int(14 * R), drip, 13, .30, loop(14, lambda n: .4 * wash(50, 220, 2, .6)(n)))
    if name == "water": return scatter(int(12 * R), splash, 6, .16, scatter(int(12 * R), drip, 40, .10, loop(12, lambda n: .4 * wash(300, 2200, 4, .5)(n))))
    if name == "space":
        n = int(16 * R); t = np.arange(n) / R; x = np.stack([sum(np.sin(2 * np.pi * round(f * 16) / 16 * t + ch * 1.3) * (.6 + .4 * np.sin(2 * np.pi * k * t / 16 + ch)) * a for k, (f, a) in enumerate(((55, .5), (82.4, .3), (110, .2), (164.8, .08)), 1)) for ch in (0, 1)], 1)
        return scatter(n, beep, 9, .05, x)
    if name == "hum": n = int(8 * R); t = np.arange(n) / R; return loop(8, lambda n: .25 * wash(80, 600, 2, .8)(n)) + (.12 * np.sin(2 * np.pi * 100 * t) + .06 * np.sin(2 * np.pi * 200 * t))[:, None]


# ---------------------------------------------------------------- effects: mono
def join(length, *parts):
    out = np.zeros(int(length * R))
    for at, x, g in parts:
        i = int(at * R); x = x[:max(0, len(out) - i)]; out[i:i + len(x)] += x * g
    return out
def room(x, length=.5, wet=.3, extra=.4):
    n = len(x) + int(extra * R); t = np.arange(n) / R; tail = rng.normal(0, 1, n) * np.exp(-t * 6.9 / length); tail /= math.sqrt((tail ** 2).sum()); y = np.zeros(n); y[:len(x)] = x
    return fade(y + wet * np.fft.irfft(np.fft.rfft(y, 2 * n) * np.fft.rfft(tail, 2 * n), 2 * n)[:n], .001, .05)
def bell(f, s=1.0): t = T(s); return fade(sum(a * np.sin(2 * np.pi * f * k * t) * np.exp(-t * d) for k, a, d in ((1, 1, 4), (2.0, .6, 6), (2.99, .4, 8), (4.2, .25, 12), (5.4, .15, 16))), .001)
def engine(s, revs):
    t = T(s); f = np.interp(t, *revs); ph = 2 * np.pi * np.cumsum(f) / R; x = sum(np.sin(ph * k + k * k) / k ** .8 for k in range(1, 14)); return band(x * (1 + .35 * np.sin(ph * .5)) + .5 * band(noise(s)[:len(t)], 100, 900), 40, 1500)
def meow(up=1.0):
    s = .62; t = T(s); f = up * (420 + 330 * np.sin(np.pi * np.minimum(1, t / s * 1.15)) ** .8); ph = 2 * np.pi * np.cumsum(f * (1 + .008 * np.sin(2 * np.pi * 7 * t))) / R; f1 = np.interp(t / s, [0, .25, .6, 1], [500, 1100, 1300, 650]); f2 = np.interp(t / s, [0, .25, 1], [2300, 1900, 1300]); x = np.zeros_like(t)
    for k in range(1, 14): x += np.sin(ph * k) * (np.exp(-((k * f - f1) / 380) ** 2) + .5 * np.exp(-((k * f - f2) / 450) ** 2) + .03)
    return fade(x * np.sin(np.pi * t / s) ** .55, .02, .08)
def cluck(): return join(.75, *[(at, fade(np.sin(2 * np.pi * np.cumsum(f * (1 + .7 * np.exp(-T(d) * 30))) / R) * np.exp(-T(d) * 14) + .3 * band(noise(d)[:len(T(d))], 900, 3500) * np.exp(-T(d) * 30)), g) for at, f, d, g in ((0, 520, .10, .6), (.17, 500, .10, .7), (.33, 640, .34, 1))])
def neigh(): s = 1.15; t = T(s); f = (1050 - 520 * t / s) * (1 + .11 * np.sin(2 * np.pi * 13 * t)); ph = 2 * np.pi * np.cumsum(f) / R; return fade((np.sin(ph) + .6 * np.sin(2 * ph) + .3 * np.sin(3 * ph) + .25 * band(noise(s)[:len(t)], 800, 4000)) * np.sin(np.pi * t / s) ** .5, .03, .2)
def beast(s, pitch, formants, shake=0, rough=.1, speed=5):
    """An animal's voice: a buzzing throat (pitch over time) through a mouth that rings at the formants."""
    t = T(s); f = np.interp(t, *pitch) * (1 + shake * np.sin(2 * np.pi * speed * t)); ph = 2 * np.pi * np.cumsum(f) / R
    buzz = sum(np.sin(ph * k) / k for k in range(1, 24)) + rough * noise(s)[:len(t)]
    return fade(sum(g * band(buzz, lo, hi) for lo, hi, g in formants) * np.minimum(1, t / .07) * np.minimum(1, (s - t) / .25), .02, .1)
def moo(): return beast(1.7, ([0, .35, 1.1, 1.7], [98, 142, 132, 92]), ((70, 330, 1), (480, 760, .7), (1700, 2300, .12)), .012, .10, 6)
def oink(): return join(.75, *[(at, beast(d, ([0, d * .4, d], [a, a * 1.35, a * .8]), ((150, 700, .7), (900, 1700, 1), (2300, 3400, .5)), .25, .9, 34), g) for at, d, a, g in ((0, .20, 120, .8), (.30, .32, 135, 1))])
def baa(): return beast(1.0, ([0, .15, 1], [285, 330, 270]), ((350, 900, .8), (1100, 1900, 1), (2600, 3400, .4)), .07, .12, 9)
def whistle_blow(): s = .75; t = T(s); f = 2650 + 90 * np.sign(np.sin(2 * np.pi * 38 * t)); return fade(np.sin(2 * np.pi * np.cumsum(f) / R) * (1 - .35 * (np.sin(2 * np.pi * 38 * t) > 0)) * np.interp(t, [0, .04, .12, .16, .6, s], [0, 1, .6, 1, 1, 0]) + .1 * band(noise(s)[:len(t)], 2000, 6000), .01, .06)
def rustle(s=.3, lo=1400, hi=8000): t = T(s); return fade(band(noise(s)[:len(t)], lo, hi) * np.abs(np.sin(2 * np.pi * (3.1 / s) * t)) ** .6 * np.sin(np.pi * t / s), .01, .05)
def brass(notes, s): t = T(s); return fade(sum(saws(hz(n), t, 900 + 2600 * np.exp(-t * 2).mean()) for n in notes) / len(notes) * np.minimum(1, t / .02) * np.exp(-t * 1.0), .005, .08)
def trombone(notes, s): t = T(s); f = np.interp(t, *notes); ph = 2 * np.pi * np.cumsum(f * (1 + .012 * np.sin(2 * np.pi * 5.5 * t))) / R; return fade(sum(np.sin(ph * k) / k ** 1.1 * math.exp(-k / 7) for k in range(1, 13)) * np.minimum(1, t / .04), .01, .12)

FX = {
    "hover": lambda: fade(np.sin(2 * np.pi * 1250 * T(.035)) * np.exp(-T(.035) * 90)) * .35,
    "click": lambda: join(.12, (0, marimba(79)[:int(.1 * R)], .6), (0, band(noise(.03), 1500, 6000) * np.exp(-T(.03) * 160), .5)) * .8,
    "take": lambda: norm(room(join(.24, (0, rustle(.13, 2500, 11000), 1.2), (.05, fade(np.sin(2 * np.pi * np.cumsum(300 + 900 * T(.09) / .09) / R) * np.exp(-T(.09) * 22)), .55)), .2, .12, .1), .75),
    "put": lambda: norm(room(join(.2, (0, fade(np.sin(2 * np.pi * 135 * T(.12)) * np.exp(-T(.12) * 38)), 1), (0, band(noise(.05), 400, 3000) * np.exp(-T(.05) * 90), .7)), .25, .15, .1), .7),
    "hide": lambda: norm(join(.52, (0, rustle(.26, 500, 4000), 1.1), (.20, fade(band(noise(.26), 2500, 9000) * np.interp(T(.26), [0, .22, .26], [.3, 1, 0]) * (.6 + .4 * np.sign(np.sin(2 * np.pi * np.cumsum(np.interp(T(.26), [0, .26], [70, 170])) / R)))), .55)), .65),
    "cash": lambda: norm(room(join(.95, (0, clank()[:int(.12 * R)], .7), (.07, bell(1975, .8), .7), (.15, bell(2637, .8), .8), *[(.22 + k * .045, bell(3300 + 370 * k, .2), .25) for k in range(5)]), .4, .2), .7),
    "alarm": lambda: norm(room(join(1.9, *[(k * .062, bell(1180 if k % 2 else 1240, .30), 1) for k in range(28)]), .7, .3), .72),
    "spotted": lambda: norm(room(join(.95, (0, brass((62, 65, 68, 74), .22), 1), (.24, brass((63, 66, 69, 75), .62), 1.2), (.24, tom(), 1.2), (0, kick(), 1)), .8, .3), .82),
    "suspicious": lambda: norm(room(join(.9, (0, pizz(62), 1), (.15, pizz(63), 1), (.30, vibe(68), .6)), .9, .35), .6),
    "caught": lambda: norm(room(join(1.5, (0, clank(), 1.3), (0, kick(), 1.4), (.16, clank(), .9), (.42, trombone(([0, .3, .8], [196, 185, 147]), .85), .5)), .8, .3), .84),
    "win": lambda: norm(room(join(2.5, *[(at, brass(n, s), 1) for at, n, s in ((0, (62, 66, 69), .16), (.17, (62, 66, 69), .16), (.34, (62, 66, 69), .16), (.52, (67, 71, 74), .34), (.88, (64, 69, 73), .3), (1.2, (62, 69, 74, 78), 1.2))], *[(at, kick(), .8) for at in (0, .52, 1.2)], (1.2, bell(2349, 1.1), .3), *[(1.05 + k * .03, snare(), .15) for k in range(5)]), .9, .3), .84),
    "lose": lambda: norm(room(join(2.6, *[(k * .45, trombone(([0, .4], [f, f * .985]), .4), .8) for k, f in enumerate((294, 277, 262))], (1.35, trombone(([0, .3, 1.1], [247, 245, 208]), 1.1), .95)), .9, .25), .78),
    "meow1": lambda: norm(meow(), .6), "meow2": lambda: norm(meow(1.28), .5), "cluck": lambda: norm(cluck(), .55), "gull": lambda: norm(room(gulls(), .8, .3), .5), "neigh": lambda: norm(room(neigh(), .5, .2), .55),
    "moo": lambda: norm(room(moo(), .5, .2), .55), "oink": lambda: norm(oink(), .5), "baa": lambda: norm(room(baa(), .4, .15), .5),
    "horn": lambda: norm(join(.62, (0, horn_far()[:int(.16 * R)], 1), (.22, horn_far(), 1)), .6), "blow": lambda: norm(room(whistle_blow(), .6, .25), .6),
    "engine": lambda: norm(engine(4.2, ([0, .35, .5, 1.4, 1.55, 2.6, 2.75, 4.2], [28, 60, 48, 120, 82, 150, 105, 170])) * np.interp(T(4.2), [0, .1, 3.6, 4.2], [0, 1, 1, 0]), .75),
    "drive": lambda: norm(engine(2.0, ([0, 2], [55, 55])), .6),
    "boat": lambda: norm(engine(4.2, ([0, .5, 4.2], [18, 34, 46])) + .7 * band(noise(4.2), 400, 3500) * np.interp(T(4.2), [0, 1, 4.2], [0, .5, .8]), .7) * np.interp(T(4.2), [0, .1, 3.6, 4.2], [0, 1, 1, 0]),
    "whoosh": lambda: norm(band(noise(1.1), 250, 2600) * np.sin(np.pi * T(1.1) / 1.1) ** 2, .6),
    "roar": lambda: norm(band(noise(4.4), 30, 900) * np.interp(T(4.4), [0, .4, 3.4, 4.4], [0, 1, .9, 0]), .85),
    "pedal": lambda: norm(join(3.6, *[(k * .11, fade(band(noise(.03), 2500, 8000) * np.exp(-T(.03) * 160)), .5) for k in range(30)], (.3, bell(2093, .5), .5), (.55, bell(2093, .7), .6)), .55),
    "hop": lambda: norm(join(3.4, *[(k * .27 + d, tom()[:int(.1 * R)], g) for k in range(12) for d, g in ((0, 1), (.08, .7))]), .7),
    "crunch": lambda: norm(join(.45, *[(rng.uniform(0, .3), pop(), 1) for _ in range(26)]), .6),
}
for k in range(6): FX["mumble%d" % (k + 1)] = lambda: norm(murmur(), .5)

MUSIC = {"music_jazz": lambda: sneak("jazz"), "music_spooky": lambda: sneak("spooky"), "music_western": lambda: sneak("western"), "music_tropic": lambda: sneak("tropic"), "music_space": lambda: sneak("space"), "music_grand": lambda: sneak("grand"), "music_tense": tense, "music_chase": chase, "music_home": home}
AMB = {"amb_" + n: (lambda n=n: norm(amb(n), .7)) for n in ("sea", "city", "crowd", "machines", "jungle", "fire", "spooky", "cave", "water", "space", "hum")}

if __name__ == "__main__":
    asked = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    log = open(os.environ.get("BUILD_LOG", os.path.join(HERE, "build.log")), "w")
    for name, make in {**FX, **AMB, **MUSIC}.items():
        if asked and not any(name.startswith(a) for a in asked): continue
        try: rng = np.random.default_rng(sum(map(ord, name)) * 131); print("MADE", write(name, make()), file=log, flush=True)
        except Exception: print("FAILED", name, traceback.format_exc()[-600:], file=log, flush=True)
    print("DONE", file=log, flush=True)
