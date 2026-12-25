// A colour laid just behind Samus where she is in falling sand, over all the room draws behind her, so that the fall drawn over her
// (falls.gdshader) can tell her from it and show her: whatever there is not this colour is her, or lies in front of her. The fall
// covers all of it; it is the fall's own colour as lit as the darkness leaves it, given to each of the two pens that look for it.
shader_type canvas_item;
render_mode unshaded;

uniform vec3 behind_her;

void fragment() {
    COLOR = vec4(behind_her, 1.0);
}
