namespace Rebirth.Values.Game;

/// <summary>What the data file of a torizo eye beam gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TorizoEyeBeamValues : CuedProjectileValues
{
    /// <summary>How far down the block of the floor it meets it bursts, in pixels from the block's top.</summary>
    public int FloorImpactDepth { get; set; }
}
