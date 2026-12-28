using Engine.Content;
using Engine.Json;
using Engine.Shared;
using Engine.Values;
using Godot;

namespace MapEditor;

/// <summary>
/// The map of an area, as the pause screen shows it: a small picture for each cell. A room the mod adds is given the pictures of the
/// area's own sheet that have walls where the room has them, with a gap where one of its doors is.
/// </summary>
internal static class AreaMap
{
    /// <summary>What a side of a cell's picture shows.</summary>
    private enum Edge
    {
        /// <summary>Nothing: the room goes on.</summary>
        Open,

        /// <summary>A wall.</summary>
        Wall,

        /// <summary>A wall with a gap for a door.</summary>
        Door,
    }

    /// <summary>The file of an area's map.</summary>
    public static string FileOf(string area) => $"areas/{area}.json";

    /// <summary>The sides of each picture of an area's sheet, by its name, worked out from its pixels once.</summary>
    private static readonly Dictionary<string, IReadOnlyList<(string Name, Edge[] Sides, int Marks)>> Sheets = new(StringComparer.Ordinal);

    /// <summary>The state with a room's cells put on its area's map.</summary>
    public static ModState Place(ModProject project, ModState state, string room)
    {
        JsonObject file = state.Rooms.GetValueOrDefault(room) ?? project.Room(room);
        string path = FileOf(file.Text("area"));
        JsonObject area = state.Areas.GetValueOrDefault(path) ?? project.Area(path);
        Vector2I corner = RoomEdits.CellOf(file);
        HashSet<Vector2I> own = [.. RoomEdits.CellsOf(file)];
        IReadOnlyList<Door> doors = Doors.In(room, file);
        var cells = ((area["cells"] as JsonArray)?.Items ?? []).ToList();
        cells.RemoveAll(cell => own.Contains(PlaceOf((JsonObject)cell) - corner));
        foreach (Vector2I cell in own.OrderBy(cell => cell.Y).ThenBy(cell => cell.X))
        {
            Edge[] sides = [.. Enum.GetValues<Side>().Select(side => doors.Any(door => door.At == new DoorPlace(room, cell, side)) ? Edge.Door
                : own.Contains(cell + Doors.Beyond(side)) ? Edge.Open : Edge.Wall)];
            cells.Add(new JsonObject().Add("column", new JsonNumber(corner.X + cell.X)).Add("row", new JsonNumber(corner.Y + cell.Y)).Add("shows", new JsonText(PictureFor(project, area, sides))));
        }

        return state with { Areas = state.Areas.SetItem(path, area.With("cells", new JsonArray(cells))) };
    }

    /// <summary>The state with a room's cells taken off its area's map.</summary>
    public static ModState Lift(ModProject project, ModState state, string room)
    {
        JsonObject file = state.Rooms.GetValueOrDefault(room) ?? project.Room(room);
        string path = FileOf(file.Text("area"));
        JsonObject area = state.Areas.GetValueOrDefault(path) ?? project.Area(path);
        Vector2I corner = RoomEdits.CellOf(file);
        HashSet<Vector2I> own = [.. RoomEdits.CellsOf(file)];
        // Two rooms may lie over each other while one is moved: a cell another room has is left as that one's.
        foreach (string other in project.Rooms.Where(other => other != room && !state.Gone.Contains(other)))
        {
            JsonObject beside = state.Rooms.GetValueOrDefault(other) ?? project.Room(other);
            if (beside.Text("area") == file.Text("area"))
                own.ExceptWith(RoomEdits.CellsOf(beside).Select(cell => RoomEdits.CellOf(beside) + cell - corner));
        }

        JsonValue[] kept = [.. ((area["cells"] as JsonArray)?.Items ?? []).Where(cell => !own.Contains(PlaceOf((JsonObject)cell) - corner))];
        return state with { Areas = state.Areas.SetItem(path, area.With("cells", new JsonArray(kept))) };
    }

    /// <summary>The state with a room's cells drawn again, as its doors are otherwise; a room on no map as it was.</summary>
    public static ModState Redrawn(ModProject project, ModState state, string room) =>
        RoomEdits.CellsOf(state.Rooms.GetValueOrDefault(room) ?? project.Room(room)).Count == 0 ? state : Place(project, state, room);

    /// <summary>The state with one of the mod's rooms moved to another cell of its map.</summary>
    public static ModState Moved(ModProject project, ModState state, string room, Vector2I to)
    {
        state = Lift(project, state, room);
        state = state.EditRoom(project, room, file => file.With("map_cell", JsonEdit.List(to.X, to.Y)));
        return Place(project, state, room);
    }

    /// <summary>Where a cell of an area's map lies.</summary>
    private static Vector2I PlaceOf(JsonObject cell) => new((int)((JsonNumber)cell["column"]!).Value, (int)((JsonNumber)cell["row"]!).Value);

    /// <summary>The picture of an area's sheet nearest to the sides wanted: the most of them right, a door shown as a wall before a wall left out.</summary>
    private static string PictureFor(ModProject project, JsonObject area, Edge[] sides) => SheetOf(project, area)
        .MinBy(picture => picture.Sides.Zip(sides).Sum(pair => pair.First == pair.Second ? 0 : pair.First != Edge.Open && pair.Second != Edge.Open ? 10 : 100) + picture.Marks).Name;

    /// <summary>Every picture of an area's sheet with what its sides show.</summary>
    private static IReadOnlyList<(string Name, Edge[] Sides, int Marks)> SheetOf(ModProject project, JsonObject area)
    {
        if (Sheets.TryGetValue(area.Text("name"), out var known))
            return known;
        Image sheet = project.Game.ReadPicture(area.Text("sheet"));
        int size = (int)((JsonNumber)area["tile_size"]!).Value;
        var read = new List<(string, Edge[], int)>();
        foreach ((string name, JsonValue value) in ((JsonObject)area["tiles"]!).Members)
        {
            var place = new TilePlaceData();
            place.Deserialize(value.ToString());
            Image picture = sheet.GetRegion(new Rect2I(place.Column * size, place.Row * size, size, size));
            PictureTurns.Turn(picture, (PictureTurn)(place.Turn ?? 0));
            // A wall is white along its side, away from the corners, which the walls beside it share.
            bool Lit(int x, int y) => picture.GetPixel(x, y) is { A: > 0.5f, R: > 0.9f, G: > 0.9f, B: > 0.9f };
            Edge Along(Func<int, bool> lit) => !(lit(1) && lit(2) && lit(size - 3) && lit(size - 2)) ? Edge.Open : lit(size / 2 - 1) && lit(size / 2) ? Edge.Wall : Edge.Door;
            Edge[] sides = [Along(at => Lit(0, at)), Along(at => Lit(size - 1, at)), Along(at => Lit(at, 0)), Along(at => Lit(at, size - 1))];
            // What is drawn within a picture, as the mark of an elevator, is no wall of a plain room; nor is one with a part of it clear.
            int marks = Stamp.Places(new Rect2I(0, 0, size, size)).Count(at => picture.GetPixel(at.X, at.Y) is var pixel
                && (pixel.A < 0.5f || (at.X > 0 && at.Y > 0 && at.X < size - 1 && at.Y < size - 1 && Lit(at.X, at.Y))));
            read.Add((name, sides, marks));
        }

        return Sheets[area.Text("name")] = read;
    }
}
