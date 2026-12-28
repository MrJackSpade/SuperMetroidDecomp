// The gas of a power bomb's fire, as the pull request's PowerBombBlast works it out on the computer, worked out here as a pass:
// a small fluid simulation 256 cells by 224, two of the game's pixels a cell, the bomb at its middle. Its left half holds each
// cell's flow across and down, its smoke and its heat; its right half each cell's pressure and how much the flow spreads there.
// Each update of the look clock it is drawn 6 rounds, and each step of the gas takes 12: its first six on the update it is shown
// on, the rest on the next, as steps are never less than two updates apart. As the pull request's step is shown the update after
// it begins: its first round settles the step before by that step's pressure, as the pull request's step ends (its smoke and
// heat, which are drawn, are not moved by it), and is driven out from the bomb, carried along the hit's border, rises on its heat
// and cools (round 0); keeps its swirls (1); is carried along its flow (2), and is then as it is drawn; and its pressure is worked
// out again from the last step's, for the next to settle it by, sixteen times over: once (3), twice in each of seven rounds (4 to
// 10), and once (11). Every other round keeps what the last drew. The look's code says which steps are shown when, and what each is driven with. Every number is the pull request's.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
// Whether a fire is burning: none clears the gas.
uniform float active = 0.0;
// How many updates this frame draws the gas for.
uniform int steps;
// The update of the fire's own count this frame shows: its rounds play the updates up to the one after it, as what the look's
// code gives in a frame is what the frame's passes are drawn with.
uniform float age_seen = 0.0;
// The update the last step taken before this frame was shown on, whose pressure may still be to work out; less than any for none.
uniform float taken = -100.0;
// The next two steps of the gas to be taken, each its number, the update it is shown on, two or more after the step before it, its
// front and where its front was the step before, in cells; and the hit's reach across before it and at it, in pixels, and whether it is driven out. A step
// numbered less than nought is none.
uniform vec4 step_a = vec4(-1.0);
uniform vec4 sweep_a = vec4(0.0);
uniform vec4 step_b = vec4(-1.0);
uniform vec4 sweep_b = vec4(0.0);
// How far out the ball of energy the fire bursts from reached, in cells, and how far down the hit reaches for each pixel across.
uniform vec2 shape = vec2(18.0, 0.75);

// The rounds an update is drawn, and those a step takes.
const int ROUNDS = 6;
const int STEP_ROUNDS = 12;
const int GW = 256;
const int GH = 224;
const float CELL = 2.0;
const float BURST = 36.0;
const float MOST = 60.0;
const float THIN_FROM = 0.6;
const float CX = 128.0;
const float CY = 112.0;

// The pull request's ExplosionNoise on its plane at nought: a smooth value noise on a whole-number hash, from 0 to 1.
float hash(int x, int y) {
	uint h = uint(x) * 374761393u + uint(y) * 668265263u;
	h = (h ^ (h >> 13u)) * 1274126177u;
	return float(h ^ (h >> 16u)) / 4294967296.0;
}

float smooth_step(float t) {
	return t * t * (3.0 - 2.0 * t);
}

float noise(float x, float y) {
	float fx = floor(x);
	float fy = floor(y);
	int ix = int(fx);
	int iy = int(fy);
	float tx = smooth_step(x - fx);
	float ty = smooth_step(y - fy);
	float a = hash(ix, iy);
	float b = hash(ix + 1, iy);
	float c = hash(ix, iy + 1);
	float d = hash(ix + 1, iy + 1);
	float top = a + (b - a) * tx;
	float bottom = c + (d - c) * tx;
	return top + (bottom - top) * ty;
}

float fbm(float u, float v) {
	return noise(u / 16.0, v / 16.0) * 0.5 + noise(u / 8.0 + 17.3, v / 8.0 + 5.1) * 0.3 + noise(u / 4.0 + 31.7, v / 4.0 + 11.9) * 0.2;
}

// The cell at <cell> of the left half (the flow, smoke and heat) or of the right (the pressure and spreading), as last drawn.
vec4 state(ivec2 cell) {
	return texture(last, (vec2(cell) + 0.5) / vec2(float(GW * 2), float(GH)));
}

vec4 pressure(ivec2 cell) {
	return state(cell + ivec2(GW, 0));
}

