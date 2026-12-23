shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;

// A line of light sweeping down the visor's glass as a pause's screen comes out of the dark (pull request #5094), sweep of the way down the
// display, bowed as all that is on the glass is.
uniform vec4 view;
uniform float sweep = 0.0;

const float CURVE = 0.12;
const vec3 TINT = vec3(0.88, 0.94, 1.0);

void fragment() {
	vec2 p = SCREEN_UV - 0.5;
	float down = 0.5 + p.y * (1.0 - CURVE * dot(p, p)) / (1.0 - 0.5 * CURVE);
	float swept = 1.0 - smoothstep(0.0, 2.0 / view.w, abs(down - sweep));
	COLOR = vec4(TINT * swept * 0.9, swept * 0.9);
}
