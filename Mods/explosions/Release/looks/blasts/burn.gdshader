// An enemy's death in the Burn-away style, as the pull request's EnemyDeath paints it on its canvas: a burning edge sweeps across
// it the way the shot went, from where the shot went in, each line across the sweep leaning its own way; ahead of it the enemy's
// pixels warm toward the fire, at it they glow yellow, flickering white-hot every other update, then orange and a deep red, and
// past it they are gone; a white cross shows where the shot went in over its first three updates. Each drawing of it is one of
// the pictures the enemy showed as it died (pen:picture_seen), or for the cross any of them, its quad stretched over the death's
// canvas; each colour in the console's 5-bit colour. It gives its own light, drawn out of the room's darkness.
shader_type canvas_item;
render_mode unshaded;

// The canvas: where its top left corner lies in the room, coasted as it has by now, and its size.
instance uniform vec4 canvas = vec4(0.0);
// The enemy's middle on its canvas, how big it is beside a common enemy's 16 pixels, and how many updates into its death it is.
instance uniform vec4 centre = vec4(0.0);
// The way the shot went, how far across the burning sweeps, and how far its edge has come.
instance uniform vec4 hit = vec4(0.0);
// How many lines across the sweep lean their own ways, 1 for the drawing of the cross, and where the shot went in.
instance uniform vec4 burn = vec4(0.0);

varying vec2 at;
varying vec2 picture_corner;

const vec3 WHITE = vec3(248.0, 248.0, 240.0) / 255.0;
const vec3 FIRE[6] = vec3[6](vec3(248.0, 248.0, 224.0) / 255.0, vec3(248.0, 224.0, 112.0) / 255.0, vec3(248.0, 176.0, 48.0) / 255.0,
    vec3(224.0, 112.0, 24.0) / 255.0, vec3(168.0, 56.0, 16.0) / 255.0, vec3(104.0, 24.0, 8.0) / 255.0);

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

// A chance, 0 to 1, the same each time for the same numbers: the pull request's own.
float chance(int x, int y, int salt) {
    uint h = uint(x) * 374761393u + uint(y) * 668265263u + uint(salt) * 1442695041u;
    h = (h ^ (h >> 13u)) * 1274126177u;
    return float(h ^ (h >> 16u)) / 4294967296.0;
}

void fragment() {
    ivec2 q = ivec2(floor(at - canvas.xy));
    int age = int(round(centre.w));
    vec3 colour;
    if (burn.y < 0.5) {
        ivec2 texel = q - ivec2(round(picture_corner - canvas.xy));
        ivec2 size = textureSize(TEXTURE, 0);
        if (texel.x < 0 || texel.y < 0 || texel.x >= size.x || texel.y >= size.y) {
            discard;
        }
        vec4 c = texelFetch(TEXTURE, texel, 0);
        if (c.a < 0.5) {
            discard;
        }
        vec2 off = vec2(q) - centre.xy;
        vec2 way = hit.xy;
        float along = dot(off, way) + hit.z / 2.0;
        int lines = int(round(burn.x));
        int line = clamp(int(roundEven(dot(off, vec2(-way.y, way.x)) + float(lines) / 2.0)), 0, lines - 1);
        float d = hit.w + (chance(line, 1, 11) - 0.5) * 5.0 - along;
        if (d > 4.5) {
            discard;
        }
        colour = d >= 3.0 ? FIRE[4] : d >= 1.5 ? FIRE[2] : d >= 0.0 ? FIRE[1] : d > -3.0 ? mix(c.rgb, FIRE[2], 0.35 * (1.0 + d / 3.0)) : c.rgb;
        if (d >= 0.0 && d < 1.5 && (age & 1) == 1) {
            colour = FIRE[0];
        }
    } else {
        ivec2 d = q - ivec2(round(burn.zw));
        if (age >= 3 || !((d.y == 0 && abs(d.x) <= 1) || (d.x == 0 && abs(d.y) <= 1))) {
            discard;
        }
        colour = WHITE;
    }
    COLOR = vec4(five(colour.r), five(colour.g), five(colour.b), 1.0);
}
