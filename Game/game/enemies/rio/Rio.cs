using Engine.Actors;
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

    protected internal enum Doing
    {
        /// <summary>It hovers until Samus is within reach across.</summary>
        Waiting,

        /// <summary>It swoops down, its fall slowing, until it bottoms out or meets something.</summary>
        Swooping,

        /// <summary>It bottomed out above Samus, and drifts toward her until it is level with her.</summary>
        Drifting,

        /// <summary>It climbs, faster and faster, until it meets the ceiling.</summary>
        Climbing,

        /// <summary>It settles at the ceiling, until its timeline's cue "finished".</summary>
        Landing,
    }

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>The speed across it swooped with, kept while it drifts and taken back as it climbs.</summary>
    private Pixels _savedAcross;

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
        switch (_doing)
        {
            case Doing.Waiting:
                if (!PlayerWithinAcross(Values.Reach))
                    return;
                Velocity = new PixelVelocity(TowardPlayer.Toward(Pixels.FromNumber(Values.AcrossSpeed)), Pixels.FromNumber(Values.DiveSpeed));
                Play("swoop_start");
                _doing = Doing.Swooping;

                // Its cry is heard only when the swoop begins inside the window in which enemies take turns.
                if (IsWithinTurnReach)
                    Sound(Values.DiveSound);
                return;

            case Doing.Swooping:
                if (MoveAcross(MovesAcross).Blocked)
                {
                    Velocity = new PixelVelocity(-Velocity.X, -Velocity.Y);
                    _doing = Doing.Climbing;
                    return;
                }

                if (MoveDown(Moves).Blocked)
                {
                    Velocity = Velocity.WithY(-Velocity.Y);
                    _doing = Doing.Climbing;
                    return;
                }

                Velocity = Velocity.WithY(Velocity.Y - Pixels.FromNumber(Values.Lift));
                if (Velocity.Y.IsNegative)
                {
                    _savedAcross = Velocity.X;
                    Velocity = PixelVelocity.Zero;
                    _doing = Doing.Drifting;
                }
                else if (_finished)
                {
                    _finished = false;
                    Play("swoop");
                }

                return;

            case Doing.Drifting:
                // Level with Samus, it takes back the speed across it swooped with and starts its climb.
                if (Position.Y.Whole >= Target.Y.Whole)
                {
                    Velocity = new PixelVelocity(_savedAcross, -Pixels.FromNumber(Values.ReturnSpeed));
                    _doing = Doing.Climbing;
                    return;
                }

                // As the cartridge has it: the aim between whole pixels, counting up from right, and a pixel along its
                // sine across and along its sine a quarter turn on down, in 256ths of a pixel.
                int aim = CartridgeAngles.AimAngle(Target.X.Whole - Position.X.Whole, Target.Y.Whole - Position.Y.Whole);
                Velocity = new PixelVelocity(
                    CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(256, aim)),
                    CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(256, aim + 64)));
                MoveAcross(MovesAcross);
                MoveDown(Moves);
                return;

            case Doing.Climbing:
                if (MoveAcross(MovesAcross).Blocked)
                    Velocity = Velocity.WithX(-Velocity.X);
                if (MoveDown(Moves).Blocked)
                {
                    // An animation's finish is kept until it is taken: one its swoop's opening gave after a wall or the
                    // floor turned it back ends its landing at once.
                    Play("land");
                    _doing = Doing.Landing;
                }
                else
                {
                    Velocity = Velocity.WithY(Velocity.Y - Pixels.FromNumber(Values.Lift));
                }

                return;

            case Doing.Landing:
                if (!_finished)
                    return;
                _finished = false;
                Play("hover");
                _doing = Doing.Waiting;
                return;

            default:
                throw new InvalidOperationException($"Undefined Rio stage {_doing}.");
        }
    }
}
