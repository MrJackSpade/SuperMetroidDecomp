namespace Rebirth.Values;

/// <summary>An area's label on the world's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapLabelData : PlaceData
{
    /// <summary>Its picture lit, for the area saved in.</summary>
    public string Lit { get; set; } = "";

    /// <summary>Its picture dim.</summary>
    public string Dim { get; set; } = "";
}
