namespace Rebirth.Values.Game;

/// <summary>What the data file of a dead sidehopper gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DeadSidehopperValues : HuskValues
{
    /// <summary>Makes them, with the rows of its own picture.</summary>
    public DeadSidehopperValues() => Rows = 40;

    /// <summary>How many updates it pauses between hops.</summary>
    public int PauseUpdates { get; set; } = 65;

    /// <summary>How many updates each shade of its draining lasts.</summary>
    public int DrainStepUpdates { get; set; } = 8;

    /// <summary>The steps of the colours of its drain, in order.</summary>
    public List<ColourChangeData> Drain { get; set; } = [];

    /// <summary>Its colours once drained.</summary>
    public ColourChangeData Drained { get; set; } = [];
}
