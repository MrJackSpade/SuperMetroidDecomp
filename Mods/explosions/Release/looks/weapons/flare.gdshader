// The light about the flare of Samus's charge, as benwolfram's pull request #5267 lays it (its WeaponPixels): a disc of whole pixels in
// the flare's colour at 0.18 of it, and without it a ring three pixels wide at 0.12, on half the room's pixels, a checker; each
// added on. What is drawn with it is a square about the flare's middle in its colour, its alpha nought; and each glint, a single
// pixel, its alpha one, which is drawn whole in the colour it is given.
shader_type canvas_item;
render_mode blend_add, unshaded;

// The whole pixel at the flare's middle, how far across the disc is from it, and which half of the room's pixels the ring is drawn on:
// those whose places across and down add up to an odd number, for one, or an even one, for nought.
uniform vec2 middle;
uniform float radius = 11.0;
uniform float odd = 1.0;

varying vec4 tint;
varying vec2 at;

void vertex() {
    tint = COLOR;
    at = VERTEX;
}

// How far across a row so many pixels from the middle a disc so far across reaches, in whole pixels; none past it.
float reach(float across, float row) {
    return row > across ? -1.0 : floor(sqrt(across * across - row * row));
}

void fragment() {
    vec2 cell = floor(at);
    vec2 from = abs(cell - middle);
    float added = 0.0;
    if (from.x <= reach(radius, from.y)) {
        added += 0.18;
    }
    if (from.x <= reach(radius + 3.0, from.y) && (from.y >= radius || from.x > reach(radius, from.y)) && mod(cell.x + cell.y, 2.0) == odd) {
        added += 0.12;
    }
    COLOR = vec4(tint.rgb * mix(added, 1.0, tint.a), 1.0);
}
