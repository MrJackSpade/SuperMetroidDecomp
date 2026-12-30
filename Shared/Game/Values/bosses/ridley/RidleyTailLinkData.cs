namespace Rebirth.Values.Game;

/// <summary>One link of Ridley's tail as it is made.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class RidleyTailLinkData
{
    /// <summary>How far it is from the link before it at rest, in pixels.</summary>
    public Pixels Rest { get; set; }

    /// <summary>The farthest it stretches from the link before it, in pixels.</summary>
    public Pixels Longest { get; set; }

    /// <summary>The angle it starts at, in 256ths of a turn from straight down, growing toward the right.</summary>
    public int Angle { get; set; }
}
