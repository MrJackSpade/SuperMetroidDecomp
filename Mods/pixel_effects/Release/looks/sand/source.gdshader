// The pixels of the room as its tiles or the picture behind it show them, a cell for each of the room's pixels from its top left,
// as #5256 keeps the still sand's own pixels (its source): how lit the sand is is what the display shows over them. Each is the
// part of its tile drawn in front of the room's things, its tile's picture, the part of the picture behind the room in front of
// them, or that picture, the first that has the pixel drawn; black where none has. Worked out once, as the look is laid, and kept.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

#include "look:tiles"

uniform sampler2D last : filter_nearest, repeat_disable;
// 1 on the updates the look is laid on, as its code says: it is worked out then, and kept as it was after.
uniform float fresh = 0.0;
// The room's size, given to every look's shader: its pixels are the first so many cells across and down.
uniform vec2 room_size;

vec4 shown_at(vec2 at) {
    vec4 c = tile_front_at(at);
    if (c.a > 0.5) {
        return c;
    }
    c = tile_picture_at(at);
    if (c.a > 0.5) {
        return c;
    }
    c = backdrop_front_at(at);
    if (c.a > 0.5) {
        return c;
    }
    c = backdrop_at(at);
    return c.a > 0.5 ? c : vec4(0.0);
}

void fragment() {
    ivec2 cell = ivec2(floor(UV * vec2(textureSize(last, 0))));
    if (fresh < 0.5) {
        COLOR = texelFetch(last, cell, 0);
    } else if (float(cell.x) >= room_size.x || float(cell.y) >= room_size.y) {
        COLOR = vec4(0.0, 0.0, 0.0, 1.0);
    } else {
        COLOR = vec4(shown_at(vec2(cell) + 0.5).rgb, 1.0);
    }
}
