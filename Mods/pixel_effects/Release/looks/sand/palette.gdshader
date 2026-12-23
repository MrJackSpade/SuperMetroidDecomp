// The sand's own colours, as #5256 finds them (its LayBeds): those that fill its tiles with sand all about them, each at least a
// fiftieth of what is counted, here counted over the one such tile the pass candidates holds; a cell each, in the order they first
// show there, row by row, and the cells after them wholly clear. Worked out once, as the look is laid, and kept.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D last : filter_nearest, repeat_disable;
uniform sampler2D pass_candidates : filter_nearest, repeat_disable;
// 1 on the updates the look is laid on, as its code says: it is worked out then, and kept as it was after.
uniform float fresh = 0.0;

vec4 candidate(int i) {
    return texelFetch(pass_candidates, ivec2(i % 16, i / 16), 0);
}

bool same(vec3 a, vec3 b) {
    return all(lessThan(abs(a - b), vec3(0.5 / 255.0)));
}

void fragment() {
    ivec2 cell = ivec2(floor(UV * 16.0));
    if (fresh < 0.5) {
        COLOR = texelFetch(last, cell, 0);
    } else {
        int wanted = cell.y * 16 + cell.x;
        int counted = 0;
        for (int i = 0; i < 256; i++) {
            counted += candidate(i).a > 0.5 ? 1 : 0;
        }
        vec4 found = vec4(0.0);
        int kept = 0;
        for (int i = 0; i < 256 && found.a < 0.5; i++) {
            vec4 c = candidate(i);
            if (c.a < 0.5) {
                continue;
            }
            int count = 0;
            bool first = true;
            for (int j = 0; j < 256; j++) {
                vec4 other = candidate(j);
                if (other.a > 0.5 && same(other.rgb, c.rgb)) {
                    count++;
                    first = first && j >= i;
                }
            }
            if (first && count * 50 >= counted) {
                if (kept == wanted) {
                    found = vec4(c.rgb, 1.0);
                }
                kept++;
            }
        }
        COLOR = found;
    }
}
