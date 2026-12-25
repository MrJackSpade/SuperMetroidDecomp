// Falling sand, as benwolfram's pull request #5256 draws it (its RealSand's near look): the cartridge's falling sand, a still
// dither, set falling straight down, slower than it pulls Samus. It is solid, one shade of the sand's own colour, with one grain
// in ten, a pixel wide and two tall, a little lighter (more so in a dark room), half its columns falling faster than the rest. It
// is round: a little lighter down its middle than at its sides, and it churns where it lands. It breaks over Samus's head and over
// an enemy's, bends out about them as it passes and falls thinner below them; the enemies are drawn again over it, in their
// own colours (in_falls.gdshader), and she is drawn in it here, in hers, told by the colour laid behind her (behind_her.gdshader). A lip a little lighter shows where it pours over an edge, and its sides waver as it falls. Water it lies in
// bends it no more than it falls. It is lit as the tiles it is drawn over were lit: the picture beneath over the cartridge's
// picture, about each pixel. Each drawing of it is one of its tiles, the picture the tile shows now (pen:picture_part), carrying
// how it falls there and what lies about it.
shader_type canvas_item;
// It is lit as what lies beneath it was lit, which it reads: neither the room's lights nor its dark fall on it again.
render_mode unshaded;

#include "look:time"
#include "look:beneath"

// Where Samus is drawn again over the fall: about her body, as far as her pictures reach; nowhere where she is in none.
uniform vec4 her = vec4(0.0);
// Whether the first of the bodies is hers, and the colour laid behind her where she is drawn again (behind_her.gdshader).
uniform float hers_first = 0.0;
uniform vec3 behind_her;
// How much of the light the world's darkness leaves, given to every look's shader.
uniform float light_left = 1.0;
// 1 with REDUCED MOTION or SOFT FLASHES: no grains pass in front of her.
uniform float grains_still = 0.0;

// How it falls on its tile: how many pixels an update it pulls, and how many tiles of falling sand lie beside it, to its left, to
// its right and below it, up to eight.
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
// 1 with REDUCED MOTION: the band over their heads holds still.
uniform float steady = 0.0;
// Whether water the sand lies in bends what lies in it as it moves, where its surface lies, and whether that lies within the
// room: the sand is drawn bent the other way, so that it falls straight down.
uniform float warble = 0.0;
uniform float surface = 0.0;
uniform float surfaced = 1.0;

// How far about what is in it the pen fall_veil draws the picture beneath without the room's tiles in front (fall_veil.gdshader).
const float VEILED_SIDE = 8.0;
const float VEILED_BELOW = 21.0;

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

// Whether a pixel lies where Samus is drawn again.
bool about_her(vec2 at) {
    return at.x >= her.x && at.x < her.z && at.y >= her.y && at.y < her.w;
}

// Whether what lies beneath at a place on the display is the colour laid behind her.
bool is_laid(vec2 uv) {
    return distance(texture(look_beneath, uv).rgb, behind_her) < 0.02;
}

