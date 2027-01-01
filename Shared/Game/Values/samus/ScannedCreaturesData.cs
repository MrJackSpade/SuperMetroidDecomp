namespace Rebirth.Values.Game;

/// <summary>Which creatures the scanner reads, what each is told of as, those that differ only in colour or size being one, and what the scan log has of each.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ScannedCreaturesData
{
    /// <summary>The name of the creature's entry, by the data file its values are read from. One not here is not read.</summary>
    public Dictionary<string, string> Creatures { get; set; } = [];

    /// <summary>What the scan log shows of each entry, by its name. Its own name and its text are words, "scan_name_" and "scan_text_" with the entry's name after.</summary>
    public Dictionary<string, ScanEntryData> Entries { get; set; } = [];

    /// <summary>What the scan log shows of each of her power-ups, by its entry's name, whose text is "scan_text_" and that name; one is listed once she has it.</summary>
    public Dictionary<string, ScanEntryData> Items { get; set; } = [];
}

/// <summary>What the scan log shows of a creature, or of a power-up, beside its text.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ScanEntryData
{
    /// <summary>The words that name a power-up, its message's title; none for a creature, whose name is its entry's own.</summary>
    public string? Name { get; set; }

    /// <summary>What she has once she has found a power-up: the equipment, or the amount it lets her carry more of. None for a creature.</summary>
    public string? HadWith { get; set; }

    /// <summary>A power-up's figures as they are written, by the name of each, whose words are "scan_figure_" and that name.</summary>
    public Dictionary<string, string>? Figures { get; set; }

    /// <summary>How wide the creature is as the log shows it, in pixels: what of its pictures lies outside is not shown.</summary>
    public int Width { get; set; }

    /// <summary>How tall it is, in the same.</summary>
    public int Height { get; set; }

    /// <summary>The pictures it is made of, the hindmost first.</summary>
    public List<ScanPieceData> Pieces { get; set; } = [];

    /// <summary>The data file of a Torizo whose colours at its full health the pictures are shown in; none for the pictures' own.</summary>
    public string? ShadedBy { get; set; }

    /// <summary>Its health; none for one that has none to show.</summary>
    public int? Health { get; set; }

    /// <summary>What touching it costs; none for one that has none to show.</summary>
    public int? Contact { get; set; }

    /// <summary>What its attacks cost, by the name of each, whose words are "scan_attack_" and that name.</summary>
    public Dictionary<string, int>? Attacks { get; set; }

    /// <summary>How much of a weapon's harm it takes, by the weapon: 1 for all of it, 2 for twice it. One not here does it none.</summary>
    public Dictionary<string, double>? Takes { get; set; }
}

/// <summary>One of the pictures a creature is made of in the scan log.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ScanPieceData
{
    /// <summary>The picture, by its path in the assets.</summary>
    public string Picture { get; set; } = "";

    /// <summary>How far across its corner lies from the creature's, in pixels; none for at it.</summary>
    public int? X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int? Y { get; set; }
}
