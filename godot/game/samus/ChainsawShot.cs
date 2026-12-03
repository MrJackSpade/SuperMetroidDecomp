using Engine.World;

namespace Game;

/// <summary>
/// A shot of the Chainsaw (Wave, Spazer and Plasma switched on together, uncharged): unseen and still, it meets what
/// it lies in as it is fired, its Wave scan opening a blue door there, and from its next update on it is gone on any
/// update no power bomb is exploding through, as the cartridge's overread callback falls into the power bomb's (#4113).
/// While one is, it strikes what it touches, again each time it can be struck. It looks as it does until it has a look
/// of its own (#4369).
/// </summary>
public partial class ChainsawShot : WaveShot
{
    /// <summary>Whether its first update, on which it meets what it lies in whatever else, has been played.</summary>
    private bool _firstPlayed;

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.BeforeTravel(room);
        if (!_firstPlayed)
        {
            _firstPlayed = true;
            return;
        }

        if (!room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.IsExploding))
            Leave(room);
    }
}
