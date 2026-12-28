// A power bomb's fire, as the pull request's PowerBombBlast draws it on the game's pixels in the console's 5-bit colour, from
// the fire its passes work out (pass_fire: each cell's heat softened, and its smoke), a cell every two of the game's pixels about
// the bomb, and stretched past the fireball to fill the view: where it has gone the air is full of smoke, the room seen through it dimmed, browned and flattened in three steps and
// wavering in the heat; the fire in the game's fire colours, banded by its heat and lit on its side toward the bomb's light,
// going out over its last updates by an ordered dither of whole game pixels.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D screen : hint_screen_texture, filter_nearest;
uniform sampler2D pass_fire : filter_linear, repeat_disable;
// Where the bomb lies in the room.
uniform vec2 middle;
uniform float age;
uniform float heat;
uniform float wobble;
uniform float fade = 1.0;

// Half of the gas's grid each way, in the game's pixels, two a cell.
const vec2 HALF_SIZE = vec2(256.0, 224.0);
// How far out each way the gas is drawn at its own size, all but
// the fireball's outermost wisps within it; past there it is stretched to reach <far>, the faint heat along the hit's border too.
const vec2 OWN_SIZE = vec2(128.0, 112.0);
// How far out the view reaches from the bomb each way, half the grid at the least.
uniform vec2 far = vec2(256.0, 224.0);

// The game's fire colours, white-hot first, as the pull request writes them into its shader.
const vec3 FIRE[7] = vec3[](vec3(0.9725, 0.9725, 0.9412), vec3(0.9725, 0.9412, 0.5961), vec3(0.9725, 0.7843, 0.1882),
	vec3(0.9725, 0.5333, 0.0), vec3(0.8157, 0.251, 0.0), vec3(0.5647, 0.0941, 0.0314), vec3(0.2196, 0.1569, 0.1412));

varying vec2 local;
varying vec2 canvas;

void vertex() {
	local = VERTEX - middle;
	canvas = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

float hash(highp vec2 p) {
	highp uint h = uint(int(p.x)) * 1597334677u ^ uint(int(p.y)) * 3812015801u;
	h = (h ^ (h >> 16u)) * 2246822519u;
	h ^= h >> 13u;
	return float(h & 16777215u) / 16777215.0;
}

float noise(highp vec2 p) {
	highp vec2 i = floor(p);
	highp vec2 f = fract(p);
	highp vec2 u = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

vec2 pixel_read(vec2 screen_uv, vec2 at, vec2 per, vec2 by) {
	return screen_uv + (floor(at) + 0.5 + round(by) - at) * per;
}

float fbm(vec2 p) {
	return noise(p) * 0.5 + noise(p * 2.0 + 17.0) * 0.3 + noise(p * 4.0 + 41.0) * 0.2;
}

// Where in the grid a place about the bomb is read: its outer part stretched as far as the view reaches, and mirrored past that,
// where the view has moved on since the blast began.
vec2 grid_at(vec2 p) {
	vec2 out_by = abs(p);
	vec2 at = min(out_by, OWN_SIZE) + max(out_by - OWN_SIZE, 0.0) * (HALF_SIZE - OWN_SIZE) / (far - OWN_SIZE);
	at = HALF_SIZE - abs(HALF_SIZE - at);
	return (sign(p) * at + HALF_SIZE) / (HALF_SIZE * 2.0);
}

void fragment() {
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	vec2 p = floor(local) + 0.5;
	vec2 g = texture(pass_fire, grid_at(p)).rg;
	float t = g.r;
	float d = clamp(g.g * 1.4, 0.0, 1.5);

	// The smoke-filled air: the room wavers in the heat, and is dimmed, browned and flattened in three steps.
	vec2 by = vec2(sin(p.y * 0.3 + age * 0.45) * 1.6 * wobble, 0.0);
	vec3 o = texture(screen, pixel_read(SCREEN_UV, canvas, per, p + by - local)).rgb;
	float lvl = (step(0.15, d) + step(0.4, d) + step(0.7, d)) / 3.0;
	float grey = (o.r + o.g + o.b) / 3.0;
	vec3 smoke = vec3(grey * 0.4) + vec3(70.0, 52.0, 44.0) / 255.0 + vec3(200.0, 90.0, 40.0) / 255.0 * min(1.0, heat) * 0.6;
	lvl *= fade;
	o = o * (1.0 - lvl * 0.62) + smoke * lvl * 0.62;

	// The fire in the game's fire colours, banded by its heat; lit on its side toward the bomb's light. Where there is none, none of
	// it is worked out.
	if (t > 0.11) {
		float n = fbm(vec2(p.x, p.y + age * 1.2) / 9.0);
		float rel = t - textureLod(pass_fire, grid_at(p - vec2(2.0, 3.0)), 0.0).r;
		float lv = clamp((0.95 - t) / 0.8 * 6.0 + (n - 0.5) * 0.9 - clamp(rel * 10.0, -1.0, 1.0), 0.0, 6.99);
		int band = int(lv);
		vec3 c = FIRE[band];
		// It goes out over its last updates by an ordered dither of whole game pixels, thinning to nothing, never at once.
		vec2 cell = floor(p);
		float order = fract(floor(cell.x * 0.5) / 2.0 + floor(cell.y * 0.5) * floor(cell.y * 0.5) * 0.75) * 0.25
			+ fract(cell.x / 2.0 + cell.y * cell.y * 0.75);
		float a = (t > 0.32 ? 1.0 : t > 0.2 ? 0.65 : 0.35) * step(order + 0.03, fade);
		o = mix(o, c, a);
	}

	COLOR = vec4(floor(o * 31.0 + 0.5) / 31.0, 1.0);
}
