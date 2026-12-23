shader_type canvas_item;

// Words in the one colour they are tinted, whatever colours their letters are drawn in.
varying vec4 tint;

void vertex() { tint = COLOR; }

void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }
