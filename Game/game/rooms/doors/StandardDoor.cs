using Engine.Content;
using Engine.World.Objects;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A door of Zebes: a doorway, and the cap that shuts it. Its caps are its parts in the room's file, each by its name
/// (<see cref="DoorCap"/>): one, or several that are there under different conditions, as a door that is red until the escape and
/// grey in it has. One with none says so (<see cref="NoCap"/>).
/// </summary>
[Tool]
public partial class StandardDoor : RoomDoor
{
    /// <summary>Whether no cap ever shuts it, as at the ends of a passage that stands open.</summary>
    [Export]
    public bool NoCap { get; set; }

    /// <summary>How far before a doorway in a side wall a cap stands, and before one in a floor or a ceiling, in pixels.</summary>
    private const int SideCapDistance = 16, LevelCapDistance = 32;

    /// <inheritdoc/>
    /// <exception cref="LayingException">It has no cap and does not say so, or says so and has one.</exception>
    protected override IEnumerable<LaidThing> Shut(ContentLibrary content)
    {
        DoorCap[] caps = [.. GetChildren().OfType<DoorCap>()];
        if (NoCap != (caps.Length == 0))
            throw new LayingException(NoCap ? "says it has no cap, and has one" : "has no cap, and does not say so");
        return caps.Select(cap => new LaidThing(cap.Name, LaidPlace.Beside, () => Made(cap, content), cap.After.Length > 0 ? cap.After : null));
    }

    /// <summary>A new cap as <paramref name="cap"/> says, before the doorway, facing the door's way.</summary>
    /// <param name="cap">What the room's file says of it.</param>
    /// <param name="content">What makes it from its definition.</param>
    private Barrier Made(DoorCap cap, ContentLibrary content)
    {
        int distance = cap.Distance > 0 ? cap.Distance : InSideWall ? SideCapDistance : LevelCapDistance;
        Barrier made = BarrierOf(content, $"objects/door_cap_{cap.Colour.ToString().ToLowerInvariant()}_{Facing.ToString().ToLowerInvariant()}.json", Position + IntoRoom * distance);
        made.HeldShutBy = cap.HeldShutBy;
        made.HeldOpenBy = cap.HeldOpenBy;
        made.ShutsOnceClear = cap.ShutsOnceClear;
        made.Remembered = Barrier.RememberedAsWhat.Plain;
        made.PlainOnce = cap.PlainOnce;
        made.ClosesBehindEntry = cap.ClosesBehind ? WayOut : "";
        made.PresentWhen = cap.PresentWhen;
        made.RememberedAs = cap.RememberedAs;
        made.DrawnNowhere = cap.DrawnNowhere;
        return made;
    }
}
