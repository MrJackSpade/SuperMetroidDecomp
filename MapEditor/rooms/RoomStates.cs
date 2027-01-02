using Engine.Json;

namespace MapEditor;

/// <summary>
/// What is done to the states of a room (its file's <c>versions</c>): one added, one deleted, and the condition one is chosen by. The
/// game takes the first state whose condition holds as the room is entered, so the order of them is the order they are asked in; a state
/// with no condition is taken whenever it is asked, and a room keeps one state at the least.
/// </summary>
internal static class RoomStates
{
    /// <summary>
    /// The mod with a state added to a room, asked before every other: a copy of one of its states, its layout, music and all, chosen
    /// by the condition given.
    /// </summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="named">The new state's name in words, which its name in the file is made of.</param>
    /// <param name="copyOf">The state it is a copy of, by its name.</param>
    /// <param name="when">The condition it is chosen by.</param>
    /// <param name="added">Its name in the file.</param>
    /// <exception cref="InvalidDataException">The name has no letter or number, or the state copied is not there.</exception>
    public static ModState Added(ModProject project, ModState state, string room, string named, string copyOf, JsonValue when, out string added)
    {
        JsonObject file = project.Room(room);
        var states = file["versions"] as JsonObject ?? new JsonObject();
        if (states[copyOf] is not JsonObject copied)
            throw new InvalidDataException(Words.Of("no_state", copyOf));
        string id = Words.FileNameOf(named);
        if (id.Length == 0)
            throw new InvalidDataException(Words.Of("state_needs_name"));
        string name = JsonEdit.Free(id, taken => states[taken] is not null);
        var made = new JsonObject().Add(name, copied.With("when", when));
        foreach ((string key, JsonValue each) in states.Members)
            made.Add(key, each);
        added = name;
        return state.EditRoom(project, room, json => json.With("versions", made));
    }

    /// <summary>The mod with one of a room's states deleted.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The state, by its name.</param>
    /// <exception cref="InvalidDataException">It is the room's last state.</exception>
    public static ModState Deleted(ModProject project, ModState state, string room, string name)
    {
        if (RoomSight.StatesOf(project.Room(room)).Count <= 1)
            throw new InvalidDataException(Words.Of("last_state"));
        return state.EditRoom(project, room, json => json.Within("versions", states => states.Without(name)));
    }

    /// <summary>The mod with one of a room's states chosen by another condition; by none, for one taken whenever it is asked.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The state, by its name.</param>
    /// <param name="when">The condition; null for none.</param>
    public static ModState WithCondition(ModProject project, ModState state, string room, string name, JsonValue? when) =>
        state.EditRoom(project, room, json => json.Within("versions", states => states.Within(name, each => when is null ? each.Without("when") : each.With("when", when))));
}
