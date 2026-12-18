"""Writes the styles of lettering the asset extractor completes the cartridge's letterings from (#4834).

Each font of Patrick H. Lauke's FontStruct collection of Super Metroid's letterings is built of square bricks, one a
pixel of the cartridge's: this reads each font's outlines and writes each character as the pixels its bricks cover, one
text file a style, into the extractor's Styles folder, which it carries in itself. The fonts are the two the Godot game
draws its own menus in (godot/game/fonts) and those of the collection the cartridge's other letterings are drawn in
(tools/fonts/collection), each with its licence beside it.

    python tools/fonts/write_styles.py        (from the root of the working tree)

A style's file gives "rows", how many pixels high its characters are from the top of its tallest to the bottom of its
lowest, and then each character: a line of the character alone, and a line of its pixels for each row, "#" for a pixel
drawn and "." for one clear. The extractor lays a character as its own lettering lays its letters: where its letters
begin, a gap after each as wide as its own.
"""
import functools
import math
import os
import sys

from fontTools.pens.basePen import BasePen
from fontTools.ttLib import TTFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
STYLES = os.path.join(ROOT, 'extractor', 'SuperMetroid.AssetExtraction.Rebirth', 'Styles')

# Each style: its name in the extractor, its font and the page it was published on.
FONTS = [
    ('snes', 'godot/game/fonts/super-metroid-snes/super-metroid-snes.ttf', 'Super Metroid (SNES)', 'https://fontstruct.com/fontstructions/show/2384941'),
    ('large', 'godot/game/fonts/super-metroid-large-snes/super-metroid-large-snes.ttf', 'Super Metroid (Large) (SNES)', 'https://fontstruct.com/fontstructions/show/2384938'),
    ('intro', 'tools/fonts/collection/super-metroid-intro-snes/super-metroid-intro-snes.ttf', 'Super Metroid (Intro) (SNES)', 'https://fontstruct.com/fontstructions/show/2381702'),
    ('large_alt', 'tools/fonts/collection/super-metroid-large-alt-snes/super-metroid-large-alt-snes.ttf', 'Super Metroid (Large Alt) (SNES)', 'https://fontstruct.com/fontstructions/show/2383815'),
    ('small', 'tools/fonts/collection/super-metroid-small-snes/super-metroid-small-snes.ttf', 'Super Metroid (Small) (SNES)', 'https://fontstruct.com/fontstructions/show/2387216'),
    ('small_alt', 'tools/fonts/collection/super-metroid-small-alt-snes/super-metroid-small-alt-snes.ttf', 'Super Metroid (Small Alt) (SNES)', 'https://fontstruct.com/fontstructions/show/2388658'),
]

# The characters a style is written with: those a lettering of the game can be completed with.
WANTED = set('ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,!?\'-:()')


class Outline(BasePen):
    """A glyph's contours as polygons of points, curves cut into short straight lines."""

    def __init__(self, glyphs):
        super().__init__(glyphs)
        self.contours = []
        self._points = []

    def _moveTo(self, point):
        self._points = [point]

    def _lineTo(self, point):
        self._points.append(point)

    def _curveToOne(self, one, two, three):
        start = self._points[-1]
        for step in range(1, 9):
            t = step / 8
            self._points.append(tuple((1 - t) ** 3 * start[k] + 3 * (1 - t) ** 2 * t * one[k] + 3 * (1 - t) * t * t * two[k] + t ** 3 * three[k] for k in (0, 1)))

    def _qCurveToOne(self, one, two):
        start = self._points[-1]
        for step in range(1, 9):
            t = step / 8
            self._points.append(tuple((1 - t) ** 2 * start[k] + 2 * (1 - t) * t * one[k] + t * t * two[k] for k in (0, 1)))

    def _closePath(self):
        self.contours.append(self._points)
        self._points = []

    _endPath = _closePath


def inside(contours, x, y):
    """Whether (x, y) is inside the contours, by their winding."""
    winding = 0
    for contour in contours:
        for index, (x0, y0) in enumerate(contour):
            x1, y1 = contour[(index + 1) % len(contour)]
            side = (x1 - x0) * (y - y0) - (x - x0) * (y1 - y0)
            if y0 <= y < y1 and side > 0:
                winding += 1
            elif y1 <= y < y0 and side < 0:
                winding -= 1
    return winding != 0


def write(name, path, title, page):
    font = TTFont(os.path.join(ROOT, path))
    glyphs, characters = font.getGlyphSet(), font.getBestCmap()
    outlines = {}
    numbers = set()
    for code, glyph in characters.items():
        if chr(code) not in WANTED:
            continue
        outline = Outline(glyphs)
        glyphs[glyph].draw(outline)
        outlines[chr(code)] = (outline.contours, font['hmtx'][glyph][0])
        numbers.update(abs(round(value)) for contour in outline.contours for point in contour for value in point)
        numbers.add(font['hmtx'][glyph][0])
    brick = functools.reduce(math.gcd, [number for number in numbers if number])
    top = max(max(point[1] for contour in contours for point in contour) for contours, _ in outlines.values() if contours)
    bottom = min(min(point[1] for contour in contours for point in contour) for contours, _ in outlines.values() if contours)
    rows = round((top - bottom) / brick)
    lines = [f'# {title} by Patrick H. Lauke{", " + page if page else ""}, licensed under a Creative Commons Attribution licence',
             '# (http://creativecommons.org/licenses/by/3.0/), made with FontStruct; written from it by tools/fonts/write_styles.py.',
             f'rows {rows}']
    for character in sorted(outlines):
        contours, advance = outlines[character]
        across = advance // brick
        lines.append(character)
        for row in range(rows):
            y = top - (row + 0.5) * brick
            lines.append(''.join('#' if inside(contours, (column + 0.5) * brick, y) else '.' for column in range(across)))
    with open(os.path.join(STYLES, name + '.txt'), 'w', encoding='utf-8', newline='\n') as file:
        file.write('\n'.join(lines) + '\n')


def main():
    os.makedirs(STYLES, exist_ok=True)
    for name, path, title, page in FONTS:
        write(name, path, title, page)
    print(f'{len(FONTS)} styles written to {STYLES}')


if __name__ == '__main__':
    sys.exit(main())
