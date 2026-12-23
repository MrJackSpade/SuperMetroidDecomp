// A piece of a block a power bomb's blast broke, as the pull request's bleach draws it: its picture recoloured in the ground's
// ramp, as the room is, each pixel's brightness picking one of the ramp's four tones.
shader_type canvas_item;
render_mode unshaded;

uniform vec3 ground0;
uniform vec3 ground1;
uniform vec3 ground2;
uniform vec3 ground3;

void fragment() {
	vec4 c = texture(TEXTURE, UV);
	float lum = dot(c.rgb, vec3(0.3, 0.55, 0.15));
	int band = lum < 0.07 ? 0 : lum < 0.15 ? 1 : lum < 0.27 ? 2 : 3;
	COLOR = vec4(band == 0 ? ground0 : band == 1 ? ground1 : band == 2 ? ground2 : ground3, c.a);
}
