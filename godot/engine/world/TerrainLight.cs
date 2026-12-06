using Engine.Core;
using Godot;

namespace Engine.World;

/// <summary>
/// The light that falls on a room's tiles (the experiment of #3999), drawn apart from the tiles themselves, which take
/// none: the tiles drawn again, black, and added on, so that only the light on them shows, faded the
/// deeper into rock it falls, from all of it at the surface to none <see cref="TerrainShadows.Reach"/> pixels in, so a
/// lit face shows a soft skin of light rather than a lit block. How deep each pixel lies comes from the terrain's
/// shadows (<see cref="TerrainShadows.Depth"/>): an open tile's picture, a wall she walks in front of, lies in none,
/// and takes all the light on it. A terrain has four: one for its tiles, one for its open tiles' pictures at their own
/// depth, one at their own depth for the part of its solid tiles in front of the room's things, and one for the cave
/// wall's open pixels in its tiles' parts drawn in front (<see cref="Part.Open"/>); a turning floor that is the room's picture has one too
/// (<see cref="TurningFloor"/>), lighting only what of its picture lies in rock, and finding how deep in rock a pixel
/// of it lies by where the pixel lies with the floor level (<see cref="Unturn"/>). Presentation alone: nothing of play
/// reads it.
/// </summary>
public partial class TerrainLight : Node2D
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName DepthUniform = "depth";
    private static readonly StringName DisplaySizeUniform = "display_size";
    private static readonly StringName PartUniform = "part";
    private static readonly StringName RoomSizeUniform = "room_size";
    private static readonly StringName ShownAtUniform = "shown_at";
    private static readonly StringName ShownScaleUniform = "shown_scale";
    private static readonly StringName UnturnOUniform = "unturn_o";
    private static readonly StringName UnturnXUniform = "unturn_x";
    private static readonly StringName UnturnYUniform = "unturn_y";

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
        // Where a room's pixel as it is shown lies with the room level, and which of the room it lights: all of it (0),
        // only what lies in rock (1), or only what lies in the open (2).
        uniform vec2 unturn_x = vec2(1.0, 0.0);
        uniform vec2 unturn_y = vec2(0.0, 1.0);
        uniform vec2 unturn_o = vec2(0.0, 0.0);
        uniform int part = 0;
        // What of a light this pixel takes, whichever light it is: worked out once a pixel, not once a light (#4608).
        varying vec3 takes;
        void fragment() {
            vec2 shown = (SCREEN_UV * display_size - shown_at) / shown_scale;
            vec2 room = unturn_x * shown.x + unturn_y * shown.y + unturn_o;
            // How far into rock this pixel lies, as a share of how far light reaches; the light falls away smoothly.
            float deep = texture(depth, room / room_size).r;
            float inRock = step(0.02, deep);
            float left = (1.0 - deep) * (part == 1 ? inRock : part == 2 ? 1.0 - inRock : 1.0);
            // A clear pixel of a tile takes none, whatever colour it keeps. Strong at the face, so even dark rock shows
            // the light on its edge, and fading evenly into the rock.
            vec4 tile = texture(TEXTURE, UV);
            takes = tile.rgb * tile.a * left * 1.8;
            // A pixel that takes none of any light adds nothing: it is let go before the lights are worked out for it,
            // which a layer the size of the room otherwise pays for at every pixel of the display, once a light (#4608).
            if (takes == vec3(0.0)) {
                discard;
            }
            // Nothing of the tiles' own colour is added: only the light on them.
            COLOR = vec4(0.0, 0.0, 0.0, COLOR.a);
        }
        void light() {
            float facing = clamp(dot(normalize(NORMAL), normalize(LIGHT_DIRECTION)), 0.0, 1.0);
            LIGHT = vec4(takes * LIGHT_COLOR.rgb * facing, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    private readonly ShaderMaterial _look = new() { Shader = Look };

    /// <summary>What it lights, drawn on it, for one that lights no terrain's tiles; a terrain draws its tiles in pieces beneath it (<see cref="TileChunks"/>).</summary>
    internal Action<CanvasItem>? Draws { get; init; }

    /// <summary>What lies at the room's first pixel, for one that does not itself: by default, itself.</summary>
    internal CanvasItem? RoomPlace { get; init; }

    /// <summary>Where a pixel of the room as it is now shown lies with the room level; none for one never turned.</summary>
    internal Func<Transform2D>? Unturn { get; init; }

    /// <summary>Which of what it is drawn over it lights.</summary>
    internal enum Part
    {
        /// <summary>All of it, the more the nearer the open.</summary>
        All,

        /// <summary>Only what lies in rock, as a picture of the whole room has its open part behind.</summary>
        Rock,

        /// <summary>
        /// Only what lies in the open: the cave wall's open pixels in a tile's part drawn in front of the room's things,
        /// lit as the wall beside them is (#4334), where the light on the rock's outline in front finds no outline.
        /// </summary>
        Open,
    }

    /// <summary>Which of what it is drawn over it lights: all of it, unless set.</summary>
    internal Part Lights
    {
        init => _look.SetShaderParameter(PartUniform, (int)value);
    }

    public TerrainLight() => Material = _look;

    /// <summary>Takes how deep each of the room's pixels lies in rock, over a room <paramref name="size"/> pixels across.</summary>
    internal void Follow(Texture2D depth, Vector2 size)
    {
        _look.SetShaderParameter(DepthUniform, depth);
        _look.SetShaderParameter(RoomSizeUniform, size);
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        ShowRoomPlace(RoomPlace ?? this, _look);
        if (Unturn is not null)
            ShowUnturn(_look, Unturn());
    }

    /// <summary>Hands a look that reads the room's rock where a pixel of the room as shown lies with the room level.</summary>
    internal static void ShowUnturn(ShaderMaterial look, Transform2D unturn)
    {
        look.SetShaderParameter(UnturnXUniform, unturn.X);
        look.SetShaderParameter(UnturnYUniform, unturn.Y);
        look.SetShaderParameter(UnturnOUniform, unturn.Origin);
    }

    /// <summary>
    /// Hands a look whose light function finds the room's pixel from where on the display it falls (as this renderer
    /// hands a light function nothing from the earlier stages) where the room lies on the display now: where
    /// <paramref name="item"/>'s first pixel lies on it, how many of its pixels one of the room's spans, and its size.
    /// </summary>
    internal static void ShowRoomPlace(CanvasItem item, ShaderMaterial look)
    {
        Transform2D shown = item.GetViewport().GetFinalTransform() * item.GetCanvasTransform() * item.GetGlobalTransform();
        look.SetShaderParameter(ShownAtUniform, shown.Origin);
        look.SetShaderParameter(ShownScaleUniform, shown.Scale);
        look.SetShaderParameter(DisplaySizeUniform, (Vector2)GamePicture.PixelsAround(item));
    }

    /// <inheritdoc/>
    public override void _Draw() => Draws?.Invoke(this);
}
