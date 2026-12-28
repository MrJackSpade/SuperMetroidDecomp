// The water and the air in Maridia's glass tube as it bursts, as benwolfram's pull request #5266 works them out on the computer
// (its TubeFlow), worked out here as a pass: a small fluid simulation a pixel of the room a cell, 148 cells across the tube's
// inside and 131 down, from 52 rows over it to its floor, on a staggered grid. Its left part holds each cell's flow across (at
// its left side) and down (at its top), how much of it is air and how clouded its water is. Its right part holds two things
// apart: in red and green, two cells to a pixel, each cell's pressure in its left half and how much its flow spreads in its
// right half, four cells to a pixel there while its pressure is settled; in blue and alpha, a pixel a cell, how its flow
// turns, then what of its air and clouding is carried along before
// it is settled, and last what of its air drained. The row under them holds what air left the top of the water worked out this
// step and this frame. Until the tube bursts it holds the tube full of air under still water. On the update it bursts the glass
// gives way (TubeFlow.Break), from what the look's code hands it of the pull request's chance (the picture start). On each
// update after it takes the pull request's two steps of half an update, each in 38 rounds: carried along its flow and rising
// where it is air (round 0), its turning worked out (1) and kept up (2), how much it spreads worked out (3), its pressure
// settled in sixty sweeps, two to a round (4 to 33), its flow made to neither pile up nor thin out (34), its air and clouding
// carried along (35) and back (36), and a film of air too thin for the grid let go and air held against the walls
// let slip off them (37); after the last, from 70 updates after the burst, the last of the air drained. From 96 updates after
// the burst, when the water has come, it is left as it is. Every number is the pull request's but how far down
// it goes, sixteen rows more, to the bottom of the tube's floor and of the pipes' flared ends, and how the sea wells up there. Its pressure is settled red and
// black, each sweep all the cells of one colour and then the other, where the pull request settles them one after another. A
// round settles two sweeps: each of its pixels takes the cells about it that its own four follow from, four away at the most,
// and settles them itself. Those rounds hold four cells to a pixel, for half the pixels, as neither the turning nor what is
// carried along is kept through them.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
uniform int steps;
// The update of the look clock the last update the pass is drawn for was, and the update the tube burst on; less than nought
// before it bursts.
uniform float updates_to = 0.0;
uniform float burst_at = -1.0;
// What the look's code hands it of the pull request's chance: how hard the water over the tube is pushed down at each column,
// and each cell of its ends and floor left part water.
uniform sampler2D start : filter_nearest, repeat_disable;

const int W = 148;
const int H = 131;
// How many rows over the tube are open water, open at their sides too.
const int OPEN = 52;
const int ROUNDS = 38;
// The first round that settles the pressure, how many sweeps of all the cells each does, and the first round after them.
const int SETTLES = 4;
// Settled below is written out for two: another number takes another settled.
const int SWEEPS = 2;
const int SETTLED = SETTLES + 60 / SWEEPS;
const float DT = 0.5;
const float SWIRL = 0.3;
const float OVER = 1.8;
// How fast the sea under the tube wells up through its floor at the most, in pixels an update, and for how many updates; and how
// many rows of it are up already as the tube bursts.
const float WELLS = 1.1;
const float WELLS_FOR = 30.0;
const float WELLED = 7.0;
// When the last of the air must be leaving, and when the water has come and is clear, in updates after the burst.
const float FILLED_BY = 70.0;
const float CLEAR_BY = 96.0;

// The left part, a cell a texel: its flow across at its left side, its flow down at its top, its air and its clouding.
vec4 a_at(int i, int j) {
	return texelFetch(last, ivec2(i, j), 0);
}

// The right part: a cell's turning, or its air, in blue, and its clouding in alpha, carried along.
vec4 b_at(int i, int j) {
	return texelFetch(last, ivec2(W + 1 + i, j), 0);
}

float u_at(int i, int j) {
	return a_at(clamp(i, 0, W), clamp(j, 0, H - 1)).r;
}

