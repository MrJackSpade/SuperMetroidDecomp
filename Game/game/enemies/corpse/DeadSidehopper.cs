using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The Sidehopper the giant Metroid feeds on. It is alive when Samus arrives, hopping across the room, and goes on
/// hopping with the Metroid on its back; then the life drains out of it, its colour going a shade at a time, and it
/// is a husk: solid, and crumbling to dust when Samus comes to rest against it, shoots it or touches it. One placed
/// already dead is a husk from the start.
/// </summary>
/// <remarks>
/// Its timelines are "idle", "hopping", whose cue "end_hop" ends a hop, "corpse" and "initially_dead". Its "Solid"
/// collider is the husk's, and is only there once it is one. Its data's "drain" lists the change of its colours each
/// step of its draining shows, from the stage after the Metroid latches on, the last the husk's; "drained" is the
/// change one placed already dead lies in, the room's other dead's colours (#4436).
/// </remarks>
[ModOverridable]
public partial class DeadSidehopper : Husk
{
    /// <inheritdoc/>
    public override DeadSidehopperValues Values => (DeadSidehopperValues)base.Values;

    /// <inheritdoc/>
    protected override DeadSidehopperValues NewValues() => new();

    /// <summary>Whether it is a husk from the start.</summary>
    [Export]
    public virtual bool AlreadyDead { get; set; }

    /// <summary>It starts to hop once the view's left edge is left of this, in the room's pixels.</summary>
    [Export]
    public virtual int WakesWhenViewLeftOf { get; set; } = 513;

    /// <summary>Left of this, in the room's pixels, it hops through open air above a level floor; right of it, over the room's terrain.</summary>
    [Export]
    public virtual int TerrainFrom { get; set; } = 544;

    /// <summary>
    /// Where it stands alive as its room is set up, in the room's pixels, wherever it was placed, as the cartridge
    /// puts its victim there; the level floor it hops on left of <see cref="TerrainFrom"/> is at this height.
    /// </summary>
    [Export]
    public virtual Vector2I StartPlace { get; set; } = new(488, 184);

    /// <summary>How far its body reaches up and down from its middle while it lives, in pixels; drained, its colliders are the husk's.</summary>
    [Export]
    public virtual int LivingHalfHeight { get; set; } = 21;

    /// <summary>Where its dust rises from, from its middle, in pixels.</summary>
    [Export]
    public virtual Vector2I DustFrom { get; set; } = new(-14, 16);

    /// <summary>How many shades its draining goes through.</summary>
    private const int DrainStages = 8;

    /// <summary>What its speed down grows by each update while it rises.</summary>
    private static readonly Pixels RisingGravity = Pixels.FromNumber(0.125);

    /// <summary>What it grows by each update while it falls.</summary>
    private static readonly Pixels FallingGravity = Pixels.FromNumber(0.5);

    /// <summary>The speeds it leaves the ground at, hop after hop.</summary>
    private static readonly PixelVelocity[] Launches =
    [
        new(Pixels.FromNumber(1.75), Pixels.FromWhole(-2)), new(Pixels.FromNumber(1.125), Pixels.FromWhole(-2)),
        new(Pixels.FromNumber(1.125), Pixels.FromWhole(-2)), new(Pixels.FromWhole(3), Pixels.FromWhole(-4)),
    ];

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<DeadSidehopper> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public DeadSidehopper()
    {
        _doing = new StateMachine<DeadSidehopper>(this, new WaitingForView());
    }

    /// <summary>How fast it moves in its hop, in pixels an update.</summary>
    private PixelVelocity _speed;

    /// <summary>The number in <see cref="Launches"/> of the speed its next hop leaves the ground at.</summary>
    private int _nextLaunch;

    /// <summary>How far down the room the level floor it first hops on is, in pixels.</summary>
    private int _floor;

    /// <summary>How many more updates its pause lasts, or the shade it is drained to.</summary>
    private int _timer;

