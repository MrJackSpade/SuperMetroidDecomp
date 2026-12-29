using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Geega: a pipe bug that flies out sideways. When Samus is in front of its pipe it waits a moment and flies out
/// at her; as it nears her it dips and climbs back in one swoop, and flies on. Out of view, it is back in its pipe.
/// </summary>
/// <remarks>
/// Its timelines are "flying_left", "flying_right", "arcing_left" and "arcing_right". Its swoop follows the speed
/// curve its data names.
/// </remarks>
[ModOverridable]
public partial class Geega : Enemy
{
    /// <inheritdoc/>
    public override GeegaValues Values => (GeegaValues)base.Values;

    /// <inheritdoc/>
    protected override GeegaValues NewValues() => new();

    /// <summary>How far it flies each update, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 2;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Geega> _doing;

    /// <summary>A Geega, in its pipe.</summary>
    public Geega() => _doing = new StateMachine<Geega>(this, new WaitingForSamus());

    /// <summary>The curve its swoop falls and climbs by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>Where it was placed, on whole pixels: its place in its pipe.</summary>
    private PixelPosition _pipe;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _pipe = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        Position = _pipe;
        Play(Flying);
        Visual?.SetShown(false);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_curve is null)
            throw new InvalidOperationException($"The Geega \"{Name}\" is not in a room.");
        _doing.Step();
    }

    /// <summary>How far it flies across in an update, the way it faces.</summary>
    protected virtual PixelOffset StepAcross => new(Facing.Toward(Pixels.FromNumber(Speed)), Pixels.Zero);

    /// <summary>It is in its pipe, unseen, until Samus is in front of it.</summary>
    private sealed class WaitingForSamus : State<Geega>
    {
        /// <inheritdoc/>
        public override State<Geega> Step(Geega geega)
        {
            // Its own and not the engine's question: to its left, Samus exactly the distance off still counts.
            int ahead = geega.Target.X.Whole - geega.Position.X.Whole;
            bool inFront = geega.Facing == Facing.Left
                ? ahead < 0 && ahead >= -geega.Values.TriggerDistance
                : ahead >= 0 && ahead < geega.Values.TriggerDistance;
            if (!inFront || !geega.PlayerWithinDown(geega.Values.TriggerHeight))
                return this;
            geega.Visual?.SetShown(true);
            return new AboutToFly(Countdown.Of(geega.Values.EmergenceDelay));
        }
    }

    /// <summary>It is seen at its pipe, and waits a moment. One given no time to wait stays as it is.</summary>
    /// <param name="delay">The updates left before it flies out.</param>
    private sealed class AboutToFly(Countdown delay) : State<Geega>
    {
        /// <summary>The updates left before it flies out.</summary>
        private Countdown _delay = delay;

        /// <inheritdoc/>
        public override State<Geega> Step(Geega geega)
        {
            if (_delay.IsOver)
                return this;
            _delay = _delay.Stepped();
            if (_delay.IsRunning)
                return this;
            geega.Play(geega.Flying, restart: true);
            return new FlyingStraight(swooped: false);
        }
    }

    /// <summary>It flies straight: out until it is near Samus across, or, its swoop done, on until it is out of view.</summary>
    /// <param name="swooped">Whether its swoop is done.</param>
    private sealed class FlyingStraight(bool swooped) : State<Geega>
    {
        /// <inheritdoc/>
        public override string Name => swooped ? "FlyingOn" : "Flying";

        /// <inheritdoc/>
        public override State<Geega> Step(Geega geega)
        {
            geega.Position += geega.StepAcross;
            if (geega.GoneBackToPipe())
                return geega._doing.Current;
            if (swooped)
                return this;
            int toSamus = geega.Facing == Facing.Left
                ? geega.Position.X.Whole - geega.Target.X.Whole
                : geega.Target.X.Whole - geega.Position.X.Whole;
            if (toSamus >= geega.Values.SwoopDistance)
                return this;
            geega.Play(geega.Facing == Facing.Left ? "arcing_left" : "arcing_right", restart: true);
            return new Dipping(geega.Values.SwoopStartMark * SpeedCurve.PartsPerMark);
        }
    }

    /// <summary>It goes down into its swoop, slowing.</summary>
    /// <param name="place">Where on its curve its swoop begins, in 256ths of a mark: the speed there is how far down it moves.</param>
    private sealed class Dipping(int place) : State<Geega>
    {
        /// <summary>Where on its curve its swoop is.</summary>
        private int _place = place;

        /// <inheritdoc/>
        public override State<Geega> Step(Geega geega)
        {
            if (geega.GoneBackToPipe())
                return geega._doing.Current;
            geega.Position += geega.StepAcross;
            if (_place == 0)
                return new Climbing(_place);
            _place -= SpeedCurve.PartsPerMark;
            geega.Position += new PixelOffset(Pixels.Zero, geega._curve!.SpeedAt(_place));
            return this;
        }
    }

    /// <summary>It comes back up out of its swoop to the height of its pipe, quickening.</summary>
    /// <param name="place">Where on its curve its swoop is as the climb begins.</param>
    private sealed class Climbing(int place) : State<Geega>
    {
        /// <summary>Where on its curve its swoop is.</summary>
        private int _place = place;

        /// <inheritdoc/>
        public override State<Geega> Step(Geega geega)
        {
            if (geega.GoneBackToPipe())
                return geega._doing.Current;
            geega.Position += geega.StepAcross;
            _place += SpeedCurve.PartsPerMark;
            geega.Position -= new PixelOffset(Pixels.Zero, geega._curve!.SpeedAt(_place));
            if (geega.Facing == Facing.Left ? geega.Position.Y.Whole >= geega._pipe.Y.Whole : geega._pipe.Y.Whole < geega.Position.Y.Whole)
                return this;
            geega.Play(geega.Flying, restart: true);
            return new FlyingStraight(swooped: true);
        }
    }

    /// <summary>The name of its flying timeline for the way it faces.</summary>
    protected virtual string Flying => Facing == Facing.Left ? "flying_left" : "flying_right";

    /// <summary>Puts it back in its pipe if its middle has left the enemies' view, and returns whether it did.</summary>
    /// <returns>True where it was put back.</returns>
    protected virtual bool GoneBackToPipe()
    {
        if (Room.IsInView(Position.X.Whole, Position.Y.Whole))
            return false;
        Position = _pipe;
        _doing.ChangeTo(new WaitingForSamus());
        Play(Flying, restart: true);
        Visual?.SetShown(false);
        return true;
    }
}
