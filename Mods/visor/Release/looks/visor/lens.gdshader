shader_type canvas_item;
render_mode unshaded;

// The glass switched off at Samus's death, over the game's covers and under the HUD, in place of the corners (pull request #5094): a
// dark lens, darker toward its edge, as far as off, with fog creeping in from its edge (fog, as far in as fog_reach). As her suit
// breaks up it comes away from her face: it grows by lift_scale and rises by lift_y displays, fading as far as gone, and what it leaves
// below shows bare. The room darkens toward its corners by strength, as the corners in play do.
uniform float strength = 0.0;
uniform float off = 0.0;
uniform float fog = 0.0;
uniform float fog_reach = 0.0;
uniform float lift_scale = 1.0;
uniform float lift_y = 0.0;
uniform float gone = 0.0;

const vec3 FOG = vec3(0.59, 0.63, 0.67);

void fragment() {
	vec2 p = (SCREEN_UV - 0.5 + vec2(0.0, lift_y)) / lift_scale;
	float keep = (1.0 - gone) * (1.0 - smoothstep(0.5, 0.6, p.y)), at = length(p * vec2(1.0, 0.8));
	float lens = off * (0.12 + 0.5 * smoothstep(0.2, 0.7, at));
	float dark = 1.0 - (1.0 - 0.55 * smoothstep(0.25, 0.65, at) * strength) * (1.0 - lens);
	// The display in the rows of one 720 high, as wide as it is.
	vec2 size = vec2(720.0 * SCREEN_PIXEL_SIZE.y / SCREEN_PIXEL_SIZE.x, 720.0);
	float mist = 0.45 * fog * smoothstep(620.0 - 320.0 * fog_reach, 820.0, length(p * size));
	float a = 1.0 - (1.0 - dark) * (1.0 - mist);
	COLOR = vec4(FOG * mist / max(a, 0.001), a * keep);
}
