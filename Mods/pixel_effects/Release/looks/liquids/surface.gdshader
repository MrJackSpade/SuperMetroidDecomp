// The moving surface of the room's liquid, as benwolfram's pull request #5233 works it out on the computer (its WaterSurface),
// worked out here as a pass: a column for each pixel across the room, a cell each, its height over the liquid's rest in red and
// its height the update before in green. Its waves move as water's do, not as a taut string's: a column is pulled back by
// gravity through the eight columns either side of it (Tessendorf's iWave, in one dimension), so long waves run faster than
// short ones; fine ripples die sooner; in shallow liquid, with rock close under the surface, waves slow; and a column of rock
// where the surface rests holds still, waves turning back from it and from the room's edges. It is drawn once for each update
// of the look clock. The first round of a frame first stirs it as the look's code says that frame's bodies and drops stirred
// it: liquid pushed aside by a body going through it, raised beside it, and set moving where a splash's drops land or a head
// breaks out. With REDUCED MOTION it holds as it was. Every number is the pull request's.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

#include "look:solid"

uniform sampler2D last : filter_nearest, repeat_disable;
uniform int pass_round;
// The room's size, given to every look's shader: its columns are the first so many cells across.
uniform vec2 room_size;
// How far down the room the liquid rests, its tide left out, in whole pixels: where rock holds the surface still.
uniform float rest = 0.0;
// 1 with REDUCED MOTION: the surface holds as it was.
uniform float steady = 0.0;
// 1 on the room's first frame, before last has been drawn: ignores uninitialized render-target memory.
uniform float fresh = 1.0;
// The liquid's feel: how fast its waves run, how fast they die, how much faster its fine ripples die, and how hard it is drawn
// back level.
uniform float gravity = 0.2;
uniform float damping = 0.004;
uniform float viscosity = 0.08;
uniform float tension = 0.003;
// The pull: how strongly the column at each distance, from nought to eight, pulls on the column it is read for, as the look's
// code works it out.
uniform vec4 pull_a = vec4(0.0);
uniform vec4 pull_b = vec4(0.0);
uniform float pull_c = 0.0;
// What the bodies going through it pushed aside this frame, each: the columns it covers now and covered as the surface was last
// drawn (from, to, from then, to then), and how much of it lies under there, by how near the surface it is and how hard the
// liquid takes it, now and then, and where its feet are across: one for each body, so many as displaces says.
uniform float displaces = 0.0;
uniform vec4 displace0;
uniform vec4 displace1;
uniform vec4 displace2;
uniform vec4 displace3;
uniform vec4 displace4;
uniform vec4 displace5;
uniform vec4 displace6;
uniform vec4 displace7;
uniform vec4 displace8;
uniform vec4 displace9;
uniform vec4 displace10;
uniform vec4 displace11;
uniform vec4 displace12;
uniform vec4 displace13;
uniform vec4 displace14;
uniform vec4 displace15;
uniform vec4 displace16;
uniform vec4 displace17;
uniform vec4 displace18;
uniform vec4 displace19;
uniform vec4 displace20;
uniform vec4 displace21;
uniform vec4 displace22;
uniform vec4 displace23;
uniform vec4 displace24;
uniform vec4 displace25;
uniform vec4 displace26;
uniform vec4 displace27;
uniform vec4 displace28;
uniform vec4 displace29;
uniform vec4 displace30;
uniform vec4 displace31;
uniform vec4 displaced0;
uniform vec4 displaced1;
uniform vec4 displaced2;
uniform vec4 displaced3;
uniform vec4 displaced4;
uniform vec4 displaced5;
uniform vec4 displaced6;
uniform vec4 displaced7;
uniform vec4 displaced8;
uniform vec4 displaced9;
uniform vec4 displaced10;
uniform vec4 displaced11;
uniform vec4 displaced12;
uniform vec4 displaced13;
uniform vec4 displaced14;
uniform vec4 displaced15;
uniform vec4 displaced16;
uniform vec4 displaced17;
uniform vec4 displaced18;
uniform vec4 displaced19;
uniform vec4 displaced20;
uniform vec4 displaced21;
uniform vec4 displaced22;
uniform vec4 displaced23;
uniform vec4 displaced24;
uniform vec4 displaced25;
uniform vec4 displaced26;
uniform vec4 displaced27;
uniform vec4 displaced28;
uniform vec4 displaced29;
uniform vec4 displaced30;
uniform vec4 displaced31;
// Where the liquid was set moving this frame, each: across the room, how many pixels either side, and how fast upward (less than
// nought down). So many as pushes says.
uniform float pushes = 0.0;
uniform vec4 push0;
uniform vec4 push1;
uniform vec4 push2;
uniform vec4 push3;
uniform vec4 push4;
uniform vec4 push5;
uniform vec4 push6;
uniform vec4 push7;
uniform vec4 push8;
uniform vec4 push9;
uniform vec4 push10;
uniform vec4 push11;
uniform vec4 push12;
uniform vec4 push13;
uniform vec4 push14;
uniform vec4 push15;
uniform vec4 push16;
uniform vec4 push17;
uniform vec4 push18;
uniform vec4 push19;
uniform vec4 push20;
uniform vec4 push21;
uniform vec4 push22;
uniform vec4 push23;
uniform vec4 push24;
uniform vec4 push25;
uniform vec4 push26;
uniform vec4 push27;
uniform vec4 push28;
uniform vec4 push29;
uniform vec4 push30;
uniform vec4 push31;

