shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;

// The HUD as light on the visor's glass. The HUD's picture is curved with the glass and shifted with Samus, each part by its depth
// (moved, in the game's pixels, two parts to each of the first two, and one to the last), given a fringe, a faint glow and rows, and lets the room through; each part of it powers on and off by itself. The code
// draws one rectangle for each part, over where the glass shows it, the part's number in its red.
uniform sampler2D hud_picture : filter_linear, repeat_disable;
uniform vec4 view;
uniform vec4 moved_0;
uniform vec4 moved_2;
uniform vec2 moved_4;
uniform float breath = 1.0;
uniform float part_count = 0.0;

// Whether the visor's names show, which the mod's option VISOR NAMES says, and which part the one shown is, none for less than nought.
uniform float names = 0.0;
uniform float names_part = -1.0;

// Which part gives way to any other where they meet, as a map station's map under the bar does; none for less than nought.
uniform float under_part = -1.0;

// A hit's tear, and the seed of its slips, new each update (pull request #5097).
uniform float tear = 0.0;
uniform float tear_seed = 0.0;

// Each part's edges as shares of the display (left, top, right, bottom); how far open it is across and down, how bright it is and
// how far its light is turned to the alarm's red; and, a channel a part for the first four, whether what is drawn in it brings its own
// glow, which nothing else does.
uniform vec4 part_0;
uniform vec4 part_1;
uniform vec4 part_2;
uniform vec4 part_3;
uniform vec4 part_4;
uniform vec4 part_5;
uniform vec4 part_6;
uniform vec4 part_7;
uniform vec4 shown_0;
uniform vec4 shown_1;
uniform vec4 shown_2;
uniform vec4 shown_3;
uniform vec4 shown_4;
uniform vec4 shown_5;
uniform vec4 shown_6;
uniform vec4 shown_7;
uniform vec4 own_glow;

varying flat int mine;

const float CURVE = 0.12, STRENGTH = 0.7, GLOW = 0.18, DEPTH = 0.135;

// Where what is seen at a place of the screen lies on the glass. The glass is seen from inside, so it curves around the eye: what is
// on it bows toward the middle of each edge, and its corners stay in the screen's corners.
vec2 bend(vec2 q, float k) { vec2 p = q - 0.5; return 0.5 + p * (1.0 - k * dot(p, p)) / (1.0 - 0.5 * k); }

float hash(vec2 v) { return fract(sin(dot(v, vec2(12.9898, 78.233))) * 43758.5453); }

void vertex() { mine = int(COLOR.r * 255.0 + 0.5); }

