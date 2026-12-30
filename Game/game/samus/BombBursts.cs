using Engine.Shared;
using Engine.World;

namespace Game;

/// <summary>What a room is asked of the bursts of Samus's bombs in it, by the one thing that looks for them: Mother Brain's bomb.</summary>
public static class BombBursts
{
    /// <summary>Whether a burst in <paramref name="room"/> reaches into <paramref name="area"/> (<see cref="BombBurst.Reaches"/>).</summary>
    /// <param name="room">The room asked.</param>
    /// <param name="area">What asks, in room pixels.</param>
    /// <returns>True where one does.</returns>
    public static bool AnyReaches(Room room, PixelRect area)
    {
        ArgumentNullException.ThrowIfNull(room);
        return room.Projectiles.OfType<BombBurst>().Any(burst => burst.Reaches(area));
    }
}
