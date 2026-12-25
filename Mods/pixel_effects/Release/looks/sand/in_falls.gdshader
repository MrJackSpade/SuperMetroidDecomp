// The enemies in falling sand, drawn again over the fall in their own colours, as benwolfram's pull request #5256 draws
// them (its fall over): as lit as in a lit room, warmed a little by the sand about them, coming into their colours over the fall's
// sides, grains passing in front of them now and then, pattering on what of them faces up and thrown off their tops. Each drawing is
// the part of one of their pictures that lies in a tile of falling sand (pen:picture_seen_part), carrying what lies about the tile.
shader_type canvas_item;
render_mode unshaded;

#include "look:time"

// How many tiles of falling sand lie beside this one, to its left and to its right.
instance uniform vec2 beside = vec2(0.0);
// The falling sand's own middle shade, from its picture, which the fall is drawn in.
uniform vec3 grain;
// How much of the light the world's darkness leaves, given to every look's shader.
uniform float light_left = 1.0;
// 1 with REDUCED MOTION or SOFT FLASHES: no grains pass in front of them, land on them or are thrown off them.
uniform float steady = 0.0;

// Their own colours warmed by the sand about them.
const vec3 WARMED = vec3(1.0, 0.965, 0.902);
// How much of their own colours shows at the fall's sides: less than within, so that they do not change at once as they go in or
// out, and enough that the fall's side does not part them in two.
const float AT_SIDES = 0.6;

varying vec2 world;
varying vec4 tint;

void vertex() {
    world = VERTEX;
    tint = COLOR;
}

float hash(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

// Whether the picture has a pixel drawn at a place in it; past its edges it has none.
bool theirs(sampler2D picture, ivec2 p) {
    return all(greaterThanEqual(p, ivec2(0))) && all(lessThan(p, textureSize(picture, 0))) && texelFetch(picture, p, 0).a >= 0.5;
}

void fragment() {
    vec2 at = floor(world);
    ivec2 p = ivec2(floor(UV / TEXTURE_PIXEL_SIZE));
    // How far they are from the fall's sides (AT_SIDES) to where they show whole: none at its outer two pixels, all past the ten
    // beyond them; past fewer in a fall one or two tiles wide, so that they show whole down its middle.
    float across = at.x - floor(at.x / 16.0) * 16.0;
    float into = min(beside.x * 16.0 + across + 0.5, beside.y * 16.0 + 15.5 - across);
    float middle = (beside.x + beside.y + 1.0) * 8.0;
    float shows = clamp((into - 2.0) / min(10.0, middle * 0.625 - 2.0), 0.0, 1.0);
    float update = round(game_time * 60.0);
    float frame = floor(update / 2.0);
    // Sand as lit as the fall is.
    vec3 sand = grain * clamp(light_left * 0.75 + 0.35, 0.45, 1.0);
    vec4 colour = vec4(0.0);
    if (theirs(TEXTURE, p)) {
        vec3 own = texelFetch(TEXTURE, p, 0).rgb;
        // What of them glows, bright and strongly green, as the visor, shows whole at the fall's sides too: their pictures carry
        // nothing else to tell it by.
        float brightest = max(own.r, max(own.g, own.b));
        bool glows = brightest > 0.7 && brightest - min(own.r, min(own.g, own.b)) > 0.45 && own.g > own.r + 0.2;
        colour = vec4(own * WARMED, glows ? 1.0 : mix(AT_SIDES, 1.0, shows));
        if (steady < 0.5 && hash(vec2(at.x, floor((at.y - update) / 3.0))) < 0.1 * shows) {
            colour = vec4(mix(colour.rgb, sand, 0.7), 1.0);
        }
        if (steady < 0.5 && !theirs(TEXTURE, p - ivec2(0, 1)) && hash(vec2(p) + frame * 7.0) < 0.3 * shows) {
            colour = vec4(sand * 1.2, 1.0);
        }
    } else if (steady < 0.5 && shows > 0.0) {
        // Grains thrown off their tops, up to three pixels, gone in a moment.
        for (int k = 1; k <= 3; k++) {
            if (theirs(TEXTURE, p + ivec2(0, k)) && hash(vec2(p) + frame * 13.0) <= 0.25 / float(k)) {
                colour = vec4(sand * 1.2, 1.0);
                break;
            }
        }
    }
    if (colour.a <= 0.0) {
        discard;
    }
    COLOR = vec4(colour.rgb, colour.a * tint.a);
}
