// The bubbles the air leaves Maridia's glass tube as, as it bursts, as benwolfram's pull request #5266 steps them on the computer
// (its GlassBurstExplore: Gulp, Drain, Loose and StepBubbles), stepped here as a pass, three rounds an update, a bubble a column:
// where it is (its row 0, as its whole pixels and what is over them), how much air it holds, how fast it rises, where its
// wobble starts and the update it was born on (row 1), which bubble before it it has run into (row 2); and under the first 19,
// how much air has left the top of the water at each eight columns since its last gulp and how much it gulps at (row 3).
// The first 171 bubbles are each eight columns' gulps, nine to each; the next 171 the small ones torn off each of those; the
// last 148 the last of the air drained at each column. While there is air in the tube, as the air leaving the top of the water
// worked out over it (the pass flow) comes to what each eight columns gulps at, it leaves as one bubble and one or two small
// ones beside it; from 70 updates after the burst the air left drains away as small bubbles. In the first round each rises,
// faster the bigger, wobbling, carried by the water where it is not in air, a big one now and then tearing a small one off; in
// the second each finds the first bubble before it it touches, and in the third that one takes it in, and a bubble is gone
// once it has risen past the top of the view, or lived 300 updates. Every number is the pull request's; where it holds 120
// bubbles at most, made one after another, this holds as many as are free to take them, refused only where 120 were living as
// the update began; and its chance is the look's own.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
uniform int steps;
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
// The part of the room the display shows (x, y, width, height), which every look's shader is given.
uniform vec4 view;
uniform sampler2D pass_flow : filter_nearest, repeat_disable;

const float LEFT = 52.0;
const float FLOW_TOP = 293.0;
const int W = 148;
const int H = 131;
const float FILLED_BY = 70.0;
const float CLEAR_BY = 96.0;
const int ROUNDS = 3;
// The bubbles of each sort: gulped, nine to each of the 19 groups of eight columns; torn off a gulped one; drained, one to a column.
const int GROUPS = 19;
const int GULPED = 171;
const int TORN = 342;
const int ALL = 490;
const float BIGGEST = 130.0;
const float TURN = 6.28318531;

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

float chance(int a, int b, int c) {
	uint h = uint(a) * 1597334677u ^ uint(b) * 3812015801u ^ uint(c) * 2798796415u;
	h = (h ^ (h >> 16u)) * 2246822519u;
	h = (h ^ (h >> 13u)) * 3266489917u;
	h ^= h >> 16u;
	return float(h & 16777215u) / 16777216.0;
}

float between(float from, float to, int a, int b, int c) {
	return from + chance(a, b, c) * (to - from);
}

// A bubble as last drawn: where it is (x, y), how much air it holds, how fast it rises, where its wobble starts, and the update
// it was born on.
struct Bubble {
	vec2 at;
	float area;
	float rise;
	float phase;
	float born;
};

Bubble bubble_at(int slot) {
	vec4 place = texelFetch(last, ivec2(slot, 0), 0);
	vec4 kept = texelFetch(last, ivec2(slot, 1), 0);
	return Bubble(vec2(place.r + place.g, place.b + place.a), kept.r, kept.g, kept.b, kept.a);
}

float radius_of(float area) {
	return sqrt(max(area, 0.0) / 3.14159265);
}

// How much air the eight columns of group g gulped this update, and what it gulps at, as they were last drawn: the air that
// left the top of the water over them since its last gulp, and the next it gulps at, drawn the first time.
vec2 gulp_of(int g, int s) {
	vec4 kept = texelFetch(last, ivec2(g, 3), 0);
	float gulped = kept.r;
	// The pass flow holds what left over all the updates of the frame: it is taken in on the first.
	if (pass_round < ROUNDS) {
		for (int i = g * 8; i < min(W, g * 8 + 8); i++) {
			gulped += flow_cell(i, H + 1).g;
		}
	}
	float at = kept.g == 0.0 ? between(10.0, 150.0, g, s, 0) : kept.g;
	return vec2(gulped, at);
}

