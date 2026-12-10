namespace Rebirth.Values;

/// <summary>A button of the pause screen's bar.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseButtonData : PlaceData
{
    /// <summary>Its picture lit.</summary>
    public string Lit { get; set; } = "";

    /// <summary>Its picture dim.</summary>
    public string Dim { get; set; } = "";
}
