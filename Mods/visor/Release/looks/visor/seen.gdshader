shader_type canvas_item;
render_mode unshaded;

// The room as it is seen through the visor's glass, read beneath the HUD and the glass's corners and drawn again over itself: out of focus as a pause comes on
// (pull request #5094), as far as blur, from nought to one; and fogged by heat that burns her (pull request #5095), as far as fog: the fog
// lies over the room from the glass's edge in, the room under it blurred and paled. Rain on the glass (drops.luau, pull request #5104) is
// drawn with it too, in the game's own pixels and the cartridge's colours, shaded in a fixed dither as its own gradients are. Each bead is a
// lens: the room behind it upside down and smaller, bending harder toward its edge, a dark pixel's rim below, above it the rim mirroring
// what lies above, a lit crescent inside its lower edge, and a point of light high on it, tinted by the room and brighter as the room is
// lit; a lightning flash lights every one. Each trail is a thin film that bends what lies behind it by a pixel and, as it dries, breaks
// into patches and dithers away. What is drawn is told apart by the red it is drawn in: nought the room, a quarter and a half a trail
// down and across, three quarters a bead.
uniform sampler2D screen : hint_screen_texture, filter_linear_mipmap, repeat_disable;
uniform sampler2D pixels : hint_screen_texture, filter_nearest, repeat_disable;
uniform vec4 view;
uniform float light_left = 1.0;
uniform float blur = 0.0;
uniform float fog = 0.0;

// How strongly lightning flashes.
uniform float flash = 0.0;

// A bead's place on the display, its radius and the seed of its outline; and the way it lies, how drawn out it is (up to a half a moving
// one's tail, above a half two rounds settling into one) and how flat.
instance uniform vec4 bead = vec4(0.0);
instance uniform vec4 lies = vec4(0.0);

float bayer(vec2 c) {
	ivec2 i = ivec2(mod(c, 4.0));
	int m[16] = int[](0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5);
	return (float(m[i.y * 4 + i.x]) + 0.5) / 16.0;
}

vec3 cartridge(vec3 c, float t) { return floor(clamp(c, 0.0, 1.0) * 31.0 + t) / 31.0; }

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

