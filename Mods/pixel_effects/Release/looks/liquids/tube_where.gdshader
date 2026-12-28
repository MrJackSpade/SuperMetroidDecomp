// Where what rides the water in Maridia's glass tube lies, for the look's pass picture to look for it there alone: a cell for each 16
// by 16 pixels of the room, with a bit for each group of things of which one may cover any of its pixels. In red are two groups of
// 13 puffs of powder and four of 15 chips; in green eleven of 14 columns of froth; and in blue and alpha eleven each of 23 bubbles. A
// channel holds eleven bits whole. A group may be marked where none of it is, but never left out where one is.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform sampler2D pass_chips : filter_nearest, repeat_disable;
uniform sampler2D pass_haze : filter_nearest, repeat_disable;
uniform sampler2D pass_froth : filter_nearest, repeat_disable;
uniform sampler2D pass_bubbles : filter_nearest, repeat_disable;
// The update of the look clock the pass is drawn for, and the one the tube burst on; less than nought before it bursts.
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
// What the look's code hands it of the pull request's chance.
uniform sampler2D start : filter_nearest, repeat_disable;

// How many there are of each, and how many to a group, as tube_picture.gdshader has them.
const int CHIPS = 60;
const int PUFFS = 26;
const int COLUMNS = 148;
const int KEPT = 5;
const int BUBBLES = 490;
const int PUFF_GROUP = 13;
const int CHIP_GROUP = 15;
const int COLUMN_GROUP = 14;
const int BUBBLE_GROUP = 23;
const int BITS = 11;

float wide(vec4 c) {
	return (round(c.r * 255.0) * 256.0 + round(c.g * 255.0)) / 65535.0;
}

vec2 whole_place(vec4 kept) {
	return floor(vec2(kept.r + kept.g, kept.b + kept.a));
}

// Whether what reaches so far about a pixel of the room comes into the cell whose first pixel is from.
bool comes_in(vec2 at, float reach, vec2 from) {
	return all(greaterThanEqual(at + reach, from)) && all(lessThanEqual(at - reach, from + 15.0));
}

vec4 groups_in(vec2 from, float since) {
	int hazed = 0;
	for (int puff = 0; puff < PUFFS; puff++) {
		float radius = wide(texelFetch(start, ivec2(puff, 24), 0)) * 8.0 + 0.04 * since;
		if (since <= wide(texelFetch(start, ivec2(puff, 26), 0)) * 512.0
			&& comes_in(whole_place(texelFetch(pass_haze, ivec2(puff, 0), 0)), ceil(radius), from)) {
			hazed |= 1 << (puff / PUFF_GROUP);
		}
	}
	for (int chip = 0; chip < CHIPS; chip++) {
		if (since <= wide(texelFetch(start, ivec2(chip, 20), 0)) * 512.0
			&& comes_in(whole_place(texelFetch(pass_chips, ivec2(chip, 0), 0)), 1.0, from)) {
			hazed |= 4 << (chip / CHIP_GROUP);
		}
	}
	int frothed = 0;
	for (int column = 0; column < COLUMNS; column++) {
		for (int fleck = 0; fleck < KEPT; fleck++) {
			vec4 moving = texelFetch(pass_froth, ivec2(column, fleck * 2 + 1), 0);
			if (moving.a > 0.0 && since - moving.b + 1.0 <= moving.a
				&& comes_in(whole_place(texelFetch(pass_froth, ivec2(column, fleck * 2), 0)), 0.0, from)) {
				frothed |= 1 << (column / COLUMN_GROUP);
			}
		}
	}
	ivec2 bubbled = ivec2(0);
	for (int bubble = 0; bubble < BUBBLES; bubble++) {
		float area = texelFetch(pass_bubbles, ivec2(bubble, 1), 0).r;
		// The widest a cap wobbles to is 1.33 of its radius.
		if (area > 0.0 && comes_in(whole_place(texelFetch(pass_bubbles, ivec2(bubble, 0), 0)), ceil(sqrt(area / 3.14159265) * 1.33) + 1.0, from)) {
			int group = bubble / BUBBLE_GROUP;
			bubbled[group / BITS] |= 1 << (group % BITS);
		}
	}
	return vec4(ivec4(hazed, frothed, bubbled));
}

void fragment() {
	float since = burst_at < 0.0 ? -1.0 : updates_to - burst_at;
	COLOR = since >= 0.0 ? groups_in(floor(UV * vec2(textureSize(last, 0))) * 16.0, since) : vec4(0.0);
}
