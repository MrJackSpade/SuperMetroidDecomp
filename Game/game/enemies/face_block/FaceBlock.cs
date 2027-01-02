using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A face block: a carved face in the rock that does nothing until Samus has the Morph Ball. From then on it glows,
/// each with a glow of its own, and turns its eyes to her the first
/// time she comes near on the side it watches. It is solid to her, a block wide and high; her shots and bombs
/// take no notice of it and fly on, her grapple's line is stopped by it, and nothing harms it.
/// </summary>
/// <remarks>
/// Its timelines are "looking_ahead", "samus_left" and "samus_right". Its data lists the glow's levels under "glow",
/// in the order the glow goes through them and round again: each a change of the colours of its pictures, and of
/// whatever else shares them, written place by place as any change of colours is. "glow_updates" is how long each
/// level lasts.
/// <para>
/// Glowing (#3999), what of its picture the glow recolours (its eyes) shines on its surface: a mask of
/// those pixels, picture by picture, each as bright as it is against the brightest of them, squared (its darker reds
/// dimmer), drawn again over the block, added on and unshaded and the world's dark undone, so they glow as a space
/// pirate's eyes do whatever the dark;
/// and gives off a red light from them, the mask spread out and softened as any glowing surface's light is, from its
/// middle and casting no shadow, so it spills over the block's own faces and the rock about it, though not into the
/// room's air (the air lies behind the block, where its light would show as a halo behind it). The shine's strength,
/// and the light's colour and strength, follow the glow's level, so they pulse with it. Presentation alone: nothing of
/// play reads it.
/// </para>
/// </remarks>
[ModOverridable]
public partial class FaceBlock : Enemy, Engine.World.ISetInRock
{
    /// <inheritdoc/>
    public override FaceBlockValues Values => (FaceBlockValues)base.Values;

    /// <inheritdoc/>
    protected override FaceBlockValues NewValues() => new();

    /// <summary>It is the room's rock, and glows no more than the rock does (the owner's, 2026-12-03, #4402).</summary>
    protected override bool GlowsFaintly => false;

    /// <summary>How near Samus must come, in pixels across and down, for it to look at her.</summary>
    [Export]
    public virtual int TriggerDistance { get; set; } = 64;

    /// <summary>The name its glow's colours are asked under on its visual.</summary>
    private const string GlowColours = "face_block_glow";

    /// <summary>The levels of its glow, in the order it goes through them and round again, read from its data; at least one.</summary>
    private ColourChange[] _glowLevels = [];

    /// <summary>Its glow going round its levels; none before it is in a room, and not begun until it glows.</summary>
    private ColourSteps? _glow;

    /// <summary>Whether it has turned its eyes to Samus, which it does once and for as long as she is in the room.</summary>
    private bool _looked;

    /// <summary>
    /// Its glowing pixels shining over it: the mask of the picture shown now, drawn where the picture lies; made as it first
    /// enters its room, over the pictures it is made of, and a child of it from then on, freed with it. None before.
    /// </summary>
    private Node2D? _shine;

    /// <summary>The mask the shine draws now; none while it does not glow.</summary>
    private ImageTexture? _shining;

    /// <summary>Its light, made with its shine; none before.</summary>
    private PointLight2D? _light;

    /// <summary>Its shine, once it has entered its room.</summary>
    /// <exception cref="InvalidOperationException">It has not.</exception>
    protected virtual Node2D Shine => _shine ?? throw new InvalidOperationException($"The face block \"{Name}\" has not entered its room.");