float noise(vec2 p) {
	vec2 i = floor(p), f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

// A bead at the game's pixel cell, and whether anything of it is drawn there (its alpha).
vec4 bead_at(vec2 cell, float shown) {
	vec2 size = view.zw, down = lies.xy, across = vec2(down.y, -down.x), p = cell + 0.5 - bead.xy;
	float r = bead.z, g = lies.z, flatness = lies.w;
	bool settling = g > 0.5;
	float s = 1.0 + (settling ? (g - 0.5) * 2.0 : g * 2.0), c = s - 1.0, span = 2.0 * s - 1.0;
	// The bead's own space, a radius of one: a moving bead's round head at (0, c) with its tail drawn out above, narrowing; a settling
	// one's two rounds at (0, -c) and (0, c) with a waist between them that fills in as they settle.
	vec2 q = vec2(dot(p, across), dot(p, down)) / r + vec2(0.0, settling ? 0.0 : c);
	vec2 e;
	if (settling) {
		float y = abs(q.y);
		float w = y < c ? 1.0 - 0.3 * smoothstep(0.0, 0.3, c) * (1.0 - y * y / (c * c)) : 1.0;
		e = vec2(q.x / w, sign(q.y) * max(y - c, 0.0));
	} else {
		float k = clamp((c - q.y) / span, 0.0, 1.0);
		float w = q.y > c ? 1.0 : mix(1.0, 0.3, k * clamp(c * 3.0, 0.0, 1.0));
		e = vec2(q.x / w, q.y > c ? q.y - c : (q.y - c) / span);
	}
	float a = atan(e.y, e.x);
	float d = length(e) * (1.0 + smoothstep(2.0, 5.0, r) * (0.05 * sin(3.0 * a + bead.w * 6.283) + 0.03 * sin(5.0 * a + bead.w * 17.0)));
	float t = bayer(cell);
	// A bead three pixels or less across that lies still is drawn as the cartridge draws its own: a set shape of whole pixels about its
	// middle, never dithered at its edge. Any other's edge dithers out over a pixel or so, so it lies soft on the glass.
	float R = max(floor(r + 0.5), 1.0);
	bool small = !settling && g < 0.02 && R <= 3.0;
	vec2 cq = q * r;
	float soft = small ? step(length(cq), R) : smoothstep(1.0, 1.0 - 1.4 / max(r, 1.0), d);
	if (soft * shown <= t)
		return vec4(0.0);

	float h = sqrt(max(0.0, 1.0 - d * d));
	vec2 lens = settling ? vec2(q.x, q.y / s) : e;
	float bend = mix(1.6 + 1.4 * (1.0 - h), 0.5 + 0.6 * (1.0 - h), flatness);
	vec2 look = (bead.xy - (across * lens.x + down * lens.y) * bend * r) / size, b = 0.5 / size;
	vec3 room = 0.25 * (texture(pixels, look + b).rgb + texture(pixels, look - b).rgb
		+ texture(pixels, look + vec2(b.x, -b.y)).rgb + texture(pixels, look + vec2(-b.x, b.y)).rgb);
	// A step of the cartridge's lighter than what lies behind, so a bead still shows against a dark night.
	vec3 col = room * 1.08 + 0.035;

	float below = smoothstep(-0.6, 0.8, e.y / max(d, 0.001)), edge = 1.0 / max(r, 1.0);
	float rim = small ? step(2.0, R) * step(R - 1.0, length(cq)) : step(1.0 - edge * 1.1, d) * smoothstep(1.5, 2.5, r) * (1.0 - 0.4 * flatness);
	col *= 1.0 - rim * (0.35 + 0.4 * below);
	vec3 above = texture(pixels, (bead.xy - vec2(0.0, 3.0)) / size).rgb;
	col += (above * 0.35 + 0.1) * rim * (1.0 - below);
	float ring = step(1.0 - edge * 2.2, d) * (1.0 - step(1.0 - edge * 1.1, d));
	col += (0.08 + 0.45 * room) * (1.0 - 0.5 * flatness) * ring * smoothstep(0.3, 0.9, below) * smoothstep(2.5, 3.5, r) * (small ? 0.0 : 1.0);

	// A point of light, a pixel or two, tinted by what lies above and as bright as the room is lit; a flash lights it all. However dark
	// the room, every bead keeps at least a pixel of it: a small one's is the pixel set high on its left.
	vec3 tint = mix(vec3(1.0), clamp(above * 2.2 + 0.25, 0.0, 1.0), 0.4);
	float glint = mix(0.6, 0.95, light_left) * (1.0 - 0.4 * flatness), spot = max(0.22 + 0.12 * flatness, 0.75 / max(r, 0.75));
	float lit = small ? step(length(cq - floor(vec2(-0.4, -0.45) * R) - 0.5), 0.25) : step(length((e - vec2(-0.32, -0.42)) * vec2(1.0, 1.3)), spot);
	col = mix(col, tint, clamp(glint * lit + flash * (lit + 0.5 * rim * (1.0 - below)), 0.0, 1.0));
	col += flash * 0.08;
	return vec4(cartridge(col, t), 1.0);
}

// A trail at the game's pixel cell, which lies over so far across it, from nought to one, and along it in the layout's pixels, so many of the
// game's pixels wide, shown so much.
vec4 trail_at(vec2 cell, float over, float along, float wide, vec2 sideways, float shown) {
	float u = (over - 0.5) * wide / max(wide - 2.0, 1.0) * 2.0;
	if (abs(u) > 1.0)
		return vec4(0.0);
	float film = 1.0 - u * u;
	// Drying, the film breaks into patches and dithers away from its edges.
	float patches = 0.7 * noise(vec2(over * 3.0, along * 0.12)) + 0.3 * noise(vec2(over * 7.0, along * 0.4));
	float dry = 1.0 - shown, keep = smoothstep(dry - 0.15, dry + 0.15, 0.6 * patches + 0.5 * film), t = bayer(cell);
	if (keep <= t)
		return vec4(0.0);
	vec3 c = texture(pixels, (cell + 0.5 + sign(u) * sideways) / view.zw).rgb * (1.0 + 0.08 * film) + 0.01;
	return vec4(cartridge(c, t), 1.0);
}

// The room itself, out of focus and fogged.
vec4 room_at(vec2 uv, vec2 texel) {
	float lod = blur * 3.2;
	vec2 d = texel * 6.0 * blur;
	vec3 c = textureLod(screen, uv, lod).rgb * 0.4;
	c += (textureLod(screen, uv + vec2(d.x, d.y), lod).rgb + textureLod(screen, uv + vec2(-d.x, d.y), lod).rgb
		+ textureLod(screen, uv + vec2(d.x, -d.y), lod).rgb + textureLod(screen, uv - d, lod).rgb) * 0.15;
	// The screen in the units of one of 720 rows, as wide as it is.
	vec2 size = vec2(720.0 * texel.y / texel.x, 720.0);
	float mist = fog * smoothstep(300.0, 820.0, length(uv * size - size * 0.5));
	// The fog's blur is as wide at every resolution: eight of the 720 rows.
	float wide = max(3.0 - log2(720.0 * texel.y), 0.0);
	return vec4(mix(c, mix(textureLod(screen, uv, wide).rgb, vec3(0.8, 0.84, 0.87), 0.45), mist), 1.0);
}

void fragment() {
	// Water is worked out at the middle of the game's pixel this one lies in, so that it is drawn in whole pixels.
	vec2 at = SCREEN_UV * view.zw, cell = floor(at), pixel = SCREEN_PIXEL_SIZE * view.zw;
	vec2 per_pixel = vec2(dFdx(UV.x) / pixel.x, abs(dFdy(UV.y)) / pixel.y), uv = UV + (cell + 0.5 - at) * per_pixel;
	int kind = int(COLOR.r * 4.0 + 0.5);
	if (kind == 0)
		COLOR = room_at(SCREEN_UV, SCREEN_PIXEL_SIZE);
	else if (kind == 1)
		COLOR = trail_at(cell, uv.x, COLOR.g * 1024.0 + uv.y / per_pixel.y * 720.0 / view.w, 1.0 / per_pixel.x, vec2(1.0, 0.0), COLOR.a);
	else if (kind == 2)
		COLOR = trail_at(cell, uv.y, COLOR.g * 1024.0 + uv.x / per_pixel.x * 720.0 / view.w, 1.0 / per_pixel.y, vec2(0.0, 1.0), COLOR.a);
	else
		COLOR = bead_at(cell, COLOR.a);
}
