using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Seized and carried by something, as Draygon carries her: she goes where she is taken and cannot move, but can
/// still aim and fire. Her struggle against what holds her is the grip's, which goes on whatever she does in it
/// (<see cref="Grip"/>).
/// </summary>
[ModOverridable]
public partial class GrabbedState : PlayerState, IPlayerLook
{
    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => "grabbed";

    /// <summary>
    /// How she holds herself in the grab, by what is held, asked in the cartridge's order: the attack with the way
    /// she faces and up or down aims diagonally; the attack with the way she faces alone fires; then either angle
    /// action aims; then the attack alone fires; then any direction is the moving pose; and nothing held is none.
    /// </summary>
    public virtual string Hold { get; private set; } = "forward";

    /// <summary>How she holds herself by what is held now, asked in the order <see cref="Hold"/> gives.</summary>
    /// <param name="owner">Samus, by what she holds and which way she faces.</param>
    /// <returns>"diagonal_up", "diagonal_down", "firing", "moving" or, for nothing held, "forward".</returns>
    protected virtual string HoldOf(Player owner)
    {
        GameInput input = owner.Input;
        bool attack = owner.IsShotHeld(input), up = input.IsHeld(GameAction.Up), down = input.IsHeld(GameAction.Down);
        bool left = input.IsHeld(GameAction.Left), right = input.IsHeld(GameAction.Right);
        bool outward = owner.Facing == Facing.Right ? right : left;
        if (attack && outward && up)
            return "diagonal_up";
        if (attack && outward && down)
            return "diagonal_down";
        if (attack && outward)
            return "firing";
        if (input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AimUp))
            return "diagonal_up";
        if (input.IsHeld(Actions.AngleDown))
            return "diagonal_down";
        if (attack)
            return "firing";
        return left || right || up || down ? "moving" : "forward";
    }

    /// <summary>The way each of her holds aims, as the cartridge's grabbed poses do: diagonally where she aims so, else level.</summary>
    /// <param name="hold">One of the names <see cref="Hold"/> takes.</param>
    /// <returns>The aim.</returns>
    protected virtual Aim AimOf(string hold) => hold switch
    {
        "diagonal_up" => Aim.DiagonalUp,
        "diagonal_down" => Aim.DiagonalDown,
        _ => Aim.Forward,
    };

    /// <summary>
    /// No shot leaves while she struggles, as the cartridge's moving pose in the grab has no way to shoot. Her weapons
    /// run all the same: an attack held then counts its charge, so letting it go fires the plain shot the press could
    /// not, from the hold she has by then.
    /// </summary>
    public override bool LaunchesShots => Hold != "moving";

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <summary>A knockback waits while she is in this state, as the cartridge refuses it here and tries again each update of its time.</summary>
    public override bool HoldsOffInterruptions => true;

    /// <summary>
    /// The upright body, taken where she is with no feeling for room and hers at once, as the cartridge sets the grabbed
    /// pose and its size outright as it seizes her: whatever holds her has her, whatever was about her.
    /// </summary>
    /// <param name="owner">Samus as she is seized; the form asked for is the same whatever she is.</param>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Player.Standing, Unfitted: true, AtOnce: true);

    /// <summary>
    /// Her own speed is at rest for as long as she is held. A dash's speed, and her run's momentum, are left as they
    /// are: the cartridge's hold touches neither, so one seized with a dash still on her, as out of a shinespark's
    /// windup, has it to carry her on her first move once she is free.
    /// </summary>
    /// <param name="owner">Samus as she is seized, whose speed is put to nothing.</param>
    public override void Enter(Player owner) => owner.BeGivenSpeed(PixelVelocity.Zero);

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        GameInput input = owner.Input;
        Hold = HoldOf(owner);
        owner.Aim = AimOf(Hold);

        // Her grapple beam still works: it holds while the button is held, though she does not swing from it.
        if (samus.Grapple is { } grapple)
        {
            bool wanted = input.IsHeld(Actions.UseGrapple);
            if (grapple.IsLatched && !wanted)
                grapple.Release();
            else if (wanted && samus.GrappleAskedAfresh(input))
                grapple.Fire(samus);
        }

        return null;
    }

    /// <summary>
    /// Let go, by her own struggle or by what held her, she is at rest up and down, neither rising nor falling,
    /// whatever she was doing as she was seized: the cartridge's release leaves her speed up and down with no way to
    /// it at all. One seized out of a shinespark's windup, which had set her rising, does not come out still rising.
    /// </summary>
    /// <param name="owner">Samus, whose grapple beam, if it is out, is let go of too.</param>
    public override void Exit(Player owner)
    {
        if (owner is Samus { Grapple: { IsOut: true } grapple })
            grapple.Release();
        owner.Drift();
    }
}
