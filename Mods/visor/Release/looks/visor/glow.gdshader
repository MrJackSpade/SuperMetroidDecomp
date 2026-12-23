shader_type canvas_item;
render_mode blend_premul_alpha, unshaded;

// The light about a mark, or the glow a picture holds, added to what lies under it, as the HUD's own glow is.
varying vec4 tint;

void vertex() { tint = COLOR; }

void fragment() { COLOR = vec4(texture(TEXTURE, UV).rgb * tint.rgb * 0.252, 0.0); }
