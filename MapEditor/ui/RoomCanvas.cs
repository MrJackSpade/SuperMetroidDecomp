using Engine.Json;
using Engine.Shared;
using Godot;

namespace MapEditor;

/// <summary>
/// The room open, as the game's own pictures show it, and what the tool in hand does in it. The wheel looks nearer and farther, and the
/// middle button moves about.
/// </summary>
internal sealed partial class RoomCanvas : Control
{
    /// <summary>How near the room may be looked at, in the window's pixels to one of the game's.</summary>
    private const float Nearest = 8, Farthest = 0.125f;

    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The room's tiles, a picture for each of its screens, with the tiles each was drawn of.</summary>
    private readonly Dictionary<Vector2I, (ImageTexture Picture, Tile[] Of)> _screens = [];

    /// <summary>What the screens drawn are of.</summary>
    private string _drawn = "";

    /// <summary>How many of the window's pixels show one of the room's, and where the room's top left is.</summary>
    private float _zoom = 1;

    /// <summary>Where the room's top left lies in the control.</summary>
    private Vector2 _corner;

    /// <summary>The room the view was last fitted to.</summary>
    private string _fitted = "";

    /// <summary>Where the mouse was last, in the control.</summary>
    private Vector2 _mouse;

    /// <summary>The place of the tile under the mouse; null while it is elsewhere.</summary>
    private Vector2I? _under;

    /// <summary>Where the button went down, on what tile; null while it is up.</summary>
    private Vector2I? _from;

    /// <summary>The thing being moved, how far from its place it was taken hold of, and whether it has moved yet.</summary>
    private (string Thing, Vector2 By, bool Moved)? _held;

    /// <summary>The brush's picture, and what it was made of.</summary>
    private (Stamp Of, string Graphics, ImageTexture Picture)? _brush;

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public RoomCanvas() => _editor = null!;

    /// <summary>The canvas of an editor's window.</summary>
    public RoomCanvas(Editor editor)
    {
        _editor = editor;
        ClipContents = true;
        FocusMode = FocusModeEnum.Click;
        CustomMinimumSize = new Vector2(320, 240);
        this.Pixelled().Wide().Tall();
        MouseExited += () =>
        {
            _under = null;
            QueueRedraw();
        };
        Resized += () => _fitted = "";
    }

    /// <summary>The tile under the mouse, in words; empty while it is elsewhere.</summary>
    public string Where => _under is { } at ? $"{at.X}, {at.Y}" : "";

    /// <summary>Told as the mouse comes onto another tile.</summary>
    public event Action? Moved;

    /// <summary>Draws the room again of what is so now.</summary>
    public void Refresh()
    {
        _brush = null;
        QueueRedraw();
    }

    /// <summary>The set of graphics the room is drawn with.</summary>
    private string Graphics => _editor.Layout.Graphics;

    /// <summary>Fits the whole room in the canvas.</summary>
    private void Fit()
    {
        var room = new Vector2(_editor.Layout.Columns, _editor.Layout.Rows) * Tile.Size;
        float fits = Math.Min((Size.X - 32) / room.X, (Size.Y - 32) / room.Y);
        // Whole pixels for each of the room's where they fit, so that none is wider than another.
        _zoom = Math.Clamp(fits >= 1 ? MathF.Floor(fits) : fits, Farthest, Nearest);
        _corner = ((Size - room * _zoom) / 2).Round();
        _fitted = _editor.Room;
    }

    /// <summary>A place in the canvas as one in the room, in its pixels.</summary>
    private Vector2 InRoom(Vector2 at) => (at - _corner) / _zoom;

    /// <summary>The tile at a place in the canvas, the nearest of the room's where it is outside it.</summary>
    private Vector2I TileAt(Vector2 at)
    {
        Vector2I tile = (Vector2I)(InRoom(at) / Tile.Size).Floor();
        return new Vector2I(Math.Clamp(tile.X, 0, _editor.Layout.Columns - 1), Math.Clamp(tile.Y, 0, _editor.Layout.Rows - 1));
    }

    /// <summary>The area between the tile pressed and the one the mouse is on now.</summary>
    private Rect2I Marked => new Rect2I(_from!.Value, Vector2I.One).Merge(new Rect2I(_under ?? _from.Value, Vector2I.One));

