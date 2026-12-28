using Engine.Json;
using Godot;

namespace MapEditor;

/// <summary>The screen of an area's map: its rooms where they lie, their doors, and where the chosen one's lead. A room of the mod's own is moved with the mouse.</summary>
internal sealed partial class WorldScreen : HBoxContainer
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The window, whose dialogs are opened.</summary>
    private readonly EditorWindow _window;

    /// <summary>The areas, and what is chosen.</summary>
    private readonly HFlowContainer _areas = new();

    /// <summary>What is chosen.</summary>
    private readonly VBoxContainer _chosen = new();

    /// <summary>The map.</summary>
    private readonly WorldCanvas _canvas;

    /// <summary>That rooms lie over each other.</summary>
    private readonly Label _overlap = Look.Label("", Look.Wrong);

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public WorldScreen() => (_editor, _window, _canvas) = (null!, null!, null!);

    /// <summary>The screen of an editor's window.</summary>
    public WorldScreen(Editor editor, EditorWindow window)
    {
        (_editor, _window) = (editor, window);
        _canvas = new WorldCanvas(editor);
        _canvas.Opened += window.ShowRoom;
        AddThemeConstantOverride("separation", 0);
        _chosen.AddThemeConstantOverride("separation", 12);
        var bar = new PanelContainer();
        bar.AddThemeStyleboxOverride("panel", Look.Box(Look.Window, null, 12, 8, 0));
        var middle = new VBoxContainer();
        middle.AddThemeConstantOverride("separation", 0);
        HBoxContainer key = new HBoxContainer().Holding(
            Key(WorldCanvas.Plain, "the_games"), Key(WorldCanvas.Changed, "changed"), Key(Look.Accent, "new"), Key(WorldCanvas.ItemColour, "item"), Key(Look.Link, "doors_lead_to"), Key(WorldCanvas.Loose, "leads_nowhere"), new Control().Wide(), _overlap);
        key.AddThemeConstantOverride("separation", 18);
        this.Tall().Holding(
            middle.Wide().Holding(bar.Holding(new HBoxContainer().Holding(_areas.Wide(), Look.Button(Words.Of("new_area"), () => _window.Open(new NewAreaDialog(_editor))), Look.Button(Words.Of("new_room"), () => _window.Open(new NewRoomDialog(_editor, _window))))), _canvas,
                new PanelContainer().Holding(key)),
            Look.SidePanel(300, Look.Scrolled(_chosen)));

        static Control Key(Color colour, string words) => new HBoxContainer().Holding(
            new ColorRect { Color = colour, CustomMinimumSize = new Vector2(12, 12), SizeFlagsVertical = SizeFlags.ShrinkCenter }, Look.Label(Words.Of(words), Look.Quiet, 13));
    }

    /// <summary>Draws the screen again of what is so now.</summary>
    public void Refresh()
    {
        ModProject project = _editor.Project;
        _areas.Clear();
        foreach (string each in project.Areas)
            _areas.AddChild(Look.Choice(Words.Named(each), each == _editor.Area, () => _editor.OpenArea(each)));
        _overlap.Text = project.Rooms.Where(project.IsNew).Any(room => _editor.Overlaps(room) is not null) ? Words.Of("some_overlap") : "";
        _canvas.QueueRedraw();

        _chosen.Clear();
        string chosen = _editor.Room;
        JsonObject file = _editor.RoomFile;
        if (file.Text("area") != _editor.Area)
        {
            // An area with no room yet: only the mod's own is without.
            string empty = _editor.Area;
            _chosen.Holding(Look.Label(Words.Named(empty), null, 16), Look.Label(Words.Of("no_rooms_yet"), Look.Quiet),
                Look.Button(Words.Of("delete_area"), () => project.Edit(state => NewArea.Deleted(project, state, empty))));
            return;
        }

        Vector2I at = RoomEdits.CellOf(file);
        _chosen.Holding(Look.Label(Words.Named(chosen), null, 16), Look.Named(Words.Of("map_cell"), Look.Label($"{at.X}, {at.Y}")));
        VBoxContainer doors = new VBoxContainer().Wide();
        foreach (Door door in Doors.In(project, chosen))
        {
            if (door.Leads)
            {
                Button line = Look.Choice(Words.Named(door.ToRoom), false, () => _editor.Open(door.ToRoom));
                line.Alignment = HorizontalAlignment.Left;
                doors.AddChild(line);
            }
            else
                doors.AddChild(new HBoxContainer().Holding(Look.Label(Words.Of("nowhere"), Look.Wrong).Wide(), Look.Main(Words.Of("link_door"), () => _window.Open(new LinkDoorDialog(_editor, _window, door)))));
        }

        _chosen.Holding(Look.Named(Words.Of("doors_lead_to"), doors),
            new HBoxContainer().Holding(Look.Button(Words.Of("open_room"), () => _window.ShowRoom()).Wide(),
                Look.Button(Words.Of("duplicate"), () => _window.Open(new NewRoomDialog(_editor, _window, chosen))).Wide()));
    }
}

