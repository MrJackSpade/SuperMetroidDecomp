namespace Rebirth.Values.Game;

/// <summary>One leg of a swoop of Ridley's.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class RidleySwoopLegData
{
    /// <summary>How many updates the leg lasts.</summary>
    public int Updates { get; set; }

    /// <summary>How far his heading turns each update of it, in 256ths of a 256th of a turn.</summary>
    public int Turn { get; set; }

    /// <summary>The heading he turns no further than in it, in the same, from straight down toward the right.</summary>
    public int Heading { get; set; }
}
