namespace Rebirth.Values.Game;

/// <summary>How the intro mother brain's fight goes: her hits, her rings, and her blowing up.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroMotherBrainFightData
{
    /// <summary>How many missiles it takes to set her blowing up.</summary>
    public int HitsToExplode { get; set; }

    /// <summary>How long she flashes at each missile.</summary>
    public int FlashUpdates { get; set; }

    /// <summary>How long she blows up for before she asks for the next page.</summary>
    public int ExplodingUpdates { get; set; }

    /// <summary>How many updates a ring holds still, the one it appears on first.</summary>
    public int RingStillUpdates { get; set; }

    /// <summary>How many updates the ring that strikes Samus throws her back for, and leaves her safe for.</summary>
    public int RingKnockbackUpdates { get; set; }

    /// <summary>The waves of rings, in order.</summary>
    public List<IntroRingWaveData> Waves { get; set; } = [];

    /// <summary>The small blasts, each from her middle.</summary>
    public List<TimedBlastData> SmallBlasts { get; set; } = [];

    /// <summary>The big blasts, given as the small ones are, and waiting from the same update.</summary>
    public List<TimedBlastData> BigBlasts { get; set; } = [];

    /// <summary>How far the room's picture jumps as she blows up, in pixels.</summary>
    public int ShakePixels { get; set; }
}