    /// <summary>Its light, once it has entered its room.</summary>
    /// <exception cref="InvalidOperationException">It has not.</exception>
    protected virtual PointLight2D ShineLight => _light ?? throw new InvalidOperationException($"The face block \"{Name}\" has not entered its room.");

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _glowLevels = [.. Values.Glow.Select(ColourChange.From)];
        if (_glowLevels.Length == 0)
            throw new InvalidDataException("A face block must be given at least one level of its glow.");
    }

    /// <summary>Set up, it glows from its first level if Samus already has what wakes it.</summary>
    protected override void OnEnterRoom()
    {
        Play("looking_ahead");
        _looked = false;
        _glow = ColourSteps.Round(_glowLevels, Values.GlowUpdates, GlowColours);
        if (_light is null)
        {
            _light = new PointLight2D { Name = "GlowLight", Enabled = false, ShadowEnabled = false, Height = 60 };
            _shine = new Node2D
            {
                Name = "Shine", LightMask = 0,
                Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded },
            };
            AddChild(_light);
            _shine.Draw += DrawShine;
            AddChild(_shine);
        }

        ShineLight.Enabled = false;
        _shining = null;
        Shine.QueueRedraw();
        if (IsAwake)
            Glow();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (!IsAwake)
            return;
        Glow();
        if (_looked)
            return;
        if (!PlayerWithinDown(TriggerDistance) || !PlayerAheadWithin(TriggerDistance))
            return;
        Facing side = Facing;
        Play(side == Facing.Left ? "samus_left" : "samus_right", restart: true);
        _looked = true;
    }

    /// <summary>
    /// Its glow, its own: it begins on its first level, and each level lasts its updates and gives way to the next,
    /// round and round. The blocks of a room that wake together glow together only because each counts alike.
    /// </summary>
    protected virtual void Glow()
    {
        if (Visual is not { } visual)
            return;
        ColourSteps glow = _glow ?? throw new InvalidOperationException($"The face block \"{Name}\" is in no room.");
        glow.Step();
        if (glow.BeganStepNow)
            glow.Now.ShowOn(visual, GlowColours);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_glow is not { HasBegun: true } glow || Visual is not { } visual || !visual.IsVisibleInTree() || visual.ShownPicture is not { } picture
            || !Room.Light.Shows(Engine.World.Look.Lighting))
        {
            ShineLight.Enabled = false;
            _shining = null;
            Shine.QueueRedraw();
            return;
        }

        // Its light: shaped from what of the picture shown now the glow recolours, coloured and as strong as the level
        // shown now, against the brightest of its levels.
        IReadOnlyList<ColourSwap> level = glow.Now.On(visual);
        float brightest = _glowLevels.Max(each => Brightness(each.On(visual)));
        float now = Brightness(level);
        if (now <= 0 || brightest <= 0)
        {
            ShineLight.Enabled = false;
            _shining = null;
            Shine.QueueRedraw();
            return;
        }

        // Its colour: the reddest the level shows, the glow of its eyes.
        Color colour = level.Select(swap => swap.To).MaxBy(c => c.R - Math.Max(c.G, c.B));
        ImageTexture mask = MaskOf(picture, visual);
        ShineLight.Texture = Engine.World.GlowLight.ShapeOf(mask).Light;
        // Its glowing pixels shine on its surface, at its picture's own depth, over it.
        (Shine.ZIndex, Shine.ZAsRelative) = (visual.ZIndex, visual.ZAsRelative);
        float given = Room.Light.Given;
        float shine = Values.ShineStrength * Room.Light.Shining.R * now / brightest * given;
        _shining = mask;
        Shine.QueueRedraw();
        ShineLight.TextureScale = Values.LightReach;
        float strongest = Math.Max(colour.R, Math.Max(colour.G, colour.B));
        ShineLight.Color = new Color(colour.R / strongest, colour.G / strongest, colour.B / strongest);
        // Its glowing pixels shine in the red the level shows, at its full brightness.
        Shine.SelfModulate = new Color(ShineLight.Color.R * shine, ShineLight.Color.G * shine, ShineLight.Color.B * shine);
        ShineLight.Energy = Values.LightStrength * now / brightest * given;
        ShineLight.Position = visual.Position + visual.ShownMiddle;
        ShineLight.Enabled = true;
    }

    /// <summary>Draws its glowing pixels where its picture lies.</summary>
    protected virtual void DrawShine()
    {
        if (_shining is not { } mask || Visual is not { } visual)
            return;
        visual.DrawOverPicture(Shine, mask, visual.Transform);
    }

    /// <summary>How bright a level of the glow is: the brightest channel of the brightest colour it shows.</summary>
    /// <param name="level">The level's colour swaps, as they fall on its picture; none at all is no brightness.</param>
    /// <returns>The brightness, from 0 to 1.</returns>
    protected virtual float Brightness(IReadOnlyList<ColourSwap> level) =>
        level.Count == 0 ? 0 : level.Max(swap => Math.Max(swap.To.R, Math.Max(swap.To.G, swap.To.B)));

    /// <summary>
    /// The mask of what of <paramref name="picture"/> its glow recolours: its own pixels whose colour some level of the
    /// glow changes, in the region the change names (as the picture's map of regions numbers it) or anywhere for one
    /// that names none; clear elsewhere. Made once a picture.
    /// </summary>
    /// <param name="picture">The picture shown, with its colours and, where it has one, its map of regions; one without colours is an error.</param>
    /// <param name="visual">The visual that shows it, which the glow's changes are turned into colour swaps for.</param>
    /// <returns>The mask, as large as the picture.</returns>
    protected virtual ImageTexture MaskOf(Texture2D picture, ActorVisual visual) =>
        FaceBlockGlowMask.Of(picture, () => [.. _glowLevels.SelectMany(each => each.On(visual))]);

    /// <summary>Whether the world has given Samus what wakes it.</summary>
    protected virtual bool IsAwake => Room.Player.Inventory.Collected(Values.WakesWith);
}
