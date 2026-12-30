namespace Rebirth.Values.Game;

/// <summary>One explosion of Phantoon's death.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PhantoonExplosionData
{
    /// <summary>How far across from its middle it is.</summary>
    public int X { get; set; }

    /// <summary>How far down from its middle it is.</summary>
    public int Y { get; set; }

    /// <summary>Whether it is a big one.</summary>
    public bool Big { get; set; }

    /// <summary>How many updates pass after it before the next.</summary>
    public int Wait { get; set; }
}
