// An enemy's death in the Burst style, as the pull request's EnemyDeath paints it on its canvas: on its first update the enemy's
// pixels swell an eighth again about its middle, halfway to white; over its first three a white cross at its middle; and over
// its first sixteen a dithered cloud of its brightest colour widening and thinning. Each drawing of it is one of the pictures the
// enemy showed as it died (pen:picture_seen), or for the cross and the cloud any of them, its quad stretched over the death's
// canvas; each colour in the console's 5-bit colour. It gives its own light, drawn out of the room's darkness.
shader_type canvas_item;
render_mode unshaded;

// The canvas: where its top left corner lies in the room, coasted as it has by now, and its size.
instance uniform vec4 canvas = vec4(0.0);
// The enemy's middle on its canvas, how big it is beside a common enemy's 16 pixels, and how many updates into its death it is.
instance uniform vec4 centre = vec4(0.0);
// Its brightest colour, and 1 for the drawing of the cross and the cloud, 0 for a drawing of one of its pictures.
instance uniform vec4 shell = vec4(0.0);
// 1 where the picture drawn was shown mirrored, so its pixels were laid from its right.
instance uniform float mirrored = 0.0;

varying vec2 at;
varying vec2 picture_corner;

const vec3 WHITE = vec3(248.0, 248.0, 240.0) / 255.0;

void vertex() {
    vec2 size = 1.0 / TEXTURE_PIXEL_SIZE;
    picture_corner = VERTEX - UV * size;
    VERTEX = canvas.xy + UV * canvas.zw;
    at = VERTEX;
}

// A channel in the console's 5-bit colour, as a byte.
float five(float channel) {
    return round(floor(clamp(channel, 0.0, 1.0) * 31.0 + 0.5) / 31.0 * 255.0) / 255.0;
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

void fragment() {
    ivec2 q = ivec2(floor(at - canvas.xy));
    vec2 middle = centre.xy;
    int age = int(round(centre.w));
    vec4 laid = vec4(0.0);
    if (shell.a < 0.5) {
        // Its first update: each pixel laid an eighth again as far from its middle, the last of those landing on a pixel in the
        // order the picture's pixels were laid, row by row and along each row as its file has them.
        if (age != 0) {
            discard;
        }
        ivec2 corner = ivec2(round(picture_corner - canvas.xy));
        vec2 from = middle + (vec2(q) - middle) / 1.12;
        bool found = false;
        ivec2 best = ivec2(0);
        vec4 colour;
        for (int dy = -1; dy <= 1; dy++) {
            for (int dx = -1; dx <= 1; dx++) {
                ivec2 source = ivec2(floor(from)) + ivec2(dx, dy);
                vec2 lands = roundEven(middle + (vec2(source) - middle) * 1.12);
                vec4 seen;
                if (any(notEqual(ivec2(lands), q)) || !body_at(TEXTURE, source, corner, seen)) {
                    continue;
                }
                bool later = !found || source.y > best.y || (source.y == best.y && (mirrored > 0.5 ? source.x < best.x : source.x > best.x));
                if (later) {
                    found = true;
                    best = source;
                    colour = seen;
                }
            }
        }
        if (!found) {
            discard;
        }
        laid = vec4(mix(colour.rgb, vec3(1.0), 0.5), 1.0);
    } else {
        ivec2 c = ivec2(floor(middle));
        if (age <= 2 && ((q.y == c.y && abs(q.x - c.x) <= 2) || (q.x == c.x && abs(q.y - c.y) <= 2))) {
            laid = vec4(WHITE, 1.0);
        }
        if (age < 16) {
            float reach = 3.0 + float(age) * 0.55 * centre.z;
            float alpha = (1.0 - float(age) / 16.0) * 0.55;
            ivec2 d = q - c;
            int most = int(reach);
            if (abs(d.x) <= most && abs(d.y) <= most && length(vec2(d)) < reach && ((d.x + d.y + age) & 1) == 0) {
                laid = laid.a > 0.0 ? vec4(mix(laid.rgb, shell.rgb, alpha), max(laid.a, alpha)) : vec4(shell.rgb, alpha);
            }
        }
        if (laid.a <= 0.0) {
            discard;
        }
    }
    COLOR = vec4(five(laid.r), five(laid.g), five(laid.b), round(clamp(laid.a, 0.0, 1.0) * 255.0) / 255.0);
}
