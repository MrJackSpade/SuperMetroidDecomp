namespace Rebirth.Values.Game;

/// <summary>How a modern page turns from one tab to another: how long it takes, in updates, and how far its rows move.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernTurnData
{
    /// <summary>How many updates after a turn began the rows turned to are there.</summary>
    public int Updates { get; set; }

    /// <summary>How many updates the rows of a tab turned from take to go.</summary>
    public int GoUpdates { get; set; }

    /// <summary>How many updates after a turn began the rows of the tab turned to begin to come.</summary>
    public int ComeAfter { get; set; }

    /// <summary>How far the rows turned from move as they go.</summary>
    public float GoFar { get; set; }

    /// <summary>How far the rows turned to come from.</summary>
    public float ComeFar { get; set; }
}
