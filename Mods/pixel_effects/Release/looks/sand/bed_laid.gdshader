// The still and sinking sand of the room, laid as #5256 lays it (its LayBeds), a cell for each of the room's pixels from its top
// left: whether the pixel is sand lying still or sinking, drawn behind the room's things (red 1) or in front of
// them (red a half), or none (red nought); how fast it sinks (green, half its pixels an update); and how far below the sand's top
// it lies (blue, out of 255; 255 under rock, and 64 for a pixel 64 or more below the sand's top seen down its column); and how far
// the nearest rock it lies between is (alpha, out of 255: rock_apart). Sand is the pixels of the sand's own colours (the
// pass palette) on its places, and every pixel shown on a tile of it with still sand all about; a pixel is counted with the two
// below it, so the darker pixels edging its top are sand too. Its places are the tiles of still sand and the open tile over each
// of its tops, which its top may rise into, as the look's code finds them by the room's blocks. Worked out once, as the look is
// laid, and kept: the sand first, and how far each pixel lies from rock on the update after, from the sand laid.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

#include "look:tiles"

uniform sampler2D last : filter_nearest, repeat_disable;
uniform sampler2D pass_palette : filter_nearest, repeat_disable;
// 1 on the updates the look is laid on, as its code says: the sand is worked out then, and how far it lies from rock on the update
// after, and both are kept as they were from then.
uniform float fresh = 0.0;
// The room's size, given to every look's shader: its pixels are the first so many cells across and down.
uniform vec2 room_size;
// How many of the places below the look's code gave.
uniform float place_count = 0.0;
// The places of the sand, each a rectangle of whole tiles (left, top, right, bottom in the room's pixels) and its kind.
uniform vec4 place0 = vec4(0.0);
uniform vec4 place1 = vec4(0.0);
uniform vec4 place2 = vec4(0.0);
uniform vec4 place3 = vec4(0.0);
uniform vec4 place4 = vec4(0.0);
uniform vec4 place5 = vec4(0.0);
uniform vec4 place6 = vec4(0.0);
uniform vec4 place7 = vec4(0.0);
uniform vec4 place8 = vec4(0.0);
uniform vec4 place9 = vec4(0.0);
uniform vec4 place10 = vec4(0.0);
uniform vec4 place11 = vec4(0.0);
uniform vec4 place12 = vec4(0.0);
uniform vec4 place13 = vec4(0.0);
uniform vec4 place14 = vec4(0.0);
uniform vec4 place15 = vec4(0.0);
uniform vec4 place16 = vec4(0.0);
uniform vec4 place17 = vec4(0.0);
uniform vec4 place18 = vec4(0.0);
uniform vec4 place19 = vec4(0.0);
uniform vec4 place20 = vec4(0.0);
uniform vec4 place21 = vec4(0.0);
uniform vec4 place22 = vec4(0.0);
uniform vec4 place23 = vec4(0.0);
uniform vec4 place24 = vec4(0.0);
uniform vec4 place25 = vec4(0.0);
uniform vec4 place26 = vec4(0.0);
uniform vec4 place27 = vec4(0.0);
uniform vec4 place28 = vec4(0.0);
uniform vec4 place29 = vec4(0.0);
uniform vec4 place30 = vec4(0.0);
uniform vec4 place31 = vec4(0.0);
uniform vec4 place32 = vec4(0.0);
uniform vec4 place33 = vec4(0.0);
uniform vec4 place34 = vec4(0.0);
uniform vec4 place35 = vec4(0.0);
uniform vec4 place36 = vec4(0.0);
uniform vec4 place37 = vec4(0.0);
uniform vec4 place38 = vec4(0.0);
uniform vec4 place39 = vec4(0.0);
uniform vec4 place40 = vec4(0.0);
uniform vec4 place41 = vec4(0.0);
uniform vec4 place42 = vec4(0.0);
uniform vec4 place43 = vec4(0.0);
uniform vec4 place44 = vec4(0.0);
uniform vec4 place45 = vec4(0.0);
uniform vec4 place46 = vec4(0.0);
uniform vec4 place47 = vec4(0.0);
uniform vec2 place_kind0 = vec2(0.0);
uniform vec2 place_kind1 = vec2(0.0);
uniform vec2 place_kind2 = vec2(0.0);
uniform vec2 place_kind3 = vec2(0.0);
uniform vec2 place_kind4 = vec2(0.0);
uniform vec2 place_kind5 = vec2(0.0);
uniform vec2 place_kind6 = vec2(0.0);
uniform vec2 place_kind7 = vec2(0.0);
uniform vec2 place_kind8 = vec2(0.0);
uniform vec2 place_kind9 = vec2(0.0);
uniform vec2 place_kind10 = vec2(0.0);
uniform vec2 place_kind11 = vec2(0.0);
uniform vec2 place_kind12 = vec2(0.0);
uniform vec2 place_kind13 = vec2(0.0);
uniform vec2 place_kind14 = vec2(0.0);
uniform vec2 place_kind15 = vec2(0.0);
uniform vec2 place_kind16 = vec2(0.0);
uniform vec2 place_kind17 = vec2(0.0);
uniform vec2 place_kind18 = vec2(0.0);
uniform vec2 place_kind19 = vec2(0.0);
uniform vec2 place_kind20 = vec2(0.0);
uniform vec2 place_kind21 = vec2(0.0);
uniform vec2 place_kind22 = vec2(0.0);
uniform vec2 place_kind23 = vec2(0.0);
uniform vec2 place_kind24 = vec2(0.0);
uniform vec2 place_kind25 = vec2(0.0);
uniform vec2 place_kind26 = vec2(0.0);
uniform vec2 place_kind27 = vec2(0.0);
uniform vec2 place_kind28 = vec2(0.0);
uniform vec2 place_kind29 = vec2(0.0);
uniform vec2 place_kind30 = vec2(0.0);
uniform vec2 place_kind31 = vec2(0.0);
uniform vec2 place_kind32 = vec2(0.0);
uniform vec2 place_kind33 = vec2(0.0);
uniform vec2 place_kind34 = vec2(0.0);
uniform vec2 place_kind35 = vec2(0.0);
uniform vec2 place_kind36 = vec2(0.0);
uniform vec2 place_kind37 = vec2(0.0);
uniform vec2 place_kind38 = vec2(0.0);
uniform vec2 place_kind39 = vec2(0.0);
uniform vec2 place_kind40 = vec2(0.0);
uniform vec2 place_kind41 = vec2(0.0);
uniform vec2 place_kind42 = vec2(0.0);
uniform vec2 place_kind43 = vec2(0.0);
uniform vec2 place_kind44 = vec2(0.0);
uniform vec2 place_kind45 = vec2(0.0);
uniform vec2 place_kind46 = vec2(0.0);
uniform vec2 place_kind47 = vec2(0.0);

