// What rides the water rushing into Maridia's glass tube as it bursts, as benwolfram's pull request #5266 draws it (its
// GlassBurstExplore._Draw), drawn over the water a whole pixel of the room at a time: the powder of its glass, a faint haze
// thinning as it spreads; its chips, dark glass flashing only when a face turns to the light, a single pixel edge on; the froth
// carried on the flow, breaking up; and the air leaving as bubbles, small ones bright points, bigger ones rings, the biggest
// wobbling caps flat underneath. Each pixel finds what of them covers it in the look's passes chips, haze, froth and bubbles,
// and lays them over one another in that order. Neither the room's lights nor its dark fall on them, as in the pull request.
// The look's code draws the picture start at the corner of the part of the room they may be in, which it is stretched over, which holds what the look's code worked
// out of each chip and puff from the pull request's chance, and tells it the updates since the burst.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D pass_chips : filter_nearest, repeat_disable;
uniform sampler2D pass_haze : filter_nearest, repeat_disable;
uniform sampler2D pass_froth : filter_nearest, repeat_disable;
uniform sampler2D pass_bubbles : filter_nearest, repeat_disable;
// The updates since the tube burst, and the part of the room the picture start is drawn over (x, y, width, height).
uniform float since = -1.0;
uniform vec4 over;

const int CHIPS = 60;
const int PUFFS = 26;
const int COLUMNS = 148;
const int KEPT = 5;
const int BUBBLES = 490;

varying vec2 world;

// The picture start is drawn at the corner of over, a texel a pixel, so that it lies where it is seen: stretched over all of it.
void vertex() {
	VERTEX = over.xy + (VERTEX - over.xy) * TEXTURE_PIXEL_SIZE * over.zw;
	world = VERTEX;
}

float wide(vec4 c) {
	return (round(c.r * 255.0) * 256.0 + round(c.g * 255.0)) / 65535.0;
}

// Lays a colour of so much over what is laid already, as a pixel drawn over another is.
vec4 laid(vec4 under, vec3 colour, float alpha) {
	return vec4(colour * alpha + under.rgb * (1.0 - alpha), alpha + under.a * (1.0 - alpha));
}

vec2 place_of(vec4 kept) {
	return vec2(kept.r + kept.g, kept.b + kept.a);
}

// Whether a point is within a bubble of these radii across and down, a cap's underside flattened.
bool within(float x, float y, float rx, float ry, bool cap) {
	float q = x * x / (rx * rx);
	if (q > 1.0) {
		return false;
	}
	if (!cap) {
		return x * x / (rx * rx) + y * y / (ry * ry) <= 1.0;
	}
	return y * y / (ry * ry) + q <= 1.0 && y <= ry * (0.5 + 0.25 * q);
}

vec4 bubble_over(vec4 seen, vec2 p, vec2 at, float area, float age, float phase) {
	float r = sqrt(area / 3.14159265);
	vec2 c = floor(at);
	vec2 d = p - c;
	if (r < 2.8) {
		// Too small to show a ring: a bright point, a second pixel for the bigger ones.
		if (d == vec2(0.0)) {
			seen = laid(seen, vec3(0.85, 1.0, 1.0), 0.6);
		}
		if (r >= 1.5 && d == vec2(1.0)) {
			seen = laid(seen, vec3(0.6, 0.82, 0.88), 0.35);
		}
		return seen;
	}
	bool cap = r >= 4.6;
	float wobble = cap ? 1.0 + 0.15 * sin(age * 0.5 + phase) : 1.0;
	float rx = (cap ? r * 1.15 : r) * wobble;
	float ry = (cap ? r * 0.85 : r) / wobble;
	float reach = ceil(max(rx, ry)) + 1.0;
	if (abs(d.x) > reach || abs(d.y) > reach) {
		return seen;
	}
	if (within(d.x, d.y, rx, ry, cap)) {
		bool edge = !within(d.x - 1.0, d.y, rx, ry, cap) || !within(d.x + 1.0, d.y, rx, ry, cap) || !within(d.x, d.y - 1.0, rx, ry, cap)
			|| !within(d.x, d.y + 1.0, rx, ry, cap);
		// A cap's flat underside shows only faintly: its dome catches the light.
		bool under = cap && edge && !within(d.x, d.y + 1.0, rx, ry, cap) && within(d.x, d.y - 1.0, rx, ry, cap);
		seen = under ? laid(seen, vec3(0.6, 0.82, 0.88), 0.18) : edge ? laid(seen, vec3(0.6, 0.82, 0.88), 0.4) : laid(seen, vec3(0.6, 0.85, 0.9), 0.1);
	}
	if (d == vec2(-floor(rx * 0.45), -floor(ry * 0.55))) {
		seen = laid(seen, vec3(1.0), 0.75);
	}
	if (cap && d == vec2(-floor(rx * 0.45) + 1.0, -floor(ry * 0.7))) {
		seen = laid(seen, vec3(1.0), 0.75);
	}
	return seen;
}

