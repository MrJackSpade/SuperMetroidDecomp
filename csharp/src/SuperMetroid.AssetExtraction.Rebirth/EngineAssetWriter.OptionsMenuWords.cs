namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The words of the Godot game's own options menu, which the cartridge has none of: the REDUX page under the Gameplay
/// page, its heading and the row that opens it, and its rows, Super Metroid Redux's physics (#4291), its Heavy Physics
/// (#4820) and its cooldowns (#4819).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Each of the options menu's words, by the name the Godot game asks for them by.</summary>
    private static readonly IReadOnlyDictionary<string, string> OptionsMenuWords = new Dictionary<string, string>
    {
        ["options_redux"] = "REDUX",
        ["options_redux_physics"] = "PHYSICS",
        ["options_redux_weight"] = "WEIGHT",
        ["options_redux_cooldown"] = "WEAPON COOLDOWN",
    };

    /// <summary>Gives the options menu's words.</summary>
    private void GiveOptionsMenuWords()
    {
        foreach ((string name, string words) in OptionsMenuWords)
            Words(name, words);
    }
}
