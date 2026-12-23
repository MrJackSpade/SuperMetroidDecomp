// A frame of a burst of energy, from the picture the mod carries (energy.png, baked by Tools/bake-blasts.cs from the pull
// request's EnergyBurst), whose pixels say which of the burst's five steps of colour each is drawn in, by its red: white, then
// halfway from white to the burst's colour, its colour, and its colour at 0.7 and 0.45, each in the console's 5-bit colour, as
// the pull request paints them. What is drawn with it gives the burst's colour as its tint: the one value a drawing has of its
// own. It gives its own light, drawn out of the room's darkness.
shader_type canvas_item;
render_mode unshaded;

varying vec4 tint;

void vertex() {
    tint = COLOR;
}

// A channel in the console's 5-bit colour, as a byte.
float five(float channel) {
    return round(floor(clamp(channel, 0.0, 1.0) * 31.0 + 0.5) / 31.0 * 255.0) / 255.0;
}

void fragment() {
    vec4 drawn = texelFetch(TEXTURE, ivec2(floor(UV / TEXTURE_PIXEL_SIZE)), 0);
    vec3 own = tint.rgb;
    int step = int(round(drawn.r * 255.0 / 50.0));
    vec3 colour = step == 0 ? vec3(1.0) : step == 1 ? mix(vec3(1.0), own, 0.5) : step == 2 ? own : step == 3 ? own * 0.7 : own * 0.45;
    COLOR = vec4(five(colour.r), five(colour.g), five(colour.b), drawn.a < 0.5 ? 0.0 : 1.0);
}
