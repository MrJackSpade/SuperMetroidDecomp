// The near layer of a hot room's shimmer, as benwolfram's pull request #5267 draws it: everything the room has drawn seen
// through rising, wavering heat, drawn again a little bent, the bending drifting upward through the room and stronger toward
// the display's bottom.
shader_type canvas_item;
// It draws again what lies beneath it, which was lit already: neither the room's lights nor its dark fall on it again.
render_mode unshaded;

#include "look:time"

// What lies beneath it, read smoothly between the game's pixels.
uniform sampler2D screen : hint_screen_texture, filter_linear;
// How far it bends what lies beneath it, as a share of the screen.
uniform float strength = 0.0032;

// Where it lies on the canvas, in the game's pixels: what the heat drifts through, so that it moves with the room.
varying vec2 canvas;

void vertex() {
    canvas = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

// A whole-number hash of a place of the noise's lattice (#4850): exact on any graphics card however far from nought the
// place lies, where the sine of a great number is not on a phone's.
float hash(highp vec2 p) {
    highp uint h = uint(int(p.x)) * 1597334677u ^ uint(int(p.y)) * 3812015801u;
    h = (h ^ (h >> 16u)) * 2246822519u;
    h ^= h >> 13u;
    return float(h & 16777215u) / 16777215.0;
}

// A smooth value noise from 0 to 1.
float noise(highp vec2 p) {
    highp vec2 i = floor(p);
    highp vec2 f = fract(p);
    highp vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

void fragment() {
    vec2 p = canvas * vec2(22.0 / 256.0, 12.0 / 224.0);
    vec2 rising = vec2(0.0, game_time * 1.6);
    float a = noise(p + rising) - 0.5;
    float b = noise(p * 1.9 + rising * 1.4 + vec2(3.7, 1.3)) - 0.5;
    vec2 bend = vec2(a + b * 0.6, (a - b) * 0.35) * strength * mix(0.45, 1.25, SCREEN_UV.y);
    COLOR = texture(screen, SCREEN_UV + bend);
}
