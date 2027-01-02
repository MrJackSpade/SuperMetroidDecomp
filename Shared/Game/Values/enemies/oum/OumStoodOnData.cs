namespace Rebirth.Values.Game;

/// <summary>
/// The place and radii an Oum's box that only shoves takes for the Oum's own as it asks whether Samus stands on it: the
/// cartridge asks with the box's record where the Oum's should be, and reads these words of its code instead (#5917).
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class OumStoodOnData
{
    /// <summary>Read as the Oum's place across, as the sixteen bits read.</summary>
    public int X { get; set; }

    /// <summary>Read as its radius across.</summary>
    public int XRadius { get; set; }

    /// <summary>Read as its place down.</summary>
    public int Y { get; set; }

    /// <summary>Read as its radius down.</summary>
    public int YRadius { get; set; }
}
