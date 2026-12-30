using Engine.Actors;
using Engine.Actors.Components;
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

    /// <summary>A quarter of a turn, in 256ths of a turn.</summary>
    private const int QuarterTurn = 64;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Fly> _doing;

    /// <summary>A fly, wheeling.</summary>
    public Fly() => _doing = new StateMachine<Fly>(this, new Wheeling());

    /// <summary>The updates of wheeling left before it may dive again; over when it has yet to dive.</summary>
    private Countdown _rest;

    /// <summary>How far round the circle it wheels on it is, in 256ths of a turn, never a whole turn.</summary>
    private int _angle;

    /// <summary>Whether its angle counts down, round the second circle of its eight, and not up, round the first.</summary>
    private bool _anticlockwise;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("flying");

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Every fly draws a number every update and uses none of them, as the original's do.
        Random.Next();
        _doing.Step();
    }

    /// <summary>It wheels in its figure of eight, and once rested dives when Samus is near across.</summary>
    private sealed class Wheeling : State<Fly>
    {
        /// <inheritdoc/>
        public override State<Fly> Step(Fly fly)
        {
            if (fly._rest.IsRunning)
            {
                fly._rest = fly._rest.Stepped();
            }
            else if (fly.PlayerWithinAcross(fly.Values.Reach))
            {
                // As the cartridge has it: the aim between whole pixels, counting up from right, which is a quarter turn
                // short of a heading from straight down; and each speed split along that heading in 256ths of a pixel,
                // its speed across giving the part across and its speed down the part down.
                int aim = CartridgeAngles.AimAngle(fly.Target.X.Whole - fly.Position.X.Whole, fly.Target.Y.Whole - fly.Position.Y.Whole);
                int heading = aim + QuarterTurn;
                fly.Velocity = CartridgeAngles.AlongHeadingFromDown(fly.Values.DiveAcrossSpeed * 256, heading)
                    .WithY(CartridgeAngles.AlongHeadingFromDown(fly.Values.DiveDownSpeed * 256, heading).Y);
                return new Diving(fly.Target.Y.Whole);
            }

            // Its wheeling turns one way round a circle and then the other way round the next, which draws the eight.
            // A pixel along the sine across and along the sine a quarter turn back down, in 256ths of a pixel.
            fly.Position += CartridgeAngles.AlongHeadingFromUp(256, fly._angle).OverOneUpdate;
            fly._angle = Turns.Wrap(fly._angle + (fly._anticlockwise ? -fly.Values.WheelStep : fly.Values.WheelStep));
            if (fly._angle == 0)
                fly._anticlockwise = !fly._anticlockwise;
            return this;
        }
    }

    /// <summary>It flies straight at where Samus was, until it passes the height she was at.</summary>
    /// <param name="targetRow">The pixel row of the room Samus was on as it began its dive, which it pulls out past.</param>
    private sealed class Diving(int targetRow) : State<Fly>
    {
        /// <summary>How many updates its dive has taken, which its climb is timed by.</summary>
        private int _divedFor;

        /// <inheritdoc/>
        public override State<Fly> Step(Fly fly)
        {
            fly.Position += fly.Velocity.OverOneUpdate;
            _divedFor++;
            bool passed = fly.Velocity.Y.IsNegative ? fly.Position.Y.Whole < targetRow : fly.Position.Y.Whole >= targetRow;
            if (!passed)
                return this;
            fly.Velocity = fly.Velocity.WithY(-fly.Velocity.Y);
            return new Climbing(Countdown.Of(_divedFor + 1));
        }
    }

    /// <summary>It flies on across and back up, for as long as it dived.</summary>
    /// <param name="left">The updates left of its climb.</param>
    private sealed class Climbing(Countdown left) : State<Fly>
    {
        /// <summary>The updates left of its climb.</summary>
        private Countdown _left = left;

        /// <inheritdoc/>
        public override State<Fly> Step(Fly fly)
        {
            fly.Position += fly.Velocity.OverOneUpdate;
            _left = _left.Stepped();
            if (_left.IsRunning)
                return this;
            fly._anticlockwise = false;
            fly._rest = Countdown.Of(fly.Values.RestUpdates);
            return new Wheeling();
        }
    }
}
