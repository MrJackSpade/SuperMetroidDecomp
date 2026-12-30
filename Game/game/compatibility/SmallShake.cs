using Engine.Shared;

namespace Game.Compatibility;

/// <summary>
/// The small shake of the cartridge's giant Metroid as it drains, and of Mother Brain's brain and neck: four places
/// about its own, each held for two counts, round and round.
/// </summary>
public static class SmallShake
{
    /// <summary>The places it shakes between, from its own.</summary>
    private static readonly PixelOffset[] Offsets = [PixelOffset.FromWhole(0, 0), PixelOffset.FromWhole(-1, 1), PixelOffset.FromWhole(0, -1), PixelOffset.FromWhole(1, 1)];

    /// <summary>Where the shake has a thing, from its own place, at <paramref name="count"/>.</summary>
    /// <param name="count">What counts the shake: the updates gone by, or what is left of a count that runs down. Never below nought.</param>
    public static PixelOffset At(int count) => Offsets[count / 2 % 4];
}
