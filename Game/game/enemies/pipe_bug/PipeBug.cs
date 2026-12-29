using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Zeb or a Zebbo: a bug that lives in a pipe. When Samus stands near and above its pipe it rises out, up to her
/// height, and shoots off across the room at her. Once it has flown out of view it is back in its pipe, and after a
/// pause is ready again.
/// </summary>
/// <remarks>Its timelines are "rising_left", "rising_right", "shooting_left" and "shooting_right".</remarks>
[ModOverridable]
public partial class PipeBug : Enemy
{
    /// <inheritdoc/>
    public override PipeBugValues Values => (PipeBugValues)base.Values;

    /// <inheritdoc/>
    protected override PipeBugValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own: waiting to be seen as it is placed in a room, and from then as it goes.</summary>
    private readonly StateMachine<PipeBug> _doing;

    /// <summary>A pipe bug, in its pipe and yet to be seen.</summary>
    public PipeBug() => _doing = new StateMachine<PipeBug>(this, new WaitingToBeSeen());

    /// <summary>Puts it in its pipe waiting, for play that is taken up partway.</summary>
    /// <param name="seen">Whether its pipe has come within the window in which enemies take turns, so that it watches for Samus.</param>
    internal virtual void TakeUpWaiting(bool seen) => _doing.ChangeTo(seen ? new WaitingForSamus() : new WaitingToBeSeen());

    /// <summary>Where it was placed, on whole pixels: its place in its pipe.</summary>
    private PixelPosition _pipe;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _pipe = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        Play("rising_left");
        Visual?.SetShown(false);
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It is in its pipe, which has yet to come within the window in which enemies take turns.</summary>
    private sealed class WaitingToBeSeen : State<PipeBug>
    {
        /// <inheritdoc/>
        public override State<PipeBug> Step(PipeBug bug) =>
            // It starts watching for Samus once its pipe is inside the window in which enemies take turns.
            bug.IsWithinTurnReach ? new WaitingForSamus() : this;
    }

    /// <summary>It is in its pipe, unseen, until Samus is near and above.</summary>
    private sealed class WaitingForSamus : State<PipeBug>
    {
        /// <inheritdoc/>
        public override State<PipeBug> Step(PipeBug bug)
        {
            int below = bug.Target.Y.Whole - bug.Position.Y.Whole;
            if (below >= 0 || below < -bug.Values.TriggerTop)
                return this;
            bug.Facing = bug.Target.X.Whole - bug.Position.X.Whole < 0 ? Facing.Left : Facing.Right;
            if (!bug.PlayerWithinAcross(bug.Values.TriggerWidth))
                return this;
            bug.Visual?.SetShown(true);
            bug.Play(bug.Facing == Facing.Left ? "rising_left" : "rising_right");
            return new Emerging();
        }
    }

    /// <summary>It rises out of its pipe until it is above Samus's height and well clear of the pipe.</summary>
    private sealed class Emerging : State<PipeBug>
    {
        /// <inheritdoc/>
        public override State<PipeBug> Step(PipeBug bug)
        {
            // It rises a pixel an update, and two on the update the fine part of its height is nothing; that fine
            // part is counted down by one each update, apart from the rise.
            Pixels y = bug.Position.Y;
            int fine = y.Fraction;
            bug.Position = new PixelPosition(
                bug.Position.X, Pixels.FromParts(y.Whole - (fine == 0 ? 2 : 1), (fine + Pixels.FractionsPerPixel - 1) % Pixels.FractionsPerPixel));
            if (bug._pipe.Y.Whole - bug.Values.EmergenceHeight < bug.Position.Y.Whole || bug.Position.Y.Whole >= bug.Target.Y.Whole)
                return this;
            bug.Play(bug.Facing == Facing.Left ? "shooting_left" : "shooting_right");
            return new Flying();
        }
    }

    /// <summary>It shoots off straight across, until it is out of view.</summary>
    private sealed class Flying : State<PipeBug>
    {
        /// <inheritdoc/>
        public override State<PipeBug> Step(PipeBug bug)
        {
            bug.Position += PixelOffset.FromWhole(bug.Facing == Facing.Left ? -bug.Values.FlightStep : bug.Values.FlightStep, 0);

            // It flies on until its middle has passed the right edge of the enemies' view, or its body has wholly
            // passed the left, or the room's: the cartridge's square, and the display too without TAS SYNC (#4564).
            PixelRect view = bug.Room.ThingsView;
            int x = bug.Position.X.Whole;
            if (x >= 0 && x + bug.BodyHalfWidth >= view.Left && x < view.Right)
                return this;

            // Back in its pipe, the fine part of its height takes the number of its height in pixels.
            bug.Position = new PixelPosition(bug._pipe.X, Pixels.FromParts(bug._pipe.Y.Whole, bug._pipe.Y.Whole % Pixels.FractionsPerPixel));
            bug.Play("rising_left");
            bug.Visual?.SetShown(false);
            return new Resting(Countdown.Of(bug.Values.RespawnWait));
        }
    }

    /// <summary>It is back in its pipe, and pauses before it watches for Samus again. One given no time to pause stays as it is.</summary>
    /// <param name="rest">The updates left of its pause.</param>
    private sealed class Resting(Countdown rest) : State<PipeBug>
    {
        /// <summary>The updates left of its pause.</summary>
        private Countdown _rest = rest;

        /// <inheritdoc/>
        public override State<PipeBug> Step(PipeBug bug)
        {
            if (_rest.IsOver)
                return this;
            _rest = _rest.Stepped();
            return _rest.IsOver ? new WaitingForSamus() : this;
        }
    }
}
