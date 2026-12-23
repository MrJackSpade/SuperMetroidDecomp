// The froth of Maridia's glass tube as it bursts, as benwolfram's pull request #5266 steps it on the computer (its
// GlassBurstExplore.StepFroth), stepped here as a pass: five flecks for each column of the water worked out over the tube, a
// column a column of the pass and two rows a fleck, where it is (as its whole pixels and what is over them), and how fast it
// moves, the update it was born on and how many it lasts. On each update while there is air in the tube, wherever water lies
// under air and moves fast (the pass flow), it froths: one to three flecks by the look's own chance, each taken by the next
// free fleck of its column in order down it; a fleck falls where it is in air, is carried along by the water and rises a
// little where it is in the tube, rises elsewhere, and is gone once it has lasted its updates. Every number is the pull
// request's; where it keeps up to 700 flecks in all, this keeps five a column, and its chance is the look's own.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
uniform int steps;
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
uniform sampler2D pass_flow : filter_nearest, repeat_disable;

const float LEFT = 52.0;
const float FLOW_TOP = 293.0;
const int W = 148;
const int H = 115;
const float CLEAR_BY = 96.0;
// How many flecks each column keeps.
const int KEPT = 5;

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

// A number of the look's own chance from 0 to just under 1, the same for the same three whole numbers.
float chance(int a, int b, int c) {
	uint h = uint(a) * 1597334677u ^ uint(b) * 3812015801u ^ uint(c) * 2798796415u;
	h = (h ^ (h >> 16u)) * 2246822519u;
	h = (h ^ (h >> 13u)) * 3266489917u;
	h ^= h >> 16u;
	return float(h & 16777215u) / 16777216.0;
}

// How many flecks the water at row j of column i froths into on the update since the burst: none where it does not lie under
// air, moving fast.
int froths(int i, int j, int since) {
	if (flow_cell(i, j).b >= 0.5 || flow_cell(i, j - 1).b < 0.5) {
		return 0;
	}
	float speed = length(flow_between(float(i) + 0.5, float(j) + 0.5));
	if (chance(i * 131 + j, since, 0) >= 0.035 * min(1.0, speed * 1.2)) {
		return 0;
	}
	return 1 + int(floor(chance(i * 131 + j, since, 1) * 3.0));
}

// Whether the fleck at row two of the pair kept was free as it was last drawn: never born, or past its last update.
bool free_at(vec4 moving, float since) {
	return moving.a <= 0.0 || since - moving.b + 1.0 > moving.a;
}

void fragment() {
	ivec2 at = ivec2(floor(UV * vec2(textureSize(last, 0))));
	int column = at.x;
	int fleck = at.y / 2;
	vec4 place = texelFetch(last, ivec2(column, fleck * 2), 0);
	vec4 moving = texelFetch(last, ivec2(column, fleck * 2 + 1), 0);
	float since = burst_at < 0.0 ? -1.0 : updates_to - float(steps - 1 - pass_round) - burst_at;
	vec2 p = vec2(place.r + place.g, place.b + place.a);
	vec2 v = moving.rg;
	float born = moving.b;
	float lasts = moving.a;
	if (since <= 0.0) {
		p = vec2(-1000.0);
		v = vec2(0.0);
		born = 0.0;
		lasts = 0.0;
	} else {
		if (since < CLEAR_BY && free_at(moving, since)) {
			// Its place among the free flecks of its column, and the fleck of the froth born down it it takes.
			int rank = 0;
			for (int other = 0; other < fleck; other++) {
				if (free_at(texelFetch(last, ivec2(column, other * 2 + 1), 0), since)) {
					rank++;
				}
			}
			int s = int(since);
			for (int j = 1; j < H; j++) {
				int count = froths(column, j, s);
				if (rank < count) {
					int seed = (column * 131 + j) * 8 + rank;
					p = vec2(LEFT + float(column) + mix(-1.0, 2.0, chance(seed, s, 2)), FLOW_TOP + float(j) + mix(-1.0, 1.0, chance(seed, s, 3)));
					v = vec2(0.0);
					born = since;
					lasts = 12.0 + floor(chance(seed, s, 4) * 28.0);
					break;
				}
				rank -= count;
			}
		}
		if (lasts > 0.0 && since - born + 1.0 <= lasts) {
			if (in_air(p, since)) {
				v = (v + vec2(0.0, 0.15)) * 0.97;
			} else if (in_box(p, since)) {
				v = mix(v, flow_at(p, since) + vec2(0.0, -0.08), 0.5);
			} else {
				v = mix(v, vec2(0.0, -0.25), 0.2);
			}
			p += v;
		}
	}
	vec2 whole = floor(p);
	COLOR = at.y % 2 == 0 ? vec4(whole.x, p.x - whole.x, whole.y, p.y - whole.y) : vec4(v, born, lasts);
}
