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

    /// <summary>
    /// The room's tiles, a picture for each of its screens and for what of them is drawn (<see cref="Drawn"/>), with the tiles each was
    /// drawn of and the pictures its moving tiles showed then.
    /// </summary>
    private readonly Dictionary<(Vector2I Screen, Drawn Part), (ImageTexture Picture, Tile[] Of, int Frames)> _screens = [];

    /// <summary>How many updates the room has been shown moving for (<see cref="Editor.Animates"/>), and the time that has gone by, in seconds.</summary>
    private (int Updates, double Seconds) _moving;

    /// <summary>What the room shows, and what it was worked out of: the mod as it was, the room, its state and the files laid then.</summary>
    private (object Mod, string Room, string State, int Layings, RoomSight Sight)? _sight;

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

    /// <summary>What was copied of the picture behind the room, and its texture.</summary>
    private (Image Of, ImageTexture Picture)? _clip;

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
        editor.Followed += CentreOnChosen;
    }

    /// <summary>The tile under the mouse, in words; empty while it is elsewhere.</summary>
    public string Where => _under is { } at ? $"{at.X}, {at.Y}" : "";

    /// <summary>Told as the mouse comes onto another tile.</summary>
    public event Action? Moved;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (!_editor.Animates)
        {
            if (_moving.Updates != 0)
            {
                _moving = (0, 0);
                QueueRedraw();
            }

            return;
        }

        // The game's sixty updates a second.
        double seconds = _moving.Seconds + delta;
        var updates = (int)(seconds * 60);
        if (updates != _moving.Updates)
            QueueRedraw();
        _moving = (updates, seconds);
    }

    /// <summary>What of a screen of the room's tiles a picture of it is of.</summary>
    private enum Drawn
    {
        /// <summary>The tiles whole.</summary>
        Whole,

        /// <summary>The parts of them in front of the things standing in the room.</summary>
        Front,

        /// <summary>Those another state of the room has where this one has none, seen faintly.</summary>
        Elsewhere,
    }

    /// <summary>What the room shows in the state shown, worked out again only when the mod, the room or the state is otherwise.</summary>
    private RoomSight Sight
    {
        get
        {
            ModProject project = _editor.Project;
            if (_sight is { } known && ReferenceEquals(known.Mod, project.State) && known.Room == _editor.Room && known.State == _editor.State && known.Layings == project.Content.Layings)
                return known.Sight;
            RoomSight sight = RoomSight.Of(project, _editor.Things, _editor.Room, _editor.State);
            _sight = (project.State, _editor.Room, _editor.State, project.Content.Layings, sight);
            return sight;
        }
    }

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
                _editor.Follow(way.Room, way.Name);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } button when button.Pressed:
                Press(button.Position);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left }:
                Release();
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true } button when _editor.Editing == Editing.Tiles:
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

        // On the third layer a press chooses one of the effects, whatever the tool.
        if (_editor.Editing == Editing.Effects)
        {
            (_editor.Thing, _editor.Rule, _editor.Region) = (ThingAt(InRoom(at), effects: true), "", null);
            _editor.Show();
            return;
        }

        if (_editor.Editing == Editing.Backdrop)
        {
            PressOnBackdrop(tile);
            return;
        }

        switch (_editor.Tool)
        {
            case Tool.Select:
                (_editor.Thing, _editor.Rule) = (ThingAt(InRoom(at)), "");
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

    /// <summary>What a press does on the second layer: paints, clears or marks out the picture behind the room, a tile at a time.</summary>
    private void PressOnBackdrop(Vector2I tile)
    {
        switch (_editor.Tool)
        {
            case Tool.Select:
                (_editor.Thing, _editor.Rule, _editor.Region, _from) = ("", "", new Rect2I(tile, Vector2I.One), tile);
                _editor.Show();
                break;
            case Tool.Pencil:
                _from = tile;
                _editor.PaintBackdrop(BrushAt(tile), joins: false);
                break;
            case Tool.Eraser:
                _from = tile;
                _editor.PaintBackdrop([(tile * Tile.Size, null)], joins: false);
                break;
            case Tool.Rectangle:
                _from = tile;
                QueueRedraw();
                break;
        }
    }

    /// <summary>What the brush paints on the second layer with its corner on a tile: what was copied of it where anything was, or else the brush's tiles' pictures.</summary>
    private IEnumerable<(Vector2I At, Image? Picture)> BrushAt(Vector2I tile)
    {
        if (_editor.Clip is { } clip)
            return [(tile * Tile.Size, clip)];
        return _editor.Brush.Tiles.Select(each => (At: (tile + each.Key) * Tile.Size, Picture: _editor.Pictures.Of(each.Value, Graphics))).Where(each => each.Picture is not null);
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
            if (_editor.Editing == Editing.Backdrop)
                _editor.PaintBackdrop(_editor.Tool == Tool.Eraser ? way.Select(at => (at * Tile.Size, (Image?)null)) : way.Where(OnGrid).SelectMany(BrushAt), joins: true);
            else if (_editor.Tool == Tool.Eraser)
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
            if (_editor.Tool == Tool.Rectangle && _editor.Editing == Editing.Backdrop)
            {
                Vector2I step = _editor.Clip is { } clip ? (clip.GetSize() / Tile.Size).Max(Vector2I.One) : new Vector2I(_editor.Brush.Columns, _editor.Brush.Rows);
                _editor.PaintBackdrop(Stamp.Places(marked).Where(at => (at - marked.Position).X % step.X == 0 && (at - marked.Position).Y % step.Y == 0).SelectMany(BrushAt), joins: false);
            }
            else if (_editor.Tool == Tool.Rectangle)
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
        // What covers a part of the room covers it from its place, as the game has it; a point is marked about itself.
        return _editor.Things.RegionOf(thing) is { } region ? new Rect2(region.Position, region.Size) : new Rect2(at - new Vector2I(8, 8), 16, 16);
    }

    /// <summary>Whether a thing is a trigger that opens or closes a screen the camera goes by, where it is touched.</summary>
    private bool IsScrollTrigger(JsonObject thing) => thing.Text("kind") == "trigger" && thing["at"] is not null
        && _editor.RoomFile.ThingOf(thing.Text("target"))?.Text("kind") == "camera_zone";

    /// <summary>The colour a scroll trigger is shown in, by what it does to its screen: red shuts it, blue opens it, green opens it to its top.</summary>
    private static Color ScrollColour(string does) => does switch
    {
        "close" => new Color("f07f9b"),
        "open_to_top" => new Color("7fd1b0"),
        _ => new Color("58acff"),
    };

    /// <summary>Whether a thing is one of the areas the camera goes by, shown with them.</summary>
    private static bool IsZone(JsonObject thing) => thing.Text("kind") is "camera_zone" or "trigger" || thing.Text("kind").StartsWith("screen_", StringComparison.Ordinal);

    /// <summary>The things shown, in the order they are drawn: those with a place, of the layers on.</summary>
    private IEnumerable<(string Name, JsonObject Thing)> Shown()
    {
        foreach ((string name, JsonValue value) in _editor.RoomFile.ThingsOf().Members)
        {
            var thing = (JsonObject)value;
            bool isDoor = Doors.IsDoor(thing) || thing.Text("definition").StartsWith("objects/doorway_", StringComparison.Ordinal);
            Layer layer = isDoor ? Layer.Doors : IsScrollTrigger(thing) ? Layer.ScrollTriggers : IsZone(thing) ? Layer.CameraZones : Layer.Things;
            if (RoomEdits.PlaceOf(thing) is not null && _editor.Layers.Contains(layer))
                yield return (name, thing);
        }
    }

    /// <summary>The thing at a place in the room: the smallest there, so that one lying within another can be taken; empty for none.</summary>
    /// <param name="at">The place, in the room's pixels.</param>
    /// <param name="effects">Whether only the effects laid over the room are taken, as on its third layer.</param>
    private string ThingAt(Vector2 at, bool effects = false) => Shown().Where(each => !each.Thing.Text("definition").StartsWith("objects/doorway_", StringComparison.Ordinal)
        && (!effects || RoomEdits.IsEffect(each.Thing)) && AreaOf(each.Thing).HasPoint(at)).OrderBy(each => AreaOf(each.Thing).Area).Select(each => each.Name).FirstOrDefault() ?? "";

    /// <summary>
    /// Where the way out at a place in the room leads: the room, and the way out of it there, of a door or of anything else that leads
    /// out of the room, as an elevator; null where there is none, or it leads nowhere.
    /// </summary>
    private (string Room, string Name)? WayAt(Vector2 at)
    {
        if (ThingAt(at) is not { Length: > 0 } name || _editor.RoomFile.ThingOf(name) is not { } thing)
            return null;
        if (Doors.IsDoor(thing))
            return Doors.From(_editor.Project, Doors.Of(_editor.Room, name, thing)) is { } door ? (door.Room, door.Name) : null;
        string room = thing.Text("leads_to_room"), exit = thing.Text("leads_to_exit");
        if (room.Length == 0 || !_editor.Project.Rooms.Contains(room))
            return null;
        return _editor.Project.Room(room).ThingsOf().Members.FirstOrDefault(each => each.Value is JsonObject other && other.Text("way_out") == exit) is { Key: { } there }
            ? (room, there) : (room, "");
    }

    /// <summary>
    /// Shows the room opened as a way out was followed into it as near as the view was, the screen of the way in chosen in the middle
    /// of the view; the whole room where none is chosen.
    /// </summary>
    private void CentreOnChosen()
    {
        _fitted = _editor.Room;
        if (_editor.RoomFile.ThingOf(_editor.Thing) is not { } there)
        {
            Fit();
            return;
        }

        Vector2 middle = AreaOf(there).GetCenter();
        Vector2 screen = ((middle / RoomEdits.Screen).Floor() + new Vector2(0.5f, 0.5f)) * RoomEdits.Screen;
        _corner = (Size / 2 - screen * _zoom).Round();
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_fitted != _editor.Room)
            Fit();
        RoomSight sight = Sight;
        RoomLayout layout = sight.Tiles;
        var whole = new Rect2(0, 0, layout.Columns * Tile.Size, layout.Rows * Tile.Size);
        DrawRect(new Rect2(Vector2.Zero, Size), Look.Stage);
        DrawSetTransform(_corner, 0, new Vector2(_zoom, _zoom));
        DrawRect(whole, layout.Behind);
        HashSet<string> shown = [.. Shown().Select(each => each.Name)];
        foreach (Seen seen in sight.Drawn)
        {
            switch (seen)
            {
                case SeenBackdrop backdrop when backdrop.Lies.IsRock ? _editor.Layers.Contains(Layer.Tiles) : _editor.Layers.Contains(Layer.Backdrop):
                    DrawBackdrop(whole, backdrop);
                    break;
                case SeenTiles tiles when _editor.Layers.Contains(Layer.Tiles):
                    if (!tiles.Front)
                    {
                        foreach ((Vector2I screen, RoomLayout other) in sight.ElsewhereTiles)
                            DrawScreen(other, screen, Drawn.Elsewhere);
                    }

                    DrawTiles(layout, tiles.Front ? Drawn.Front : Drawn.Whole, sight.ElsewhereTiles);
                    break;
                case SeenThing thing when shown.Contains(thing.Name):
                    DrawThing(thing);
                    break;
            }
        }

        // What is chosen is seen over all of the room, what stands behind its tiles too.
        if (_editor.Thing.Length > 0 && shown.Contains(_editor.Thing) && _editor.RoomFile.ThingOf(_editor.Thing) is { } chosen)
            DrawRect(AreaOf(chosen).Grow(Thick(1)), Colors.White, filled: false, Thick(2));
        if (_editor.Layers.Contains(Layer.Liquid))
            DrawLiquid(whole);
        DrawGrid(layout, whole);
        if (_editor.Layers.Contains(Layer.Collision))
            DrawCollision(layout);
        DrawInHand();
        DrawSetTransform(Vector2.Zero);
    }

    /// <summary>A line's width in the room's pixels that is as wide as given in the window's.</summary>
    private float Thick(float pixels) => pixels / _zoom;

    /// <summary>
    /// Draws a picture behind the room as it lies while the view is at the room's top left: one that repeats over all of it, faded,
    /// as is one that does not; whole, the room's rock that a turning floor is, and the part of a picture in front of the things
    /// standing in the room, which is seen as the tiles are. One whose picture is not there is shown as wrong over all the room, and
    /// told of among the room's problems.
    /// </summary>
    private void DrawBackdrop(Rect2 whole, SeenBackdrop backdrop)
    {
        // Faded, as it lies behind all else; whole while it is the layer painted.
        var seen = new Color(1, 1, 1, backdrop.Lies.IsRock || backdrop.Front || _editor.Editing == Editing.Backdrop ? 1 : 0.55f);
        if (backdrop.Picture is not { } picture)
            DrawRect(whole, new Color(Look.Wrong, 0.25f));
        else if (backdrop.Lies.Repeats)
            DrawTextureRect(picture, whole, tile: true, seen);
        else
            DrawTexture(picture, backdrop.Lies.At, seen);
    }

    /// <summary>
    /// Draws the tiles, or the parts of them in front of the room's things, each screen's picture made again only where its tiles
    /// are otherwise; but for the screens another state's tiles are seen faintly in, which these only wall off.
    /// </summary>
    private void DrawTiles(RoomLayout layout, Drawn part, IReadOnlyDictionary<Vector2I, RoomLayout> elsewhere)
    {
        for (int y = 0; y < layout.Rows; y += RoomEdits.ScreenTiles)
        {
            for (int x = 0; x < layout.Columns; x += RoomEdits.ScreenTiles)
            {
                var screen = new Vector2I(x, y) / RoomEdits.ScreenTiles;
                if (!elsewhere.ContainsKey(screen))
                    DrawScreen(layout, screen, part);
            }
        }
    }

    /// <summary>Draws a screen of a layout's tiles, its picture made again only where its tiles are otherwise.</summary>
    private void DrawScreen(RoomLayout layout, Vector2I screen, Drawn part)
    {
        if (_drawn != layout.Graphics)
        {
            _screens.Clear();
            _drawn = layout.Graphics;
        }

        const int size = RoomEdits.ScreenTiles;
        Vector2I corner = screen * size;
        Tile[] tiles = new Tile[size * size];
        for (int at = 0; at < tiles.Length; at++)
            tiles[at] = layout.Has(corner.X + at % size, corner.Y + at / size) ? layout[corner.X + at % size, corner.Y + at / size] : Tile.Empty;
        int frames = part == Drawn.Front ? 0 : tiles.Aggregate(17, (all, tile) => TilePictures.FrameOf(tile, _moving.Updates) is { } frame ? all * 31 + frame : all);
        if (!_screens.TryGetValue((screen, part), out var drawn) || drawn.Frames != frames || !IsStill(drawn.Of, tiles))
        {
            Image image = Image.CreateEmpty(RoomEdits.Screen, RoomEdits.Screen, false, Image.Format.Rgba8);
            for (int at = 0; at < tiles.Length; at++)
            {
                if ((part == Drawn.Front ? _editor.Pictures.FrontOf(tiles[at], layout.Graphics) : _editor.Pictures.Of(tiles[at], layout.Graphics, _moving.Updates)) is { } picture)
                    image.BlendRect(picture, new Rect2I(0, 0, Tile.Size, Tile.Size), new Vector2I(at % size, at / size) * Tile.Size);
            }

            _screens[(screen, part)] = drawn = (ImageTexture.CreateFromImage(image), tiles, frames);
        }

        // Another state's tiles are seen faintly, and the tiles are while the picture behind them is painted.
        DrawTexture(drawn.Picture, corner * Tile.Size, new Color(1, 1, 1, part == Drawn.Elsewhere || _editor.Editing == Editing.Backdrop ? 0.35f : 1));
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

    /// <summary>
    /// Draws a thing, and a line about it where it leads nowhere; one that is not there in the state shown, only a faint line about
    /// where it stands in another.
    /// </summary>
    private void DrawThing(SeenThing seen)
    {
        JsonObject thing = seen.Thing;
        Rect2 area = AreaOf(thing);
        if (!seen.Present)
        {
            DrawRect(area, new Color(Look.Quiet, 0.35f), filled: false, Thick(1));
            return;
        }

        Color? line = null;
        if (Doors.IsDoor(thing))
        {
            Door door = Doors.Of(_editor.Room, seen.Name, thing);
            if (seen.Capped && RoomPicture.CapOf(_editor.Things, door, Graphics) is { } picture)
                DrawTexture(picture.Picture, picture.At);
            DrawRect(area, new Color(ColourOf(seen.Capped ? door.Cap : null), 0.35f));
            line = door.Leads ? null : new Color("ff5d84");
        }
        else if (_editor.Things.PictureOf(thing, Graphics, _moving.Updates) is { } picture)
            DrawTexture(picture.Picture, RoomEdits.PlaceOf(thing)!.Value + picture.At);
        else if (IsScrollTrigger(thing))
        {
            Color colour = ScrollColour(thing.Text("what"));
            DrawRect(area, new Color(colour, 0.2f));
            line = colour;
            // The screen it opens or closes, and the way to it.
            if (_editor.RoomFile.ThingOf(thing.Text("target")) is { } zone && RoomEdits.PlaceOf(zone) is { } corner)
            {
                var screen = new Rect2(corner, RoomEdits.Screen, RoomEdits.Screen);
                DrawRect(screen.Grow(-Thick(3)), new Color(colour, 0.6f), filled: false, Thick(2));
                DrawLine(area.GetCenter(), screen.GetCenter(), new Color(colour, 0.6f), Thick(1.5f));
            }
        }
        else
        {
            Color colour = IsZone(thing) ? thing.Text("kind") == "trigger" ? new Color("58acff") : new Color("7fd1b0") : Look.Quiet;
            DrawRect(area, new Color(colour, 0.12f));
            line = colour;
        }

        if (line is { } about)
            DrawRect(area.Grow(Thick(1)), about, filled: false, Thick(1));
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

        if (_editor.Editing == Editing.Effects)
            return;
        if (_editor.Tool == Tool.Pencil && _editor.Editing == Editing.Backdrop && _editor.Clip is { } copied)
        {
            if (_clip is not { } clip || clip.Of != copied)
                _clip = clip = (copied, ImageTexture.CreateFromImage(copied));
            DrawTexture(clip.Picture, under * Tile.Size, new Color(1, 1, 1, 0.75f));
            Outline(new Rect2I(under, copied.GetSize() / Tile.Size), Look.Accent);
        }
        else if (_editor.Tool == Tool.Pencil)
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
