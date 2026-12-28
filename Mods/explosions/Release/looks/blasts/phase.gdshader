// An enemy's death in the Phase-out style, as the pull request's EnemyDeath paints it on its canvas: over its first four updates
// its pixels darkened, a red ghost of each a pixel to its left and a blue one to its right; over the next ten its rows slide
// apart, waving, toward its own energy, winking out one by one, each with a mark of white energy beside it as it goes; then a
// line of energy across its middle shrinking over four updates; then a point that flares tall and goes. Each drawing of it is
// one of the pictures the enemy showed as it died (pen:picture_seen), or for the marks, the line and the point any of them, its
// quad stretched over the death's canvas; each colour laid in the console's 5-bit colour, as the pull request lays each pixel.
// It gives its own light, drawn out of the room's darkness.
shader_type canvas_item;
render_mode unshaded;

// The canvas: where its top left corner lies in the room, coasted as it has by now, and its size.
instance uniform vec4 canvas = vec4(0.0);
// The enemy's middle on its canvas, how big it is beside a common enemy's 16 pixels, and how many updates into its death it is.
instance uniform vec4 centre = vec4(0.0);
// 1 where the picture drawn was shown mirrored, so its pixels were laid from its right.
instance uniform float mirrored = 0.0;
// Its pixels' top left on the canvas, and how wide and high they reach.
instance uniform vec4 box = vec4(0.0);
// 1 for the drawing of the marks, the line and the point, 0 for a drawing of one of its pictures.
instance uniform float decor = 0.0;
// Its energy: white-hot, its own colour at its brightest, and deep.
instance uniform vec4 energy_hot = vec4(0.0);
instance uniform vec4 energy_bright = vec4(0.0);
instance uniform vec4 energy_deep = vec4(0.0);

varying vec2 at;
varying vec2 picture_corner;

void vertex() {
    vec2 size = 1.0 / TEXTURE_PIXEL_SIZE;
    picture_corner = VERTEX - UV * size;
    VERTEX = canvas.xy + UV * canvas.zw;
    at = VERTEX;
}

// A channel in the console's 5-bit colour.
float five(float channel) {
    return round(floor(clamp(channel, 0.0, 1.0) * 31.0 + 0.5) / 31.0 * 255.0) / 255.0;
}

// A colour laid over what is laid on a pixel already, as the pull request's canvas lays one, the result in 5-bit colour.
vec4 put(vec4 laid, vec4 colour) {
    if (colour.a < 1.0 && laid.a > 0.0) {
        colour = vec4(mix(laid.rgb, colour.rgb, colour.a), max(laid.a, colour.a));
    }
    return vec4(five(colour.r), five(colour.g), five(colour.b), round(clamp(colour.a, 0.0, 1.0) * 255.0) / 255.0);
}

// A chance, 0 to 1, the same each time for the same numbers: the pull request's own.
float chance(int x, int y, int salt) {
    uint h = uint(x) * 374761393u + uint(y) * 668265263u + uint(salt) * 1442695041u;
    h = (h ^ (h >> 13u)) * 1274126177u;
    return float(h ^ (h >> 16u)) / 4294967296.0;
}

// Whether the picture has a pixel drawn at a place of the canvas, and its colour.
bool body_at(sampler2D picture, ivec2 place, ivec2 corner, out vec4 colour) {
    ivec2 texel = place - corner;
    ivec2 size = textureSize(picture, 0);
    // One way out, its colour always given: with a return before the colour is, Godot's Vulkan driver makes a broken shader of
    // this (its re-spirv step), and the graphics card's own driver crashes on it.
    colour = vec4(0.0);
    if (texel.x >= 0 && texel.y >= 0 && texel.x < size.x && texel.y < size.y) {
        colour = texelFetch(picture, texel, 0);
    }
    return colour.a >= 0.5;
}

const int HEIGHTS[8] = int[8](6, 14, 20, 10, 3, 1, 1, 1);