float v_at(int i, int j) {
	return a_at(clamp(i, 0, W - 1), clamp(j, 0, H)).g;
}

// How hard the sea under the tube wells up at a column of its floor, some updates after the burst, about one at the most: in
// heaps of uneven width that wander along it, sinking back between them (less than nought), so that it stays about as high. The pull request's floor is a wall, and the water on it lay ruled flat.
float welling(int i, float since) {
	float x = float(i) + 0.5;
	return max(-0.45, 0.05 + 0.5 * sin(x * 0.13 + 0.6 + since * 0.05) + 0.4 * sin(x * 0.31 + 4.0 - since * 0.08));
}

// How fast it comes up through the floor, dying away as the glass's burst does.
float welling_speed(int i, float since) {
	return WELLS * welling(i, since) * clamp(1.0 - since / WELLS_FOR, 0.0, 1.0);
}

// A cell's air (which 0) or clouding (1), or what was carried along of them (2, 3); above the top, beside the open rows and
// under the floor is water, clear.
float field(int which, int i, int j) {
	if (j < 0 || j >= H || ((i < 0 || i >= W) && j < OPEN)) {
		return 0.0;
	}
	ivec2 c = ivec2(clamp(i, 0, W - 1), j);
	return which == 0 ? a_at(c.x, c.y).b : which == 1 ? a_at(c.x, c.y).a : which == 2 ? b_at(c.x, c.y).b : b_at(c.x, c.y).a;
}

float scalar(int which, float x, float y) {
	x -= 0.5;
	y -= 0.5;
	int i = int(floor(x));
	int j = int(floor(y));
	float s = x - float(i);
	float t = y - float(j);
	return mix(mix(field(which, i, j), field(which, i + 1, j), s), mix(field(which, i, j + 1), field(which, i + 1, j + 1), s), t);
}

float sample_u(float x, float y) {
	y -= 0.5;
	int i = int(floor(x));
	int j = int(floor(y));
	float s = x - float(i);
	float t = y - float(j);
	return mix(mix(u_at(i, j), u_at(i + 1, j), s), mix(u_at(i, j + 1), u_at(i + 1, j + 1), s), t);
}

float sample_v(float x, float y) {
	x -= 0.5;
	int i = int(floor(x));
	int j = int(floor(y));
	float s = x - float(i);
	float t = y - float(j);
	return mix(mix(v_at(i, j), v_at(i + 1, j), s), mix(v_at(i, j + 1), v_at(i + 1, j + 1), s), t);
}

vec2 flow_at(float x, float y) {
	return vec2(sample_u(x, y), sample_v(x, y));
}

// A number the look's code put in two channels of a pixel of start, 0 to 1.
float wide(vec4 c) {
	return (round(c.r * 255.0) * 256.0 + round(c.g * 255.0)) / 65535.0;
}

// The tube as it stands, full of air under still water: or as the glass gives way, the water over it pushed down unevenly and
// its ends and floor left part water.
vec4 standing(int i, int j, bool breaks) {
	float u = 0.0;
	float v = 0.0;
	float air = i < W && j >= OPEN && j < H ? 1.0 : 0.0;
	if (breaks && i < W) {
		float middle = sin(3.14159265 * (float(i) + 0.5) / float(W));
		float push = wide(texelFetch(start, ivec2(i, 0), 0)) * 4.0 - 2.0;
		if (j >= OPEN && j < H) {
			v -= 1.6 * middle;
		}
		if (j >= OPEN - 4 && j < OPEN + 8) {
			v += 2.2 * push * (1.0 - abs(float(j - OPEN)) / 8.0);
		}
		if (j == OPEN && push > 0.3) {
			air = 0.3;
		}
		if (j >= OPEN && j < H) {
			int from_end = min(i, W - 1 - i);
			int from_floor = H - 1 - j;
			vec4 left = from_floor < 3 ? texelFetch(start, ivec2(i, 1 + (2 - from_floor)), 0)
				: from_end < 4 ? texelFetch(start, ivec2(j - OPEN, 4 + (i < 4 ? i : i - W + 8)), 0) : vec4(0.0);
			if (left.b > 0.5) {
				air = wide(left) * 0.5;
			}
			if (float(from_floor) < WELLED * welling(i, 0.0)) {
				air = 0.0;
			}
			if (from_end < 6) {
				v += 1.4 * (1.0 - float(from_end) / 6.0);
			}
		}
	}
	return vec4(u, v, air, 0.0);
}

