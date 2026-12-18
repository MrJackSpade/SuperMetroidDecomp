"""Draws Rebirth's icon and renders every picture the exports take from it (#4777).

The icon is an original drawing: a bold yellow R with a blue edge and a black outline, laid over a riveted shutter
disc of red, orange and gold slices that meet in the centre, the R's corners overhanging the disc's rim a little.

Writes, into godot/game/icon/:
  icon.svg                        the icon, the project's icon (application/config/icon)
  icon.ico                        Windows: the executable's icon, every size rendered from the vector
  launcher_192.png                Android: the launcher's main icon
  adaptive_foreground_432.png     Android: the adaptive icon's layers
  adaptive_background_432.png
  adaptive_monochrome_432.png

Every raster is rendered from the vector at its own size by Godot's SVG renderer (tools/icon/rasterize.gd), the one
that draws icon.svg in the game; none is shrunk from a larger raster.

Usage: python tools/icon/make_icon.py
The Godot binary is read from the GODOT4_BIN environment variable.
"""
import json
import math
import os
import struct
import subprocess
import sys
import tempfile
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
OUT = REPO / "godot" / "game" / "icon"
RASTERIZER = Path(__file__).resolve().parent / "rasterize.gd"

SIZE = 512
CX = CY = SIZE / 2
RADIUS = 192          # disc radius, inside the black rim; the R's corners overhang it
SLICES = 8
SWIRL = math.radians(18)   # how far each slice edge bends, for a spinning shutter
COLOURS = ["#D8261C", "#F28A1A", "#F6B41C"]
RIVET_RADIUS = 7
RIVET_DISTANCE = 177

YELLOW = "#FFE422"
BLUE = "#2F8FE0"
BLACK = "#111111"

# The R, drawn on its own grid: a straight stem, a chamfered bowl with a counter, a diagonal leg.
R_OUTER = [(150, 106), (320, 106), (370, 156), (370, 224), (336, 258),
           (380, 406), (302, 406), (264, 276), (222, 276), (222, 406), (150, 406)]
R_COUNTER = [(222, 156), (288, 156), (302, 170), (302, 212), (288, 226), (222, 226)]
R_SHIFT_X = -9
R_OUTLINE = 34        # the black outline's stroke; half of it lies outside the R
R_EDGE = 16           # the blue edge's stroke

# Android's adaptive icon: 108 dp drawn at 432 px. Launchers mask it to as little as the middle 66 dp (264 px), so the
# whole badge, overhanging corners and all, is fitted inside that circle.
ADAPTIVE = 432
ADAPTIVE_SAFE_RADIUS = 132
ADAPTIVE_BACKGROUND = "#161B29"
MONOCHROME_GAP = 14   # the clear gap between the R and the rim in the monochrome layer

ICO_SIZES = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256]
LAUNCHER_SIZE = 192


def point(angle, distance):
    return CX + distance * math.cos(angle), CY + distance * math.sin(angle)


def fmt(p):
    return f"{p[0]:.2f},{p[1]:.2f}"


def slice_path(i):
    a0 = 2 * math.pi * i / SLICES - math.pi / 2
    a1 = 2 * math.pi * (i + 1) / SLICES - math.pi / 2
    rim0, rim1 = point(a0, RADIUS), point(a1, RADIUS)
    ctrl0, ctrl1 = point(a0 - SWIRL, RADIUS / 2), point(a1 - SWIRL, RADIUS / 2)
    return (f"M{CX},{CY} Q{fmt(ctrl0)} {fmt(rim0)} "
            f"A{RADIUS},{RADIUS} 0 0,1 {fmt(rim1)} "
            f"Q{fmt(ctrl1)} {CX},{CY} Z")


def shifted(points):
    return [(x + R_SHIFT_X, y) for x, y in points]


def polygon(points):
    return "M" + " L".join(f"{x},{y}" for x, y in shifted(points)) + " Z"


def r_path():
    return polygon(R_OUTER) + " " + polygon(R_COUNTER)


