// The comet about her picture, drawn a pixel of the game at a time, each in one of a few colours and none seen through. Over her
// (over 1): her foremost edge as it waits; and flying, her front all light and her own suit coming through toward her back. Behind
// her (over 0): the outline about her, a pixel wide or two, and flying, the tail, back from every edge of her that faces away
// from the way she goes, longest behind her middle and broken toward its end into dashes that run back along it. What it is
// drawn with is the picture she shows, about which it draws as far out as the tail reaches.
shader_type canvas_item;
render_mode unshaded;

uniform float over;
// Where she is in the room, where her picture's top left lies, and the way it is aimed or flies.
uniform vec2 at;
uniform vec2 picture_at;
uniform vec2 way = vec2(0.0, -1.0);
// Whether it has been launched, for how many updates it has flown (none once it is over), and how many it has been shown.
uniform float launched;
uniform float flying;
uniform float updates;
// How much of it is left as it goes out, how brightly the outline is lit, how long the tail may be, and whether light may flash on her.
uniform float left = 1.0;
uniform float lit;
uniform float reach;
uniform float flashes = 1.0;
// How far along its way her foremost pixel and her last lie from where she is.
uniform vec2 ends;

const vec3 GOLD[5] = vec3[5](vec3(136.0, 56.0, 8.0) / 255.0, vec3(216.0, 128.0, 16.0) / 255.0, vec3(248.0, 200.0, 56.0) / 255.0,
    vec3(248.0, 240.0, 152.0) / 255.0, vec3(248.0, 248.0, 248.0) / 255.0);
const vec3 STORED[5] = vec3[5](vec3(41.0, 41.0, 206.0) / 255.0, vec3(66.0, 148.0, 231.0) / 255.0, vec3(115.0, 189.0, 255.0) / 255.0,
    vec3(148.0, 222.0, 255.0) / 255.0, vec3(1.0));

// In what order a square of four by four pixels goes from one look to another.
const float DITHER[16] = float[16](0.0, 8.0, 2.0, 10.0, 12.0, 4.0, 14.0, 6.0, 3.0, 11.0, 1.0, 9.0, 15.0, 7.0, 13.0, 5.0);

varying highp vec2 place;

void vertex() {
    // As far out about the picture as anything is drawn.
    vec2 out_by = (UV * 2.0 - 1.0) * (reach + 3.0);
    VERTEX += out_by;
    place = VERTEX;
}

// A chance from nought to one that is always the same for the same two numbers.
float chance(int one, int other) {
    highp uint mixed = uint(one) * 374761393u + uint(other) * 668265263u;
    mixed = (mixed ^ (mixed >> 13u)) * 1274126177u;
    return float((mixed ^ (mixed >> 16u)) & 65535u) / 65536.0;
}

// Whether a pixel of the picture is hers.
bool hers(sampler2D picture, ivec2 pixel, ivec2 size) {
    return all(greaterThanEqual(pixel, ivec2(0))) && all(lessThan(pixel, size)) && texelFetch(picture, pixel, 0).a >= 0.5;
}

bool beside(sampler2D picture, ivec2 pixel, ivec2 size) {
    return hers(picture, pixel + ivec2(1, 0), size) || hers(picture, pixel - ivec2(1, 0), size)
        || hers(picture, pixel + ivec2(0, 1), size) || hers(picture, pixel - ivec2(0, 1), size);
}

// How far a pixel not hers lies from her: 1 beside her, 2 about those, and nought for any further.
int away(sampler2D picture, ivec2 pixel, ivec2 size) {
    if (any(lessThan(pixel, ivec2(-3))) || any(greaterThan(pixel, size + 3))) {
        return 0;
    }
    if (beside(picture, pixel, size)) {
        return 1;
    }
    for (int down = -1; down <= 1; down++) {
        for (int across = -1; across <= 1; across++) {
            ivec2 next = pixel + ivec2(across, down);
            if (next != pixel && !hers(picture, next, size) && beside(picture, next, size)) {
                return 2;
            }
        }
    }
    return 0;
}

