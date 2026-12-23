// The sixty chips of Maridia's glass tube as it bursts, as benwolfram's pull request #5266 steps them on the computer (its
// GlassBurstExplore.StepChips), stepped here as a pass, a chip a column: where each is (its row 0, each place as its whole
// pixels and what is over them), and how fast it moves and whether it has come out of the room's rock and come to rest on it
// (its row 1). They are thrown out from the crack on the update the tube bursts, from where and as hard as the look's code
// hands it of the pull request's chance (the picture start); on each update after, each sinks, turning, carried along by the
// water rushing in (the pass flow) while there is air in the tube, falling where it is in air, and once the water has come
// swaying down, until it comes to rest on the room's rock; a chip is gone once it has lasted its updates. Every number is the
// pull request's.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

#include "look:solid"

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
uniform int steps;
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
// Where the crack is in the room, as the game's cue tells it.
uniform vec2 crack;
uniform sampler2D start : filter_nearest, repeat_disable;
uniform sampler2D pass_flow : filter_nearest, repeat_disable;

// The tube's inside and the water and air worked out over it, in the room's pixels, as the pull request has them.
const float LEFT = 52.0;
const float FLOW_TOP = 293.0;
const int W = 148;
const int H = 115;
const int OPEN = 52;
const float CLEAR_BY = 96.0;

vec4 flow_cell(int i, int j) {
	return texelFetch(pass_flow, ivec2(i, j), 0);
}

float flow_u(int i, int j) {
	return flow_cell(clamp(i, 0, W), clamp(j, 0, H - 1)).r;
}

float flow_v(int i, int j) {
	return flow_cell(clamp(i, 0, W - 1), clamp(j, 0, H)).g;
}

vec2 flow_between(float x, float y) {
	float uy = y - 0.5;
	int ui = int(floor(x));
	int uj = int(floor(uy));
	float us = x - float(ui);
	float ut = uy - float(uj);
	float u = mix(mix(flow_u(ui, uj), flow_u(ui + 1, uj), us), mix(flow_u(ui, uj + 1), flow_u(ui + 1, uj + 1), us), ut);
	float vx = x - 0.5;
	int vi = int(floor(vx));
	int vj = int(floor(y));
	float vs = vx - float(vi);
	float vt = y - float(vj);
	float v = mix(mix(flow_v(vi, vj), flow_v(vi + 1, vj), vs), mix(flow_v(vi, vj + 1), flow_v(vi + 1, vj + 1), vs), vt);
	return vec2(u, v);
}

// Whether a point of the room lies in what is worked out of the tube while there is air in it.
bool in_box(vec2 at, float since) {
	return since < CLEAR_BY && at.x >= LEFT && at.x < LEFT + float(W) && at.y >= FLOW_TOP && at.y < FLOW_TOP + float(H);
}

bool in_air(vec2 at, float since) {
	return in_box(at, since) && flow_cell(int(at.x - LEFT), int(at.y - FLOW_TOP)).b >= 0.5;
}

vec2 flow_at(vec2 at, float since) {
	return in_box(at, since) ? flow_between(at.x - LEFT, at.y - FLOW_TOP) : vec2(0.0);
}

// A number the look's code put in two channels of a pixel of start, 0 to 1.
float wide(vec4 c) {
	return (round(c.r * 255.0) * 256.0 + round(c.g * 255.0)) / 65535.0;
}

float given(int chip, int row) {
	return wide(texelFetch(start, ivec2(chip, row), 0));
}

void fragment() {
	ivec2 at = ivec2(floor(UV * vec2(textureSize(last, 0))));
	int chip = at.x;
	vec4 place = texelFetch(last, ivec2(chip, 0), 0);
	vec4 moving = texelFetch(last, ivec2(chip, 1), 0);
	float since = burst_at < 0.0 ? -1.0 : updates_to - float(steps - 1 - pass_round) - burst_at;
	vec2 p = vec2(place.r + place.g, place.b + place.a);
	vec2 v = moving.rg;
	// Whether it has come out of the rock it started in, and whether it has come to rest.
	bool free = moving.b > 0.5;
	bool resting = moving.a > 0.5;
	if (since < 0.0) {
		p = vec2(-1000.0);
		v = vec2(0.0);
		free = false;
		resting = false;
	} else if (since == 0.0) {
		// Thrown out from the crack, the harder the nearer it.
		p = vec2(given(chip, 12), given(chip, 13)) * 512.0;
		vec2 away = p - crack;
		float near = clamp(1.0 - length(away) / 110.0, 0.2, 1.0);
		vec2 outward = length(away) > 0.0 ? normalize(away) : vec2(0.0);
		v = outward * given(chip, 14) * 2.0 * near + vec2(given(chip, 15) * 2.0 - 1.0, given(chip, 16) * 2.0 - 1.0);
		free = false;
		resting = false;
	} else if (!resting) {
		// Glass is two and a half times as heavy as water: it sinks, turning, carried along by the flow.
		float age = since;
		float phase = given(chip, 19) * 8.0;
		if (in_air(p, since)) {
			v = (v + vec2(0.0, 0.12)) * 0.99;
		} else if (in_box(p, since)) {
			v = mix(v, flow_at(p, since) + vec2(0.0, 0.3), 0.12);
		} else {
			v = mix(v, vec2(sin(age * 0.15 + phase) * 0.25, 0.32), 0.08);
		}
		vec2 next = p + v;
		if (!free) {
			p = next;
			free = !solid_tile_at(next);
		} else if (solid_tile_at(next)) {
			resting = true;
		} else {
			p = next;
		}
	}
	vec2 whole = floor(p);
	COLOR = at.y == 0 ? vec4(whole.x, p.x - whole.x, whole.y, p.y - whole.y) : vec4(v, free ? 1.0 : 0.0, resting ? 1.0 : 0.0);
}
