using Godot;

namespace Engine.World;

/// <summary>
/// The air of a room, as a lamp's beam shows in it (the experiment of #3999): a faint glow where a light falls through
/// the open room, none within rock (<see cref="TerrainShadows.Depth"/>), in front of all the room's tiles (the open part of a
/// rock's edge tile glows as the mid-ground beside it does) and behind what stands in the room, over its
/// backdrop, so a beam crossing open space shows where nothing in the room stands for it to light. Only the lights
/// that reach it show in it (<see cref="Mask"/>: Samus's visor and lamps like hers), and the terrain's shadows stop
/// them as they stop all light. It covers the room's terrain; its terrain makes it, and makes a second over the
/// tiles' pieces drawn in front of the room's things (drawn in pieces beneath it, <see cref="TileChunks"/>), whose pictures hold some of the cave
/// wall's open pixels beside the rock: there the air glows as it does over the wall beside them. Presentation alone:
/// nothing of play reads it.
/// </summary>
public partial class AirLight : Node2D
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName DepthUniform = "depth";
    private static readonly StringName GlowUniform = "glow";
    private static readonly StringName RoomSizeUniform = "room_size";

    /// <summary>The light mask of the air: a light that shows in it reaches this.</summary>
    public const int Mask = 4;

    /// <summary>
    /// The light mask of the air over the pieces of the room's tiles drawn in front of the player: a light that shows in
    /// it reaches this, as every light shown in the air does but one thrown from behind the front (<see cref="BehindFront"/>).
    /// </summary>
    public const int FrontMask = 64;

    /// <summary>How much of a light the air gives back.</summary>
    private const float Glow = 0.12f;

    /// <summary>
    /// Has <paramref name="lamp"/> show in the air, the air over the tiles drawn in front too, and its shadows fall
    /// there: an item takes a light's shadows only where its own light mask is among those the light casts shadows for.
    /// </summary>
    public static void ShowIn(PointLight2D lamp)
    {
        ArgumentNullException.ThrowIfNull(lamp);
        lamp.RangeItemCullMask |= Mask | FrontMask;
        lamp.ShadowItemCullMask |= Mask | FrontMask;
    }

    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add;
        uniform float glow;
        uniform sampler2D depth : filter_linear, repeat_disable;
        uniform vec2 room_size;
        uniform vec2 shown_at;
        uniform vec2 shown_scale;
        uniform vec2 display_size;
        uniform vec2 unturn_x = vec2(1.0, 0.0);
        uniform vec2 unturn_y = vec2(0.0, 1.0);
        uniform vec2 unturn_o = vec2(0.0, 0.0);
        // How much of a light this pixel's air takes, whichever light it is: worked out once a pixel, not once a light
        // (#4608).
        varying float takes;
        void fragment() {
            // Only where something is drawn: the room's whole area, or the pictures it is drawn over.
            float drawn = texture(TEXTURE, UV).a;
            // Only the open room has air: none glows within rock, behind a tile's rough edge.
            vec2 shown = (SCREEN_UV * display_size - shown_at) / shown_scale;
            vec2 room = unturn_x * shown.x + unturn_y * shown.y + unturn_o;
            float open = 1.0 - smoothstep(0.0, 0.04, texture(depth, room / room_size).r);
            takes = glow * open * drawn;
            // Air that takes none of any light adds nothing: it is let go before the lights are worked out for it (#4608).
            if (takes == 0.0) {
                discard;
            }
            COLOR = vec4(0.0, 0.0, 0.0, drawn);
        }
        void light() {
            LIGHT = vec4(LIGHT_COLOR.rgb * takes, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    /// <summary>The terrain whose room it fills.</summary>
    internal Terrain? Of { get; init; }


    private readonly ShaderMaterial _look = new() { Shader = Look };

    public AirLight()
    {
        _look.SetShaderParameter(GlowUniform, Glow);
        Material = _look;
        LightMask = Mask;
        ZAsRelative = false;
        // In front of all the room's tiles, so a beam shows over a wall she walks in front of and over the open part of
        // a rock's edge tile alike (nowhere in rock: it reads how deep in rock each pixel lies), and behind everything
        // that stands in the room. Behind the wall tiles, the open part of an edge tile missed the glow beside it.
        ZIndex = RoomDepth.Air;
    }

    /// <summary>Takes how deep each of the room's pixels lies in rock, over a room <paramref name="size"/> pixels across: none of it is air.</summary>
    internal void Follow(Texture2D depth, Vector2 size)
    {
        _look.SetShaderParameter(DepthUniform, depth);
        _look.SetShaderParameter(RoomSizeUniform, size);
    }

    /// <summary>Has it read the rock where a pixel of the room, shown turned by <paramref name="turn"/>, lies with the room level.</summary>
    internal void Turn(Transform2D turn) => TerrainLight.ShowUnturn(_look, turn.AffineInverse());

    /// <inheritdoc/>
    public override void _Process(double delta) => TerrainLight.ShowRoomPlace(this, _look);

    /// <inheritdoc/>
    public override void _Draw()
    {
        // Air over the whole of the terrain's room; air over only some of it (the tiles' pieces in front) is drawn in
        // pieces beneath it (TileChunks), and is of no terrain.
        if (Of is { } tiles)
            DrawRect(new Rect2(0, 0, tiles.WidthInPixels, tiles.HeightInPixels), Colors.White);
    }
}