def inside(p, poly):
    x, y = p
    hit = False
    for (x0, y0), (x1, y1) in zip(poly, poly[1:] + poly[:1]):
        if (y0 > y) != (y1 > y) and x < x0 + (y - y0) * (x1 - x0) / (y1 - y0):
            hit = not hit
    return hit


def distance_to_outline(p, poly):
    best = math.inf
    for (x0, y0), (x1, y1) in zip(poly, poly[1:] + poly[:1]):
        dx, dy = x1 - x0, y1 - y0
        t = max(0.0, min(1.0, ((p[0] - x0) * dx + (p[1] - y0) * dy) / (dx * dx + dy * dy)))
        best = min(best, math.hypot(p[0] - x0 - t * dx, p[1] - y0 - t * dy))
    return best


def rivet(i):
    """The rivet nearest the slice's middle that sits clear of the R; None where the R covers the slice's rivet."""
    poly = shifted(R_OUTER)
    clearance = R_OUTLINE / 2 + RIVET_RADIUS + 4
    step = 2 * math.pi / SLICES
    mid = step * (i + 0.5) - math.pi / 2
    for k in range(0, 9):
        for sign in (1, -1):
            p = point(mid + sign * k * step * 0.04, RIVET_DISTANCE)
            if not inside(p, poly) and distance_to_outline(p, poly) >= clearance:
                return p
    return None


def badge():
    """The disc and the R, on the 512 grid."""
    parts = [f'<circle cx="{CX}" cy="{CY}" r="{RADIUS + 8}" fill="{BLACK}"/>']
    for i in range(SLICES):
        parts.append(f'<path d="{slice_path(i)}" fill="{COLOURS[i % len(COLOURS)]}" '
                     f'stroke="{BLACK}" stroke-width="8" stroke-linejoin="round"/>')
        p = rivet(i)
        if p is not None:
            parts.append(f'<circle cx="{p[0]:.2f}" cy="{p[1]:.2f}" r="{RIVET_RADIUS}" fill="{BLACK}"/>')
    parts.append(f'<circle cx="{CX}" cy="{CY}" r="{RADIUS + 4}" fill="none" stroke="{BLACK}" stroke-width="16"/>')
    r = r_path()
    parts.append(f'<path d="{r}" fill="none" stroke="{BLACK}" stroke-width="{R_OUTLINE}" stroke-linejoin="miter"/>')
    parts.append(f'<path d="{r}" fill="none" stroke="{BLUE}" stroke-width="{R_EDGE}" stroke-linejoin="miter"/>')
    parts.append(f'<path d="{r}" fill="{YELLOW}" fill-rule="evenodd"/>')
    return parts


def badge_reach():
    """How far from the centre the badge reaches: the R's mitred outline at its farthest corner, or the rim."""
    corners = max(math.hypot(x - CX, y - CY) for x, y in shifted(R_OUTER))
    return max(corners + R_OUTLINE / 2 * math.sqrt(2), RADIUS + 8)


def svg(size, parts):
    return "\n".join([f'<svg xmlns="http://www.w3.org/2000/svg" width="{size}" height="{size}" '
                      f'viewBox="0 0 {size} {size}">', *parts, "</svg>"]) + "\n"


def fitted(parts):
    """Parts drawn on the 512 grid, fitted into the adaptive icon's safe circle."""
    scale = ADAPTIVE_SAFE_RADIUS / badge_reach()
    offset = ADAPTIVE / 2 - CX * scale
    return [f'<g transform="translate({offset:.3f},{offset:.3f}) scale({scale:.5f})">', *parts, "</g>"]


def icon_svg():
    return svg(SIZE, badge())


def foreground_svg():
    return svg(ADAPTIVE, fitted(badge()))


def background_svg():
    return svg(ADAPTIVE, [f'<rect width="{ADAPTIVE}" height="{ADAPTIVE}" fill="{ADAPTIVE_BACKGROUND}"/>'])


