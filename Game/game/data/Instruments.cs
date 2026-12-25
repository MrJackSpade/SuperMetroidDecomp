namespace Game.Data;

/// <summary>The names of the cartridge's instruments that hold a note, each the name of its file in the instruments folder, which music written as its notes is played on.</summary>
[Engine.Mods.ModNames("Instruments")]
public static class Instruments
{
    /// <summary>The brass of the cartridge's fanfares.</summary>
    public const string Brass = "brass";

    /// <summary>A pure, bright tone.</summary>
    public const string Whistle = "whistle";

    /// <summary>A steady tone, which the title screen's music has deep under it.</summary>
    public const string Bass = "bass";

    /// <summary>A soft, nearly pure tone.</summary>
    public const string Flute = "flute";

    /// <summary>Many voices together, a little apart in pitch.</summary>
    public const string Choir = "choir";
}
