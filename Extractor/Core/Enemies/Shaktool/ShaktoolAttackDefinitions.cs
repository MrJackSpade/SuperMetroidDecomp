namespace SuperMetroid.Core.Enemies.Shaktool;

/// <summary>When Shaktool's attack begins and how its orbs leave it, which the cartridge has and never uses (#5472).</summary>
internal static partial class ShaktoolAttackDefinitions
{
    /// <summary>
    /// The bits of the number drawn on each update the chain curls that must all be clear for it to attack: five of them, so
    /// one time in 32 ($AA:DAE9).
    /// </summary>
    internal const int ChanceBits = 0x8431;

    /// <summary>How far from the head's middle an orb starts where the head points straight, in pixels ($86:BDE3).</summary>
    internal const int OrbReach = 16;

    /// <summary>How far across and down from the head's middle an orb starts where the head points aslant, in pixels.</summary>
    internal const int OrbReachAslant = 12;

    /// <summary>The speed the orbs fly at, the way the head points: one pixel per update.</summary>
    internal static readonly SignedEightEight OrbSpeed = SignedEightEight.FromPixels(1);
}