// Round 0: the flow carried along itself, held still at the walls, welling up at the floor, and pushed up where it is air.
vec4 advected_flow(int i, int j, vec4 kept, float buoyancy, float since) {
	float u = 0.0;
	if (j < H) {
		if (!((i == 0 || i == W) && j >= OPEN)) {
			float x = float(i);
			float y = float(j) + 0.5;
			float vx = u_at(i, j);
			float vy = sample_v(x, y);
			u = sample_u(x - DT * vx, y - DT * vy);
		}
	}
	float v = 0.0;
	if (i < W && j < H) {
		float x = float(i) + 0.5;
		float y = float(j);
		float vx = sample_u(x, y);
		float vy = v_at(i, j);
		v = sample_v(x - DT * vx, y - DT * vy);
		v -= DT * buoyancy * 0.5 * (field(0, i, j - 1) + field(0, i, j));
	} else if (i < W) {
		v = -welling_speed(i, since);
	}
	return vec4(u, v, kept.b, kept.a);
}

float cell_u(int i, int j) {
	return 0.5 * (u_at(i, j) + u_at(i + 1, j));
}

float cell_v(int i, int j) {
	return 0.5 * (v_at(i, j) + v_at(i, j + 1));
}

// Round 1: how the flow turns at a cell.
float curl_of(int i, int j) {
	float vr = cell_v(min(W - 1, i + 1), j);
	float vl = cell_v(max(0, i - 1), j);
	float ud = cell_u(i, min(H - 1, j + 1));
	float uu = cell_u(i, max(0, j - 1));
	return (vr - vl) * 0.5 - (ud - uu) * 0.5;
}

float curl_at(int i, int j) {
	return b_at(i, j).b;
}

// What keeps a cell's turning up, across and down: none at the grid's edge.
vec2 swirl_force(int i, int j) {
	if (i < 1 || i >= W - 1 || j < 1 || j >= H - 1) {
		return vec2(0.0);
	}
	float nx = (abs(curl_at(i + 1, j)) - abs(curl_at(i - 1, j))) * 0.5;
	float ny = (abs(curl_at(i, j + 1)) - abs(curl_at(i, j - 1))) * 0.5;
	float l = sqrt(nx * nx + ny * ny) + 1e-5;
	float w = curl_at(i, j);
	return vec2(SWIRL * ny / l * w, -SWIRL * nx / l * w);
}

// Round 2: the flow pushed by what keeps its turning up.
vec4 swirled(int i, int j, vec4 kept) {
	float u = kept.r;
	float v = kept.g;
	if (i >= 1 && i < W && j < H) {
		u += DT * 0.5 * (swirl_force(i - 1, j).x + swirl_force(i, j).x);
	}
	if (j >= 1 && j < H && i < W) {
		v += DT * 0.5 * (swirl_force(i, j - 1).y + swirl_force(i, j).y);
	}
	return vec4(u, v, kept.b, kept.a);
}

// How much the flow spreads at a cell.
float spread(int i, int j) {
	return a_at(i + 1, j).r - a_at(i, j).r + a_at(i, j + 1).g - a_at(i, j).g;
}

// A cell's pressure: two cells to a pixel, the even one in red; or, once a round has settled it and until it is used, four to a pixel, two
// of a row in red and green and the two under them in blue and alpha, which hold nothing in those rounds.
float pressure(int i, int j) {
	int from = j % 2 * 2 + i % 2;
	return b_at(i / 2, j / 2)[from];
}

