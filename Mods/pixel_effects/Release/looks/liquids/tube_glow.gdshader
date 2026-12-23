// The faint glow of the glass tube's crack, as benwolfram's pull request #5266 gives it (its CrackGlow), drawn over the crack the
// game draws: every pixel of the crack's picture raised by as much as brings a full colour to full over what the world's dark
// leaves of it, and no more than twice an item's faint glow, at the share every glow is given, in its own colours, lighting
// nothing; added on, as the game adds a thing's faint glow, and laid under the world's dark as everything is.
shader_type canvas_item;
render_mode blend_add, unshaded;

// The colour that undoes the world's dark, which every look's shader is given.
uniform vec4 light_shining = vec4(1.0);
// How much of its strength every light and glow of the game's gives off: as much as the darkness is set to, none at none.
global uniform float light_given;

// Twice an item's faint glow (the game's PickupGlow, 0.35).
const float GLOW = 0.7;

void fragment() {
    vec4 seen = texture(TEXTURE, UV);
    float added = clamp(1.0 - 1.0 / light_shining.r, 0.0, GLOW * light_given);
    COLOR = vec4(seen.rgb * added, seen.a);
}
