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

// How much column x was raised this frame, and how much where it was the update before, as the pull request raises and pushes
// it: liquid moved there comes with half its moving.
vec2 stirred(int x) {
	vec2 by = vec2(0.0);
	float c = float(x);
	vec4 spans[32] = vec4[32](displace0, displace1, displace2, displace3, displace4, displace5, displace6, displace7, displace8, displace9, displace10, displace11, displace12, displace13, displace14, displace15, displace16, displace17, displace18, displace19, displace20, displace21, displace22, displace23, displace24, displace25, displace26, displace27, displace28, displace29, displace30, displace31);
	vec4 unders[32] = vec4[32](displaced0, displaced1, displaced2, displaced3, displaced4, displaced5, displaced6, displaced7, displaced8, displaced9, displaced10, displaced11, displaced12, displaced13, displaced14, displaced15, displaced16, displaced17, displaced18, displaced19, displaced20, displaced21, displaced22, displaced23, displaced24, displaced25, displaced26, displaced27, displaced28, displaced29, displaced30, displaced31);
	int bodies = int(round(displaces));
	for (int n = 0; n < 32; n++) {
		if (n >= bodies) {
			break;
		}
		vec4 s = spans[n];
		vec4 u = unders[n];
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
	vec4 sets[32] = vec4[32](push0, push1, push2, push3, push4, push5, push6, push7, push8, push9, push10, push11, push12, push13, push14, push15, push16, push17, push18, push19, push20, push21, push22, push23, push24, push25, push26, push27, push28, push29, push30, push31);
	int moved = int(round(pushes));
	for (int n = 0; n < 32; n++) {
		if (n >= moved) {
			break;
		}
		vec4 p = sets[n];
		if (c >= floor(p.x - p.y) && c <= ceil(p.x + p.y)) {
			// Its moving is how far it went since the update before: pushing it puts where it was behind it.
			float near = max(0.0, 1.0 - abs(c + 0.5 - p.x) / (p.y + 1.0));
			by.y -= p.z * near;
		}
	}
	return by;
}

// The height of column x and its height the update before, as this round begins: as last drawn, stirred on the frame's first.
vec2 column(int x) {
	vec2 at = texelFetch(last, ivec2(x, 0), 0).rg;
	return pass_round == 0 ? at + stirred(x) : at;
}

void fragment() {
	int x = int(floor(FRAGCOORD.x));
	int width = int(room_size.x);
	if (x >= width || rock(x)) {
		COLOR = vec4(0.0, 0.0, 0.0, 1.0);
	} else if (steady > 0.5) {
		COLOR = vec4(texelFetch(last, ivec2(x, 0), 0).rg, 0.0, 1.0);
	} else {
		// Read outward from the column; meeting rock or an edge, the reading turns back, as the wave does.
		int reads[17];
		reads[REACH] = x;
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
				reads[REACH + side * n] = at;
			}
		}
		vec2 own = column(x);
		float pulled = 0.0;
		for (int n = 0; n < 17; n++) {
			pulled += pull(n - REACH) * column(reads[n]).x;
		}
		float moving = own.x - own.y;
		vec2 left = column(reads[REACH - 1]);
		vec2 right = column(reads[REACH + 1]);
		float fine = left.x - left.y + right.x - right.y - 2.0 * moving;
		// Shallow, the bottom drags on it, and a wave dies sooner.
		float slowed = tanh(depth_of(x) / SHALLOW);
		float next = own.x + (1.0 - damping - 0.08 * (1.0 - slowed)) * moving - gravity * slowed * pulled + viscosity * fine - tension * own.x;
		COLOR = vec4(FARTHEST * tanh(next / FARTHEST), own.x, 0.0, 1.0);
	}
}