void fragment() {
	if (since < 0.0) {
		discard;
	}
	vec2 p = floor(world);
	vec4 seen = vec4(0.0);
	// The powder: a faint haze, thinning as it spreads.
	for (int puff = 0; puff < PUFFS; puff++) {
		float lasts = wide(texelFetch(TEXTURE, ivec2(puff, 26), 0)) * 512.0;
		if (since > lasts) {
			continue;
		}
		float radius = wide(texelFetch(TEXTURE, ivec2(puff, 24), 0)) * 8.0 + 0.04 * since;
		float strength = wide(texelFetch(TEXTURE, ivec2(puff, 25), 0)) * 0.25 * (1.0 - since / lasts);
		vec2 d = p - floor(place_of(texelFetch(pass_haze, ivec2(puff, 0), 0)));
		float reach = ceil(radius);
		if (abs(d.x) <= reach && abs(d.y) <= reach) {
			float a = round(strength * (1.0 - length(d) / radius) * 25.0) / 25.0;
			if (a > 0.01) {
				seen = laid(seen, vec3(0.75, 0.8, 0.9), a);
			}
		}
	}
	// The chips: dark glass, flashing only when a face turns to the light; edge on, a single pixel.
	for (int chip = 0; chip < CHIPS; chip++) {
		float lasts = wide(texelFetch(TEXTURE, ivec2(chip, 20), 0)) * 512.0;
		if (since > lasts) {
			continue;
		}
		vec2 c = floor(place_of(texelFetch(pass_chips, ivec2(chip, 0), 0)));
		if (p.y != c.y || p.x < c.x || p.x > c.x + 1.0) {
			continue;
		}
		bool resting = texelFetch(pass_chips, ivec2(chip, 1), 0).a > 0.5;
		float spin = wide(texelFetch(TEXTURE, ivec2(chip, 18), 0)) * 0.5 * (resting ? 0.1 : 1.0);
		float phase = wide(texelFetch(TEXTURE, ivec2(chip, 19), 0)) * 8.0;
		float face = pow(abs(sin(since * spin + phase)), 16.0);
		float size = round(texelFetch(TEXTURE, ivec2(chip, 21), 0).r * 2.0);
		if (p.x >= c.x + (face > 0.3 ? size : 1.0)) {
			continue;
		}
		vec3 glass = texelFetch(TEXTURE, ivec2(chip, 17), 0).rgb;
		vec3 colour = mix(glass * 0.6, glass + (vec3(1.0) - glass) * 0.55, face);
		seen = laid(seen, colour, clamp((lasts - since) / 40.0, 0.0, 1.0));
	}
	// The froth, carried on the flow and breaking up.
	for (int column = 0; column < COLUMNS; column++) {
		for (int fleck = 0; fleck < KEPT; fleck++) {
			vec4 moving = texelFetch(pass_froth, ivec2(column, fleck * 2 + 1), 0);
			float age = since - moving.b + 1.0;
			if (moving.a <= 0.0 || age > moving.a) {
				continue;
			}
			if (floor(place_of(texelFetch(pass_froth, ivec2(column, fleck * 2), 0))) == p) {
				seen = laid(seen, vec3(0.92, 1.0, 1.0), 0.75 * pow(1.0 - age / moving.a, 0.7));
			}
		}
	}
	// The air: small ones round, bigger ones rings, the biggest wobbling caps flat underneath.
	for (int bubble = 0; bubble < BUBBLES; bubble++) {
		vec4 kept = texelFetch(pass_bubbles, ivec2(bubble, 1), 0);
		if (kept.r <= 0.0) {
			continue;
		}
		seen = bubble_over(seen, p, place_of(texelFetch(pass_bubbles, ivec2(bubble, 0), 0)), kept.r, since - kept.a, kept.b);
	}
	if (seen.a <= 0.0) {
		discard;
	}
	COLOR = vec4(seen.rgb / seen.a, seen.a);
}
