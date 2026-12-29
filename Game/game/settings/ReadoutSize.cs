using Engine.Configuration;

namespace Game.Settings;

/// <summary>The size of the weapon readout (<see cref="PlayerSettings.WeaponReadout"/>).</summary>
public enum ReadoutSize
{
    /// <summary>A screen pixel for each of its pixels.</summary>
    Small,

    /// <summary>Twice that size, for a small screen held in the hand.</summary>
    Large,
}