// The place the pixel at lies in: its kind (1 still sand that sinks, 2 still sand that holds up what stands in it, 3 an open tile
// over still sand's top with a tile a body could pass through over it, 4 one with none), and how fast its sand sinks; nought where
// it lies in none.
vec2 place_at(vec2 at) {
    vec4 places[48] = vec4[48](place0, place1, place2, place3, place4, place5, place6, place7, place8, place9, place10, place11, place12, place13, place14, place15, place16, place17, place18, place19, place20, place21, place22, place23, place24, place25, place26, place27, place28, place29, place30, place31, place32, place33, place34, place35, place36, place37, place38, place39, place40, place41, place42, place43, place44, place45, place46, place47);
    vec2 kinds[48] = vec2[48](place_kind0, place_kind1, place_kind2, place_kind3, place_kind4, place_kind5, place_kind6, place_kind7, place_kind8, place_kind9, place_kind10, place_kind11, place_kind12, place_kind13, place_kind14, place_kind15, place_kind16, place_kind17, place_kind18, place_kind19, place_kind20, place_kind21, place_kind22, place_kind23, place_kind24, place_kind25, place_kind26, place_kind27, place_kind28, place_kind29, place_kind30, place_kind31, place_kind32, place_kind33, place_kind34, place_kind35, place_kind36, place_kind37, place_kind38, place_kind39, place_kind40, place_kind41, place_kind42, place_kind43, place_kind44, place_kind45, place_kind46, place_kind47);
    for (int i = 0; i < 48; i++) {
        if (i >= int(place_count)) {
            break;
        }
        vec4 r = places[i];
        if (at.x >= r.x && at.x < r.z && at.y >= r.y && at.y < r.w) {
            return kinds[i];
        }
    }
    return vec2(0.0);
}

// The sand's own pixel at a point of the room, as #5256 reads it: the part of its tile drawn in front of the room's things, its
// tile's picture, the part of the picture behind the room in front of them, or that picture, the first that has the pixel drawn,
// and whether it lies in front of the room's things; wholly clear where none has.
vec4 shown_at(vec2 at, out bool in_front) {
    in_front = false;
    vec4 c = tile_front_at(at);
    if (c.a > 0.5) {
        in_front = true;
        return c;
    }
    c = tile_picture_at(at);
    if (c.a > 0.5) {
        return c;
    }
    c = backdrop_front_at(at);
    if (c.a > 0.5) {
        in_front = true;
        return c;
    }
    c = backdrop_at(at);
    return c.a > 0.5 ? c : vec4(0.0);
}

// Whether the tile at a column and row is still sand: past the room's edge it is, as the sand goes on.
bool still(ivec2 tile) {
    if (tile.x < 0 || tile.y < 0 || float(tile.x) * look_tile_size >= room_size.x || float(tile.y) * look_tile_size >= room_size.y) {
        return true;
    }
    float kind = place_at((vec2(tile) + 0.5) * look_tile_size).x;
    return kind == 1.0 || kind == 2.0;
}

