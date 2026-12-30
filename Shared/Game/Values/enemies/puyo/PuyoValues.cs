namespace Rebirth.Values.Game;

/// <summary>What the data file of a puyo gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PuyoValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>The data file of the speed curve its hops follow.</summary>
    [Engine.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";

    /// <summary>The mark of the curve past which a hop moves no faster.</summary>
    public int FastestMark { get; set; } = 64;

    /// <summary>The mark of the curve at which a hop on its way down starts the curve over.</summary>
    public int FallStartsOverAtMark { get; set; } = 128;

    /// <summary>The kinds of hop it makes, each by its name.</summary>
    public Dictionary<string, PuyoHopData> Hops { get; set; } = [];
}
