using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// One thing to place in a room as its file is made (<see cref="RoomFileWriter"/>): made from a definition, as an enemy or a
/// door's cap, or a thing of a kind, as a trigger or a camera zone; with its settings as the room's file writes them.
/// </summary>
internal sealed class Placed
{
    /// <summary>A thing made from a definition.</summary>
    /// <param name="definition">The definition, by its path, as "enemies/sbug.json".</param>
    /// <param name="name">The name it is given, before the room numbers it.</param>
    public static Placed Of(string definition, string name) => new(name, definition, null);

    /// <summary>A thing of a kind.</summary>
    /// <param name="kind">The kind, as a room's file names it, as "trigger".</param>
    /// <param name="name">The name it is given, before the room numbers it.</param>
    public static Placed Kinded(string kind, string name) => new(name, null, kind);

    private Placed(string name, string? definition, string? kind) => (Name, Definition, Kind) = (name, definition, kind);

    /// <summary>The name it is given, before the room numbers it: a second "Sbug" is "Sbug2".</summary>
    public string Name { get; set; }

    /// <summary>The definition it is made from, by its path; null for a thing of a kind.</summary>
    public string? Definition { get; }

    /// <summary>The kind it is of, as a room's file names it; null for one made from a definition.</summary>
    public string? Kind { get; }

    /// <summary>
    /// Its settings, as the room's file writes them, in order, its place left out (<see cref="At"/>). A setting may name another
    /// thing of the room (<see cref="PlacedRef"/>, <see cref="PlacedRefs"/>), which is written by that thing's name.
    /// </summary>
    public RoomFields Settings { get; } = new();

    /// <summary>Settings that name another placement of the same list of enemies, by where it comes in the list.</summary>
    public Dictionary<string, int> Refers { get; } = new(StringComparer.Ordinal);

    /// <summary>Where it stands in the room, in pixels; null for a thing that stands nowhere.</summary>
    public (int X, int Y)? At { get; set; }

    /// <summary>Whether it is an enemy, which takes the settings every enemy has.</summary>
    public bool Enemy { get; set; } = true;

    /// <summary>For something that is no enemy: whether it is drawn in a look of its room's own, as an enemy can be ("look").</summary>
    public bool TakesLook { get; set; }

    /// <summary>A condition, beyond being in one of its room's versions, that it is present under.</summary>
    public RoomFields? OnlyWhen { get; set; }

    /// <summary>The parts it has (a room's file's "parts"): each one's name, and the part as the file writes it.</summary>
    public List<(string Name, RoomFields Part)> Children { get; } = [];

    /// <summary>For a boss: the name its defeat is recorded under.</summary>
    public string Boss { get; set; } = "";

    /// <summary>
    /// For a picture a sequence shows: present in every version of its room (it shows nothing until its sequence, present only
    /// in its own versions, shows it), as a bare picture takes no condition.
    /// </summary>
    public bool EveryVersion { get; set; }

    /// <summary>For something that is there only until a boss is beaten: the name that boss's defeat is recorded under.</summary>
    public string UntilBeaten { get; set; } = "";

    /// <summary>For a Chozo statue that comes to life: which of the two it is.</summary>
    public string Chozo { get; set; } = "";

    /// <summary>
    /// What it is of its own where that is not what it shows: a picture behind a room, by the name it would have of its own, as
    /// two backgrounds or levels sharing one picture are two things.
    /// </summary>
    public string Own { get; set; } = "";

    /// <summary>Whether it is made from the definition given.</summary>
    /// <param name="definition">The definition, by its path.</param>
    public bool Is(string definition) => Definition == definition;

    /// <summary>Whether it is of the kind given.</summary>
    /// <param name="kind">The kind.</param>
    public bool IsKind(string kind) => Kind == kind;

    /// <summary>Sets a setting and gives back the thing, to set several in a row.</summary>
    /// <param name="key">The setting, as the room's file names it.</param>
    /// <param name="value">Its value; null leaves it unset.</param>
    public Placed With(string key, object? value)
    {
        if (value is not null)
            Settings[key] = value;
        return this;
    }

    /// <inheritdoc/>
    public override string ToString() => $"{Name} ({Definition ?? Kind})";
}

/// <summary>A setting that names another thing of the room, written by that thing's name.</summary>
/// <param name="Target">The thing.</param>
internal sealed record PlacedRef(Placed Target);

/// <summary>A setting that names other things of the room, written as a list of their names.</summary>
/// <param name="Targets">The things.</param>
internal sealed record PlacedRefs(IReadOnlyList<Placed> Targets);

/// <summary>What a rule that places a room's enemies or objects may ask about the room.</summary>
/// <param name="Room">The room.</param>
/// <param name="Quota">How many of the version's enemies must be killed for the room to count as cleared.</param>
/// <param name="Unplaced">The kinds of enemy no rule places, with how many placements of each were passed over.</param>
internal sealed record RoomContext(RoomDefinition Room, int Quota, Dictionary<string, int> Unplaced)
{
    /// <summary>The boss this room's area calls its "area boss", "area mini boss" or "area torizo", by the name its defeat is recorded under.</summary>
    /// <param name="which">AreaBoss, AreaMiniBoss or AreaTorizo.</param>
    public string Boss(string which) => RoomFileWriter.AreaBoss(Room, which);
}
