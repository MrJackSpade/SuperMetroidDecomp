// A frame of a fiery blast's fire or smoke, from the pictures the mod carries (fireball.png, big.png, small.png, smoke.png,
// baked by Tools/bake-blasts.cs from the pull request's frames), drawn as the pull request paints it on its canvas: each colour
// in the console's 5-bit colour, and with SOFT FLASHES on the fire's white-hot shade drawn as the next shade down. It gives its
// own light, drawn out of the room's darkness.
shader_type canvas_item;
render_mode unshaded;

// Whether SOFT FLASHES are on: 1 while they are, 0 while not.
uniform float steady = 0.0;

// The fire's white-hot shade, and the next shade down that stands in for it with SOFT FLASHES on.
const vec3 WHITE_HOT = vec3(248.0, 248.0, 224.0) / 255.0;
const vec3 NEXT_DOWN = vec3(248.0, 224.0, 112.0) / 255.0;

// A channel in the console's 5-bit colour, as a byte.
float five(float channel) {
    return round(floor(clamp(channel, 0.0, 1.0) * 31.0 + 0.5) / 31.0 * 255.0) / 255.0;
}

void fragment() {
    vec4 drawn = texelFetch(TEXTURE, ivec2(floor(UV / TEXTURE_PIXEL_SIZE)), 0);
    vec3 colour = drawn.rgb;
    if (steady > 0.5 && all(lessThan(abs(colour - WHITE_HOT), vec3(0.5 / 255.0)))) {
        colour = NEXT_DOWN;
    }

    COLOR = vec4(five(colour.r), five(colour.g), five(colour.b), drawn.a);
}
