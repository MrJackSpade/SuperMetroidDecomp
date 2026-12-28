// The light on the walls of a round glass tube, by whole pixels, in a few flat shades with a row of chequer between them, as the
// game's own pictures are drawn: brighter toward its top and bottom, where it is seen aslant; a soft reflection of the light above, with its echo off
// the floor; and the shade of the frame that holds it at its ends. In water, the reflection wavers and its middle parts into glints.
shader_type canvas_item;

// One on the far wall, behind who is in the tube, so that no light lies over her; nought on the near.
uniform float far = 0.0;
// The pane's top left in the room and its size, in pixels, and the colour of the light on it.
instance uniform vec2 corner;
instance uniform vec2 size;
instance uniform vec3 light;
// How far its reflection lies from its middle, in pixels.
instance uniform float aside;
// How long its reflection is, one being most of the pane.
instance uniform float long;
// How much larger than the smallest tube's all the light on it is.
instance uniform float scale;
// How strongly the light ripples, nought in air, and the time it does so by.
instance uniform float ripples;
instance uniform float clock;
// How far a crack has run over it, nought where it is whole.
instance uniform float cracked;

// Brighter than the room's light makes what it falls on, as a reflection of the light itself is.
const float BRIGHTER = 1.75;
// What takes from the light on the far wall the colour the near one gives it as it is seen through.
const vec3 CLEARED = vec3(1.0, 0.86, 0.81);
// The few shades the light has, each flat, from the faintest, and how strong the light is where each begins. Neither is an array: a
// handheld's graphics chip has misread one read in a loop (#5741).
const vec4 SHADES = vec4(0.13, 0.27, 0.48, 0.80);
const vec4 BEGINS = vec4(0.11, 0.24, 0.42, 0.62);
// How many pictures of the ripples are shown a second, as a sprite's are.
const float PICTURES = 10.0;
// How far in from the pane's top and bottom the light of its rims could reach, in pixels, on glass of scale one.
const float REACH = 17.0;

// Which piece each of the pane's pixels is of.
uniform sampler2D pass_pattern : filter_nearest, repeat_disable;

varying vec2 local;

void vertex() {
	local = VERTEX - corner;
}

// How many of the shades a strength reaches; just short of the next, every other pixel is of it.
int shade_of(float strength, vec2 pixel) {
	float reaches = strength + (mod(pixel.x + pixel.y, 2.0) < 0.5 ? 0.025 : 0.0);
	return reaches >= BEGINS.w ? 4 : reaches >= BEGINS.z ? 3 : reaches >= BEGINS.y ? 2 : reaches >= BEGINS.x ? 1 : 0;
}

// How strong the light's reflection and its echo are at a pixel, whose rims' light could reach so far.
float reflected(vec2 at, float reach) {
	// Its shapes are two pixels broad at the least, as a sprite's are.
	at.x = floor(at.x * 0.5) * 2.0 + 0.5;
	float now = floor(clock * PICTURES) / PICTURES;
	// Through moving water the reflection wavers, a pixel or two up and down.
	float sway = ripples * round(1.6 * sin(at.x * 0.10 + now * 1.6));
	float out_from = abs(at.x + 0.5 - size.x * 0.5 - aside) / (size.x * 0.45 * long);
	float along = 1.0 - smoothstep(0.25, 1.0, out_from);
	float off = ((at.y + 0.5 + sway) / reach - 0.42) / 0.20;
	float glow = exp(-off * off) * 0.42;
	float middle = exp(-off * off * 7.0) * 0.34 * (1.0 - smoothstep(0.1, 0.7, out_from));
	// And its bright middle parts into glints.
	middle *= 1.0 - ripples * step(0.72, sin(at.x * 0.23 + at.y * 0.5 - now * 1.1));
	float echo = ((size.y - at.y - 0.5 + sway) / reach - 0.42) / 0.09;
	return max(exp(-echo * echo) * 0.22, glow + middle) * along;
}

void fragment() {
	vec2 pixel = floor(local);
	vec2 at = pixel;
	bool broken = false;
	if (cracked > 0.0) {
		vec4 piece = texelFetch(pass_pattern, ivec2(pixel), 0);
		if (piece.b * 127.0 + 14.0 < cracked) {
			// The light lies on each piece in a place of its own.
			broken = true;
			float id = floor(piece.r * 255.0 + 0.5);
			at += floor(vec2(sin(id * 1.7), cos(id * 2.9)) * size * vec2(0.10, 0.16));
		}
	}
	// A whole pane's reflection is on its far wall, and the light of its rims on its near one; a cracked piece has both, on the near.
	if (far > 0.5 && broken) {
		discard;
	}
	// How far in from the pane's top and its bottom, one being as far as the light of its rims could reach.
	float reach = REACH * scale;
	float strength = 0.0;
	if (far < 0.5) {
		float down = 1.0 - clamp((at.y + 0.5) / reach, 0.0, 1.0);
		float up = 1.0 - clamp((size.y - at.y - 0.5) / reach, 0.0, 1.0);
		strength = max(down * down * down * down * down * 0.55, up * up * up * up * up * 0.38);
	}
	if (far > 0.5 || broken) {
		strength = max(strength, reflected(at, reach));
	}
	int shade = shade_of(strength, pixel);
	// The frame's shade on it, in two flat steps.
	float end = min(pixel.x, size.x - 1.0 - pixel.x);
	float dark = far > 0.5 ? 0.0 : end < 2.0 ? 0.45 : end < 5.0 ? 0.22 : 0.0;
	strength = shade == 4 ? SHADES.w : shade == 3 ? SHADES.z : shade == 2 ? SHADES.y : shade == 1 ? SHADES.x : 0.0;
	float covers = strength + dark * (1.0 - strength);
	if (covers <= 0.0) {
		discard;
	}
	vec3 colour = mix(light, vec3(1.0), shade == 4 ? 0.7 : shade == 3 ? 0.25 : 0.0) * BRIGHTER * (far > 0.5 ? CLEARED : vec3(1.0));
	COLOR = vec4(colour * strength / covers, covers);
}
