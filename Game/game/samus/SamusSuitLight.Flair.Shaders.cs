using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <content>
/// The shaders the flair's pieces, item and outline are drawn by.
/// </content>
public partial class SamusSuitLight
{
    /// <summary>A piece's picture drawn wholly in one colour, as strong as <c>strength</c>.</summary>
    private const string FlashCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform vec3 tint = vec3(1.0);
        uniform float strength = 0.0;
        void fragment() {
            COLOR = vec4(tint, texture(TEXTURE, UV).a * strength);
        }
        """;

    /// <summary>
    /// The item's picture, washed in <c>tint</c> as much as <c>glow</c>, its pixels gone in a scattered order as far
    /// as <c>gone</c>, those about to go lit in the tint.
    /// </summary>
    private const string ItemCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform vec3 tint = vec3(1.0);
        uniform float glow = 0.0;
        uniform float gone = 0.0;
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
        }
        void fragment() {
            float order = hash(floor(UV / TEXTURE_PIXEL_SIZE));
            if (order < gone) {
                discard;
            }
            vec4 shown = texture(TEXTURE, UV);
            float edge = gone > 0.0 ? 1.0 - smoothstep(0.0, 0.15, order - gone) : 0.0;
            COLOR = vec4(mix(shown.rgb, tint, glow) + (tint * edge), shown.a);
        }
        """;

    /// <summary>Her picture again, added over her: a line of <c>outline</c>'s colour about her.</summary>
    private const string OutlineCode = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform vec3 outline = vec3(0.0);
        void fragment() {
            vec2 px = TEXTURE_PIXEL_SIZE;
            float here = step(0.5, texture(TEXTURE, UV).a);
            float near = step(0.5, max(
                max(texture(TEXTURE, UV + vec2(px.x, 0.0)).a, texture(TEXTURE, UV - vec2(px.x, 0.0)).a),
                max(texture(TEXTURE, UV + vec2(0.0, px.y)).a, texture(TEXTURE, UV - vec2(0.0, px.y)).a)));
            COLOR = vec4(outline * (1.0 - here) * near, 1.0);
        }
        """;
}