// Whether a pixel where Samus is drawn again is her, and not the colour laid behind her. Where the sand's own pixel is left there
// (fall_veil.gdshader) she is told by the pixels over it, under it and beside it.
bool is_her(sampler2D tile, vec2 at, vec2 in_tile, vec2 uv, vec2 one) {
    if (is_laid(uv)) {
        return false;
    }
    vec2 left_at = mod(at, 4.0);
    if (left_at.y > 0.5 || left_at.x > 1.5 || picture(tile, in_tile).a < 0.5) {
        return true;
    }
    float side = left_at.x < 0.5 ? -one.x : one.x;
    int laid = int(is_laid(uv + vec2(0.0, one.y))) + int(is_laid(uv - vec2(0.0, one.y))) + int(is_laid(uv + vec2(side, 0.0)));
    return laid < 2;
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

vec4 body_at(int b) {
    return b == 0 ? body0 : b == 1 ? body1 : b == 2 ? body2 : b == 3 ? body3 : b == 4 ? body4 : b == 5 ? body5 : b == 6 ? body6 : body7;
}

// Whether the tile so many pixels across from this one's left edge is falling sand too, as far as the fall is counted.
bool falls_beside(float across) {
    float tile = floor(across / 16.0);
    return tile >= -fall.y && tile <= fall.z;
}

// The part of the room drawn without its tiles in front about a body in the fall: about hers, only what lies below her
// (fall_veil.gdshader).
vec4 veiled_about(int b) {
    vec4 about = body_at(b) + vec4(-VEILED_SIDE, -VEILED_SIDE, VEILED_SIDE, VEILED_BELOW);
    about.y = b == 0 && hers_first > 0.5 ? her.w : about.y;
    return about;
}

// Whether a pixel lies on a body in the fall or so near about it that the picture beneath may not hold the sand there.
bool veiled(vec2 at, vec4 about) {
    return about.z > about.x && at.x >= about.x - 1.0 && at.x < about.z + 1.0 && at.y >= about.y - 1.0 && at.y < about.w + 1.0;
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
    // The same of those that lie about no one and on the display, which are taken instead where there are any.
    vec3 seen_clear = vec3(0.0);
    vec3 drawn_clear = vec3(0.0);
    vec3 behind = vec3(0.0);
    float gaps = 0.0;
    for (int i = -2; i <= 2; i++) {
        for (int j = -2; j <= 2; j++) {
            // Every other column, nine across, and every third row, thirteen down; where Samus or an enemy is over them, or the
            // picture without the tiles in front drawn about her (fall_veil), from just past that instead: the sand's own picture
            // is not beneath there.
            vec2 o = vec2(float(i) * 2.0, float(j) * 3.0);
            bool moved = false;
            for (int b = 0; b < int(body_count); b++) {
                vec4 box = veiled_about(b);
                vec2 q = at + o;
                if (veiled(q, box)) {
                    moved = true;
                    // To the nearer side if that is still falling sand and on the display, else the other, else below, else above:
                    // past a narrow fall's sides lies rock, not sand, and so it does below where it lands.
                    float to_left = box.x - 2.0 - at.x - float(i + 2) * 2.0;
                    float to_right = box.z + 1.0 - at.x + float(i + 2) * 2.0;
                    bool left_falls = falls_beside(in_tile.x + to_left) && uv.x + to_left * one.x > 0.0;
                    bool right_falls = falls_beside(in_tile.x + to_right) && uv.x + to_right * one.x < 1.0;
                    if (left_falls && (q.x - box.x < box.z - q.x || !right_falls)) {
                        o.x = to_left;
                    } else if (right_falls) {
                        o.x = to_right;
                    } else {
                        float to_below = box.w + 1.0 - at.y + float(j + 2) * 3.0;
                        bool below_falls = floor((in_tile.y + to_below) / 16.0) <= fall.w && uv.y + to_below * one.y < 1.0;
                        o.y = below_falls ? to_below : box.y - 2.0 - at.y - float(j + 2) * 3.0;
                    }
                }
            }
            // Moved from about one, it may lie about another beside them, or past the display's edge, where nothing is beneath.
            vec2 beneath_at = uv + o * one;
            bool clear = all(greaterThan(beneath_at, vec2(0.0))) && all(lessThan(beneath_at, vec2(1.0)));
            for (int b = 0; moved && b < int(body_count); b++) {
                clear = clear && !veiled(at + o, veiled_about(b));
            }
            // About Samus the sand's own pixels are left only two in every four of every fourth row, where she does not hide them: one
            // of those is taken, with the colour behind her over it and under it.
            if (about_her(at + o)) {
                vec2 q = floor((at + o) / 4.0) * 4.0;
                q.x += picture(TEXTURE, in_tile + q - at).a > 0.5 ? 0.0 : 1.0;
                o = q - at;
                beneath_at = uv + o * one;
                clear = clear && about_her(q) && is_laid(beneath_at + vec2(0.0, one.y)) && is_laid(beneath_at - vec2(0.0, one.y));
            }
            vec4 p = picture(TEXTURE, in_tile + o);
            vec3 s = texture(look_beneath, beneath_at).rgb;
            if (p.a > 0.5) {
                seen += s;
                drawn += p.rgb;
                if (clear) {
                    seen_clear += s;
                    drawn_clear += p.rgb;
                }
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
    if (bright(drawn_clear) >= 0.1) {
        seen = seen_clear;
        drawn = drawn_clear;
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
    // Its grains bend out about Samus and the enemies in it as they pass: up to six pixels, from ten above them, closing again over
    // fourteen below, and nearer their middle no more than half way to it, so that none cross it. Where they crowd at their sides,
    // a little lighter.
    vec2 flow = still;
    float bent = 0.0;
    for (int b = 0; b < int(body_count); b++) {
        vec4 box = body_at(b);
        float half_ = (box.z - box.x) * 0.5;
        float off = at.x + 0.5 - (box.x + half_);
        float reach = half_ + 7.0;
        float down = clamp((at.y - (box.y - 10.0)) / 10.0, 0.0, 1.0) * clamp(1.0 - (at.y - box.w) / 14.0, 0.0, 1.0);
        if (abs(off) < reach && down > 0.0) {
            float push = min(floor((reach - abs(off)) / reach * 6.0 * down + 0.5), floor(abs(off) * 0.5));
            flow.x -= sign(off) * push;
            bent = max(bent, push / 6.0 * step(half_ - 1.0, abs(off)));
        }
    }
    vec3 colour = hash(vec2(flow.x, 91.0)) < 0.5 ? grains(flow, pace * 0.6, 1.0) : grains(flow, pace * 0.35, 2.0);
    bool gap = false;
    vec3 body = mix(shade_dark, shade_middle, 0.4) * 0.55;
    // In a dark room its lighter grains stand out more, so it is still seen to fall.
    colour = body + (colour - body) * mix(6.0, 1.0, clamp(bright(light), 0.0, 1.0));
    colour *= 1.0 + bent * 0.25;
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
        if (!gap && over_head > 0.0 && over_head <= 1.0 + floor(soft(vec2(at.x / 3.0, (steady > 0.5 ? 0.0 : frame / 12.0) + float(b) * 7.0)) * 3.0) - inset) {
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
    // Samus, and what lies in front of her as her shots do: whatever hides the colour laid behind her. She is seen in her own
    // colours, warmed a little by the sand, as lit as the darkness and the light here had not dimmed her, with a grain passing in
    // front of her now and then.
    if (about_her(at)) {
        vec3 on = texture(look_beneath, uv).rgb;
        if (!is_her(TEXTURE, at, in_tile, uv, one)) {
            // At the fall's sides the colour behind her is not what lies behind the fall: the fall goes on there.
            colour = gap ? body * light : colour;
        } else if (grains_still > 0.5 || hash(vec2(at.x, floor((at.y - frame) / 3.0))) >= 0.1) {
            vec3 own = on / clamp(light_left, 0.3, 1.0);
            own /= max(1.0, max(own.r, max(own.g, own.b)));
            colour = own * vec3(1.0, 0.965, 0.902);
        }
    }
    COLOR = vec4(colour, 1.0);
}
