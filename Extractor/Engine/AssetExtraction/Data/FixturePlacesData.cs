namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Where the fixtures of every layout stand, for the rooms' files (RoomFileWriter): by the room's name and the layout's path.</summary>
internal sealed partial class FixturePlacesData
{
    /// <summary>Each room's layouts, and each layout's fixtures in order.</summary>
    public Dictionary<string, Dictionary<string, List<FixturePlaceData>>> Rooms { get; set; } = [];
}

/// <summary>One fixture of a layout.</summary>
internal sealed partial class FixturePlaceData
{
    /// <summary>
    /// What it is: "thing", drawn with the level's blocks, whose cells show the clear picture; "shown", a thing that a change to the
    /// room shows or hides, or that stands where an object of the room is; "doorway", the tube a door's cap sits in; or "plant", one
    /// that seizes Samus.
    /// </summary>
    public string Kind { get; set; } = "";

    /// <summary>Its name: the thing's or the doorway's, by which its data file is named; or the plant's kind.</summary>
    public string Name { get; set; } = "";

    /// <summary>The column of its first cell.</summary>
    public int Column { get; set; }

    /// <summary>The row of its first cell.</summary>
    public int Row { get; set; }

    /// <summary>How many cells a thing or a doorway is across.</summary>
    public int Columns { get; set; }

    /// <summary>How many cells a thing or a doorway is down.</summary>
    public int Rows { get; set; }

    /// <summary>How a thing that shows another's picture, or a doorway, turns it; 0 for one that shows its own.</summary>
    public int Turn { get; set; }

    /// <summary>What its picture is called: its own name, or the one whose picture it shows turned.</summary>
    public string Pictured { get; set; } = "";

    /// <summary>Whether the room's rock, or another thing, hides part of a thing, which is placed before the room's terrain so.</summary>
    public bool PartlyHidden { get; set; }

    /// <summary>Whether the room's wall lies behind a thing.</summary>
    public bool Walled { get; set; }

    /// <summary>How many times a thing that is a link of a chain repeats down.</summary>
    public int Links { get; set; }

    /// <summary>Whether a thing moves, written elsewhere than the still ones.</summary>
    public bool Moves { get; set; }

    /// <summary>The look it shows, where it is not the first of its data file's.</summary>
    public string Look { get; set; } = "";

    /// <summary>The patch it is shown while, where a change to the room shows it.</summary>
    public string ShownWhileChanged { get; set; } = "";

    /// <summary>The patches it is hidden while.</summary>
    public List<string> HiddenWhileChanged { get; set; } = [];

    /// <summary>The patches any of which leaves none of it once applied, so that a state of the room that begins with one applied has none of it.</summary>
    public List<string> GoneWhileChanged { get; set; } = [];

    /// <summary>Whether <paramref name="other"/> stands where this does and says all this says.</summary>
    public bool Same(FixturePlaceData other) =>
        (Kind, Name, Column, Row, Columns, Rows, Turn, Pictured, PartlyHidden, Walled, Links, Moves, Look, ShownWhileChanged)
        == (other.Kind, other.Name, other.Column, other.Row, other.Columns, other.Rows, other.Turn, other.Pictured, other.PartlyHidden, other.Walled, other.Links, other.Moves, other.Look, other.ShownWhileChanged)
        && HiddenWhileChanged.SequenceEqual(other.HiddenWhileChanged) && GoneWhileChanged.SequenceEqual(other.GoneWhileChanged);
}
