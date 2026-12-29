namespace Game.Menus;

/// <summary>How the title shows its lab (<see cref="TitleEntrance.LightingOf"/>).</summary>
public enum TitleLighting
{
    /// <summary>As the cartridge's title does, the screens' own light and the haze over it where they are on: the lighting off, or play held to the cartridge's.</summary>
    Unlit,

    /// <summary>Lit by the entrance a press that cuts the opening short brings in, resting lit as it ends: the title come in from its opening.</summary>
    ByEntrance,

    /// <summary>Lit as the entrance ends, from the first, without its sounds: the title come back to straight at its rest, from the settings or a demo.</summary>
    LitAtOnce,
}
