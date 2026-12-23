// The colours of one tile of sand lying still, whose sand lies all about it, as the room's tiles or the picture behind the room show
// them: a cell for each of its pixels, row by row from its top left, each the pixel's colour, wholly clear where nothing of it is
// drawn. The pass palette finds the sand's own colours among them, and the pass tones its shades. Drawn anew each update: it is
// read straight from the tiles.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

#include "look:tiles"

// The top left corner of the tile, in the room's pixels, as the look's code finds it.
uniform vec2 reference = vec2(0.0);

// The sand's own pixel at a point of the room, as #5256 reads it: the part of its tile drawn in front of the room's things, its
// tile's picture, the part of the picture behind the room in front of them, or that picture, the first that has the pixel drawn.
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
    ivec2 cell = ivec2(floor(UV * 16.0));
    vec4 c = shown_at(reference + vec2(cell) + 0.5);
    COLOR = vec4(c.rgb, c.a > 0.5 ? 1.0 : 0.0);
}
