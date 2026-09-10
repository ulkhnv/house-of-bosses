"""Reproduce original, deterministic toy-like prototype effects; no dependencies.

Run from any directory with Python 3. Audio is mono 44.1 kHz PCM16.
Unity metadata is created only when missing, preserving existing asset GUIDs.
"""

import math
from pathlib import Path
import random
import struct
import uuid
import wave


RATE = 44100
OUTPUT = Path(__file__).resolve().parents[1] / "Assets/HouseOfBosses/Art/Audio"


def synthesize(kind, duration):
    rng = random.Random(20260911)
    count = round(duration * RATE)
    values = []
    filtered_noise = 0.0
    phase = 0.0
    for index in range(count):
        t = index / RATE
        u = index / (count - 1)
        # Gentle noise low-pass and explicit zero endpoints avoid harsh clicks.
        filtered_noise += 0.13 * (rng.uniform(-1, 1) - filtered_noise)
        fade = min(1.0, t / 0.004, (duration - 1 / RATE - t) / 0.012)
        fade = max(0.0, fade)
        if kind == "BossThrow":
            phase += math.tau * (680 - 430 * u) / RATE
            envelope = math.sin(math.pi * u) ** 1.6
            value = envelope * (0.88 * filtered_noise + 0.09 * math.sin(phase))
        elif kind == "BossHit":
            phase += math.tau * (360 + 600 * math.exp(-t * 65)) / RATE
            envelope = math.exp(-t * 43)
            value = envelope * (math.sin(phase) + 0.13 * math.sin(2 * phase))
        else:
            phase += math.tau * (95 + 140 * math.exp(-t * 35)) / RATE
            envelope = math.exp(-t * 24)
            value = envelope * (math.sin(phase) + 0.28 * filtered_noise)
        values.append(value * fade)
    # Modest peaks leave headroom for overlapping one-shot playback.
    peak_target = {"BossThrow": 0.32, "BossHit": 0.40, "GroundImpact": 0.44}[kind]
    scale = peak_target / max(abs(value) for value in values)
    return [round(value * scale * 32767) for value in values]


def metadata(path, folder=False):
    meta = Path(str(path) + ".meta")
    if meta.exists():
        return
    guid = uuid.uuid5(uuid.NAMESPACE_URL, "house-of-bosses/prototype-audio/" + path.name).hex
    body = f"fileFormatVersion: 2\nguid: {guid}\n"
    if folder:
        body += "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n"
    else:
        body += """AudioImporter:
  externalObjects: {}
  serializedVersion: 7
  defaultSettings:
    serializedVersion: 2
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 0
    quality: 1
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {}
  forceToMono: 1
  normalize: 0
  ambisonic: 0
  loadInBackground: 0
  srgb: 1
"""
    meta.write_text(body + "  userData:\n  assetBundleName:\n  assetBundleVariant:\n")


def main():
    OUTPUT.mkdir(parents=True, exist_ok=True)
    metadata(OUTPUT, folder=True)
    for name, duration in [("BossThrow", 0.25), ("BossHit", 0.10), ("GroundImpact", 0.22)]:
        samples = synthesize(name, duration)
        path = OUTPUT / (name + ".wav")
        with wave.open(str(path), "wb") as audio:
            audio.setnchannels(1)
            audio.setsampwidth(2)
            audio.setframerate(RATE)
            audio.writeframes(struct.pack("<" + "h" * len(samples), *samples))
        metadata(path)
        with wave.open(str(path), "rb") as audio:
            assert (audio.getnchannels(), audio.getsampwidth(), audio.getframerate()) == (1, 2, RATE)
            decoded = struct.unpack("<" + "h" * audio.getnframes(), audio.readframes(audio.getnframes()))
        assert decoded[0] == decoded[-1] == 0
        peak = max(abs(value) for value in decoded) / 32768
        rms = math.sqrt(sum((value / 32768) ** 2 for value in decoded) / len(decoded))
        assert peak < 1
        print(f"{path.name}: {len(decoded) / RATE:.3f}s, peak={peak:.4f} ({20 * math.log10(peak):.2f} dBFS), RMS={rms:.4f} ({20 * math.log10(rms):.2f} dBFS)")


if __name__ == "__main__":
    main()
