// What rides the water rushing into Maridia's glass tube as it bursts, as benwolfram's pull request #5266 draws it (its
// GlassBurstExplore._Draw), worked out here as a pass over the whole of the tube's room, a pixel of the room a cell: the powder of
// its glass, a faint haze thinning as it spreads; its chips, dark glass flashing only when a face turns to the light, a single
// pixel edge on; the froth carried on the flow, breaking up; and the air leaving as bubbles, small ones bright points, bigger ones
// rings, the biggest wobbling caps flat underneath. Each cell finds what of them covers it in the look's passes chips, haze, froth
// and bubbles, and lays them over one another in that order, its colour given its strength already. It is looked for once a pixel of
// the room, and not once a pixel of the screen, and only where the display shows the room; and of the some thirteen hundred things
// there are, only among the groups the look's pass where finds near it.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform sampler2D pass_chips : filter_nearest, repeat_disable;
uniform sampler2D pass_haze : filter_nearest, repeat_disable;
uniform sampler2D pass_froth : filter_nearest, repeat_disable;
uniform sampler2D pass_bubbles : filter_nearest, repeat_disable;
uniform sampler2D pass_where : filter_nearest, repeat_disable;
// The update of the look clock the pass is drawn for, and the one the tube burst on; less than nought before it bursts.
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
// What the look's code hands it of the pull request's chance.
uniform sampler2D start : filter_nearest, repeat_disable;
// What the display shows of the room (x, y, width, height), given to every look's shader.
uniform vec4 view;

const int CHIPS = 60;
const int PUFFS = 26;
const int COLUMNS = 148;
const int KEPT = 5;
const int BUBBLES = 490;
// How many of each are in a group, as tube_where.gdshader has them, a bit to a group.
const int PUFF_GROUP = 13;
const int CHIP_GROUP = 15;
const int COLUMN_GROUP = 14;
const int BUBBLE_GROUP = 23;
const int BITS = 11;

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

// What lies over the pixel p of the room.
vec4 pieces_at(vec2 p, float since) {
	vec4 seen = vec4(0.0);
	ivec4 groups = ivec4(texelFetch(pass_where, ivec2(p) / 16, 0) + 0.5);
	if (groups == ivec4(0)) {
		return seen;
	}
	// The powder: a faint haze, thinning as it spreads.
	for (int puff = 0; puff < PUFFS; puff++) {
		if ((groups.r >> (puff / PUFF_GROUP) & 1) == 0) {
			puff += PUFF_GROUP - 1;
			continue;
		}
		float lasts = wide(texelFetch(start, ivec2(puff, 26), 0)) * 512.0;
		if (since > lasts) {
			continue;
		}
		float radius = wide(texelFetch(start, ivec2(puff, 24), 0)) * 8.0 + 0.04 * since;
		float strength = wide(texelFetch(start, ivec2(puff, 25), 0)) * 0.25 * (1.0 - since / lasts);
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
		if ((groups.r >> (2 + chip / CHIP_GROUP) & 1) == 0) {
			chip += CHIP_GROUP - 1;
			continue;
		}
		float lasts = wide(texelFetch(start, ivec2(chip, 20), 0)) * 512.0;
		if (since > lasts) {
			continue;
		}
		vec2 c = floor(place_of(texelFetch(pass_chips, ivec2(chip, 0), 0)));
		if (p.y != c.y || p.x < c.x || p.x > c.x + 1.0) {
			continue;
		}
		bool resting = texelFetch(pass_chips, ivec2(chip, 1), 0).a > 0.5;
		float spin = wide(texelFetch(start, ivec2(chip, 18), 0)) * 0.5 * (resting ? 0.1 : 1.0);
		float phase = wide(texelFetch(start, ivec2(chip, 19), 0)) * 8.0;
		float face = pow(abs(sin(since * spin + phase)), 16.0);
		float size = round(texelFetch(start, ivec2(chip, 21), 0).r * 2.0);
		if (p.x >= c.x + (face > 0.3 ? size : 1.0)) {
			continue;
		}
		vec3 glass = texelFetch(start, ivec2(chip, 17), 0).rgb;
		vec3 colour = mix(glass * 0.6, glass + (vec3(1.0) - glass) * 0.55, face);
		seen = laid(seen, colour, clamp((lasts - since) / 40.0, 0.0, 1.0));
	}
	// The froth, carried on the flow and breaking up.
	for (int column = 0; column < COLUMNS; column++) {
		if ((groups.g >> (column / COLUMN_GROUP) & 1) == 0) {
			column += COLUMN_GROUP - 1;
			continue;
		}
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
		int group = bubble / BUBBLE_GROUP;
		if ((groups[2 + group / BITS] >> (group % BITS) & 1) == 0) {
			bubble += BUBBLE_GROUP - 1;
			continue;
		}
		vec4 kept = texelFetch(pass_bubbles, ivec2(bubble, 1), 0);
		if (kept.r <= 0.0) {
			continue;
		}
		seen = bubble_over(seen, p, place_of(texelFetch(pass_bubbles, ivec2(bubble, 0), 0)), kept.r, since - kept.a, kept.b);
	}
	return seen;
}

void fragment() {
	float since = burst_at < 0.0 ? -1.0 : updates_to - burst_at;
	vec2 p = floor(UV * vec2(textureSize(last, 0)));
	bool shown = p.x >= floor(view.x) && p.y >= floor(view.y) && p.x <= view.x + view.z && p.y <= view.y + view.w;
	COLOR = since >= 0.0 && shown ? pieces_at(p, since) : vec4(0.0);
}
