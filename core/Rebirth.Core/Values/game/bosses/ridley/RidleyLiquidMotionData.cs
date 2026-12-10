namespace Rebirth.Values;

/// <summary>One motion of the liquid of Ridley's arena.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyLiquidMotionData
{
    /// <summary>The height it heads for.</summary>
    public int Height { get; set; }

    /// <summary>How fast it moves.</summary>
    public Pixels Speed { get; set; }

    /// <summary>How many updates pass before it moves.</summary>
    public int Delay { get; set; }
}
