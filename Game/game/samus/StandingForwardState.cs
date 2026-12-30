using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;

namespace Game;

/// <summary>
/// Standing in the front view in her own hands, as an elevator leaves her: she stays so, moving nothing and firing
/// nothing, until right or left is held, which turns her to face that way, right before left. Nothing else she
/// presses changes it. She makes no step down in it, so she does not stand at an elevator's door.
/// </summary>
[ModOverridable]
public partial class StandingForwardState : PlayerState, IPlayerLook
{
    /// <summary>The look she is shown in.</summary>
    private readonly string _look;

    /// <summary>Whether she is turned to face the screen as she is put in it.</summary>
    private readonly bool _turns;

    /// <summary>Standing facing the screen.</summary>
    /// <param name="look">
    /// The look she stands in: the front view's own, or the one she is already shown in, which then goes on unbroken, as
    /// the last picture of her appearance does where a saved game is taken up.
    /// </param>
    /// <param name="turns">
    /// Whether she is turned to face the screen as she is put in it. Not when an elevator lets her go: she faces it
    /// already, in the body she boarded with, and nothing of her place changes.
    /// </param>
    public StandingForwardState(string look = "facing_forward", bool turns = true) => (_look, _turns) = (look, turns);

    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => _look;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>The front view's own body, taken with no feeling for room, as the cartridge sets the front pose outright.</summary>
    /// <param name="owner">Samus as she is let go; the form asked for is the same whatever she is.</param>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Samus.FacingForward, Unfitted: true);

    /// <summary>
    /// Put in it out of another body (a demo that starts her so), she turns to face the screen where she stands, as
    /// the cartridge's turn does; let go in the front view, as by an elevator, nothing of her place changes.
    /// </summary>
    /// <param name="owner">Samus, brought to rest with her aim made level.</param>
    public override void Enter(Player owner)
    {
        owner.BeGivenSpeed(PixelVelocity.Zero);
        // Facing the screen she aims nowhere: the aim she had is let go, and the turn out of it ends with her arm level,
        // as the cartridge's turn from the front view ends in the plain standing pose.
        owner.Aim = Aim.Forward;
        if (_turns)
            ((Samus)owner).TurnToFaceForward();
    }

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        bool right = owner.Input.IsHeld(GameAction.Right);
        if (!right && !owner.Input.IsHeld(GameAction.Left))
            return this;

        // The turn begins from the other way, in the upright body, and ends facing the way held. The upright body is
        // taken about her middle, as the cartridge only changes her body's size there: her feet are left above the
        // floor by the difference, and the turn's own press to the ground brings her down as it goes.
        owner.Facing = right ? Facing.Left : Facing.Right;
        owner.TrySetForm(Player.Standing, aroundMiddle: true);
        return TurningState.Of(owner);
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner) => null;

}
