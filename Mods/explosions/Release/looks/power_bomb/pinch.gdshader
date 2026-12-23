// The room pinched in toward a power bomb before it goes off, as the pull request's PowerBombInDepth draws it (its pinch, the
// owner's liked warp of #4385), faintly violet at its heart, on the game's pixels in the console's 5-bit colour: within an oval
// each point shows what lay further out, most toward the bomb, its pull eased in from nothing over an inner share of the oval
// where it has one, rounded to whole pixels of the game so the room steps in on its own pixels, and eased away toward the
// screen's edge it reaches for, so nothing is read from beyond the screen.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D screen : hint_screen_texture, filter_nearest;
// Where the bomb lies in the room.
uniform vec2 middle;
uniform float strength;
uniform float pinch_reach = 120.0;
uniform float pinch_falling = 2.0;
uniform float pinch_hollow = 0.0;
uniform float glow = 1.0;

varying vec2 local;
varying vec2 canvas;

void vertex() {
	local = VERTEX - middle;
	canvas = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

vec2 pixel_read(vec2 screen_uv, vec2 at, vec2 per, vec2 by) {
	return screen_uv + (floor(at) + 0.5 + round(by) - at) * per;
}

vec2 pinch_within(vec2 p, float pull, float within, float falling) {
	float r = length(vec2(p.x, p.y / 0.8)) / within;
	return r < 1.0 ? p * pull * 0.4 * pow(1.0 - r, falling) : vec2(0.0);
}

vec2 lens(vec2 p, float pull, float within, float falling, float hollow) {
	float r = length(vec2(p.x, p.y / 0.8)) / within;
	return pinch_within(p, pull, within, falling) * (hollow > 0.0 ? smoothstep(0.0, hollow, r) : 1.0);
}

vec2 kept_on_screen(vec2 by, vec2 uv, vec2 per) {
	vec2 room = vec2(by.x > 0.0 ? 1.0 - uv.x : uv.x, by.y > 0.0 ? 1.0 - uv.y : uv.y) / abs(per);
	return by * smoothstep(vec2(0.0), vec2(56.0), room);
}

void fragment() {
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	vec2 p = floor(local) + 0.5;
	vec3 o = texture(screen, pixel_read(SCREEN_UV, canvas, per, p - local + kept_on_screen(lens(p, strength, pinch_reach, pinch_falling, pinch_hollow), SCREEN_UV, per))).rgb;
	float r = length(vec2(p.x, p.y / 0.8)) / 120.0;
	o += vec3(0.75, 0.45, 1.0) * strength * strength * glow * 0.3 * pow(max(1.0 - r, 0.0), 3.0);
	COLOR = vec4(floor(clamp(o, 0.0, 1.0) * 31.0 + 0.5) / 31.0, 1.0);
}
