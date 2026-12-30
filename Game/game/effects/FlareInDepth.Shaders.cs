using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The shaders its pieces are drawn by.
/// </content>
public sealed partial class FlareInDepth
{
    /// <summary>
    /// How a piece's surface is pushed in and out, as a blast's orb's is (<see cref="BlastInDepth"/>): the moving noise
    /// sampled over the piece at its own size (<c>size</c>, a sphere's radius or a point's width), pushing it as far as
    /// 0.38 of that size. A piece is a unit form stretched by its node (<c>stretch</c>), so the noise is worked out on
    /// the form as stretched, and the push undone by the stretch it is then given.
    /// </summary>
    private const string RoughCode = """
        uniform float size = 1.0;
        uniform vec3 stretch = vec3(1.0);
        uniform float seed;
        """ + EffectNoise.Code + """
        void vertex() {
            vec3 at = VERTEX * stretch;
            vec3 outward = normalize(NORMAL / stretch);
            VERTEX = (at + outward * churn(at / size * 2.4, seed) * 0.38 * size) / stretch;
        }
        """;

    /// <summary>
    /// A solid piece that glows with its own colour too, rough about its outside: shaded as Godot would shade it, its light
    /// worked out here, from where and as strong as the scene's is (<see cref="ShotsInDepth"/>'s key light and the light
    /// about it), never by Godot's lighting, whose shader the drivers of some cards crash compiling (#4960, #5886).
    /// </summary>
    private const string SolidUnlitCode = """
        shader_type spatial;
        render_mode unshaded;
        uniform vec3 colour : source_color;
        uniform vec3 glow : source_color;
        """ + RoughCode + WorkedOutLight.Code + """
        void fragment() {
            ALBEDO = worked_out_light(colour, glow * 0.9, normalize(NORMAL), VIEW, vec3(-0.439385, 0.642788, 0.627507), 0.6, 0.75, 0.25, 0.5, 0.8, 0.3, false);
        }
        """;

    /// <summary>The solid pieces' look.</summary>
    private static readonly Shader SolidLook = KeptShaders.Of(SolidUnlitCode);

    /// <summary>A see-through shell, added on; rough about its outside.</summary>
    private static readonly Shader ShellLook = KeptShaders.Of("""
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never;
        uniform vec4 colour : source_color;
        """ + RoughCode + """
        void fragment() {
            ALBEDO = colour.rgb;
            ALPHA = colour.a;
        }
        """);
}
