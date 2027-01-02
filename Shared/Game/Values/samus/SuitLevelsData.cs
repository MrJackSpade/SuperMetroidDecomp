namespace Rebirth.Values.Game;

/// <summary>The levels of a suit's light.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SuitLevelsData
{
    /// <summary>The levels of red, green and blue it starts at.</summary>
    public List<int> Starts { get; set; } = [];

    /// <summary>The levels of red, green and blue it settles at.</summary>
    public List<int> Settles { get; set; } = [];

    /// <summary>The music its light asks for again as it goes out, behind whatever music waits; none for a light that asks for none.</summary>
    public string? MusicAsItEnds { get; set; }
}
