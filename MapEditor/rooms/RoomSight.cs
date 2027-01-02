using Engine.Content;
using Engine.Json;
using Engine.World;
using Godot;

namespace MapEditor;

/// <summary>Something of a room that is drawn, at the depth the game draws it at (<see cref="RoomDepth"/>).</summary>
/// <param name="Depth">Where it is drawn against the rest, from the back to the front; what is at one depth is drawn in the order given.</param>
internal abstract record Seen(float Depth);

/// <summary>A picture behind the room, or the part of it that lies in front of the things standing in the room.</summary>
/// <param name="Depth">Its depth.</param>
/// <param name="Name">What the room's file calls the thing that is the picture.</param>
/// <param name="Picture">The picture; null where it is not there, which is shown as wrong.</param>
/// <param name="Named">The picture's name.</param>
/// <param name="Lies">How it lies in the room.</param>
/// <param name="Front">Whether it is the part in front of the things, which is drawn whole, as the tiles are.</param>
internal sealed record SeenBackdrop(float Depth, string Name, Texture2D? Picture, string Named, Behind Lies, bool Front) : Seen(Depth);

/// <summary>The room's tiles, or the parts of them that lie in front of the things standing in the room.</summary>
/// <param name="Depth">Their depth.</param>
/// <param name="Front">Whether it is those parts.</param>
internal sealed record SeenTiles(float Depth, bool Front) : Seen(Depth);

/// <summary>A thing of the room.</summary>
/// <param name="Depth">Its depth.</param>
/// <param name="Name">What the room's file calls it.</param>
/// <param name="Thing">The thing as the room's file says it.</param>
/// <param name="Present">
/// Whether it is seen in the state shown; one that is not is in another state of the room, or lies on none of the room's screens.
/// </param>
/// <param name="Capped">For a door, whether its cap is there in the state shown.</param>
internal sealed record SeenThing(float Depth, string Name, JsonObject Thing, bool Present, bool Capped) : Seen(Depth);

/// <summary>
/// What of a room is drawn in one of its states, back to front, as the game draws it as it is entered: the pictures behind it, the
/// things behind its tiles, its tiles with the patches laid then, the things standing in it, the parts of its pictures and tiles
/// that lie in front of those things, and what lies in front of all of the room. The room's canvas and a picture saved of it are
/// both drawn from it.
/// </summary>
/// <remarks>
/// A state is chosen by its condition as the room is entered, and the states before it are not: what is so in it is what its own
/// condition asks, and nothing else. A thing whose condition, or a door's cap whose condition, asks about what a state is chosen by,
/// or about the way the room is entered, is there in the states whose condition says so; one whose condition asks about nothing of
/// that is there in every state. A thing shown only while a patch is laid is there where the state or a thing lays it as the room is
/// entered, and one hidden while a patch is laid is not. A thing whose picture lies on none of the room's screens is not seen, though
/// the game has it there.
/// </remarks>
internal sealed class RoomSight
{
    /// <summary>The state's tiles, with the patches laid as the room is entered.</summary>
    public RoomLayout Tiles { get; }

    /// <summary>What is drawn, back to front.</summary>
    public IReadOnlyList<Seen> Drawn { get; }

    /// <summary>The picture behind the room that its second layer is, painted tile by tile: the first the state shows, not its rock; null for none.</summary>
    public SeenBackdrop? SecondLayer => Drawn.OfType<SeenBackdrop>().FirstOrDefault(each => !each.Front && !each.Lies.IsRock && each.Picture is not null);

    /// <summary>For each of the room's screens that the state's tiles leave blank, one tile all over, the tiles another state has there; none for most rooms.</summary>
    public IReadOnlyDictionary<Vector2I, RoomLayout> ElsewhereTiles { get; }

    /// <summary>What a state of a room shows.</summary>
    private RoomSight(RoomLayout tiles, IReadOnlyList<Seen> drawn, IReadOnlyDictionary<Vector2I, RoomLayout> elsewhere) =>
        (Tiles, Drawn, ElsewhereTiles) = (tiles, drawn, elsewhere);

