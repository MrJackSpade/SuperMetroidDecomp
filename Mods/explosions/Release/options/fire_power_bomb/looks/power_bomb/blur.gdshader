// The fire of a power bomb's blast as it is drawn, from its gas (the pass gas), as the pull request's PowerBombBlast packs it for
// its shader: each cell's heat softened twice by a blur of nine taps two cells apart, held within the grid each time, and its
// smoke as it is. Drawn once a frame, after the gas.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D pass_gas : filter_nearest, repeat_disable;

const int GW = 256;
const int GH = 224;

float heat(ivec2 c) {
	c = clamp(c, ivec2(0), ivec2(GW - 1, GH - 1));
	return texture(pass_gas, (vec2(c) + 0.5) / vec2(float(GW * 2), float(GH))).w;
}

// The heat softened once at a cell.
float blurred(ivec2 c) {
	c = clamp(c, ivec2(0), ivec2(GW - 1, GH - 1));
	float sum = 0.0;
	for (int oy = -2; oy <= 2; oy += 2) {
		for (int ox = -2; ox <= 2; ox += 2) {
			sum += heat(c + ivec2(ox, oy));
		}
	}
	return sum / 9.0;
}

void fragment() {
	ivec2 c = ivec2(floor(UV * vec2(float(GW), float(GH))));
	float sum = 0.0;
	for (int oy = -2; oy <= 2; oy += 2) {
		for (int ox = -2; ox <= 2; ox += 2) {
			sum += blurred(c + ivec2(ox, oy));
		}
	}
	float smoke = texture(pass_gas, (vec2(c) + 0.5) / vec2(float(GW * 2), float(GH))).z;
	COLOR = vec4(sum / 9.0, smoke, 0.0, 1.0);
}
