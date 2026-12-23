shader_type canvas_item;
render_mode unshaded;

// The corners of the visor: the room darkens toward them by strength, and in an escape its edges glow the alarm's red. Its edges light
// with the visor's warnings too, each from nought to one, as pull request #5095 draws them: low energy and a hit in a thin red at the
// very edge, and heat burning her in amber round the whole edge.
uniform float strength = 1.0;
uniform float alarm = 0.0;
uniform float low = 0.0;
uniform float hurt = 0.0;
uniform float heat = 0.0;

// The alarm's red is as strong at the display's edge as the dark is, and fades out this many times nearer it, which has it
// cover half of what the dark does.
const float NEARER = 2.409;

float corners(vec2 q) { return 0.55 * smoothstep(0.25, 0.65, length((q - 0.5) * vec2(1.0, 0.8))); }

void fragment() {
	vec2 p = SCREEN_UV - 0.5;
	// How far the middle is from the display's edge this way, as the corners measure it.
	float at = length(p * vec2(1.0, 0.8)), edge = at / max(2.0 * max(abs(p.x), abs(p.y)), 0.001);
	float dark = corners(SCREEN_UV) * strength, red = smoothstep(0.25, 0.65, edge - (edge - at) * NEARER) * alarm;
	vec3 pre = vec3(1.0, 0.16, 0.08) * red;
	float a = dark + red;
	// The warnings, over the dark and the alarm: each its own width of edge, the low energy's widened by a hit.
	float lowon = step(0.001, low);
	float band = smoothstep(0.38 - 0.12 * hurt * lowon, 0.74, at), rim = smoothstep(0.46, 0.76, at), wide = smoothstep(0.32, 0.72, at);
	vec2 w = vec2(band * low * 0.5 + rim * hurt * 0.38, wide * heat * 0.32);
	float sum = w.x + w.y, ta = min(sum, 0.8);
	vec3 tint = (vec3(1.0, 0.1, 0.08) * w.x + vec3(1.0, 0.5, 0.1) * w.y) / max(sum, 0.001);
	pre = pre * (1.0 - ta) + tint * ta;
	a = 1.0 - (1.0 - a) * (1.0 - ta);
	// A hit adds a hot, paler flash at the very edge, stronger over low energy's red so it still reads there.
	float hh = rim * hurt * (0.16 + 0.24 * lowon);
	pre = pre * (1.0 - hh) + vec3(1.0, 0.5, 0.42) * hh;
	a = 1.0 - (1.0 - a) * (1.0 - hh);
	COLOR = vec4(pre / max(a, 0.001), a);
}
