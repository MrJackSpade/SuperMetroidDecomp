namespace Rebirth.Values.Game;

/// <summary>Where dust is thrown about a place.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DustScatterData
{
    /// <summary>How wide the box it is thrown in is.</summary>
    public int Width { get; set; }

    /// <summary>How tall the box it is thrown in is.</summary>
    public int Height { get; set; }

    /// <summary>How far across the box's middle lies from the place.</summary>
    public int MiddleX { get; set; }

    /// <summary>How far down the box's middle lies from the place.</summary>
    public int MiddleY { get; set; }
}
