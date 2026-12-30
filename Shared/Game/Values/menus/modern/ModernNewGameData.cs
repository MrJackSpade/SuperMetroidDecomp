namespace Rebirth.Values.Game;

/// <summary>What a new game's page says of the mods the game would begin with.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernNewGameData
{
    /// <summary>How many of the mods the game would begin with are named; one more is named rather than counted.</summary>
    public int ModsNamed { get; set; }
}
