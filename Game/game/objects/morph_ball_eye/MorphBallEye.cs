using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <summary>
/// The eye set in the wall near the Morph Ball. Once the world has given Samus the Morph Ball (not one she carried over
/// from another, the Spacetime Beam's reset) it opens when she comes near, turns to
/// follow her and plays a beam of light on her, and closes again when she goes. It does nothing else.
/// </summary>
/// <remarks>
/// Its timelines are "closed", "opening" and "closing", drawn facing left and mirrored where it faces right; the
/// closing one plays to its end, the eye shut, however soon the eye is ready to open again. Its data also names
/// "aims", the pictures of it looking to its left, clockwise from straight down to straight up, which are mirrored for
/// it to look to its right; "mount_picture", its socket as it is below the eye, which is turned to be on another side;
/// and "mounts": for each side the socket can be on ("left", "right", "above", "below"), how far "x" across and "y"
/// down from the eye it sits. A look that a timeline shows, as the closing one does, is a glance the other way from the
/// one it faces. Its visual "Mount" shows the socket; its "Beam" is the light it casts, and with the lights
/// off its "AddedBeam" is the cartridge's wedge of light added to the screen in its place.
/// </remarks>
[ModOverridable]
public partial class MorphBallEye : RoomObject
{
    /// <inheritdoc/>
    public override MorphBallEyeValues Values => (MorphBallEyeValues)base.Values;

    /// <inheritdoc/>
    protected override MorphBallEyeValues NewValues() => new();

    /// <summary>The sides of the eye its socket can be on.</summary>
    public enum Side
    {
        /// <summary>To its left.</summary>
        Left,

        /// <summary>To its right.</summary>
        Right,

        /// <summary>Above it.</summary>
        Above,

        /// <summary>Below it.</summary>
        Below,
    }

    /// <summary>The way it faces.</summary>
    [Export]
    public virtual Facing Faces { get; set; } = Facing.Left;

    /// <summary>The side its socket is on.</summary>
    [Export]
    public virtual Side MountedOn { get; set; }

    /// <summary>
    /// The look it is drawn in where it is placed, the cartridge drawing it in one room's colours here and another's
    /// there: the word its pictures are named with in place of <see cref="Enemy.LookPlaceholder"/>, as they are
    /// read. Empty where its pictures name no look.
    /// </summary>
    [Export]
    public virtual string Look { get; set; } = "";

    /// <summary>How near Samus must come for it to open, in pixels across and down.</summary>
    [Export]
    public virtual Vector2I OpensWithin { get; set; } = new(128, 128);

    /// <summary>How near Samus must stay for it to stay open, in pixels across and down.</summary>
    [Export]
    public virtual Vector2I StaysOpenWithin { get; set; } = new(176, 128);

    /// <summary>How wide the beam is to each side at its fullest, and how much faster it widens each update, in 256ths of a step of angle.</summary>
    private const int FullHalfWidth = 4 * 256, WidthGrowth = 64;

    /// <summary>How many shades its light goes through, down and back up, and how bright the dimmest is.</summary>
    private const int LightShades = 16;

    /// <summary>The timelines its data gives, their pictures in the look it is drawn in; none until that is read.</summary>
    private TimelineSet _timelines = TimelineSet.None;

    /// <summary>The timeline it plays, shut, opening or closing; null before it has entered a room.</summary>
    private TimelinePlayer? _look;

    /// <summary>The picture of its socket, as it is below the eye.</summary>
    private string _mountPicture = "";

    /// <summary>For each side its socket can be on, by name, where it sits from the eye.</summary>
    private readonly Dictionary<string, Vector2I> _mounts = new(StringComparer.Ordinal);

    /// <summary>The pictures of it looking to its left, clockwise from straight down to straight up, evenly apart.</summary>
    private readonly List<string> _aims = [];

    /// <summary>What the eye is doing now, each stage of it a state of its own.</summary>
    private readonly StateMachine<MorphBallEye> _doing;

    /// <summary>How many updates of its opening or closing are left.</summary>
    private int _timer;

    /// <summary>The way it looks and its light points, in 256ths of a turn clockwise from the right; kept as it was once she goes.</summary>
    private int _angle;

    /// <summary>What its light is doing now, each stage of it a state of its own.</summary>
    private readonly StateMachine<MorphBallEye> _beam;

    /// <summary>Makes it, in the first of its stages.</summary>
    public MorphBallEye()
    {
        _doing = new StateMachine<MorphBallEye>(this, new WaitingForSamus());
        _beam = new StateMachine<MorphBallEye>(this, new Off());
    }

    /// <summary>How wide the light is to each side now, in 256ths of a step of angle.</summary>
    private int _halfWidth;

