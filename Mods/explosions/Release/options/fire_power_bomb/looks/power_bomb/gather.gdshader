// A power bomb before its fire, as the pull request's PowerBombInDepth draws it with EXPLOSIONS set to FIRE, on the game's pixels in
// the console's 5-bit colour: the room pinched in toward it (gathering 0), as the bleach's pinch draws it (pinch.gdshader), and
// as it gathers itself (gathering 1): the room, pinched in toward the bomb, darkens as streaks of the fire's colours rush in to it
// from all about, faster and longer as it nears (k, from 0 to 1, and on with time), held still at the end (held); its ball of
// energy, an oval of radii, boils white-hot within, in pale bands out to a thin bright rim, the bands pulsing outward, and lights
// the room about it. The two are never drawn in one frame.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D screen : hint_screen_texture, filter_nearest;
// Where the bomb lies in the room.
uniform vec2 middle;
uniform float k;
uniform float time;
uniform vec2 radii = vec2(2.0);
uniform float warp;
uniform float held;
uniform float pinch_reach = 120.0;
uniform float pinch_falling = 2.0;
uniform float pinch_hollow = 0.0;
uniform float gathering = 0.0;
uniform float strength;
uniform float glow = 1.0;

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

// The room pinched in toward the bomb, faintly violet at its heart.
vec3 pinched(vec2 p, vec2 per, vec2 screen_uv) {
	vec3 o = texture(screen, pixel_read(screen_uv, canvas, per, p - local + kept_on_screen(lens(p, strength, pinch_reach, pinch_falling, pinch_hollow), screen_uv, per))).rgb;
	float r = length(vec2(p.x, p.y / 0.8)) / 120.0;
	o += vec3(0.75, 0.45, 1.0) * strength * strength * glow * 0.3 * pow(max(1.0 - r, 0.0), 3.0);
	return clamp(o, 0.0, 1.0);
}

// The bomb gathering itself.
vec3 gathered(vec2 p, vec2 per, vec2 screen_uv) {
	vec3 o = texture(screen, pixel_read(screen_uv, canvas, per, p - local + kept_on_screen(lens(p, warp, pinch_reach, pinch_falling, pinch_hollow), screen_uv, per))).rgb;
	float rd = length(p * vec2(1.0, 4.0 / 3.0));
	// Darkened, but for the ball's own light about it.
	o *= 1.0 - 0.55 * k;
	float reach = radii.x * 2.2 + 20.0 + 40.0 * k;
	float lit = pow(clamp(1.0 - rd / reach, 0.0, 1.0), 2.0) * k * 2.0;
	o += o * lit * vec3(1.0, 0.92, 0.62) + vec3(0.12, 0.09, 0.04) * lit;
	float len = 6.0 + 16.0 * k;
	// No streak reaches past 212 pixels: from 190 out at the most, and 22 long.
	bool streaked = held < 0.5 && dot(p, p) < 214.0 * 214.0;
	for (int i = 0; i < 48 && streaked; i++) {
		float fi = float(i);
		float a = fi * 2.399 + 0.3;
		vec2 nd = normalize(vec2(cos(a), sin(a) * 0.75));
		float speed = 1.5 + 2.0 * hash(vec2(fi, 7.0));
		float from = pow(1.0 - fract(time * speed + fi * 0.13), 1.4) * 190.0;
		float along = dot(p, nd);
		float side = abs(p.x * nd.y - p.y * nd.x);
		float clear = max(radii.x, 3.0) + 6.0;
		if (side < 0.75 && along >= max(from, clear) && along <= from + len) {
			o = (along - from) < len * 0.4 ? vec3(248.0, 240.0, 152.0) / 255.0 : vec3(248.0, 136.0, 0.0) / 255.0;
		}
	}
	// The ball of energy: a clean oval on the game's pixels, white-hot within, in pale bands out to a thin bright rim, the bands
	// pulsing outward.
	vec2 c = floor(local) + 0.5;
	float q = length(c / max(radii, vec2(0.5)));
	if (radii.x > 1.5 && q < 1.0) {
		float pulse = fract(time * 6.0) * 0.08;
		float b = q - pulse + (noise(c * 0.35 + vec2(time * 9.0, -time * 7.0)) - 0.5) * 0.25;
		o = b < mix(0.5, 0.72, held) ? vec3(248.0, 248.0, 240.0) : b < mix(0.74, 0.9, held) ? vec3(248.0, 240.0, 152.0) : vec3(248.0, 200.0, 48.0);
		if (length((c + sign(c)) / radii) >= 1.0) {
			o = vec3(248.0, 248.0, 240.0);
		}
		o /= 255.0;
	}
	return o;
}

void fragment() {
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	vec2 p = floor(local) + 0.5;
	vec3 o = gathering < 0.5 ? pinched(p, per, SCREEN_UV) : gathered(p, per, SCREEN_UV);
	COLOR = vec4(floor(o * 31.0 + 0.5) / 31.0, 1.0);
}
