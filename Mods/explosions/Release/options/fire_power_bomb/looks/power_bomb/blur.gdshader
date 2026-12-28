// The fire of a power bomb's blast as it is drawn, from its gas (the pass gas), as the pull request's PowerBombBlast packs it for
// its shader: each cell's heat softened twice by a blur of nine taps two cells apart, held within the grid, and its smoke as it
// is. Drawn once a frame, after the gas; in a frame the gas took no step in, it keeps what it last drew.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D pass_gas : filter_nearest, repeat_disable;
uniform sampler2D last : filter_nearest, repeat_disable;
// Whether the gas took a step this frame.
uniform float fresh = 1.0;

const int GW = 256;
const int GH = 224;

float heat(ivec2 c) {
	c = clamp(c, ivec2(0), ivec2(GW - 1, GH - 1));
	return textureLod(pass_gas, (vec2(c) + 0.5) / vec2(float(GW * 2), float(GH)), 0.0).w;
}

// The blur of nine taps two cells apart made twice, as one: how much each cell so many steps across or down counts.
float weight(int step) {
	return 3.0 - abs(float(step));
}

void fragment() {
	if (fresh < 0.5) {
		COLOR = textureLod(last, UV, 0.0);
	} else {
		ivec2 c = ivec2(floor(UV * vec2(float(GW), float(GH))));
		float sum = 0.0;
		for (int y = -2; y <= 2; y++) {
			for (int x = -2; x <= 2; x++) {
				sum += heat(c + ivec2(x, y) * 2) * weight(x) * weight(y);
			}
		}
		float smoke = textureLod(pass_gas, (vec2(c) + 0.5) / vec2(float(GW * 2), float(GH)), 0.0).z;
		COLOR = vec4(sum / 81.0, smoke, 0.0, 1.0);
	}
}
