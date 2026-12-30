namespace Rebirth.Values.Game;

/// <summary>A drop of the slime the intro egg's larva sheds: how far across it flies each update, and whether it is thrown high.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroEggSlimeDropData
{
    /// <summary>How far across it flies each update, in pixels.</summary>
    public double Drift { get; set; }

    /// <summary>Whether it is thrown high.</summary>
    public bool High { get; set; }
}
