using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A fly: it wheels in a figure of eight until Samus comes near across, then dives at where she is, pulls out as it
/// passes her height, climbs away for as long as it dived, and after a short rest may dive again. The Mellow, the
/// Mella and the Maridia fly are all this scene with their own data files. Nothing in the room stops it.
/// </summary>
/// <remarks>Its timeline is "flying".</remarks>
[ModOverridable]
public partial class Fly : Enemy
{
    /// <inheritdoc/>
    public override FlyValues Values => (FlyValues)base.Values;

    /// <inheritdoc/>
    protected override FlyValues NewValues() => new();

    /// <summary>A quarter and a half of a turn, in 256ths of a turn.</summary>
    private const int QuarterTurn = 64, HalfTurn = 128;

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It wheels in its figure of eight, and once rested dives when Samus is near across.</summary>
        Wheeling,

        /// <summary>It flies straight at where Samus was, until it passes the height she was at.</summary>
        Diving,

        /// <summary>It flies on across and back up, for as long as it dived.</summary>
        Climbing,
    }

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>How far round the circle it wheels on it is, in 256ths of a turn, never a whole turn.</summary>
    private int _angle;

    /// <summary>Whether its angle counts down, round the second circle of its eight, and not up, round the first.</summary>
    private bool _anticlockwise;

    /// <summary>The updates of wheeling left before it may dive again; over when it has yet to dive.</summary>
    private Countdown _rest = Countdown.Over;

    /// <summary>The updates left of its climb out of a dive.</summary>
    private Countdown _climb;

    /// <summary>How many updates its dive has taken, which its climb is timed by.</summary>
    private int _divedFor;

    /// <summary>The pixel row of the room Samus was on as it began its dive, which it pulls out past.</summary>
    private int _targetRow;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("flying");

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Every fly draws a number every update and uses none of them, as the original's do.
        Random.Next();
        switch (_doing)
        {
            case Doing.Wheeling:
                if (_rest.IsRunning)
                {
                    _rest = _rest.Stepped();
                }
                else if (PlayerWithinAcross(Values.Reach))
                {
                    // As the cartridge has it: the aim between whole pixels, counting up from right, and each speed
                    // along it in 256ths of a pixel, across by its cosine and down by its sine a half turn on.
                    int aim = CartridgeAngles.AimAngle(Target.X.Whole - Position.X.Whole, Target.Y.Whole - Position.Y.Whole);
                    Velocity = new PixelVelocity(
                        CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(Values.DiveAcrossSpeed * 256, aim + QuarterTurn)),
                        CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(Values.DiveDownSpeed * 256, aim + HalfTurn)));
                    _targetRow = Target.Y.Whole;
                    _divedFor = 0;
                    _doing = Doing.Diving;
                    return;
                }

                // Its wheeling turns one way round a circle and then the other way round the next, which draws the eight.
                // A pixel along the sine across and along the sine a quarter turn back down, in 256ths of a pixel.
                Position += new PixelOffset(
                    CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(256, _angle)),
                    CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(256, _angle - QuarterTurn)));
                _angle = Turns.Wrap(_angle + (_anticlockwise ? -Values.WheelStep : Values.WheelStep));
                if (_angle == 0)
                    _anticlockwise = !_anticlockwise;
                return;

            case Doing.Diving:
                Position += Velocity.OverOneUpdate;
                _divedFor++;
                bool passed = Velocity.Y.IsNegative ? Position.Y.Whole < _targetRow : Position.Y.Whole >= _targetRow;
                if (!passed)
                    return;
                Velocity = Velocity.WithY(-Velocity.Y);
                _climb = Countdown.Of(_divedFor + 1);
                _doing = Doing.Climbing;
                return;

            case Doing.Climbing:
                Position += Velocity.OverOneUpdate;
                _climb = _climb.Stepped();
                if (_climb.IsRunning)
                    return;
                _rest = Countdown.Of(Values.RestUpdates);
                _doing = Doing.Wheeling;
                _anticlockwise = false;
                return;

            default:
                throw new InvalidOperationException($"Undefined fly stage {_doing}.");
        }
    }
}
