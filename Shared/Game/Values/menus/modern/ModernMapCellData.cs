namespace Rebirth.Values.Game;

/// <summary>A cell of an area on the modern menus' map, in the pixels of the cartridge's picture of it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernMapCellData
{
    /// <summary>Its colours, by their name.</summary>
    public string Paint { get; set; } = "";

    /// <summary>The middle of its top, across.</summary>
    public int X { get; set; }

    /// <summary>The middle of its top, down.</summary>
    public int Y { get; set; }

    /// <summary>How far down its sides go.</summary>
    public int Deep { get; set; }
}
