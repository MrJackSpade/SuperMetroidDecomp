using Engine.Content;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game.Menus;

/// <summary>
/// A green screen of the title's lab giving off light (#4537): the light in the screen's own colour, from its middle,
/// falling on the lab about it and fading out <see cref="Reach"/> points away, that flickers a little, now and then
/// dipping. It is the floor's picture drawn again over it, its colour that of the light falling on it, added on: the
/// light a lamp throws onto what it falls on; the screen itself, which gives the light out, takes none. A light of the renderer's own lights nothing in the title's layer. It is
/// placed on the title's floor and turns with it. Not the cartridge's, whose title throws no light. Presentation alone.
/// </summary>
/// <remarks>
/// Its data, one of the title's "screens", gives where the screen lies ("x", "y", "width", "height", in the floor's own
/// points) and its "colour".
/// </remarks>
public partial class TitleScreenLight : Node2D
{
    /// <summary>
    /// Its look's uniforms, each named once: a name given as text is made a new name each time it is set, an object the
    /// collector must finalize.
    /// </summary>
    private static readonly StringName MiddleUniform = "middle";

    /// <summary>The uniform of where the screen lies, its corner and size, which takes none of the light.</summary>
    private static readonly StringName ScreenUniform = "screen";

    /// <summary>The uniform of how far the light reaches from the screen's middle.</summary>
    private static readonly StringName ReachUniform = "reach";

    /// <summary>The uniform of the light's colour.</summary>
    private static readonly StringName ColourUniform = "colour";

    /// <summary>The uniform of how strong the light is now, set again as it flickers.</summary>
    private static readonly StringName EnergyUniform = "energy";

    /// <summary>The shader that adds the light onto the floor's picture, falling off as the square of how near it is.</summary>
    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform vec2 middle;
        // The screen itself, its corner and size in the floor's points: it gives the light out and takes none of it.
        uniform vec4 screen;
        uniform float reach;
        uniform vec4 colour : source_color;
        uniform float energy;
        // Where on the floor the pixel lies, in the floor's own points.
        varying vec2 at;

        void vertex() {
            at = VERTEX;
        }

        void fragment() {
            bool itself = all(greaterThanEqual(at, screen.xy)) && all(lessThan(at, screen.xy + screen.zw));
            float near = itself ? 0.0 : 1.0 - clamp(distance(at, middle) / reach, 0.0, 1.0);
            vec4 seen = texture(TEXTURE, UV);
            COLOR = vec4(seen.rgb * colour.rgb * energy * near * near, seen.a);
        }
        """;

    /// <summary>How strong its light is, flickering at its brightest.</summary>
    private const float FullEnergy = 2.2f;

    /// <summary>How far its light reaches from the screen's middle, in the floor's points.</summary>
    private const int Reach = 80;

    /// <summary>How much of its light a flicker takes away at most, and a dip.</summary>
    private const float FlickerDepth = 0.15f, DipDepth = 0.45f;

    /// <summary>How many updates each flicker's look lasts, the fewest and the most; a dip comes about one in this many.</summary>
    private const int ShortestHold = 2, LongestHold = 7, DipsOneIn = 30;

    /// <summary>The floor it lights and its picture.</summary>
    private TurningFloor? _floor;

    /// <summary>The floor's picture, drawn again as the light falls on it; null until it is made by <see cref="Of"/>.</summary>
    private Texture2D? _picture;

    /// <summary>The material of <see cref="Code"/>, whose strength the flicker sets; null until it is made by <see cref="Of"/>.</summary>
    private ShaderMaterial? _look;

    /// <summary>The flicker's own count, from which each look is drawn: the same flicker every time the title shows.</summary>
    private uint _drawn;

    /// <summary>How many more updates its look holds.</summary>
    private int _hold;

    /// <summary>How much of its light the flicker takes away in the look held now.</summary>
    private float _depth;

    /// <summary>Its light's strength, steadied with SOFT FLASHES.</summary>
    private readonly SteadyLight _steady = new();

    /// <summary>
    /// The light the screen <paramref name="screen"/>, one of the title's "screens", throws on <paramref name="floor"/>,
    /// whose picture is loaded from <paramref name="content"/>; <paramref name="index"/> is its place among the screens,
    /// which names it and sets its flicker apart from the others'.
    /// </summary>
    /// <param name="screen">Where the screen lies on the floor, and its light's colour.</param>
    /// <param name="index">The first being 0.</param>
    /// <param name="floor">The title's floor, which says what its picture is and turns the light with it.</param>
    /// <param name="content">The game's content, any mods laid over it.</param>
    public static TitleScreenLight Of(TitleScreenData screen, int index, TurningFloor floor, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(floor);
        ArgumentNullException.ThrowIfNull(content);
        var middle = new Vector2(screen.X + screen.Width / 2f, screen.Y + screen.Height / 2f);
        var look = new ShaderMaterial { Shader = KeptShaders.Of(Code) };
        look.SetShaderParameter(MiddleUniform, middle);
        look.SetShaderParameter(ScreenUniform, new Vector4(screen.X, screen.Y, screen.Width, screen.Height));
        look.SetShaderParameter(ReachUniform, (float)Reach);
        look.SetShaderParameter(ColourUniform, Engine.Ui.ColourChange.ReadColour(screen.Colour));
        look.SetShaderParameter(EnergyUniform, FullEnergy);
        return new TitleScreenLight
        {
            Name = $"ScreenLight{index}",
            _floor = floor,
            _picture = content.LoadTexture(floor.Picture),
            _look = look,
            Material = look,
            LightMask = 0,
            _drawn = (uint)index * 7919u,
        };
    }

    /// <inheritdoc/>
    public override void _Draw() =>
        (_floor ?? throw new InvalidOperationException($"The screen light \"{Name}\" lights no floor."))
            .DrawLaid(this, _picture ?? throw new InvalidOperationException($"The screen light \"{Name}\" has no picture of its floor."));

    /// <summary>
    /// One update of its flicker: once its look has held, a new one, mostly a little dimmer than full, at times a dip;
    /// given off at the share of its strength every light is given (<see cref="Engine.World.WorldLight.Given"/>, #4673),
    /// and with SOFT FLASHES moving by a fifth of its strength at most, once for update <paramref name="update"/> of the
    /// look clock.
    /// </summary>
    /// <param name="world">The world's light, which says how lights are given and whether flashes are softened.</param>
    /// <param name="update">The number of the look clock's update.</param>
    public void Step(WorldLight world, long update)
    {
        ArgumentNullException.ThrowIfNull(world);
        float given = world.Given;
        if (--_hold <= 0)
        {
            uint dipDraw = Next(), depthDraw = Next(), holdDraw = Next();
            _depth = dipDraw % DipsOneIn == 0 ? DipDepth : FlickerDepth * (depthDraw % 1000) / 1000f;
            _hold = ShortestHold + (int)(holdDraw % (LongestHold - ShortestHold + 1));
        }

        (_look ?? throw new InvalidOperationException($"The screen light \"{Name}\" has no look.")).SetShaderParameter(EnergyUniform, _steady.Energy(world, update, FullEnergy * (1 - _depth) * given, FullEnergy * given));
    }

    /// <summary>The share of its light its flicker gives in the look held now: one at its brightest.</summary>
    public float Flicker => 1 - _depth;

    /// <summary>The flicker's next number: its count, stirred.</summary>
    private uint Next()
    {
        uint stirred = ++_drawn * 2654435761u;
        stirred ^= stirred >> 15;
        stirred *= 2246822519u;
        return stirred ^ (stirred >> 13);
    }
}
