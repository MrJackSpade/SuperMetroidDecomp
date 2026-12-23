namespace SuperMetroid.Core.Enemies.Bang;

/// <summary>
/// The animations of a Bang's three parts, each of which the cartridge runs as an enemy of its own: its core, its shell and
/// the electricity about it. Their steps are <see cref="BangAnimations"/>.
/// </summary>
internal enum BangSegment
{
    /// <summary>Its core idling, not yet grown, repeating.</summary>
    CoreIdling0,
    /// <summary>Its core growing from that size to the next.</summary>
    CoreGrowing0,
    /// <summary>Its core idling, grown once: swelling and fading, repeating.</summary>
    CoreIdling1,
    /// <summary>Its core growing from that size to the next.</summary>
    CoreGrowing1,
    /// <summary>Its core idling, grown twice: swelling and fading, repeating.</summary>
    CoreIdling2,
    /// <summary>Its core growing from that size to the next.</summary>
    CoreGrowing2,
    /// <summary>Its core idling, grown three times: swelling and fading, repeating.</summary>
    CoreIdling3,
    /// <summary>Its core growing from that size to the next.</summary>
    CoreGrowing3,
    /// <summary>Its core idling, grown four times: swelling and fading, repeating.</summary>
    CoreIdling4,
    /// <summary>Its core at its last growing, as it is about to burst.</summary>
    CoreGrowing4,
    /// <summary>Its shell idling, not yet grown, repeating.</summary>
    ShellIdling0,
    /// <summary>Its shell growing from that size to the next.</summary>
    ShellGrowing0,
    /// <summary>Its shell idling, grown once: swelling and fading, repeating.</summary>
    ShellIdling1,
    /// <summary>Its shell growing from that size to the next.</summary>
    ShellGrowing1,
    /// <summary>Its shell idling, grown twice: swelling and fading, repeating.</summary>
    ShellIdling2,
    /// <summary>Its shell growing from that size to the next.</summary>
    ShellGrowing2,
    /// <summary>Its shell idling, grown three times: swelling and fading, repeating.</summary>
    ShellIdling3,
    /// <summary>Its shell growing from that size to the next.</summary>
    ShellGrowing3,
    /// <summary>Its shell idling, grown four times: swelling and fading, repeating.</summary>
    ShellIdling4,
    /// <summary>Its shell at its last growing, as it is about to burst.</summary>
    ShellGrowing4,
    /// <summary>No electricity about it.</summary>
    NoElectricity,
    /// <summary>The electricity that flickers about it through its last two growings, repeating.</summary>
    Electricity,
}
