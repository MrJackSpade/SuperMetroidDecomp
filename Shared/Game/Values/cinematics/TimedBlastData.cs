namespace Rebirth.Values.Game;

/// <summary>A blast a cinematic sets off: where it goes off and how long it waits.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TimedBlastData
{
    /// <summary>How far right of the middle of what blows up it goes off, in pixels.</summary>
    public int X { get; set; }

    /// <summary>How far below that middle it goes off, in pixels.</summary>
    public int Y { get; set; }

    /// <summary>The update it goes off on, the one it is set on counted as the first.</summary>
    public int Delay { get; set; }
}
