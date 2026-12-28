// The cracks running over the near wall of a round glass tube, by whole pixels: bright along the long ones, faint across them, and
// dark beside each, where the broken edge's own thickness is seen.
shader_type canvas_item;

// Which piece each of the pane's pixels is of.
uniform sampler2D pass_pattern : filter_nearest, repeat_disable;

// The pane's top left in the room and its size, in pixels, the colour of the light on it, and how far the cracks have run.
instance uniform vec2 corner;
instance uniform vec2 size;
instance uniform vec3 light;
instance uniform float cracked;

// Brighter than the room's light makes what it falls on, as a reflection of the light itself is.
const float BRIGHTER = 1.75;
// How far behind the long cracks those across them are.
const float BEHIND = 14.0;

varying vec2 local;

void vertex() {
	local = VERTEX - corner;
}

void fragment() {
	ivec2 pixel = ivec2(floor(local));
	ivec2 last = ivec2(size) - 1;
	vec4 piece = texelFetch(pass_pattern, pixel, 0);
	float run = cracked - piece.b * 127.0;
	if (run <= 0.0) {
		discard;
	}
	vec2 right = texelFetch(pass_pattern, min(pixel + ivec2(1, 0), last), 0).rg;
	vec2 below = texelFetch(pass_pattern, min(pixel + ivec2(0, 1), last), 0).rg;
	vec2 before = texelFetch(pass_pattern, max(pixel - ivec2(1, 0), ivec2(0)), 0).rg;
	vec2 above = texelFetch(pass_pattern, max(pixel - ivec2(0, 1), ivec2(0)), 0).rg;
	// The long cracks run ahead; those across a splinter follow.
	bool across = run > BEHIND;
	if (right.g != piece.g || below.g != piece.g) {
		COLOR = vec4(mix(light, vec3(1.0), 0.5) * BRIGHTER, 0.75);
	} else if (across && (right.r != piece.r || below.r != piece.r)) {
		COLOR = vec4(mix(light, vec3(1.0), 0.1) * BRIGHTER, 0.30);
	} else if (before.g != piece.g || above.g != piece.g || across && (before.r != piece.r || above.r != piece.r)) {
		COLOR = vec4(0.0, 0.03, 0.07, 0.35);
	} else {
		discard;
	}
}
