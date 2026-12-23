using Engine.Content;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A door of a room as its file says it: one entry, by where it leads and the way it faces, which stands at its doorway. It does
/// nothing of itself, and lays in the room what a door is made of (<see cref="Lays"/>): the way out (<see cref="Door"/>), and
/// what shuts it, where anything does, tied to the way out here and nowhere else. What shuts it, and how, is the kind's to say:
/// <see cref="StandardDoor"/>, <see cref="CeresDoor"/>.
/// </summary>
/// <remarks>
/// A door that something shuts stands in the file where that comes among the room's things, whose order they take their turns in,
/// and its way out goes among the room's ways out by its name. One that nothing shuts stands where its way out does, and so does
/// one of a room whose ways out are not in the order of their names (<see cref="WayOutBeside"/>).
/// </remarks>
[Tool]
public abstract partial class RoomDoor : Node2D, ILaysThings
{
    /// <summary>The way it faces, into its room: Samus leaves by it the other way.</summary>
    [Export]
    public Door.Way Facing { get; set; }

    /// <summary>What its way out is called in the room, by which other doors lead to it.</summary>
    [Export]
    public string WayOut { get; set; } = "";

    /// <summary>Whether its way out is laid beside it, and not among the room's ways out by its name: so in a room whose ways out come in another order than that of their names.</summary>
    [Export]
    public bool WayOutBeside { get; set; }

    /// <summary>The room it leads to, by its file.</summary>
    [Export]
    public string LeadsToRoom { get; set; } = "";

    /// <summary>The way out of that room it leads to, by its name there.</summary>
    [Export]
    public string LeadsToExit { get; set; } = "";

    /// <summary>How far Samus is moved on each update of the scroll as she arrives through it, in pixels; -1 for what is standard of a door that faces its way.</summary>
    [Export]
    public double SamusStep { get; set; } = Standard;

    /// <summary>Where Samus arriving through it is put, in pixels from the doorway's top left corner; [0, 0], the corner itself, for what is standard of a door that faces its way.</summary>
    [Export]
    public Vector2I ArrivalOffset { get; set; }

    /// <summary>Whether its room's tiles are shown through the scroll of a passage through it (<see cref="Door.ShowsTilesThrough"/>).</summary>
    [Export]
    public bool ShowsTilesThrough { get; set; } = true;

    /// <summary>Whether leaving by it into another area exchanges the explored maps the cartridge keeps (<see cref="Door.ExchangesExploredMaps"/>).</summary>
    [Export]
    public bool ExchangesExploredMaps { get; set; } = true;

    /// <summary>What <see cref="SamusStep"/> is where it is as every door's that faces the same way, which no step of a door's own is.</summary>
    private const double Standard = -1;

    /// <summary>The width and height of a doorway in a side wall, and of one in a floor or a ceiling, in pixels.</summary>
    private static readonly Vector2I SideDoorway = new(16, 64), LevelDoorway = new(64, 16);

    /// <summary>The way Samus travels through it, leaving by it.</summary>
    private Door.Way Travel => Facing switch
    {
        Door.Way.Right => Door.Way.Left,
        Door.Way.Left => Door.Way.Right,
        Door.Way.Down => Door.Way.Up,
        Door.Way.Up => Door.Way.Down,
        _ => throw new InvalidOperationException($"The door \"{Name}\" faces {Facing}, which is no way a door faces."),
    };

    /// <summary>Whether it is in a side wall, and not in a floor or a ceiling.</summary>
    protected bool InSideWall => Facing is Door.Way.Left or Door.Way.Right;

    /// <summary>One pixel the way it faces.</summary>
    protected Vector2 IntoRoom => Facing switch
    {
        Door.Way.Right => Vector2.Right,
        Door.Way.Left => Vector2.Left,
        Door.Way.Down => Vector2.Down,
        Door.Way.Up => Vector2.Up,
        _ => throw new InvalidOperationException($"The door \"{Name}\" faces {Facing}, which is no way a door faces."),
    };

    /// <summary>Its way out, and after itself whatever shuts it (<see cref="Shut"/>).</summary>
    /// <param name="content">What what shuts it is made from its definition by.</param>
    /// <exception cref="LayingException">It does not name its way out, or names a room to lead to and no way out there, or a way out and no room.</exception>
    public IEnumerable<LaidThing> Lays(ContentLibrary content)
    {
        if (WayOut.Length == 0)
            throw new LayingException("does not say what its way out is called");
        if ((LeadsToRoom.Length == 0) != (LeadsToExit.Length == 0))
            throw new LayingException(LeadsToExit.Length == 0 ? $"leads to the room \"{LeadsToRoom}\" but names no exit there" : $"leads to the exit \"{LeadsToExit}\" but names no room");
        LaidThing[] shut = [.. Shut(content)];
        yield return new LaidThing(WayOut, shut.Length > 0 && !WayOutBeside ? LaidPlace.AmongWaysOut : LaidPlace.Beside, MadeWayOut);
        foreach (LaidThing each in shut)
            yield return each;
    }

    /// <summary>What shuts it, in order, each laid straight after it unless it names another thing it comes after; none for a door that stands open.</summary>
    /// <param name="content">What each is made from its definition by.</param>
    protected abstract IEnumerable<LaidThing> Shut(ContentLibrary content);

    /// <summary>A new barrier from the definition <paramref name="file"/>, standing at <paramref name="at"/>, with nothing else set.</summary>
    /// <param name="content">What makes it.</param>
    /// <param name="file">The definition, by its path.</param>
    /// <param name="at">Where its corner stands in the room.</param>
    protected static Barrier BarrierOf(ContentLibrary content, string file, Vector2 at)
    {
        ArgumentNullException.ThrowIfNull(content);
        var made = (Barrier)content.MakeFrom(file);
        made.DataFile = file;
        ((Node2D)made).Position = at;
        return made;
    }

    /// <summary>A new way out of the room, at the doorway: as large as every doorway that faces its way.</summary>
    private Door MadeWayOut() => new()
    {
        Position = Position,
        Travel = Travel,
        SamusStep = SamusStep != Standard ? SamusStep : Travel switch
        {
            Door.Way.Up => 1.5,
            Door.Way.Down => 1.75,
            _ => 0.78125,
        },
        ShowsTilesThrough = ShowsTilesThrough,
        ExchangesExploredMaps = ExchangesExploredMaps,
        Size = InSideWall ? SideDoorway : LevelDoorway,
        LeadsToRoom = LeadsToRoom,
        LeadsToExit = LeadsToExit,
        ArrivalOffset = ArrivalOffset != Vector2I.Zero ? ArrivalOffset : Travel switch
        {
            Door.Way.Right => new Vector2I(-24, 40),
            Door.Way.Left => new Vector2I(40, 40),
            Door.Way.Up => new Vector2I(32, 40),
            _ => new Vector2I(32, -24),
        },
    };

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, InSideWall ? SideDoorway : LevelDoorway, Colors.Magenta);
}
