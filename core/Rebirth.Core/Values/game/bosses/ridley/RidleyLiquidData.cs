namespace Rebirth.Values;

/// <summary>The motions of the liquid of Ridley's arena.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyLiquidData
{
    /// <summary>Its rise.</summary>
    public RidleyLiquidMotionData Rise { get; set; } = new();

    /// <summary>Its drain.</summary>
    public RidleyLiquidMotionData Drain { get; set; } = new();
}
