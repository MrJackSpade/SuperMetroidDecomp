// Silt, as benwolfram's pull request #5256 draws it (its RealSand's silt): where falling sand lands it clouds the water or air a
// couple of tiles up, billowing slowly upward, and a puff of it rises where Samus lands in sand or wades through it: what lies
// beneath it softened and lit as it is, in the sand's colour, thinner about Samus. Each drawing of it is a rectangle about a
// stretch where sand lands or about a puff.
shader_type canvas_item;
// It is lit as what lies beneath it was lit, which it reads: neither the room's lights nor its dark fall on it again.
render_mode unshaded;

#include "look:time"
#include "look:beneath"

// Each stretch where falling sand lands: its left and right, the top of what it lands on, and how hard it falls; so many of them.
uniform vec4 span0;
uniform vec4 span1;
uniform vec4 span2;
uniform vec4 span3;
uniform vec4 span4;
uniform vec4 span5;
uniform vec4 span6;
uniform vec4 span7;
uniform vec4 span8;
uniform vec4 span9;
uniform vec4 span10;
uniform vec4 span11;
uniform vec4 span12;
uniform vec4 span13;
uniform vec4 span14;
uniform vec4 span15;
uniform float span_count = 0.0;
// Each puff of silt something going into the sand threw up: where, how long ago in seconds, and how big; so many of them.
uniform vec4 puff0;
uniform vec4 puff1;
uniform vec4 puff2;
uniform vec4 puff3;
uniform vec4 puff4;
uniform vec4 puff5;
uniform vec4 puff6;
uniform vec4 puff7;
uniform float puff_count = 0.0;
// The sand's own colour.
uniform vec3 tint;
// Samus, in the room's pixels: left, top, right, bottom. The silt thins about her, so she stays clear in it.
uniform vec4 samus = vec4(-100.0);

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

vec4 span_at(int i) {
    return i == 0 ? span0 : i == 1 ? span1 : i == 2 ? span2 : i == 3 ? span3 : i == 4 ? span4 : i == 5 ? span5 : i == 6 ? span6 : i == 7 ? span7
        : i == 8 ? span8 : i == 9 ? span9 : i == 10 ? span10 : i == 11 ? span11 : i == 12 ? span12 : i == 13 ? span13 : i == 14 ? span14 : span15;
}

vec4 puff_at(int i) {
    return i == 0 ? puff0 : i == 1 ? puff1 : i == 2 ? puff2 : i == 3 ? puff3 : i == 4 ? puff4 : i == 5 ? puff5 : i == 6 ? puff6 : puff7;
}

void fragment() {
    vec2 at = floor(world);
    float now = round(game_time * 60.0) / 60.0;
    // Thickest where the sand lands, thinning away a little to either side and over a couple of tiles up.
    float thick = 0.0;
    for (int i = 0; i < int(span_count); i++) {
        vec4 s = span_at(i);
        float across = max(s.x - at.x, at.x - s.y);
        float up = s.z - at.y;
        float high = up < 0.0 ? 1.0 - smoothstep(0.0, 3.0, -up) : exp(-up / 14.0);
        thick = max(thick, (1.0 - smoothstep(-6.0, 14.0, across)) * high * clamp(s.w * 1.5, 0.5, 1.0));
    }
    // A puff swells and rises a little as it thins away over a second and a half.
    for (int i = 0; i < int(puff_count); i++) {
        vec4 p = puff_at(i);
        float age = p.z;
        float reach = (4.0 + age * 12.0) * mix(0.6, 1.0, p.w);
        vec2 off = (at - vec2(p.x, p.y - 2.0 - age * 6.0)) / vec2(1.0, 0.7);
        float fades = 1.0 - smoothstep(0.0, 1.5, age);
        thick = max(thick, (1.0 - smoothstep(0.3, 1.0, length(off) / reach)) * fades * mix(0.7, 1.4, p.w));
    }
    if (thick < 0.01) {
        discard;
    }

    // Billows of silt rising slowly and swaying, two sizes of soft noise drifting past each other.
    float billows = soft(vec2(at.x / 16.0 + sin(now * 0.2) * 0.4, (at.y + now * 5.0) / 12.0)) * 0.6
        + soft(vec2(at.x / 7.0 - now * 0.15, (at.y + now * 8.0) / 6.0)) * 0.4;
    float clouded = min(thick * smoothstep(0.2, 0.75, billows) * 0.55, 0.6);
    vec2 beside = max(samus.xy - 2.0 - at, at - samus.zw - 2.0);
    clouded *= mix(0.3, 1.0, smoothstep(0.0, 4.0, max(beside.x, beside.y)));

    // Silt is what is behind it, softened and lit as it is: the light about it, in the sand's own colour.
    float pixel = max(abs(dFdy(world.y)), 0.0001);
    vec2 one = SCREEN_PIXEL_SIZE / pixel;
    vec2 uv = SCREEN_UV + (at + 0.5 - world) * one;
    vec3 here = texture(look_beneath, uv).rgb;
    vec3 about = vec3(0.0);
    for (int i = -1; i <= 1; i++) {
        for (int j = -1; j <= 1; j++) {
            about += texture(look_beneath, uv + vec2(float(i), float(j)) * 3.0 * one).rgb;
        }
    }
    vec3 weights = vec3(0.299, 0.587, 0.114);
    float light = dot(about / 9.0, weights);
    vec3 silt = light * tint / max(dot(tint, weights), 0.01) * 1.8;
    COLOR = vec4(mix(here, silt, clouded), 1.0);
}
