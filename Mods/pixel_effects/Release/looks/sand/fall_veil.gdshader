// What is in falling sand, Samus or an enemy, drawn whole over the cartridge's dithered fall, as benwolfram's pull request #5256
// draws it (its fall veil): read from the room before its tiles in front (the pen reads the picture beneath just behind them), every
// pixel of them where it differs from what lies behind the fall beside them, so that the fall drawn over it (falls.gdshader) shows
// every pixel of them half veiled, not only those the cartridge's dither leaves open. Each drawing is one tile of falling sand a
// body is in.
shader_type canvas_item;
render_mode unshaded;

#include "look:beneath"

// Samus and the enemies whose heads are in falling sand, as the pen falls is given them.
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

float bright(vec3 c) {
    return dot(c, vec3(0.299, 0.587, 0.114));
}

vec4 body_at(int b) {
    return b == 0 ? body0 : b == 1 ? body1 : b == 2 ? body2 : b == 3 ? body3 : b == 4 ? body4 : b == 5 ? body5 : b == 6 ? body6 : body7;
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

void fragment() {
    vec2 at = floor(world);
    float pixel = max(abs(dFdy(world.y)), 0.0001);
    vec2 one = SCREEN_PIXEL_SIZE / pixel;
    vec2 uv = SCREEN_UV + (at + 0.5 - world) * one;
    bool them = false;
    vec3 on = texture(look_beneath, uv).rgb;
    for (int b = 0; b < int(body_count); b++) {
        vec4 box = body_at(b);
        // Every pixel of them, where it differs from what is behind the fall beside them.
        if (at.x >= box.x && at.x < box.z && at.y >= box.y && at.y < box.w) {
            vec3 behind = beside(on, uv, one, at, box);
            them = them || distance(on, behind) > 0.05 + 0.15 * bright(behind);
        }
    }
    if (!them) {
        discard;
    }
    COLOR = vec4(on, 1.0);
}