// Whether there was room for another bubble as the update began. It looks at every one, so it is asked last of all that a birth takes.
bool room() {
	int count = 0;
	for (int slot = 0; slot < ALL; slot++) {
		if (texelFetch(last, ivec2(slot, 1), 0).r > 0.0) {
			count++;
		}
	}
	return count < 120;
}

// A bubble born this update into a free slot: a gulp's, its first the gulp's own and the rest torn off it; or a column's drained.
// One of no air is none.
Bubble born_in(int slot, int s) {
	Bubble none = Bubble(vec2(-1000.0), 0.0, 0.0, 0.0, 0.0);
	if (float(s) > CLEAR_BY) {
		return none;
	}
	if (slot < GULPED) {
		int g = slot / 9;
		vec2 gulp = gulp_of(g, s);
		if (gulp.x < gulp.y) {
			return none;
		}
		int rank = 0;
		for (int other = g * 9; other < slot; other++) {
			if (texelFetch(last, ivec2(other, 1), 0).r <= 0.0) {
				rank++;
			}
		}
		int extra = 1 + int(floor(chance(g, s, 1) * 2.0));
		if (rank > extra || !room()) {
			return none;
		}
		float area = min(gulp.x, BIGGEST);
		vec2 at = vec2(LEFT + float(g * 8) + between(0.0, 8.0, g, s, 2), FLOW_TOP - 1.0);
		float kept = between(0.45, 0.9, g, s, 3);
		float rise = between(0.2, 0.6, g * 4 + rank, s, 4);
		float phase = between(0.0, TURN, g * 4 + rank, s, 5);
		if (rank == 0) {
			return Bubble(at, area * kept, rise, phase, float(s) - 1.0);
		}
		vec2 off = vec2(between(-6.0, 6.0, g * 4 + rank, s, 6), between(0.0, 5.0, g * 4 + rank, s, 7));
		return Bubble(at + off, area * (1.0 - kept) * between(0.2, 0.8, g * 4 + rank, s, 8), rise, phase, float(s) - 1.0);
	}
	// The pass flow holds what drained on the last update of the frame, which it is taken in on.
	if (slot >= TORN && float(s) > FILLED_BY && pass_round / ROUNDS == steps - 1) {
		int i = slot - TORN;
		for (int j = 0; j < H; j++) {
			float gone = texelFetch(pass_flow, ivec2(W + 1 + i, j), 0).b;
			if (gone > 0.0 && chance(i * 131 + j, s, 9) < gone * 0.03) {
				if (!room()) {
					return none;
				}
				return Bubble(vec2(LEFT + float(i) + 0.5, FLOW_TOP + float(j)), between(1.0, 9.0, i * 131 + j, s, 10),
					between(0.2, 0.6, i * 131 + j, s, 11), between(0.0, TURN, i * 131 + j, s, 12), float(s) - 1.0);
			}
		}
	}
	return none;
}

// A bubble's update, before any tears off it: bigger rises faster, wobbling, carried by the water where it is not in air.
Bubble risen(Bubble b, float since) {
	float r = radius_of(b.area);
	float age = since - b.born;
	b.rise = min(0.6 + 0.45 * sqrt(r), b.rise + 0.08);
	vec2 flow = in_air(b.at, since) ? vec2(0.0) : flow_at(b.at, since);
	b.at += vec2(sin(age * (0.45 - r * 0.03) + b.phase) * (0.15 + r * 0.06), -b.rise) + flow * 0.5;
	return b;
}

// The gulped bubble in slot as this update leaves it, born or living, and whether one tears off it, with where and how big.
Bubble stepped(int slot, float since, out bool tears) {
	Bubble b = bubble_at(slot);
	int s = int(since);
	if (b.area <= 0.0) {
		b = born_in(slot, s);
	}
	tears = false;
	if (b.area <= 0.0) {
		return b;
	}
	float r = radius_of(b.area);
	b = risen(b, since);
	tears = slot < GULPED && r > 4.0 && chance(slot, s, 13) < 0.06 && texelFetch(last, ivec2(slot + GULPED, 1), 0).r <= 0.0;
	if (tears) {
		b.area -= 2.0;
	}
	return b;
}

