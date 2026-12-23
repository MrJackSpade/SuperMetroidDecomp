// A drop forming of what was left of the death that left it, as the pull request's PickupForming paints it on its canvas, 320
// pixels by 256 about the drop's picture's middle: each piece curves in to a pixel of the drop over 24 updates, setting off up to
// 10 late, bowing aside as it goes, taking that pixel's colour on the way, those to spare fading as they near, those gathering
// in from nothing showing as they set off; landed, a piece fills its pixel, until the last is in; then a glint runs across the
// drop, corner to corner, over 6 updates. Every piece and pixel is read from the picture drawn with it, which the look made once
// of the forming's numbers (forming.luau), a column for each piece: where it sets off from, its colour, when it sets off, the
// pixel it flies to, whether it is spare, how far it bows aside; and a column for each of the drop's pixels: where it lies from
// the middle and its colour. Each is laid over what is there in the order the pull request lays them, each pixel of the canvas
// in the console's 5-bit colour, as its canvas holds it. Its quad is stretched over the part of the canvas the pieces cross.
shader_type canvas_item;
render_mode unshaded;

// The drop's picture's middle in the room, in whole pixels; how many updates the forming is in; and 1 where its pieces gather in
// from nothing.
instance uniform vec4 forming = vec4(0.0);
// How many pieces there are, how many pixels the drop shows, the least of those pixels' sums across and down from the middle,
// and how many such sums there are from the least to the most.
instance uniform vec4 counts = vec4(0.0);
// The rectangle of the room drawn over: x, y, width and height.
instance uniform vec4 area = vec4(0.0);

// How long each piece flies, the longest one waits to set off, and how long the glint takes, as the pull request has them.
const float FLIGHT = 24.0;
const int LASTS = 34;
const float GLINT = 6.0;
const vec3 WHITE = vec3(248.0, 248.0, 240.0) / 255.0;

varying vec2 at;

void vertex() {
    VERTEX = area.xy + UV * area.zw;
    at = VERTEX;
}

// The three bytes of a pixel of the picture of numbers.
ivec3 bytes(sampler2D numbers, int column, int row) {
    return ivec3(round(texelFetch(numbers, ivec2(column, row), 0).rgb * 255.0));
}

// A number held in a pixel's three bytes, in 256ths, from 32768 below nought.
float wide(sampler2D numbers, int column, int row) {
    ivec3 b = bytes(numbers, column, row);
    return float(b.r * 65536 + b.g * 256 + b.b) / 256.0 - 32768.0;
}

// A channel in the console's 5-bit colour, as a byte.
float five(float channel) {
    return round(floor(clamp(channel, 0.0, 1.0) * 31.0 + 0.5) / 31.0 * 255.0) / 255.0;
}

// A colour laid over what a pixel of the canvas holds, as the pull request lays one: one partly drawn mixed over what is there.
vec4 laid(vec4 under, vec4 colour) {
    if (colour.a < 1.0 && under.a > 0.0) {
        colour = vec4(mix(under.rgb, colour.rgb, colour.a), max(under.a, colour.a));
    }
    return vec4(five(colour.r), five(colour.g), five(colour.b), round(clamp(colour.a, 0.0, 1.0) * 255.0) / 255.0);
}

// Where one of the drop's pixels lies from the middle, and its colour.
ivec2 pixel_at(sampler2D numbers, int column) {
    ivec3 b = bytes(numbers, column, 6);
    return ivec2(b.r - 128, b.g - 128);
}

vec3 pixel_colour(sampler2D numbers, int column) {
    return vec3(bytes(numbers, column, 7)) / 255.0;
}

void fragment() {
    ivec2 here = ivec2(floor(at)) - ivec2(round(forming.xy));
    // Nothing is laid past the pull request's canvas.
    if (here.x < -160 || here.x >= 160 || here.y < -128 || here.y >= 128) {
        discard;
    }
    int age = int(round(forming.z));
    bool gathers = forming.w > 0.5;
    int pieces = int(round(counts.x));
    int pixels = int(round(counts.y));
    vec4 canvas = vec4(0.0);
    if (age >= LASTS) {
        // Formed: a glint runs across it, corner to corner.
        float band = float(age - LASTS + 1) / GLINT * (counts.w + 2.0) - 2.0;
        for (int j = 0; j < pixels; j++) {
            ivec2 p = pixel_at(TEXTURE, j);
            if (p != here) {
                continue;
            }
            float d = float(p.x + p.y) - counts.z - band;
            if (d >= -1.0 && d < 1.0) {
                canvas = laid(canvas, vec4(mix(pixel_colour(TEXTURE, j), WHITE, d >= 0.0 ? 0.85 : 0.45), 1.0));
            }
        }
    } else {
        for (int i = 0; i < pieces; i++) {
            ivec3 when = bytes(TEXTURE, i, 3);
            ivec3 goes = bytes(TEXTURE, i, 4);
            int to = goes.r * 256 + goes.g;
            bool spare = goes.b > 0;
            ivec2 target = pixels > 0 ? pixel_at(TEXTURE, to) : ivec2(0);
            vec3 target_colour = pixels > 0 ? pixel_colour(TEXTURE, to) : WHITE;
            float wait = float(when.r * 256 + when.g) / 256.0;
            float s = clamp((float(age) - wait) / FLIGHT, 0.0, 1.0);
            s = s * s * (3.0 - 2.0 * s);
            // Landed, it fills in its pixel until the last is in; one to spare is gone.
            if (s >= 1.0) {
                if (!spare && target == here) {
                    canvas = laid(canvas, vec4(target_colour, 1.0));
                }
                continue;
            }
            vec2 from = vec2(wide(TEXTURE, i, 0), wide(TEXTURE, i, 1));
            vec4 shown = mix(vec4(vec3(bytes(TEXTURE, i, 2)) / 255.0, float(when.b) / 255.0), vec4(target_colour, 1.0), s);
            if (gathers) {
                shown.a = clamp(s * 3.0, 0.0, 1.0);
            }
            if (spare) {
                shown.a *= 1.0 - s * s;
            }
            vec2 way = vec2(target) - from;
            float bow = float(bytes(TEXTURE, i, 5).r) / 255.0;
            vec2 place = mix(from, vec2(target), s) + vec2(-way.y, way.x) * bow * sin(s * PI);
            if (ivec2(roundEven(place)) == here) {
                canvas = laid(canvas, shown);
            }
        }
    }
    if (canvas.a <= 0.0) {
        discard;
    }
    COLOR = canvas;
}
