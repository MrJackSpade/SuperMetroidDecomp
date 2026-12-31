// The room's liquid with its moving surface, drawn in the game's place on the game's pixels, as benwolfram's pull requests #5267
// and #5233 draw it.
//
// The liquid itself is the game's own: the water below its surface with the swirl and the bubbles Samus leaves along her way
// (look:water_body), lava and acid (look:hot_liquid), and the splashes thrown up of each and the foam they leave
// (look:liquid_splash) are drawn by the parts the game's own shaders are made of, given the same by the look's code. What is here
// is what the game's has not: how far the liquid's moving surface, the look's pass surface, stands over its rest, which Samus and
// the enemies push aside and her splashes' drops set moving, and which each of those is drawn on; water's surface as it steps with
// those waves a whole pixel of the game at a time, a faint line with short glints, its slopes catching the light and shading and
// bending what lies under them; and the water about Maridia's glass tube.
shader_type canvas_item;
// It draws again what lies behind it, which was lit already, and lava and acid shine of themselves: neither the room's lights
// nor its dark fall on it.
render_mode unshaded;

#include "look:water_body"
#include "look:hot_liquid"

// Which liquid it is: 0 for water, 1 for lava, 2 for acid.
uniform float kind = 0.0;
// How much of the light the world's darkness leaves: given to every look's shader.
uniform float light_left = 1.0;
// The liquid's moving surface, the look's pass: for each pixel across the room, how high it stands over its rest; and the
// room's size, given to every look's shader, which says how many of its columns are the room's.
uniform sampler2D pass_surface : filter_nearest, repeat_disable;
uniform vec2 room_size;
// Maridia's glass tube, as #5266 draws the water about it, in its room alone: where the air it holds keeps the water out, in the
// room's pixels (left, top, right, bottom), none where right is not past left, read cell by cell from the look's pass flow,
// each cell how much of it is air and how clouded its water is; how much of that clouding still shows, 1 just poured to 0
// clear; and the pressure wave of its burst, where, when (by the look clock) and whether.
uniform vec4 tube_air = vec4(0.0);
// 1 while the tube stands whole, its air filling its inside under the water over it, read from no pass.
uniform float tube_standing = 0.0;
uniform float tube_murk = 0.0;
uniform vec4 tube_shock = vec4(0.0);
uniform sampler2D pass_flow : filter_nearest, repeat_disable;

// Where it lies in the room, and on the canvas, in the game's pixels: the canvas is what the screen is read by.
varying vec2 world;
varying vec2 canvas;

