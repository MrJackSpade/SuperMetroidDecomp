namespace Rebirth.Values.Game;

/// <summary>What a piece of the beam from Mother Brain's hand is at one stage: small and red as it is laid, white as it flares.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthHandFireStageData
{
    /// <summary>How hot it is, which its brightness and whiteness go by.</summary>
    public double Heat { get; set; }
}
