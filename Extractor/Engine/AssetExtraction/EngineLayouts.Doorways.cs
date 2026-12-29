using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The doorways: the tube a door's cap sits in, two cells deep and four across, which the cartridge draws with the room's
/// blocks. Each is one thing placed in the room, with one picture turned the way it faces, and its cells, open every one, show
/// nothing of their own (#5504).
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>A doorway one way it faces, as the cartridge's blocks draw it.</summary>
    /// <param name="Name">What the thing is called: its data file is named so.</param>
    /// <param name="Pictured">What its picture is called, one for all the ways it faces, drawn facing left.</param>
    /// <param name="Turn">How that picture is turned to be what the blocks draw.</param>
    /// <param name="Rows">Its blocks, a row each from the top, with how each is mirrored.</param>
    internal sealed partial record DoorwayInBlocks(string Name, string Pictured, PictureTurn Turn, IReadOnlyList<IReadOnlyList<(int Block, BlockMirroring Mirroring)>> Rows)
    {
        /// <summary>Its blocks, counted from its top left one.</summary>
        internal IReadOnlyList<PatchCell> Cells { get; } =
            [.. Rows.SelectMany((row, down) => row.Select((cell, across) => new PatchCell(across, down, RoomCollisionType.Air, cell.Block, cell.Mirroring)))];

        /// <summary>The same turned left for right, or top for bottom, as blocks are mirrored.</summary>
        /// <param name="name">What it is called so.</param>
        /// <param name="turn">How its picture is then turned.</param>
        /// <param name="way">Which way it is turned over: one of the two.</param>
        internal DoorwayInBlocks Mirrored(string name, PictureTurn turn, BlockMirroring way)
        {
            IEnumerable<IReadOnlyList<(int Block, BlockMirroring Mirroring)>> rows = way == BlockMirroring.Vertical ? Rows.Reverse() : Rows;
            return new DoorwayInBlocks(name, Pictured, turn,
                [.. rows.Select(row => (IReadOnlyList<(int Block, BlockMirroring Mirroring)>)
                    [.. (way == BlockMirroring.Horizontal ? row.Reverse() : row).Select(cell => (cell.Block, cell.Mirroring ^ way))])]);
        }
    }

    /// <summary>
    /// Every doorway there is. The standard tube, which faces all four ways, up and down as other blocks that draw the same
    /// picture turned; and the one at the ends of Maridia's tunnels, whose outer half is the tunnel's, which faces left and right.
    /// </summary>
    internal static IReadOnlyList<DoorwayInBlocks> Doorways { get; } = EveryDoorway();

    /// <summary>What <see cref="Doorways"/> lists.</summary>
    private static IReadOnlyList<DoorwayInBlocks> EveryDoorway()
    {
        const BlockMirroring Not = BlockMirroring.None, Across = BlockMirroring.Horizontal, Down = BlockMirroring.Vertical;
        // Facing left, the cap's column first and the outer one after it, the lower half the upper turned over.
        var left = new DoorwayInBlocks("doorway_left", "doorway", PictureTurn.None,
            [[(130, Not), (64, Not)], [(162, Not), (96, Not)], [(162, Down), (96, Down)], [(130, Down), (64, Down)]]);
        // Facing up, the cap's row first and the outer one under it.
        var up = new DoorwayInBlocks("doorway_up", "doorway", PictureTurn.SwapAxes,
            [[(132, Across), (131, Across), (131, Not), (132, Not)], [(67, Across), (66, Across), (66, Not), (67, Not)]]);
        var tunnel = new DoorwayInBlocks("tunnel_doorway_left", "tunnel_doorway", PictureTurn.None,
            [[(130, Not), (428, Not)], [(162, Not), (429, Not)], [(162, Down), (429, Down)], [(130, Down), (428, Down)]]);
        return
        [
            left, left.Mirrored("doorway_right", PictureTurn.FlipX, Across),
            up, up.Mirrored("doorway_down", PictureTurn.SwapAxes | PictureTurn.FlipY, Down),
            tunnel, tunnel.Mirrored("tunnel_doorway_right", PictureTurn.FlipX, Across),
        ];
    }

    /// <summary>Each doorway a layout built so far draws, once for each set of graphics it is drawn in, with a state of a room that draws it in that set.</summary>
    internal IEnumerable<(DoorwayInBlocks Doorway, RoomStateSettings State)> DoorwaysDrawn => _doorwaysDrawn.Values;

    /// <summary>What <see cref="DoorwaysDrawn"/> gives, by the doorway's name and the set of graphics.</summary>
    private readonly Dictionary<(string Name, RoomGraphicsSet Graphics), (DoorwayInBlocks Doorway, RoomStateSettings State)> _doorwaysDrawn = [];

    /// <summary>
    /// The cells of a level that draw a doorway, by their number in it, row by row: wherever its blocks, with those the doors'
    /// caps leave open as they are then, are those of one of <see cref="Doorways"/>. The room's file places the doorway
    /// there. The doorways found are kept, for their pictures to be written (<see cref="DoorwaysDrawn"/>).
    /// </summary>
    /// <param name="state">The state, whose set of graphics they are drawn in.</param>
    /// <param name="level">The state's level.</param>
    /// <param name="rows">How many of its rows are the room's.</param>
    /// <param name="placed">The tiles the room's things put over the level's own, which draw no doorway.</param>
    /// <param name="capCells">The cells doors' caps stand in, each with the block of the open doorway it shows.</param>
    /// <param name="found">Where each doorway found is added, by its name and its first cell.</param>
    private HashSet<int> DoorwaysIn(
        RoomStateSettings state, RoomLevel level, int rows, Dictionary<int, TileData> placed, Dictionary<int, (int Block, BlockMirroring Mirroring)> capCells,
        List<(string Name, int Column, int Row)> found)
    {
        var cells = new HashSet<int>();
        foreach (DoorwayInBlocks doorway in Doorways)
        {
            for (int y = 0; y + doorway.Rows.Count <= rows; y++)
            {
                for (int x = 0; x + doorway.Rows[0].Count <= level.Size.X; x++)
                {
                    if (!doorway.Cells.All(cell => Shows((y + cell.Down) * level.Size.X + x + cell.Across, cell)))
                        continue;
                    cells.UnionWith(doorway.Cells.Select(cell => (y + cell.Down) * level.Size.X + x + cell.Across));
                    found.Add((doorway.Name, x, y));
                    _doorwaysDrawn.TryAdd((doorway.Name, state.GraphicsSet), (doorway, state));
                }
            }
        }

        return cells;

        // Whether a cell shows a doorway's block with the doors open; one that a thing of the room puts a tile in shows none.
        bool Shows(int cell, PatchCell part)
        {
            if (capCells.TryGetValue(cell, out (int Block, BlockMirroring Mirroring) open))
                return open.Block == part.Block && open.Mirroring == part.Mirroring;
            RoomBlockAppearance shown = level.Foreground[cell].Appearance;
            return !placed.ContainsKey(cell) && shown.Shows == RoomBlockShown.Block && shown.Block == part.Block && shown.Mirroring == part.Mirroring;
        }
    }
}
