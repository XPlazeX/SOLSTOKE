"""Generate white radial sprites for Unity's Linear color space (Python 3, no deps).

Run from any directory: python Tools/generate_radial_gradients.py

Let r be normalized radius and t = clamp(1 - r, 0, 1).
LinearRadGrad:             alpha = srgb_to_linear(t)
LinearRadGrad_Smooth:      alpha = srgb_to_linear(t*t*(3 - 2*t))
LinearRadGrad_Focused:     alpha = srgb_to_linear(t**1.5)
LinearRadGrad_LinearAlpha: alpha = t

The first three curves compensate the DISPLAY brightness of white blended over
black in Linear rendering. Alpha itself is never automatically sRGB-decoded.
The last curve is a mathematically linear opacity ramp for comparison.
The compensation is approximate over other backgrounds, with sprite tint/alpha,
custom blend modes or post-processing; no one alpha curve can match every case.

RGB stays white even in transparent texels (straight alpha). A subpixel core
makes the four center pixels fully opaque, with zero alpha at the image edges.
512px / 256 PPU preserves the original 64px / 32 PPU sprite's world size.
Existing asset and sprite GUIDs are retained when regenerating.
"""

from pathlib import Path
import math
import re
import struct
import uuid
import zlib


OUTPUT = Path(__file__).resolve().parents[1] / "Assets/Levels/Backgrounds"
SIZE = 512
PIXELS_PER_UNIT = 256
VARIANTS = (
    ("LinearRadGrad", lambda t: srgb_to_linear(t)),
    ("LinearRadGrad_Smooth", lambda t: srgb_to_linear(t * t * (3 - 2 * t))),
    ("LinearRadGrad_Focused", lambda t: srgb_to_linear(t ** 1.5)),
    ("LinearRadGrad_LinearAlpha", lambda t: t),
)


def srgb_to_linear(value):
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def png_chunk(kind, data):
    return (struct.pack(">I", len(data)) + kind + data
            + struct.pack(">I", zlib.crc32(kind + data) & 0xFFFFFFFF))


def write_png(path, width, height, rgba):
    # Lossless 8-bit RGBA; alpha is data, RGB is white in every texel.
    stride = width * 4
    rows = b"".join(b"\0" + rgba[y * stride:(y + 1) * stride] for y in range(height))
    path.write_bytes(
        b"\x89PNG\r\n\x1a\n"
        + png_chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0))
        + png_chunk(b"IDAT", zlib.compress(rows, 9))
        + png_chunk(b"IEND", b"")
    )


def main():
    template = (OUTPUT / "LinearRadGrad.png.meta").read_text(encoding="utf-8")
    half = (SIZE - 1) / 2
    core = math.sqrt(0.5)
    for name, curve in VARIANTS:
        rgba = bytearray()
        for y in range(SIZE):
            for x in range(SIZE):
                radius = max(0.0, (math.hypot(x - half, y - half) - core) / (half - core))
                t = max(0.0, 1.0 - radius)
                alpha = int(curve(t) * 255 + 0.5)
                rgba.extend((255, 255, 255, alpha))
        write_png(OUTPUT / (name + ".png"), SIZE, SIZE, rgba)

        meta_path = OUTPUT / (name + ".png.meta")
        if meta_path.exists():
            meta = meta_path.read_text(encoding="utf-8")
        else:
            meta = re.sub(r"(?m)^guid: \w+$", "guid: " + uuid.uuid4().hex, template)
            meta = re.sub(r"(?m)^    spriteID: \w+$", "    spriteID: " + uuid.uuid4().hex, meta)
        meta = re.sub(r"(?m)^  spritePixelsToUnits: .+$", f"  spritePixelsToUnits: {PIXELS_PER_UNIT}", meta)
        # Full rect avoids Unity trimming the faint tails differently per curve.
        meta = re.sub(r"(?m)^  spriteMeshType: .+$", "  spriteMeshType: 0", meta)
        meta_path.write_text(meta, encoding="utf-8", newline="\n")
        print(f"Generated {name}.png ({SIZE}x{SIZE}, {PIXELS_PER_UNIT} PPU)")


if __name__ == "__main__":
    main()
