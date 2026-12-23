namespace Rebirth.Values.Game;

/// <summary>The roll of Samus's ball.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class BallRollData
{
    /// <summary>The look it rolls in.</summary>
    public string Look { get; set; } = "";

    /// <summary>Its radius.</summary>
    public int Radius { get; set; }
}
