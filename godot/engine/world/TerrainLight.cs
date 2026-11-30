using Godot;

namespace Engine.World;

/// <summary>
/// The light that falls on a room's tiles (the experiment of #3999), drawn apart from the tiles themselves, which take
/// none: the tiles drawn again, black, and added on, so that only the light on them shows, faded the
/// deeper into rock it falls, from all of it at the surface to none <see cref="TerrainShadows.Reach"/> pixels in, so a
/// lit face shows a soft skin of light rather than a lit block. How deep each pixel lies comes from the terrain's
/// shadows (<see cref="TerrainShadows.Depth"/>). A terrain has two: one for its tiles, one at their own depth for the
/// part of its solid tiles in front of the room's things. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TerrainLight : Node2D
{
    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add;
        uniform sampler2D depth : filter_linear, repeat_disable;
        uniform vec2 room_size;
        // Where the room's first pixel lies on the display, and how many of the display's pixels one of the room's
        // spans: the light works out which of the room's pixels it falls on from where on the display it falls.
        uniform vec2 shown_at;
        uniform vec2 shown_scale;
        uniform vec2 display_size;
        void fragment() {
            // Nothing of the tiles' own colour is added: only the light on them.
            COLOR = vec4(0.0, 0.0, 0.0, COLOR.a);
        }
        void light() {
            vec2 room = (SCREEN_UV * display_size - shown_at) / shown_scale;
            // How far into rock this pixel lies, as a share of how far light reaches; the light falls away smoothly.
            float left = 1.0 - texture(depth, room / room_size).r;
            float facing = clamp(dot(normalize(NORMAL), normalize(LIGHT_DIRECTION)), 0.0, 1.0);
            vec3 tile = texture(TEXTURE, UV).rgb;
            // Strong at the face, so even dark rock shows the light on its edge, and fading evenly into the rock.
            LIGHT = vec4(tile * LIGHT_COLOR.rgb * facing * left * 1.8, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    private readonly ShaderMaterial _look = new() { Shader = Look };

    /// <summary>The terrain whose tiles it lights.</summary>
    internal Terrain? Of { get; init; }

    /// <summary>Whether it lights the part of the solid tiles in front of the room's things, or the tiles.</summary>
    internal bool Front { get; init; }

    public TerrainLight() => Material = _look;

    /// <summary>Takes how deep each of the room's pixels lies in rock, over a room <paramref name="size"/> pixels across.</summary>
    internal void Follow(Texture2D depth, Vector2 size)
    {
        _look.SetShaderParameter("depth", depth);
        _look.SetShaderParameter("room_size", size);
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => ShowRoomPlace(this, _look);

    /// <summary>
    /// Hands a look whose light function finds the room's pixel from where on the display it falls (as this renderer
    /// hands a light function nothing from the earlier stages) where the room lies on the display now: where
    /// <paramref name="item"/>'s first pixel lies on it, how many of its pixels one of the room's spans, and its size.
    /// </summary>
    internal static void ShowRoomPlace(CanvasItem item, ShaderMaterial look)
    {
        Transform2D shown = item.GetViewport().GetFinalTransform() * item.GetCanvasTransform() * item.GetGlobalTransform();
        look.SetShaderParameter("shown_at", shown.Origin);
        look.SetShaderParameter("shown_scale", shown.Scale);
        look.SetShaderParameter("display_size", (Vector2)item.GetWindow().Size);
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Of is not { } tiles)
            return;
        if (Front)
            tiles.DrawFront(this, solid: true);
        else
            tiles.DrawTiles(this);
    }
}