    /// <summary>How far drained it is: none while it lives, <see cref="LatchedOn"/> once the Metroid has fed, <see cref="DrainStages"/> for a husk.</summary>
    private int _stage;

    /// <summary>The change of its colours each stage after <see cref="LatchedOn"/> shows, the husk's last.</summary>
    private ColourChange[] _drain = [];

    /// <summary>The change of its colours one placed already dead lies in.</summary>
    private ColourChange _drained = ColourChange.None;

    /// <summary>The name its draining's colours are shown under.</summary>
    private const string DrainColours = "drain";

    /// <summary>The stage the Metroid latches on at; each stage after it shows a step of the drain's colours.</summary>
    private const int LatchedOn = 1;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _drain = [.. Values.Drain.Select(ColourChange.From)];
        _drained = ColourChange.From(Values.Drained);
        if (_drain.Length != DrainStages - LatchedOn)
            throw new InvalidDataException($"The dead Sidehopper's data lists {_drain.Length} steps of its drain's colours, not {DrainStages - LatchedOn}.");
    }

    /// <summary>Shows <paramref name="colours"/> on its pictures, in place of the drain's colours shown before.</summary>
    /// <param name="colours">The change; one that changes nothing gives its pictures back their own colours.</param>
    [ModName("show_own_colours")]
    protected virtual void ShowColours(ColourChange colours)
    {
        if (Visual is { } visual)
            colours.ShowOn(visual, DrainColours);
    }

    /// <summary>The Metroid fed on it before Samus came back: it is gone from the room.</summary>
    public virtual void GoAsFedOn() => Vanish();

    /// <summary>The Metroid has fed: the life begins to drain out of it.</summary>
    public virtual void BeginDraining()
    {
        if (_stage == 0)
            _stage = 1;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// A hit that does it no harm only strikes it, as the cartridge's corpse marks every shot without an impact: no dud
    /// is shown, and a plasma beam flies on.
    /// </remarks>
    protected override Reaction ReactionTo(Hit hit, Collider part) => base.ReactionTo(hit, part) with { Touches = true };

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (_doing.Current is not Husk)
            return base.TakeHit(hit, part);
        Crumble();
        return HitResult.Touched;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (_doing.Current is not Husk)
            base.Touch(part);
        else
            Crumble();
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        LieWhole();
        if (AlreadyDead)
        {
            _stage = DrainStages;
            _doing.ChangeTo(new Husk());
            Play("initially_dead");
            ShowColours(_drained);
            return;
        }

        AlwaysActive = true;
        if (Solid is { } solid)
            solid.Enabled = false;
        (_stage, _nextLaunch) = (0, 0);
        _doing.ChangeTo(new WaitingForView());
        ShowColours(ColourChange.None);
        Position = PixelPosition.FromWhole(StartPlace.X, StartPlace.Y);
        _floor = StartPlace.Y;
        _huskHalfHeight = -MovingBody().Rect.Top;
        StandTall(LivingHalfHeight);
        _speed = new PixelVelocity(Pixels.FromNumber(0.375), Pixels.FromWhole(1));
        _timer = Values.DrainStepUpdates;
        Play("idle");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue != "end_hop")
            throw new InvalidOperationException($"The dead Sidehopper's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        if (_doing.Current is Landing)
            _doing.ChangeTo(_stage > 0 ? new Draining() : new BeginPause());
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();
    }

    /// <summary>It stands until the view has come near enough.</summary>
    private sealed class WaitingForView : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            if (deadSidehopper.Room.Camera.View.Left >= deadSidehopper.WakesWhenViewLeftOf)
                return deadSidehopper._doing.Current;
            deadSidehopper._doing.ChangeTo(new Hopping());
            deadSidehopper.Hop();
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>It is in the air.</summary>
    private sealed class Hopping : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            deadSidehopper.Hop();
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>It has come down, and its landing plays out.</summary>
    private sealed class Landing : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>The pause before its next hop is set.</summary>
    private sealed class BeginPause : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            deadSidehopper._timer = deadSidehopper.Values.PauseUpdates;
            deadSidehopper._doing.ChangeTo(new Pause());
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>It waits on the ground.</summary>
    private sealed class Pause : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            if (--deadSidehopper._timer > 0)
                return deadSidehopper._doing.Current;
            deadSidehopper._timer = deadSidehopper.Values.DrainStepUpdates;
            if (deadSidehopper._stage > 0)
            {
                deadSidehopper._doing.ChangeTo(new Draining());
                return deadSidehopper._doing.Current;
            }

            deadSidehopper._doing.ChangeTo(new Hopping());
            deadSidehopper.Play("idle", restart: true);
            deadSidehopper._speed = Launches[deadSidehopper._nextLaunch];
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>The life drains out of it where it stands.</summary>
    private sealed class Draining : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            if (--deadSidehopper._timer > 0)
                return deadSidehopper._doing.Current;
            deadSidehopper._timer = deadSidehopper.Values.DrainStepUpdates;
            deadSidehopper._stage++;
            // Latched on, it keeps the room's colours; each stage after shows its step of the drain's.
            if (deadSidehopper._stage > LatchedOn)
                deadSidehopper.ShowColours(deadSidehopper._drain[deadSidehopper._stage - LatchedOn - 1]);
            if (deadSidehopper._stage < DrainStages)
                return deadSidehopper._doing.Current;
            deadSidehopper.Play("corpse", restart: true);
            deadSidehopper._doing.ChangeTo(new Husk());
            deadSidehopper.StandTall(deadSidehopper._huskHalfHeight);
            deadSidehopper.AlwaysActive = false;
            if (deadSidehopper.Solid is { } solid)
                solid.Enabled = true;
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>It is a husk, which lies until it is disturbed and then crumbles.</summary>
    private sealed class Husk : State<DeadSidehopper>
    {
        /// <inheritdoc/>
        public override State<DeadSidehopper> Step(DeadSidehopper deadSidehopper)
        {
            deadSidehopper.StepHusk();
            return deadSidehopper._doing.Current;
        }
    }

    /// <summary>How far the husk's colliders reach up and down from its middle, as its data gives them.</summary>
    private int _huskHalfHeight;

    /// <summary>Has every collider of its reach <paramref name="halfHeight"/> up and down from its middle, as wide as before.</summary>
    /// <param name="halfHeight">How far each reaches up and down, in pixels.</param>
    protected virtual void StandTall(int halfHeight)
    {
        foreach (Collider part in EntityNode.CollidersOf(this))
            part.Rect = new PixelRect(part.Rect.Left, -halfHeight, part.Rect.Width, 2 * halfHeight);
    }

    /// <summary>Carries it through one update of a hop; when it comes down, the hop is over.</summary>
    protected virtual void Hop()
    {
        bool landed;
        if (Position.X.Whole >= TerrainFrom)
        {
            MoveAcrossBy(_speed.X);
            _speed = _speed.WithY(_speed.Y + (_speed.Y.IsNegative ? RisingGravity : FallingGravity));
            landed = MoveDownBy(_speed.Y).Blocked;
        }
        else
        {
            Position += new PixelOffset(_speed.X, Pixels.Zero);
            _speed = _speed.WithY(_speed.Y + (_speed.Y.IsNegative ? RisingGravity : FallingGravity));
            Position += new PixelOffset(Pixels.Zero, _speed.Y);
            landed = Position.Y.Whole >= _floor;
        }

        if (!landed)
            return;
        _nextLaunch = (_nextLaunch + 1) % Launches.Length;
        Play("hopping", restart: true);
        _doing.ChangeTo(new Landing());
    }

    /// <inheritdoc/>
    protected override PixelPosition DustAt() => DustBeside(DustFrom);
}