// The pressure of the four cells of pixel (i, j) as it was last settled; none off the grid.
vec4 four_at(int i, int j, bool first) {
	if (i < 0 || i >= W / 2 || j < 0 || j * 2 >= H) {
		return vec4(0.0);
	}
	return first ? vec4(b_at(i, j * 2).rg, j * 2 + 1 < H ? b_at(i, j * 2 + 1).rg : vec2(0.0)) : b_at(i, j);
}

// How much the flow spreads at the four cells of pixel (i, j).
vec4 spreads_at(int i, int j) {
	return b_at(W / 2 + clamp(i, 0, W / 2 - 1), clamp(j, 0, H / 2));
}

// The open top's water is at no pressure, and the open rows' sides; the floor is a wall, and the ends below the open rows.
// How much of what comes to each of the four cells of pixel (i, j) it takes as it is settled: as much less as it has fewer
// walls about it, and none off the grid.
vec4 takes(int i, int j) {
	if (i < 0 || i >= W / 2 || j < 0 || j * 2 >= H) {
		return vec4(0.0);
	}
	bool open = j * 2 < OPEN;
	float left = i > 0 || open ? 1.0 : 0.0;
	float right = i < W / 2 - 1 || open ? 1.0 : 0.0;
	return j * 2 < H - 1 ? OVER / vec4(3.0 + left, 3.0 + right, 3.0 + left, 3.0 + right) : vec4(OVER / vec2(2.0 + left, 2.0 + right), 0.0, 0.0);
}

// The four cells of a pixel after one sweep more, from its own and those of the pixels about it (left, right, up, down, up and
// right, down and left), how much the flow spreads at them and how much they take. The red cells, a pixel's red and alpha, are
// settled first, those of the pixels beside it that its own black ones take among them, and the black, its green and blue, from those.
vec4 swept(vec4 q, vec4 l, vec4 r, vec4 u, vec4 d, vec4 ur, vec4 dl, vec4 sq, vec4 sl, vec4 sr, vec4 su, vec4 sd, vec4 tq, vec4 tl, vec4 tr, vec4 tu, vec4 td) {
	q.ra = (1.0 - OVER) * q.ra + tq.ra * (vec2(l.g + u.b, r.b + d.g) + q.g + q.b - sq.ra);
	float right = (1.0 - OVER) * r.r + tr.r * (q.g + r.g + ur.b + r.b - sr.r);
	float up = (1.0 - OVER) * u.a + tu.a * (u.b + ur.b + u.g + q.g - su.a);
	float left = (1.0 - OVER) * l.a + tl.a * (l.b + q.b + l.g + dl.g - sl.a);
	float down = (1.0 - OVER) * d.r + td.r * (dl.g + d.g + q.b + d.b - sd.r);
	q.gb = (1.0 - OVER) * q.gb + tq.gb * (vec2(right + up, left + down) + q.r + q.a - sq.gb);
	return q;
}