void fragment() {
    ivec2 q = ivec2(floor(at - canvas.xy));
    int age = int(round(centre.w));
    vec4 laid = vec4(0.0);
    if (decor < 0.5) {
        ivec2 corner = ivec2(round(picture_corner - canvas.xy));
        vec4 c;
        if (age < 4) {
            // Its pixels in the order they were laid along the row: the one to the left's blue ghost, this one darkened, the one
            // to the right's red ghost; from the right where it was mirrored.
            for (int step = 0; step < 3; step++) {
                int from = mirrored > 0.5 ? 1 - step : step - 1;
                if (!body_at(TEXTURE, q + ivec2(from, 0), corner, c)) {
                    continue;
                }
                if (from == 0) {
                    laid = put(laid, vec4(c.rgb * 0.8, 1.0));
                } else if (from < 0) {
                    laid = put(laid, vec4(0.0, c.g * 0.3, min(1.0, c.b + 0.47), 0.5));
                } else {
                    laid = put(laid, vec4(c.r * 0.9 + 0.16, 0.0, 0.0, 0.5));
                }
            }
        } else if (age < 14) {
            float k = float(age - 4) / 10.0;
            int row = q.y - int(box.y);
            if (row >= 0 && row < int(box.w) && chance(row, 3, 17) >= k * 0.9) {
                float wave = sin(float(q.y) * 1.9 + float(age) * 1.3) * k * 4.0 + ((q.y & 1) == 1 ? k * 2.0 : -k * 2.0);
                int shift = int(roundEven(wave));
                if (body_at(TEXTURE, q - ivec2(shift, 0), corner, c)) {
                    laid = put(laid, vec4(mix(c.rgb, energy_bright.rgb, k), 1.0));
                }
            }
        }
    } else {
        ivec2 c = ivec2(floor(centre.xy));
        int x0 = int(box.x), y0 = int(box.y), w = int(box.z), h = int(box.w);
        float grow = clamp(1.0 / centre.z, 1.0, 1.5);
        if (age >= 4 && age < 14) {
            // A mark of white energy beside each row as it winks out.
            float k = float(age - 4) / 10.0;
            int row = q.y - y0;
            if (q.x == x0 + w + 2 && row >= 0 && row < h) {
                float lean = chance(row, 3, 17);
                if (lean < k * 0.9 && lean > (k - 0.1) * 0.9) {
                    laid = put(laid, vec4(energy_hot.rgb, 1.0));
                }
            }
        } else if (age >= 14 && age < 18) {
            // A line across its middle, shrinking.
            float wide = max(box.z, 16.0) * (1.0 - float(age - 14) / 4.0);
            int dx = q.x - c.x;
            if (float(dx) >= trunc(-wide / 2.0) && float(dx) <= wide / 2.0) {
                if (q.y == c.y) {
                    laid = put(laid, vec4(energy_hot.rgb, 1.0));
                } else if (abs(q.y - c.y) == 1) {
                    laid = put(laid, vec4(energy_deep.rgb, 0.6));
                }
            }
        } else if (age >= 18) {
            // A point that flares tall and goes.
            int tall = age - 18 < 8 ? int(roundEven(float(HEIGHTS[age - 18]) * grow)) : 0;
            ivec2 d = q - c;
            if ((age == 19 || age == 20) && d.y == 0 && abs(d.x) <= tall / 2) {
                laid = put(laid, vec4(abs(float(d.x)) < float(tall) * 0.3 ? energy_hot.rgb : energy_bright.rgb, 1.0));
            }
            if (tall > 0 && abs(d.y) <= tall) {
                if (d.x == 0) {
                    laid = put(laid, vec4(abs(float(d.y)) < float(tall) * 0.6 ? energy_hot.rgb : energy_bright.rgb, 1.0));
                } else if (abs(d.x) == 1 && abs(float(d.y)) < float(tall) * 0.4) {
                    laid = put(laid, vec4(energy_deep.rgb, 0.6));
                }
            }
        }
    }
    if (laid.a <= 0.0) {
        discard;
    }
    COLOR = laid;
}
