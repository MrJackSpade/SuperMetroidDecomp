namespace Rebirth.Values.Game;

/// <summary>Which pieces of music loop.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MusicLoopsData
{
    /// <summary>Whether each piece loops, by the piece.</summary>
    public Dictionary<string, bool> Pieces { get; set; } = [];
}
