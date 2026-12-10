namespace Rebirth.Values;

/// <summary>A picture laid at a place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PlacedPictureData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>The picture.</summary>
    public string Picture { get; set; } = "";
}
