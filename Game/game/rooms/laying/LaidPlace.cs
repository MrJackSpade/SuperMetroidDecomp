using Engine.Content;
using Godot;

namespace Game.Rooms;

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
