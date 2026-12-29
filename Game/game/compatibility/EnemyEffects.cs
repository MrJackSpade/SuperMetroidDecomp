using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// The effects that are among the enemies' shots on the cartridge: each holds one of the room's places while it plays,
/// so with none free it is not left, and it is gone once it is outside the enemies' view (<see cref="EnemyView.Extent"/>).
/// </summary>
public static class EnemyEffects
{
    /// <summary>Leaves one in <paramref name="room"/> at <paramref name="at"/>, by the data file of its timeline.</summary>
    /// <param name="room">The room it is left in.</param>
    /// <param name="file">The timeline's data file.</param>
    /// <param name="at">Where in the room it is left.</param>
    /// <returns>Whether the room had a place for it.</returns>
    public static bool Leave(Room room, string file, PixelPosition at)
    {
        ArgumentNullException.ThrowIfNull(room);
        return room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, file), at, holdsPlace: true, staysWithin: EnemyView.Extent));
    }
}
