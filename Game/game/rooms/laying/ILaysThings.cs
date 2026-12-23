using Engine.Content;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A thing a room's file places that lays others in the room beside it: what always goes with it, which the file then does
/// not name. A save station lays the place a game saved at it resumes at.
/// </summary>
/// <remarks>
/// What it lays is said once, here, and read twice (<see cref="RoomLaying"/>): as the room is built, whose things they then
/// are as if its file had placed them, and as the world's index takes the room's outline from its file alone.
/// </remarks>
public interface ILaysThings
{
    /// <summary>
    /// What it lays, in order: each made of its own settings alone, which are all it has when it is asked, before it is in a room
    /// that is set up. What each is there on is the thing's own condition (<see cref="Engine.World.IPlaced.PresentWhen"/>),
    /// given to it here: one given none is there whether or not what lays it is.
    /// </summary>
    /// <param name="content">What a thing made from a definition is made by.</param>
    /// <exception cref="LayingException">Its settings do not fit together.</exception>
    IEnumerable<LaidThing> Lays(ContentLibrary content);
}

/// <summary>What is wrong with the settings a room's file gives a thing that lays others: <see cref="RoomLaying"/> tells of it with the file.</summary>
/// <param name="what">What is wrong, read on after the thing's name, as "does not name its way out".</param>
public sealed class LayingException(string what) : Exception(what);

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

/// <summary>Where a laid thing comes among the room's things, whose order they enter the room and take their turns in.</summary>
public enum LaidPlace
{
    /// <summary>Straight after what lays it, and after what that laid there before it; or so after another thing (<see cref="LaidThing.After"/>).</summary>
    Beside,

    /// <summary>Among the room's ways out, which its file gives in the order of their names: before the first whose name comes after its own; after everything of a room with no other.</summary>
    AmongWaysOut,

    /// <summary>
    /// After the room's surroundings that follow what lays it without a break: its liquids, its effects, its heat and what those
    /// laid here before, where the files give the glow that shines over them; and a sequence after any of those there too, where
    /// the files give what a liquid does to the room.
    /// </summary>
    AfterSurroundings,

    /// <summary>After everything of the room, where its file gives the places play begins at.</summary>
    Last,
}