// The pressure of the four cells of pixel (i, j) after SWEEPS sweeps, two: its own and the six about it swept once, from these,
// numbered as they lie, 9 its own, and it from those. Each is written out, as phones' graphics cards (the Adreno) are many times slower at an array:
// one here held up play for a second at a time on them.
//          0  1  2
//       3  4  5  6
//    7  8  9 10 11
//   12 13 14 15
//   16 17 18
vec4 settled(int i, int j, bool first) {
	vec4 q0 = four_at(i, j - 2, first);
	vec4 q1 = four_at(i + 1, j - 2, first);
	vec4 q2 = four_at(i + 2, j - 2, first);
	vec4 q3 = four_at(i - 1, j - 1, first);
	vec4 q4 = four_at(i, j - 1, first);
	vec4 q5 = four_at(i + 1, j - 1, first);
	vec4 q6 = four_at(i + 2, j - 1, first);
	vec4 q7 = four_at(i - 2, j, first);
	vec4 q8 = four_at(i - 1, j, first);
	vec4 q9 = four_at(i, j, first);
	vec4 q10 = four_at(i + 1, j, first);
	vec4 q11 = four_at(i + 2, j, first);
	vec4 q12 = four_at(i - 2, j + 1, first);
	vec4 q13 = four_at(i - 1, j + 1, first);
	vec4 q14 = four_at(i, j + 1, first);
	vec4 q15 = four_at(i + 1, j + 1, first);
	vec4 q16 = four_at(i - 2, j + 2, first);
	vec4 q17 = four_at(i - 1, j + 2, first);
	vec4 q18 = four_at(i, j + 2, first);
	vec4 s0 = spreads_at(i, j - 2);
	vec4 s1 = spreads_at(i + 1, j - 2);
	vec4 s3 = spreads_at(i - 1, j - 1);
	vec4 s4 = spreads_at(i, j - 1);
	vec4 s5 = spreads_at(i + 1, j - 1);
	vec4 s6 = spreads_at(i + 2, j - 1);
	vec4 s7 = spreads_at(i - 2, j);
	vec4 s8 = spreads_at(i - 1, j);
	vec4 s9 = spreads_at(i, j);
	vec4 s10 = spreads_at(i + 1, j);
	vec4 s11 = spreads_at(i + 2, j);
	vec4 s12 = spreads_at(i - 2, j + 1);
	vec4 s13 = spreads_at(i - 1, j + 1);
	vec4 s14 = spreads_at(i, j + 1);
	vec4 s15 = spreads_at(i + 1, j + 1);
	vec4 s17 = spreads_at(i - 1, j + 2);
	vec4 s18 = spreads_at(i, j + 2);
	vec4 t0 = takes(i, j - 2);
	vec4 t1 = takes(i + 1, j - 2);
	vec4 t3 = takes(i - 1, j - 1);
	vec4 t4 = takes(i, j - 1);
	vec4 t5 = takes(i + 1, j - 1);
	vec4 t6 = takes(i + 2, j - 1);
	vec4 t7 = takes(i - 2, j);
	vec4 t8 = takes(i - 1, j);
	vec4 t9 = takes(i, j);
	vec4 t10 = takes(i + 1, j);
	vec4 t11 = takes(i + 2, j);
	vec4 t12 = takes(i - 2, j + 1);
	vec4 t13 = takes(i - 1, j + 1);
	vec4 t14 = takes(i, j + 1);
	vec4 t15 = takes(i + 1, j + 1);
	vec4 t17 = takes(i - 1, j + 2);
	vec4 t18 = takes(i, j + 2);
	vec4 n9 = swept(q9, q8, q10, q4, q14, q5, q13, s9, s8, s10, s4, s14, t9, t8, t10, t4, t14);
	vec4 n8 = swept(q8, q7, q9, q3, q13, q4, q12, s8, s7, s9, s3, s13, t8, t7, t9, t3, t13);
	vec4 n10 = swept(q10, q9, q11, q5, q15, q6, q14, s10, s9, s11, s5, s15, t10, t9, t11, t5, t15);
	vec4 n4 = swept(q4, q3, q5, q0, q9, q1, q8, s4, s3, s5, s0, s9, t4, t3, t5, t0, t9);
	vec4 n14 = swept(q14, q13, q15, q9, q18, q10, q17, s14, s13, s15, s9, s18, t14, t13, t15, t9, t18);
	vec4 n5 = swept(q5, q4, q6, q1, q10, q2, q9, s5, s4, s6, s1, s10, t5, t4, t6, t1, t10);
	vec4 n13 = swept(q13, q12, q14, q8, q17, q9, q16, s13, s12, s14, s8, s17, t13, t12, t14, t8, t17);
	return swept(n9, n8, n10, n4, n14, n5, n13, s9, s8, s10, s4, s14, t9, t8, t10, t4, t14);
}

