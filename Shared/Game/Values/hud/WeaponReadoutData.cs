namespace Rebirth.Values.Game;

/// <summary>What the weapon readout and the energy display are drawn with, in the HUD styles other than CLASSIC.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class WeaponReadoutData
{
    /// <summary>How each thing she can take in her hand is shown, by its name.</summary>
    public Dictionary<string, ReadoutItemData> Items { get; set; } = [];

    /// <summary>How far the readout's column lies from the display's right edge and its foot.</summary>
    public int Inset { get; set; }

    /// <summary>Where the item's picture stands in the readout's column, and how long each thing the column plays out lasts.</summary>
    public ReadoutColumnData Column { get; set; } = new();

    /// <summary>Where her energy lies.</summary>
    public ReadoutEnergyData Energy { get; set; } = new();

    /// <summary>Her beam's pictures: the first whose ability she has is shown, so the last is for a beam with none.</summary>
    public List<ReadoutBeamData> Beams { get; set; } = [];

    /// <summary>The lettering of its figures, white.</summary>
    public string FigureLetters { get; set; } = "";

    /// <summary>The lettering of the dark edge under its figures, its cells a pixel larger all round.</summary>
    public string FigureLettersDark { get; set; } = "";

    /// <summary>The glow maps of its ten figures, from nought, for a mod's style whose HUD brings its own glow.</summary>
    public List<string> FigureGlows { get; set; } = [];

    /// <summary>The same of its figures at twice their size, as WEAPON LARGE has them.</summary>
    public List<string> FigureGlowsLarge { get; set; } = [];

    /// <summary>The sign of what needs no count, white.</summary>
    public string Unlimited { get; set; } = "";

    /// <summary>The lettering of the word beside reserves that refill her by themselves, white.</summary>
    public string Auto { get; set; } = "";

    /// <summary>The lettering of the dark edge under that word, its cells a pixel larger all round.</summary>
    public string AutoDark { get; set; } = "";

    /// <summary>The glow map of that word.</summary>
    public string AutoGlow { get; set; } = "";

    /// <summary>The colour of a count at a quarter or less.</summary>
    public string Low { get; set; } = "";

    /// <summary>The colour of a count at nought.</summary>
    public string Empty { get; set; } = "";

    /// <summary>The colour of the dot of a thing not selected.</summary>
    public string Dot { get; set; } = "";

    /// <summary>The colour of the dot of one with none left.</summary>
    public string EmptyDot { get; set; } = "";

    /// <summary>The colour of a full energy tank.</summary>
    public string Tank { get; set; } = "";

    /// <summary>The colour of an empty one.</summary>
    public string EmptyTank { get; set; } = "";

    /// <summary>The colour her energy turns as she is hit.</summary>
    public string Hurt { get; set; } = "";

    /// <summary>How many updates her energy's figures take to come back to white after a hit.</summary>
    public int HurtUpdates { get; set; }

    /// <summary>The colour of what the reserve tanks hold.</summary>
    public string Reserve { get; set; } = "";

    /// <summary>The colour of what they do not.</summary>
    public string EmptyReserve { get; set; } = "";
}
