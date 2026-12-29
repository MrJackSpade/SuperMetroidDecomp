using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World.Objects;
using Godot;

namespace Game.Objects;

/// <summary>
/// The Dachora, the bird that shows Samus the shinespark. It stands until she comes near, blinks at her, and then
/// runs: back and forth along its corridor, faster and faster until it glows; at the foot of the shaft it crouches,
/// gathers itself and shoots straight up to the ceiling, then falls and runs again.
/// </summary>
/// <remarks>
/// Its timelines are "idle", "blink", "running", "running_fast", "running_very_fast", "charge", "shinespark" and
/// "falling", each ending in "_left" or "_right" for the way it faces. As it shoots up it leaves a trail of echoes of
/// itself, the visuals under its node "Echoes", each one place in the trail; they play its "shinespark" timeline.
/// </remarks>
[ModOverridable]
public partial class Dachora : Creature
{
    /// <inheritdoc/>
    public override DachoraValues Values => (DachoraValues)base.Values;

    /// <inheritdoc/>
    protected override DachoraValues NewValues() => new();

    /// <summary>The way it faces to begin with.</summary>
    [Export]
    public virtual Facing StartsFacing { get; set; } = Facing.Left;

    /// <summary>How near Samus must come for it to start, in pixels across and down.</summary>
    [Export]
    public virtual Vector2I StartsWithin { get; set; } = new(96, 64);

    /// <summary>How far across the room it turns back when running left, in pixels.</summary>
    [Export]
    public virtual int TurnsBackAt { get; set; } = 96;

    /// <summary>How far across the room the foot of its shaft is, in pixels: running right, it shoots up from here.</summary>
    [Export]
    public virtual int ShootsUpAt { get; set; } = 1152;

    /// <summary>How fast things fall here, in pixels an update each update.</summary>
    [Export]
    public virtual double Gravity { get; set; } = 0.109375;

    /// <summary>The fastest it runs, in pixels an update, at which it is heard and glows.</summary>
    private static readonly Pixels TopSpeed = Pixels.FromWhole(8);

    /// <summary>The speed at which its legs are first shown going faster, in pixels an update.</summary>
    private static readonly Pixels FastSpeed = Pixels.FromWhole(4);

    /// <summary>How much faster it runs each update until it is at its fastest.</summary>
    private static readonly Pixels Acceleration = Pixels.FromNumber(1 / 16.0);

    /// <summary>The fastest it falls, in pixels an update.</summary>
    private static readonly Pixels FastestFall = Pixels.FromWhole(10);

    /// <summary>The updates each frame of the speed glow shows before the next; it stays on its last, brightest frame.</summary>
    private const int SpeedGlowFrameUpdates = 16;

    /// <summary>The frames of its speed glow, each the colours of its pictures it shows changed.</summary>
    private ColourSwap[][] _speedGlow = [];

    /// <summary>The frames of its shine glow, each the colours of its pictures it shows changed.</summary>
    private ColourSwap[][] _shineGlow = [];

    /// <summary>What it is doing now, each stage of it a state of its own.</summary>
    private readonly StateMachine<Dachora> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Dachora()
    {
        _doing = new StateMachine<Dachora>(this, new Waiting());
    }

    /// <summary>How many updates of its blink, or of its gathering itself, are left.</summary>
    private int _timer;

    /// <summary>How fast it goes the way it is going, in pixels an update: along the corridor, up the shaft or down it.</summary>
    private Pixels _speed;

    /// <summary>How much faster it shoots up each update, which itself grows.</summary>
    private Pixels _lift;

    /// <summary>
    /// How it meets sloped ground: by the middle of its body alone, where the ground holds things so, as the
    /// cartridge's enemies follow a slope by their middle and let the rest of them lie in it.
    /// </summary>
    private const SlopeTreatment OverGround = SlopeTreatment.ClimbUnderMiddle;

    /// <summary>Its trail of echoes, shown by the visuals under its node "Echoes", one for each place in the trail.</summary>
    private Afterimages _trail = new([]) { LastsUpdates = 1, Spacing = 1 };

    /// <summary>The timeline its echoes play, from the update it shot up; null before it ever has.</summary>
    private TimelinePlayer? _echoAnimation;

    /// <summary>The updates it has glowed for, since its run reached full speed or since it began to gather itself.</summary>
    private int _glowing;

    /// <summary>Whether its run began after a wall or the ceiling stopped it, and not from its blink or its turn.</summary>
    private bool _runAfterStop;