void fragment() {
	vec4 parts[8] = { part_0, part_1, part_2, part_3, part_4, part_5, part_6, part_7 };
	vec4 shown[8] = { shown_0, shown_1, shown_2, shown_3, shown_4, shown_5, shown_6, shown_7 };
	vec2 screen_px = view.zw;
	// Each part is shifted as far as it moves, by its depth: the HUD's five, and a page's lines not at all.
	vec2 moved[5] = { moved_0.xy, moved_0.zw, moved_2.xy, moved_2.zw, moved_4 };
	vec2 q = SCREEN_UV;
	int part = -1;
	for (int i = 0; i < int(part_count); i++) {
		vec4 R = parts[i];
		vec2 at = bend(SCREEN_UV - (i < 5 ? moved[i] : vec2(0.0)) / screen_px, CURVE);
		if (at.x > R.x && at.x < R.z && at.y > R.y && at.y < R.w && (part < 0 || float(i) != under_part)) { part = i; q = at; }
	}
	COLOR = vec4(0.0);
	// Where two parts are drawn over each other, each place is lit by one of them.
	if (part == mine && (names > 0.5 || float(part) != names_part)) {
		vec4 r = parts[part], state = shown[part];
		vec2 c = (r.xy + r.zw) * 0.5, hb = (r.zw - r.xy) * 0.5;
		float vis = step(abs(q.x - c.x), hb.x * state.x) * step(abs(q.y - c.y), hb.y * state.y);
		vec2 cq = vec2(q.x, c.y + (q.y - c.y) / max(state.y, 0.04));
		// A hit tears the picture for a few updates: some of its rows of two pixels slip sideways.
		vec2 px1 = vec2(1.0 / screen_px.x, 0.0);
		if (tear > 0.001) {
			float band = floor(cq.y * screen_px.y / 2.0), h = hash(vec2(band, tear_seed));
			float slip = h > 0.7 ? (h - 0.5) * 2.0 * 4.7 * (hash(vec2(band + 0.5, tear_seed)) > 0.5 ? 1.0 : -1.0) : 0.0;
			cq.x -= floor((slip + (hash(vec2(float(part), tear_seed)) - 0.5) * 1.7) * tear + 0.5) * px1.x;
		}
		float ca = 0.0005 * (1.0 + 2.0 * abs(q.x - 0.5));
		vec4 m = textureLod(hud_picture, cq, 0.0);
		vec3 col = vec3(textureLod(hud_picture, cq + vec2(ca, 0.0), 0.0).r, m.g, textureLod(hud_picture, cq - vec2(ca, 0.0), 0.0).b);
		// The alarm's red: hot toward white at the letters' middles so they read at once, its glow breathing.
		float red = state.w, bright = dot(col, vec3(0.3, 0.55, 0.15));
		vec3 alarm_red = mix(vec3(1.0, 0.22, 0.14), vec3(1.0, 0.72, 0.62), clamp(bright * 0.7, 0.0, 1.0)) * (0.85 + 0.5 * bright) * m.a;
		col = mix(col, alarm_red, red);
		// What is drawn whole is light, which lets the room through; what is drawn in part is the dark edge about it.
		float solid = smoothstep(0.6, 1.0, m.a);
		// The glow about it, where what is drawn here does not bring its own.
		vec3 glow = vec3(0.0);
		if (part > 3 || own_glow[part] < 0.5) {
			vec3 around = (textureLod(hud_picture, cq + vec2(0.0042, 0.0078), 0.0) + textureLod(hud_picture, cq + vec2(-0.0042, 0.0078), 0.0)
				+ textureLod(hud_picture, cq + vec2(0.0042, -0.0078), 0.0) + textureLod(hud_picture, cq - vec2(0.0042, 0.0078), 0.0)).rgb / 4.0;
			around = mix(around, vec3(dot(around, vec3(0.33))) * vec3(1.0, 0.24, 0.16) * 1.5, red) * mix(1.0, breath, red);
			glow = min(around, vec3(0.6)) * 1.4 * GLOW;
		}
		vec3 light = col + (glow + mix(textureLod(hud_picture, cq + vec2(0.004, 0.007), 0.0).rgb, col, red) * 0.4 * DEPTH) * (1.0 - solid);
		light *= vis * state.z * (1.0 - 0.4 * step(0.6, fract(cq.y * screen_px.y))) * (1.0 + 0.3 * STRENGTH);
		if (state.y > 0.0 && state.y < 1.0) {
			float e = (1.0 - smoothstep(0.0, 0.003, abs(abs(q.y - c.y) - hb.y * state.y))) * step(abs(q.x - c.x), hb.x * state.x);
			light += vec3(1.0, 0.97, 0.85) * e * (1.0 - state.y) * 1.4;
		}
		// The tear fringes the picture faintly as a slipped signal's colours part: red from the pixel to the right, cyan from the
		// pixel to the left.
		if (tear > 0.001)
			light += (vec3(1.0, 0.16, 0.16) * textureLod(hud_picture, cq + px1, 0.0).a + vec3(0.16, 0.86, 1.0) * textureLod(hud_picture, cq - px1, 0.0).a) * 0.16 * tear * vis;
		COLOR = vec4(light, clamp(mix(m.a, (1.0 - 0.8 * STRENGTH) * state.z, solid) * vis, 0.0, 1.0));
	}
}