// Round 34: the flow less how its pressure pushes, so that it neither piles up nor thins out.
vec4 projected(int i, int j, vec4 kept) {
	float u = kept.r;
	float v = kept.g;
	if (j < H) {
		if (i >= 1 && i < W) {
			u -= pressure(i, j) - pressure(i - 1, j);
		} else if (j < OPEN && i == 0) {
			u -= pressure(0, j);
		} else if (j < OPEN && i == W) {
			u += pressure(W - 1, j);
		}
		if (i < W) {
			v -= pressure(i, j) - (j > 0 ? pressure(i, j - 1) : 0.0);
		}
	}
	return vec4(u, v, kept.b, kept.a);
}

// Round 35: a cell's air and clouding carried along its flow.
vec4 carried(int i, int j, vec4 kept) {
	float x = float(i) + 0.5;
	float y = float(j) + 0.5;
	vec2 v = flow_at(x, y);
	return vec4(kept.r, kept.g, scalar(0, x - DT * v.x, y - DT * v.y), scalar(1, x - DT * v.x, y - DT * v.y));
}

// How much of a cell's air near the top of what is worked out breaks up into bubbles each step.
float broken_up(int j) {
	return j < 10 ? 0.3 * DT * float(10 - j) / 10.0 : 0.0;
}

// Round 36: carried there and back again, so the edge between water and air stays sharp; held between its neighbours'; pulled
// back toward water or air; clouded where it churns; and near the top, broken up.
vec4 sharpened(int i, int j, vec4 kept) {
	float x = float(i) + 0.5;
	float y = float(j) + 0.5;
	vec2 v = flow_at(x, y);
	float back = scalar(2, x + DT * v.x, y + DT * v.y);
	float a = b_at(i, j).b + 0.5 * (kept.b - back);
	float bx = x - DT * v.x - 0.5;
	float by = y - DT * v.y - 0.5;
	int fi = int(floor(bx));
	int fj = int(floor(by));
	float lo = min(min(field(0, fi, fj), field(0, fi + 1, fj)), min(field(0, fi, fj + 1), field(0, fi + 1, fj + 1)));
	float hi = max(max(field(0, fi, fj), field(0, fi + 1, fj)), max(field(0, fi, fj + 1), field(0, fi + 1, fj + 1)));
	a = clamp(a, lo, hi);
	a = clamp(a + 0.25 * DT * a * (1.0 - a) * (a - 0.5) * 4.0, 0.0, 1.0);
	float churn = 4.0 * a * (1.0 - a) * min(1.0, length(v));
	float cloud = clamp(b_at(i, j).a * (1.0 - 0.01 * DT) + churn * 1.5 * DT, 0.0, 1.0);
	a -= a * broken_up(j);
	return vec4(kept.r, kept.g, a, cloud);
}

// Round 37: a film of air under water three cells deep or less, not at the top, rises at once.
float thinned(int i, int j, float air) {
	if (air < 0.5) {
		return air;
	}
	int up = 0;
	while (up < 4 && j - up - 1 >= 0 && a_at(i, j - up - 1).b >= 0.5) {
		up++;
	}
	int down = 0;
	while (down < 4 && j + down + 1 < H && a_at(i, j + down + 1).b >= 0.5) {
		down++;
	}
	return up + down + 1 <= 3 && j - up > 0 ? air * (1.0 - 0.35 * DT) : air;
}

// Round 37 too, after that: air held still against the walls slips off them once the water beside it has come.
float slipped(int i, int j) {
	float air = thinned(i, j, a_at(i, j).b);
	int inward = j < OPEN ? -1 : i == 0 ? 1 : i == W - 1 ? W - 2 : -1;
	if (inward >= 0 && thinned(inward, j, a_at(inward, j).b) < 0.5) {
		air *= 1.0 - 0.4 * DT;
	}
	if (j == H - 1 && thinned(i, j - 1, a_at(i, j - 1).b) < 0.5) {
		air *= 1.0 - 0.4 * DT;
	}
	return air;
}