/// <summary>The map itself.</summary>
internal sealed partial class WorldCanvas : Control
{
    /// <summary>The colours of a room of the game's, of one the mod changes, and of a door that leads nowhere.</summary>
    public static readonly Color Plain = new("46535f"), Changed = new("9a7434"), Loose = new("ff5d84");

    /// <summary>The colour of the dot of an item.</summary>
    public static readonly Color ItemColour = new("f4f7fa");

    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The room being moved, the cell of it taken hold of, and whether it has moved yet.</summary>
    private (string Room, Vector2I By, bool Moved)? _held;

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public WorldCanvas() => _editor = null!;

    /// <summary>The map of an editor's window.</summary>
    public WorldCanvas(Editor editor)
    {
        _editor = editor;
        ClipContents = true;
        CustomMinimumSize = new Vector2(320, 240);
        this.Wide().Tall();
    }

    /// <summary>Told as a room is pressed twice, to open it.</summary>
    public event Action? Opened;

    /// <summary>The rooms of the area shown, each with the cells of the map it lies on.</summary>
    private IEnumerable<(string Room, JsonObject File, Vector2I[] Cells)> Rooms()
    {
        foreach (string room in _editor.Project.Rooms)
        {
            JsonObject file = _editor.Project.Room(room);
            if (file.Text("area") == _editor.Area)
                yield return (room, file, [.. RoomEdits.CellsOf(file).Select(cell => RoomEdits.CellOf(file) + cell)]);
        }
    }

    /// <summary>The items of a room, by the files that define them, each with the cell of the map it lies in.</summary>
    private static IEnumerable<(string Item, Vector2I Cell)> ItemsOf(JsonObject room)
    {
        foreach (JsonObject thing in room.ThingsOf().Members.Select(each => each.Value).OfType<JsonObject>())
        {
            if (thing.Text("definition").StartsWith("items/", StringComparison.Ordinal) && RoomEdits.PlaceOf(thing) is { } at)
                yield return (thing.Text("definition"), RoomEdits.CellOf(room) + at / RoomEdits.Screen);
        }
    }

    /// <summary>The items in the cell under the mouse, by name.</summary>
    public override string _GetTooltip(Vector2 atPosition)
    {
        Vector2I cell = CellAt(atPosition);
        return string.Join('\n', Rooms().SelectMany(room => ItemsOf(room.File)).Where(item => item.Cell == cell).Select(item => Words.Named(item.Item)));
    }

    /// <summary>How large a cell is shown, and where the first of the map is.</summary>
    private (float Cell, Vector2 Corner) View()
    {
        // A room being moved does not move the map under the mouse: the view is of the rooms that stay.
        Vector2I[] cells = [.. Rooms().Where(room => _held?.Room != room.Room).SelectMany(room => room.Cells)];
        Rect2I all = cells.Length == 0 ? new Rect2I(0, 0, 8, 8) : cells.Select(cell => new Rect2I(cell, Vector2I.One)).Aggregate((whole, cell) => whole.Merge(cell)).Grow(2);
        float cell = MathF.Floor(Math.Min(Size.X / all.Size.X, Size.Y / all.Size.Y));
        return (cell, ((Size - (Vector2)all.Size * cell) / 2 - (Vector2)all.Position * cell).Round());
    }

    /// <summary>The cell of the map at a place in the control.</summary>
    private Vector2I CellAt(Vector2 at)
    {
        (float cell, Vector2 corner) = View();
        return (Vector2I)((at - corner) / cell).Floor();
    }

    /// <inheritdoc/>
    public override void _GuiInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press:
                Vector2I at = CellAt(press.Position);
                // The mod's own lies over the game's where both are at a cell.
                if (Rooms().Where(room => room.Cells.Contains(at)).OrderByDescending(room => _editor.Project.IsNew(room.Room)).Select(room => room.Room).FirstOrDefault() is not { } room)
                    return;
                if (press.DoubleClick)
                {
                    Opened?.Invoke();
                    return;
                }