    /// <summary>The way it faces as its timelines are named: "left" or "right".</summary>
    protected virtual string Side => Facing.Word();

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _speedGlow = ReadGlow(Values.GlowColours.Speed, "speed");
        _shineGlow = ReadGlow(Values.GlowColours.Shine, "shine");

        // Its echoes are its own pictures and lie as they do.
        _trail = new Afterimages(GetNode("Echoes").GetChildren().OfType<ActorVisual>())
        {
            LastsUpdates = Values.EchoUpdates, Spacing = Values.EchoSpacing, TakeTurns = true,
        };
        if (Values.PictureOffset is { } offset)
        {
            foreach (ActorVisual echo in _trail.Images)
                echo.PictureOffset = new Vector2I(offset.X, offset.Y);
        }
    }

    /// <summary>The frames of one of its glows, each the colours it changes; a glow of none is an error.</summary>
    /// <param name="glow">The frames as its data gives them, each colour by the one shown in its place.</param>
    /// <param name="name">What the glow is called, for the error.</param>
    /// <returns>The frames, each the colours it changes.</returns>
    protected virtual ColourSwap[][] ReadGlow(List<Dictionary<string, string>> glow, string name)
    {
        ColourSwap[][] frames = [.. glow.Select(ColourChange.SwapsFrom)];
        return frames.Length > 0 ? frames : throw new InvalidDataException($"The Dachora must be given at least one frame of its {name} glow.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Facing = StartsFacing;
        _speed = Pixels.Zero;
        _doing.ChangeTo(new Waiting());
        Play($"idle_{Side}");
        _trail.Clear();
        _echoAnimation = null;
        foreach (ActorVisual echo in _trail.Images)
        {
            echo.Bind(Room.Content);
            echo.SetShown(false);
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();

        StepEchoes();
    }

    /// <summary>Standing, until Samus comes near.</summary>
    private sealed class Waiting : State<Dachora>
    {
        /// <inheritdoc/>
        public override State<Dachora> Step(Dachora dachora)
        {
            Player samus = dachora.Room.Player;
            dachora.MoveDownBy(Pixels.FromWhole(1), OverGround);
            PixelOffset to = samus.Position - dachora.Position;
            if (Math.Abs(to.Y.Whole) >= dachora.StartsWithin.Y || Math.Abs(to.X.Whole) >= dachora.StartsWithin.X)
                return dachora._doing.Current;
            dachora.Play($"blink_{dachora.Side}", restart: true);
            dachora._timer = 120;
            dachora._doing.ChangeTo(new Blinking());
            dachora.Sound(dachora.Values.ActivationSound);
            return dachora._doing.Current;
        }
    }

    /// <summary>Blinking at her before its first run.</summary>
    private sealed class Blinking : State<Dachora>
    {
        /// <inheritdoc/>
        public override State<Dachora> Step(Dachora dachora)
        {
            if (--dachora._timer <= 0)
                dachora.BeginRun(afterStop: false);
            return dachora._doing.Current;
        }
    }

    /// <summary>Running along its corridor, faster and faster.</summary>
    private sealed class Running : State<Dachora>
    {
        /// <inheritdoc/>
        public override State<Dachora> Step(Dachora dachora)
        {
            dachora.Run();
            return dachora._doing.Current;
        }
    }

    /// <summary>Crouched at the foot of the shaft, gathering itself.</summary>
    private sealed class Charging : State<Dachora>
    {
        /// <inheritdoc/>
        public override State<Dachora> Step(Dachora dachora)
        {
            dachora.StepShineGlow();
            if (--dachora._timer > 0)
                return dachora._doing.Current;
            dachora.Play($"shinespark_{dachora.Side}", restart: true);
            (dachora._speed, dachora._lift) = (Pixels.Zero, Pixels.Zero);
            dachora._doing.ChangeTo(new Shinesparking());
            dachora.Position -= PixelOffset.FromWhole(0, 8);
            dachora.Sound(dachora.Values.LaunchSound);
            // Its trail begins again: every echo gone, and all of them playing the timeline afresh.
            dachora._echoAnimation = new TimelinePlayer(dachora.Timelines.Get($"shinespark_{dachora.Side}"));
            dachora._trail.Clear();
            return dachora._doing.Current;
        }
    }

    /// <summary>Shooting straight up the shaft.</summary>
    private sealed class Shinesparking : State<Dachora>
    {
        /// <inheritdoc/>
        public override State<Dachora> Step(Dachora dachora)
        {
            dachora.StepShineGlow();
            // An echo is left where it stands, before it moves, once every so many updates as it shoots up.
            dachora._trail.LeaveAt(dachora.Position);

            // It gathers speed faster and faster on the way up.
            dachora._lift += Pixels.FromNumber(dachora.Gravity);
            dachora._speed += dachora._lift;
            Pixels rise = dachora._speed.Whole >= 15 ? dachora._speed.WithWhole(15) : dachora._speed;
            if (!dachora.MoveDownBy(-rise).Blocked)
                return dachora._doing.Current;
            dachora.Facing = dachora.Facing.Opposite();
            dachora.Play($"falling_{dachora.Side}", restart: true);
            dachora._speed = Pixels.Zero;
            dachora._doing.ChangeTo(new Falling());
            dachora.ShowColours([]);
            dachora.Sound(dachora.Values.CeilingSound);
            return dachora._doing.Current;
        }
    }

    /// <summary>Falling back from the ceiling.</summary>
    private sealed class Falling : State<Dachora>
    {
        /// <inheritdoc/>
        public override State<Dachora> Step(Dachora dachora)
        {
            dachora._speed += Pixels.FromNumber(dachora.Gravity);
            if (dachora._speed >= FastestFall)
                dachora._speed = FastestFall;
            if (dachora.MoveDownBy(dachora._speed).Blocked)
                dachora.BeginRun(afterStop: true);
            return dachora._doing.Current;
        }
    }

    /// <summary>
    /// One update of its echoes: each counts down its life, and while it lasts shows on the updates of one parity of
    /// the short count, the first place of the trail on odd ones, the next on even ones, and so on by turns; and all
    /// of them step on through the timeline they play.
    /// </summary>
    protected virtual void StepEchoes()
    {
        _echoAnimation?.Step();
        _trail.Step(Position, Room.Clock.ShortUpdates, _echoAnimation?.Shown);
    }

    /// <summary>Starts a run from rest: after a wall or the ceiling stopped it, or not.</summary>
    /// <param name="afterStop">Whether something had stopped it: such a run is silent and shows no glow at its fastest.</param>
    protected virtual void BeginRun(bool afterStop)
    {
        (_speed, _glowing, _runAfterStop) = (Pixels.Zero, 0, afterStop);
        _doing.ChangeTo(new Running());
        Play($"running_{Side}", restart: true);
        ShowColours([]);
    }

    /// <summary>One update of its run: it speeds up, follows the ground, and turns or shoots up where its run ends.</summary>
    protected virtual void Run()
    {
        // At full speed a run from its blink or its turn is heard and glows the colours of speed, as Samus does,
        // brighter and brighter; a run after a wall or the ceiling stopped it is silent and shows no glow.
        if (_speed >= TopSpeed && !_runAfterStop)
        {
            int update = ++_glowing;
            if (update == 1)
                Sound(Values.SpeedSound);
            ShowColours(_speedGlow[Math.Min((update - 1) / SpeedGlowFrameUpdates, _speedGlow.Length - 1)]);
        }

        MoveDownBy(Pixels.FromWhole(1), OverGround);
        if (_speed < TopSpeed)
        {
            _speed += Acceleration;
            if (_speed == FastSpeed)
                Play($"running_fast_{Side}", restart: true);
            else if (_speed == TopSpeed)
                Play($"running_very_fast_{Side}", restart: true);
        }

        bool right = Facing == Facing.Right;
        bool hitWall = MoveAcrossBy(right ? _speed : -_speed, OverGround).Blocked;
        if (right)
        {
            if (hitWall)
            {
                Sound(Values.SpeedStopSound);
                Facing = Facing.Left;
                BeginRun(afterStop: true);
                return;
            }

            if (Position.X.Whole < ShootsUpAt)
                return;
            Play($"charge_{Side}", restart: true);
            (_timer, _speed, _glowing) = (60, Pixels.Zero, 0);
            _doing.ChangeTo(new Charging());
            Position += PixelOffset.FromWhole(0, 8);
            Sound(Values.ChargeSound);
            return;
        }

        if (!hitWall && Position.X.Whole >= TurnsBackAt)
            return;
        Facing = Facing.Right;
        BeginRun(afterStop: false);
    }

    /// <summary>Shows the shine glow's next frame, each update it gathers itself and flies: its frames over and over.</summary>
    protected virtual void StepShineGlow() => ShowColours(_shineGlow[_glowing++ % _shineGlow.Length]);

    /// <summary>Shows its pictures with the colours given changed; none shows them in their own colours. Its echoes keep their own.</summary>
    /// <param name="swaps">Each colour changed and what it is shown as, in place of those given last.</param>
    protected virtual void ShowColours(IReadOnlyList<ColourSwap> swaps)
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.Recolour(nameof(Dachora), swaps);
    }
}
