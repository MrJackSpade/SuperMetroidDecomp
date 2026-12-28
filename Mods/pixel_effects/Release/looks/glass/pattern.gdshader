// Which piece each pixel of the pane of Maridia's glass tube is of, laid out from its runs of pixels of one piece (pattern.luau), so
// that what draws the pane cracking and flying apart looks a pixel up at once. A pixel of the pane holds its piece's number in red,
// its splinter's in green, and how far a crack runs to reach it in blue. The two rows under the pane hold a piece a pixel, in the order of
// their numbers: the middle it turns about in red and green, and in the row under that how far across and down it reaches.
shader_type canvas_item;
render_mode unshaded, blend_disabled;

// The runs, from the top left, each its piece's number in red and in green and blue the place of the first pixel past it; and from
// the row after the last of them two pixels a piece: its middle and how far ahead a crack is there, and how far it reaches and its splinter.
uniform sampler2D pattern : filter_nearest, repeat_disable;
// How many runs there are, and the row the pieces begin in.
uniform float runs = 0.0;
uniform float pieces_from = 0.0;

const int WIDTH = 150;
const int HEIGHT = 69;
// Where the crack begins, from the pane's top left.
const vec2 CRACK = vec2(75.0, 37.0);
// How many pixels across the picture of the runs is.
const int ACROSS = 64;

ivec3 numbers(int at) {
	return ivec3(round(texelFetch(pattern, ivec2(at % ACROSS, at / ACROSS), 0).rgb * 255.0));
}

ivec3 of_piece(int piece, int which) {
	return numbers(int(pieces_from) * ACROSS + (piece - 1) * 2 + which);
}

void fragment() {
	ivec2 pixel = ivec2(UV * vec2(float(WIDTH), float(HEIGHT + 2)));
	ivec3 shown;
	if (pixel.y >= HEIGHT) {
		shown = pixel.y == HEIGHT ? ivec3(of_piece(pixel.x + 1, 0).rg, 0) : ivec3(of_piece(pixel.x + 1, 1).rg, 0);
		COLOR = vec4(vec3(shown) / 255.0, 1.0);
	} else {
		// The first run that ends past the pixel; there are fewer than 1,024.
		int at = pixel.y * WIDTH + pixel.x;
		int from = 0;
		int to = int(runs) - 1;
		for (int halved = 0; halved < 10; halved++) {
			int middle = (from + to) / 2;
			ivec3 run = numbers(middle);
			if (run.g * 256 + run.b > at) {
				to = middle;
			} else {
				from = min(middle + 1, to);
			}
		}
		int piece = numbers(to).r;
		float ahead = float(of_piece(piece, 0).b) / 128.0;
		float reached = length(vec2(pixel) + 0.5 - CRACK) * ahead / 127.0;
		COLOR = vec4(float(piece) / 255.0, float(of_piece(piece, 1).b) / 255.0, min(1.0, reached), 1.0);
	}
}