    /// <summary>How much it widened on the last update, in the same, which grows as it widens.</summary>
    private int _widthGrowth;

    /// <summary>How many updates the light has wavered for.</summary>
    private int _shade;

    /// <summary>How bright the light is, from 0 to 1 of its brightest.</summary>
    private float _light;

    /// <summary>The name its glow's colours are asked under on its visuals.</summary>
    private const string GlowColours = "morph_ball_eye_glow";

    /// <summary>
    /// The levels of its glow, in the order it goes through them and round again: each a change of the colours of
    /// its pictures in the looks that glow, as the cartridge's eye shares the face blocks' colours in the rooms that
    /// have them. A look that does not is named by none, and shows no change.
    /// </summary>
    private ColourChange[] _glowLevels = [];

    /// <summary>Its glow going round its levels; none before it is in a room, and not begun until it glows.</summary>
    private ColourSteps? _glow;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _timelines = TimelineSet.From(DataFile, Values.Timelines).WithPictures(InLook);
        _mountPicture = InLook(Values.MountPicture);
        _mounts.Clear();
        foreach ((string side, MorphBallEyeMountData mount) in Values.Mounts)
            _mounts[side] = new Vector2I(mount.X, mount.Y);
        _aims.Clear();
        _aims.AddRange(Values.Aims.Select(InLook));
        if (_aims.Count == 0)
            throw new InvalidDataException("The Morph Ball eye is given no \"aims\" to look with.");
        _glowLevels = [.. Values.Glow.Select(ColourChange.From)];
        if (_glowLevels.Length == 0)
            throw new InvalidDataException("The Morph Ball eye must be given at least one level of its glow.");
    }

    /// <summary>A picture its data names, in the look it is drawn in.</summary>
    /// <param name="picture">Its path, with <see cref="Enemy.LookPlaceholder"/> where the look's word goes; given back as it is where the eye has no look.</param>
    /// <returns>The picture's path in that look.</returns>
    protected virtual string InLook(string picture) =>
        Look.Length > 0 ? picture.Replace(Enemy.LookPlaceholder, Look, StringComparison.Ordinal) : picture;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_halfWidth, _widthGrowth, _shade, _light) = (0, 0, 0, 0f);
        _doing.ChangeTo(new WaitingForSamus());
        _beam.ChangeTo(new Off());
        _glow = ColourSteps.Round(_glowLevels, Values.GlowUpdates, GlowColours);
        Play("closed");
        // Where the socket's own right and down point, turned from below the eye to the side it is on: whole quarter
        // turns, so that each of its pixels lies on a pixel.
        (string side, Vector2 right, Vector2 down) = MountedOn switch
        {
            Side.Left => ("left", Vector2.Down, Vector2.Left),
            Side.Right => ("right", Vector2.Up, Vector2.Right),
            Side.Above => ("above", Vector2.Left, Vector2.Up),
            Side.Below => ("below", Vector2.Right, Vector2.Down),
            _ => throw new InvalidOperationException($"The Morph Ball eye has no side {MountedOn}."),
        };
        if (!_mounts.TryGetValue(side, out Vector2I at))
            throw new InvalidOperationException($"The Morph Ball eye's data gives no socket for its {side} side.");
        if (GetNodeOrNull<ActorVisual>("Mount") is { } mount)
        {
            mount.Transform = new Transform2D(right, down, at);
            mount.Show(_mountPicture);
        }
        ShowBeam();

        // Set up, it glows from its first level if Samus already has the Morph Ball, as the face blocks whose colours
        // it shares on the cartridge do.
        if (Room.Player.Inventory.Collected(Equipment.MorphBall))
            Glow();
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        Player samus = Room.Player;
        StepBeam();

        if (!samus.Inventory.Collected(Equipment.MorphBall))
        {
            ShowBeam();
            return;
        }

        Glow();

        _doing.Step();

        ShowBeam();
    }

    /// <summary>Shut, until she comes near.</summary>
    private sealed class WaitingForSamus : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            Player samus = eye.Room.Player;
            PixelOffset to = samus.Position - eye.Position;
            eye.StepLook();
            if (Math.Abs(to.Y.Whole) >= eye.OpensWithin.Y || Math.Abs(to.X.Whole) >= eye.OpensWithin.X)
                return eye._doing.Current;
            eye._timer = eye.Values.TransitionUpdates;
            eye._doing.ChangeTo(new Opening());
            eye.Play("opening");
            return eye._doing.Current;
        }
    }

    /// <summary>Its lid is lifting, as she has come near.</summary>
    private sealed class Opening : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            eye.StepLook();
            if (--eye._timer > 0)
                return eye._doing.Current;
            eye.Sound(eye.Values.ActivationSound);
            (eye._halfWidth, eye._widthGrowth, eye._shade, eye._light) = (0, 0, 0, 1f);
            eye._beam.ChangeTo(new Widening());
            eye._doing.ChangeTo(new Open());
            eye.LookAt();
            return eye._doing.Current;
        }
    }

    /// <summary>Open, turned toward her, until she goes.</summary>
    private sealed class Open : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            Player samus = eye.Room.Player;
            PixelOffset to = samus.Position - eye.Position;
            if (Math.Abs(to.Y.Whole) >= eye.StaysOpenWithin.Y || Math.Abs(to.X.Whole) >= eye.StaysOpenWithin.X)
            {
                eye.Sound(eye.Values.BeamStopSound);
                eye._timer = eye.Values.TransitionUpdates;
                eye._doing.ChangeTo(new Closing());
                eye.Play("closing");
                return eye._doing.Current;
            }

            eye.LookAt();
            return eye._doing.Current;
        }
    }

    /// <summary>Its lid is coming down, as she has gone; shut, it waits for her again.</summary>
    private sealed class Closing : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            eye.StepLook();
            if (--eye._timer <= 0)
                eye._doing.ChangeTo(new WaitingForSamus());
            return eye._doing.Current;
        }
    }

    /// <summary>
    /// Turns it to look along the way to Samus: the cartridge's aim between whole pixels, which counts up from right,
    /// taken backward to count clockwise from right as its angle does. Its aims go from straight down round its left to
    /// straight up; on round its right they come again mirrored, the last first.
    /// </summary>
    protected virtual void LookAt()
    {
        PixelPosition samus = Room.Player.Position;
        _angle = Turns.Wrap(-CartridgeAngles.AimAngle(samus.X.Whole - Position.X.Whole, samus.Y.Whole - Position.Y.Whole));
        int round = 2 * _aims.Count;
        int aim = (Turns.Wrap(_angle) * round / Turns.PerTurn + round - _aims.Count / 2) % round;
        bool toRight = aim >= _aims.Count;
        ShowAim(_aims[toRight ? round - 1 - aim : aim], toRight);
    }

    /// <summary>
    /// Its light comes on, at no width, as the eye opens, and widens from the next update; it wavers while it is on,
    /// and starts to fade the update after it finds the eye no longer open. It takes its step before the eye takes
    /// its own.
    /// </summary>
    protected virtual void StepBeam()
    {
        _beam.Step();
    }

    /// <summary>Nothing: there is none.</summary>
    private sealed class Off : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            return eye._beam.Current;
        }
    }

    /// <summary>Widening from no width.</summary>
    private sealed class Widening : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            eye._widthGrowth += WidthGrowth;
            eye._halfWidth += eye._widthGrowth;
            if (eye._halfWidth >= FullHalfWidth)
            {
                eye._halfWidth = FullHalfWidth;
                eye._beam.ChangeTo(new Full());
            }
            return eye._beam.Current;
        }
    }

    /// <summary>At its widest, wavering, while the eye is open.</summary>
    private sealed class Full : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            if (eye._doing.Current is not Open)
            {
                eye._beam.ChangeTo(new Fading());
                return eye._beam.Current;
            }

            // It dims by steps to half and brightens again.
            int along = eye._shade % LightShades;
            eye._light = (LightShades - (along <= LightShades / 2 ? along : LightShades - along)) / (float)LightShades;
            eye._shade++;
            return eye._beam.Current;
        }
    }

    /// <summary>Fading where it was last turned.</summary>
    private sealed class Fading : State<MorphBallEye>
    {
        /// <inheritdoc/>
        public override State<MorphBallEye> Step(MorphBallEye eye)
        {
            eye._light -= 1f / LightShades;
            if (eye._light <= 0f)
            {
                (eye._light, eye._halfWidth) = (0f, 0);
                eye._beam.ChangeTo(new Off());
            }

            return eye._beam.Current;
        }
    }

    /// <summary>How much red and green the light adds at its brightest: level 16 of the cartridge's 31.</summary>
    private const float FullLight = 16f / 31f;

    /// <summary>
    /// Shows its light as a wedge from it toward Samus, as wide as the beam is now and as bright, out to its end 512
    /// pixels away: with the lights on, a light of the room; with them off, the cartridge's wedge (#4786).
    /// </summary>
    protected virtual void ShowBeam()
    {
        bool on = _beam.Current is not Off && _halfWidth > 0, lit = Room.Light.Shows(Engine.World.Look.Lighting);
        ShowLight(on && lit);
        ShowAdded(on && !lit);
    }

    /// <summary>
    /// Its wedge as the cartridge draws it, as the game looked before its lights: the light added to everything already
    /// drawn, the room's front tiles and Samus too, from a line above the eye, each edge leaving the eye the way the
    /// cartridge's fine sine points it.
    /// </summary>
    /// <param name="shown">Whether its light is on with the lights off; otherwise the wedge is hidden.</param>
    protected virtual void ShowAdded(bool shown)
    {
        if (GetNodeOrNull<Polygon2D>("AddedBeam") is not { } beam)
            return;
        beam.Visible = shown;
        if (!shown)
            return;
        beam.ZAsRelative = false;
        beam.ZIndex = RoomDepth.Overlay;
        beam.Position = new Vector2(0, -1);
        beam.Material ??= new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        int half = _halfWidth >> 8;
        const float reach = 512f / 32767f;
        Vector2 Edge(int angle) => new Vector2(CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4), CartridgeAngles.FineSignedSine(angle)) * reach;
        beam.Polygon = [Vector2.Zero, Edge(_angle - half), Edge(_angle + half)];
        beam.Color = new Color(_light * FullLight, _light * FullLight, 0f);
    }

    /// <summary>
    /// Its wedge as a light of the room (the experiment of #3999), evenly bright to its sides as the cartridge's wedge
    /// is: stopped by the terrain, as her visor's is, fading into rock and showing in the room's air.
    /// </summary>
    /// <param name="shown">Whether its light is on with the lights on; otherwise the light is put out.</param>
    protected virtual void ShowLight(bool shown)
    {
        if (GetNodeOrNull<PointLight2D>("Beam") is not { } beam)
            return;
        beam.Enabled = shown;
        if (!shown)
            return;
        beam.Position = new Vector2(0, -1);
        // Its angles are 256 to a turn, clockwise from the right, as a turn of the light is; each step to a side is
        // 360/256 of a degree. It reaches 512 pixels out.
        // An even wedge, as bright to its sides as along its middle, as the cartridge's wedge of added light is.
        beam.Rotation = _angle * Mathf.Tau / Turns.PerTurn;
        LightPictures.Cast(beam, LightPictures.Wedge(Math.Max(1, _halfWidth >> 8) * 2 * 360f / Turns.PerTurn), 2f);
        beam.Color = new Color(1f, 1f, 0f);
        // At the share every light is given (#4673).
        beam.Energy = _light * FullLight * LightStrength * Room.Light.Given;
        beam.Height = 160;
        beam.ShadowEnabled = true;
        beam.ShadowItemCullMask = 1 | BlocksLight.Mask;
        beam.ShadowFilter = Light2D.ShadowFilterEnum.Pcf13;
        AirLight.ShowIn(beam);
    }

    /// <summary>How strong its cone is at its brightest, against the cartridge's level of added light.</summary>
    private const float LightStrength = 3.5f;

    /// <summary>Starts the timeline of that name.</summary>
    /// <param name="name">"closed", "opening" or "closing".</param>
    protected virtual void Play(string name)
    {
        _look = new TimelinePlayer(_timelines.Get(name));
        ShowStep(_look.Shown);
    }

    /// <summary>Moves the timeline it is showing on by one update.</summary>
    protected virtual void StepLook()
    {
        if (_look is null)
            return;
        _look.Step();
        ShowStep(_look.Shown);
    }

    /// <summary>Shows a step of its timeline the way it faces, or, for one of its looks, the other way: a glance away as it closes.</summary>
    /// <param name="step">The step, whose picture is drawn to the left.</param>
    protected virtual void ShowStep(TimelineStep step)
    {
        if (GetNodeOrNull<ActorVisual>("Visual") is not { } visual)
            return;
        visual.Mirror((Faces == Facing.Right) != _aims.Contains(step.Picture));
        visual.Show(step);
    }

    /// <summary>Shows one of its aims, in place of its timeline's picture.</summary>
    /// <param name="aim">The aim, by its path in the assets tree, which looks to the left.</param>
    /// <param name="toRight">Whether it is mirrored, to look to the right.</param>
    protected virtual void ShowAim(string aim, bool toRight)
    {
        if (GetNodeOrNull<ActorVisual>("Visual") is not { } visual)
            return;
        visual.Mirror(toRight);
        visual.Show(aim);
    }

    /// <summary>
    /// Its glow, its own: it begins on its first level, and each level lasts its updates and gives way to the next,
    /// round and round, on the eye and its socket. It glows with its room's face blocks only because each counts
    /// alike, as the face blocks do among themselves.
    /// </summary>
    protected virtual void Glow()
    {
        ColourSteps glow = _glow ?? throw new InvalidOperationException($"The Morph Ball eye \"{Name}\" is in no room.");
        glow.Step();
        if (!glow.BeganStepNow)
            return;
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            glow.Now.ShowOn(visual, GlowColours);
    }
}
