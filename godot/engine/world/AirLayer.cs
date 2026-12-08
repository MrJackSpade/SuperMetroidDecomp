using Godot;

namespace Engine.World;

/// <summary>
/// A layer of the room's air (the experiment of #3999): drawn over the terrain's area, or over the tiles' pieces drawn in
/// front (in pieces beneath it, <see cref="TileChunks"/>), adding the light that falls through the open room as much as
/// each pixel's air takes it (<see cref="TakesWorkedOut"/>): none within rock, by how deep in rock it lies
/// (<see cref="TerrainShadows.Depth"/>), read turned with the room as the room is shown turned. The light comes to it from
/// Godot's lights (<see cref="AirLight"/>) or from the terrain's bake of the lights that stand still
/// (<see cref="BakedAir"/>, #4715); what the air takes is the same source in both. Presentation alone: nothing of play
/// reads it.
/// </summary>
public abstract partial class AirLayer : Node2D
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName DepthUniform = "depth";
    private static readonly StringName GlowUniform = "glow";
    private static readonly StringName RoomSizeUniform = "room_size";

    /// <summary>How much of a light the air gives back.</summary>
    private const float Glow = 0.12f;

    /// <summary>The uniforms what the air takes is worked out from (<see cref="TakesWorkedOut"/>).</summary>
    protected const string TakesUniforms = """
        uniform float glow;
        global uniform float light_given;
        uniform sampler2D depth : filter_linear, repeat_disable;
        uniform vec2 room_size;
        uniform vec2 shown_at;
        uniform vec2 shown_scale;
        uniform vec2 display_size;
        uniform vec2 unturn_x = vec2(1.0, 0.0);
        uniform vec2 unturn_y = vec2(0.0, 1.0);
        uniform vec2 unturn_o = vec2(0.0, 0.0);
        """;

    /// <summary>
    /// What a pixel's air takes of any light falling on it, worked out in its <c>fragment()</c>: <c>drawn</c>, how much of
    /// the item is drawn there; <c>room</c>, the room's pixel it shows; and <c>air_takes</c>, the share of a light it adds.
    /// </summary>
    protected const string TakesWorkedOut = """
            // Only where something is drawn: the room's whole area, or the pictures it is drawn over.
            float drawn = texture(TEXTURE, UV).a;
            // Only the open room has air: none glows within rock, behind a tile's rough edge.
            vec2 shown = (SCREEN_UV * display_size - shown_at) / shown_scale;
            vec2 room = unturn_x * shown.x + unturn_y * shown.y + unturn_o;
            float open = 1.0 - smoothstep(0.0, 0.04, texture(depth, room / room_size).r);
            // As much as every light is given (WorldLight.Given, #4673).
            float air_takes = glow * open * drawn * light_given;
        """;

    /// <summary>Its look: what it adds, and how its air takes it.</summary>
    protected ShaderMaterial Look { get; }

    /// <summary>The terrain whose room it fills; none for air drawn over only some of it, in pieces beneath it.</summary>
    internal Terrain? Of { get; init; }

    /// <summary>Air drawn with <paramref name="shader"/>, at the air's depth unless it is told another.</summary>
    protected AirLayer(Shader shader)
    {
        Look = new ShaderMaterial { Shader = shader };
        Look.SetShaderParameter(GlowUniform, Glow);
        Material = Look;
        ZAsRelative = false;
        // In front of all the room's tiles, so a beam shows over a wall she walks in front of and over the open part of
        // a rock's edge tile alike (nowhere in rock: it reads how deep in rock each pixel lies), and behind everything
        // that stands in the room. Behind the wall tiles, the open part of an edge tile missed the glow beside it.
        ZIndex = RoomDepth.Air;
    }

    /// <summary>Takes how deep each of the room's pixels lies in rock, over a room <paramref name="size"/> pixels across: none of it is air.</summary>
    internal void Follow(Texture2D depth, Vector2 size)
    {
        Look.SetShaderParameter(DepthUniform, depth);
        Look.SetShaderParameter(RoomSizeUniform, size);
    }

    /// <summary>Has it read the rock where a pixel of the room, shown turned by <paramref name="turn"/>, lies with the room level.</summary>
    internal void Turn(Transform2D turn) => TerrainLight.ShowUnturn(Look, turn.AffineInverse());

    /// <inheritdoc/>
    public override void _Process(double delta) => TerrainLight.ShowRoomPlace(this, Look);

    /// <inheritdoc/>
    public override void _Draw()
    {
        // Air over the whole of the terrain's room; air over only some of it (the tiles' pieces in front) is drawn in
        // pieces beneath it (TileChunks), and is of no terrain.
        if (Of is { } tiles)
            DrawRect(new Rect2(0, 0, tiles.WidthInPixels, tiles.HeightInPixels), Colors.White);
    }
}