// The flow, smoke and heat read between cells, as the pull request's Sample reads its fields, held within the grid.
vec4 sampled(float x, float y) {
	x = clamp(x, 0.0, float(GW) - 1.001);
	y = clamp(y, 0.0, float(GH) - 1.001);
	int x0 = int(x);
	int y0 = int(y);
	float fx = x - float(x0);
	float fy = y - float(y0);
	return (state(ivec2(x0, y0)) * (1.0 - fx) + state(ivec2(x0 + 1, y0)) * fx) * (1.0 - fy)
		+ (state(ivec2(x0, y0 + 1)) * (1.0 - fx) + state(ivec2(x0 + 1, y0 + 1)) * fx) * fy;
}

bool interior(ivec2 c) {
	return c.x >= 1 && c.x < GW - 1 && c.y >= 1 && c.y < GH - 1;
}

// How the flow turns at a cell, as the pull request's confining works it out: nought at the grid's edge.
float curl(ivec2 c) {
	if (!interior(c)) {
		return 0.0;
	}
	return (state(c + ivec2(1, 0)).y - state(c - ivec2(1, 0)).y - state(c + ivec2(0, 1)).x + state(c - ivec2(0, 1)).x) * 0.5;
}

// The step taken: the last step settled by its pressure, then driven out, carried along the hit's border, rising and cooling.
vec4 driven(ivec2 c, vec4 s, vec4 step, vec4 sweep) {
	float u = s.x;
	float v = s.y;
	float d = s.z;
	float t = s.w;
	if (interior(c)) {
		u -= (pressure(c + ivec2(1, 0)).x - pressure(c - ivec2(1, 0)).x) * 0.5;
		v -= (pressure(c + ivec2(0, 1)).x - pressure(c - ivec2(0, 1)).x) * 0.5;
	}
	float fa = step.x;
	float front = step.z;
	float prev = step.w;
	bool driving = sweep.z > 0.5;
	float x = float(c.x);
	float y = float(c.y);
	if (driving) {
		float ball = shape.x;
		float fade = max(0.4, 1.0 - fa / 40.0);
		float dx = x - CX;
		float dy = y - CY;
		float rr = sqrt(dx * dx + dy * dy * 16.0 / 9.0);
		float l = sqrt(dx * dx + dy * dy) + 1.0;
		if (rr >= prev * 0.9 - 2.0 && rr < front * 1.2) {
			float edge = front * (1.02 + 0.15 * fbm(atan(dy, dx) * 30.0, fa * 0.5));
			float n = fbm(x * 0.9 + fa * 2.0, y * 0.9) * 0.7 + fbm(x * 2.4 + fa * 3.0, y * 2.4) * 0.3;
			float outer = clamp((rr / MOST - THIN_FROM) / (1.0 - THIN_FROM), 0.0, 1.0);
			if (rr < edge && n >= 0.3 + 0.3 * outer) {
				float ring = min(1.0, clamp((n - 0.25) * 2.2, 0.15, 1.2)) * (1.0 - 0.6 * outer);
				u += (fbm(x * 0.7 + 500.0, y * 0.7) - 0.5) * 9.0;
				v += (fbm(x * 0.7 + 800.0, y * 0.7) - 0.5) * 9.0;
				t = max(t, ring * fade);
				d = max(d, ring * 0.5);
			}
		}
		if (fa < 3.0) {
			float core = exp(-(rr / (10.0 + ball)) * (rr / (10.0 + ball)));
			t = max(t, core);
			d = max(d, core * 0.4);
		}
		float outward = clamp(1.0 - abs(rr - front) / 8.0, 0.0, 1.0) * 0.4;
		u += dx / l * outward;
		v += dy / l * outward;
	}
	float from = sweep.x;
	float to = sweep.y;
	if (to > from) {
		float dx = abs(x - CX) * CELL;
		float dy = abs(y - CY) * CELL;
		float needs = max(dx, dy / shape.y);
		if (!(needs <= from - CELL || needs > to + CELL || sqrt(dx * dx + dy * dy * 16.0 / 9.0) < min(to, MOST * THIN_FROM * CELL))) {
			float n = fbm(x * 1.3 + fa * 2.0, y * 1.3);
			t = max(t, 0.12 + 0.3 * n * n);
			d = max(d, 0.08);
		}
	}
	v -= t * 0.12;
	t *= driving ? 0.93 : 0.925;
	return vec4(u, v, d, t);
}

