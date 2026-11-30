using Godot;

namespace Engine.World;

/// <summary>
/// The air of a room, as a lamp's beam shows in it (the experiment of #3999): a faint glow where a light falls through
/// the open room, none within drawn rock (<see cref="TerrainShadows.Rock"/>: rock a larger picture of the room
/// shows, its tiles drawing none, cuts no shapes in it), behind the room's tiles and over its
/// backdrop, so a beam crossing open space shows where nothing in the room stands for it to light. Only the lights
/// that reach it show in it (<see cref="Mask"/>: Samus's visor and lamps like hers), and the terrain's shadows stop
/// them as they stop all light. It covers the room's terrain; its terrain makes it. Presentation alone: nothing of
/// play reads it.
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
        uniform sampler2D rock : filter_linear, repeat_disable;
        uniform vec2 room_size;
        uniform vec2 shown_at;
        uniform vec2 shown_scale;
        uniform vec2 display_size;
        void fragment() {
            COLOR = vec4(0.0, 0.0, 0.0, 1.0);
        }
        void light() {
            // Only the open room has air: none glows within drawn rock, behind a tile's rough edge.
            vec2 room = (SCREEN_UV * display_size - shown_at) / shown_scale;
            float open = 1.0 - texture(rock, room / room_size).r;
            LIGHT = vec4(LIGHT_COLOR.rgb * glow * open, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    /// <summary>The terrain whose room it fills.</summary>
    internal Terrain? Of { get; init; }

    private readonly ShaderMaterial _look = new() { Shader = Look };

    public AirLight()
    {
        _look.SetShaderParameter("glow", Glow);
        Material = _look;
        LightMask = Mask;
        ZAsRelative = false;
        ZIndex = RoomDepth.BehindRoom;
    }

    /// <summary>Takes where rock is drawn, over a room <paramref name="size"/> pixels across: none of it is air.</summary>
    internal void Follow(Texture2D rock, Vector2 size)
    {
        _look.SetShaderParameter("rock", rock);
        _look.SetShaderParameter("room_size", size);
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => TerrainLight.ShowRoomPlace(this, _look);

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Of is { } tiles)
            DrawRect(new Rect2(0, 0, tiles.WidthInPixels, tiles.HeightInPixels), Colors.White);
    }
}
