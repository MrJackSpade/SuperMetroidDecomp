namespace Rebirth.Values.Game;

/// <summary>How long the modern pages of the mods wait before a mod offered is shown.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernModsData
{
    /// <summary>The updates the cursor rests on a mod offered before its clip is brought, so that going down the list brings none.</summary>
    public int RestsToBring { get; set; }
}
