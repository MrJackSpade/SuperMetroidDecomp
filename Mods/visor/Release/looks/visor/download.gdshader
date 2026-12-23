shader_type canvas_item;
render_mode unshaded;

// A cell of a map station's map under the station's bar (download.luau, pull request #5312), drawn from the picture the game's map draws
// it from, its fill and its walls told apart by how light they are. It is drawn as large as its picture and laid in here at the size it
// is shown (lies: where the map begins across and down, how many pixels across a cell is shown, and how many its picture is). A pixel
// shown stands for the picture's pixels under it, inked where any of them is, so that its lines keep whole at any size.
uniform vec4 lies = vec4(0.0, 0.0, 8.0, 8.0);

// How far out, in cells, the station's cells are lit, how many cells out from there back are still coming on, and whether all flash.
uniform float reach = 0.0;
uniform float bright_edge = 0.0;
uniform float flashing = 0.0;
uniform vec3 lit = vec3(1.0);
uniform vec3 bright = vec3(1.0);
uniform vec3 unlit = vec3(0.0);

// Whether the player has the cell and which of its edges are walled up; how far out from the station it lies; and where along an edge a
// way's gap is, from how many pixels and how many long.
varying flat ivec3 told;
varying flat float out_from;

void vertex() {
	int gap = int(COLOR.b * 255.0 + 0.5);
	told = ivec3(int(COLOR.r * 255.0 + 0.5), gap / 16, gap % 16);
	out_from = COLOR.g * 256.0;
	VERTEX = lies.xy + (VERTEX - lies.xy) * lies.z / lies.w;
}

bool is_told(int bit) { return (told.x / bit) % 2 == 1; }

void fragment() {
	int size = int(lies.z + 0.5), tile = int(lies.w + 0.5);
	vec2 at = UV * vec2(textureSize(TEXTURE, 0));
	ivec2 corner = ivec2(floor(at / float(tile))) * tile;
	ivec2 p = min(ivec2(floor((at - vec2(corner)) * float(size) / float(tile))), ivec2(size - 1));
	ivec2 from = p * tile / size, to = max(from + 1, (p + 1) * tile / size);
	float ink = 0.0;
	for (int x = from.x; x < to.x; x++) {
		for (int y = from.y; y < to.y; y++) {
			// A walled up way's gap shows the wall's pixel just before it.
			ivec2 read = ivec2(x, y);
			if (y >= told.y && y < told.y + told.z && ((x == 0 && is_told(2)) || (x == tile - 1 && is_told(4))))
				read.y = told.y - 1;
			if (x >= told.y && x < told.y + told.z && ((y == 0 && is_told(8)) || (y == tile - 1 && is_told(16))))
				read.x = told.y - 1;
			vec4 c = texelFetch(TEXTURE, corner + read, 0);
			ink = max(ink, max(max(c.r, c.g), c.b) * c.a);
		}
	}

	float into = reach - out_from;
	vec4 shown = vec4(0.0);
	if (ink >= 0.2) {
		if (is_told(1))
			shown = vec4(lit, 1.0);
		else if (flashing > 0.5)
			shown = vec4(1.0);
		else if (into < 0.0)
			shown = vec4(unlit, 1.0);
		else if (into < bright_edge * 0.5)
			// Its walls trace on first.
			shown = vec4(bright, step(0.75, ink));
		else
			shown = vec4(into < bright_edge ? bright : lit, 1.0);
	}
	COLOR = shown;
}
