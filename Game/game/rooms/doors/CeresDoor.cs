using Engine.Content;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A door of the Ceres station: a doorway, and the sliding door that shuts it, which opens as Samus comes near, takes its turn
/// among the enemies, and does not close behind whoever comes in as a cap does.
/// </summary>
[Tool]
public partial class CeresDoor : RoomDoor
{
    /// <summary>What the sliding door is called in the room.</summary>
    [Export]
    public string SlidingDoor { get; set; } = "";

    /// <summary>Whether it is the door of Ridley's room, which has a sliding door of its own that stands a tile nearer the doorway.</summary>
    [Export]
    public bool OfRidleysRoom { get; set; }

    /// <summary>
    /// Whether its sliding door stands a tile nearer the doorway, as Ridley's does, within the wall: for one in a wall with nothing
    /// over the doorway that reaches out as far as a sliding door does, whose top Samus would otherwise come down on. One that faces right alone.
    /// </summary>
    [Export]
    public bool SetIntoWall { get; set; }

    /// <summary>A condition that holds the sliding door shut while it is false (<see cref="Barrier.HeldShutBy"/>); null when nothing does.</summary>
    [Export]
    public Condition? HeldShutBy { get; set; }

    /// <summary>The condition under which the sliding door is there; null for always.</summary>
    [Export]
    public Condition? SlidingDoorPresentWhen { get; set; }

    /// <summary>How far down the doorway a sliding door's place is, in pixels.</summary>
    private const int DownDoorway = 31;

    /// <summary>How far to the right of the doorway's corner a sliding door's place is, in pixels: of one that faces right, of Ridley's, which does too, and of one that faces left.</summary>
    private const int FacingRight = 32, FacingRightRidleys = 16, FacingLeft = -16;

    /// <inheritdoc/>
    /// <exception cref="LayingException">It faces a way no sliding door of its kind does.</exception>
    protected override IEnumerable<LaidThing> Shut(ContentLibrary content)
    {
        (string file, int across) = (Facing, OfRidleysRoom) switch
        {
            (Door.Way.Right, true) => ("objects/ceres_ridley_room_door.json", FacingRightRidleys),
            (Door.Way.Right, false) => ("objects/ceres_door_right.json", SetIntoWall ? FacingRightRidleys : FacingRight),
            (Door.Way.Left, false) when !SetIntoWall => ("objects/ceres_door_left.json", FacingLeft),
            _ => throw new LayingException($"faces {Facing}, which no sliding door of its kind does"),
        };
        yield return new LaidThing(SlidingDoor, LaidPlace.Beside, () => Made(content, file, across));
    }

    /// <summary>A new sliding door, where it stands in the doorway.</summary>
    /// <param name="content">What makes it from its definition.</param>
    /// <param name="file">The definition, by its path.</param>
    /// <param name="across">How far to the right of the doorway's corner its place is, in pixels.</param>
    private Barrier Made(ContentLibrary content, string file, int across)
    {
        Barrier made = BarrierOf(content, file, Position + new Vector2(across, DownDoorway));
        made.HeldShutBy = HeldShutBy;
        made.PresentWhen = SlidingDoorPresentWhen;
        made.TurnsWithEnemies = true;
        return made;
    }
}
