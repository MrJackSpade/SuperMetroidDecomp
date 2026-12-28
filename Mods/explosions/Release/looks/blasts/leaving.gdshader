// A drop gone, drawn from its pixels as it last showed, as the pull request's PickupLeaving paints them on its canvas: taken,
// each pixel is drawn into the one who took it over five updates, setting off up to two late, speeding up and brightening
// toward white; run out, each lifts away, swaying, for 10 to 22 updates, darker after its first three and fading as it goes.
// What is drawn with it is the drop's picture where it lay; the shader draws over the pull request's canvas, 160 pixels square
// about the picture's middle, every pixel of the picture where it has gone by then, one over another in the picture's order,
// as the pull request lays them, each in the console's 5-bit colour. Each drawing's tint gives how many updates the drop has
// been gone (its red, in 255ths), whether it was taken (its green) and its own chance (its blue, in 255ths).
shader_type canvas_item;
render_mode unshaded;

// Where the one who took it stands in the room, in whole pixels.
uniform vec2 taker;
// Whether black pixels of the picture are none of it, as in one the look made, every pixel of which is drawn.
instance uniform float hollow = 0.0;

varying vec4 drawn;
varying vec2 at;
varying vec2 middle;

// Half the canvas, and the pixels' times, as the pull request has them.
const float HALF = 80.0;
const float PULL = 5.0;
const float LONGEST_WAIT = 2.0;
const float DRIFT = 22.0;
const vec3 WHITE = vec3(248.0, 248.0, 240.0) / 255.0;

void vertex() {
    drawn = COLOR;
    // The picture's middle in the room, as the pull request takes it, and the canvas about it.
    vec2 size = 1.0 / TEXTURE_PIXEL_SIZE;
    vec2 corner = VERTEX - UV * size;
    middle = corner + floor(size / 2.0);
    VERTEX = middle + (UV * 2.0 - 1.0) * HALF;
    at = VERTEX;
}

// A chance from 0 to 1, the same each time for the same pixel, drop and salt.
float chance(int x, int y, int seed, int salt) {
    uint h = uint(x) * 374761393u + uint(y) * 668265263u + uint(seed) * 1442695041u + uint(salt) * 2246822519u;
    h = (h ^ (h >> 13u)) * 1274126177u;
    return float(h ^ (h >> 16u)) / 4294967296.0;
}

// A channel in the console's 5-bit colour, as a byte.
float five(float channel) {
    return round(floor(clamp(channel, 0.0, 1.0) * 31.0 + 0.5) / 31.0 * 255.0) / 255.0;
}

void fragment() {
    float age = round(drawn.r * 255.0);
    bool taken = drawn.g > 0.5;
    int seed = int(round(drawn.b * 255.0));
    vec2 mid = floor(middle + 0.5);
    vec2 here = floor(at) - mid;
    vec2 to = taker - mid;
    ivec2 size = textureSize(TEXTURE, 0);
    vec2 half_size = floor(vec2(size) / 2.0);
    vec4 laid = vec4(0.0);
    float index = 0.0;
    for (int y = 0; y < size.y; y++) {
        for (int x = 0; x < size.x; x++) {
            vec4 pixel = texelFetch(TEXTURE, ivec2(x, y), 0);
            if (pixel.a < 128.0 / 255.0 || (hollow > 0.5 && pixel.r + pixel.g + pixel.b == 0.0)) {
                continue;
            }
            index += 1.0;
            vec2 from = vec2(float(x), float(y)) - half_size;
            float own = chance(x, y, seed, 0);
            float other = chance(x, y, seed, 1);
            vec2 gone;
            vec4 colour;
            if (taken) {
                float s = clamp((age - own * LONGEST_WAIT) / PULL, 0.0, 1.0);
                if (s >= 1.0) {
                    continue;
                }
                gone = mix(from, to, s * s);
                colour = vec4(mix(pixel.rgb, WHITE, s * 0.6), 1.0);
            } else {
                float lasts = 10.0 + own * (DRIFT - 10.0);
                if (age > lasts) {
                    continue;
                }
                gone = vec2(from.x + sin(age / 3.0 + index) * 0.6 + (other - 0.5) * age * 0.3, from.y - age * (0.3 + other * 0.4));
                colour = vec4(age < 3.0 ? pixel.rgb : pixel.rgb * 0.7, 1.0 - age / lasts);
            }
            if (any(notEqual(roundEven(gone), here))) {
                continue;
            }
            // Laid over what is there already, as the pull request's canvas lays a pixel.
            if (colour.a < 1.0 && laid.a > 0.0) {
                colour = vec4(mix(laid.rgb, colour.rgb, colour.a), max(laid.a, colour.a));
            }
            laid = vec4(five(colour.r), five(colour.g), five(colour.b), round(clamp(colour.a, 0.0, 1.0) * 255.0) / 255.0);
        }
    }

    if (laid.a <= 0.0) {
        discard;
    }
    COLOR = laid;
}
