// A drop of energy lying, drawn as a ball of plasma on the game's pixels, in the cartridge's magenta: lit from its upper left,
// a swirl turning in it, its rim dark, sparks circling it, each with a short trail and hidden as it passes behind, and a glow
// about it in dithered steps. What is drawn with it is the ball's still picture (orb.luau) where the ball lies, of which only
// the middle is used; its tint says whether the ball is a big one (its red), how far on its turning is of the others' (its green)
// and how faint it is, a drop still forming being faint (its alpha). It gives its own light: as much as the world's dark leaves
// of it and a thing's faint glow over that, as the other drops show with theirs (glow.gdshader).
shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;

// The updates its turning has gone on for, over which every part of it comes round, and how far it has swelled, from 0 to 1.
uniform float turned = 0.0;
uniform float swell = 0.5;
// How strong the glow about it is: none while the lighting is off.
uniform float aura = 0.0;
// The colour that undoes the world's dark, which every look's shader is given.
uniform vec4 light_shining = vec4(1.0);
// How much of its strength every light and glow of the game's gives off.
global uniform float light_given;

// Twice an item's faint glow, as the other drops' glow is.
const float GLOW = 0.7;
// How far from its middle anything of a big one and of a small one reaches: the glow about it.
const float BIG_REACH = 26.0;
const float SMALL_REACH = 17.0;
const vec3 PINK = vec3(248.0, 40.0, 248.0) / 255.0;

varying flat vec4 drawn;
varying flat vec2 middle;
varying vec2 at;

void vertex() {
    drawn = COLOR;
    vec2 size = 1.0 / TEXTURE_PIXEL_SIZE;
    middle = floor(VERTEX - UV * size + size / 2.0 + 0.5);
    VERTEX = middle + (UV * 2.0 - 1.0) * (drawn.r > 0.5 ? BIG_REACH : SMALL_REACH);
    at = VERTEX;
}

// The ball's colours, darkest first, each one the console has.
vec3 shade(int step) {
    return (step <= 0 ? vec3(40.0, 0.0, 56.0) : step == 1 ? vec3(104.0, 0.0, 136.0) : step == 2 ? vec3(176.0, 0.0, 184.0)
        : step == 3 ? vec3(248.0, 40.0, 248.0) : step == 4 ? vec3(248.0, 160.0, 248.0) : vec3(248.0)) / 255.0;
}

// The order pixels are dithered in, four by four, from 0 to 1.
int pair(int x, int y) {
    return (x * 2) ^ (y * 3);
}

float dither(ivec2 pixel) {
    return (float(pair(pixel.x & 1, pixel.y & 1) * 4 + pair((pixel.x >> 1) & 1, (pixel.y >> 1) & 1)) + 0.5) / 16.0;
}

void fragment() {
    bool big = drawn.r > 0.5;
    float time = turned + floor(drawn.g * 255.0 + 0.5);
    float radius = big ? 6.2 + 0.9 * swell : 3.1 + 0.5 * swell;
    float orbit = radius + (big ? 3.4 : 2.4);
    ivec2 pixel = ivec2(floor(at - middle));
    vec2 from = vec2(pixel) + 0.5;
    float away = length(from);
    float order = dither(pixel);

    // The glow, in three steps.
    float near = max(1.0 - away / (big ? BIG_REACH : SMALL_REACH), 0.0);
    vec4 shown = vec4(PINK * floor(near * 3.0 + order) / 3.0 * aura * (0.55 + 0.35 * swell) * light_given, 0.0);
    float bright = min(1.0 / light_shining.r + GLOW * light_given, 1.0);

    if (away <= radius) {
        float share = away / radius;
        float lit = 0.42 * sqrt(1.0 - share * share) - 0.3 * (from.x * 0.55 + from.y * 0.75) / radius
            + 0.2 * sin(atan(from.y, from.x) * 2.0 + share * 5.0 - time * TAU / 45.0) + 0.18 + 0.12 * swell;
        if (share > 1.0 - 1.1 / radius) {
            lit = min(lit, 0.3);
        }
        if (length(from + radius * vec2(0.35, 0.4)) < radius * 0.24) {
            lit = 1.0;
        }
        shown = vec4(shade(clamp(int(floor(lit * 5.4 + (order - 0.5) * 0.7)), 0, 5)) * bright, 1.0);
    }

    // The sparks, each the first of four pixels, the rest where it has been: only near the way they go round.
    if (away <= orbit + 2.0) {
        int sparks = big ? 3 : 2;
        for (int spark = 0; spark < sparks; spark++) {
            for (int behind = 3; behind >= 0; behind--) {
                float turn = time * TAU / 90.0 + float(spark) * TAU / float(sparks) - float(behind) * 0.16;
                vec2 place = vec2(cos(turn), sin(turn) * 0.42) * orbit - vec2(0.0, cos(turn) * 1.6);
                if ((sin(turn) >= 0.0 || length(place) >= radius) && ivec2(floor(place)) == pixel) {
                    float solid = 1.0 - float(behind) * 0.2;
                    shown = vec4(shade(4 - behind) * bright * solid + shown.rgb * (1.0 - solid), max(shown.a, solid));
                }
            }
        }
    }
    COLOR = shown * drawn.a;
}
