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
