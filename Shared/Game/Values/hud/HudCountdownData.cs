namespace Rebirth.Values.Game;

/// <summary>What an escape's countdown takes up about its place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudCountdownData
{
    /// <summary>Its corner, from its place.</summary>
    public Point Corner { get; set; } = new();

    /// <summary>How wide it is.</summary>
    public int Width { get; set; }

    /// <summary>How tall it is.</summary>
    public int Height { get; set; }
}
