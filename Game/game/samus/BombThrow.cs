using Engine.Actors;
using Engine.Shared;

namespace Game;

/// <summary>
/// The movement one of her own bombs throws her by, whatever pose she is in: its first update only sets the rise, then
/// it carries her across, if to a side, by the throw's own move values, and up until gravity has worn the rise away.
/// Its parts are asked for in the order the cartridge's bomb jump runs them ($90:E025, $90:E032), by the state that
/// throws her in a pose of its own (<see cref="BombJumpingState"/>) and by what goes on of it beneath another pose
/// (<see cref="BombThrowBeneathAPose"/>).
/// </summary>
/// <param name="across">The way it throws her across: -1 left, 1 right, 0 straight up.</param>
public sealed class BombThrow(int across)
{
    /// <summary>Whether it has yet to set her rising.</summary>
    private bool _starting = true;

    /// <summary>On its first update, sets the rise and says so: it moves her nowhere on that one.</summary>
    public bool SetsRise(Player owner)
    {
        if (!_starting)
            return false;
        owner.Rise(owner.Medium.Speed(BombJumpingState.Speed));
        _starting = false;
        return true;
    }

    /// <summary>Carries her across, thrown to a side: she takes up whatever speed across she had and gains by the throw's values.</summary>
    public void MoveAcross(Player owner)
    {
        if (across == 0)
            return;
        Facing toward = across > 0 ? Facing.Right : Facing.Left;
        owner.Steer(owner.Moves(BombJumpingState.Moves));
        owner.Velocity = owner.Velocity.WithX(toward.Toward(owner.Velocity.X.Abs()));
        owner.MoveAcross();
    }

    /// <summary>Leaves her steering as the throw does where the top of the rise has ended it: thrown to a side, she goes on unsteered.</summary>
    public void LeaveAtTop(Player owner)
    {
        if (across != 0)
            owner.Steering = Steering.Unsteered;
    }

    /// <summary>
    /// Whether her input is given back on this update, to be asked from the next: her rise, before this update's move, is
    /// slower than a pixel an update.
    /// </summary>
    public static bool GivesInputBack(Player owner) => owner.IsRising && owner.Velocity.Y.Abs().Whole == 0;
}
