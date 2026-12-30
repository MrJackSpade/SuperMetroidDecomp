namespace Rebirth.Values.Game;

/// <summary>A place across Ridley's room that depends on the way he faces.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class RidleyAcrossData
{
    /// <summary>The place as he faces left, in pixels.</summary>
    public int FacingLeft { get; set; }

    /// <summary>The place while he turns about, in pixels.</summary>
    public int Turning { get; set; }

    /// <summary>The place as he faces right, in pixels.</summary>
    public int FacingRight { get; set; }
}
