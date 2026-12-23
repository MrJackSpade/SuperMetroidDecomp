// A big dust cloud's plume: a frame of the smoke the mod carries (smoke.png, baked by Tools/bake-smoke.cs from the pull
// request's smoke), drawn in the dust's colours. Each of the smoke's four shades, lit to dark, is drawn as the same one of four
// shades of the cloud's colour, lit to dark, and a fleck of fire left in it as the lightest, as see-through as the smoke is.
// What is drawn with it gives its cloud's colour as its tint, and whether it is mirrored as the tint's alpha (a half for
// mirrored, whole for not): the one value a drawing has of its own.
shader_type canvas_item;

// The smoke's shades, from its lit side to its dark one, as the picture holds them.
const vec3 SMOKE[4] = vec3[4](vec3(168.0, 152.0, 136.0) / 255.0, vec3(120.0, 104.0, 96.0) / 255.0, vec3(80.0, 68.0, 72.0) / 255.0, vec3(56.0, 48.0, 56.0) / 255.0);

// How many pixels across each frame of the picture is.
const int FRAME = 40;

varying vec4 tint;

void vertex() {
    tint = COLOR;
}

// A shade of the cloud's colour as the pull request makes it: a byte a colour.
vec3 whole(vec3 colour) {
    return roundEven(colour * 255.0) / 255.0;
}

void fragment() {
    ivec2 at = ivec2(floor(UV / TEXTURE_PIXEL_SIZE));
    // Mirrored left to right within its frame.
    if (tint.a < 0.75) {
        int left = at.x / FRAME * FRAME;
        at.x = left + FRAME - 1 - (at.x - left);
    }

    vec4 smoke = texelFetch(TEXTURE, at, 0);
    vec3 colour = tint.rgb;
    vec3 dust[4] = vec3[4](whole(colour + (1.0 - colour) * 0.15), whole(colour * (1.0 - 0.15)), whole(colour * (1.0 - 0.4)), whole(colour * (1.0 - 0.6)));
    int shade = 0;
    for (int k = 0; k < 4; k++) {
        if (all(lessThan(abs(smoke.rgb - SMOKE[k]), vec3(0.5 / 255.0)))) {
            shade = k;
        }
    }

    COLOR = vec4(dust[shade], smoke.a);
    // Lit flat, as a picture with no map of how its surface faces is.
    NORMAL = vec3(0.0, 0.0, 1.0);
}
