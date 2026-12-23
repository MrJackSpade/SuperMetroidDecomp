// The twenty-six puffs of the powder of Maridia's glass tube as it bursts, as benwolfram's pull request #5266 steps them on the
// computer (its GlassBurstExplore.StepHaze), stepped here as a pass, a puff a texel: where each is, as its whole pixels and what
// is over them. They hang about the crack from the update the tube bursts, where the look's code hands it of the pull
// request's chance (the picture start); on each update after, each sinks slowly where it is in the tube's air and is carried
// along by the water rushing in (the pass flow) elsewhere, drifting down a little. How big each has grown, and when it is
// gone, follow from the updates since the burst, as they do in the pull request. Every number is the pull request's.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
uniform int steps;
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
// Where the crack is in the room, as the game's cue tells it.
uniform vec2 crack;
uniform sampler2D start : filter_nearest, repeat_disable;
uniform sampler2D pass_flow : filter_nearest, repeat_disable;

const float LEFT = 52.0;
const float FLOW_TOP = 293.0;
const int W = 148;
const int H = 115;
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

bool in_box(vec2 at, float since) {
	return since < CLEAR_BY && at.x >= LEFT && at.x < LEFT + float(W) && at.y >= FLOW_TOP && at.y < FLOW_TOP + float(H);
}

bool in_air(vec2 at, float since) {
	return in_box(at, since) && flow_cell(int(at.x - LEFT), int(at.y - FLOW_TOP)).b >= 0.5;
}

vec2 flow_at(vec2 at, float since) {
	return in_box(at, since) ? flow_between(at.x - LEFT, at.y - FLOW_TOP) : vec2(0.0);
}

float wide(vec4 c) {
	return (round(c.r * 255.0) * 256.0 + round(c.g * 255.0)) / 65535.0;
}

void fragment() {
	int puff = int(floor(UV.x * float(textureSize(last, 0).x)));
	vec4 place = texelFetch(last, ivec2(puff, 0), 0);
	float since = burst_at < 0.0 ? -1.0 : updates_to - float(steps - 1 - pass_round) - burst_at;
	vec2 p = vec2(place.r + place.g, place.b + place.a);
	if (since < 0.0) {
		p = vec2(-1000.0);
	} else if (since == 0.0) {
		p = crack + (vec2(wide(texelFetch(start, ivec2(puff, 22), 0)), wide(texelFetch(start, ivec2(puff, 23), 0))) * 128.0 - 64.0);
	} else if (in_air(p, since)) {
		p += vec2(0.0, 0.15);
	} else {
		p += flow_at(p, since) * 0.7 + vec2(0.0, 0.04);
	}
	vec2 whole = floor(p);
	COLOR = vec4(whole.x, p.x - whole.x, whole.y, p.y - whole.y);
}