// How many columns either side the pull of gravity reaches; the farthest the surface leans from its rest, in pixels; and how deep
// under the surface rock still slows waves, in pixels.
const int REACH = 8;
const float FARTHEST = 8.0;
const float SHALLOW = 12.0;
// How many pixels either side of a body what it pushes aside goes up.
const int EDGE = 5;

// Whether the room is solid in either of the two rows from y down at column x, as the pull request asks of its terrain.
bool solid(int x, float y) {
	return solid_tile_at(vec2(float(x) + 0.5, y + 0.5)) || solid_tile_at(vec2(float(x) + 0.5, y + 1.5));
}

// Whether column x is rock where the liquid rests.
bool rock(int x) {
	return solid(x, rest);
}

// How deep the open liquid is under column x, to a few pixels: deeper than a few times what slows waves is deep alike.
float depth_of(int x) {
	float down = 2.0;
	while (down < 48.0 && !solid(x, rest + down)) {
		down += 4.0;
	}
	return down;
}

// How strongly the column so many columns away pulls.
float pull(int n) {
	int d = abs(n);
	return d == 0 ? pull_a.x : d == 1 ? pull_a.y : d == 2 ? pull_a.z : d == 3 ? pull_a.w
		: d == 4 ? pull_b.x : d == 5 ? pull_b.y : d == 6 ? pull_b.z : d == 7 ? pull_b.w : pull_c;
}

// How many whole columns of from to before to lie left of feet: those a body pushes aside toward its left.
float left_of(float from, float to, float feet) {
	return clamp(ceil(feet - 0.5) - from, 0.0, max(to - from, 0.0));
}

// Hyperbolic tangent without exp(2*v) overflowing to inf/inf = NaN on 16-bit floats.
float safe_tanh(float v) {
	float e = exp(-2.0 * abs(v));
	return sign(v) * (1.0 - e) / (1.0 + e);
}

// Each body's span, under-surface push and each point set moving, asked for by its place in a loop and never by a local array,
// which Adreno drivers misread (#5741).
vec4 displace_at(int n) {
	switch (n) {
		case 0: return displace0;
		case 1: return displace1;
		case 2: return displace2;
		case 3: return displace3;
		case 4: return displace4;
		case 5: return displace5;
		case 6: return displace6;
		case 7: return displace7;
		case 8: return displace8;
		case 9: return displace9;
		case 10: return displace10;
		case 11: return displace11;
		case 12: return displace12;
		case 13: return displace13;
		case 14: return displace14;
		case 15: return displace15;
		case 16: return displace16;
		case 17: return displace17;
		case 18: return displace18;
		case 19: return displace19;
		case 20: return displace20;
		case 21: return displace21;
		case 22: return displace22;
		case 23: return displace23;
		case 24: return displace24;
		case 25: return displace25;
		case 26: return displace26;
		case 27: return displace27;
		case 28: return displace28;
		case 29: return displace29;
		case 30: return displace30;
		default: return displace31;
	}
}

vec4 displaced_at(int n) {
	switch (n) {
		case 0: return displaced0;
		case 1: return displaced1;
		case 2: return displaced2;
		case 3: return displaced3;
		case 4: return displaced4;
		case 5: return displaced5;
		case 6: return displaced6;
		case 7: return displaced7;
		case 8: return displaced8;
		case 9: return displaced9;
		case 10: return displaced10;
		case 11: return displaced11;
		case 12: return displaced12;
		case 13: return displaced13;
		case 14: return displaced14;
		case 15: return displaced15;
		case 16: return displaced16;
		case 17: return displaced17;
		case 18: return displaced18;
		case 19: return displaced19;
		case 20: return displaced20;
		case 21: return displaced21;
		case 22: return displaced22;
		case 23: return displaced23;
		case 24: return displaced24;
		case 25: return displaced25;
		case 26: return displaced26;
		case 27: return displaced27;
		case 28: return displaced28;
		case 29: return displaced29;
		case 30: return displaced30;
		default: return displaced31;
	}
}

