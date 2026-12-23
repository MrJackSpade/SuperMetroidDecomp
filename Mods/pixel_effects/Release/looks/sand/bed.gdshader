// Sand lying still or sinking, as benwolfram's pull request #5256 draws it (its RealSand's bed): solid, one shade of the sand's own
// colour, a few hundredths lighter or darker in broad soft patches, with faint streaks and one grain in ten a little lighter,
// darker as it deepens and against the rock it lies between, and a lighter top that thickens and thins slowly. Sinking sand
// carries its patches, streaks and grains down: its middle a little slower than what sinks in it, nearly still against the rock,
// and dragged along with what is in it close about them; its streaks sway a little, its grains tumble, each column at its own
// pace and each grain stepping aside and back and catching the light, and fainter grains deeper in sink at half its pace. Its top
// holds its shape as packed sand does, heaped up about what stands in it (the pass lift); Samus wades in it to her ankles. It is
// lit as the cartridge's sand it covers was lit: what the display shows over the sand's own pixels (the pass source), about each
// pixel. Where the cartridge checks its sand, every other pixel in front of what is in it and every other behind, what is in it
// shows through every pixel alike, half veiled: drawn by the pen bed_veil, which reads the room without its tiles in front.
// Three pens draw it, as the pull request's three drawings: bed_behind, over the room's tiles and behind its things; bed_veil,
// what is in checked sand, and bed_front, the sand in front of the room's things, both over the room's tiles in front.
shader_type canvas_item;
// It is lit as what lies beneath it was lit, which it reads: neither the room's lights nor its dark fall on it again.
render_mode unshaded;

#include "look:time"
#include "look:beneath"

// The sand as the pass bed laid it, the room's pixels as the tiles and the picture behind it show them, and its top as the pass
// lift raises it, each a cell for each of the room's pixels or columns from its top left.
uniform sampler2D pass_bed : filter_nearest, repeat_disable;
uniform sampler2D pass_source : filter_nearest, repeat_disable;
uniform sampler2D pass_lift : filter_nearest, repeat_disable;
// The still sand's own dark and middle shades (the pass tones).
uniform sampler2D pass_tones : filter_nearest, repeat_disable;
// The room's size, given to every look's shader.
uniform vec2 room_size;
// Samus, in the room's pixels: left, top, right, bottom; far off when she is not in the room. How lit the sand is is read about
// her, not from her.
uniform vec4 samus = vec4(-100.0);
// 1 for the sand in front of the room's things.
uniform float front = 0.0;
// 1 for what is deep in it seen through it, read from the room before its tiles in front.
uniform float veil = 0.0;
// Samus and the enemies about the sand, in the room's pixels (left, top, right, bottom): sinking sand drags along with them where
// it touches them; so many as body_count says.
uniform vec4 body0;
uniform vec4 body1;
uniform vec4 body2;
uniform vec4 body3;
uniform vec4 body4;
uniform vec4 body5;
uniform vec4 body6;
uniform vec4 body7;
uniform float body_count = 0.0;

varying vec2 world;

void vertex() {
    world = VERTEX;
}

