// The still sand's own dark and middle shades, as #5256 takes them (its Shades): of its colours sorted from darkest to brightest,
// those about a third and two thirds of the way along, here of the pixels of the one tile of sand the pass candidates holds; the
// first cell the dark one and the second the middle one.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D pass_candidates : filter_nearest, repeat_disable;

vec4 candidate(int i) {
    return texelFetch(pass_candidates, ivec2(i % 16, i / 16), 0);
}

float luminance(vec3 c) {
    return dot(c, vec3(0.2126, 0.7152, 0.0722));
}

void fragment() {
    int which = int(floor(UV.x * 2.0));
    int count = 0;
    for (int i = 0; i < 256; i++) {
        count += candidate(i).a > 0.5 ? 1 : 0;
    }
    int wanted = int(floor((which == 0 ? 0.35 : 0.65) * float(count - 1)));
    vec4 found = vec4(0.0);
    for (int i = 0; i < 256; i++) {
        vec4 c = candidate(i);
        if (c.a < 0.5) {
            continue;
        }
        // Its place among them, those as bright taken in the order they show.
        int below = 0;
        for (int j = 0; j < 256; j++) {
            vec4 other = candidate(j);
            if (other.a > 0.5 && (luminance(other.rgb) < luminance(c.rgb) || (luminance(other.rgb) == luminance(c.rgb) && j < i))) {
                below++;
            }
        }
        if (below == wanted) {
            found = vec4(c.rgb, 1.0);
        }
    }
    COLOR = found;
}
