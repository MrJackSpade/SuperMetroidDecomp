using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A thing that shows, as its room is entered and before anything in it has played, more than the first picture of its
/// definition, or other than it: one whose look is put together as it enters its room, of several visuals, of a picture its
/// data names in its own words, or of the room's tiles changed by a patch it lays. A picture of the room as it is entered, as
/// the map editor draws one, shows it so. A thing that is not yet seen as its room is entered shows what it is seen as once it
/// appears, as a boss that rises or fades in; one that stands in several places in turn shows each of them; and one that is
/// never seen, as a vent or a source of enemies, shows what it makes, seen through.
/// </summary>
/// <remarks>
/// What it shows is asked of one made of its room's file alone, its settings given and in no room: it reads what it needs of
/// its definition from the library it is given. Each class says it beside the code that shows it as it enters its room, from
/// the same values, so that the two say the same.
/// </remarks>
public interface IShownAtRest
{
    /// <summary>The pictures it shows as its room is entered, the first beneath the others; none for nothing.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    IReadOnlyList<RestPicture> ShownAtRest(ContentLibrary content);

    /// <summary>The patches of its room's tiles it lays as its room is entered, by their names, in the order it lays them.</summary>
    /// <param name="content">The library its definition is read from.</param>
    IReadOnlyList<string> PatchesAtRest(ContentLibrary content) => [];
}
