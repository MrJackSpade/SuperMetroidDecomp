namespace Rebirth.Values.Game;

/// <summary>Where something Spore Spawn leaves lies about a place: some binary digits of one number drawn at random each way, less a centring.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SporeSpawnScatterData
{
    /// <summary>How many digits of the draw, from its lowest, are how far across it lies, in pixels.</summary>
    public int AcrossDigits { get; set; }

    /// <summary>How many digits of the draw, from its ninth, are how far down it lies, in pixels.</summary>
    public int DownDigits { get; set; }

    /// <summary>How many pixels are taken off how far across it lies.</summary>
    public int Left { get; set; }

    /// <summary>How many pixels are taken off how far down it lies.</summary>
    public int Up { get; set; }
}
