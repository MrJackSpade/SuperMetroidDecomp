namespace Rebirth.Values.Game;

/// <summary>A wave of the rings the intro mother brain sends at Samus.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroRingWaveData
{
    /// <summary>How long it waits after the wave before it.</summary>
    public int Wait { get; set; }

    /// <summary>Its rings.</summary>
    public List<IntroRingData> Rings { get; set; } = [];
}
