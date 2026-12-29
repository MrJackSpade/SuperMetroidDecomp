using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Rio: it hovers until Samus comes within reach across, then swoops down at her in an arc. If the swoop bottoms
/// out above her it drifts on toward her until it is level with her. Then, or on meeting anything solid, it climbs
/// back up until it meets the ceiling, and settles again.
/// </summary>
/// <remarks>
/// Its timelines are "idle", "swoop_start", whose cue "finished" lets "swoop" follow it, "land", whose cue
/// "finished" ends the landing, and "hover".
/// </remarks>
[ModOverridable]
public partial class Rio : Enemy
{
    /// <inheritdoc/>
    public override RioValues Values => (RioValues)base.Values;

    /// <inheritdoc/>
    protected override RioValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Rio> _doing;

    /// <summary>A Rio, hovering.</summary>
    public Rio() => _doing = new StateMachine<Rio>(this, new Waiting());

    /// <summary>Whether a timeline has given the cue "finished" that nothing has yet acted on.</summary>
    private bool _finished;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("idle");

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "finished")
            _finished = true;
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // The original draws a number for every Rio every update and uses none of them; later draws depend on it.
        Random.Next();
        _doing.Step();
    }

    /// <summary>It hovers until Samus is within reach across.</summary>
    private sealed class Waiting : State<Rio>
    {
        /// <inheritdoc/>
        public override State<Rio> Step(Rio rio)
        {
            if (!rio.PlayerWithinAcross(rio.Values.Reach))
                return this;
            rio.Velocity = new PixelVelocity(
                rio.TowardPlayer.Toward(Pixels.FromNumber(rio.Values.AcrossSpeed)), Pixels.FromNumber(rio.Values.DiveSpeed));
            rio.Play("swoop_start");

            // Its cry is heard only when the swoop begins inside the window in which enemies take turns.
            if (rio.IsWithinTurnReach)
                rio.Sound(rio.Values.DiveSound);
            return new Swooping();
        }
    }

    /// <summary>It swoops down, its fall slowing, until it bottoms out or meets something.</summary>
    private sealed class Swooping : State<Rio>
    {
        /// <inheritdoc/>
        public override State<Rio> Step(Rio rio)
        {
            if (rio.MoveAcross(rio.MovesAcross).Blocked)
            {
                rio.Velocity = new PixelVelocity(-rio.Velocity.X, -rio.Velocity.Y);
                return new Climbing();
            }

            if (rio.MoveDown(rio.Moves).Blocked)
            {
                rio.Velocity = rio.Velocity.WithY(-rio.Velocity.Y);
                return new Climbing();
            }

            rio.Velocity = rio.Velocity.WithY(rio.Velocity.Y - Pixels.FromNumber(rio.Values.Lift));
            if (rio.Velocity.Y.IsNegative)
            {
                Pixels across = rio.Velocity.X;
                rio.Velocity = PixelVelocity.Zero;
                return new Drifting(across);
            }

            if (rio._finished)
            {
                rio._finished = false;
                rio.Play("swoop");
            }

            return this;
        }
    }

    /// <summary>It bottomed out above Samus, and drifts toward her until it is level with her.</summary>
    /// <param name="savedAcross">The speed across it swooped with, taken back as it climbs.</param>
    private sealed class Drifting(Pixels savedAcross) : State<Rio>
    {
        /// <inheritdoc/>
        public override State<Rio> Step(Rio rio)
        {
            // Level with Samus, it takes back the speed across it swooped with and starts its climb.
            if (rio.Position.Y.Whole >= rio.Target.Y.Whole)
            {
                rio.Velocity = new PixelVelocity(savedAcross, -Pixels.FromNumber(rio.Values.ReturnSpeed));
                return new Climbing();
            }

            // As the cartridge has it: the aim between whole pixels, counting up from right, and a pixel along its
            // sine across and along its sine a quarter turn on down, in 256ths of a pixel.
            int aim = CartridgeAngles.AimAngle(rio.Target.X.Whole - rio.Position.X.Whole, rio.Target.Y.Whole - rio.Position.Y.Whole);
            rio.Velocity = new PixelVelocity(
                CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(256, aim)),
                CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(256, aim + 64)));
            rio.MoveAcross(rio.MovesAcross);
            rio.MoveDown(rio.Moves);
            return this;
        }
    }

    /// <summary>It climbs, faster and faster, until it meets the ceiling.</summary>
    private sealed class Climbing : State<Rio>
    {
        /// <inheritdoc/>
        public override State<Rio> Step(Rio rio)
        {
            if (rio.MoveAcross(rio.MovesAcross).Blocked)
                rio.Velocity = rio.Velocity.WithX(-rio.Velocity.X);
            if (rio.MoveDown(rio.Moves).Blocked)
            {
                // An animation's finish is kept until it is taken: one its swoop's opening gave after a wall or the
                // floor turned it back ends its landing at once.
                rio.Play("land");
                return new Landing();
            }

            rio.Velocity = rio.Velocity.WithY(rio.Velocity.Y - Pixels.FromNumber(rio.Values.Lift));
            return this;
        }
    }

    /// <summary>It settles at the ceiling, until its timeline's cue "finished".</summary>
    private sealed class Landing : State<Rio>
    {
        /// <inheritdoc/>
        public override State<Rio> Step(Rio rio)
        {
            if (!rio._finished)
                return this;
            rio._finished = false;
            rio.Play("hover");
            return new Waiting();
        }
    }
}
