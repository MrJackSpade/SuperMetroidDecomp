using Engine.Actors.Components;
using Godot;

namespace Game.Effects;

/// <summary>
/// The look of the VAR Beam's shots, Spazer with Plasma switched on together (#4624, the owner's design): black, their brightest colours white. A child of
/// the shot's scene; it draws the shot's picture through <see cref="Look"/> once the picture is made, as the shot is
/// launched. Presentation alone; nothing of play reads it.
/// </summary>
public partial class VarBeamLook : Node
{
    /// <summary>
    /// The picture in black, each of its pixels at least <c>highlight</c> bright in any colour white, its transparency as
    /// it is.
    /// </summary>
    private const string Code = """
        shader_type canvas_item;

        uniform float highlight = 0.8;

        void fragment() {
            vec4 shown = texture(TEXTURE, UV) * COLOR;
            float bright = max(shown.r, max(shown.g, shown.b));
            COLOR = vec4(vec3(step(highlight, bright)), shown.a);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // The shot's picture is made as the shot is launched, beside this node.
        if (GetParent().GetNodeOrNull<ActorVisual>("Visual") is not { } picture || picture.Material is not null)
            return;
        picture.Material = new ShaderMaterial { Shader = Look };
    }
}
