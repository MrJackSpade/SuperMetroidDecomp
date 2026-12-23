using Engine.Actors;
using Engine.Collision;

namespace Game;

/// <summary>
/// What is left of a bomb's throw that a suit's light was laid over, going on beneath the poses she is let go in: it moves
/// her in their place (<see cref="Player.MovedInsteadBy"/>), as the cartridge's suit changes her pose and her speeds and
/// leaves the bomb jump's movement. A throw that had yet to set her rising then does. One the light stopped has no rise
/// left: it moves her down by nothing, which finds no ground, and she falls. Her input is hers again when the throw gives
/// it back or is over, and input that asks her for another pose ends it (<see cref="EndByInput"/>).
/// </summary>
/// <param name="thrown">The throw, as far as it had come.</param>
public sealed class BombThrowBeneathAPose(BombThrow thrown) : IMovesInStead
{
    /// <summary>Whether this update's input has ended the throw.</summary>
    private bool _endedByInput;

    /// <summary>
    /// Ends the throw as this update's input asks her for another pose: it moves her nowhere on this update, as the
    /// cartridge drops a bomb's throw whose pose her input changes.
    /// </summary>
    public void EndByInput() => _endedByInput = true;

    /// <inheritdoc/>
    public PlayerState? Move(Player owner, PlayerState state)
    {
        if (_endedByInput)
        {
            End(owner);
            return null;
        }

        if (thrown.SetsRise(owner))
            return null;
        thrown.MoveAcross(owner);

        // Headed down, at the top or let fall on the update before, the throw is over before it moves her down.
        bool atTop = owner.TurnAtTop();
        if (atTop)
            thrown.LeaveAtTop(owner);
        if (atTop || owner.IsFalling)
        {
            End(owner);
            return null;
        }

        if (BombThrow.GivesInputBack(owner))
            owner.UnlockInputToState();
        bool rising = owner.IsRising;
        MoveResult moved = owner.MoveDownUnderGravity();
        if (moved.Blocked)
        {
            End(owner);
            return null;
        }

        return rising ? null : StandingForwardState.LetFall(owner);
    }

    /// <summary>Ends the throw: her pose moves her from her next update, her input is hers, and a throw a bomb has asked for since is lost with it.</summary>
    private static void End(Player owner)
    {
        owner.MovedInsteadBy = null;
        owner.UnlockInputToState();
        ((Samus)owner).WithdrawBombThrow();
    }
}