    /// <summary>What one of a room's states shows.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="things">What each thing of the room is.</param>
    /// <param name="room">The room's file, by its path.</param>
    /// <param name="state">The state, by its name; empty for a room of none.</param>
    public static RoomSight Of(ModProject project, ThingSettings things, string room, string state)
    {
        JsonObject file = project.Room(room);
        var asked = new StateConditions(file, state);
        RoomLayout layout = project.Layout(LayoutOf(file, state));
        (string Name, JsonObject Thing)[] all = [.. file.ThingsOf().Members.Where(each => each.Value is JsonObject).Select(each => (each.Key, (JsonObject)each.Value))];
        HashSet<string> laid = [.. asked.Patches, .. all.Where(each => asked.Holds(each.Thing["present_when"])).SelectMany(each => things.PatchesOf(each.Thing))];
        RoomLayout tiles = layout.Patched(asked.Patches.Concat(all.Where(each => asked.Holds(each.Thing["present_when"])).SelectMany(each => things.PatchesOf(each.Thing))));

        var drawn = new List<Seen> { new SeenTiles(RoomDepth.Tiles, Front: false), new SeenTiles(RoomDepth.TilesInFront, Front: true) };
        int terrain = Array.FindIndex(all, each => each.Thing.Text("kind") == "terrain");
        IReadOnlyList<Vector2I> cells = RoomEdits.CellsOf(file);
        bool hasOneOfSeveral = false;
        ContentLibrary content = tiles.Graphics.Length > 0 ? project.Content.DrawnWith(tiles.Graphics) : project.Content;
        for (int at = 0; at < all.Length; at++)
        {
            (string name, JsonObject thing) = all[at];
            bool present = asked.Holds(thing["present_when"])
                && (thing.Text("shown_while_changed") is not { Length: > 0 } shownWhile || laid.Contains(shownWhile))
                && (thing["hidden_while_changed"] as JsonArray)?.Items.OfType<JsonText>().Any(each => laid.Contains(each.Value)) != true;
            if (things.BehindOf(thing) is { } lies)
            {
                // Of the pictures shown only when something is so that no state is chosen by, one alone is drawn: they are the same
                // place before and after.
                JsonValue? when = thing["present_when"];
                if (!present || (when is not null && !asked.Relates(when) && hasOneOfSeveral))
                    continue;
                hasOneOfSeveral |= when is not null && !asked.Relates(when);
                string picture = thing.Text("picture").Replace(ContentLibrary.GraphicsPlaceholder, tiles.Graphics, StringComparison.Ordinal);
                bool there = project.Content.Has(picture);
                drawn.Add(new SeenBackdrop(lies.IsRock ? RoomDepth.Tiles - 0.1f : RoomDepth.Backdrop, name, there ? project.Content.LoadPicture(picture) : null, picture, lies, Front: false));
                if (there && content.LoadFrontOf(picture) is { } front)
                    drawn.Add(new SeenBackdrop(RoomDepth.BackdropInFront, name, front, picture, lies, Front: true));
                continue;
            }

            if (RoomEdits.PlaceOf(thing) is not { } place)
                continue;
            // What lies on none of the room's screens is never seen, as the Colosseum's green cap below it, which the cartridge places there.
            if (present && cells.Count > 0 && things.PictureOf(thing, tiles.Graphics) is { } seen
                && !cells.Any(cell => new Rect2I(cell * RoomEdits.Screen, RoomEdits.Screen, RoomEdits.Screen).Intersects(new Rect2I(place + seen.At, (Vector2I)seen.Picture.GetSize()))))
                present = false;
            int depth = things.DepthOf(thing);
            // What is at the tiles' depth is drawn in the order the room has it: before the terrain, behind the tiles.
            bool behind = depth < RoomDepth.Tiles || (depth == RoomDepth.Tiles && terrain >= 0 && at < terrain);
            float drawnAt = behind ? Math.Min(depth, RoomDepth.Tiles - 0.25f) : Math.Max(depth, RoomDepth.Tiles + 0.25f);
            drawn.Add(new SeenThing(drawnAt, name, thing, present, Capped: present && CapIsThere(asked, thing)));
        }

        return new RoomSight(tiles, [.. drawn.Select((seen, order) => (seen, order)).OrderBy(each => each.seen.Depth).ThenBy(each => each.order).Select(each => each.seen)],
            Elsewhere(project, file, state, layout));
    }

    /// <summary>Whether a door's cap is there: it has one, and that one's condition holds.</summary>
    private static bool CapIsThere(StateConditions asked, JsonObject door) =>
        (door["parts"] as JsonObject)?.Members.Select(each => each.Value).OfType<JsonObject>().Where(part => part.Text("kind") == "door_cap")
            .Any(cap => asked.Holds(cap["present_when"])) ?? false;

    /// <summary>The path of the layout one of a room's states is drawn with: its own, or else the terrain's.</summary>
    /// <param name="room">The room's file.</param>
    /// <param name="state">The state, by its name.</param>
    public static string LayoutOf(JsonObject room, string state) =>
        ((room["versions"] as JsonObject)?[state] as JsonObject)?.Text("layout_file") is { Length: > 0 } own ? own : ModProject.LayoutsOf(room)[0];

    /// <summary>The names of a room's states, in order; none for a room of one.</summary>
    /// <param name="room">The room's file.</param>
    public static IReadOnlyList<string> StatesOf(JsonObject room) => [.. (room["versions"] as JsonObject)?.Members.Select(state => state.Key) ?? []];

