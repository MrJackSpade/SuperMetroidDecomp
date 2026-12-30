// The top of the still and sinking sand, holding its shape as packed sand does, as #5256 moves it on each update (its
// StirSurface and Press): a cell for each column of the room's pixels from its left, how far its sand's top is raised (red) and
// whether the column has a top at all, where the sand meets the open (green, worked out once as the look is laid). Samus and the
// enemies about the view push it down where they stand in it and heap it up beside them, higher the deeper they stand, falling
// smoothly away over five pixels beyond them; it holds that shape, slumping only where a column stands more than a pixel above
// one beside it, both ways along the top; and left alone it settles, a little each update, over about four seconds. With REDUCED
// MOTION it lies level. Each update is drawn in five rounds: the first presses, the four after slump it, as the pull request's
// two sweeps along the top settle a heap of at most four pixels, and the last settles it too.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform sampler2D pass_bed : filter_nearest, repeat_disable;
uniform int pass_round;
// 1 on the updates the look is laid on, as its code says: whether each column has a top is worked out then, and kept after.
uniform float fresh = 0.0;
// 1 with REDUCED MOTION: the top lies level.
uniform float steady = 0.0;
// The room's size, given to every look's shader: its columns are the first so many cells across.
uniform vec2 room_size;
// Samus and the enemies about the view that press on the sand, each its body's left, top, right and bottom; so many as
// press_count says.
uniform float press_count = 0.0;
uniform vec4 press0 = vec4(0.0);
uniform vec4 press1 = vec4(0.0);
uniform vec4 press2 = vec4(0.0);
uniform vec4 press3 = vec4(0.0);
uniform vec4 press4 = vec4(0.0);
uniform vec4 press5 = vec4(0.0);
uniform vec4 press6 = vec4(0.0);
uniform vec4 press7 = vec4(0.0);
uniform vec4 press8 = vec4(0.0);
uniform vec4 press9 = vec4(0.0);
uniform vec4 press10 = vec4(0.0);
uniform vec4 press11 = vec4(0.0);
uniform vec4 press12 = vec4(0.0);
uniform vec4 press13 = vec4(0.0);
uniform vec4 press14 = vec4(0.0);
uniform vec4 press15 = vec4(0.0);

// The most a column of the sand's top stands above one beside it before it slumps, in pixels.
const float REPOSE = 1.0;
// What of a heap is left after an update alone: it settles over about four seconds.
const float SETTLES = 0.985;
// How far beyond a body standing in sand its heap reaches, in pixels.
const float SPREAD = 5.0;
// The most the top is raised, in pixels.
const float MOST_LIFT = 4.0;
// The rounds an update is drawn in.
const int ROUNDS = 5;

// Whether the room's pixel at a column and row is where still or sinking sand meets the open: laid as sand, its top.
bool top_at(int x, int y) {
    vec4 c = texelFetch(pass_bed, ivec2(x, y), 0);
    return c.r > 0.25 && c.b * 255.0 < 0.5;
}

vec4 column(int x) {
    return texelFetch(last, ivec2(clamp(x, 0, int(room_size.x) - 1), 0), 0);
}

// Each body pressing on the sand, asked for by its place in a loop and never by a local array, which Adreno drivers misread (#5741).
vec4 press_at(int n) {
    switch (n) {
        case 0: return press0;
        case 1: return press1;
        case 2: return press2;
        case 3: return press3;
        case 4: return press4;
        case 5: return press5;
        case 6: return press6;
        case 7: return press7;
        case 8: return press8;
        case 9: return press9;
        case 10: return press10;
        case 11: return press11;
        case 12: return press12;
        case 13: return press13;
        case 14: return press14;
        default: return press15;
    }
}

void fragment() {
    int x = int(floor(UV.x * float(textureSize(last, 0).x)));
    int width = int(room_size.x);
    if (x >= width) {
        COLOR = vec4(0.0, 0.0, 0.0, 1.0);
    } else if (fresh > 0.5) {
        bool has = false;
        for (int y = 0; y < int(room_size.y); y++) {
            if (top_at(x, y)) {
                has = true;
                break;
            }
        }
        COLOR = vec4(0.0, has ? 1.0 : 0.0, 0.0, 1.0);
    } else {
        vec4 own = column(x);
        if (steady > 0.5 || own.g < 0.5) {
            COLOR = vec4(0.0, own.g, 0.0, 1.0);
        } else {
            int round_ = pass_round % ROUNDS;
            float lift = own.r;
            if (round_ == 0) {
                // Heaps the sand up about each body standing in it: by the first column under it, from its left, whose top lies
                // from its top down to a pixel under its feet.
                int pressed = int(round(press_count));
                for (int b = 0; b < 16; b++) {
                    if (b >= pressed) {
                        break;
                    }
                    vec4 body = press_at(b);
                    if (float(x) < body.x - SPREAD || float(x) >= body.z + SPREAD) {
                        continue;
                    }
                    float high = -1.0;
                    for (int across = max(0, int(body.x)); across < min(width, int(body.z)) && high < 0.0; across++) {
                        for (int y = max(0, int(body.y)); y <= min(int(room_size.y) - 1, int(body.w) + 1); y++) {
                            if (top_at(across, y)) {
                                high = clamp(1.0 + (body.w - float(y)) * 0.25, 1.0, 2.0);
                                break;
                            }
                        }
                    }
                    if (high < 0.0) {
                        continue;
                    }
                    float beyond = max(max(body.x - float(x), float(x) - body.z + 1.0), 0.0);
                    lift = max(lift, high * (0.5 + 0.5 * cos(PI * min(beyond / SPREAD, 1.0))));
                }
            } else {
                // Slumps where it stands over a pixel above a column beside it along the top.
                vec4 left = column(x - 1);
                vec4 right = column(x + 1);
                if (x > 0 && left.g > 0.5) {
                    lift = min(lift, left.r + REPOSE);
                }
                if (x + 1 < width && right.g > 0.5) {
                    lift = min(lift, right.r + REPOSE);
                }
                if (round_ == ROUNDS - 1) {
                    lift = clamp(lift * SETTLES, 0.0, MOST_LIFT);
                    // A heap settled to under a twentieth of a pixel lies level.
                    if (lift < 0.05) {
                        lift = 0.0;
                    }
                }
            }
            COLOR = vec4(lift, own.g, 0.0, 1.0);
        }
    }
}