void vertex() {
    world = VERTEX;
    canvas = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

// How far the moving surface stands over its rest at x: still with REDUCED MOTION. Read smoothed over five pixels, so a wave is
// drawn as a rounded swell and not a saw of single-pixel teeth.
float rippled(float x) {
    int width = int(room_size.x);
    if (steady > 0.5 || width < 2) {
        return 0.0;
    }
    int at = int(floor(x));
    float h = 0.0;
    for (int k = -2; k <= 2; k++) {
        float weight = k == 0 ? 6.0 : abs(k) == 1 ? 4.0 : 1.0;
        float height = texelFetch(pass_surface, ivec2(clamp(at + k, 0, width - 1), 0), 0).r;
        h += weight * (height >= -8.0 && height <= 8.0 ? height : 0.0);
    }
    return h / 16.0;
}

// The air and clouding of the cell of the glass tube's water at cell, from the tube_air's corner: none outside it; while the tube
// stands, air in its inside, 52 rows down, and none over it.
vec2 tube_cell(vec2 cell) {
    vec2 size = tube_air.zw - tube_air.xy;
    if (cell.x < 0.0 || cell.y < 0.0 || cell.x >= size.x || cell.y >= size.y) {
        return vec2(0.0);
    }
    if (tube_standing > 0.5) {
        return vec2(cell.y >= 52.0 ? 1.0 : 0.0, 0.0);
    }
    return texelFetch(pass_flow, ivec2(cell), 0).ba;
}

bool tube_aired(vec2 cell) {
    return tube_cell(cell).x >= 0.5;
}

// How little of the glass tube's churned water and its silvered edge is drawn right about Samus, so that she is seen in it: a quarter of it on her, all of it from ten
// pixels away.
float about_her(vec2 px) {
    vec2 off = max(max(player.xy - px, px - player.zw), vec2(0.0));
    return mix(0.25, 1.0, smoothstep(0.0, 10.0, length(off)));
}

void fragment() {
    // How far the screen's reading moves for a pixel of the game.
    vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(canvas.x), dFdy(SCREEN_UV.y) / dFdy(canvas.y));
    if (kind > 0.5) {
        // Lava and acid stand as high over their rest as she and the enemies have set them moving there.
        float raised = round(rippled(floor(world.x) + 0.5));
        vec4 drawn;
        if (kind < 1.5) {
            drawn = thick_at(world, SCREEN_UV, canvas, per, raised);
        } else {
            drawn = thin_at(world, SCREEN_UV, canvas, per, raised);
        }
        if (drawn.a <= 0.0) {
            discard;
        }
        COLOR = drawn;
    } else {
        // Water.
        float daylight = light_left * 2.2;
        // The pixel of the game it lies in, by its middle: everything below is worked out a whole pixel at a time.
        vec2 px = floor(world) + 0.5;
        float time = water_time();
        // The surface swells in a few long, slow waves and a little ripple, stepping a whole pixel up or down. Where she has set
        // it moving, its own waves give way to hers, which stand out plainly from them.
        float moved_by = rippled(px.x);
        // Which way the surface she set moving leans there: its waves catch the light on the faces turned up to it, and bend
        // what is seen under them.
        float lean = (rippled(px.x + 2.0) - rippled(px.x - 2.0)) * 0.25;
        float swell = sin(px.x * 0.045 + time * 1.3) * 0.9 + sin(px.x * 0.11 - time * 1.9) * 0.4
            + (whole_noise(vec2(px.x * 0.09, time * 0.7)) - 0.5) * 0.7;
        float wave = round(swell * (1.0 - 0.75 * clamp(abs(moved_by) / 1.5, 0.0, 1.0)) - moved_by);
        // How many whole rows of pixels it lies below the surface's row.
        float below = surfaced > 0.5 ? floor(world.y) - floor(surface + 0.5) - wave : 1000.0;
        if (below < 0.0) {
            // Above the surface only what a splash throws up shows.
            float thrown = surfaced > 0.5 ? splash_at(px, -below - 1.0) : 0.0;
            if (thrown <= 0.0) {
                discard;
            }
            COLOR = vec4(water_thrown(thrown, daylight), 1.0);
        } else {
            // About the glass tube, in its room alone: none of the water where it holds air; its edge against the air, and the
            // row under where the air lies over it; how churned it is, clouded with froth and powder; and how fresh, full of
            // light it brought down with it. Everything is nought elsewhere.
            float edge = 0.0, inner = 1000.0, churn = 0.0, fresh = 0.0;
            if (tube_air.z > tube_air.x) {
                vec2 cell = floor(world) - tube_air.xy;
                if (tube_aired(cell)) {
                    discard;
                }
                bool touches = tube_aired(cell + vec2(-1.0, 0.0)) || tube_aired(cell + vec2(1.0, 0.0)) || tube_aired(cell + vec2(0.0, 1.0));
                inner = tube_aired(cell + vec2(0.0, -1.0)) ? 0.0 : tube_aired(cell + vec2(0.0, -2.0)) ? 1.0 : 1000.0;
                // The tube's ends and floor are walls: only water within it, or just over it, meets its air.
                bool within = cell.x >= 0.0 && cell.x < tube_air.z - tube_air.x && cell.y >= -1.0 && cell.y < tube_air.w - tube_air.y;
                churn = min(1.0, tube_cell(cell).y * tube_murk * 1.6);
                vec2 size = tube_air.zw - tube_air.xy;
                float inset = min(min(cell.x, size.x - 1.0 - cell.x), min(cell.y, size.y - 1.0 - cell.y));
                // Its edge is not silvered along the tube's walls and floor, where it would draw the tube's box in straight lines.
                edge = !within ? 0.0 : (inner < 1.0 ? 1.0 : touches ? 0.5 : 0.0) * smoothstep(1.0, 6.0, inset);
                float clear_of_her = about_her(floor(world) + 0.5);
                churn *= clear_of_her;
                edge *= clear_of_her;
                fresh = within ? tube_murk * min(1.0, tube_cell(cell).y * 3.0) * smoothstep(0.0, 12.0, inset) : 0.0;
            }
            // What lies behind, bent by the water's moving, less so right at the surface, and the more where it churns, by the
            // water she stirs, under a wave she set moving by the way it leans, and by the glass tube's burst running out
            // through it.
            vec2 bend = liquid_bend(px, time, below) + wake_bend(px)
                + vec2(round(clamp(lean * 6.0, -3.0, 3.0) * exp(-below / 30.0)), 0.0);
            if (tube_air.z > tube_air.x) {
                bend += liquid_bend(px, time, below) * 4.0 * churn
                    + churn * vec2(whole_noise(px * 0.3 + vec2(time * 5.0, 0.0)) - 0.5, whole_noise(px * 0.3 - vec2(0.0, time * 4.0)) - 0.5) * 3.0;
            }
            float shock_t = game_time - tube_shock.z;
            if (tube_shock.w > 0.0 && shock_t >= 0.0 && shock_t < 0.8) {
                vec2 off = px - tube_shock.xy;
                float d = max(length(off), 0.001);
                bend += off / d * 3.0 * exp(-abs(d - shock_t * 220.0) / 5.0) * (1.0 - shock_t / 0.8);
            }
            vec3 tint = water_tint(below);
            vec3 seen = water_body(px, below, bend, SCREEN_UV, canvas, per, daylight);
            // Just poured into the glass tube, it is clouded with churned-up froth and powder, clearing; and the new water is full
            // of light it brought down with it from above, settling to the room's.
            if (tube_air.z > tube_air.x) {
                float cloud = whole_noise(px * 0.18 + vec2(time * 1.3, -time * 2.1));
                seen = mix(seen, mix(tint, vec3(0.85, 0.95, 0.95), 0.3) * 0.45, churn * (0.12 + 0.22 * cloud));
                seen = mix(seen, seen * 1.4 + tint * 0.1, fresh);
            }
            // The surface itself: a faint line a pixel of the game high, stepping with the waves, and no darker row under it;
            // bright only in short glints where a ripple or one of her waves turns its face up to the light, a few pixels long
            // and gone.
            float line = below < 1.0 ? 1.0 : 0.0;
            float run = whole_noise(vec2(px.x * 0.18 + time * 0.9, time * 0.6));
            float glint = smoothstep(0.72, 0.85, run) * (0.6 + 0.4 * sin(time * 5.0 + px.x * 0.7));
            glint = max(glint, clamp(-lean * 1.5, 0.0, 0.5));
            seen = mix(seen, mix(tint, vec3(1.0), 0.7) * clamp(daylight, 0.5, 1.0), line * (0.18 + 0.67 * glint));
            // Where water meets the air in the glass tube: its edge silvered, brighter with the room's lights on, and the row
            // under where the air lies over it darker, as a sprite's edge is drawn.
            if (tube_air.z > tube_air.x) {
                float sheen = pow(max(0.0, sin((px.x + px.y) * 0.5 + time * 3.1)), 12.0);
                seen = mix(seen, mix(tint, vec3(1.0), 0.6), edge * (0.25 + 0.25 * darkens + 0.3 * sheen));
                seen *= inner >= 1.0 && inner < 2.0 ? 0.72 : 1.0;
            }
            // Under a passing wave the water itself changes: lit a little through a face turned to the light and shaded under
            // one turned away, fading over the rows below. Only by its slope: shading by its height too drew a block with
            // straight sides under a wide, flat heap.
            float under_wave = exp(-below / 8.0);
            seen += mix(tint, vec3(1.0), 0.5) * clamp(-lean * 0.6, 0.0, 0.12) * max(daylight, 0.5) * under_wave;
            seen *= 1.0 - clamp(lean * 0.5, 0.0, 0.1) * under_wave;
            seen = water_stirred(seen, px, below, daylight);
            COLOR = vec4(seen, 1.0);
        }
    }
}
