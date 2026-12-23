namespace Rebirth.Values.Game;

/// <summary>A pair of places across, left and right.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SidesData
{
    /// <summary>The left.</summary>
    public int Left { get; set; }

    /// <summary>The right.</summary>
    public int Right { get; set; }
}
