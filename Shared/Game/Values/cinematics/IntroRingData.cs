namespace Rebirth.Values.Game;

/// <summary>One of the rings the intro mother brain sends at Samus.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroRingData
{
    /// <summary>How far across the room it appears.</summary>
    public int X { get; set; }

    /// <summary>How far down the room it appears.</summary>
    public int Y { get; set; }

    /// <summary>How far across it drifts each update, in pixels.</summary>
    public double Drift { get; set; }

    /// <summary>Whether it strikes Samus.</summary>
    public bool Strikes { get; set; }
}
