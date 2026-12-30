namespace Rebirth.Values.Game;

/// <summary>What the data file of a torizo orb gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TorizoOrbValues : CuedProjectileValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0703125;

    /// <summary>Whether it bounces rather than bursting at once.</summary>
    public bool Bounces { get; set; }

    /// <summary>The speed across a bounce on the floor costs it.</summary>
    public double BounceDrag { get; set; } = 0.25;

    /// <summary>One part in this many of its fall comes back as rise when it bounces.</summary>
    public int BounceRiseDivisor { get; set; } = 2;

    /// <summary>A bounce that would rise no faster than this, as a number of pixels an update, is its landing.</summary>
    public double LeastBounceRise { get; set; } = 0.5;

    /// <summary>How far down the block of the floor it lands on it bursts, in pixels from the block's top.</summary>
    public int FloorImpactDepth { get; set; } = 6;
}
