namespace Rebirth.Values.Game;

/// <summary>Words of the ending: their font and where they lie.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PlacedFontData : PlaceData
{
    /// <summary>Their font.</summary>
    public string Font { get; set; } = "";
}
