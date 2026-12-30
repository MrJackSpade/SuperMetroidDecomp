namespace Rebirth.Values.Game;

/// <summary>What hard mode does beyond what the game's difficulty scales (<c>difficulties.json</c>), which is the engine's to read.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class HardModeData
{
    /// <summary>What a save station fills in hard mode before it asks to save, as VARIA's refill does, each amount by so much an update.</summary>
    public List<SaveRefillData> SaveRefills { get; set; } = [];
}
