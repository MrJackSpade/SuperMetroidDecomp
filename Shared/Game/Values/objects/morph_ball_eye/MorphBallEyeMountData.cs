namespace Rebirth.Values.Game;

/// <summary>Where the mount of the Morph Ball eye sits on one side of it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MorphBallEyeMountData
{
    /// <summary>How far across it lies from the eye's place.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies from the eye's place.</summary>
    public int Y { get; set; }
}
