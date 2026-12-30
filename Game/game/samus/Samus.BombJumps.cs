using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>The throws her own bombs ask of her, and the hold a shot of hers puts on them.</content>
public partial class Samus
{
    /// <summary>What is left of the hold a shot of hers put on her own bombs.</summary>
    private Countdown _bombsHeldOff = Countdown.Over;

    /// <summary>What firing does to her: a beam or a missile holds her own bombs off her for its count.</summary>
    /// <param name="weapon">What was fired, by its name in her arsenal; a bomb holds nothing off.</param>
    /// <param name="shots">What the firing launched.</param>
    protected virtual void Fired(string weapon, IReadOnlyList<Projectile> shots)
    {
        if (weapon == Arsenal.Beam)
            _bombsHeldOff = Countdown.Of(Values.BeamHoldsBombsOffUpdates);
        else if (weapon is Arsenal.Missile or Arsenal.SuperMissile)
            _bombsHeldOff = Countdown.Of(Values.MissileHoldsBombsOffUpdates);
    }

    /// <summary>
    /// Throws her as a bomb of her own lies against her: straight up when the bomb was beneath her middle, and to the
    /// side away from it otherwise. The ball in her control is thrown as it is, and one already being thrown is
    /// thrown afresh. Upright she is thrown in a jump's pose from standing, a wall stop, a run, a crouch, a fall,
    /// walking backwards, a wall jump or the grapple, where the jump's body fits as the throw is taken
    /// (<see cref="BombJumpingState.EntersIn"/>); a jump, a spin, a turn and every other state refuse the throw, an
    /// upright throw under way among them. Thrown back by a hurt she is thrown in the knockback's pose once it has run
    /// out (<see cref="BombJumpingState.WaitsOut"/>).
    /// </summary>
    /// <param name="bomb">Where the bomb lies in the room, by its whole pixel across.</param>
    public virtual void BombJump(PixelPosition bomb)
    {
        // A shot just fired holds her own bombs off her, and so does her body being a weapon. A knockback waiting to
        // begin outranks the throw, as the cartridge's knockback clears the bomb's request as it begins.
        if (_bombsHeldOff.IsRunning || BodyPowers.Any(power => power.IsActive) || KnockbackWaits)
            return;

        // In another's hands, as a suit's light holds her, the throw waits and is asked for again as she is let go, as
        // the cartridge keeps a bomb's request until her movement next looks at it.
        if (State.InAnothersHands)
        {
            _bombThrowWaiting = bomb;
            return;
        }

        int away = Position.X.Whole - bomb.X.Whole;
        if (State is KnockedBackState)
        {
            Interrupt(_bombThrowAsked = BombJumpingState.Of(this, away, BombJumpingState.ThrowPose.Hurt));
            return;
        }

        // Any other hit's throw is not given up for a bomb's.
        if (Thrown is not null)
            return;
        if (State is CrawlingState or BombJumpingState { Pose: BombJumpingState.ThrowPose.Ball })
        {
            Interrupt(_bombThrowAsked = BombJumpingState.Of(this, away, ballWasAirborne: MovesAsAirborne,
                ball: State as CrawlingState ?? (State as BombJumpingState)?.Ball));
            return;
        }

        if (TakesUprightBombJump)
        {
            Interrupt(_bombThrowAsked = BombJumpingState.Of(this, away, BombJumpingState.ThrowPose.Jump,
                outOfTheFrontView: State is StandingForwardState or CrystalFlashState { IsInTheFrontView: true }));
        }
    }

    /// <summary>The throw her bombs last asked for, which may still wait to be taken (<see cref="BombJump"/>).</summary>
    private BombJumpingState? _bombThrowAsked;

    /// <summary>Where the bomb lay that asked to throw her while she was in another's hands, asked again as she is let go.</summary>
    private PixelPosition? _bombThrowWaiting;

    /// <summary>
    /// Withdraws a throw her bombs asked for that has not been taken: a throw that ends by itself on the update a bomb
    /// asks for another loses the asking, as the cartridge's end of a bomb jump clears the bomb's request, made earlier
    /// in that update, before her pose changes are taken.
    /// </summary>
    public virtual void WithdrawBombThrow()
    {
        if (_bombThrowAsked is { } asked)
            WithdrawInterruption(asked);
        _bombThrowAsked = null;
    }

    /// <summary>
    /// Whether what she is doing takes a bomb's throw upright: standing, in the front view too, stopped at a wall,
    /// running, crouching, falling, walking backwards, a wall jump or the grapple; and a crystal flash going on in the
    /// front view a suit left her in, as the cartridge goes by her pose, the suit's standing one, and not by the flash's movement. Every
    /// other state turns it down.
    /// </summary>
    public virtual bool TakesUprightBombJump => State is StandingState or StandingForwardState or WallStoppedState or RunningState or CrouchingState
        or FallingState or MoonwalkingState or WallJumpingState or GrapplingState or CrystalFlashState { IsInTheFrontView: true };
}
