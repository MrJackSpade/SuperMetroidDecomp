// Falling sand, as benwolfram's pull request #5256 draws it (its RealSand's near look): the cartridge's falling sand, a still
// dither, set falling straight down, slower than it pulls Samus. It is solid, one shade of the sand's own colour, with one grain
// in ten, a pixel wide and two tall, a little lighter (more so in a dark room), half its columns falling faster than the rest. It
// is round: a little lighter down its middle than at its sides, and it churns where it lands. It breaks over Samus's head and
// over an enemy's, and falls thinner below them; what is in it shows through it evenly, half veiled. A lip a little lighter shows where it pours over an edge, and its sides waver
// as it falls. Water it lies in bends it no more than it falls. It is lit as the tiles it is drawn over were lit: the picture
// beneath over the cartridge's picture, about each pixel. Each drawing of it is one of its tiles, the picture the tile shows now
// (pen:picture_part), carrying how it falls there and what lies about it.
shader_type canvas_item;
// It is lit as what lies beneath it was lit, which it reads: neither the room's lights nor its dark fall on it again.
render_mode unshaded;

#include "look:time"
#include "look:beneath"

// How it falls on its tile: how many pixels an update it pulls, and how many tiles of falling sand lie beside it, to its left and
// to its right, up to eight.
instance uniform vec4 fall = vec4(0.0);
// Whether its tile pours over an edge (no falling sand above it), lands (none below it), and lies at the fall's left or right
// side (none beside it), each 1 where it does.
instance uniform vec4 sides = vec4(0.0);
// The falling sand's own dark and middle shades, from its picture.
uniform vec3 shade_dark;
uniform vec3 shade_middle;
// Samus and the enemies whose heads are in falling sand, Samus first, each its body's left, top, right and bottom in the room's
// pixels: the sand breaks over each.
uniform vec4 body0;
uniform vec4 body1;
uniform vec4 body2;
uniform vec4 body3;
uniform vec4 body4;
uniform vec4 body5;
uniform vec4 body6;
uniform vec4 body7;
uniform float body_count = 0.0;
// Whether water the sand lies in bends what lies in it as it moves, where its surface lies, and whether that lies within the
// room: the sand is drawn bent the other way, so that it falls straight down.
uniform float warble = 0.0;
uniform float surface = 0.0;
uniform float surfaced = 1.0;

varying vec2 world;

void vertex() {
    world = VERTEX;
}

