using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Moonwalking: walking slowly backwards while the attack is held, still facing and firing the way she was. A jump
/// turns her round, and the turn becomes a spin jump while the jump and the way she walked stay held; a turn made
/// with the jump that runs out leaves her adrift in a spin with no jump begun.
/// </summary>
[ModOverridable]
public partial class MoonwalkingState : PlayerState, IPlayerLook
{
    /// <summary>The name of the move values she moonwalks by.</summary>
    public const string Moves = "moonwalking";

    /// <summary>A knockback that goes on carrying her as she moonwalks carries her by the moonwalk's own move values.</summary>
    public override string? MovesWhenThrown => Moves;

    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => "moonwalking";

    /// <inheritdoc/>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Player.Standing);

    /// <summary>The way she walks: against the way she faces.</summary>
    /// <param name="owner">Samus, by the way she faces.</param>
    /// <returns>-1 for left, 1 for right, as her intent has it.</returns>
    protected virtual int Backward(Player owner) => owner.Facing == Facing.Right ? -1 : 1;

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        // A turn keeps the aim she moonwalked in before this update's input, as the cartridge's turn takes its pose from
        // the moonwalk's; everything else takes the aim the input asks.
        Aim walked = owner.Aim;

        // A fresh press of down crouches her with her arm level, whatever angle is held, as the cartridge's moonwalk
        // takes the plain crouch before it reads an aim.
        if (owner.Values.CanCrouch && owner.Input.WasPressed(GameAction.Down))
        {
            owner.Aim = Aim.Forward;
            return owner.Crouch();
        }

        owner.Aim = ((Samus)owner).MoonwalkAim(angleDownFirst: owner.Facing == Facing.Left);
        if (owner.JumpPressed)
            return Turning(owner, walked, TurnWithJump(owner));
        int backward = Backward(owner);
        if (owner.Input.IsHeld(Commands.Moonwalk))
            return this;

        // With the attack let go she turns to go the way she walked, with the jump if it is held; steering the way
        // she faces, she runs.
        if (owner.Intent == backward)
            return Turning(owner, walked, owner.Input.IsHeld(GameAction.Jump) ? TurnWithJump(owner) : TurningState.Of(owner));
        return owner.Intent == 0 ? null : RunningState.Of(owner);
    }

    /// <summary>The turn <paramref name="turn"/>, made in the aim she <paramref name="walked"/> in.</summary>
    /// <param name="owner">Samus, whose aim is put back.</param>
    /// <param name="walked">Her aim before this update's input was read.</param>
    /// <param name="turn">The turn she makes, given back.</param>
    /// <returns>The turn.</returns>
    protected virtual TurningState Turning(Player owner, Aim walked, TurningState turn)
    {
        owner.Aim = walked;
        return turn;
    }

    /// <summary>
    /// The turn a moonwalk makes with the jump: a turn on the ground that the jump, pressed afresh or held with the
    /// way she then faces, makes a real jump of while it lasts, and that otherwise runs out into a spin with no jump
    /// begun, as the cartridge's does. She is then adrift in the spin's smaller body, drawn down with no fastest fall.
    /// </summary>
    /// <param name="owner">Samus, or the player.</param>
    /// <returns>The turn.</returns>
    protected virtual TurningState TurnWithJump(Player owner) => JumpTurn = TurningState.Of(owner, SpinJumpingState.Of(owner, SpinJumpingState.Start.Adrift));

    /// <summary>The turn with the jump this moonwalk asked for, if it asked for one: a turn whose shots leave from heights of its own.</summary>
    public virtual TurningState? JumpTurn { get; private set; }

    /// <summary>With everything let go, she stands.</summary>
    /// <param name="owner">Samus, who keeps the aim her input asked.</param>
    public override PlayerState? Unasked(Player owner) => StandingState.Of(owner);

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        // She gains speed backwards up to the moonwalk's top speed, without turning to face the way she goes.
        owner.StepDash(building: false);
        owner.Steer(owner.Moves(Moves), heading: owner.Facing.Opposite());
        owner.MoveAcross();
        if (owner.PressToGround())
            return null;

        // Walking off a floor, she falls facing the way she was going.
        owner.Facing = owner.Facing.Opposite();
        return FallingState.Of(owner, offFloor: true);
    }

    /// <summary>
    /// Left and right held together are read as the way behind while the attack is held, so she walks on backwards,
    /// and as the way ahead without it, which sets her running.
    /// </summary>
    /// <param name="owner">Samus, by the way she faces and whether she holds the attack.</param>
    /// <returns>-1 for left, 1 for right.</returns>
    public override int ReadsBothAcross(Player owner) => owner.IsShotHeld(owner.Input) ? -Forward(owner) : Forward(owner);
}
