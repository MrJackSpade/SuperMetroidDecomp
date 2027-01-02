using Engine.Content;
using Engine.Json;
using Engine.Shared;
using Engine.Values;
using Game.Rooms;
using Godot;

namespace MapEditor;

/// <summary>Pictures saved of a room, of an area and of an area's map, at the game's own size, and a door's cap as both they and the canvas draw it.</summary>
internal static class RoomPicture
{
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

    /// <summary>A room whole in one of its states, one pixel for each of the game's, drawn as the game draws it as it is entered (<see cref="RoomSight"/>).</summary>
    /// <param name="editor">What the window shares.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="state">Which of its states.</param>
    /// <exception cref="InvalidDataException">A picture behind the room is not there.</exception>
    public static Image Of(Editor editor, string room, string state)
    {
        RoomSight sight = RoomSight.Of(editor.Project, editor.Things, room, state);
        RoomLayout layout = sight.Tiles;
        var size = new Vector2I(layout.Columns, layout.Rows) * Tile.Size;
        Image whole = Image.CreateEmpty(size.X, size.Y, false, Image.Format.Rgba8);
        whole.Fill(layout.Behind);
        foreach (Seen seen in sight.Drawn)
        {
            switch (seen)
            {
                case SeenBackdrop backdrop:
                    LayBackdrop(backdrop);
                    break;
                case SeenTiles tiles:
                    foreach (Vector2I at in Stamp.Places(new Rect2I(0, 0, layout.Columns, layout.Rows)))
                    {
                        if ((tiles.Front ? editor.Pictures.FrontOf(layout[at.X, at.Y], layout.Graphics) : editor.Pictures.Of(layout[at.X, at.Y], layout.Graphics)) is { } picture)
                            Lay(whole, picture, at * Tile.Size);
                    }

                    break;
                case SeenThing { Present: true } thing when RoomEdits.PlaceOf(thing.Thing) is { } at:
                    if (thing.Thing.Text("kind") == Doors.Kind)
                    {
                        if (thing.Capped && CapOf(editor.Things, Doors.Of(room, thing.Name, thing.Thing), layout.Graphics) is { } cap)
                            Lay(whole, PixelsOf(cap.Picture), cap.At);
                    }
                    else if (editor.Things.PictureOf(thing.Thing, layout.Graphics) is { } shown)
                        Lay(whole, PixelsOf(shown.Picture), at + shown.At);
                    break;
            }
        }

        return whole;

        void LayBackdrop(SeenBackdrop backdrop)
        {
            Image picture = PixelsOf(backdrop.Picture ?? throw new InvalidDataException(Words.Of("backdrop_picture_missing", Words.Named(room), backdrop.Named)));
            if (!backdrop.Lies.Repeats)
            {
                Lay(whole, picture, backdrop.Lies.At);
                return;
            }

            for (int y = 0; y < size.Y; y += picture.GetHeight())
            {
                for (int x = 0; x < size.X; x += picture.GetWidth())
                    Lay(whole, picture, new Vector2I(x, y));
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
            using Image picture = Of(editor, room, RoomSight.StatesOf(file).LastOrDefault() ?? "");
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