vec4 push_at(int n) {
	switch (n) {
		case 0: return push0;
		case 1: return push1;
		case 2: return push2;
		case 3: return push3;
		case 4: return push4;
		case 5: return push5;
		case 6: return push6;
		case 7: return push7;
		case 8: return push8;
		case 9: return push9;
		case 10: return push10;
		case 11: return push11;
		case 12: return push12;
		case 13: return push13;
		case 14: return push14;
		case 15: return push15;
		case 16: return push16;
		case 17: return push17;
		case 18: return push18;
		case 19: return push19;
		case 20: return push20;
		case 21: return push21;
		case 22: return push22;
		case 23: return push23;
		case 24: return push24;
		case 25: return push25;
		case 26: return push26;
		case 27: return push27;
		case 28: return push28;
		case 29: return push29;
		case 30: return push30;
		default: return push31;
	}
}

// How much column x was raised this frame, and how much where it was the update before, as the pull request raises and pushes
// it: liquid moved there comes with half its moving.
vec2 stirred(int x) {
	vec2 by = vec2(0.0);
	float c = float(x);
	int bodies = int(round(displaces));
	for (int n = 0; n < 32; n++) {
		if (n >= bodies) {
			break;
		}
		vec4 s = displace_at(n);
		vec4 u = displaced_at(n);
		// More of it under the surface at a column pushes the liquid there down; less, and it flows back in.
		float pushed = (c >= s.x && c < s.y ? u.x : 0.0) - (c >= s.z && c < s.w ? u.y : 0.0);
		float raised = -pushed;
		// What leaves its columns goes up just past it on its side; what comes back, from there.
		float to_left = u.x * left_of(s.x, s.y, u.z) - u.y * left_of(s.z, s.w, u.z);
		float to_right = u.x * (s.y - s.x) - u.y * max(s.w - s.z, 0.0) - to_left;
		if (c >= s.x - float(EDGE) && c <= s.x - 1.0) {
			raised += to_left / float(EDGE);
		}
		if (c >= s.y && c <= s.y + float(EDGE) - 1.0) {
			raised += to_right / float(EDGE);
		}
		by += vec2(raised, raised * 0.5);
	}
	int moved = int(round(pushes));
	for (int n = 0; n < 32; n++) {
		if (n >= moved) {
			break;
		}
		vec4 p = push_at(n);
		if (c >= floor(p.x - p.y) && c <= ceil(p.x + p.y)) {
			// Its moving is how far it went since the update before: pushing it puts where it was behind it.
			float near = max(0.0, 1.0 - abs(c + 0.5 - p.x) / (p.y + 1.0));
			by.y -= p.z * near;
		}
	}
	return by;
}

// Keeps a surface height finite and within [-FARTHEST, FARTHEST], turning NaN, infinity or out-of-range values to rest without
// relying on isnan()/isinf(), which mobile GLES3 fast-math compilers can optimize away.
float clean(float v) {
	return v >= -FARTHEST && v <= FARTHEST ? v : 0.0;
}

// The height of column x and its height the update before, as this round begins: as last drawn, stirred on the frame's first.
vec2 column(int x) {
	vec2 at = fresh > 0.5 && pass_round == 0 ? vec2(0.0) : texelFetch(last, ivec2(x, 0), 0).rg;
	at = vec2(clean(at.x), clean(at.y));
	return pass_round == 0 ? at + stirred(x) : at;
}

void fragment() {
	int x = int(floor(FRAGCOORD.x));
	int width = int(room_size.x);
	if (x >= width || rock(x)) {
		COLOR = vec4(0.0, 0.0, 0.0, 1.0);
	} else if (steady > 0.5) {
		vec2 held = fresh > 0.5 && pass_round == 0 ? vec2(0.0) : texelFetch(last, ivec2(x, 0), 0).rg;
		COLOR = vec4(clean(held.x), clean(held.y), 0.0, 1.0);
	} else {
		// Read outward from the column; meeting rock or an edge, the reading turns back, as the wave does.
		vec2 own = column(x);
		float pulled = pull(0) * own.x;
		vec2 left = own;
		vec2 right = own;
		for (int side = -1; side <= 1; side += 2) {
			int at = x;
			int way = side;
			for (int n = 1; n <= REACH; n++) {
				int next = at + way;
				if (next < 0 || next >= width || rock(next)) {
					way = -way;
				} else {
					at = next;
				}
				vec2 col = column(at);
				pulled += pull(n) * col.x;
				if (n == 1) {
					if (side < 0) {
						left = col;
					} else {
						right = col;
					}
				}
			}
		}
		float moving = own.x - own.y;
		float fine = left.x - left.y + right.x - right.y - 2.0 * moving;
		// Shallow, the bottom drags on it, and a wave dies sooner.
		float slowed = safe_tanh(depth_of(x) / SHALLOW);
		float next = own.x + (1.0 - damping - 0.08 * (1.0 - slowed)) * moving - gravity * slowed * pulled + viscosity * fine - tension * own.x;
		float h = FARTHEST * safe_tanh(next / FARTHEST);
		float prev = clamp(own.x, -FARTHEST, FARTHEST);
		COLOR = vec4(clean(h), clean(prev), 0.0, 1.0);
	}
}
