namespace Rebirth.Values.Game;

/// <summary>What the data file of a crawler gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CrawlerValues : EnemyValues
{
    /// <summary>The speed it takes on landing from a fall when it was placed with none.</summary>
    public double LandingSpeed { get; set; } = 0.5;

    /// <summary>Whether it turns toward Samus when it is free to go either way along its surface.</summary>
    public bool Pursues { get; set; }
    /// <summary>
    /// Whether the sloped ground that slows its crawl along a floor or ceiling is what lies ahead of its leading edge, in
    /// each row its body covers, and not what lies under the middle of the face it presses with.
    /// </summary>
    public bool ReadsSlopesAhead { get; set; }
    /// <summary>The shake of the room it falls with; none for one that falls with none.</summary>
    public RoomShakeData? FallsWithShake { get; set; }
}
