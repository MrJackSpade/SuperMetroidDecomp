namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Every layout's blue door caps, for the room generator, which places a cap at each: by the layout's path, the
/// blocks that answer a shot and the side each faces.
/// </summary>
[Rebirth.Json.JsonSerializable]
internal sealed partial class BlueCapsData
{
    /// <summary>The caps of each layout, by its path.</summary>
    public Dictionary<string, List<BlueCapData>> Layouts { get; set; } = [];
}

/// <summary>A blue door's cap in a layout: the block that answers a shot, and the side the cap faces.</summary>
[Rebirth.Json.JsonSerializable]
internal sealed partial class BlueCapData
{
    /// <summary>The block's column.</summary>
    public int X { get; set; }

    /// <summary>The block's row.</summary>
    public int Y { get; set; }

    /// <summary>The side the cap faces.</summary>
    public string Way { get; set; } = "";
}

/// <summary>
/// Where every retail room's door blocks lead, for the room generator: by the room's, the level's and each exit's
/// name, the blocks leading through the exit in rows from the top, each row from the left.
/// </summary>
[Rebirth.Json.JsonSerializable]
internal sealed partial class DoorBlocksData
{
    /// <summary>Each room's levels, each level's exits, each exit's blocks.</summary>
    public Dictionary<string, Dictionary<string, Dictionary<string, List<Point>>>> Rooms { get; set; } = [];
}
