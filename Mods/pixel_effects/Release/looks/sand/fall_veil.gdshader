// What is in falling sand, Samus or an enemy, and what is about and below them, drawn whole over the cartridge's dithered fall, as
// benwolfram's pull request #5256 draws it (its fall veil): read from the room before its tiles in front (the pen reads the picture
// beneath just behind them), so that the fall drawn over it (falls.gdshader) has them and what is behind them whole to show through
// its gaps and its wedge below them. Each drawing is one tile of falling sand near a body in it.
shader_type canvas_item;
render_mode unshaded;

#include "look:beneath"

// Samus and the enemies whose heads are in falling sand, as the pen falls is given them.
uniform vec4 body0;
uniform vec4 body1;
uniform vec4 body2;
uniform vec4 body3;
uniform vec4 body4;
uniform vec4 body5;
uniform vec4 body6;
uniform vec4 body7;
uniform float body_count = 0.0;
// Where Samus is drawn again over the fall, as the pen falls is given it; nowhere where she is in none.
uniform vec4 her = vec4(0.0);
// Whether the first of the bodies is hers: about it only what lies below her is drawn whole, for the fall's wedge there.
uniform float hers_first = 0.0;
// The colour laid behind her there (behind_her.gdshader). It is drawn as she is, but for two of every four pixels of every fourth row,
// where the cartridge's sand is left, for the pen falls to see how lit it is.
uniform vec3 behind_her;

// How far about each it is drawn: to its sides and above, and below, past the fall's wedge there. The pen falls reads the sand's own
// picture beyond that (falls.gdshader).
const float VEILED_SIDE = 8.0;
const float VEILED_BELOW = 21.0;

varying vec2 world;

void vertex() {
    world = VERTEX;
}

vec4 body_at(int b) {
    return b == 0 ? body0 : b == 1 ? body1 : b == 2 ? body2 : b == 3 ? body3 : b == 4 ? body4 : b == 5 ? body5 : b == 6 ? body6 : body7;
}

void fragment() {
    vec2 at = floor(world);
    float pixel = max(abs(dFdy(world.y)), 0.0001);
    vec2 one = SCREEN_PIXEL_SIZE / pixel;
    vec2 uv = SCREEN_UV + (at + 0.5 - world) * one;
    vec3 on = texture(look_beneath, uv).rgb;
    bool about_her = at.x >= her.x && at.x < her.z && at.y >= her.y && at.y < her.w;
    bool left_as_it_is = mod(at.y, 4.0) < 0.5 && mod(at.x, 4.0) < 1.5;
    bool them = about_her && !(left_as_it_is && distance(on, behind_her) < 0.02);
    for (int b = 0; b < int(body_count); b++) {
        vec4 box = body_at(b);
        them = them || (at.x >= box.x - VEILED_SIDE && at.x < box.z + VEILED_SIDE && at.y >= (b == 0 && hers_first > 0.5 ? her.w : box.y - VEILED_SIDE) && at.y < box.w + VEILED_BELOW);
    }
    if (!them) {
        discard;
    }
    COLOR = vec4(on, 1.0);
}
