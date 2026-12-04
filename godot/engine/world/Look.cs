namespace Engine.World;

/// <summary>
/// A kind of the looks the lighting experiment (#3999) lays over the cartridge's, each of which can be switched off on
/// its own (<see cref="WorldLight.Shows"/>), leaving the room as it looked before that kind existed. Every effect of a
/// kind reads its switch where it decides whether to show.
/// </summary>
public enum Look
{
    /// <summary>The world's dark, and a room's further dark (the Fireflea rooms').</summary>
    RoomDarkness,

    /// <summary>Lights cast onto the room: what gives off light lighting what is about it, the rock, the air and the edges of things.</summary>
    ThrownLight,

    /// <summary>The shadows lights cast past rock and past what blocks light.</summary>
    Shadows,

    /// <summary>Surfaces that give off light of their own, shining whatever the dark.</summary>
    Glow,

    /// <summary>The glow of doors' caps, and its light.</summary>
    LitDoors,

    /// <summary>Samus's visor's light.</summary>
    VisorLight,

    /// <summary>The look of water in place of the cartridge's tiled water pictures.</summary>
    RealWater,

    /// <summary>Water darkening what lies in it the deeper it lies.</summary>
    UnderwaterDarkness,

    /// <summary>What lies in a liquid bent by its moving.</summary>
    UnderwaterWarble,

    /// <summary>The air shimmering over heat.</summary>
    HeatShimmer,

    /// <summary>Rain falling in place of the cartridge's.</summary>
    Rain,

    /// <summary>Fog in place of the cartridge's.</summary>
    Fog,

    /// <summary>Spores drifting in place of the cartridge's.</summary>
    Spores,

    /// <summary>Steam jetting from vents.</summary>
    Steam,

    /// <summary>Liquids boiling.</summary>
    BoilingLiquid,

    /// <summary>Shots, blasts, flares and what is spat drawn in three dimensions in place of their pictures.</summary>
    InDepth,
}