// Its swirls kept from dying away: the flow pushed along how its turning grows, as hard as 1.5.
vec4 confined(ivec2 c, vec4 s) {
	if (c.x < 2 || c.x >= GW - 2 || c.y < 2 || c.y >= GH - 2) {
		return s;
	}
	float w = curl(c);
	float nx = (abs(curl(c + ivec2(1, 0))) - abs(curl(c - ivec2(1, 0)))) * 0.5;
	float ny = (abs(curl(c + ivec2(0, 1))) - abs(curl(c - ivec2(0, 1)))) * 0.5;
	float nl = sqrt(nx * nx + ny * ny) + 1e-5;
	return vec4(s.x + 1.5 * ny / nl * w, s.y - 1.5 * nx / nl * w, s.z, s.w);
}

// Everything carried along the flow, the flow held still at the grid's edge, and the smoke thinning once the fire dies.
vec4 advected(ivec2 c, vec4 s, float fa) {
	vec4 a = sampled(float(c.x) - s.x, float(c.y) - s.y);
	if (c.x == 0 || c.x == GW - 1 || c.y == 0 || c.y == GH - 1) {
		a.x = 0.0;
		a.y = 0.0;
	}
	if (fa > 24.0) {
		a.z *= 0.93;
	}
	return a;
}

// A round of the pressure: worked out from its neighbours' less how much the flow spreads there, nought at the grid's edge.
vec4 settled(ivec2 c, bool first) {
	if (!interior(c)) {
		return vec4(0.0);
	}
	float spread = first
		? (state(c + ivec2(1, 0)).x - state(c - ivec2(1, 0)).x + state(c + ivec2(0, 1)).y - state(c - ivec2(0, 1)).y) * 0.5
		: pressure(c).y;
	float p = (pressure(c - ivec2(1, 0)).x + pressure(c + ivec2(1, 0)).x + pressure(c - ivec2(0, 1)).x + pressure(c + ivec2(0, 1)).x - spread) * 0.25;
	return vec4(p, spread, 0.0, 0.0);
}

// Two rounds of the pressure in one: each neighbour as a round works it out from its own neighbours, this cell (<kept>) among them,
// nought where it lies at the grid's edge, and this cell from those.
vec4 settled_twice(ivec2 c, vec4 kept) {
	if (!interior(c)) {
		return vec4(0.0);
	}
	float up_left = pressure(c + ivec2(-1, -1)).x;
	float up_right = pressure(c + ivec2(1, -1)).x;
	float down_left = pressure(c + ivec2(-1, 1)).x;
	float down_right = pressure(c + ivec2(1, 1)).x;
	float around = 0.0;
	if (c.x > 1) {
		around += pressure(c - ivec2(2, 0)).x + kept.x + up_left + down_left - pressure(c - ivec2(1, 0)).y;
	}
	if (c.x < GW - 2) {
		around += pressure(c + ivec2(2, 0)).x + kept.x + up_right + down_right - pressure(c + ivec2(1, 0)).y;
	}
	if (c.y > 1) {
		around += pressure(c - ivec2(0, 2)).x + kept.x + up_left + up_right - pressure(c - ivec2(0, 1)).y;
	}
	if (c.y < GH - 2) {
		around += pressure(c + ivec2(0, 2)).x + kept.x + down_left + down_right - pressure(c + ivec2(0, 1)).y;
	}
	return vec4((around * 0.25 - kept.y) * 0.25, kept.y, 0.0, 0.0);
}

void fragment() {
	ivec2 at = ivec2(floor(UV * vec2(float(GW * 2), float(GH))));
	bool left = at.x < GW;
	ivec2 c = left ? at : at - ivec2(GW, 0);
	vec4 kept = state(at);
	if (active < 0.5) {
		COLOR = vec4(0.0);
	} else {
		float n = age_seen + 2.0 - float(steps - pass_round / ROUNDS);
		// The step under way, the last shown by this update, and how many of its rounds are drawn.
		bool takes_b = step_b.x >= 0.0 && n >= step_b.y;
		bool takes_a = step_a.x >= 0.0 && n >= step_a.y;
		float shown = takes_b ? step_b.y : takes_a ? step_a.y : taken;
		int stage = int(n - shown) * ROUNDS + pass_round % ROUNDS;
		COLOR = kept;
		if (stage < STEP_ROUNDS) {
			if (left && stage == 0) {
				COLOR = driven(c, kept, takes_b ? step_b : step_a, takes_b ? sweep_b : sweep_a);
			} else if (left && stage == 1) {
				COLOR = confined(c, kept);
			} else if (left && stage == 2) {
				COLOR = advected(c, kept, takes_b ? step_b.x : step_a.x);
			} else if (!left && stage >= 3) {
				COLOR = stage == 3 || stage == STEP_ROUNDS - 1 ? settled(c, stage == 3) : settled_twice(c, kept);
			}
		}
	}
}
