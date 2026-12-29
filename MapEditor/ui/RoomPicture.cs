using Engine.Content;
using Engine.Json;
using Engine.Shared;
using Engine.Values;
using Game.Rooms;
using Godot;

namespace MapEditor;

/// <summary>What a room looks like: what of it both the canvas and a picture saved of it are drawn from, and those pictures, of a room and of an area, at the game's own size.</summary>
internal static class RoomPicture
{
    /// <summary>
    /// The pictures behind a room as one of its versions shows them, each as it lies while the view is at the room's top left, a sky's bands
    /// where they start, and a turning floor where it lies level. One shown only in some of the room's versions is shown in those; of the
    /// others shown only when something is so, one alone is: they are the same place before and after something happens. A picture that is
    /// not there is given as none, to be shown as wrong, as the game fails at it as the room is entered.
    /// </summary>
    /// <param name="project">The mod.</param>
    /// <param name="things">What each thing of the room is.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="version">The version shown, by its name.</param>
    /// <param name="graphics">The set of graphics it is drawn with, which a picture of a mod's that leaves its graphics to the room goes by.</param>
    public static IEnumerable<(Texture2D? Picture, string Named, Behind Lies)> BackdropsOf(ModProject project, ThingSettings things, JsonObject room, string version, string graphics)
    {
        (JsonObject Thing, Behind Lies)[] behind = [.. room.ThingsOf().Members.Select(each => each.Value).OfType<JsonObject>()
            .Select(thing => (Thing: thing, Lies: things.BehindOf(thing))).Where(each => each.Lies is not null).Select(each => (each.Thing, each.Lies!))];
        JsonValue?[] versions = [.. Editor.VersionsOf(room).Select(each => ConditionOf(room, each))];
        JsonValue? shown = ConditionOf(room, version);
        bool hasOneOfSeveral = false;
        foreach ((JsonObject thing, Behind lies) in behind)
        {
            JsonValue? when = thing["present_when"];
            bool ofVersions = when is not null && versions.Any(each => each is not null && IsIn(each, when));
            if (ofVersions ? shown is null || !IsIn(shown, when!) : when is not null && hasOneOfSeveral)
                continue;
            hasOneOfSeveral |= when is not null && !ofVersions;
            string picture = thing.Text("picture").Replace(ContentLibrary.GraphicsPlaceholder, graphics, StringComparison.Ordinal);
            yield return (project.Content.Has(picture) ? project.Content.LoadPicture(picture) : null, picture, lies);
        }

        // Whether a condition is one a thing's is, or one of those it holds on.
        static bool IsIn(JsonValue condition, JsonValue thing) =>
            condition.Same(thing) || (thing is JsonObject { Members.Count: 1 } one && one["any"] is JsonArray ways && ways.Items.Any(way => condition.Same(way)));
    }

    /// <summary>
    /// The condition a room's version is chosen on, as a thing placed in that version alone is given it: its own, and none of those before
    /// it; null for a room of one version.
    /// </summary>
    private static JsonValue? ConditionOf(JsonObject room, string version)
    {
        if (room["versions"] is not JsonObject { Members.Count: > 1 } versions)
            return null;
        JsonValue[] earlier = [.. versions.Members.TakeWhile(each => each.Key != version).Select(each => ((JsonObject)each.Value)["when"]).OfType<JsonValue>()];
        JsonValue? own = (versions[version] as JsonObject)?["when"];
        var parts = new List<JsonValue>();
        if (own is not null)
            parts.Add(own);
        if (earlier.Length > 0)
            parts.Add(new JsonObject().Add("none", new JsonArray(earlier)));
        return parts.Count == 1 ? parts[0] : new JsonObject().Add("all", new JsonArray([.. parts]));
    }

    /// <summary>
    /// Whether a thing of a room is drawn behind its tiles: at a depth behind theirs, or at theirs and before its terrain in its file, as
    /// the game draws what is at one depth in the order the room has it (<see cref="Engine.World.RoomDepth"/>), a pipe set in the rock.
    /// </summary>
    /// <param name="things">What each thing of the room is.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The thing's name in it.</param>
    public static bool IsBehindTiles(ThingSettings things, JsonObject room, string name)
    {
        var all = room.ThingsOf().Members.Select(each => each.Key).ToList();
        int depth = things.DepthOf(room.ThingOf(name)!);
        int terrain = all.FindIndex(each => room.ThingOf(each)!.Text("kind") == "terrain");
        return depth < Engine.World.RoomDepth.Tiles || (depth == Engine.World.RoomDepth.Tiles && terrain >= 0 && all.IndexOf(name) < terrain);
    }

