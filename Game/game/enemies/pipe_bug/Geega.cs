using Engine.Actors;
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

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It is in its pipe, unseen, until Samus is in front of it.</summary>
        WaitingForSamus,

        /// <summary>It is seen at its pipe, and waits a moment.</summary>
        AboutToFly,

        /// <summary>It flies straight out until it is near Samus across.</summary>
        Flying,

        /// <summary>Its swoop is done, and it flies straight on until it is out of view.</summary>
        FlyingOn,

        /// <summary>It goes down into its swoop, slowing.</summary>
        Dipping,

        /// <summary>It comes back up out of its swoop to the height of its pipe, quickening.</summary>
        Climbing,
    }

    /// <summary>The curve its swoop falls and climbs by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>Where it was placed, on whole pixels: its place in its pipe.</summary>
    private PixelPosition _pipe;

    /// <summary>The updates left before it flies out, once it is seen.</summary>
    private Countdown _delay;

    /// <summary>Where on its curve its swoop is, in 256ths of a mark: the speed there is how far down or up it moves.</summary>
    private int _place;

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
        SpeedCurve curve = _curve ?? throw new InvalidOperationException($"The Geega \"{Name}\" is not in a room.");
        var across = new PixelOffset(Facing.Toward(Pixels.FromNumber(Speed)), Pixels.Zero);
        switch (_doing)
        {
            case Doing.WaitingForSamus:
                // Its own and not the engine's question: to its left, Samus exactly the distance off still counts.
                int ahead = Target.X.Whole - Position.X.Whole;
                bool inFront = Facing == Facing.Left ? ahead < 0 && ahead >= -Values.TriggerDistance : ahead >= 0 && ahead < Values.TriggerDistance;
                if (!inFront || !PlayerWithinDown(Values.TriggerHeight))
                    return;
                Visual?.SetShown(true);
                _delay = Countdown.Of(Values.EmergenceDelay);
                _doing = Doing.AboutToFly;
                return;

            case Doing.AboutToFly:
                if (_delay.IsOver)
                    return;
                _delay = _delay.Stepped();
                if (_delay.IsRunning)
                    return;
                Play(Flying, restart: true);
                _doing = Doing.Flying;
                return;

            case Doing.Flying or Doing.FlyingOn:
                Position += across;
                if (GoneBackToPipe() || _doing == Doing.FlyingOn)
                    return;
                int toSamus = Facing == Facing.Left ? Position.X.Whole - Target.X.Whole : Target.X.Whole - Position.X.Whole;
                if (toSamus >= Values.SwoopDistance)
                    return;
                _doing = Doing.Dipping;
                _place = Values.SwoopStartMark * SpeedCurve.PartsPerMark;
                Play(Facing == Facing.Left ? "arcing_left" : "arcing_right", restart: true);
                return;

            case Doing.Dipping:
                if (GoneBackToPipe())
                    return;
                Position += across;
                if (_place == 0)
                {
                    _doing = Doing.Climbing;
                    return;
                }

                _place -= SpeedCurve.PartsPerMark;
                Position += new PixelOffset(Pixels.Zero, curve.SpeedAt(_place));
                return;

            case Doing.Climbing:
                if (GoneBackToPipe())
                    return;
                Position += across;
                _place += SpeedCurve.PartsPerMark;
                Position -= new PixelOffset(Pixels.Zero, curve.SpeedAt(_place));
                if (Facing == Facing.Left ? Position.Y.Whole >= _pipe.Y.Whole : _pipe.Y.Whole < Position.Y.Whole)
                    return;
                _doing = Doing.FlyingOn;
                Play(Flying, restart: true);
                return;

            default:
                throw new InvalidOperationException($"Undefined Geega stage {_doing}.");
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
        _doing = Doing.WaitingForSamus;
        Play(Flying, restart: true);
        Visual?.SetShown(false);
        return true;
    }
}
