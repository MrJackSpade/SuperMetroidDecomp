namespace Rebirth.Values.Game;

/// <summary>What the data file of a torizo super missile gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TorizoSuperMissileValues : CuedProjectileValues
{
    /// <summary>The speed it is thrown at, in pixels an update.</summary>
    public int ThrowSpeed { get; set; } = 4;

    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0625;

    /// <summary>Where it is held, from the Torizo's place as the Torizo faces right, in pixels; as far the other way across as it faces left.</summary>
    public Point HeldOffset { get; set; } = new();
}
