namespace Rebirth.Values;

/// <summary>A picture laid at a place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PlacedPictureData : PlaceData
{
    /// <summary>The picture.</summary>
    public string Picture { get; set; } = "";
}