float hash(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

float bright(vec3 c) {
    return dot(c, vec3(0.299, 0.587, 0.114));
}

// A pixel of the tile's picture, at a point in its tile, the picture going on above, below and beside it.
vec4 picture(sampler2D tile, vec2 p) {
    return texelFetch(tile, ivec2(int(mod(p.x, 16.0)), int(mod(p.y, 16.0))), 0);
}

// Smooth noise, from nothing to one, changing over about one unit.
float soft(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

// The water's noise, as the water of this mod's liquids bends what lies in it: a whole-number hash of the noise's lattice.
float water_hash(highp vec2 p) {
    highp uint h = uint(int(p.x)) * 1597334677u ^ uint(int(p.y)) * 3812015801u;
    h = (h ^ (h >> 16u)) * 2246822519u;
    h ^= h >> 13u;
    return float(h & 16777215u) / 16777215.0;
}

float water_noise(highp vec2 p) {
    highp vec2 i = floor(p);
    highp vec2 f = fract(p);
    highp vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(water_hash(i), water_hash(i + vec2(1.0, 0.0)), u.x), mix(water_hash(i + vec2(0.0, 1.0)), water_hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

// How far the water's moving bends what lies in it, in the room's pixels, as this mod's liquids bend it: some three and a half
// pixels at the most, less so right at the surface.
vec2 water_bend(vec2 at, float below) {
    float t = game_time * 3.0;
    vec2 drift = vec2(water_noise(at * 0.07 + vec2(t * 0.35, t * 0.2)), water_noise(at * 0.07 + vec2(17.0 - t * 0.25, t * 0.4))) - 0.5;
    return drift * 3.5 * smoothstep(0.0, 4.0, below);
}

// One layer of the fall's grains, falling at a pace, in pixels an update: every grain a pixel wide and two tall, nearly all of
// one shade between its darkest and middle ones and one in ten a little lighter, darker, as the cartridge's is with half of it
// gaps. It moves a whole number of pixels each update, its pace's worth over time, so it does not twinkle.
vec3 grains(vec2 at, float pace, float layer) {
    float down = at.y - floor(round(game_time * 60.0) * pace);
    vec2 cell = vec2(at.x, floor(down / 2.0));
    return mix(shade_dark, shade_middle, hash(cell + layer * 31.0) < 0.1 ? 0.9 : 0.4) * 0.55;
}

// What is behind the fall at this pixel beside one in it (left, top, right, bottom): of the pixels just outside the box on this
// row, an even number of columns away (so on the same square of a checkered layer), the one closest to it.
vec3 beside(vec3 on, vec2 uv, vec2 one, vec2 at, vec4 box) {
    float left = floor(box.x) - 2.0 - at.x;
    left -= mod(left, 2.0);
    float right = floor(box.z) + 1.0 - at.x;
    right += mod(right, 2.0);
    vec3 best = texture(look_beneath, uv + vec2(left, 0.0) * one).rgb;
    for (int k = 1; k < 4; k++) {
        float dx = k == 1 ? left - 2.0 : (k == 2 ? right : right + 2.0);
        vec3 c = texture(look_beneath, uv + vec2(dx, 0.0) * one).rgb;
        if (distance(on, c) < distance(on, best)) {
            best = c;
        }
    }
    return best;
}

vec4 body_at(int b) {
    return b == 0 ? body0 : b == 1 ? body1 : b == 2 ? body2 : b == 3 ? body3 : b == 4 ? body4 : b == 5 ? body5 : b == 6 ? body6 : body7;
}

void fragment() {
    // Everything is worked out for the room's pixel this display pixel lies in, so it is drawn as the room is.
    vec2 at = floor(world);
    vec2 in_tile = at - floor(at / 16.0) * 16.0;
    float pixel = max(abs(dFdy(world.y)), 0.0001);
    vec2 one = SCREEN_PIXEL_SIZE / pixel;
    vec2 uv = SCREEN_UV + (at + 0.5 - world) * one;
    // Where the sand's grains lie: here, less the water's bend, which moves them back here as it is drawn.
    float below = surfaced > 0.5 ? world.y - surface : 1000.0;
    vec2 still = floor(world - (warble > 0.5 && below > 0.0 ? water_bend(world, below) : vec2(0.0)));

    // How lit the sand is here: the picture beneath over the cartridge's, summed over its own pixels about this one, and what it
    // covers: the picture beneath at its gaps about this one.
    vec3 seen = vec3(0.0);
    vec3 drawn = vec3(0.0);
    vec3 behind = vec3(0.0);
    float gaps = 0.0;
    for (int i = -2; i <= 2; i++) {
        for (int j = -2; j <= 2; j++) {
            // Every other column, nine across, and every third row, thirteen down; where Samus or an enemy is over them, from
            // just beside them instead: they are on the picture beneath.
            vec2 o = vec2(float(i) * 2.0, float(j) * 3.0);
            for (int b = 0; b < int(body_count); b++) {
                vec4 box = body_at(b);
                vec2 q = at + o;
                if (q.x >= box.x - 1.0 && q.x < box.z + 1.0 && q.y >= box.y - 1.0 && q.y < box.w + 1.0) {
                    o.x = q.x - box.x < box.z - q.x ? box.x - 2.0 - at.x - float(i + 2) * 2.0 : box.z + 1.0 - at.x + float(i + 2) * 2.0;
                }
            }
            vec4 p = picture(TEXTURE, in_tile + o);
            vec3 s = texture(look_beneath, uv + o * one).rgb;
            if (p.a > 0.5) {
                seen += s;
                drawn += p.rgb;
            }
            vec2 near = vec2(float(i), float(j));
            if (abs(i) <= 1 && abs(j) <= 1 && picture(TEXTURE, in_tile + near).a < 0.5) {
                behind += texture(look_beneath, uv + near * one).rgb;
                gaps += 1.0;
            }
        }
    }
    if (bright(drawn) < 0.1) {
        discard;
    }
    vec3 light = seen / max(drawn, vec3(0.03));
    behind = gaps > 0.0 ? behind / gaps : texture(look_beneath, uv).rgb;
    // At a gap of the cartridge's dither the picture beneath shows what is behind the sand itself, Samus too: kept sharp.
    if (picture(TEXTURE, in_tile).a < 0.5) {
        behind = texture(look_beneath, uv).rgb;
    }
    light = clamp(light, vec3(0.0), vec3(4.0));

    // Solid, every pixel a grain: half its columns fall at six tenths of its pull and half at a third, straight down.
    float frame = round(game_time * 60.0);
    float pace = fall.x;
    vec3 colour = hash(vec2(still.x, 91.0)) < 0.5 ? grains(still, pace * 0.6, 1.0) : grains(still, pace * 0.35, 2.0);
    bool gap = false;
    vec3 body = mix(shade_dark, shade_middle, 0.4) * 0.55;
    // In a dark room its lighter grains stand out more, so it is still seen to fall.
    colour = body + (colour - body) * mix(6.0, 1.0, clamp(bright(light), 0.0, 1.0));
    // It is round: a little lighter down its middle and a little darker toward its sides.
    float across = (fall.y * 16.0 + in_tile.x + 0.5) / ((fall.y + fall.z + 1.0) * 16.0) * 2.0 - 1.0;
    float round_ = 1.12 - 0.32 * across * across;
    colour *= round_;
    body *= round_;

    // Where it lands it churns: a band a few pixels tall, a little lighter, its top rising and falling slowly.
    if (sides.y > 0.5) {
        float churn = 2.0 + floor(soft(vec2(at.x / 4.0, frame / 40.0)) * 4.0);
        float up = 15.0 - in_tile.y;
        if (up < churn - 1.0) {
            colour = body * 1.2;
        } else if (up < churn) {
            colour = body * 1.32;
        }
    }

    // Where it pours over an edge, a lip a little lighter than the rest.
    if (sides.x > 0.5 && in_tile.y < 1.0 + floor(hash(vec2(at.x, 3.0)) * 2.0)) {
        colour = body * 1.15;
        gap = false;
    }

    // Its sides waver as it falls, each its own way, a pixel or two: a little darker where it turns away, and past them what is
    // behind it.
    bool left = sides.z > 0.5 && in_tile.x < 8.0;
    float from_side = left ? in_tile.x : sides.w > 0.5 && in_tile.x >= 8.0 ? 15.0 - in_tile.x : 16.0;
    float waver = floor(soft(vec2(left ? 0.5 : 9.5, (still.y - floor(frame * pace * 0.6)) / 10.0)) * 3.0);
    if (from_side < waver) {
        gap = true;
    } else if (from_side < waver + 1.0) {
        colour = body * 0.85;
        gap = false;
    }
    // Where Samus or an enemy is in it, it breaks over their head: a band a little lighter, its top rising and falling, a pixel
    // narrower at each end. Below them the fall is thinner, what is behind it half showing, in a wedge that closes from its sides
    // as it falls on.
    float shadow = 0.0;
    for (int b = 0; b < int(body_count); b++) {
        vec4 box = body_at(b);
        if (at.x < box.x || at.x >= box.z) {
            continue;
        }
        float over_head = box.y - at.y;
        float inset = at.x < box.x + 1.0 || at.x >= box.z - 1.0 ? 1.0 : 0.0;
        if (!gap && over_head > 0.0 && over_head <= 1.0 + floor(soft(vec2(at.x / 3.0, frame / 12.0 + float(b) * 7.0)) * 3.0) - inset) {
            colour = body * 1.45;
        }
        float under = at.y - box.w;
        float closes = min(at.x - box.x, box.z - 1.0 - at.x);
        if (under >= 0.0 && under < 20.0 && closes >= 1.0 + under / 2.5 + soft(vec2(at.x / 2.0, (still.y - frame * pace * 0.6) / 4.0)) * 2.0) {
            shadow = max(shadow, 1.0 - under / 20.0);
        }
    }
    colour = gap ? behind : colour * light;
    colour = mix(colour, behind, shadow * 0.5);
    // What is in it shows through it evenly, half veiled, as through still sand: the pen fall_veil drew every pixel of it over the
    // cartridge's dither first, so here it is what the picture beneath shows, where that is neither the fall's own picture, lit as
    // it is about here, nor what lies behind the fall beside it.
    for (int b = 0; b < int(body_count); b++) {
        vec4 box = body_at(b);
        if (gap || at.x < box.x || at.x >= box.z || at.y < box.y || at.y >= box.w) {
            continue;
        }
        vec3 on = texture(look_beneath, uv).rgb;
        vec4 own = picture(TEXTURE, in_tile);
        vec3 expected = own.a > 0.5 ? own.rgb * light : beside(on, uv, one, at, box);
        if (distance(on, expected) > 0.05 + 0.15 * bright(expected)) {
            colour = mix(on, colour, 0.5);
        }
        break;
    }
    COLOR = vec4(colour, 1.0);
}
