namespace Rebirth.Values.Game;

/// <summary>Ridley's getaway from Ceres: how long he flies, how the floor he flies off over turns, shrinks, drifts and is shaded, how long the warning's heading shows alone, and the colours the heading flashes through.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CeresGetawayData
{
    /// <summary>How many updates the flight lasts.</summary>
    public int FlightUpdates { get; set; }

    /// <summary>The update of the flight on which he throws Samus aside.</summary>
    public int ShoveUpdate { get; set; }

    /// <summary>How many pixels each way the room is thrown by the shake that begins on that update, and for how many updates (#5889).</summary>
    public int ShoveShakeStrength { get; set; }

    /// <inheritdoc cref="ShoveShakeStrength"/>
    public int ShoveShakeUpdates { get; set; }

    /// <summary>How far the floor turns each update, in 65536ths of a whole turn.</summary>
    public int TurnPerUpdate { get; set; }

    /// <summary>The size the floor is shown at through the flight, a stretch after another.</summary>
    public List<CeresGetawaySizeData> SizeCurve { get; set; } = [];

    /// <summary>How far the floor drifts each update through the flight, a stretch after another.</summary>
    public List<CeresGetawayDriftData> DriftCurve { get; set; } = [];

    /// <summary>
    /// The floor's colours at each whole size it is shown at, from nearest to farthest: each the change of the colours of
    /// the floor's pictures, place by place, the farthest for every size past it; empty for none.
    /// </summary>
    public List<ColourChangeData> ZoomColours { get; set; } = [];

    /// <summary>How many updates the warning's heading shows alone before its words begin to be typed.</summary>
    public int HeadingHeld { get; set; }

    /// <summary>
    /// The colours the warning's heading flashes through, in order, the first after the last: each the change of the
    /// colours of the heading's lettering. The heading shows its own colours until its first step, which is the second
    /// of these. Empty for none.
    /// </summary>
    public List<ColourChangeData> AlarmColours { get; set; } = [];
}
