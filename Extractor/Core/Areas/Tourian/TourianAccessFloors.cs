using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Areas.Tourian;

/// <summary>Spawns the room object that clears or crumbles the Tourian access floor (<see cref="TourianAccessObjectDefinitions"/>).</summary>
internal static partial class TourianAccessFloors
{
    /// <summary>Returns the change the room object for the requested floor state makes.</summary>
    /// <param name="floor">Whether the floor is cleared at once or crumbles row by row.</param>
    public static TerrainChange ForState(TourianAccessFloor floor) =>
        TourianAccessObjectDefinitions.Floors[floor];
}