                if (_editor.Project.IsNew(room))
                    _held = (room, at - RoomEdits.CellOf(_editor.Project.Room(room)), false);
                _editor.Open(room);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left }:
                _held = null;
                QueueRedraw();
                break;
            case InputEventMouseMotion motion when _held is { } held:
                Vector2I to = CellAt(motion.Position) - held.By;
                if (to == RoomEdits.CellOf(_editor.Project.Room(held.Room)) || to.X < 0 || to.Y < 0)
                    return;
                _editor.Project.Edit(state => AreaMap.Moved(_editor.Project, state, held.Room, to), held.Moved);
                _held = held with { Moved = true };
                break;
        }
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        ModProject project = _editor.Project;
        DrawRect(new Rect2(Vector2.Zero, Size), Look.Stage);
        (float cell, Vector2 corner) = View();
        (string Room, JsonObject File, Vector2I[] Cells)[] rooms = [.. Rooms().OrderBy(room => project.IsNew(room.Room))];
        var taken = new HashSet<Vector2I>();
        foreach ((string room, JsonObject file, Vector2I[] cells) in rooms)
        {
            Color fill = project.IsNew(room) ? Look.Accent : project.IsChanged(room) ? Changed : Plain;
            foreach (Vector2I at in cells)
                DrawRect(new Rect2(corner + (Vector2)at * cell, cell, cell), taken.Add(at) ? fill : Look.Wrong);
            Outline(cells, Look.Stage, 2);
            foreach (Door door in Doors.In(room, file))
            {
                Vector2 middle = corner + ((Vector2)(RoomEdits.CellOf(file) + door.At.Screen) + new Vector2(0.5f, 0.5f) + (Vector2)Doors.Beyond(door.At.Side) * 0.36f) * cell;
                Vector2 along = (Doors.IsWall(door.At.Side) ? Vector2.Down : Vector2.Right) * cell * 0.22f;
                DrawLine(middle - along, middle + along, !door.Leads ? Loose : door.Cap is null ? Colors.White : RoomCanvas.ColourOf(door.Cap), Math.Max(2, cell / (door.Leads ? 9 : 6)));
            }

            foreach (IGrouping<Vector2I, (string Item, Vector2I Cell)> items in ItemsOf(file).GroupBy(item => item.Cell))
            {
                // Several in one cell stand beside each other.
                int count = items.Count();
                for (int at = 0; at < count; at++)
                    DrawCircle(corner + ((Vector2)items.Key + new Vector2(0.5f + (at - (count - 1) / 2f) * 0.26f, 0.5f)) * cell, Math.Max(2, cell / 9), ItemColour);
            }
        }

        if (rooms.FirstOrDefault(room => room.Room == _editor.Room) is not { File: not null } chosen)
            return;
        Outline(chosen.Cells, Colors.White, 2);
        foreach (Door door in Doors.In(chosen.Room, chosen.File))
        {
            if (rooms.FirstOrDefault(room => room.Room == door.ToRoom) is not { File: not null } to || to.Cells.Length == 0)
                continue;
            Vector2 from = corner + ((Vector2)(RoomEdits.CellOf(chosen.File) + door.At.Screen) + new Vector2(0.5f, 0.5f)) * cell;
            Vector2I end = Doors.From(project, door) is { } other ? RoomEdits.CellOf(to.File) + other.At.Screen : to.Cells[0];
            Vector2 at = corner + ((Vector2)end + new Vector2(0.5f, 0.5f)) * cell;
            DrawLine(from, at, Look.Link, 2, antialiased: true);
            DrawCircle(at, Math.Max(3, cell / 7), Look.Link);
        }

        void Outline(Vector2I[] cells, Color colour, float width)
        {
            var own = new HashSet<Vector2I>(cells);
            foreach (Vector2I at in cells)
            {
                Vector2 place = corner + (Vector2)at * cell;
                if (!own.Contains(at + Vector2I.Left))
                    DrawLine(place, place + new Vector2(0, cell), colour, width);
                if (!own.Contains(at + Vector2I.Right))
                    DrawLine(place + new Vector2(cell, 0), place + new Vector2(cell, cell), colour, width);
                if (!own.Contains(at + Vector2I.Up))
                    DrawLine(place, place + new Vector2(cell, 0), colour, width);
                if (!own.Contains(at + Vector2I.Down))
                    DrawLine(place + new Vector2(0, cell), place + new Vector2(cell, cell), colour, width);
            }
        }
    }
}
