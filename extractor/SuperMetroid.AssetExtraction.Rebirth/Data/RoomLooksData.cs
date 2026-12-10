namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The looks the rooms' enemies are drawn in, for the room generator: by each room's enemy population, each enemy
/// drawn in a look of the room's own by its name in the old game's list of enemies, with the word of its look.
/// </summary>
[Rebirth.Json.JsonSerializable]
internal sealed partial class RoomLooksData
{
    /// <summary>Each population's enemies and the words of their looks.</summary>
    public Dictionary<string, Dictionary<string, string>> Populations { get; set; } = [];
}
