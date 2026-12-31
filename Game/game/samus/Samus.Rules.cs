using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Engine.Values;

namespace Game;

/// <summary>
/// What the rest of her asks of how she moves, each a small rule of its own that a mod's code may take the place of, as
/// Super Metroid Redux's does (#4291, #5760).
/// </summary>
public partial class Samus
{
    /// <summary>
    /// Her turn's pictures: her turn standing with her arm level has its own, and every other turn the turn's. A standing turn
    /// is aimed as she aimed before it, as the cartridge takes a turn's pose from the pose she turns out of ($91:F8D3).
    /// </summary>
    /// <param name="turn">The turn she makes: on the ground, standing or crouched, or in the air.</param>
    /// <returns>How many updates each picture of it lasts, in order.</returns>
    public override int[] TurnPicturesFor(PlayerState turn) =>
        turn is TurningState { Crouched: false, BegunAiming: Aim.Forward } ? Values.StandingTurnPictures : Values.TurnPictures;

    /// <summary>Ends her momentum as a spin turns her, and her boost with it, the dash added into her speed already ($91:DE53).</summary>
    internal virtual void EndMomentumTurningInSpin() => EndMomentum();

    /// <summary>Lets her go as Draygon does: standing.</summary>
    public virtual void BeReleased() => ChangeState(StandingState.Of(this));

    /// <summary>
    /// Whether she passes through an enemy that would stop a move of hers. The cartridge's never does.
    /// </summary>
    /// <param name="enemy">What stands in her way.</param>
    /// <param name="downward">Whether the move goes down.</param>
    /// <returns>Whether she does.</returns>
    internal virtual bool PassesThrough(Enemy enemy, bool downward) => false;

    /// <summary>Whether her body is an attack of a kind now.</summary>
    /// <param name="kind">The kind, one of <see cref="HitKinds"/>.</param>
    /// <returns>Whether it is; not where her data gives her no such power.</returns>
    public virtual bool Strikes(string kind) => Power(kind) is { IsActive: true };

    /// <summary>Makes her body an attack of a kind for this update, where her data gives her that power.</summary>
    /// <param name="kind">The kind, one of <see cref="HitKinds"/>.</param>
    /// <returns>Whether her data does.</returns>
    public virtual bool Strike(string kind)
    {
        if (Power(kind) is not { } power)
            return false;
        power.IsActive = true;
        return true;
    }

    /// <summary>Has her count so many completed strides at a stage of her boost before the stage is done, beginning now.</summary>
    /// <param name="stage">The stage, from 0.</param>
    public virtual void BeginStage(int stage) => (_boostStage, _stridesLeft) = (stage, Values.BoostStrideCounts[stage]);

    /// <summary>The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.</summary>
    /// <remarks>
    /// Counted here and not by a <see cref="PictureCount"/>: the roll comes round again, each picture's length is taken
    /// from her speed as it begins, and the count is held, not stepped, while her speed has no part of a pixel.
    /// </remarks>
    private int _rollAt, _rollLeft = 1;

    /// <summary>Whether she began this update rolling on the ground in the spring ball where the roll counts as a run, counting the boost's stages.</summary>
    private bool _rolledFromStart;

    /// <summary>
    /// Moves the spring ball's roll on the ground on by one update where it counts as a run ($90:F6A0, $90:F6DA): each
    /// picture lasts three updates less her dash's whole pixels, seven under water without the gravity suit, at least
    /// one; it holds while her own speed across has no part of a pixel; and each roll completed counts as a stride of a
    /// run toward her boost.
    /// </summary>
    protected virtual void StepRoll()
    {
        if (Velocity.X.Abs().Fraction == 0)
        {
            _rollLeft = 1;
            return;
        }

        if (--_rollLeft > 0)
            return;
        _rollLeft = RollPictureLength;
        if (++_rollAt < BallRoll.Pictures)
            return;
        _rollAt = 0;
        _ = CountCompletedStride();
    }

    /// <summary>How long a picture of the spring ball's roll lasts now.</summary>
    protected virtual int RollPictureLength => BallRoll.PictureLength(DashSpeed.Whole,
        Room.Liquid is { } liquid && liquid.Type.Name == Game.Data.Liquids.Water && IsWhollyInLiquid && !Inventory.Can(Abilities.FreeInLiquid));
}
