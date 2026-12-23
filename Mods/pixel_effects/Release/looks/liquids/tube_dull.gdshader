// The glass tube's shards held dark with the lights on, as benwolfram's pull request #5266 draws them (its DulledShard): no pixel
// of a shard's picture brighter than the brightness of the shards' outlines' own blue, a pixel too bright scaled down to it
// keeping its hue. Drawn over the shard the game draws, lit by the room as it is, it multiplies each pixel by as much as the
// pull request's picture scales it, which is the same as lighting the scaled picture, as light falls on a picture by
// multiplying it; and every other pixel by one.
shader_type canvas_item;
render_mode blend_mul, unshaded;

// The brightest a pixel of a shard is drawn.
const float BRIGHTEST = 0.62;

void fragment() {
    vec4 shown = texture(TEXTURE, UV);
    float looks = dot(shown.rgb, vec3(0.299, 0.587, 0.114));
    float kept = shown.a > 0.5 && looks > BRIGHTEST ? BRIGHTEST / looks : 1.0;
    COLOR = vec4(vec3(kept), 1.0);
}
