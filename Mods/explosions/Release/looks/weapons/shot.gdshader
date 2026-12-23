// The glow about a beam shot, as benwolfram's pull request #5267 lays it (its WeaponPixels): the shot's picture laid a pixel off each
// way at half its colour and at a quarter, and two pixels off each way at half, each added on and each drawn on half the room's
// pixels, a checker, the strong ones on one half and the faint on the other, which half swapping each update. What is drawn with
// it is the shot's picture where it lies, which the shader draws two pixels past on every side; its tint is the shot's colour.
shader_type canvas_item;
render_mode blend_add, unshaded;

// Which half of the room's pixels the strong lights are drawn on, and the faint: those whose places across and down add up to an
// odd number, for one, or an even one, for nought.
uniform float strong_odd = 1.0;
uniform float faint_odd = 0.0;

varying vec4 tint;
varying vec2 texel;
varying vec2 at;

const float PAST = 2.0;
const vec2 WAYS[4] = {vec2(-1.0, 0.0), vec2(1.0, 0.0), vec2(0.0, -1.0), vec2(0.0, 1.0)};

void vertex() {
    tint = COLOR;
    vec2 past = (UV * 2.0 - 1.0) * PAST;
    texel = UV / TEXTURE_PIXEL_SIZE + past;
    VERTEX += past;
    at = VERTEX;
}

void fragment() {
    vec2 size = vec2(textureSize(TEXTURE, 0));
    float near = 0.0;
    float far = 0.0;
    for (int way = 0; way < 4; way++) {
        vec2 one = floor(texel) - WAYS[way];
        vec2 two = one - WAYS[way];
        if (all(greaterThanEqual(one, vec2(0.0))) && all(lessThan(one, size)) && texelFetch(TEXTURE, ivec2(one), 0).a >= 0.5) {
            near += 1.0;
        }
        if (all(greaterThanEqual(two, vec2(0.0))) && all(lessThan(two, size)) && texelFetch(TEXTURE, ivec2(two), 0).a >= 0.5) {
            far += 1.0;
        }
    }
    vec2 cell = floor(at);
    float odd = mod(cell.x + cell.y, 2.0);
    float added = (odd == strong_odd ? 0.5 * (near + far) : 0.0) + (odd == faint_odd ? 0.25 * near : 0.0);
    COLOR = vec4(tint.rgb * added, 1.0);
}
