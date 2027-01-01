shader_type canvas_item;

// A picture as its shape alone, in one colour: a creature of the scan log that is not scanned.
uniform vec4 shape : source_color;

void fragment() {
	COLOR = vec4(shape.rgb, texture(TEXTURE, UV).a * shape.a);
}
