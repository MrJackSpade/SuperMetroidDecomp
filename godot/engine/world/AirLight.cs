using Godot;

namespace Engine.World;

/// <summary>
/// The air of a room, as a lamp's beam shows in it (the experiment of #3999): a faint glow where a light falls through
/// the open room, behind the room's tiles and over its backdrop, so a beam crossing open space shows where nothing in
/// the room stands for it to light. Only the lights that reach it show in it (<see cref="Mask"/>: Samus's visor and
/// lamps like hers), and the terrain's shadows stop them as they stop all light. It covers the room's terrain; its
/// terrain makes it. Presentation alone: nothing of play reads it.
/// </summary>
public partial class AirLight : Node2D
{
    /// <summary>The light mask of the air: a light that shows in it reaches this.</summary>
    public const int Mask = 4;

    /// <summary>How much of a light the air gives back.</summary>
    private const float Glow = 0.12f;

    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add;
        uniform float glow;
        void fragment() {
            COLOR = vec4(0.0, 0.0, 0.0, 1.0);
        }
        void light() {
            LIGHT = vec4(LIGHT_COLOR.rgb * glow, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    /// <summary>The terrain whose room it fills.</summary>
    internal Terrain? Of { get; init; }

    public AirLight()
    {
        var look = new ShaderMaterial { Shader = Look };
        look.SetShaderParameter("glow", Glow);
        Material = look;
        LightMask = Mask;
        ZAsRelative = false;
        ZIndex = RoomDepth.BehindRoom;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Of is { } tiles)
            DrawRect(new Rect2(0, 0, tiles.WidthInPixels, tiles.HeightInPixels), Colors.White);
    }
}