    /// <summary>A room's layout as it is drawn as the room is entered: with the patches its things lay then laid over it.</summary>
    /// <param name="things">What each thing of the room is.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="layout">The layout drawn.</param>
    public static RoomLayout AtRest(ThingSettings things, JsonObject room, RoomLayout layout) =>
        layout.Patched(room.ThingsOf().Members.Select(each => each.Value).OfType<JsonObject>().SelectMany(things.PatchesOf));

    /// <summary>A door's cap as it stands before the doorway, and where; null where the graphics have none.</summary>
    public static (Texture2D Picture, Vector2I At)? CapOf(ThingSettings things, Door door, string graphics)
    {
        if (door.Cap is not { } cap)
            return null;
        string facing = door.At.Side switch { Side.Left => "right", Side.Right => "left", Side.Up => "down", _ => "up" };
        JsonObject standing = new JsonObject().Add("definition", new JsonText($"objects/door_cap_{cap.ToString().ToLowerInvariant()}_{facing}.json"));
        if (things.PictureOf(standing, graphics) is not { } seen)
            return null;
        Vector2I into = -Doors.Beyond(door.At.Side) * (Doors.IsWall(door.At.Side) ? 16 : 32);
        return (seen.Picture, Doors.AreaOf(door.At).Position + into + seen.At);
    }

    /// <summary>A room whole, one pixel for each of the game's.</summary>
    /// <param name="editor">What the window shares.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="version">Which of its versions.</param>
    public static Image Of(Editor editor, string room, string version)
    {
        ModProject project = editor.Project;
        JsonObject file = project.Room(room);
        RoomLayout layout = AtRest(editor.Things, file, project.Layout(Editor.LayoutOf(file, version)));
        var size = new Vector2I(layout.Columns, layout.Rows) * Tile.Size;
        Image whole = Image.CreateEmpty(size.X, size.Y, false, Image.Format.Rgba8);
        whole.Fill(layout.Behind);
        foreach ((Texture2D? texture, string named, Behind lies) in BackdropsOf(project, editor.Things, file, version, layout.Graphics))
        {
            Image picture = PixelsOf(texture ?? throw new InvalidDataException(Words.Of("backdrop_picture_missing", Words.Named(room), named)));
            if (!lies.Repeats)
            {
                Lay(whole, picture, lies.At);
                continue;
            }

            for (int y = 0; y < size.Y; y += picture.GetHeight())
            {
                for (int x = 0; x < size.X; x += picture.GetWidth())
                    Lay(whole, picture, new Vector2I(x, y));
            }
        }

        LayThings(behind: true);
        foreach (Vector2I at in Stamp.Places(new Rect2I(0, 0, layout.Columns, layout.Rows)))
        {
            if (editor.Pictures.Of(layout[at.X, at.Y], layout.Graphics) is { } picture)
                Lay(whole, picture, at * Tile.Size);
        }

        LayThings(behind: false);
        return whole;

        void LayThings(bool behind)
        {
            foreach ((string name, JsonValue value) in file.ThingsOf().Members)
            {
                var thing = (JsonObject)value;
                if (RoomEdits.PlaceOf(thing) is not { } at || IsBehindTiles(editor.Things, file, name) != behind)
                    continue;
                if (thing.Text("kind") == Doors.Kind)
                {
                    if (CapOf(editor.Things, Doors.Of(room, name, thing), layout.Graphics) is { } cap)
                        Lay(whole, PixelsOf(cap.Picture), cap.At);
                }
                else if (editor.Things.PictureOf(thing, layout.Graphics) is { } seen)
                    Lay(whole, PixelsOf(seen.Picture), at + seen.At);
            }
        }
    }

