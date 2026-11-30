using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The glow of a hot room's rock (the experiment of #3999): the rock's glowing colours, which the room's heat colour
/// effects pulse, give off light. Each of those effects shows its colours on this as on the room's tiles
/// (<see cref="GlowsWith"/>). What glows of the room's tiles in an effect's colours, and the light it gives, the asset
/// extractor works out once and writes beside the room's layout ("&lt;layout&gt;.&lt;effect&gt;.glow.png" for what
/// lies in parts of tiles drawn behind the room's things, ".glow_front.png" for what lies in parts drawn in front, and
/// ".light.png"); this loads them. The glow is drawn again over the tiles, added on and unshaded, each part at its own
/// depth (behind what stands in the room, or in front of it with the tiles' front parts), so it shines whatever the
/// world's dark; the light falls on the rock about it and on Samus, and shows in the room's air. Each
/// effect's glow pulses with how bright its step shows its colours against the pictures' own. Presentation alone:
/// nothing of play reads it.
/// </summary>
public partial class HeatGlow : Node2D, IPlaced, IRecoloured
{
    /// <summary>How strongly its light falls on what is about it.</summary>
    private const float Strength = 2.2f;

    /// <summary>How strongly a glowing pixel shines on itself, added over the tile it is.</summary>
    private const float Glow = 0.55f;

    /// <summary>The room's heat colour effects, whose colours glow.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> GlowsWith { get; set; } = [];

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    private Room? _room;
    private bool _shownOn;

    /// <summary>The name of each effect it glows with, by the name the effect shows its colours under.</summary>
    private readonly Dictionary<string, string> _effectOf = [];

    /// <summary>
    /// Each effect's glow, by the name it shows its colours under: what shines behind the room's things and in front of
    /// them, its light, and how bright its step shows its colours.
    /// </summary>
    private readonly Dictionary<string, (Sprite2D Shine, Sprite2D FrontShine, PointLight2D Light, float Brightness)> _glows = [];

    /// <inheritdoc/>
    public override void _Ready()
    {
        _room = GetParent<Room>();
        Material = new CanvasItemMaterial
        {
            BlendMode = CanvasItemMaterial.BlendModeEnum.Add,
            LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
        };
        // Over all the room's tiles and behind what stands in the room, as its air is; the part of a tile drawn in front
        // of the room's things covers it there, and its light falls on that part.
        ZIndex = RoomDepth.Air;
        ZAsRelative = false;
        LightMask = 0;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is not { } room)
            return;

        // The room's effects are set up with the room, before anything in it is played: each shows its colours on
        // this from its next step on.
        if (!_shownOn)
        {
            if (GlowsWith.Count == 0)
                throw new InvalidOperationException($"The heat glow \"{Name}\" of \"{room.Name}\" glows with no colour effect.");
            foreach (NodePath path in GlowsWith)
            {
                ColourEffect effect = GetNode<ColourEffect>(path);
                _effectOf[effect.Name] = effect.EffectName;
                effect.ShowOn(this);
            }

            _shownOn = true;
        }

        // Drawn unshaded, the world's dark does not reach it.
        foreach ((Sprite2D shine, Sprite2D frontShine, PointLight2D light, float brightness) in _glows.Values)
        {
            shine.SelfModulate = frontShine.SelfModulate = new Color(Glow * brightness, Glow * brightness, Glow * brightness);
            light.Energy = Strength * brightness;
        }
    }

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<ColourSwap> swaps)
    {
        ArgumentNullException.ThrowIfNull(swaps);
        if (_room is not { } room)
            throw new InvalidOperationException($"The heat glow \"{Name}\" is shown colours before it is in a room.");

        // Its colours taken back, the effect's glow goes out.
        if (swaps.Count == 0)
        {
            if (_glows.Remove(source, out (Sprite2D Shine, Sprite2D FrontShine, PointLight2D Light, float) gone))
            {
                gone.Shine.QueueFree();
                gone.FrontShine.QueueFree();
                gone.Light.QueueFree();
            }

            return;
        }

        if (!_glows.TryGetValue(source, out (Sprite2D Shine, Sprite2D FrontShine, PointLight2D Light, float Brightness) glow))
        {
            string effect = _effectOf.TryGetValue(source, out string? named)
                ? named
                : throw new InvalidOperationException($"The heat glow \"{Name}\" is shown colours by \"{source}\", which it does not glow with.");
            string layout = room.Terrain.LayoutFile;
            string written = $"{layout[..^".json".Length]}.{effect}";
            ImageTexture light = room.Session.Content.LoadPlainTexture($"{written}.light.png");
            var shine = new Sprite2D
            {
                Name = $"{source}Shine", Texture = room.Session.Content.LoadPlainTexture($"{written}.glow.png"), Centered = false, UseParentMaterial = true,
            };
            // What glows of the tiles' parts drawn in front of the room's things shines in front of them too.
            var frontShine = new Sprite2D
            {
                Name = $"{source}FrontShine", Texture = room.Session.Content.LoadPlainTexture($"{written}.glow_front.png"), Centered = false,
                UseParentMaterial = true, ZIndex = RoomDepth.TilesInFront, ZAsRelative = false,
            };
            var lamp = new PointLight2D
            {
                Name = $"{source}Light", Texture = light, Position = light.GetSize() / 2, Height = 30,
                // The light is the glowing rock's own, spread from it: no rock stands between the two.
                ShadowEnabled = false,
            };
            AirLight.ShowIn(lamp);
            AddChild(shine);
            AddChild(frontShine);
            AddChild(lamp);
            glow = (shine, frontShine, lamp, 0);
        }

        _glows[source] = glow with { Brightness = BrightnessOf(swaps) };
    }

    /// <inheritdoc/>
    public bool ShowsPicturesIn(string place) => _room is { } room && room.Terrain.ShowsPicturesIn(place);

    /// <summary>How bright a step shows the glowing colours, against the colours as the pictures have them.</summary>
    private static float BrightnessOf(IReadOnlyList<ColourSwap> swaps)
    {
        float from = swaps.Average(swap => swap.From.Luminance), to = swaps.Average(swap => swap.To.Luminance * swap.To.A);
        return from > 0 ? to / from : 0;
    }
}
