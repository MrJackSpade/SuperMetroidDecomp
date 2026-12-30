using Engine.Shared;
using Engine.World;

namespace Game;

/// <summary>
/// What a room is asked of the power bombs in it, so that each thing that goes by a blast asks one question in one
/// place: Samus's scope, the sounds a blast turns away, Shaktool's path, the chainsaw's shot, which strikes their borders
/// too, Draygon's goop and Mother Brain's wait.
/// </summary>
public static class PowerBombBlasts
{
    /// <summary>Whether a power bomb lies or blasts in <paramref name="room"/>, its fuse burning or not.</summary>
    /// <param name="room">The room asked.</param>
    /// <returns>True where one does.</returns>
    public static bool AnyBombIn(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        return room.Projectiles.OfType<PowerBomb>().Any();
    }

    /// <summary>Whether a power bomb's blast is under way in <paramref name="room"/> (<see cref="PowerBomb.IsExploding"/>).</summary>
    /// <param name="room">The room asked.</param>
    /// <returns>True where one is.</returns>
    public static bool UnderWayIn(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        return room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.IsExploding);
    }

    /// <summary>
    /// Has every blast in <paramref name="room"/> that strikes its border on this update (<see cref="PowerBomb.StrikesItsBorder"/>)
    /// strike it with <paramref name="hit"/> too.
    /// </summary>
    /// <param name="room">The room whose blasts strike.</param>
    /// <param name="hit">What the blocks along each border are struck with, in place of the blast's own.</param>
    public static void StrikeBordersIn(Room room, Hit hit)
    {
        ArgumentNullException.ThrowIfNull(room);
        foreach (PowerBomb bomb in room.Projectiles.OfType<PowerBomb>().Where(bomb => bomb.StrikesItsBorder).ToList())
            bomb.StrikeBorder(room, hit);
    }

    /// <summary>Whether a blast in <paramref name="room"/> catches what lies at <paramref name="at"/> (<see cref="PowerBomb.Catches"/>).</summary>
    /// <param name="room">The room asked.</param>
    /// <param name="at">The place in the room of what asks, by its whole pixels.</param>
    /// <returns>True where one does.</returns>
    public static bool Catch(Room room, PixelPosition at)
    {
        ArgumentNullException.ThrowIfNull(room);
        return room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.Catches(at));
    }
}
