namespace Rebirth.Values.Game;

/// <summary>A piece of the intro egg's shell: where it starts and how far across it flies each update.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroEggShellPieceData
{
    /// <summary>How far across the room it starts.</summary>
    public int X { get; set; }

    /// <summary>How far down the room it starts.</summary>
    public int Y { get; set; }

    /// <summary>How far across it flies each update, in pixels.</summary>
    public double Drift { get; set; }
}
