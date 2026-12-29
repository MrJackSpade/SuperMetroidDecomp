namespace Rebirth.Values.Game;

/// <summary>What the data file of a corpse gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CorpseValues : HuskValues
{
    /// <summary>The timeline it lies in.</summary>
    [Engine.Json.JsonName("look")]
    public string LiesIn { get; set; } = "corpse";
}