float hash(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

float soft(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

vec4 body_at(int b) {
    return b == 0 ? body0 : b == 1 ? body1 : b == 2 ? body2 : b == 3 ? body3 : b == 4 ? body4 : b == 5 ? body5 : b == 6 ? body6 : body7;
}

// A pixel of the bed, as the pull request's picture of it holds it: whether it is sand behind the room's things (red) or in front
// of them (green), how fast it sinks (blue) and how far below the sand's top it lies (alpha, out of 255); past the room's edge,
// the one at its edge, as the sand goes on.
vec4 cell(ivec2 p) {
    vec4 laid = texelFetch(pass_bed, clamp(p, ivec2(0), ivec2(room_size) - 1), 0);
    bool sand = laid.r > 0.25;
    bool before = sand && laid.r < 0.75;
    return vec4(sand && !before ? 1.0 : 0.0, before ? 1.0 : 0.0, laid.g, laid.b);
}

vec4 shown(ivec2 p) {
    return texelFetch(pass_source, clamp(p, ivec2(0), ivec2(room_size) - 1), 0);
}

float lifted(int x) {
    return texelFetch(pass_lift, ivec2(clamp(x, 0, int(room_size.x) - 1), 0), 0).r;
}

void fragment() {
    vec3 shades0 = texelFetch(pass_tones, ivec2(0, 0), 0).rgb;
    vec3 shades1 = texelFetch(pass_tones, ivec2(1, 0), 0).rgb;
    bool is_front = front > 0.5;
    bool is_veil = veil > 0.5;
    vec2 at = floor(world);
    float pixel = max(abs(dFdy(world.y)), 0.0001);
    vec2 one = SCREEN_PIXEL_SIZE / pixel;
    vec2 uv = SCREEN_UV + (at + 0.5 - world) * one;
    float raised = lifted(int(at.x));
    vec4 here = cell(ivec2(at));
    // Where its top is heaped up, the pixels over it show the sand heaped there, as its top below would: always in front of what
    // stands in it, so it covers her feet whichever of the sand's pixels lie behind her.
    vec2 from = at;
    bool heaped = false;
    bool wades = false;
    // Where the cartridge checks its sand, every other pixel in front of what is in it and every other behind, what is in it shows
    // through every pixel alike, half veiled, not through every other one. Not in its top few pixels: Samus wades in those, and
    // they cover her feet.
    vec4 left_of = cell(ivec2(at) + ivec2(-1, 0));
    vec4 right_of = cell(ivec2(at) + ivec2(1, 0));
    bool left_behind = left_of.r > 0.5 && left_of.g < 0.5;
    bool right_behind = right_of.r > 0.5 && right_of.g < 0.5;
    bool chequer = here.a * 255.0 >= 6.5 && (here.g > 0.5 ? left_behind || right_behind : here.r > 0.5 && (left_of.g > 0.5 || right_of.g > 0.5));
    bool checked = is_front && chequer;
    // Where it is checked, what is deep in it is seen through it by the veil, sharp, not here; the sand behind fills every pixel
    // there, so the veil sees sand wherever nothing is in it.
    if (is_front && checked != is_veil) {
        discard;
    }
    if (here.r < 0.5 && here.g < 0.5) {
        if (!is_front) {
            discard;
        }
        // The tops of its columns are a pixel or two apart, so a pixel is heaped where the heap of its own column or of one beside
        // it reaches: its top is smooth, not notched.
        for (int dx = -1; dx <= 1; dx++) {
            float reach = floor(lifted(int(at.x) + dx) + 0.5);
            for (int k = 1; k <= 6; k++) {
                vec4 below = cell(ivec2(at + vec2(float(dx), float(k))));
                if (below.r > 0.5 || below.g > 0.5) {
                    heaped = heaped || float(k) <= reach;
                    if (dx == 0 || from == at) {
                        here = below;
                        from = at + vec2(0.0, float(k));
                        raised = max(raised, reach);
                    }
                    break;
                }
            }
        }
        if (!heaped) {
            discard;
        }
    } else if ((is_front ? here.g : here.r) < 0.5) {
        // Samus wades in it: what lies behind her of its top few pixels is drawn in front of her too, so she is in it to her
        // ankles, not stood on it. Deeper, sinking in it, she shows as she does in the cartridge.
        wades = is_front && here.r > 0.5 && here.a * 255.0 < 6.5 && at.x >= samus.x && at.x < samus.z && at.y < samus.w;
        if (!wades && !checked && !chequer) {
            discard;
        }
    }
    float laid = floor(here.a * 255.0 + 0.5);
    // How far below its top, as it is pushed about now: its first few pixels only, deep sand lies as it was.
    float depth = heaped ? floor(raised + 0.5) - (from.y - at.y) : laid < 8.0 ? at.y - (from.y - laid - floor(raised + 0.5)) : laid;
    float frame = round(game_time * 60.0);
    // Heaped sand, and sand drawn over Samus's feet, is lit as the sand a few pixels into the sand below it, not as its top, which
    // what lands on it lightens.
    vec2 centre = heaped || wades ? from + vec2(0.0, 3.0) : from;
    vec2 lit = uv + (centre - at) * one;

    // How lit it is here: the picture beneath over its own pixels, summed over those about this one, every other pixel across,
    // every second pair of rows a pixel along, so both shades of a checked pattern count, each alike. Where it is checked, from its
    // pixels in front and behind alike: a light that reaches only those behind, as her visor's does, lights it evenly, not every
    // other pixel. Where Samus stands over them, from just beside her instead: she is drawn on the picture it reads.
    vec3 seen = vec3(0.0);
    vec3 drawn = vec3(0.0);
    vec3 seen_odd = vec3(0.0);
    vec3 drawn_odd = vec3(0.0);
    float even = 0.0;
    float odd = 0.0;
    vec3 seen_behind = vec3(0.0);
    vec3 drawn_behind = vec3(0.0);
    for (int i = -2; i <= 2; i++) {
        for (int j = -3; j <= 3; j++) {
            vec2 o = vec2(float(i) * 2.0 + float(abs(j) % 4 / 2), float(j));
            vec2 q = centre + o;
            if (q.x >= samus.x - 1.0 && q.x < samus.z + 1.0 && q.y >= samus.y - 1.0 && q.y < samus.w + 1.0) {
                o.x += (q.x - samus.x < samus.z - q.x ? samus.x - 2.0 - q.x : samus.z + 1.0 - q.x) + float(i) * 2.0;
            }
            vec4 there = cell(ivec2(centre + o));
            if (checked && !heaped && !wades ? there.r > 0.5 || there.g > 0.5 : (is_front && (here.g > 0.5 || heaped || wades) ? there.g : there.r) > 0.5) {
                ivec2 p = ivec2(centre + o);
                if ((p.x + p.y) % 2 == 1) {
                    seen_odd += texture(look_beneath, lit + o * one).rgb;
                    drawn_odd += shown(p).rgb;
                    odd += 1.0;
                } else {
                    seen += texture(look_beneath, lit + o * one).rgb;
                    drawn += shown(p).rgb;
                    even += 1.0;
                }
            } else if ((heaped || wades) && there.r > 0.5) {
                // The sand behind is drawn already, shaded as this is: it only lights what has no sand in front about it, a little
                // less for the shading it holds.
                seen_behind += texture(look_beneath, lit + o * one).rgb / 1.1;
                drawn_behind += shown(ivec2(centre + o)).rgb;
            }
        }
    }
    if (even > 0.0 && odd > 0.0) {
        seen = seen / even + seen_odd / odd;
        drawn = drawn / even + drawn_odd / odd;
    } else {
        seen += seen_odd;
        drawn += drawn_odd;
    }
    if (dot(drawn, vec3(1.0)) < 0.01) {
        seen = seen_behind;
        drawn = drawn_behind;
    }
    // Each colour of the light stays near how lit it is overall: the sand has next to no green in it, so a little green on the
    // picture about its top would otherwise light it green.
    float overall = clamp(dot(seen, vec3(0.333)) / max(dot(drawn, vec3(0.333)), 0.03), 0.0, 4.0);
    vec3 light = clamp(seen / max(drawn, vec3(0.03)), vec3(overall * 0.75), vec3(overall * 1.3));

    // Solid, one shade of the sand's own colour, a few hundredths lighter or darker in broad soft patches; one grain in ten a
    // little lighter, each a pixel wide and two tall. Sand that sinks takes its patches and grains down, and shows more of them, a
    // little brighter, so the sinking reads. It darkens as it deepens.
    bool sinking = here.b > 0.002;
    // How far it lies from the rock it lies between, across, below and diagonally below, so it rounds the rock's corners.
    // The pass bed found it as the sand was laid (rock_apart in bed_laid.gdshader): straight as it is, diagonally over 16, none as 255.
    float apart = round(texelFetch(pass_bed, clamp(ivec2(at), ivec2(0), ivec2(room_size) - 1), 0).a * 255.0);
    float from_rock = apart < 0.5 || apart > 254.5 ? 12.0 : apart > 16.5 ? (apart - 16.0) * 1.414 : apart;
    // Sinking sand flows down as sand does between rock: its middle a little slower than it pulls what is in it, which is heavier
    // and sinks through it, slowing to nearly still against the rock, and dragged along as fast as what is in it within a few
    // pixels of it.
    float flow = mix(0.1, 0.85, smoothstep(1.0, 8.0, from_rock));
    for (int b = 0; b < int(body_count); b++) {
        vec4 box = body_at(b);
        vec2 off = max(max(box.xy - at, at - (box.zw - 1.0)), vec2(0.0));
        flow = mix(flow, 1.0, 1.0 - smoothstep(0.0, 4.0, max(off.x, off.y)));
    }
    float sinks = sinking ? floor(frame * here.b * 2.0 * flow) : 0.0;
    float down = at.y - sinks;
    // Its streaks and patches sway a little from side to side as it goes down, as sand stirs where it flows.
    float sway = sinking ? (soft(vec2(down / 14.0, at.x / 23.0 + frame / 140.0)) - 0.5) * 5.0 : 0.0;
    vec3 body = mix(shades0, shades1, 0.5) * (1.0 + (soft(vec2((at.x + sway) / 20.0, down / 12.0)) - 0.5) * 0.07);
    // Faint streaks down it, a few pixels wide, that go down with it.
    body *= 1.0 + (soft(vec2((at.x + sway) / 2.5, down / 20.0)) - 0.5) * (sinking ? 0.1 : 0.05);
    float grains = sinking ? 0.12 : 0.08;
    vec3 grain = body * (sinking ? 1.09 : 1.05);
    vec3 colour = body;
    if (sinking) {
        // Fainter grains deeper in, seen through it, going down at half its pace.
        if (hash(vec2(at.x, at.y - floor(frame * here.b * flow)) + 31.0) < 0.06) {
            colour = body * 1.045;
        }
        // Its grains tumble as they go: each column a little faster or slower than the sand about it, each grain stepping a pixel
        // aside and back as it falls, and catching the light as it turns. A grain is found from the three columns it may have come
        // from, so each is drawn once, in one place.
        for (int c = -1; c <= 1; c++) {
            float came = at.x + float(c);
            float g = at.y - floor(frame * here.b * 2.0 * flow * (0.9 + 0.2 * hash(vec2(came, 5.0))));
            vec2 own = vec2(came, floor(g / 2.0));
            if (hash(own + 7.0) >= grains) {
                continue;
            }
            float top = at.y - mod(g, 2.0);
            if (floor(soft(vec2(top / 9.0, came * 0.61 + hash(own) * 3.0)) * 3.0) - 1.0 != -float(c)) {
                continue;
            }
            colour = grain * (0.94 + 0.12 * hash(own + mod(floor(frame / 7.0 + hash(own) * 7.0), 256.0)));
        }
    } else if (hash(vec2(at.x, floor(down / 2.0)) + 7.0) < grains) {
        colour = grain;
    }
    colour *= mix(1.06, 0.92, clamp(depth / 48.0, 0.0, 1.0));
    // It is round where it lies between rock: lighter away from the rock, darker against it, as falling sand is toward its sides.
    // Not toward its top, which meets the open.
    colour *= mix(0.8, 1.04, smoothstep(0.0, 12.0, from_rock));

    // Its top, a pixel or two a little lighter, thickening and thinning slowly; where it is heaped, its first pixel only, so the
    // heap is the sand's own colour.
    if (depth < 1.0 + (raised > 0.5 ? 0.0 : floor(soft(vec2(at.x / 6.0, frame / 50.0)) * 2.0))) {
        colour = body * 1.18;
    }

    vec3 result = colour * light;
    if (is_veil) {
        // What is in it, from the room before its tiles in front: sharp, every pixel its own.
        result = mix(texture(look_beneath, uv).rgb, result, 0.5);
    }
    COLOR = vec4(result, 1.0);
}