// What the texel at of the pass holds after this round.
vec4 drawn(ivec2 at) {
	int slot = at.x;
	int update = pass_round / ROUNDS;
	int stage = pass_round % ROUNDS;
	float since = burst_at < 0.0 ? -1.0 : updates_to - float(steps - 1 - update) - burst_at;
	vec4 kept = texelFetch(last, at, 0);
	if (since <= 0.0) {
		return at.y == 2 ? vec4(-1.0) : at.y == 0 ? vec4(-1000.0, 0.0, -1000.0, 0.0) : vec4(0.0);
	}
	int s = int(since);
	Bubble b = bubble_at(slot);
	if (stage == 0) {
		if (at.y == 3) {
			// Each eight columns' gulp: the air come up since, and what it gulps at, drawn afresh as it gulps.
			if (slot < GROUPS && since <= CLEAR_BY) {
				vec2 gulp = gulp_of(slot, s);
				return gulp.x >= gulp.y ? vec4(0.0, between(10.0, 150.0, slot, s, 14), 0.0, 0.0) : vec4(gulp, 0.0, 0.0);
			}
			return kept;
		}
		if (at.y == 2) {
			return kept;
		}
		bool tears;
		if (slot < GULPED) {
			b = stepped(slot, since, tears);
		} else if (slot < TORN) {
			if (b.area > 0.0) {
				b = risen(b, since);
			} else {
				// Torn off its gulped bubble this update, where that one has risen to, rising as it was.
				int from = slot - GULPED;
				Bubble parent = stepped(from, since, tears);
				if (tears) {
					float r = radius_of(parent.area + 2.0);
					b = Bubble(parent.at + vec2(between(-r, r, from, s, 15), r * 0.6), between(0.8, 3.0, from, s, 16), parent.rise * 0.6,
						between(0.0, 6.0, from, s, 17), since);
				}
			}
		} else {
			if (b.area <= 0.0) {
				b = born_in(slot, s);
			}
			if (b.area > 0.0) {
				b = risen(b, since);
			}
		}
	} else if (stage == 1) {
		if (at.y != 2) {
			return kept;
		}
		// The first bubble before it that it touches.
		float owner = -1.0;
		if (b.area > 0.0) {
			float r = radius_of(b.area);
			for (int other = 0; other < slot; other++) {
				Bubble o = bubble_at(other);
				if (o.area > 0.0 && distance(o.at, b.at) < (radius_of(o.area) + r) * 0.7) {
					owner = float(other);
					break;
				}
			}
		}
		return vec4(owner, 0.0, 0.0, 0.0);
	} else {
		if (at.y >= 2) {
			return kept;
		}
		// Two that touch become one; and one past the top of the view, or 300 updates old, is gone.
		if (b.area > 0.0 && texelFetch(last, ivec2(slot, 2), 0).r >= 0.0) {
			b.area = 0.0;
		} else if (b.area > 0.0) {
			for (int other = slot + 1; other < ALL; other++) {
				if (texelFetch(last, ivec2(other, 2), 0).r == float(slot)) {
					Bubble o = bubble_at(other);
					float area = b.area + o.area;
					b.at = (b.at * b.area + o.at * o.area) / area;
					b.area = min(area, BIGGEST);
				}
			}
		}
		if (b.area > 0.0 && (b.at.y < view.y - 10.0 || since - b.born > 300.0)) {
			b.area = 0.0;
		}
	}
	if (b.area <= 0.0) {
		b = Bubble(vec2(-1000.0), 0.0, 0.0, 0.0, 0.0);
	}
	vec2 whole = floor(b.at);
	return at.y == 0 ? vec4(whole.x, b.at.x - whole.x, whole.y, b.at.y - whole.y) : vec4(b.area, b.rise, b.phase, b.born);
}

void fragment() {
	COLOR = drawn(ivec2(floor(UV * vec2(textureSize(last, 0)))));
}
