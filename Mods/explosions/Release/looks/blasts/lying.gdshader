// What is drawn over a drop lying, in place of its flash, as benwolfram's pull request #5267 draws it (its PickupLook): a pale
// outline a pixel wide about its picture, as strong as it breathes now (outline), and while its light touch comes, its own pixels
// so far toward white (touch). What is drawn with it is the drop's picture where it lies, which the shader draws a pixel past on
// every side; its tint is the outline's colour. It is lit by the room, as the pull request's is, the drop beneath it taking none.
shader_type canvas_item;

uniform float outline = 0.0;
uniform float touch = 0.0;

varying vec4 pale;
varying vec2 texel;

const vec3 WHITE = vec3(248.0, 248.0, 240.0) / 255.0;
const ivec2 BESIDE[4] = {ivec2(-1, 0), ivec2(1, 0), ivec2(0, -1), ivec2(0, 1)};

void vertex() {
    pale = COLOR;
    vec2 past = UV * 2.0 - 1.0;
    texel = UV / TEXTURE_PIXEL_SIZE + past;
    VERTEX += past;
}

void fragment() {
    ivec2 size = textureSize(TEXTURE, 0);
    ivec2 here = ivec2(floor(texel));
    vec4 own = vec4(0.0);
    if (all(greaterThanEqual(here, ivec2(0))) && all(lessThan(here, size))) {
        own = texelFetch(TEXTURE, here, 0);
    }
    vec4 shown = vec4(0.0);
    if (own.a >= 128.0 / 255.0) {
        shown = touch > 0.0 ? vec4(mix(own.rgb, WHITE, touch), 1.0) : vec4(0.0);
    } else {
        for (int side = 0; side < 4; side++) {
            ivec2 beside = here + BESIDE[side];
            if (all(greaterThanEqual(beside, ivec2(0))) && all(lessThan(beside, size)) && texelFetch(TEXTURE, beside, 0).a >= 128.0 / 255.0) {
                shown = vec4(pale.rgb, outline);
            }
        }
    }
    COLOR = shown;
}
