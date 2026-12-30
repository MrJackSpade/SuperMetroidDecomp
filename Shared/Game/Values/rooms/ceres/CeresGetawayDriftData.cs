namespace Rebirth.Values.Game;

/// <summary>One stretch of the floor's drift as Ridley flies off, in its own pixels.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CeresGetawayDriftData
{
    /// <summary>How far the floor drifts across each update of the stretch.</summary>
    public int Across { get; set; }

    /// <summary>How far the floor drifts down each update of the stretch.</summary>
    public int Down { get; set; }

    /// <summary>How many updates the stretch lasts.</summary>
    public int Updates { get; set; }
}
