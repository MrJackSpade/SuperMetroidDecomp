namespace Rebirth.Values.Game;

/// <summary>A row of Kraid's body's edge.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class KraidEdgeData
{
    /// <summary>The height it holds from.</summary>
    public int From { get; set; }

    /// <summary>Where the edge lies across.</summary>
    public int Left { get; set; }
}
