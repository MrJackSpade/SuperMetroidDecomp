using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// How its body moves while it fights: standing, walking, leaping and falling.
/// </content>
public partial class Torizo
{
    /// <summary>Whether its speed down is only its pressing on the ground at rest, so that meeting the ground is no landing.</summary>
    private bool _restingFall;

    /// <summary>
    /// How far down it feels for the ground as it walks, in pixels: one more than its stride, and as far as it ever
    /// feels from a leap until its next step, the speed of the leap being what the old game measures it by. Standing, it
    /// is its values' reach for that, from when they are read.
    /// </summary>
    private int _groundReach;

    /// <summary>The updates left before it turns about after a Samus who has got behind it; null while it is not to.</summary>
    private Countdown? _turnTowardSamus;

    /// <summary>The speed down it gains each update of the leap it is in.</summary>
    private Pixels _jumpGravity;

    /// <summary>The name of the timeline its leap lands with, as its timeline last said.</summary>
    private string _landing = "";

    /// <summary>Moves its body as what it is doing says.</summary>
    protected virtual void MoveBody()
    {
        _motion.Step();
    }

    /// <summary>It does not move of itself.</summary>
    private sealed class Still : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            return torizo._motion.Current;
        }
    }

    /// <summary>It walks, feeling for the ground under its stride and turning about when Samus has got behind it.</summary>
    private sealed class Walking : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            if (torizo._turnTowardSamus is { } wait)
            {
                wait = wait.Stepped();
                torizo._turnTowardSamus = wait;
                if (wait.IsOver)
                {
                    torizo._turnTowardSamus = null;
                    torizo.Play(torizo.TurnAbout(), restart: true);
                    return torizo._motion.Current;
                }
            }

            // It feels for the ground under its stride; with none there it falls.
            if (!torizo.MoveDownBy(Pixels.FromWhole(torizo._groundReach)).Blocked)
            {
                torizo.Play($"facing_{torizo.Side}_falling", restart: true);
                torizo.Velocity = PixelVelocity.Zero;
                torizo._groundReach = torizo.Values.StandingGroundReach;
                torizo.FallAtRest();
            }

            return torizo._motion.Current;
        }
    }

    /// <summary>It stands, and falls where nothing holds it up.</summary>
    private sealed class StandingStage : State<Torizo>
    {
        /// <inheritdoc/>
        public override string Name => "Standing";

        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            torizo.ApplyGravity();
            return torizo._motion.Current;
        }
    }

    /// <summary>It leaps, forward or back, until it lands.</summary>
    private sealed class Leaping : State<Torizo>
    {
        /// <inheritdoc/>
        public override State<Torizo> Step(Torizo torizo)
        {
            torizo.MoveAcrossBy(torizo.Velocity.X);
            torizo.SettleOnSlope();
            if (torizo.MoveDownBy(torizo.Velocity.Y).Blocked)
            {
                torizo.Play(torizo._landing, restart: true);
                torizo.FallAtRest();
                torizo.Room.Shake(torizo.Values.LandingShakeStrength, torizo.Values.LandingShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
                return torizo._motion.Current;
            }

            torizo.SetFall(torizo.Velocity.Y + torizo._jumpGravity);
            return torizo._motion.Current;
        }
    }

    /// <summary>Lets it fall, faster and faster; landing from a real fall shakes the room.</summary>
    protected virtual void ApplyGravity()
    {
        if (MoveDownBy(Velocity.Y).Blocked)
        {
            if (!Velocity.Y.IsNegative && !_restingFall)
            {
                Room.Shake(Values.LandingShakeStrength, Values.LandingShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
                FallAtRest();
            }

            return;
        }

        SetFall(Velocity.Y + Pixels.FromNumber(Values.StatueGravity));
    }

    /// <summary>Sets its speed down; any speed but the one it rests at means it is really falling.</summary>
    /// <param name="speed">Its speed down from now; up, where less than nothing.</param>
    protected virtual void SetFall(Pixels speed)
    {
        if (speed != Velocity.Y)
            _restingFall = false;
        Velocity = Velocity.WithY(speed);
    }

    /// <summary>Leaves it pressing down on the ground at rest.</summary>
    protected virtual void FallAtRest()
    {
        Velocity = Velocity.WithY(Pixels.FromNumber(Values.RestingFall));
        _restingFall = true;
    }

    /// <summary>Has it leave the ground, feeling as far for the ground as it ever does until its next step.</summary>
    /// <param name="across">Its speed across.</param>
    /// <param name="down">Its speed down as it leaves; up, being less than nothing.</param>
    /// <param name="timeline">The timeline it leaps by.</param>
    protected virtual void Leap(Pixels across, Pixels down, string timeline)
    {
        Velocity = new PixelVelocity(across, Velocity.Y);
        _groundReach = Values.FarthestGroundReach;
        SetFall(down);
        _jumpGravity = Pixels.FromNumber(Values.LeapGravity);
        Play(timeline, restart: true);
    }
}
