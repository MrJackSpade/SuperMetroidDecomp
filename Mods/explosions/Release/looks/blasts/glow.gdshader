// The faint glow a drop has all the time in place of its flash, as benwolfram's pull request #5267 gives it, so that it can be made
// out in the dark: every pixel of its picture raised by as much as brings a full colour to full over what the world's dark leaves
// of it, and no more than twice an item's faint glow, at the share every glow is given, in its own colours, lighting nothing;
// added on, as the game adds a thing's faint glow, and as much of it as its drawing's tint says, a drop still forming being faint.
shader_type canvas_item;
render_mode blend_add, unshaded;

// The colour that undoes the world's dark, which every look's shader is given.
uniform vec4 light_shining = vec4(1.0);
// How much of its strength every light and glow of the game's gives off: as much as the darkness is set to, none at none.
global uniform float light_given;

// Twice an item's faint glow (the game's PickupGlow, 0.35).
const float GLOW = 0.7;

varying float share;

void vertex() {
    share = COLOR.a;
}

void fragment() {
    vec4 seen = texture(TEXTURE, UV);
    COLOR = vec4(seen.rgb * clamp(1.0 - 1.0 / light_shining.r, 0.0, GLOW * light_given * share), seen.a * share);
}
