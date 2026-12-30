namespace Rebirth.Values.Game;

/// <summary>The charge flare at Samus's cannon, drawn in depth.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthFlareData
{
    /// <summary>What its glow is at each stage, by the stage's picture's file name with no folder or ending.</summary>
    public Dictionary<string, InDepthFlareStageData> Stages { get; set; } = [];

    /// <summary>The stage shown as the burst at her cannon as her grapple beam leaves it, by its name among the stages.</summary>
    public string Burst { get; set; } = "";
}
