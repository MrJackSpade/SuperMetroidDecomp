// What is seen through a wall of a round glass tube: the picture beneath, by whole pixels. The far wall bends the picture behind the
// room, drawing it in toward the pane's top and bottom, where the wall curves away, and toward the middle of the view. The near wall
// gives what is seen the glass's colour, and only its cracked pieces, each slipped a little, bend it up and down and mirror it at its rims; at its very top and bottom, where it is seen edge on, it shows it turned over and dark, as thick
// glass does.
shader_type canvas_item;
// It draws again what was lit already.
render_mode unshaded;

#include "look:beneath"

// One on the near wall, nought on the far.
uniform float near = 0.0;
// The pane's top left in the room, and its size, in pixels.
instance uniform vec2 corner;
instance uniform vec2 size;
// How thick the wall is where it is seen edge on, in pixels.
instance uniform float wall;
// How many rows at the pane's top and at its bottom show again what lies further in, turned over.
instance uniform vec2 turned;
// How far across the pane the middle of the view is, and how much smaller than it is the tube makes what is seen through its middle:
// one for air in air, more for air in water. How far a crack has run over it, nought where it is whole.
instance uniform float eye;
instance uniform float smaller;
instance uniform float cracked;
// How large the blocks are that what is behind the tube is moved in, in pixels: one row by itself keeps long lines whole, and larger
// ones keep rough rock from being shredded.
instance uniform vec2 block;

// How much of a round tube, from its middle, shows what is behind it as it is; how much further out its top and bottom show, past
// which they show what is within it turned over, as a mirror; and how far they draw it toward the middle of the view. First through
// the near wall alone, as she is seen, which bends her up and down only where it is cracked, so that a whole one leaves her as she is;
// then through both, as what is behind the tube is.
const vec2 CLEAR = vec2(0.62, 0.45);
const vec2 BENDS = vec2(0.45, 1.10);
const vec2 TOGETHER = vec2(0.06, 0.75);

// Which piece each of the pane's pixels is of.
uniform sampler2D pass_pattern : filter_nearest, repeat_disable;

varying vec2 local;

void vertex() {
	local = VERTEX - corner;
}

// Where the tube shows a row from, both from its middle, one at its edge.
float bent(float m, float clear, float bends) {
	float past = max(0.0, (abs(m) - clear) / (1.0 - clear));
	return m * smaller + sign(m) * bends * past * past;
}

// A place past either end turned back within them.
float turned_back(float at, float from, float to) {
	at = at < from ? 2.0 * from - at : at;
	return clamp(at > to ? 2.0 * to - at : at, from, to);
}

void fragment() {
	vec2 pixel = floor(local);
	float n = (pixel.y + 0.5) / size.y * 2.0 - 1.0;
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	vec2 from = pixel + 0.5;
	vec3 seen;
	if (near > 0.5) {
		float edge = min(pixel.y, size.y - 1.0 - pixel.y);
		float top = turned.x;
		float bottom = size.y - 1.0 - turned.y;
		// The rows by the wall show again what lies further in.
		float row = pixel.y < top ? top + floor((top - pixel.y) * 1.5) : pixel.y > bottom ? bottom - floor((pixel.y - bottom) * 1.5) : pixel.y;
		// As a round tube bends it.
		float m = (row - top) / (bottom - top) * 2.0 - 1.0;
		from.x = eye + (from.x - eye) * (1.0 - TOGETHER.x * m * m);
		from.y = row + 0.5;
		float facet = 0.0;
		if (cracked > 0.0) {
			vec4 piece = texelFetch(pass_pattern, ivec2(pixel), 0);
			if (piece.b * 127.0 + 14.0 < cracked) {
				// Each piece has slipped a little from the rest, and bends what is behind it its own way.
				float id = floor(piece.r * 255.0 + 0.5);
				from.y = top + (bent(m, CLEAR.x, BENDS.x) + 1.0) * 0.5 * (bottom - top) + 0.5;
				from += vec2(sin(id * 2.4) * 14.0, cos(id * 3.7) * 9.0);
				// And makes it larger or smaller, one in three turned over.
				from = mix(size * 0.5, from, mod(id, 3.0) < 0.5 ? -0.8 : 1.0 + 0.6 * sin(id * 1.3));
				facet = sin(id * 5.1);
			}
		}
		from = floor(vec2(turned_back(from.x, 0.0, size.x - 1.0), turned_back(from.y, top, bottom))) + 0.5;
		seen = texture(look_beneath, SCREEN_UV + (from - local) * per).rgb * (1.0 + 0.16 * facet);
		if (edge < wall) {
			// Clearer where it shows what truly stands there.
			seen = seen * (turned.y > 0.0 ? vec3(0.50, 0.66, 0.70) : vec3(0.78, 0.90, 0.92)) + vec3(0.03, 0.055, 0.065);
		} else if (edge < wall + 1.0) {
			// Dark just inside the wall.
			seen = seen * (turned.y > 0.0 ? vec3(0.30, 0.44, 0.52) : vec3(0.60, 0.72, 0.78)) + vec3(0.0, 0.02, 0.03);
		} else {
			seen = seen * vec3(0.86, 1.02, 1.08) + vec3(0.018, 0.055, 0.075) * (1.0 + 0.8 * facet);
		}
	} else {
		// Moved in blocks, each whole.
		vec2 middle = (floor(pixel / block) + 0.5) * block;
		n = middle.y / size.y * 2.0 - 1.0;
		from.x -= (middle.x - eye) * TOGETHER.y * n * n;
		from.y += round((bent(n, CLEAR.y, BENDS.y) - n) * 0.5 * size.y);
		seen = texture(look_beneath, SCREEN_UV + (floor(from) + 0.5 - local) * per).rgb;
	}
	COLOR = vec4(seen, 1.0);
}