void fragment() {
    ivec2 size = ivec2(round(1.0 / TEXTURE_PIXEL_SIZE));
    ivec2 pixel = ivec2(floor(place - picture_at));
    ivec2 from_her = ivec2(floor(place - at));
    bool body = hers(TEXTURE, pixel, size);
    bool shown = left >= 1.0 || chance(from_her.x + 144, from_her.y + 144) < left;
    float grain = DITHER[(from_her.x & 3) + (from_her.y & 3) * 4] / 16.0;
    ivec2 forward = ivec2(round(way));
    vec3 colour = vec3(0.0);
    bool drawn = false;

    if (over > 0.5) {
        if (body && shown) {
            bool leads = !hers(TEXTURE, pixel + forward, size);
            if (launched < 0.5) {
                drawn = leads;
                colour = STORED[4];
            } else {
                vec3 own = texelFetch(TEXTURE, pixel, 0).rgb;
                float bright = max(own.r, max(own.g, own.b)) * 0.6 + dot(own, vec3(0.2126, 0.7152, 0.0722)) * 0.4;
                float deep = (ends.x - dot(vec2(from_her), way)) / max(ends.x - ends.y, 1.0);
                int gold = clamp(int(bright * 4.4 - 0.2), 0, 4);
                int step_in = int(flying);
                float drawn_in = step_in > 0 ? clamp((flying - 3.0) / 10.0, 0.0, 1.0) : 1.0;
                drawn = true;
                // Taking off she is all light for an instant (not where light may not flash), which then draws in to her front.
                if (step_in > 0 && step_in <= 3 && flashes > 0.5) {
                    colour = GOLD[step_in == 3 ? max(gold, 3) : 4];
                } else if (leads) {
                    colour = GOLD[4];
                } else if (step_in > 0 && step_in < 11 && grain * 0.6 + deep * 0.4 > (flying - 3.0) / 8.0) {
                    colour = GOLD[max(gold, step_in > 3 && step_in < 7 ? 3 : 2)];
                } else if (deep < drawn_in * (0.3 + 0.5 * grain)) {
                    colour = GOLD[gold];
                } else if (!hers(TEXTURE, pixel + ivec2(1, 0), size) || !hers(TEXTURE, pixel - ivec2(1, 0), size)
                    || !hers(TEXTURE, pixel + ivec2(0, 1), size) || !hers(TEXTURE, pixel - ivec2(0, 1), size)) {
                    colour = GOLD[max(gold, 2)];
                } else {
                    drawn = false;
                }
            }
        }
    } else if (!body) {
        if (reach > 0.0) {
            // The way ahead as whole pixels, back along which the tail runs from the first of her it meets.
            ivec2 ahead = ivec2(sign(round(way * 2.0)));
            bool slanting = ahead.x != 0 && ahead.y != 0;
            float stride = slanting ? sqrt(2.0) : 1.0;
            int across = from_her.y * ahead.x - from_her.x * ahead.y;
            int line = slanting ? across >> 1 : across;
            float aside = abs(float(across)) / stride;
            float narrowing = max(0.02, 1.0 - aside / 16.0);
            float height = reach * narrowing * narrowing * (0.75 + 0.25 * chance(line, int(updates) / 2));
            for (int back = 1; stride * float(back) <= height; back++) {
                if (hers(TEXTURE, pixel + ahead * back, size)) {
                    float cooled = float(back) * stride / height;
                    int run = (back - int(updates) * 3 + line * 5) % 11;
                    run = run < 0 ? run + 11 : run;
                    if (cooled <= 0.5 || float(run) >= cooled * 8.0 - 2.0) {
                        drawn = true;
                        colour = GOLD[clamp(4 - int(cooled * 3.4 + aside / 9.0), 0, 4)];
                    }
                    break;
                }
            }
        }

        int far = drawn ? 0 : away(TEXTURE, pixel, size);
        if (far > 0) {
            // How far toward the way she goes it lies from her middle, from -1 behind her to 1 ahead.
            float ahead_of_her = dot(vec2(from_her), way) / max(length(vec2(from_her)), 0.001);
            bool leading = ahead_of_her > 0.3;
            if (launched < 0.5) {
                drawn = shown && (far == 1 || lit > 0.6 + 0.35 * grain);
                colour = STORED[far == 1 ? min(4, (leading ? 2 : 1) + int(lit * 2.4)) : leading ? 2 : 1];
            } else if (far == 1) {
                drawn = shown;
                colour = GOLD[flying > 0.0 ? (leading ? 4 : 2) : (leading ? 2 : 1)];
            } else {
                drawn = flying > 0.0 && ahead_of_her > 0.8;
                colour = GOLD[2];
            }
        }
    }

    if (!drawn) {
        discard;
    }
    COLOR = vec4(colour, 1.0);
}
