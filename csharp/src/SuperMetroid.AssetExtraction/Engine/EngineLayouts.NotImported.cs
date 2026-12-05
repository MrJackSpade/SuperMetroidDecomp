using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Blocks of a room's level that are not imported: the back of a door that a view wider than the cartridge's shows,
/// which on the cartridge is never seen, as the door always stands at the edge of the view. Each is left drawing
/// nothing, in front or behind, black as though it did not exist; what it is to play stays, for what of the room's own
/// stands there, but for a door's cap, the far side of the door, which is rock as the cap stood, shut to everything: the Pants room's screen right of its double door, the East Pants room's place in its level past that
/// door, which the player in the Pants room never reaches, and on whose floor three of the Pants room's Puyos stand, whose
/// hops draw random numbers (the owner's, 2026-12-05, #4605: "Just don't import those blocks. Leave them "empty"
/// (black) as though they didn't exist"; "Only replace the section behind the right door").
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The areas of each room's level not imported, in blocks: left column, top row, width and height.</summary>
    private static readonly Dictionary<RoomDefinition, (int Left, int Top, int Width, int Height)[]> NotImported = new()
    {
        [RoomDefinitions.Pants] = [(16, 48, 16, 16)],
    };

    /// <summary>The levels read so far, each without the blocks not imported from it.</summary>
    private readonly Dictionary<RoomLevelId, InstalledRoomLevel> _imported = [];

    /// <summary>
    /// The level <paramref name="id"/> as the layouts are made from it: without the blocks not imported from it
    /// (<see cref="NotImported"/>), each drawing nothing.
    /// </summary>
    /// <exception cref="InvalidDataException">An area not imported lies outside the level, or two rooms that leave out blocks share the level.</exception>
    private InstalledRoomLevel Level(RoomLevelId id)
    {
        if (_imported.TryGetValue(id, out InstalledRoomLevel? kept))
            return kept;
        InstalledRoomLevel level = _levels.Get(id);
        RoomDefinition[] leaving = [.. States().Where(placed => placed.State.Level == id && NotImported.ContainsKey(placed.Room)).Select(placed => placed.Room).Distinct()];
        if (leaving.Length > 1)
            throw new InvalidDataException($"The rooms {string.Join(", ", leaving.Select(room => room.Name))} share a level and leave blocks of it out.");
        if (leaving.Length == 1)
            level = Without(level, NotImported[leaving[0]], leaving[0]);
        _imported[id] = level;
        return level;
    }

    /// <summary>
    /// <paramref name="level"/> with the blocks of <paramref name="areas"/> drawing nothing, in front or behind, each what
    /// it was to play but a door's cap, rock as the cap stood.
    /// </summary>
    /// <exception cref="InvalidDataException">An area lies outside the level.</exception>
    private static InstalledRoomLevel Without(InstalledRoomLevel level, (int Left, int Top, int Width, int Height)[] areas, RoomDefinition room)
    {
        int width = level.Size.X;
        RoomTerrainBlock[] foreground = [.. level.Foreground];
        RoomBlockAppearance[] background = [.. level.Background];
        foreach ((int left, int top, int across, int down) in areas)
        {
            if (left < 0 || top < 0 || left + across > width || top + down > level.Size.Y)
                throw new InvalidDataException($"The room {room.Name} leaves out blocks ({left}, {top}, {across}, {down}) outside its {width}x{level.Size.Y} level.");
            for (int y = top; y < top + down; y++)
            {
                for (int x = left; x < left + across; x++)
                {
                    foreground[y * width + x] = foreground[y * width + x] with { Appearance = RoomBlockAppearance.Nothing };
                    background[y * width + x] = RoomBlockAppearance.Nothing;
                }
            }

            // A door's cap there, its blocks along it from the one that answers a shot as the layout lays a cap
            // (DoorCapBlocks), is rock as the cap stood.
            for (int y = top; y < top + down; y++)
            {
                for (int x = left; x < left + across; x++)
                {
                    if (level.Foreground[y * width + x].Collision != RoomCollisionType.ShootableBlock)
                        continue;
                    (int alongX, int alongY) = level.Behaviors[y * width + x].In(room.Area).Shootable switch
                    {
                        ShootableReaction.BlueDoorCapLeft or ShootableReaction.BlueDoorCapRight => (0, 1),
                        ShootableReaction.BlueDoorCapUp or ShootableReaction.BlueDoorCapDown => (1, 0),
                        _ => (0, 0),
                    };
                    for (int part = 0; part < DoorCapBlocks && (alongX, alongY) != (0, 0); part++)
                    {
                        int capX = x + alongX * part, capY = y + alongY * part;
                        if (capX >= left + across || capY >= top + down)
                            throw new InvalidDataException($"The room {room.Name} leaves out part of a door's cap at ({x}, {y}) and not the rest.");
                        foreground[capY * width + capX] = new RoomTerrainBlock(RoomBlockAppearance.Nothing, RoomCollisionType.SolidBlock);
                    }
                }
            }
        }

        return new InstalledRoomLevel(level.Size, [.. foreground], level.Behaviors, [.. background], level.PastGrid);
    }
}