    /// <summary>The rooms of an area together, each where its map has it, one pixel for each of the game's.</summary>
    /// <exception cref="InvalidDataException">The area has no room on its map.</exception>
    public static Image OfArea(Editor editor, string area)
    {
        ModProject project = editor.Project;
        (string Room, JsonObject File)[] rooms = [.. project.Rooms.Select(room => (Room: room, File: project.Room(room))).Where(each => each.File.Text("area") == area && RoomEdits.CellsOf(each.File).Count > 0)
            .OrderBy(each => project.IsNew(each.Room))];
        Rect2I all = Bounds(rooms.SelectMany(each => RoomEdits.CellsOf(each.File).Select(cell => RoomEdits.CellOf(each.File) + cell)), area);
        Image whole = Image.CreateEmpty(all.Size.X * RoomEdits.Screen, all.Size.Y * RoomEdits.Screen, false, Image.Format.Rgba8);
        whole.Fill(Colors.Black);
        foreach ((string room, JsonObject file) in rooms)
        {
            using Image picture = Of(editor, room, Editor.VersionsOf(file).LastOrDefault() ?? "");
            foreach (Vector2I cell in RoomEdits.CellsOf(file))
                whole.BlitRect(picture, new Rect2I(cell * RoomEdits.Screen, RoomEdits.Screen, RoomEdits.Screen), (RoomEdits.CellOf(file) + cell - all.Position) * RoomEdits.Screen);
        }

        return whole;
    }

    /// <summary>An area's map as the pause screen shows it with every cell explored, one pixel for each of the game's.</summary>
    /// <exception cref="InvalidDataException">The area's map has no cell.</exception>
    public static Image OfMap(ModProject project, string area)
    {
        AreaData map = new();
        map.Deserialize(project.Area(AreaMap.FileOf(area)).ToString());
        Rect2I all = Bounds(map.Cells.Select(cell => new Vector2I(cell.Column, cell.Row)), area).Grow(1);
        int size = map.TileSize;
        Image whole = Image.CreateEmpty(all.Size.X * size, all.Size.Y * size, false, Image.Format.Rgba8);
        whole.Fill(Colors.Black);
        Image sheet = project.Content.ReadPicture(map.Sheet);
        foreach (AreaCellData cell in map.Cells)
            Put(cell.Shows, new Vector2I(cell.Column, cell.Row));
        foreach (AreaMarkerData marker in map.Markers ?? [])
        {
            if (marker.Shows is { Length: > 0 } shows)
                Put(shows, new Vector2I(marker.Column, marker.Row));
            else if (marker.Picture is { Length: > 0 } picture)
                Lay(whole, Turned(project.Content.ReadPicture(picture), marker.Turn ?? 0), new Vector2I(marker.X ?? 0, marker.Y ?? 0) - all.Position * size);
        }

        return whole;

        void Put(string shows, Vector2I at)
        {
            TilePlaceData place = map.Tiles[shows];
            Lay(whole, Turned(sheet.GetRegion(new Rect2I(place.Column * size, place.Row * size, size, size)), place.Turn ?? 0), (at - all.Position) * size);
        }

        static Image Turned(Image picture, int turn)
        {
            var turned = (Image)picture.Duplicate();
            PictureTurns.Turn(turned, (PictureTurn)turn);
            return turned;
        }
    }

    /// <summary>The cells from the first of some to the last.</summary>
    private static Rect2I Bounds(IEnumerable<Vector2I> cells, string area)
    {
        Rect2I? all = cells.Select(cell => (Rect2I?)new Rect2I(cell, Vector2I.One)).Aggregate((Rect2I?)null, (whole, cell) => whole?.Merge(cell!.Value) ?? cell);
        return all ?? throw new InvalidDataException(Words.Of("area_is_empty", Words.Named(area)));
    }

    /// <summary>A picture's pixels, four bytes each.</summary>
    private static Image PixelsOf(Texture2D picture) => Whole(ContentLibrary.PixelsOf(picture));

    /// <summary>An image with four bytes a pixel.</summary>
    private static Image Whole(Image image)
    {
        if (image.GetFormat() == Image.Format.Rgba8)
            return image;
        var made = (Image)image.Duplicate();
        made.Convert(Image.Format.Rgba8);
        return made;
    }

    /// <summary>Lays a picture over another with its corner at a place.</summary>
    private static void Lay(Image on, Image picture, Vector2I at) => on.BlendRect(Whole(picture), new Rect2I(Vector2I.Zero, picture.GetSize()), at);
}
