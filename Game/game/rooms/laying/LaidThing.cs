using Engine.Content;
using Godot;

namespace Game.Rooms;

/// <summary>A thing laid in a room by another (<see cref="ILaysThings"/>).</summary>
/// <param name="Name">What the room is to know it by.</param>
/// <param name="Place">Where it comes among the room's things.</param>
/// <param name="Make">Makes it, a new one each time, in no room, with its place in the room and its settings: a thing only looked at may be made more than once, or never.</param>
/// <param name="After">
/// For one laid <see cref="LaidPlace.Beside"/>, the thing of the room it comes straight after, by its name, and after what was laid
/// straight after that before it: one the file places, or one laid already. Null for what lays it.
/// </param>
public sealed record LaidThing(string Name, LaidPlace Place, Func<Node> Make, string? After = null)
{
    /// <summary>A new one, by its name.</summary>
    public Node Made()
    {
        Node made = Make();
        made.Name = Name;
        return made;
    }
}
