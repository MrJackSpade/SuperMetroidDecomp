using Engine.Configuration;

namespace Game.Settings;

/// <summary>How what Samus carries is shown on the HUD styles that are not the cartridge's (<see cref="PlayerSettings.WeaponSelect"/>).</summary>
public enum WeaponSelectStyle
{
    /// <summary>In the weapon readout at the bottom right; the default.</summary>
    Modern,

    /// <summary>As the strip's icons and counts, in the HUD's top row.</summary>
    Classic,
}
