using Engine.Shared;
using Engine.Values;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What the rooms' files are written from (<see cref="RoomFileWriter"/>), kept as the layouts are written.</summary>
internal sealed partial class EngineLayouts
{
    /// <summary>Where each fixture of every layout stands, by the room's and the layout's names.</summary>
    internal FixturePlacesData FixturePlaces { get; private set; } = new();

    /// <summary>Where every retail room's door blocks lead in each level its states use.</summary>
    internal DoorBlocksData DoorBlocks { get; private set; } = new();

    /// <summary>Each blue door's cap of each layout.</summary>
    internal BlueCapsData BlueCaps { get; private set; } = new();

    /// <summary>The pictures of a layout's tiles, in the order its legend lists them, a picture once for each tile that shows it.</summary>
    internal IEnumerable<string> PicturesOf(string layout) =>
        _layouts[layout].Legend.Values.Select(tile => tile.Picture).OfType<string>();

    /// <summary>The names of the patches a layout has been given.</summary>
    internal IEnumerable<string> PatchesOf(string layout) => _layouts[layout].Patches.Keys;

    /// <summary>Whether a layout has drips, and so a file of them beside it.</summary>
    internal bool HasDrips(string layout) => _layouts[layout].Drips.Count > 0;

    /// <summary>How many of a layout's tiles in each screen are not solid, by the screen's column and row.</summary>
    internal Dictionary<(int, int), int> OpenTilesByScreen(string layout)
    {
        Layout built = _layouts[layout];
        var open = new Dictionary<(int, int), int>();
        for (int y = 0; y < built.Rows.Count; y++)
        {
            string row = built.Rows[y];
            for (int x = 0; x < row.Length; x++)
            {
                if (built.Legend.TryGetValue(row[x].ToString(), out TileData? tile) && tile.Kind == TileKind.Solid)
                    continue;
                open[(x / 16, y / 16)] = open.GetValueOrDefault((x / 16, y / 16)) + 1;
            }
        }

        return open;
    }
}