    /// <inheritdoc/>
    public override void _GuiInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown, Pressed: true } wheel:
                Vector2 kept = InRoom(wheel.Position);
                _zoom = Math.Clamp(_zoom * (wheel.ButtonIndex == MouseButton.WheelUp ? 1.25f : 0.8f), Farthest, Nearest);
                if (_zoom is > 0.9f and < 1.1f)
                    _zoom = 1;
                _corner = wheel.Position - kept * _zoom;
                QueueRedraw();
                break;
            case InputEventMouseMotion motion when motion.ButtonMask.HasFlag(MouseButtonMask.Middle):
                _corner += motion.Relative;
                QueueRedraw();
                break;
            case InputEventMouseMotion motion:
                Move(motion);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true, CtrlPressed: true } button when WayAt(InRoom(button.Position)) is { } way:
                _editor.Open(way.Room, way.Name);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } button when button.Pressed:
                Press(button.Position);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left }:
                Release();
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true } button:
                // The other button takes what it presses for the brush, whatever the tool.
                Pick(TileAt(button.Position));
                break;
        }
    }

    /// <summary>What a press does: puts in the room what is to be placed, or begins what the tool does.</summary>
    private void Press(Vector2 at)
    {
        Vector2I tile = TileAt(at);
        _under = tile;
        if (_editor.Placing is { } placing)
        {
            Put(placing, InRoom(at));
            return;
        }

        switch (_editor.Tool)
        {
            case Tool.Select:
                _editor.Thing = ThingAt(InRoom(at));
                // The tile pressed is chosen at once: were nothing chosen until the button is let go, the panel would show the room between.
                _editor.Region = _editor.Thing.Length > 0 ? null : new Rect2I(tile, Vector2I.One);
                if (_editor.Thing.Length > 0)
                    _held = (_editor.Thing, InRoom(at) - (RoomEdits.PlaceOf(_editor.RoomFile.ThingOf(_editor.Thing)!) ?? Vector2I.Zero), false);
                else
                    _from = tile;
                _editor.Show();
                break;
            case Tool.Pencil:
                _from = tile;
                Paint(tile, joins: false);
                break;
            case Tool.Eraser:
                _from = tile;
                _editor.EditLayout(layout => layout.With([(tile, Tile.Empty)]));
                break;
            case Tool.Rectangle:
                _from = tile;
                QueueRedraw();
                break;
            case Tool.Fill:
                _editor.EditLayout(layout => layout.With(Alike(layout, tile).Select(each => (each, _editor.Brush.Tiles.GetValueOrDefault(
                    new Vector2I(Wrapped(each.X - tile.X, _editor.Brush.Columns), Wrapped(each.Y - tile.Y, _editor.Brush.Rows)), layout[each.X, each.Y])))));
                break;
            case Tool.PickTile:
                Pick(tile);
                break;
        }
    }

    /// <summary>What moving the mouse does: goes on with what was begun.</summary>
    private void Move(InputEventMouseMotion motion)
    {
        Vector2I tile = TileAt(motion.Position);
        bool isNew = _under != tile;
        Vector2I last = _under ?? tile;
        (_under, _mouse) = (tile, motion.Position);
        if (_held is { } held)
        {
            Drag(held.Thing, InRoom(motion.Position), held.By, held.Moved);
            return;
        }

        // What is to be placed goes with the mouse by less than a tile.
        if (_editor.Placing is not null)
            QueueRedraw();
        if (!isNew)
            return;
        if (_from is not null && _editor.Tool is Tool.Pencil or Tool.Eraser && motion.ButtonMask.HasFlag(MouseButtonMask.Left))
        {
            // A quick stroke passes over tiles between one move and the next, which are painted too.
            Vector2I[] way = [.. Between(last, tile).Skip(1)];
            if (_editor.Tool == Tool.Eraser)
                _editor.EditLayout(layout => layout.With(way.Select(at => (at, Tile.Empty))), joins: true);
            else
                _editor.EditLayout(layout => way.Where(OnGrid).Aggregate(layout, (all, at) => all.With(_editor.Brush.At(at))), joins: true);
        }

        QueueRedraw();
        Moved?.Invoke();
    }

    /// <summary>What letting go does: ends what was begun.</summary>
    private void Release()
    {
        if (_from is not null && _under is not null)
        {
            Rect2I marked = Marked;
            if (_editor.Tool == Tool.Rectangle)
                _editor.EditLayout(layout => layout.With(_editor.Brush.Filling(marked)));
            else if (_editor.Tool == Tool.Select)
                _editor.Region = marked;
        }

        (_from, _held) = (null, null);
        _editor.Show();
    }

    /// <summary>Paints the brush with its corner on a tile.</summary>
    private void Paint(Vector2I at, bool joins) => _editor.EditLayout(layout => layout.With(_editor.Brush.At(at)), joins);

    /// <summary>Whether a brush of several tiles is painted at a place in the stroke begun: at each of its own widths from where it began, so that it repeats whole.</summary>
    private bool OnGrid(Vector2I at) => _from is { } from && Wrapped(at.X - from.X, _editor.Brush.Columns) == 0 && Wrapped(at.Y - from.Y, _editor.Brush.Rows) == 0;

    /// <summary>What is left of a number once every whole <paramref name="by"/> is taken from it, never below 0.</summary>
    private static int Wrapped(int number, int by) => (number % by + by) % by;

    /// <summary>The tiles from one to another, both among them.</summary>
    private static IEnumerable<Vector2I> Between(Vector2I from, Vector2I to)
    {
        Vector2I by = to - from;
        int steps = Math.Max(Math.Abs(by.X), Math.Abs(by.Y));
        for (int step = 0; step <= steps; step++)
            yield return steps == 0 ? from : from + (Vector2I)((Vector2)by * step / steps).Round();
    }

    /// <summary>Every tile the same as one that touches it, straight or by others the same.</summary>
    private static List<Vector2I> Alike(RoomLayout layout, Vector2I from)
    {
        Tile wanted = layout[from.X, from.Y];
        var found = new List<Vector2I>();
        var seen = new HashSet<Vector2I> { from };
        var next = new Stack<Vector2I>([from]);
        while (next.TryPop(out Vector2I at))
        {
            found.Add(at);
            foreach (Side side in Enum.GetValues<Side>())
            {
                Vector2I beside = at + Doors.Beyond(side);
                if (layout.Has(beside.X, beside.Y) && layout[beside.X, beside.Y] == wanted && seen.Add(beside))
                    next.Push(beside);
            }
        }

        return found;
    }

    /// <summary>Takes a tile for the brush.</summary>
    private void Pick(Vector2I at)
    {
        _editor.Brush = Stamp.Of(_editor.Layout[at.X, at.Y]);
        (_editor.Tool, _editor.Region, _editor.Thing) = (Tool.Pencil, null, "");
        _editor.Show();
    }

    /// <summary>Puts a new thing in the room at a place, and chooses it.</summary>
    private void Put(Placing placing, Vector2 at)
    {
        string room = _editor.Room;
        JsonObject file = _editor.RoomFile;
        string named = "";
        if (placing.IsDoor)
        {
            if (Doors.Nearest(room, file, at) is not { } place || Doors.In(room, file).Any(door => door.At == place))
                return;
            _editor.Project.Edit(state =>
            {
                state = Doors.Make(_editor.Project, state, place, placing.Cap, out Door made);
                named = made.Name;
                return state;
            });
        }
        else
        {
            named = file.FreeName(Engine.World.PlacedKind.PascalCase(System.IO.Path.GetFileNameWithoutExtension(placing.What)));
            JsonObject thing = _editor.Project.Usual.New(placing.What, room, Graphics);
            if (_editor.Things.HasPlace(placing.What))
            {
                Vector2I snapped = Snapped(at);
                thing = thing.Add("at", JsonEdit.List(snapped.X, snapped.Y));
            }

            _editor.EditRoom(json => json.Within("things", things => things.With(named, thing)));
        }

        (_editor.Placing, _editor.Tool, _editor.Thing, _editor.Region) = (null, Tool.Select, named, null);
        _editor.Show();
    }

    /// <summary>A place in the room at the nearest half of a tile; at the pixel itself with Alt held.</summary>
    private static Vector2I Snapped(Vector2 at) => Input.IsKeyPressed(Key.Alt) ? (Vector2I)at.Round() : (Vector2I)(at / 8).Round() * 8;

    /// <summary>Moves a thing with the mouse: a door to the nearest place for one, any other where it is let go.</summary>
    private void Drag(string thing, Vector2 at, Vector2 by, bool moved)
    {
        JsonObject file = _editor.RoomFile;
        if (file.ThingOf(thing) is not { } held || RoomEdits.PlaceOf(held) is not { } place)
            return;
        if (held.Text("kind") == Doors.Kind)
        {
            Door door = Doors.Of(_editor.Room, thing, held);
            if (Doors.Nearest(_editor.Room, file, at) is not { } to || to == door.At || Doors.In(_editor.Room, file).Any(other => other.At == to))
                return;
            _editor.Project.Edit(state => Doors.Move(_editor.Project, state, door, to), moved);
        }
        else
        {
            Vector2I to = Snapped(at - by);
            if (to == place)
                return;
            _editor.EditRoom(json => json.EditThing(thing, each => each.With("at", JsonEdit.List(to.X, to.Y))), moved);
        }

        _held = (thing, by, true);
    }

    /// <summary>The area a thing is taken hold of by, in the room's pixels: its picture's, or its own.</summary>
    private Rect2 AreaOf(JsonObject thing)
    {
        Vector2I at = RoomEdits.PlaceOf(thing) ?? Vector2I.Zero;
        if (Doors.IsDoor(thing))
            return Doors.AreaOf(Doors.Of(_editor.Room, "", thing).At);
        if (_editor.Things.PictureOf(thing, Graphics) is { } seen)
            return new Rect2(at + seen.At, seen.Picture.GetSize());
        return thing.Text("kind") switch
        {
            "camera_zone" => new Rect2(at, RoomEdits.Screen, RoomEdits.Screen),
            "trigger" => new Rect2(at, thing.Numbers("size") is { } size ? new Vector2(size[0], size[1]) : new Vector2(Tile.Size, Tile.Size)),
            _ => new Rect2(at - new Vector2I(8, 8), 16, 16),
        };
    }

    /// <summary>Whether a thing is one of the areas the camera goes by, shown with them.</summary>
    private static bool IsZone(JsonObject thing) => thing.Text("kind") is "camera_zone" or "trigger" || thing.Text("kind").StartsWith("screen_", StringComparison.Ordinal);

    /// <summary>The things shown, in the order they are drawn: those with a place, of the layers on.</summary>
    private IEnumerable<(string Name, JsonObject Thing)> Shown()
    {
        foreach ((string name, JsonValue value) in _editor.RoomFile.ThingsOf().Members)
        {
            var thing = (JsonObject)value;
            bool isDoor = Doors.IsDoor(thing) || thing.Text("definition").StartsWith("objects/doorway_", StringComparison.Ordinal);
            Layer layer = isDoor ? Layer.Doors : IsZone(thing) ? Layer.CameraZones : Layer.Things;
            if (RoomEdits.PlaceOf(thing) is not null && _editor.Layers.Contains(layer))
                yield return (name, thing);
        }
    }

    /// <summary>The thing at a place in the room: the smallest there, so that one lying within another can be taken; empty for none.</summary>
    private string ThingAt(Vector2 at) => Shown().Where(each => !each.Thing.Text("definition").StartsWith("objects/doorway_", StringComparison.Ordinal) && AreaOf(each.Thing).HasPoint(at))
        .OrderBy(each => AreaOf(each.Thing).Area).Select(each => each.Name).FirstOrDefault() ?? "";

    /// <summary>The door that the one at a place in the room leads to; null where there is none, or it leads nowhere.</summary>
    private Door? WayAt(Vector2 at) => ThingAt(at) is { Length: > 0 } name && _editor.RoomFile.ThingOf(name) is { } thing && Doors.IsDoor(thing)
        ? Doors.From(_editor.Project, Doors.Of(_editor.Room, name, thing)) : null;

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_fitted != _editor.Room)
            Fit();
        RoomLayout layout = _editor.Layout;
        var whole = new Rect2(0, 0, layout.Columns * Tile.Size, layout.Rows * Tile.Size);
        DrawRect(new Rect2(Vector2.Zero, Size), Look.Stage);
        DrawSetTransform(_corner, 0, new Vector2(_zoom, _zoom));
        DrawRect(whole, layout.Behind);
        if (_editor.Layers.Contains(Layer.Backdrop))
            DrawBackdrop(whole, rock: false);
        (string Name, JsonObject Thing)[] shown = [.. Shown()];
        foreach ((string name, JsonObject thing) in shown.Where(each => RoomPicture.IsBehindTiles(_editor.Things, _editor.RoomFile, each.Name)))
            DrawThing(name, thing);
        if (_editor.Layers.Contains(Layer.Tiles))
        {
            DrawBackdrop(whole, rock: true);
            DrawTiles(RoomPicture.AtRest(_editor.Things, _editor.RoomFile, layout));
        }

        // What stands behind the tiles is chosen all the same, and its line is seen over them.
        if (shown.FirstOrDefault(each => each.Name == _editor.Thing && RoomPicture.IsBehindTiles(_editor.Things, _editor.RoomFile, each.Name)) is { Thing: not null } chosen)
            DrawRect(AreaOf(chosen.Thing).Grow(Thick(1)), Colors.White, filled: false, Thick(2));
        if (_editor.Layers.Contains(Layer.Liquid))
            DrawLiquid(whole);
        foreach ((string name, JsonObject thing) in shown.Where(each => !RoomPicture.IsBehindTiles(_editor.Things, _editor.RoomFile, each.Name)))
            DrawThing(name, thing);
        DrawGrid(layout, whole);
        if (_editor.Layers.Contains(Layer.Collision))
            DrawCollision(layout);
        DrawInHand();
        DrawSetTransform(Vector2.Zero);
    }

    /// <summary>A line's width in the room's pixels that is as wide as given in the window's.</summary>
    private float Thick(float pixels) => pixels / _zoom;

    /// <summary>
    /// Draws the pictures behind the room as each lies while the view is at its top left, one that repeats over all of it, faded; or the
    /// room's rock that a turning floor is, whole, with the tiles. One whose picture is not there is shown as wrong over all the room, and
    /// told of among the room's problems.
    /// </summary>
    private void DrawBackdrop(Rect2 whole, bool rock)
    {
        foreach ((Texture2D? picture, _, Behind lies) in RoomPicture.BackdropsOf(_editor.Project, _editor.Things, _editor.RoomFile, _editor.Version, Graphics).Where(each => each.Lies.IsRock == rock))
        {
            var seen = new Color(1, 1, 1, rock ? 1 : 0.55f);
            if (picture is null)
                DrawRect(whole, new Color(Look.Wrong, 0.25f));
            else if (lies.Repeats)
                DrawTextureRect(picture, whole, tile: true, seen);
            else
                DrawTexture(picture, lies.At, seen);
        }
    }

    /// <summary>Draws the tiles, each screen's picture made again only where its tiles are otherwise.</summary>
    private void DrawTiles(RoomLayout layout)
    {
        if (_drawn != layout.Graphics)
        {
            _screens.Clear();
            _drawn = layout.Graphics;
        }

        const int size = RoomEdits.ScreenTiles;
        for (int y = 0; y < layout.Rows; y += size)
        {
            for (int x = 0; x < layout.Columns; x += size)
            {
                Tile[] tiles = new Tile[size * size];
                for (int at = 0; at < tiles.Length; at++)
                    tiles[at] = layout.Has(x + at % size, y + at / size) ? layout[x + at % size, y + at / size] : Tile.Empty;
                var screen = new Vector2I(x, y) / size;
                if (!_screens.TryGetValue(screen, out var drawn) || !IsStill(drawn.Of, tiles))
                {
                    Image image = Image.CreateEmpty(RoomEdits.Screen, RoomEdits.Screen, false, Image.Format.Rgba8);
                    for (int at = 0; at < tiles.Length; at++)
                    {
                        if (_editor.Pictures.Of(tiles[at], layout.Graphics) is { } picture)
                            image.BlitRect(picture, new Rect2I(0, 0, Tile.Size, Tile.Size), new Vector2I(at % size, at / size) * Tile.Size);
                    }

                    _screens[screen] = drawn = (ImageTexture.CreateFromImage(image), tiles);
                }

                DrawTexture(drawn.Picture, new Vector2(x, y) * Tile.Size);
            }
        }
    }

    /// <summary>Whether a screen drawn of some tiles is so still: they are the same, and none is one of the mod's own, which may be drawn otherwise now.</summary>
    private bool IsStill(Tile[] before, Tile[] now) => before.AsSpan().SequenceEqual(now)
        && (_editor.Project.State.Tiles.Count == 0 || !now.Any(tile => _editor.Project.State.Tiles.Values.Any(own => own.Pictures.Contains(tile.Picture))));

    /// <summary>Draws each liquid of the room from its surface down.</summary>
    private void DrawLiquid(Rect2 whole)
    {
        foreach (JsonObject thing in _editor.RoomFile.ThingsOf().Members.Select(each => each.Value).OfType<JsonObject>().Where(thing => thing.Text("kind") is "liquid" or "room_liquid"))
        {
            if (thing["low_surface"] is not JsonNumber surface || thing["lies_below_room"] is JsonBoolean { Value: true })
                continue;
            Color colour = thing.Text("type_file") switch { var acid when acid.Contains("acid", StringComparison.Ordinal) => new Color("7fd13b"), var lava when lava.Contains("lava", StringComparison.Ordinal) => new Color("e8602c"), _ => new Color("2f8fb5") };
            float top = (float)surface.Value;
            if (top < whole.Size.Y)
                DrawRect(new Rect2(0, top, whole.Size.X, whole.Size.Y - top), new Color(colour, 0.32f));
        }
    }

    /// <summary>Draws a thing, and a line about it where it is chosen or leads nowhere.</summary>
    private void DrawThing(string name, JsonObject thing)
    {
        Rect2 area = AreaOf(thing);
        Color? line = name == _editor.Thing ? Colors.White : null;
        if (Doors.IsDoor(thing))
        {
            Door door = Doors.Of(_editor.Room, name, thing);
            if (RoomPicture.CapOf(_editor.Things, door, Graphics) is { } picture)
                DrawTexture(picture.Picture, picture.At);
            DrawRect(area, new Color(ColourOf(door.Cap), 0.35f));
            line ??= door.Leads ? null : new Color("ff5d84");
        }
        else if (_editor.Things.PictureOf(thing, Graphics) is { } seen)
            DrawTexture(seen.Picture, area.Position);
        else
        {
            Color colour = IsZone(thing) ? thing.Text("kind") == "trigger" ? new Color("58acff") : new Color("7fd1b0") : Look.Quiet;
            DrawRect(area, new Color(colour, 0.12f));
            line ??= colour;
        }

        if (line is { } about)
            DrawRect(area.Grow(Thick(1)), about, filled: false, Thick(name == _editor.Thing ? 2 : 1));
    }

    /// <summary>The colour a cap is shown by.</summary>
    public static Color ColourOf(Game.Rooms.DoorCap.Colours? cap) => cap switch
    {
        Game.Rooms.DoorCap.Colours.Blue => new Color("58acff"),
        Game.Rooms.DoorCap.Colours.Red => new Color("f07f9b"),
        Game.Rooms.DoorCap.Colours.Green => new Color("7fd1b0"),
        Game.Rooms.DoorCap.Colours.Yellow => new Color("ffd75e"),
        Game.Rooms.DoorCap.Colours.Grey => new Color("a9b2bb"),
        Game.Rooms.DoorCap.Colours.Eye => new Color("b79cff"),
        _ => new Color("3d4a57"),
    };

    /// <summary>Draws the lines between tiles, where they are wide enough apart to be told, and between screens.</summary>
    private void DrawGrid(RoomLayout layout, Rect2 whole)
    {
        for (int x = 0; x <= layout.Columns; x++)
            Line(x % RoomEdits.ScreenTiles == 0, new Vector2(x * Tile.Size, 0), new Vector2(x * Tile.Size, whole.Size.Y));
        for (int y = 0; y <= layout.Rows; y++)
            Line(y % RoomEdits.ScreenTiles == 0, new Vector2(0, y * Tile.Size), new Vector2(whole.Size.X, y * Tile.Size));

        void Line(bool isScreens, Vector2 from, Vector2 to)
        {
            if (isScreens || _zoom >= 1)
                DrawLine(from, to, new Color(1, 1, 1, isScreens ? 0.3f : 0.07f), Thick(1));
        }
    }

    /// <summary>Draws where the ground is: a line along each side of what is solid with what is not beyond, each slope's surface, and about each block one of its colour.</summary>
    private void DrawCollision(RoomLayout layout)
    {
        const int size = Tile.Size;
        for (int y = 0; y < layout.Rows; y++)
        {
            for (int x = 0; x < layout.Columns; x++)
            {
                Tile tile = layout[x, y];
                var corner = new Vector2(x, y) * size;
                if (tile.Data.Kind == TileKind.Block)
                {
                    var about = new Vector2(tile.Data.Width ?? 1, tile.Data.Height ?? 1) * size;
                    DrawRect(new Rect2(corner, about).Grow(-1), BlockColour(tile.Data.Block ?? ""), filled: false, Thick(2));
                }
                else if (tile.Data.Kind == TileKind.Solid)
                {
                    foreach (Side side in Enum.GetValues<Side>())
                    {
                        Vector2I beside = new Vector2I(x, y) + Doors.Beyond(side);
                        if (layout.Has(beside.X, beside.Y) && layout[beside.X, beside.Y].IsSolid)
                            continue;
                        (Vector2 from, Vector2 to) = side switch
                        {
                            Side.Left => (Vector2.Zero, new Vector2(0, size)),
                            Side.Right => (new Vector2(size, 0), new Vector2(size, size)),
                            Side.Up => (Vector2.Zero, new Vector2(size, 0)),
                            _ => (new Vector2(0, size), new Vector2(size, size)),
                        };
                        DrawLine(corner + from, corner + to, Colors.White, Thick(1.5f));
                    }
                }
                else if (tile.Data is { Kind: TileKind.Slope, Solid: { } solid })
                {
                    bool fromTop = tile.Data.From == SlopeAnchor.Top;
                    var surface = new Vector2[size * 2];
                    for (int column = 0; column < size; column++)
                    {
                        float at = Math.Clamp(fromTop ? solid[column] : size - solid[column], 0, size);
                        (surface[column * 2], surface[column * 2 + 1]) = (corner + new Vector2(column, at), corner + new Vector2(column + 1, at));
                    }

                    DrawPolyline(surface, Colors.White, Thick(1.5f));
                }
            }
        }
    }

    /// <summary>The colour a block is told by.</summary>
    private static Color BlockColour(string block)
    {
        (string Word, string Colour)[] colours = [("bomb", "58acff"), ("super", "7fd1b0"), ("shot", "e8873c"), ("crumble", "cdb87c"), ("speed", "a6f05a"), ("grapple", "b79cff"), ("spike", "f07f9b")];
        // A power bomb block is a shot block by its file's name, and told by what breaks it.
        return new Color(colours.FirstOrDefault(each => block.Contains(each.Word, StringComparison.Ordinal)).Colour ?? "a9b2bb");
    }

    /// <summary>Draws what the tool is about to do.</summary>
    private void DrawInHand()
    {
        if (_editor.Region is { } region && _from is null)
            Outline(region, Colors.White);
        if (_from is not null && _editor.Tool is Tool.Select or Tool.Rectangle && _from is not null)
            Outline(Marked, _editor.Tool == Tool.Select ? Colors.White : Look.Accent);
        if (_under is not { } under || _held is not null || _from is not null)
            return;
        if (_editor.Placing is { } placing)
        {
            if (placing.IsDoor)
            {
                if (Doors.Nearest(_editor.Room, _editor.RoomFile, InRoom(_mouse)) is { } place)
                    Outline(Doors.GapOf(place), Doors.In(_editor.Room, _editor.RoomFile).Any(door => door.At == place) ? Look.Wrong : Look.Accent);
                return;
            }

            Vector2I at = Snapped(InRoom(_mouse));
            JsonObject thing = _editor.Project.Usual.New(placing.What, _editor.Room, Graphics).With("at", JsonEdit.List(at.X, at.Y));
            Rect2 area = AreaOf(thing);
            if (_editor.Things.PictureOf(thing, Graphics) is { } seen)
                DrawTexture(seen.Picture, area.Position, new Color(1, 1, 1, 0.7f));
            DrawRect(area, Look.Accent, filled: false, Thick(1.5f));
            return;
        }

        if (_editor.Tool == Tool.Pencil)
        {
            if (_brush is not { } brush || brush.Of != _editor.Brush || brush.Graphics != Graphics)
                _brush = brush = (_editor.Brush, Graphics, ImageTexture.CreateFromImage(_editor.Pictures.Of(_editor.Brush, Graphics)));
            DrawTexture(brush.Picture, under * Tile.Size, new Color(1, 1, 1, 0.75f));
            Outline(new Rect2I(under, _editor.Brush.Columns, _editor.Brush.Rows), Look.Accent);
        }
        else if (_editor.Tool != Tool.Select)
            Outline(new Rect2I(under, Vector2I.One), Look.Accent);

        void Outline(Rect2I tiles, Color colour) => DrawRect(new Rect2(tiles.Position * Tile.Size, tiles.Size * Tile.Size), colour, filled: false, Thick(2));
    }
}