def monochrome_svg():
    """The rim and the R in one colour, a clear gap cut around the R where it crosses the rim."""
    gap = R_OUTLINE + 2 * MONOCHROME_GAP
    r = r_path()
    mask = ['<mask id="clear-of-r" maskUnits="userSpaceOnUse" x="0" y="0" width="512" height="512">',
            '<rect width="512" height="512" fill="#FFFFFF"/>',
            f'<path d="{polygon(R_OUTER)}" fill="#000000" stroke="#000000" stroke-width="{gap}" '
            'stroke-linejoin="miter"/>',
            '</mask>']
    parts = ["<defs>", *mask, "</defs>",
             f'<circle cx="{CX}" cy="{CY}" r="{RADIUS + 4}" fill="none" stroke="#FFFFFF" stroke-width="16" '
             'mask="url(#clear-of-r)"/>',
             # The R as far out as its outline reaches, its counter open as narrow as the outline leaves it.
             f'<path d="{r}" fill="#FFFFFF" fill-rule="evenodd" stroke="#FFFFFF" stroke-width="{R_OUTLINE}" '
             'stroke-linejoin="miter"/>']
    return svg(ADAPTIVE, fitted(parts))


def write_ico(path, pngs):
    """An .ico of PNG images, one per size, as Windows Vista and later read them."""
    header = struct.pack("<HHH", 0, 1, len(pngs))
    entries, data = [], []
    offset = 6 + 16 * len(pngs)
    for size, png in pngs:
        dim = 0 if size >= 256 else size
        entries.append(struct.pack("<BBBBHHII", dim, dim, 0, 0, 1, 32, len(png), offset))
        data.append(png)
        offset += len(png)
    path.write_bytes(header + b"".join(entries) + b"".join(data))


def png_size(png):
    if png[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("not a PNG")
    return struct.unpack(">II", png[16:24])


def rasterize(godot, jobs):
    with tempfile.TemporaryDirectory() as work:
        jobs_file = Path(work) / "jobs.json"
        jobs_file.write_text(json.dumps(jobs), encoding="utf-8")
        result = subprocess.run([godot, "--headless", "--script", str(RASTERIZER), "--", str(jobs_file)],
                                cwd=work, capture_output=True, text=True)
        if result.returncode != 0:
            raise RuntimeError(f"Godot's rasterizer failed ({result.returncode}):\n{result.stdout}\n{result.stderr}")
    for job in jobs:
        png = Path(job["png"]).read_bytes()
        if png_size(png) != (job["size"], job["size"]):
            raise RuntimeError(f"{job['png']} is {png_size(png)}, not {job['size']} square")


def main():
    godot = os.environ.get("GODOT4_BIN")
    if not godot:
        raise RuntimeError("GODOT4_BIN is not set")
    OUT.mkdir(parents=True, exist_ok=True)
    icon = OUT / "icon.svg"
    icon.write_text(icon_svg(), encoding="utf-8")
    with tempfile.TemporaryDirectory() as work:
        work = Path(work)
        layers = {"foreground": foreground_svg(), "background": background_svg(), "monochrome": monochrome_svg()}
        for name, text in layers.items():
            (work / f"{name}.svg").write_text(text, encoding="utf-8")
        ico_pngs = {size: work / f"ico_{size}.png" for size in ICO_SIZES}
        jobs = [{"svg": str(icon), "png": str(png), "size": size, "scale": size / SIZE}
                for size, png in ico_pngs.items()]
        jobs.append({"svg": str(icon), "png": str(OUT / f"launcher_{LAUNCHER_SIZE}.png"),
                     "size": LAUNCHER_SIZE, "scale": LAUNCHER_SIZE / SIZE})
        for name in layers:
            jobs.append({"svg": str(work / f"{name}.svg"), "png": str(OUT / f"adaptive_{name}_{ADAPTIVE}.png"),
                         "size": ADAPTIVE, "scale": 1.0})
        rasterize(godot, jobs)
        write_ico(OUT / "icon.ico", [(size, ico_pngs[size].read_bytes()) for size in ICO_SIZES])


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        print(f"make_icon: {error!r}", file=sys.stderr)
        raise
