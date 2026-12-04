using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Spaces of the rooms no one can reach, filled with the rock about them.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Fills with rock the spaces of the rooms that no one can reach and a view wider than the cartridge's shows open
    /// (the owner's, #4409: "the space behind this door needs to be filled in with solid rock tiles during import, it
    /// doesn't make sense to leave it open when the camera cant realistically block here"). West Ocean's passage
    /// between its doors at columns 48 and 79, behind the door to the Bowling Alley's path, is entered by no room's
    /// door: its own two doors lead out of it alone. The passage, with the ragged rock about it and the pits in its
    /// floor, is the plain rock of the cave about it. The Plasma Spark Room's pocket behind its door to Kassiuz's room
    /// (the owner's, #4418: "this area behind the door should be excluded from export, theres no reason to see it in
    /// this room"), entered by no room's door, the second door there leading out of it alone, open to the room's top
    /// and nowhere else: it and the rock's ragged edges about it are the plain rock below it.
    /// </summary>
    private void WriteFills()
    {
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.WestOcean))
            Layouts.FillShutIn(room, state, new Position16<RoomBlocks>(50, 34), (50, 35, 28, 11));
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.PlasmaSpark))
            Layouts.FillShutIn(room, state, new Position16<RoomBlocks>(45, 31), (49, 0, 14, 22), (50, 22, 13, 8));
    }
}
