"""
FarmManager20272d - 2D sprite ("model") generator.

Draws the same stylised 2D sprites as ArtFactory.cs and exports them as PNG
files. Uses only the Python standard library (no Pillow required).

Usage:
  python Tools/generate_sprites.py [output_dir]

The default output directory is "Tools/preview". The game prefers a matching
PNG under Assets/Resources/Sprites if present, otherwise it draws the sprites
procedurally, so it always runs.
"""
import math
import os
import random
import struct
import sys
import zlib

PPU = 100  # pixels per world unit

OUT = os.path.abspath(sys.argv[1]) if len(sys.argv) > 1 else os.path.abspath(
    os.path.join(os.path.dirname(__file__), "preview"))
os.makedirs(OUT, exist_ok=True)


def col(r, g, b):
    return (int(round(r * 255)), int(round(g * 255)), int(round(b * 255)))


# Palette
TRUNK = col(0.40, 0.26, 0.14)
FOLIAGE = col(0.20, 0.50, 0.16)
FOLIAGE_LIGHT = col(0.30, 0.62, 0.24)
APPLE = col(0.85, 0.10, 0.08)
STEM = col(0.35, 0.22, 0.10)
LEAF = col(0.25, 0.55, 0.18)
SKIN = col(0.96, 0.76, 0.62)
CLOTHES = col(0.22, 0.36, 0.70)
HAT = col(0.62, 0.46, 0.26)
BOOTS = col(0.16, 0.12, 0.10)
WOOD = col(0.45, 0.30, 0.17)
ROOF = col(0.24, 0.17, 0.12)
DARK = col(0.06, 0.05, 0.05)
SOIL = col(0.35, 0.25, 0.15)
SOIL_DARK = col(0.27, 0.19, 0.11)


class Canvas:
    def __init__(self, world_w, world_h):
        self.ppu = PPU
        self.w = max(4, int(math.ceil(world_w * self.ppu)))
        self.h = max(4, int(math.ceil(world_h * self.ppu)))
        self.buf = [(0, 0, 0, 0)] * (self.w * self.h)

    @property
    def cx(self):
        return self.w * 0.5

    @property
    def cy(self):
        return self.h * 0.5

    def blend(self, x, y, c, a):
        if x < 0 or y < 0 or x >= self.w or y >= self.h or a <= 0.0001:
            return
        i = y * self.w + x
        dr, dg, db, da = self.buf[i]
        fa = da / 255.0
        out_a = a + fa * (1.0 - a)
        if out_a <= 0.0001:
            self.buf[i] = (0, 0, 0, 0)
            return
        inv = 1.0 / out_a
        cr, cg, cb = c
        self.buf[i] = (
            int(round((cr * a + dr * fa * (1.0 - a)) * inv)),
            int(round((cg * a + dg * fa * (1.0 - a)) * inv)),
            int(round((cb * a + db * fa * (1.0 - a)) * inv)),
            int(round(out_a * 255)),
        )

    def fill_circle(self, wx, wy, r, c):
        cx, cy = self.cx + wx * self.ppu, self.cy + wy * self.ppu
        r *= self.ppu
        x0, x1 = int(math.floor(cx - r)) - 1, int(math.ceil(cx + r)) + 1
        y0, y1 = int(math.floor(cy - r)) - 1, int(math.ceil(cy + r)) + 1
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                dx, dy = x + 0.5 - cx, y + 0.5 - cy
                d = math.sqrt(dx * dx + dy * dy)
                self.blend(x, y, c, max(0.0, min(1.0, r - d + 0.5)))

    def fill_ellipse(self, wx, wy, rx, ry, c):
        cx, cy = self.cx + wx * self.ppu, self.cy + wy * self.ppu
        rx *= self.ppu
        ry *= self.ppu
        min_r = min(rx, ry)
        x0, x1 = int(math.floor(cx - rx)) - 1, int(math.ceil(cx + rx)) + 1
        y0, y1 = int(math.floor(cy - ry)) - 1, int(math.ceil(cy + ry)) + 1
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                nx, ny = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
                d = math.sqrt(nx * nx + ny * ny)
                self.blend(x, y, c, max(0.0, min(1.0, (1.0 - d) * min_r + 0.5)))

    def fill_rect(self, wcx, wcy, ww, wh, c):
        cx, cy = self.cx + wcx * self.ppu, self.cy + wcy * self.ppu
        rw, rh = ww * self.ppu, wh * self.ppu
        x0, x1 = int(math.floor(cx - rw * 0.5)), int(math.ceil(cx + rw * 0.5))
        y0, y1 = int(math.floor(cy - rh * 0.5)), int(math.ceil(cy + rh * 0.5))
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.blend(x, y, c, 1.0)

    def fill_line(self, x0, y0, x1, y1, thick, c):
        px0, py0 = self.cx + x0 * self.ppu, self.cy + y0 * self.ppu
        px1, py1 = self.cx + x1 * self.ppu, self.cy + y1 * self.ppu
        thick *= self.ppu
        vx, vy = px1 - px0, py1 - py0
        len2 = vx * vx + vy * vy
        half = thick * 0.5
        minx = int(math.floor(min(px0, px1) - half)) - 1
        maxx = int(math.ceil(max(px0, px1) + half)) + 1
        miny = int(math.floor(min(py0, py1) - half)) - 1
        maxy = int(math.ceil(max(py0, py1) + half)) + 1
        for y in range(miny, maxy + 1):
            for x in range(minx, maxx + 1):
                px, py = x + 0.5, y + 0.5
                t = ((px - px0) * vx + (py - py0) * vy) / len2 if len2 > 1e-6 else 0.0
                t = max(0.0, min(1.0, t))
                dx, dy = px - (px0 + vx * t), py - (py0 + vy * t)
                d = math.sqrt(dx * dx + dy * dy)
                self.blend(x, y, c, max(0.0, min(1.0, half - d + 0.5)))

    def to_png(self, path):
        raw = bytearray()
        for y in range(self.h):
            raw.append(0)  # filter type: none
            for x in range(self.w):
                r, g, b, a = self.buf[y * self.w + x]
                raw += bytes((r, g, b, a))

        def chunk(tag, data):
            out = struct.pack(">I", len(data)) + tag + data
            out += struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)
            return out

        ihdr = struct.pack(">IIBBBBB", self.w, self.h, 8, 6, 0, 0, 0)  # 8-bit RGBA
        png = b"\x89PNG\r\n\x1a\n"
        png += chunk(b"IHDR", ihdr)
        png += chunk(b"IDAT", zlib.compress(bytes(raw), 9))
        png += chunk(b"IEND", b"")
        with open(path, "wb") as f:
            f.write(png)
        print("exported", path)


