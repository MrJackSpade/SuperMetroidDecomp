// The water and the air in Maridia's glass tube as it bursts, as benwolfram's pull request #5266 works them out on the computer
// (its TubeFlow), worked out here as a pass: a small fluid simulation a pixel of the room a cell, 148 cells across the tube's
// inside and 115 down, from 52 rows over it to its floor, on a staggered grid. Its left part holds each cell's flow across (at
// its left side) and down (at its top), how much of it is air and how clouded its water is; its right part each cell's
// pressure, how its flow turns, and what of its air and clouding is carried along before it is settled; the row under them,
// what air left the top of the water worked out this step and this frame. Until the tube bursts it holds the tube full of air
// under still water. On the update it bursts the glass gives way (TubeFlow.Break), from what the look's code hands it of the
// pull request's chance (the picture start). On each update after it takes the pull request's two steps of half an update,
// each in 68 rounds: carried along its flow and rising where it is air (round 0), its turning worked out (1) and kept up (2),
// its pressure settled in sixty rounds (3 to 62), its flow made to neither pile up nor thin out (63), its air and clouding
// carried along and back (64, 65), a film of air too thin for the grid let go (66), and air held against the walls let slip
// off them (67); after the last, from 70 updates after the burst, the last of the air drained. From 96 updates after the
// burst, when the water has come, it is left as it is. Every number is the pull request's. Its pressure is settled red and
// black, each round all the cells of one colour and then the other, where the pull request settles them one after another.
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
const int H = 115;
// How many rows over the tube are open water, open at their sides too.
const int OPEN = 52;
const int ROUNDS = 68;
const float DT = 0.5;
const float SWIRL = 0.3;
const float OVER = 1.8;
// When the last of the air must be leaving, and when the water has come and is clear, in updates after the burst.
const float FILLED_BY = 70.0;
const float CLEAR_BY = 96.0;

// The left part, a cell a texel: its flow across at its left side, its flow down at its top, its air and its clouding.
vec4 a_at(int i, int j) {
	return texelFetch(last, ivec2(i, j), 0);
}

// The right part: its pressure, how its flow turns, and its air and clouding carried along.
vec4 b_at(int i, int j) {
	return texelFetch(last, ivec2(W + 1 + i, j), 0);
}

float u_at(int i, int j) {
	return a_at(clamp(i, 0, W), clamp(j, 0, H - 1)).r;
}

float v_at(int i, int j) {
	return a_at(clamp(i, 0, W - 1), clamp(j, 0, H)).g;
}

// A cell's air (which 0) or clouding (1), or what was carried along of them (2, 3); above the top, and beside the open rows, is
// water, clear.
float field(int which, int i, int j) {
	if (j < 0 || ((i < 0 || i >= W) && j < OPEN)) {
		return 0.0;
	}
	ivec2 c = ivec2(clamp(i, 0, W - 1), min(j, H - 1));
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
			if (from_end < 6) {
				v += 1.4 * (1.0 - float(from_end) / 6.0);
			}
		}
	}
	return vec4(u, v, air, 0.0);
}

// Round 0: the flow carried along itself, held still at the walls, and pushed up where it is air.
vec4 advected_flow(int i, int j, vec4 kept, float buoyancy) {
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
	return b_at(i, j).g;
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

float pressure(int i, int j) {
	return b_at(i, j).r;
}

// A cell's pressure settled from its neighbours': the open top's water at no pressure, or the cell above; the open rows' sides
// at no pressure; the floor a wall.
float settled_red(int i, int j) {
	float sum = 0.0;
	float n = 1.0;
	if (j > 0) {
		sum += pressure(i, j - 1);
	}
	if (i > 0) {
		sum += pressure(i - 1, j);
	}
	if (i > 0 || j < OPEN) {
		n += 1.0;
	}
	if (i < W - 1) {
		sum += pressure(i + 1, j);
	}
	if (i < W - 1 || j < OPEN) {
		n += 1.0;
	}
	if (j < H - 1) {
		sum += pressure(i, j + 1);
		n += 1.0;
	}
	return (1.0 - OVER) * pressure(i, j) + OVER * (sum - spread(i, j)) / n;
}

// A black cell, settled from its red neighbours as they were just settled.
float settled_black(int i, int j) {
	float sum = 0.0;
	float n = 1.0;
	if (j > 0) {
		sum += settled_red(i, j - 1);
	}
	if (i > 0) {
		sum += settled_red(i - 1, j);
	}
	if (i > 0 || j < OPEN) {
		n += 1.0;
	}
	if (i < W - 1) {
		sum += settled_red(i + 1, j);
	}
	if (i < W - 1 || j < OPEN) {
		n += 1.0;
	}
	if (j < H - 1) {
		sum += settled_red(i, j + 1);
		n += 1.0;
	}
	return (1.0 - OVER) * pressure(i, j) + OVER * (sum - spread(i, j)) / n;
}

// Round 63: the flow less how its pressure pushes, so that it neither piles up nor thins out.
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

// Round 64: a cell's air and clouding carried along its flow.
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

// Round 65: carried there and back again, so the edge between water and air stays sharp; held between its neighbours'; pulled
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

// Round 66: a film of air under water three cells deep or less, not at the top, rises at once.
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

// Round 67: air held still against the walls slips off them once the water beside it has come.
float slipped(int i, int j, float air) {
	int inward = j < OPEN ? -1 : i == 0 ? 1 : i == W - 1 ? W - 2 : -1;
	if (inward >= 0 && a_at(inward, j).b < 0.5) {
		air *= 1.0 - 0.4 * DT;
	}
	if (j == H - 1 && a_at(i, j - 1).b < 0.5) {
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
			if (stage == 63 && i < W) {
				float v = a_at(i, 0).g - pressure(i, 0);
				COLOR.r = a_at(i, 0).b * max(0.0, -v) * DT;
			} else if (stage == 66 && i < W) {
				for (int row = 0; row < 10; row++) {
					float share = broken_up(row);
					COLOR.r += a_at(i, row).b * share / (1.0 - share);
				}
			} else if (stage == 67) {
				COLOR.g += kept.r;
			}
		} else if (!right && j <= H) {
			if (stage == 0) {
				COLOR = advected_flow(i, j, kept, buoyancy);
			} else if (stage == 2) {
				COLOR = swirled(i, j, kept);
			} else if (stage == 63) {
				COLOR = projected(i, j, kept);
			} else if (i < W && j < H) {
				if (stage == 65) {
					COLOR = sharpened(i, j, kept);
				} else if (stage == 66) {
					COLOR.b = thinned(i, j, kept.b);
				} else if (stage == 67) {
					float air = slipped(i, j, kept.b);
					if (second && since > FILLED_BY && air >= 0.02) {
						air -= air * drained(since);
					}
					COLOR.b = air;
				}
			}
		} else if (right && i < W && j < H) {
			if (stage == 1) {
				COLOR.g = curl_of(i, j);
			} else if (stage >= 3 && stage <= 62) {
				COLOR.r = (i + j) % 2 == 0 ? settled_red(i, j) : settled_black(i, j);
			} else if (stage == 64) {
				COLOR = carried(i, j, kept);
			} else if (stage == 67) {
				// What drained of its air on the update, for the bubbles it leaves as.
				float air = slipped(i, j, a_at(i, j).b);
				COLOR.b = second && since > FILLED_BY && air >= 0.02 ? air * drained(since) : 0.0;
			}
		}
	}
}