// Whether a tile has still sand all about it.
bool within(ivec2 tile) {
    return still(tile + ivec2(-1, 0)) && still(tile + ivec2(1, 0)) && still(tile + ivec2(0, -1)) && still(tile + ivec2(0, 1));
}

// Whether a colour is one of the sand's own.
bool sand_colour(vec3 c) {
    for (int i = 0; i < 256; i++) {
        vec4 own = texelFetch(pass_palette, ivec2(i % 16, i / 16), 0);
        if (own.a < 0.5) {
            return false;
        }
        if (all(lessThan(abs(own.rgb - c), vec3(0.5 / 255.0)))) {
            return true;
        }
    }
    return false;
}

// Whether the pixel at a point of the room is the sand's: on a place, shown, and on a tile with still sand all about or of the
// sand's own colours.
bool sand_pixel(vec2 at) {
    if (at.y >= room_size.y || place_at(at).x == 0.0) {
        return false;
    }
    bool in_front;
    vec4 c = shown_at(at, in_front);
    return c.a > 0.5 && (within(ivec2(floor(at / look_tile_size))) || sand_colour(c.rgb));
}

// Whether a pixel is sand, or one of the darker pixels just above it that edge its top: it or one of the two below it is.
bool sandy(vec2 at) {
    return sand_pixel(at) || sand_pixel(at + vec2(0.0, 1.0)) || sand_pixel(at + vec2(0.0, 2.0));
}

// Whether the pixel at a point of the room is laid as sand: on a place, shown, and sandy.
bool laid(vec2 at) {
    bool in_front;
    return place_at(at).x != 0.0 && shown_at(at, in_front).a > 0.5 && sandy(at);
}

// How far a pixel lies from the nearest rock, any pixel not laid as sand, across, below or diagonally below it, no further than
// twelve: so many pixels across or below as that many, diagonally (1.414 each) as 16 and that many, none as 255; 0 is not
// worked out yet. Past the room's edge lies the pixel at it, as the sand goes on. The still sand's pens read it so (bed.gdshader).
float rock_apart(ivec2 from) {
    float nearest = 12.0;
    float found = 255.0;
    for (int d = 0; d < 5; d++) {
        ivec2 way = d == 0 ? ivec2(-1, 0) : d == 1 ? ivec2(1, 0) : d == 2 ? ivec2(0, 1) : d == 3 ? ivec2(-1, 1) : ivec2(1, 1);
        float reach = d >= 3 ? 1.414 : 1.0;
        for (int k = 1; k <= 12 && float(k) * reach < nearest; k++) {
            if (texelFetch(last, clamp(from + way * k, ivec2(0), ivec2(room_size) - 1), 0).r <= 0.25) {
                nearest = float(k) * reach;
                found = float(d >= 3 ? 16 + k : k);
                break;
            }
        }
    }
    return found;
}

void fragment() {
    ivec2 cell = ivec2(floor(UV * vec2(textureSize(last, 0))));
    if (fresh < 0.5) {
        COLOR = texelFetch(last, cell, 0);
        if (COLOR.a < 0.002 && float(cell.x) < room_size.x && float(cell.y) < room_size.y) {
            COLOR.a = rock_apart(cell) / 255.0;
        }
    } else if (float(cell.x) >= room_size.x || float(cell.y) >= room_size.y) {
        COLOR = vec4(0.0);
    } else {
        vec2 at = vec2(cell) + 0.5;
        vec2 kind = place_at(at);
        bool in_front;
        vec4 shown = kind.x == 0.0 ? vec4(0.0) : shown_at(at, in_front);
        if (shown.a < 0.5 || !sandy(at)) {
            COLOR = vec4(0.0);
        } else {
            // How far below its top: from the first pixel laid as sand up its run of places, or deep past 64 pixels of it.
            float first = at.y;
            bool ended = false;
            for (int k = 1; k <= 64; k++) {
                vec2 up = at - vec2(0.0, float(k));
                if (up.y < 0.0 || place_at(up).x == 0.0) {
                    ended = true;
                    break;
                }
                if (laid(up)) {
                    first = up.y;
                }
            }
            float depth = 64.0;
            if (ended) {
                depth = at.y - first;
                // Its top meets the open only where a body could pass through the tile over it; on the room's top row it goes on
                // from the room above.
                vec2 over = place_at(vec2(at.x, first - 1.0));
                float own = place_at(vec2(at.x, first)).x;
                bool open = first >= 1.0 && (over.x != 0.0 ? over.x != 2.0 : own == 3.0);
                if (!open) {
                    depth = 255.0;
                }
            }
            // How fast it sinks, in pixels an update: as fast as it pulls what is in it down, here or on the tile below.
            float sinks = max(kind.y, place_at(at + vec2(0.0, look_tile_size)).y);
            COLOR = vec4(in_front ? 0.5 : 1.0, clamp(sinks / 2.0, 0.0, 1.0), min(depth, 255.0) / 255.0, 0.0);
        }
    }
}