# ---------------------------------------------------------------------------
# Sprites
# ---------------------------------------------------------------------------
def make_soil():
    c = Canvas(3.4, 3.4)
    c.fill_circle(0, 0, 1.5, SOIL_DARK)
    c.fill_circle(0, 0, 1.28, SOIL)
    return c


def make_apple():
    c = Canvas(0.8, 0.8)
    c.fill_circle(0, 0, 0.18, APPLE)
    c.fill_line(0, 0.12, 0, 0.30, 0.05, STEM)
    c.fill_ellipse(0.10, 0.28, 0.09, 0.05, LEAF)
    return c


def make_worker():
    c = Canvas(1.6, 1.6)
    c.fill_ellipse(-0.18, -0.30, 0.10, 0.13, BOOTS)
    c.fill_ellipse(0.18, -0.30, 0.10, 0.13, BOOTS)
    c.fill_circle(-0.30, 0.05, 0.09, CLOTHES)
    c.fill_circle(0.30, 0.05, 0.09, CLOTHES)
    c.fill_circle(0, 0, 0.26, CLOTHES)
    c.fill_circle(0, 0.22, 0.15, SKIN)
    c.fill_circle(0, 0.24, 0.20, HAT)
    c.fill_circle(0, 0.26, 0.13, HAT)
    c.fill_circle(0, 0.42, 0.04, SKIN)
    return c


def make_warehouse():
    c = Canvas(9.2, 7.2)
    c.fill_rect(0, 0, 8.0, 6.0, WOOD)
    y = -2.4
    while y <= 2.4:
        c.fill_rect(0, y, 8.0, 0.10, ROOF)
        y += 0.9
    c.fill_rect(0, 0, 0.18, 6.0, ROOF)
    c.fill_rect(2.6, 2.4, 0.6, 0.6, ROOF)
    c.fill_rect(-4.0, 0, 0.7, 2.2, DARK)
    c.fill_rect(-4.45, 0, 0.5, 2.6, WOOD)
    c.fill_rect(-2.3, -2.0, 0.7, 0.5, ROOF)
    c.fill_rect(2.3, -2.0, 0.7, 0.5, ROOF)
    return c


def make_tree(size, level):
    trunk_r, canopy_r = {"Small": (0.08, 0.9),
                         "Medium": (0.16, 1.9),
                         "Large": (0.30, 3.3)}[size]
    lvl = {"Barren": 0, "Healthy": 1, "Lush": 2}[level]
    c = Canvas(canopy_r * 2.4, canopy_r * 2.4)
    rnd = random.Random(({"Small": 0, "Medium": 1, "Large": 2}[size]) * 10 + lvl)

    branches = 7
    for i in range(branches):
        ang = i * (2.0 * math.pi / branches) + rnd.random() * 0.4
        length = canopy_r * (0.55 + 0.25 * rnd.random())
        bw = max(0.015, trunk_r * 0.4)
        c.fill_line(0, 0, math.cos(ang) * length, math.sin(ang) * length, bw, TRUNK)

    c.fill_circle(0, 0, trunk_r, TRUNK)

    if lvl > 0:
        blobs = 9 if lvl == 1 else 20
        for _ in range(blobs):
            ang = rnd.random() * 2.0 * math.pi
            dist = rnd.random() * canopy_r * 0.85
            br = canopy_r * (0.22 + 0.22 * rnd.random())
            color = FOLIAGE if rnd.random() < 0.5 else FOLIAGE_LIGHT
            c.fill_circle(math.cos(ang) * dist, math.sin(ang) * dist, br, color)

    return c


SIZES = ["Small", "Medium", "Large"]
LEVELS = ["Barren", "Healthy", "Lush"]

make_soil().to_png(os.path.join(OUT, "Soil.png"))
make_apple().to_png(os.path.join(OUT, "Apple.png"))
make_worker().to_png(os.path.join(OUT, "FarmWorker.png"))
make_warehouse().to_png(os.path.join(OUT, "OldWoodenWarehouse.png"))
for size in SIZES:
    for level in LEVELS:
        make_tree(size, level).to_png(
            os.path.join(OUT, "Tree_%s_%s.png" % (size, level)))

print("DONE")