    /// <summary>Whether a screen of a layout is one tile all over, as the part of a room played as a room of its own is walled off in the other's layout.</summary>
    private static bool IsBlank(RoomLayout layout, Rect2I screen)
    {
        Tile first = layout[screen.Position.X, screen.Position.Y];
        return Stamp.Places(screen).All(at => layout[at.X, at.Y] == first);
    }

    /// <summary>For each screen a state's layout has blank (<see cref="IsBlank"/>), the first other state's layout that has not, as a room played in parts has.</summary>
    private static Dictionary<Vector2I, RoomLayout> Elsewhere(ModProject project, JsonObject room, string state, RoomLayout shown)
    {
        var found = new Dictionary<Vector2I, RoomLayout>();
        string own = LayoutOf(room, state);
        RoomLayout[] others = [.. StatesOf(room).Select(each => LayoutOf(room, each)).Where(path => path != own).Distinct().Select(project.Layout)
            .Where(other => other.Columns == shown.Columns && other.Rows == shown.Rows)];
        if (others.Length == 0)
            return found;
        const int size = RoomEdits.ScreenTiles;
        for (int y = 0; y < shown.Rows; y += size)
        {
            for (int x = 0; x < shown.Columns; x += size)
            {
                var screen = new Rect2I(x, y, size, size).Intersection(new Rect2I(0, 0, shown.Columns, shown.Rows));
                if (!IsBlank(shown, screen))
                    continue;
                if (others.FirstOrDefault(other => !IsBlank(other, screen)) is { } filled)
                    found[new Vector2I(x, y) / size] = filled;
            }
        }

        return found;
    }

    /// <summary>What is so in one of a room's states, as the room is entered in it.</summary>
    private sealed class StateConditions
    {
        /// <summary>What conditions ask that is so in the state: what its own condition asks, each as its JSON.</summary>
        private readonly HashSet<string> _so = new(StringComparer.Ordinal);

        /// <summary>What any state's condition asks, each as its JSON: what the states are chosen by.</summary>
        private readonly HashSet<string> _chosenBy = new(StringComparer.Ordinal);

        /// <summary>What is so in a state of a room.</summary>
        public StateConditions(JsonObject room, string state)
        {
            var states = room["versions"] as JsonObject;
            foreach ((string name, JsonValue value) in states?.Members ?? [])
            {
                JsonValue? when = (value as JsonObject)?["when"];
                foreach (JsonObject asked in Questions(when))
                    _chosenBy.Add(asked.ToString());
                if (name == state)
                {
                    foreach (JsonObject asked in Asks(when))
                        _so.Add(asked.ToString());
                }
            }

            Patches = [.. ((states?[state] as JsonObject)?["patches"] as JsonArray)?.Items.OfType<JsonText>().Select(each => each.Value) ?? []];
        }

        /// <summary>The patches the state lays over its tiles, in order.</summary>
        public IReadOnlyList<string> Patches { get; }

        /// <summary>
        /// Whether a thing with a condition is there: it has none; or it asks about nothing a state is chosen by, nor about the way
        /// the room is entered; or it holds with what the state's condition asks so, and all else not.
        /// </summary>
        public bool Holds(JsonValue? condition) => condition is null || !Relates(condition) || IsTrue(condition);

        /// <summary>Whether a condition asks about what a state is chosen by, or about the way the room is entered.</summary>
        public bool Relates(JsonValue condition) => Questions(condition).Any(asked => _chosenBy.Contains(asked.ToString()) || asked["entered_at"] is not null);

        /// <summary>Its answer, what the state's condition asks being so and all else not.</summary>
        private bool IsTrue(JsonValue condition) => condition is JsonObject asked && asked.Members.Count == 1 && asked.Members.First() is var (kind, parts)
            ? kind switch
            {
                "all" => Parts(parts).All(IsTrue),
                "any" => Parts(parts).Any(IsTrue),
                "none" => !Parts(parts).Any(IsTrue),
                _ => _so.Contains(asked.ToString()),
            }
            : throw new InvalidDataException($"A condition is one question: {condition}");

        /// <summary>The questions a condition is made of, whatever it does with them.</summary>
        private static IEnumerable<JsonObject> Questions(JsonValue? condition) => condition is JsonObject { Members.Count: 1 } asked
            ? asked.Members.First().Key is "all" or "any" or "none" ? Parts(asked.Members.First().Value).SelectMany(Questions) : [asked]
            : [];

        /// <summary>The questions a condition needs answered yes: all of them, and each way of one that holds in any of several.</summary>
        private static IEnumerable<JsonObject> Asks(JsonValue? condition) => condition is JsonObject { Members.Count: 1 } asked
            ? asked.Members.First().Key switch { "all" or "any" => Parts(asked.Members.First().Value).SelectMany(Asks), "none" => [], _ => [asked] }
            : [];

        /// <summary>The conditions of one that holds of several.</summary>
        private static IEnumerable<JsonValue> Parts(JsonValue parts) => parts as JsonArray is { } list ? list.Items : [];
    }
}
