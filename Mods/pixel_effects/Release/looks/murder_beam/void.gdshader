// The Murder Beam's void, as the game draws it (its MurderBeamLook) with benwolfram's pull request #5267's one change: the picture
// about the shot's point drawn in and turning and dark at its heart, a crimson rim crackling about it and pulsing, what is
// drawn in read by whole pixels of the game, where the game reads it between them, so that it stays as sharp as the pixel art it
// shows. Each drawing carries the point it is about, in whole pixels of the room.
shader_type canvas_item;
render_mode unshaded;

#include "look:time"
#include "look:beneath"
#include "look:noise"

// How far the void and its rim reach from the shot's point, in pixels of the game.
uniform float reach = 1.0;
// The number its pulse and crackle start from, as the game gives its own: worked out from where the game's look stands as it is
// made, which is the room's corner, its shot not yet shown where it is, and so nought for every shot.
uniform float seed = 0.0;
instance uniform vec2 centre;

// Where it lies from the shot's point, and on the canvas, in the game's pixels: the canvas is what the screen is read by.
varying vec2 local;
varying vec2 canvas;

void vertex() {
	local = VERTEX - centre;
	canvas = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

// Where to read the screen for the point at, in the canvas's pixels, moved by of the game's pixels, per how far the screen's
// reading moves for a pixel of the game: the middle of a whole pixel of the game, moved a whole number of them.
vec2 pixel_read(vec2 screen_uv, vec2 at, vec2 per, vec2 by) {
	return screen_uv + (floor(at) + 0.5 + round(by) - at) * per;
}

void fragment() {
	vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
	vec2 q = local / reach;
	float r = length(q);
	if (r >= 1.0) {
		discard;
	}
	float angle = atan(q.y, q.x);
	float fall = (1.0 - r) * (1.0 - r);
	float turn = fall * 4.0 + game_time * 2.4;
	vec2 from = mat2(vec2(cos(turn), sin(turn)), vec2(-sin(turn), cos(turn))) * local * (1.0 + 1.2 * fall);
	vec3 colour = texture(look_beneath, pixel_read(SCREEN_UV, canvas, per, from - local)).rgb;
	float pulse = 0.5 + 0.5 * sin(game_time * 5.0 + seed);
	float n = noise(vec3(cos(angle) * 2.5, sin(angle) * 2.5, game_time * 1.7 + seed));
	float rim_at = 0.5 + 0.06 * pulse + 0.18 * (n - 0.5);
	float rim = exp(-pow((r - rim_at) / 0.08, 2.0));
	float heart = smoothstep(rim_at, 0.0, r);
	colour *= 1.0 - 0.92 * heart;
	colour += vec3(0.25, 0.0, 0.05) * heart * (0.5 + 0.5 * n);
	colour += vec3(1.0, 0.1, 0.16) * rim * (1.1 + 0.6 * pulse) + vec3(1.0, 0.65, 0.45) * pow(rim, 6.0) * 0.9;
	float edge = smoothstep(1.0, 0.7, r);
	COLOR = vec4(mix(texture(look_beneath, SCREEN_UV).rgb, colour, edge), 1.0);
}
