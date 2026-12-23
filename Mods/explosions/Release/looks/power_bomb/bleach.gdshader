// A power bomb's bleach of the whole room, as the pull request's PowerBombBleachBlast draws it, on the game's pixels in the
// console's 5-bit colour: the room's palette swapped, each pixel's brightness picking one of four tones of the room's hue, the
// solid ground's ramp or the air's; the white-out an oval grown from the bomb, the room beyond it lit in the hue; the bomb's
// white-hot heart; a flash; and the room's own colours coming back in five flat steps. The picture is read bent: through the
// bubble as through a lens, beyond it the fuse's pinch held until the white-out lets it go, and then a ripple running out from
// where the bubble burst, moving the room in and out in steps of two pixels. What is drawn is the room about the bomb; a tile
// of the ground the code maps cell by cell (a slope's, a part block's) is drawn again carrying its cells (partial), over the
// picture read from it, as the pull request maps the ground a cell every two pixels.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D screen : hint_screen_texture, filter_nearest;
// Where the room is solid, a texel a tile, as the pull request's map of the ground has a tile solid through.
uniform sampler2D look_solid : filter_nearest, repeat_disable;
uniform float look_tile_size = 16.0;

// Where the bomb lies in the room.
uniform vec2 middle;
uniform vec3 ground0;
uniform vec3 ground1;
uniform vec3 ground2;
uniform vec3 ground3;
uniform vec3 air0;
uniform vec3 air1;
uniform vec3 air2;
uniform vec3 air3;
uniform vec3 lit0;
uniform vec3 lit1;
uniform vec3 lit2;
uniform vec3 lit3;
uniform float white_reach;
uniform float core;
uniform vec3 white;
uniform float bubble;
uniform float back;
uniform float flash;
uniform float held;
uniform float wave_at;
uniform float wave_push;

// For a tile mapped cell by cell: 1, its cells, a bit each, two rows of eight a number, and its corner in the room.
instance uniform float partial = 0.0;
instance uniform vec4 cells = vec4(0.0);
instance uniform vec2 cells_at = vec2(0.0);

varying vec2 local;
varying vec2 canvas;

void vertex() {
	local = VERTEX - middle;
	canvas = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

// Where the screen is read for a point of the game's pixels moved by <by> whole pixels, at its middle.
vec2 pixel_read(vec2 screen_uv, vec2 at, vec2 per, vec2 by) {
	return screen_uv + (floor(at) + 0.5 + round(by) - at) * per;
}

// The pinch: within an oval <within> pixels out each point shows what lay further out, most toward the bomb, as strong as
// <pull>, falling away outward as the power <falling> of what is left to its edge.
vec2 pinch_within(vec2 p, float pull, float within, float falling) {
	float r = length(vec2(p.x, p.y / 0.8)) / within;
	return r < 1.0 ? p * pull * 0.4 * pow(1.0 - r, falling) : vec2(0.0);
}

vec2 pinch(vec2 p, float pull) {
	return pinch_within(p, pull, 120.0, 2.0);
}

// Whether the ground is solid at a point of the room, as the pull request's map has it: a tile mapped cell by cell by its cells,
// any other by where the room is solid, a tile at a time, and nothing outside the room.
bool solid_at(vec2 at) {
	ivec2 tiles = textureSize(look_solid, 0);
	ivec2 tile = ivec2(floor(at / look_tile_size));
	if (tile.x < 0 || tile.y < 0 || tile.x >= tiles.x || tile.y >= tiles.y) {
		return false;
	}
	return texelFetch(look_solid, tile, 0).r > 0.5;
}

bool cell_solid(vec2 at) {
	ivec2 cell = ivec2(floor((at - cells_at) / 2.0));
	int bit = (cell.y % 2) * 8 + cell.x;
	float rows = cell.y < 2 ? cells.x : cell.y < 4 ? cells.y : cell.y < 6 ? cells.z : cells.w;
	return ((uint(rows) >> uint(bit)) & 1u) == 1u;
}

vec3 ramp(int band, vec3 a, vec3 b, vec3 c, vec3 d) {
	return band == 0 ? a : band == 1 ? b : band == 2 ? c : d;
}

void fragment() {
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	vec2 p = floor(local) + 0.5;

	float d = length(p);
	vec2 by;
	if (bubble > 1.0 && d < bubble) {
		float q = d / bubble;
		by = -p * 0.35 * (1.0 - q * q);
	} else {
		by = pinch(p, held);
	}
	if (wave_at > 0.0 && d > 0.5) {
		// In steps of two pixels, so the tiles it passes are moved whole, not smeared.
		float wd = (d - wave_at) / 28.0;
		by -= round(normalize(p) * sin(wd * 2.0 * PI) * exp(-wd * wd * 1.5) * wave_push / 2.0) * 2.0;
	}
	vec2 at = p + by;
	vec2 in_room = at + middle;
	bool solid;
	if (partial > 0.5) {
		// Drawn again only where the picture is read from its own tile.
		if (any(lessThan(in_room, cells_at)) || any(greaterThanEqual(in_room, cells_at + vec2(16.0)))) {
			discard;
		}
		solid = cell_solid(in_room);
	} else {
		solid = solid_at(in_room);
	}
	vec3 o = texture(screen, pixel_read(SCREEN_UV, canvas, per, at - local)).rgb;
	vec3 room = o;

	float lum = dot(o, vec3(0.3, 0.55, 0.15));
	int band = lum < 0.07 ? 0 : lum < 0.15 ? 1 : lum < 0.27 ? 2 : 3;
	// A solid tile's darkest pixels, the gaps in its drawing, are air: the ground keeps its drawn shape, not its tiles' squares.
	bool whited = length(vec2(p.x, p.y / 0.75)) < white_reach;
	o = !whited ? ramp(band, lit0, lit1, lit2, lit3) : solid && lum >= 0.04 ? ramp(band, ground0, ground1, ground2, ground3) : ramp(band, air0, air1, air2, air3);
	if (d < core) {
		o = white;
	}

	o = mix(o, white, flash);
	o = mix(o, room, floor(back * 5.0) / 5.0);
	COLOR = vec4(floor(clamp(o, 0.0, 1.0) * 31.0 + 0.5) / 31.0, 1.0);
}
