namespace Rebirth.Values.Game;

/// <summary>One place of the five Gamets that come out of a pipe together.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class GametPlaceData
{
    /// <summary>
    /// How far below where it stops rising it spreads out to, in pixels: above when negative, and nowhere when nothing.
    /// </summary>
    public int SpreadDown { get; set; }

    /// <summary>How many updates after it stops rising it flies off.</summary>
    public int DepartureWait { get; set; }
}
