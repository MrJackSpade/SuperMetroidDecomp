namespace Rebirth.Values;

/// <summary>A place the game is saved at, and where on its area's map it lies.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveStationData : PlaceData
{
    /// <summary>Its area.</summary>
    public string Area { get; set; } = "";

    /// <summary>The place its area's map is first laid about.</summary>
    public PlaceData Anchor { get; set; } = new();
}
