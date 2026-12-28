// An enemy's death in the Shatter style, or the Ice shatter of one killed frozen, as the pull request's EnemyDeath paints it on
// its canvas: its pixels each belong to the nearest of a few points in it, a piece of each point's, the pixels beside another
// piece's its seams. Shattering: it flashes white, its seams glow and it breaks; its pieces fly, turning, their seams cooling
// through the fire's colours, and fade a pixel at a time. In ice: its seams crack white over three updates and it breaks; its
// pieces' seams glint and they frost over as they fade. Each drawing of it is one of the pictures the enemy showed as it died
// (pen:picture_seen), before it breaks whole, after it each piece of it where its code has the piece fly to; its quad stretched
// over the death's canvas; each colour in the console's 5-bit colour. It gives its own light, drawn out of the room's darkness.
shader_type canvas_item;
render_mode unshaded;

// The canvas: where its top left corner lies in the room, coasted as it has by now, and its size.
instance uniform vec4 canvas = vec4(0.0);
// The enemy's middle on its canvas, how big it is beside a common enemy's 16 pixels, and how many updates into its death it is.
instance uniform vec4 centre = vec4(0.0);
// Its points on the canvas, two to each.
instance uniform vec4 seeds0 = vec4(0.0);
instance uniform vec4 seeds1 = vec4(0.0);
instance uniform vec4 seeds2 = vec4(0.0);
instance uniform vec4 seeds3 = vec4(0.0);
instance uniform vec4 seeds4 = vec4(0.0);
// How many points it has, the point of the piece drawn, 1 for ice, and 1 before it breaks.
instance uniform vec4 kind = vec4(0.0);
// Where the piece drawn has flown to, how far it has turned, and how far its pixels reach from its middle.
instance uniform vec4 piece = vec4(0.0);
// The piece's middle as it broke away, and the update it begins to fade from.
instance uniform vec4 anchor = vec4(0.0);

varying vec2 at;
varying vec2 picture_corner;

const vec3 WHITE = vec3(248.0, 248.0, 240.0) / 255.0;
const vec3 FIRE[6] = vec3[6](vec3(248.0, 248.0, 224.0) / 255.0, vec3(248.0, 224.0, 112.0) / 255.0, vec3(248.0, 176.0, 48.0) / 255.0,
    vec3(224.0, 112.0, 24.0) / 255.0, vec3(168.0, 56.0, 16.0) / 255.0, vec3(104.0, 24.0, 8.0) / 255.0);
const vec3 ICE[3] = vec3[3](vec3(232.0, 248.0, 255.0) / 255.0, vec3(176.0, 224.0, 248.0) / 255.0, vec3(120.0, 176.0, 232.0) / 255.0);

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

// Which point a pixel of the canvas belongs to: the nearest, the first of those as near.
int owner_of(ivec2 place) {
    vec2 seeds[10] = vec2[10](seeds0.xy, seeds0.zw, seeds1.xy, seeds1.zw, seeds2.xy, seeds2.zw, seeds3.xy, seeds3.zw, seeds4.xy, seeds4.zw);
    int count = int(round(kind.x));
    int best = 0;
    float nearest = 1e30;
    for (int i = 0; i < 10; i++) {
        if (i >= count) {
            break;
        }
        vec2 d = seeds[i] - vec2(place);
        float distance = dot(d, d);
        if (distance < nearest) {
            nearest = distance;
            best = i;
        }
    }
    return best;
}

// Whether a pixel of its body lies beside one of another piece's, above, below or to a side.
bool seam(sampler2D picture, ivec2 place, ivec2 corner) {
    int own = owner_of(place);
    ivec2 around[4] = ivec2[4](ivec2(1, 0), ivec2(-1, 0), ivec2(0, 1), ivec2(0, -1));
    vec4 unused;
    for (int i = 0; i < 4; i++) {
        if (body_at(picture, place + around[i], corner, unused) && owner_of(place + around[i]) != own) {
            return true;
        }
    }
    return false;
}

void fragment() {
    ivec2 q = ivec2(floor(at - canvas.xy));
    ivec2 corner = ivec2(round(picture_corner - canvas.xy));
    int age = int(round(centre.w));
    bool ice = kind.z > 0.5;
    vec4 c;
    vec3 colour;
    if (kind.w > 0.5) {
        // Before it breaks: whole where it was.
        if (!body_at(TEXTURE, q, corner, c)) {
            discard;
        }
        if (ice) {
            colour = c.rgb;
            if (chance(q.x, q.y, 1) < float(age) / 3.0 && seam(TEXTURE, q, corner)) {
                colour = WHITE;
            }
        } else if (age < 2) {
            colour = age == 0 ? WHITE : mix(c.rgb, vec3(1.0), 0.6);
        } else {
            colour = seam(TEXTURE, q, corner) ? (age == 2 ? FIRE[0] : FIRE[1]) : mix(c.rgb, FIRE[1], 0.25);
        }
    } else {
        // A piece where it has flown to, turned: each pixel about its middle read from where it lay about the middle it broke
        // away with, the last of those landing on a pixel in the order the pull request reads them.
        int owner = int(round(kind.y));
        int reach = int(ceil(piece.w)) + 1;
        float co = cos(piece.z), si = sin(piece.z);
        bool found = false;
        ivec2 best = ivec2(0);
        ivec2 source = ivec2(0);
        ivec2 base = q - ivec2(roundEven(piece.xy));
        for (int dy = base.y - 1; dy <= base.y + 1; dy++) {
            for (int dx = base.x - 1; dx <= base.x + 1; dx++) {
                if (abs(dx) > reach || abs(dy) > reach || int(roundEven(piece.x + float(dx))) != q.x || int(roundEven(piece.y + float(dy))) != q.y) {
                    continue;
                }
                ivec2 from = ivec2(anchor.xy) + ivec2(roundEven(vec2(co * float(dx) + si * float(dy), -si * float(dx) + co * float(dy))));
                if (!body_at(TEXTURE, from, corner, c) || owner_of(from) != owner) {
                    continue;
                }
                if (!found || dy > best.y || (dy == best.y && dx > best.x)) {
                    found = true;
                    best = ivec2(dx, dy);
                    source = from;
                }
            }
        }
        if (!found) {
            discard;
        }
        body_at(TEXTURE, source, corner, c);
        float own = chance(source.x, source.y, 3);
        float fade = anchor.z;
        if (float(age) > fade && own < (float(age) - fade) / 25.0) {
            discard;
        }
        bool edge = seam(TEXTURE, source, corner);
        int e = age - 2;
        colour = c.rgb;
        if (ice) {
            if (edge) {
                colour = mod(float(age / 5) + own * 7.0, 4.0) < 1.0 ? WHITE : ICE[0];
            }
            if (float(age) > fade && own < (float(age) - fade) / 25.0 + 0.15) {
                colour = ICE[2];
            }
        } else if (edge) {
            colour = e < 3 ? FIRE[0] : e < 7 ? FIRE[1] : e < 11 ? FIRE[2] : e < 15 ? FIRE[3] : e < 19 ? FIRE[4] : c.rgb * 0.65;
        } else if (e < 6) {
            colour = mix(c.rgb, FIRE[1], 0.3 * (1.0 - float(e) / 6.0));
        }
    }
    COLOR = vec4(five(colour.r), five(colour.g), five(colour.b), 1.0);
}
