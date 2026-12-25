// What rides the water rushing into Maridia's glass tube as it bursts, drawn over the water as the look's pass picture works it out,
// a whole pixel of the room at a time. Neither the room's lights nor its dark fall on it, as in benwolfram's pull request #5266.
// The look's code draws the picture start at the corner of the part of the room the display shows, which it is stretched over.
shader_type canvas_item;
render_mode unshaded;

uniform sampler2D pass_picture : filter_nearest, repeat_disable;
// The part of the room it is drawn over (x, y, width, height).
uniform vec4 over;

varying vec2 world;

void vertex() {
	VERTEX = over.xy + (VERTEX - over.xy) * TEXTURE_PIXEL_SIZE * over.zw;
	world = VERTEX;
}

void fragment() {
	ivec2 at = ivec2(floor(world));
	ivec2 size = textureSize(pass_picture, 0);
	vec4 seen = at.x < 0 || at.y < 0 || at.x >= size.x || at.y >= size.y ? vec4(0.0) : texelFetch(pass_picture, at, 0);
	if (seen.a <= 0.0) {
		discard;
	}
	COLOR = vec4(seen.rgb / seen.a, seen.a);
}