// How much of a cell's air drains away on an update since the burst.
float drained(float since) {
	float k = clamp((since - FILLED_BY) / (CLEAR_BY - 4.0 - FILLED_BY), 0.0, 1.0);
	return since >= CLEAR_BY - 4.0 ? 1.0 : 0.03 + 0.25 * k * k;
}

void fragment() {
	ivec2 at = ivec2(floor(UV * vec2(textureSize(last, 0))));
	bool right = at.x > W;
	int i = right ? at.x - W - 1 : at.x;
	int j = at.y;
	// The row under the rest: what air left the top this step (red) and this frame (green).
	bool out_row = !right && j == H + 1;
	vec4 kept = texelFetch(last, at, 0);
	int update = pass_round / (ROUNDS * 2);
	int stage = pass_round % ROUNDS;
	bool second = pass_round % (ROUNDS * 2) >= ROUNDS;
	float since = burst_at < 0.0 ? -1.0 : updates_to - float(steps - 1 - update) - burst_at;
	COLOR = kept;
	if (since <= 0.0) {
		// Standing, or giving way: drawn afresh on the first round of the update.
		if (pass_round % (ROUNDS * 2) == 0) {
			COLOR = right || out_row ? vec4(0.0) : standing(i, j, since == 0.0);
		}
	} else if (since <= CLEAR_BY) {
		float buoyancy = min(1.6, 0.5 + 0.035 * max(0.0, since - 35.0));
		if (out_row) {
			if (stage == 0 && pass_round == 0) {
				COLOR = vec4(kept.r, 0.0, 0.0, 0.0);
			}
			if (stage == SETTLED && i < W) {
				float v = a_at(i, 0).g - pressure(i, 0);
				COLOR.r = a_at(i, 0).b * max(0.0, -v) * DT;
			} else if (stage == SETTLED + 3) {
				for (int row = 0; row < 10 && i < W; row++) {
					float share = broken_up(row);
					COLOR.r += a_at(i, row).b * share / (1.0 - share);
				}
				COLOR.g += COLOR.r;
			}
		} else if (!right && j <= H) {
			if (stage == 0) {
				COLOR = advected_flow(i, j, kept, buoyancy, since);
			} else if (stage == 2) {
				COLOR = swirled(i, j, kept);
			} else if (stage == SETTLED) {
				COLOR = projected(i, j, kept);
			} else if (i < W && j < H) {
				if (stage == SETTLED + 2) {
					COLOR = sharpened(i, j, kept);
				} else if (stage == SETTLED + 3) {
					float air = slipped(i, j);
					if (second && since > FILLED_BY && air >= 0.02) {
						air -= air * drained(since);
					}
					COLOR.b = air;
				}
			}
		} else if (right && i < W && j < H) {
			if (stage == 1) {
				COLOR.b = curl_of(i, j);
			} else if (stage == SETTLES - 1 && i >= W / 2) {
				if (j * 2 < H) {
					int first = (i - W / 2) * 2;
					COLOR = vec4(spread(first, j * 2), spread(first + 1, j * 2), spread(first, j * 2 + 1), spread(first + 1, j * 2 + 1));
				}
			} else if (stage >= SETTLES && stage < SETTLED && i < W / 2) {
				if (j * 2 < H) {
					COLOR = settled(i, j, stage == SETTLES);
				}
			} else if (stage == SETTLED && i < W / 2) {
				// Two cells to a pixel again, as the next step begins from them.
				COLOR.rg = vec2(pressure(i * 2, j), pressure(i * 2 + 1, j));
			} else if (stage == SETTLED + 1) {
				COLOR = carried(i, j, kept);
			} else if (stage == SETTLED + 3) {
				// What drained of its air on the update, for the bubbles it leaves as.
				float air = slipped(i, j);
				COLOR.b = second && since > FILLED_BY && air >= 0.02 ? air * drained(since) : 0.0;
			}
		}
	}
}
