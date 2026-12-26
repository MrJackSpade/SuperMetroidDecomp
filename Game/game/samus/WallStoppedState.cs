using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Stopped against a wall she ran into, as the cartridge's wall-stop pose: she moves as she does standing, and her
/// input is asked in an order of its own. A jump from it is always a plain one, whatever is held. Forward with up
/// or down runs again aiming that way; down pressed crouches; back with an angle action walks her backwards aiming
/// that way, or turns her where walking backwards is switched off; up or an angle action alone stands her aiming;
/// back turns her; forward runs, aiming ahead. Anything else leaves her as she is.
/// </summary>
[ModOverridable]
public partial class WallStoppedState : PlayerState
{
    /// <inheritdoc/>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Player.Standing);

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        GameInput input = owner.Input;
        bool right = owner.Facing == Facing.Right;
        bool forward = input.IsHeld(right ? GameAction.Right : GameAction.Left);
        bool back = input.IsHeld(right ? GameAction.Left : GameAction.Right);
        bool aimUp = input.IsHeld(Actions.AimUp);
        bool angleUp = aimUp || input.IsHeld(Actions.AngleUp), angleDown = aimUp || input.IsHeld(Actions.AngleDown);

        if (owner.JumpPressed)
            return JumpingState.Of(owner);
        if (forward && input.IsHeld(GameAction.Up))
            return Aiming(owner, Aim.DiagonalUp, RunningState.Of(owner));
        if (forward && input.IsHeld(GameAction.Down))
            return Aiming(owner, Aim.DiagonalDown, RunningState.Of(owner));
        if (input.WasPressed(GameAction.Down) && owner.Values.CanCrouch)
            return owner.Crouch();
        if (back && (angleDown || angleUp))
        {
            // Not told to walk backwards, the chord turns her as back alone does.
            if (!input.IsHeld(Commands.Moonwalk))
                return TurningState.Of(owner);
            return Aiming(owner, angleDown ? Aim.DiagonalDown : Aim.DiagonalUp, MoonwalkingState.Of(owner));
        }

        if (input.IsHeld(GameAction.Up))
            return Aiming(owner, Aim.Up, StandingState.Of(owner));
        if (angleUp)
            return Aiming(owner, Aim.DiagonalUp, StandingState.Of(owner));
        if (angleDown)
            return Aiming(owner, Aim.DiagonalDown, StandingState.Of(owner));
        if (back)
            return TurningState.Of(owner);

        // Forward alone runs with her arm level, whatever the wall-stop aimed: the cartridge's aimed wall-stop poses
        // name the plain run for it.
        return forward ? Aiming(owner, Aim.Forward, RunningState.Of(owner)) : this;
    }

    /// <summary>What she goes into, taken up aiming a given way.</summary>
    /// <param name="owner">Samus, whose aim is set.</param>
    /// <param name="aim">The way she is to aim.</param>
    /// <param name="state">What she goes into, given back.</param>
    /// <returns>The state.</returns>
    protected virtual PlayerState Aiming(Player owner, Aim aim, PlayerState state)
    {
        owner.Aim = aim;
        return state;
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        owner.ComeToRest();
        owner.MoveAcross();
        bool grounded = owner.PressToGround();
        owner.StopAcross();
        return grounded ? null : FallingState.Of(owner, offFloor: true);
    }

    /// <summary>Left and right held together are read as the way behind: she turns from the wall.</summary>
    /// <param name="owner">Samus, facing the wall.</param>
    /// <returns>-1 for left, 1 for right.</returns>
    public override int ReadsBothAcross(Player owner) => -Forward(owner);
}
