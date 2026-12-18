"""Makes the cheat sounds: the sound a keyboard cheat plays when it goes on (#CHEAT-SFX1).

Original sounds synthesized here (sine / triangle waves with soft bell-like decays, as the goal sounds of the Pong game),
so there is no licence to worry about. Same file in every game that has keyboard cheats.
Run from anywhere:  python Tools/make_cheat_sfx.py
Writes "Cheat - <Name>.wav" (44.1 kHz, 16-bit, mono) into the game's sound folder (the first of SOUND_FOLDERS that exists),
each normalized to the same loudness (LOUDNESS, about as loud as the game's own Success / Confirm sounds).
Only the .wav files are rewritten; their .meta files (and so their GUIDs and the settings' references) stay.
Soft on purpose (Leo, 2026-12-17: square waves at -9 dBFS were "deafening"): no square waves, every note dies away by itself.
"""
import math
import os
import struct
import wave

RATE = 44100
LOUDNESS = 0.10  # RMS of every cheat sound (-20 dBFS), as the games' Success (-20.7) / Confirm (-22.4)
PEAK_MAX = 0.50  # never above -6 dBFS
HERE = os.path.dirname(os.path.abspath(__file__))
SOUND_FOLDERS = ("Assets/SFX", "Assets/SFX & Music", "Assets/Sound/SFX")


def out_folder():
    for rel in SOUND_FOLDERS:
        path = os.path.normpath(os.path.join(HERE, "..", rel))
        if os.path.isdir(path):
            return path
    raise SystemExit("No sound folder found: " + ", ".join(SOUND_FOLDERS))


def note(name):
    """Frequency of a note such as C5 or G#4."""
    names = {"C": 0, "C#": 1, "D": 2, "D#": 3, "E": 4, "F": 5, "F#": 6, "G": 7, "G#": 8, "A": 9, "A#": 10, "B": 11}
    pitch, octave = name[:-1], int(name[-1])
    semitones = names[pitch] + 12 * (octave + 1) - 69  # A4 = 69
    return 440.0 * 2 ** (semitones / 12.0)


def sine(phase):
    return math.sin(2 * math.pi * phase)


def triangle(phase):
    p = phase % 1.0
    return 4 * p - 1 if p < 0.5 else 3 - 4 * p


def bell(freq, seconds, decay, partials=((1, 1.0),), wave_fn=sine, attack=0.003):
    """A struck note: a few partials (multiple, level) that die away exponentially (decay = seconds to fall to ~37%)."""
    n = int(RATE * seconds)
    out = []
    for i in range(n):
        t = i / RATE
        env = min(1.0, t / attack) * math.exp(-t / decay)
        tail = min(1.0, (n - i) / (RATE * 0.01))  # last 10 ms to zero: no click
        out.append(sum(level * wave_fn(freq * mult * t) for mult, level in partials) * env * tail)
    return out


def glide(f0, f1, seconds, decay, attack=0.02):
    """A sine that slides from f0 to f1 (exponential, as the ear hears pitch), with a little vibrato, dying away."""
    n = int(RATE * seconds)
    out, phase = [], 0.0
    for i in range(n):
        t = i / RATE
        k = min(1.0, t / (seconds * 0.6))
        f = f0 * (f1 / f0) ** k * (1 + 0.006 * math.sin(2 * math.pi * 7 * t))
        phase += f / RATE
        env = min(1.0, t / attack) * math.exp(-t / decay)
        tail = min(1.0, (n - i) / (RATE * 0.01))
        out.append((sine(phase) + 0.2 * sine(2 * phase)) * env * tail)
    return out


def place(track, sound, at):
    """Mixes sound into track starting at `at` seconds."""
    start = int(RATE * at)
    need = start + len(sound)
    if len(track) < need:
        track.extend([0.0] * (need - len(track)))
    for i, s in enumerate(sound):
        track[start + i] += s
    return track


def soften(samples, amount=0.35):
    """A gentle one-pole low-pass: takes the edge off the highs."""
    out, y = [], 0.0
    for s in samples:
        y += amount * (s - y)
        out.append(y)
    return out


def write(folder, name, samples):
    rms = math.sqrt(sum(s * s for s in samples) / len(samples)) or 1.0
    top = max(abs(s) for s in samples) or 1.0
    k = min(LOUDNESS / rms, PEAK_MAX / top)
    data = b"".join(struct.pack("<h", int(max(-1, min(1, s * k)) * 32767)) for s in samples)
    path = os.path.join(folder, "Cheat - " + name + ".wav")
    with wave.open(path, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes(data)
    print("%-60s %.2f s" % (path, len(samples) / RATE))


BELL = ((1, 1.0), (2.0, 0.25), (3.0, 0.08))
GLASS = ((1, 1.0), (2.76, 0.18), (5.4, 0.05))
MARIMBA = ((1, 1.0), (4.0, 0.12))


def secret_chime():
    """Three bell notes going up (E6 B6 E7), quick, the last one ringing: "found a secret"."""
    s = []
    for i, n in enumerate(("E6", "B6", "E7")):
        s = place(s, bell(note(n), 0.9 if i == 2 else 0.35, 0.32 if i == 2 else 0.10, BELL), i * 0.075)
    return soften(s, 0.3)


def power_up():
    """A fast arpeggio up (C5 E5 G5 C6) on soft triangle notes, the top one ringing a little."""
    s = []
    for i, n in enumerate(("C5", "E5", "G5", "C6")):
        s = place(s, bell(note(n), 0.55 if i == 3 else 0.18, 0.18 if i == 3 else 0.06, wave_fn=triangle), i * 0.05)
    return soften(s, 0.25)


def sparkle():
    """Six tiny glassy notes, down then up (C7 G6 E6 G6 C7 E7), like a twinkle."""
    s = []
    for i, n in enumerate(("C7", "G6", "E6", "G6", "C7", "E7")):
        s = place(s, bell(note(n), 0.6 if i == 5 else 0.22, 0.20 if i == 5 else 0.05, GLASS), i * 0.045)
    return soften(s, 0.22)


def soft_confirm():
    """Two round wooden notes, a fifth up (G4 then D5): the plainest and quietest choice."""
    s = place([], bell(note("G4"), 0.3, 0.08, MARIMBA), 0.0)
    s = place(s, bell(note("D5"), 0.6, 0.15, MARIMBA), 0.09)
    return soften(s, 0.35)


if __name__ == "__main__":
    folder = out_folder()
    write(folder, "Secret Chime", secret_chime())
    write(folder, "Power Up", power_up())
    write(folder, "Sparkle", sparkle())
    write(folder, "Soft Confirm", soft_confirm())
