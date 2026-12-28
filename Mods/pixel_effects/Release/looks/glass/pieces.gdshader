// The pieces of a burst glass tube, by whole pixels, all drawn at once: each the shape it has in the pane's pattern, turned and
// turning over, with what lies behind it seen through it, bent, and light on its edges; it flashes as it comes flat on. Each is a rectangle whose
// colour is no colour, but how far the piece has turned, how broad it is seen, one flat on, and its number.
shader_type canvas_item;
// What it shows is lit already.
render_mode unshaded;

#include "look:beneath"

uniform sampler2D pass_pattern : filter_nearest, repeat_disable;
// The light on them, and how much of them is left as they go.
uniform vec3 light;
uniform float left = 1.0;

// The pane's size, in pixels, and how narrow a piece is seen edge on, a share of its breadth.
const ivec2 SIZE = ivec2(150, 69);
const float NARROWEST = 0.30;

// Whether no piece glints as it turns over, with SOFT FLASHES or REDUCED MOTION on.
uniform float steady = 0.0;

varying vec2 local;
// Where the piece's middle is in the room and where it was in the pane; from a pixel's place about the one to its place about the
// other, across and down; how broad it is seen; and its number.
varying flat vec2 at;
varying flat vec2 home;
varying flat vec2 across;
varying flat vec2 down;
varying flat float broad;
varying flat float piece;

void vertex() {
	piece = round(COLOR.b);
	broad = COLOR.g;
	int from = int(piece) - 1;
	home = round(texelFetch(pass_pattern, ivec2(from, SIZE.y), 0).rg * 255.0);
	vec2 reaches = round(texelFetch(pass_pattern, ivec2(from, SIZE.y + 1), 0).rg * 255.0);
	float narrowed = max(abs(broad), NARROWEST);
	float c = cos(COLOR.r);
	float s = sin(COLOR.r);
	across = vec2(c, s) / narrowed;
	down = vec2(-s, c);
	vec2 half_size = vec2(
		reaches.x * narrowed * abs(c) + reaches.y * abs(s),
		reaches.x * narrowed * abs(s) + reaches.y * abs(c)) + 1.0;
	at = VERTEX - (UV * 2.0 - 1.0) * half_size;
	local = VERTEX;
}

bool of_piece(vec2 place) {
	ivec2 pixel = ivec2(floor(place));
	return all(greaterThanEqual(pixel, ivec2(0))) && all(lessThan(pixel, SIZE))
		&& abs(texelFetch(pass_pattern, pixel, 0).r * 255.0 - piece) < 0.5;
}

void fragment() {
	vec2 pixel = floor(local);
	vec2 off = pixel + 0.5 - at;
	// Where the pixel was in the pane, and how far from there the next across and the next down were.
	vec2 place = home + vec2(dot(off, across), dot(off, down));
	vec2 next_across = vec2(across.x, down.x);
	vec2 next_down = vec2(across.y, down.y);
	if (left < 0.99 && mod(pixel.x + pixel.y * 2.0, 4.0) >= left * 4.0 || !of_piece(place)) {
		discard;
	}
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	// Each is a lens of its own, a thick, curved piece of the tube: one shows what is behind it much larger, the next turned over
	// and drawn together, and from further aside the further it is turned over.
	float lens = mod(piece, 2.0) < 0.5 ? 0.35 : -1.6;
	vec2 bent = floor(vec2(sin(piece * 2.4), cos(piece * 3.7)) * (8.0 + 12.0 * (1.0 - abs(broad))) + off * (lens - 1.0));
	vec2 behind = SCREEN_UV + (pixel + 0.5 + bent - local) * per;
	vec3 seen = texture(look_beneath, behind).rgb;
	// The light catches each at a slant of its own.
	float flash = steady > 0.5 ? 0.0 : max(0.0, 1.0 - abs(abs(broad) - 0.55 - 0.4 * fract(piece * 0.37)) * 9.0);
	seen = seen * vec3(0.80, 0.98, 1.05) + light * (0.14 + 0.40 * flash);
	// Lit on its upper left edges, dim on the others, as thick glass is.
	if (!of_piece(place - next_across) || !of_piece(place - next_down)) {
		seen = mix(seen, mix(light, vec3(1.0), 0.7 * flash), 0.35 + 0.50 * flash);
	} else if (!of_piece(place + next_across) || !of_piece(place + next_down)) {
		seen *= 0.55;
	}
	COLOR = vec4(seen, 1.0);
}
