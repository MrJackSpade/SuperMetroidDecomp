using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The stations as a room's level draws them. The cartridge's level holds a whole station at rest, and the station draws its
/// display, and the arm that is reaching out, over that. Here a station is one thing with pictures of its own (#5510): what the
/// level draws of it is the station's, and its cells are left to it as any thing's are (<see cref="LeaveToAThing"/>).
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>
    /// The blocks of a station Samus runs against that only the level draws, by how far across and down each lies from the
    /// station's block: its collar and its foot, beside the display and the arms, which the station draws too.
    /// </summary>
    private static readonly Dictionary<StationKind, (int Across, int Down)[]> StationBodyCells = new()
    {
        [StationKind.Map] = [(-1, -1), (0, -1), (-1, 1), (0, 1)],
        [StationKind.Energy] = [(-1, -1), (1, -1), (0, 1)],
        [StationKind.Missile] = [(-1, -1), (1, -1), (0, 1)],
    };

    /// <summary>A display's resting look, which the level draws, for a station Samus runs against.</summary>
    /// <param name="kind">The station's kind.</param>
    private static StationDraw RestingDisplay(StationKind kind) => kind switch
    {
        StationKind.Map => StationDraw.MapDim,
        StationKind.Energy => StationDraw.EnergyDim,
        StationKind.Missile => StationDraw.MissileDim,
        _ => throw new InvalidDataException($"A station of the kind {kind} has no display this knows."),
    };

    /// <summary>
    /// The cells of a state's level that draw a station the state places, by column and row. A state that places none, as
    /// the Wrecked Ship's without power, has none: what its level draws of a station there is a still thing (<see cref="ThingsInBlocks"/>).
    /// </summary>
    /// <param name="state">The state, whose room objects are gone through.</param>
    private static IEnumerable<(int Column, int Row)> CellsOfStations(RoomStateSettings state)
    {
        static IEnumerable<(int Across, int Down)> Drawn(StationDraw draw) =>
            StationObjectDrawDefinitions.Shapes[draw].Cells.Select(cell => ((int)cell.Cell.X, (int)cell.Cell.Y));
        foreach (RoomObjectPlacement placement in state.ObjectPopulation.Placements.ToArray())
        {
            IEnumerable<(int Across, int Down)> cells = placement.Setup switch
            {
                AccessStationSetup { Station: var rule } =>
                    StationBodyCells[rule.Kind].Concat(Drawn(RestingDisplay(rule.Kind))).Append((rule.LeftOffset, 0)).Append((rule.RightOffset, 0)),
                SaveStationSetup => Drawn(StationDraw.SaveIdle),
                _ => [],
            };
            foreach ((int across, int down) in cells)
                yield return (placement.Block.X + across, placement.Block.Y + down);
        }
    }

    /// <summary>
    /// What only the level draws of each kind of station Samus runs against, by how far across and down each block lies from the
    /// station's: read from a room where one of the kind stands alone, and every room with one held to it, so that the
    /// station's own pictures show what each room's level drew.
    /// </summary>
    /// <exception cref="InvalidDataException">No room has one of a kind alone, or a room's level draws a station another way.</exception>
    internal IReadOnlyDictionary<StationKind, IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance>> StationBodies()
    {
        (RoomDefinition Room, RoomStateSettings State, RoomObjectPlacement[] Stations)[] placing = [.. States()
            .Select(shown => (shown.Room, shown.State, Stations: shown.State.ObjectPopulation.Placements.ToArray().Where(placement => placement.Setup is AccessStationSetup).ToArray()))
            .Where(shown => shown.Stations.Length > 0)];
        var bodies = new Dictionary<StationKind, IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance>>();
        foreach ((StationKind kind, (int Across, int Down)[] cells) in StationBodyCells)
        {
            (_, RoomStateSettings? alone, RoomObjectPlacement[]? stations) = placing.FirstOrDefault(shown =>
                shown.Stations.Length == 1 && ((AccessStationSetup)shown.Stations[0].Setup).Station.Kind == kind);
            if (alone is null || stations is null)
                throw new InvalidDataException($"No room has a station of the kind {kind} alone, to read what its level draws of it.");
            Position16<RoomBlocks> block = stations[0].Block;
            bodies[kind] = cells.ToDictionary(cell => new Offset16<RoomBlocks>(cell.Across, cell.Down), cell => BlockAt(alone, block.X + cell.Across, block.Y + cell.Down).Terrain.Appearance);
        }

        foreach ((RoomDefinition room, RoomStateSettings state, RoomObjectPlacement[] stations) in placing)
        {
            string tileset = state.GraphicsSet.ToString();

            // Two stations that stand side by side share the blocks between them, which the level draws as the collar of one
            // over the collar of the other.
            var drawn = stations.SelectMany(station => AtRest(((AccessStationSetup)station.Setup).Station)
                .Select(part => (Column: station.Block.X + part.Across, Row: station.Block.Y + part.Down, part.Shown)));
            foreach (var cell in drawn.GroupBy(part => (part.Column, part.Row)))
            {
                (RgbaPixel[] whole, RgbaPixel[] front) = Laid(tileset, cell.Select(part => part.Shown));
                (RgbaPixel[] ownWhole, RgbaPixel[] ownFront) = Laid(tileset, [BlockAt(state, cell.Key.Column, cell.Key.Row).Terrain.Appearance]);
                if (!whole.AsSpan().SequenceEqual(ownWhole) || !front.AsSpan().SequenceEqual(ownFront))
                    throw new InvalidDataException($"The level of {room.Name} draws its station otherwise than the station's own pictures do, at column {cell.Key.Column}, row {cell.Key.Row}.");
            }
        }

        return bodies;

        // The display is left out: two rooms' levels draw a map station's mirrored, under the station's own.
        IEnumerable<(int Across, int Down, RoomBlockAppearance Shown)> AtRest(StationAccessRule rule)
        {
            foreach ((Offset16<RoomBlocks> place, RoomBlockAppearance shown) in bodies[rule.Kind])
                yield return (place.X, place.Y, shown);
            foreach (HorizontalDirection side in new[] { HorizontalDirection.Left, HorizontalDirection.Right })
            {
                string frame = StationDrawKeys.Written.Of(StationAccessObjectDefinitions.Arms[new StationAccess(rule.Kind, side)].Retracted);
                (int block, BlockMirroring mirroring) = FrameBlock(AssetFamilyNames.RoomObjectStationVisualDirectoryName, frame, 0, 0)
                    ?? throw new InvalidDataException($"The arm {frame} of a station draws nothing at rest.");
                yield return (rule.ColumnsToAccessOn(side), 0, RoomBlockAppearance.Of(block).WithMirroring(mirroring));
            }
        }
    }

    /// <summary>What blocks of a set of graphics draw laid one over another in one cell: the whole, and the part in front of what stands in the room.</summary>
    /// <param name="tileset">The set, by the old game's name for it.</param>
    /// <param name="shown">The blocks, the first the furthest beneath; one that shows nothing adds nothing.</param>
    private (RgbaPixel[] Whole, RgbaPixel[] Front) Laid(string tileset, IEnumerable<RoomBlockAppearance> shown)
    {
        RgbaPixel[] whole = new RgbaPixel[Block * Block], front = new RgbaPixel[Block * Block];
        foreach (RoomBlockAppearance block in shown.Where(each => each.Shows == RoomBlockShown.Block))
        {
            bool across = block.Mirroring.HasFlag(BlockMirroring.Horizontal), down = block.Mirroring.HasFlag(BlockMirroring.Vertical);
            Over(whole, EngineRoomObjects.BlockPixels(_sheets, tileset, block.Block, across, down));
            Over(front, EngineRoomObjects.NamedBlockFrontPixels(_sheets, tileset, EngineRoomObjects.BlockFrame(block.Block), across, down));
        }

        return (whole, front);

        static void Over(RgbaPixel[] under, RgbaPixel[]? over)
        {
            for (int pixel = 0; pixel < under.Length && over is not null; pixel++)
            {
                if (over[pixel].A != 0)
                    under[pixel] = over[pixel];
            }
        }
    }
}
