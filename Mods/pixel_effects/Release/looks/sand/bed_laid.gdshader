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
// What place each tile of the room lies in, a texel a tile, as the look's code found it: its kind (red, out of 255) and how fast its
// sand sinks (green, half its pixels an update). A picture and not a list of places to look through: the driver of an Adreno 710
// crashed on this shader with two arrays of 48 places built at each lookup, though whether for that is not known.
uniform sampler2D places : hint_default_transparent, filter_nearest, repeat_disable;

// The place the pixel at lies in: its kind (1 still sand that sinks, 2 still sand that holds up what stands in it, 3 an open tile
// over still sand's top with a tile a body could pass through over it, 4 one with none), and how fast its sand sinks; nought where
// it lies in none.
vec2 place_at(vec2 at) {
    ivec2 tile = ivec2(floor(at / look_tile_size));
    ivec2 tiles = textureSize(places, 0);
    if (tile.x < 0 || tile.y < 0 || tile.x >= tiles.x || tile.y >= tiles.y) {
        return vec2(0.0);
    }
    vec2 place = texelFetch(places, tile, 0).rg;
    return vec2(round(place.r * 255.0), place.g * 2.0);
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
    for (int side = 0; side < 4; side++) {
        int step = side % 2 * 2 - 1;
        if (!still(tile + (side < 2 ? ivec2(step, 0) : ivec2(0, step)))) {
            return false;
        }
    }
    return true;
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
    for (int below = 0; below < 3; below++) {
        if (sand_pixel(at + vec2(0.0, float(below)))) {
            return true;
        }
    }
    return false;
}

// Whether the pixel at a point of the room is laid as sand: on a place, shown, and sandy; and whether it lies in front of the
// room's things.
bool laid(vec2 at, out bool in_front) {
    in_front = false;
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
        // Whether it is sand, and how far below its top: from the first pixel laid as sand up its run of places, or deep past 64
        // pixels of it. The pixel itself is asked in the same loop as those over it: laid is large, and a driver writes it out
        // again at each place it is called from.
        bool sand = false;
        bool in_front = false;
        float first = at.y;
        bool ended = false;
        for (int k = 0; k <= 64; k++) {
            vec2 up = at - vec2(0.0, float(k));
            if (up.y < 0.0 || place_at(up).x == 0.0) {
                ended = true;
                break;
            }
            bool up_in_front;
            if (laid(up, up_in_front)) {
                first = up.y;
                if (k == 0) {
                    sand = true;
                    in_front = up_in_front;
                }
            }
            if (!sand) {
                break;
            }
        }
        if (!sand) {
            COLOR = vec4(0.0);
        } else {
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
            float sinks = max(place_at(at).y, place_at(at + vec2(0.0, look_tile_size)).y);
            COLOR = vec4(in_front ? 0.5 : 1.0, clamp(sinks / 2.0, 0.0, 1.0), min(depth, 255.0) / 255.0, 0.0);
        }
    }
}
