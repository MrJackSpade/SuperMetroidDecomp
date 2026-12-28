using System.Collections.Immutable;
using Engine.Content;
using Engine.Json;
using Engine.Shared;
using Game.Rooms;
using Godot;

namespace MapEditor;

/// <summary>A window over the editor's, with what it is for over it and its buttons under it. All else waits until it is closed.</summary>
internal abstract partial class Dialog : Control
{
    /// <summary>What it holds.</summary>
    protected VBoxContainer Body { get; } = new();

    /// <summary>Its buttons.</summary>
    protected HBoxContainer Buttons { get; } = new() { Alignment = BoxContainer.AlignmentMode.End };

    /// <summary>What was wrong with what it was asked to do; empty for nothing.</summary>
    private readonly Label _wrong = Look.Label("", Look.Wrong);

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    protected Dialog()
    {
    }

    /// <summary>A dialog.</summary>
    /// <param name="title">What it is for.</param>
    /// <param name="width">How wide what it holds is.</param>
    protected Dialog(string title, int width)
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        var dim = new ColorRect { Color = new Color(0, 0, 0, 0.6f) };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        var middle = new CenterContainer();
        middle.SetAnchorsPreset(LayoutPreset.FullRect);
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(width, 0) };
        panel.AddThemeStyleboxOverride("panel", Look.Box(Look.Panel, Look.Line, 24, 20, 6));
        _wrong.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _wrong.Visible = false;
        Body.AddThemeConstantOverride("separation", 14);
        var all = new VBoxContainer();
        all.AddThemeConstantOverride("separation", 16);
        this.Holding(dim, middle.Holding(panel.Holding(all.Holding(Look.Label(title, null, 20), Body, _wrong, Buttons))));
    }

    /// <summary>Its two buttons: the one that closes it, and the one that does what it is for.</summary>
    protected void Ends(string words, Action does) => Buttons.Holding(Look.Button(Words.Of("cancel"), Close), Look.Main(words, does));

    /// <summary>Closes it.</summary>
    public void Close() => QueueFree();

    /// <summary>Says what is wrong in it.</summary>
    protected void Wrong(string words) => (_wrong.Text, _wrong.Visible) = (words, words.Length > 0);

    /// <summary>Does something that may not be done with what the dialog is given, and says why in it where it is not.</summary>
    protected void Tries(Action does)
    {
        try
        {
            does();
        }
        catch (InvalidDataException wrong)
        {
            Wrong(wrong.Message);
        }
    }

    /// <summary>Two controls beside each other, as wide as one another.</summary>
    protected static HBoxContainer Beside(Control first, Control second)
    {
        var both = new HBoxContainer();
        both.AddThemeConstantOverride("separation", 12);
        return both.Holding(first.Wide(), second.Wide());
    }

    /// <summary>Closes it as Escape is pressed.</summary>
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Keycode: Key.Escape })
        {
            GetViewport().SetInputAsHandled();
            Close();
        }
    }
}

/// <summary>Asks for a yes, or tells something.</summary>
internal sealed partial class AskDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public AskDialog()
    {
    }

    /// <summary>A question, or where it is to do nothing, something told.</summary>
    /// <param name="words">What is asked or told.</param>
    /// <param name="choices">What each button does, by its words, the one most likely wanted last; none for one that closes it.</param>
    public AskDialog(string words, params (string Words, Action? Does)[] choices)
        : base("", 460)
    {
        Label said = Look.Label(words);
        (said.AutowrapMode, said.CustomMinimumSize) = (TextServer.AutowrapMode.WordSmart, new Vector2(412, 0));
        Body.AddChild(said);
        foreach ((string each, Action? does) in choices.Length == 0 ? [(Words.Of("ok"), null)] : choices)
        {
            void Done()
            {
                Close();
                does?.Invoke();
            }

            Buttons.AddChild(each == (choices.Length == 0 ? Words.Of("ok") : choices[^1].Words) ? Look.Main(each, Done) : Look.Button(each, Done));
        }
    }
}

/// <summary>Makes a new room.</summary>
internal sealed partial class NewRoomDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public NewRoomDialog()
    {
    }

    /// <summary>The dialog of an editor's window.</summary>
    /// <param name="editor">What the window shares.</param>
    /// <param name="window">The window.</param>
    /// <param name="copied">The room to begin from; empty for none.</param>
    public NewRoomDialog(Editor editor, EditorWindow window, string copied = "")
        : base(Words.Of("new_room"), 520)
    {
        ModProject project = editor.Project;
        string[] areas = [.. project.Areas], graphics = [.. editor.Sets.Graphics];
        string[] near = [.. project.Rooms.Where(room => project.Room(room).Text("area") == editor.RoomFile.Text("area"))];
        var name = new LineEdit { Text = copied.Length > 0 ? Words.Of("copy_of", Words.Named(copied)) : "" };
        OptionButton area = Look.List(areas.Select(Words.Named), Array.IndexOf(areas, copied.Length > 0 ? editor.RoomFile.Text("area") : editor.Area), _ => { });
        OptionButton drawn = Look.List(graphics.Select(Words.Named), Array.IndexOf(graphics, editor.Layout.Graphics), _ => { });
        SpinBox across = new() { MinValue = 1, MaxValue = 32, Value = 1 }, down = new() { MinValue = 1, MaxValue = 32, Value = 1 };
        void Began(int at) => (across.Editable, down.Editable) = (at < 2, at < 2);
        OptionButton start = Look.List(near.Select(room => Words.Of("copy_of", Words.Named(room))).Prepend(Words.Of("start_empty")).Prepend(Words.Of("start_walled")),
            copied.Length > 0 ? Array.IndexOf(near, copied) + 2 : 0, Began);
        Began(start.Selected);
        Body.Holding(Look.Named(Words.Of("name"), name), Beside(Look.Named(Words.Of("area"), area), Look.Named(Words.Of("graphics"), drawn)),
            Beside(Look.Named(Words.Of("screens_across"), across), Look.Named(Words.Of("screens_down"), down)), Look.Named(Words.Of("start_from"), start));
        Ends(Words.Of("create"), () =>
        {
            string made = "";
            try
            {
                project.Edit(state => NewRoom.Make(project, state, name.Text, areas[area.Selected], graphics[drawn.Selected], new Vector2I((int)across.Value, (int)down.Value),
                    start.Selected switch { 0 => RoomStart.Walled, 1 => RoomStart.Empty, _ => RoomStart.Copy }, start.Selected < 2 ? "" : near[start.Selected - 2], out made));
            }
            catch (InvalidDataException wrong)
            {
                Wrong(wrong.Message);
                return;
            }

            Close();
            editor.Open(made);
            window.ShowRoom();
        });
        Ready += name.GrabFocus;
    }
}

/// <summary>Links a door to another: to one that leads nowhere yet, or to a new one in a free place of a room's walls.</summary>
internal sealed partial class LinkDoorDialog : Dialog
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor = null!;

    /// <summary>The door linked.</summary>
    private readonly Door _from = null!;

    /// <summary>The rooms' list, and the room chosen drawn with its places.</summary>
    private readonly VBoxContainer _rooms = new();

    /// <summary>The two rooms, drawn.</summary>
    private readonly Control _stage = new() { CustomMinimumSize = new Vector2(620, 320), ClipContents = true };

    /// <summary>What will be done.</summary>
    private readonly Label _says = Look.Label("");

    /// <summary>The words rooms are looked for by.</summary>
    private string _wanted = "";

    /// <summary>The room chosen, and the place in it; null for none yet.</summary>
    private string _room = "";

    /// <summary>The place chosen.</summary>
    private DoorPlace? _place;

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public LinkDoorDialog()
    {
    }

    /// <summary>The dialog for a door.</summary>
    public LinkDoorDialog(Editor editor, EditorWindow window, Door from)
        : base(Words.Of("link_door"), 920)
    {
        (_editor, _from) = (editor, from);
        ModProject project = editor.Project;
        _room = Beside().FirstOrDefault() ?? project.Rooms.First(room => room != from.Room);
        // The place across from the door, where the room beside has one free there, is what is most likely wanted.
        Vector2I over = RoomEdits.CellOf(project.Room(from.Room)) + from.At.Screen + Doors.Beyond(from.At.Side) - RoomEdits.CellOf(project.Room(_room));
        if (Free(new DoorPlace(_room, over, Doors.Across(from.At.Side))))
            _place = new DoorPlace(_room, over, Doors.Across(from.At.Side));

        var search = new LineEdit { PlaceholderText = Words.Of("find_room"), ClearButtonEnabled = true };
        search.TextChanged += words =>
        {
            _wanted = words;
            ShowRooms();
        };
        DoorCap.Colours?[] caps = [DoorCap.Colours.Blue, DoorCap.Colours.Red, DoorCap.Colours.Green, DoorCap.Colours.Yellow, DoorCap.Colours.Grey, null];
        OptionButton cap = Look.List(caps.Select(each => each is { } colour ? Words.Of("cap:" + colour) : Words.Of("no_cap")), 0, _ => { });
        CheckBox both = Look.Tick(Words.Of("both_ways"), true, _ => { });
        _stage.Draw += DrawStage;
        var list = new VBoxContainer { CustomMinimumSize = new Vector2(230, 420) }.Holding(search, Look.Scrolled(_rooms));
        list.SizeFlagsHorizontal = SizeFlags.Fill;
        var shown = new VBoxContainer().Wide().Holding(_stage, _says, Beside(Look.Named(Words.Of("cap_there"), cap), both));
        shown.AddThemeConstantOverride("separation", 12);
        var sides = new HBoxContainer();
        sides.AddThemeConstantOverride("separation", 18);
        Body.AddChild(sides.Holding(list, shown));
        Ends(Words.Of("link"), () =>
        {
            if (_place is not { } place)
            {
                Wrong(Words.Of("choose_place"));
                return;
            }

            project.Edit(state =>
            {
                Door to = DoorAt(place) ?? Made();
                return Doors.Link(project, state, from, to, both.ButtonPressed);

                Door Made()
                {
                    state = Doors.Make(project, state, place, caps[cap.Selected], out Door made);
                    return made;
                }
            });
            Close();
        });
        ShowRooms();
        ShowPlaces();
    }

    /// <summary>The rooms with a cell beside the door, on the side it leads out by.</summary>
    private IEnumerable<string> Beside()
    {
        ModProject project = _editor.Project;
        JsonObject room = project.Room(_from.Room);
        Vector2I at = RoomEdits.CellOf(room) + _from.At.Screen + Doors.Beyond(_from.At.Side);
        return project.Rooms.Where(other => other != _from.Room && project.Room(other) is var file && file.Text("area") == room.Text("area") && RoomEdits.CellsOf(file).Contains(at - RoomEdits.CellOf(file)))
            .OrderByDescending(project.IsNew);
    }

    /// <summary>The door at a place; null for none.</summary>
    private Door? DoorAt(DoorPlace place) => Doors.In(_editor.Project, place.Room).FirstOrDefault(door => door.At == place);

    /// <summary>Whether a door may be linked to at a place: there is none, or one that leads nowhere and nothing leads to.</summary>
    private bool Free(DoorPlace place) => Doors.PlacesIn(place.Room, _editor.Project.Room(place.Room)).Contains(place)
        && (DoorAt(place) is not { } door || (!door.Leads && !Doors.To(_editor.Project, door).Any()));

    /// <summary>Lists the rooms: those beside the door first, then the mod's own and those of its area.</summary>
    private void ShowRooms()
    {
        ModProject project = _editor.Project;
        string area = project.Room(_from.Room).Text("area");
        string[] beside = [.. Beside()];
        _rooms.Clear();
        _rooms.AddThemeConstantOverride("separation", 1);
        foreach (string room in project.Rooms.Where(room => room != _from.Room && Words.Named(room).Contains(_wanted, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(beside.Contains).ThenByDescending(project.IsNew).ThenByDescending(room => project.Room(room).Text("area") == area))
        {
            Button line = Look.Choice(Words.Named(room), room == _room, () =>
            {
                (_room, _place) = (room, null);
                ShowRooms();
                ShowPlaces();
            });
            line.Alignment = HorizontalAlignment.Left;
            line.ClipText = true;
            _rooms.AddChild(line);
        }
    }

    /// <summary>How large a screen of the rooms is drawn, and where the first of each is.</summary>
    private (float Screen, Vector2 From, Vector2 To) View()
    {
        Vector2 Of(string room) => RoomEdits.CellsOf(_editor.Project.Room(room)).Aggregate(Vector2.One, (most, cell) => most.Max((Vector2)cell + Vector2.One));
        Vector2 from = Of(_from.Room), to = Of(_room);
        float screen = Math.Min(72, Math.Min(520 / (from.X + to.X), 260 / Math.Max(from.Y, to.Y)));
        return (screen, new Vector2(24, 170 - from.Y * screen / 2), new Vector2(596 - to.X * screen, 170 - to.Y * screen / 2));
    }

    /// <summary>Where a door at a place is drawn.</summary>
    private static Rect2 Drawn(DoorPlace place, float screen, Vector2 corner)
    {
        Vector2 size = Doors.IsWall(place.Side) ? new Vector2(12, screen * 0.5f) : new Vector2(screen * 0.5f, 12);
        Vector2 middle = corner + ((Vector2)place.Screen + new Vector2(0.5f, 0.5f)) * screen + (Vector2)Doors.Beyond(place.Side) * (screen / 2 - 7);
        return new Rect2(middle - size / 2, size);
    }

    /// <summary>Puts a button at each place of the room chosen a door may be, and says what is chosen.</summary>
    private void ShowPlaces()
    {
        _stage.Clear();
        (float screen, _, Vector2 corner) = View();
        ModProject project = _editor.Project;
        foreach (DoorPlace place in Doors.PlacesIn(_room, project.Room(_room)))
        {
            Door? there = DoorAt(place);
            // A door is come out of walking the way it was left by: a wall leads to a wall, and a floor to a ceiling.
            if (there is null && place.Side != Doors.Across(_from.At.Side))
                continue;
            bool free = Free(place), chosen = _place == place;
            Rect2 at = Drawn(place, screen, corner);
            Button button = Look.Button("", () =>
            {
                _place = place;
                ShowPlaces();
            }, there is null ? Words.Of("new_door") : there.Leads ? Words.Of("in_use", Words.Named(there.ToRoom)) : Words.Of("free_door"));
            (button.Position, button.CustomMinimumSize, button.Disabled) = (at.Position, at.Size, !free);
            foreach (string state in new[] { "normal", "hover", "pressed", "disabled" })
                button.AddThemeStyleboxOverride(state, Look.Box(chosen ? Look.Accent : free ? Look.Panel : Look.Quiet, chosen ? Look.Accent : free ? Look.Link : Look.Quiet, 0, 0, 3));
            _stage.AddChild(button);
            button.Size = at.Size;
        }

        _says.Text = _place is not { } to ? Words.Of("choose_place") : Words.Of(DoorAt(to) is null ? "makes_door" : "uses_door", Words.Named(_room), Words.Of("side:" + to.Side), to.Screen.X + 1, to.Screen.Y + 1);
        _stage.QueueRedraw();
    }

    /// <summary>Draws the two rooms, and the way from the door to the place chosen.</summary>
    private void DrawStage()
    {
        _stage.DrawRect(new Rect2(Vector2.Zero, _stage.Size), Look.Stage);
        (float screen, Vector2 from, Vector2 to) = View();
        foreach ((string room, Vector2 corner, Color fill) in new[] { (_from.Room, from, Look.Accent), (_room, to, WorldCanvas.Plain) })
        {
            foreach (Vector2I cell in RoomEdits.CellsOf(_editor.Project.Room(room)))
                _stage.DrawRect(new Rect2(corner + (Vector2)cell * screen, screen, screen).Grow(-1), fill);
        }

        Font font = GetThemeDefaultFont();
        _stage.DrawString(font, new Vector2(24, 24), Words.Named(_from.Room), fontSize: 14, modulate: Look.Text);
        _stage.DrawString(font, new Vector2(0, 24), Words.Named(_room), HorizontalAlignment.Right, 596, 14, Look.Text);
        Rect2 left = Drawn(_from.At, screen, from);
        _stage.DrawRect(left, Look.OnAccent);
        if (_place is { } place)
            _stage.DrawLine(left.GetCenter(), Drawn(place, screen, to).GetCenter(), Look.Link, 3, antialiased: true);
    }
}

/// <summary>Cuts a PNG into tiles, and takes those chosen into the mod.</summary>
internal sealed partial class ImportPngDialog : Dialog
{
    /// <summary>The picture.</summary>
    private readonly Image _sheet = null!;

    /// <summary>The tiles chosen, by their column and row.</summary>
    private readonly HashSet<Vector2I> _chosen = [];

    /// <summary>What shows the picture.</summary>
    private readonly TextureRect _shown = null!;

    /// <summary>How many tiles will be made.</summary>
    private readonly Label _count = Look.Label("", null, 16);

    /// <summary>Whether tiles that are one another turned are made one.</summary>
    private bool _joins = true;

    /// <summary>Whether the colour of the first pixel is clear.</summary>
    private bool _clears;

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public ImportPngDialog()
    {
    }

    /// <summary>The dialog for a file.</summary>
    /// <exception cref="InvalidDataException">It is no picture, or smaller than a tile.</exception>
    public ImportPngDialog(Editor editor, EditorWindow window, string file)
        : base(Words.Of("import_png"), 860)
    {
        _sheet = CustomTile.Opened(file);
        Vector2I size = _sheet.GetSize() / Tile.Size;
        if (size.X == 0 || size.Y == 0)
            throw new InvalidDataException(Words.Of("png_too_small", Path.GetFileName(file)));
        foreach (Vector2I at in Stamp.Places(new Rect2I(Vector2I.Zero, size)).Where(at => !IsClear(at)))
            _chosen.Add(at);
        // The picture is shown twice as large, or three times where it is small, and scrolled where it is larger than its space.
        int by = size.X <= 10 ? 3 : 2;
        _shown = new TextureRect { Texture = ImageTexture.CreateFromImage(_sheet), CustomMinimumSize = _sheet.GetSize() * by, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = MouseFilterEnum.Pass }.Pixelled();
        _shown.Draw += () =>
        {
            float tile = Tile.Size * by;
            foreach (Vector2I at in Stamp.Places(new Rect2I(Vector2I.Zero, size)))
            {
                var area = new Rect2((Vector2)at * tile, tile, tile);
                if (_chosen.Contains(at))
                    _shown.DrawRect(area, new Color(Look.Accent, 0.2f));
                _shown.DrawRect(area, _chosen.Contains(at) ? Look.Accent : new Color(1, 1, 1, 0.25f), filled: false, 1);
            }
        };
        _shown.GuiInput += @event =>
        {
            if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press)
                return;
            Vector2I at = (Vector2I)(press.Position / (Tile.Size * by)).Floor();
            if (!new Rect2I(Vector2I.Zero, size).HasPoint(at))
                return;
            if (!_chosen.Remove(at))
                _chosen.Add(at);
            Count();
        };
        string[] behaviours = [.. editor.Sets.Behaviours];
        OptionButton behaves = Look.List(behaviours.Select(Words.Named), Array.IndexOf(behaviours, "solid"), _ => { });
        VBoxContainer told = new VBoxContainer { CustomMinimumSize = new Vector2(240, 0) }.Holding(Look.Named(Words.Of("file"), Look.Label(Path.GetFileName(file))), Look.Named(Words.Of("behave_as"), behaves),
            Look.Tick(Words.Of("first_pixel_clear"), false, on =>
            {
                _clears = on;
                Count();
            }),
            Look.Tick(Words.Of("join_turned"), true, on =>
            {
                _joins = on;
                Count();
            }), _count);
        told.AddThemeConstantOverride("separation", 14);
        var sides = new HBoxContainer();
        sides.AddThemeConstantOverride("separation", 20);
        Body.AddChild(sides.Holding(new ScrollContainer { CustomMinimumSize = new Vector2(540, 420) }.Wide().Holding(_shown), told));
        Ends(Words.Of("import"), () =>
        {
            ImmutableArray<Color>[] tiles = [.. Tiles()];
            if (tiles.Length == 0)
            {
                Wrong(Words.Of("choose_tiles"));
                return;
            }

            string name = Path.GetFileNameWithoutExtension(file);
            var made = new List<CustomTile>();
            foreach (ImmutableArray<Color> tile in tiles)
            {
                string path = TilesScreen.PathFor(editor.Project, $"{name} {made.Count + 1}", made.Select(each => each.Path));
                made.Add(new CustomTile(path, $"{Words.Named(name)} {made.Count + 1}", [tile], editor.Sets.Behaving(CustomTile.Solid, behaviours[behaves.Selected], editor.Layout.Graphics), 8, InFront: false));
            }

            editor.Project.Edit(state => state with { Tiles = state.Tiles.AddRange(made.Select(tile => KeyValuePair.Create(tile.Path, tile))) });
            Close();
            window.ShowTiles(makesNew: false, made[0].Path);
        });
        Count();
    }

    /// <summary>Whether a tile of the picture has nothing in it.</summary>
    private bool IsClear(Vector2I at) => CustomTile.ColoursOf(_sheet, at * Tile.Size).All(colour => colour.A == 0);

    /// <summary>The colours of each tile to be made, one for those alike.</summary>
    private IEnumerable<ImmutableArray<Color>> Tiles()
    {
        var known = new HashSet<string>(StringComparer.Ordinal);
        Color first = _sheet.GetPixel(0, 0);
        foreach (Vector2I at in _chosen.OrderBy(at => at.Y).ThenBy(at => at.X))
        {
            ImmutableArray<Color> tile = CustomTile.ColoursOf(_sheet, at * Tile.Size);
            if (_clears)
                tile = [.. tile.Select(colour => colour == new Color(first, 1) ? Colors.Transparent : colour)];
            if (known.Contains(KeyOf(tile)))
                continue;
            foreach (int turn in _joins ? Enumerable.Range(0, 8) : [0])
                known.Add(KeyOf(Turned(tile, turn)));
            yield return tile;
        }

        static string KeyOf(ImmutableArray<Color> tile) => string.Concat(tile.Select(colour => colour.ToHtml()));

        static ImmutableArray<Color> Turned(ImmutableArray<Color> tile, int turn)
        {
            Image image = new CustomTile("", "", [tile], CustomTile.Solid, 1, false).ImageOf(0);
            PictureTurns.Turn(image, (PictureTurn)turn);
            return CustomTile.ColoursOf(image);
        }
    }

    /// <summary>Says how many tiles will be made.</summary>
    private void Count()
    {
        int count = Tiles().Count();
        _count.Text = Words.Of(count == 1 ? "one_tile" : "tiles", count);
        _shown.QueueRedraw();
    }
}

/// <summary>Says what the mod is, shows all that goes in its zip and what may be wrong in it, and saves it.</summary>
internal sealed partial class SaveModDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public SaveModDialog()
    {
    }

    /// <summary>The dialog of an editor's window.</summary>
    public SaveModDialog(Editor editor, EditorWindow window)
        : base(Words.Of("save_mod"), 760)
    {
        ModProject project = editor.Project;
        var manifest = project.Manifest;
        LineEdit name = new() { Text = manifest.Name }, id = new() { Text = manifest.Id }, author = new() { Text = manifest.Author ?? "" }, tags = new() { Text = string.Join(", ", manifest.Tags ?? []) };
        TextEdit description = new() { Text = manifest.Description ?? "", CustomMinimumSize = new Vector2(0, 72), WrapMode = TextEdit.LineWrappingMode.Boundary };
        // An id goes by the name until it is given one of its own.
        bool follows = manifest.Id == Words.FileNameOf(manifest.Name) || project.File is null;
        name.TextChanged += words =>
        {
            if (follows)
                id.Text = Words.FileNameOf(words);
        };
        id.TextChanged += _ => follows = false;
        Body.Holding(Beside(Look.Named(Words.Of("name"), name), Look.Named(Words.Of("id"), id)), Beside(Look.Named(Words.Of("author"), author), Look.Named(Words.Of("tags"), tags)),
            Look.Named(Words.Of("description"), description));

        IReadOnlyDictionary<string, byte[]> files = project.Files();
        VBoxContainer list = new VBoxContainer().Wide();
        foreach (string path in files.Keys)
            list.AddChild(new HBoxContainer().Holding(Look.Label(path).Wide(), Look.Label(Words.Of(project.Game.Has(path) ? "changed" : "new"), project.Game.Has(path) ? Look.Quiet : Look.Accent, 13)));
        var holds = new PanelContainer { CustomMinimumSize = new Vector2(0, 220) };
        holds.AddThemeStyleboxOverride("panel", Look.Box(Look.Field, Look.Line, 12, 8));
        Body.AddChild(Look.Named(Words.Of("in_the_zip"), holds.Holding(Look.Scrolled(list))));
        foreach ((string words, string room, string thing) in editor.Problems().Take(4))
        {
            var told = new PanelContainer();
            told.AddThemeStyleboxOverride("panel", Look.Box(new Color("3a2f1a"), null, 12, 6));
            Body.AddChild(told.Holding(new HBoxContainer().Holding(Look.Label(words).Wide(), Look.Button(Words.Of("show"), () =>
            {
                Close();
                window.ShowRoom();
                editor.Open(room, thing);
            }))));
        }

        Ends(Words.Of("save_zip"), () =>
        {
            project.Describe(said =>
            {
                (said.Name, said.Id) = (name.Text.Trim(), id.Text.Trim());
                (said.Author, said.Description) = (Given(author.Text), Given(description.Text));
                said.Tags = tags.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } given ? [.. given] : null;
            });
            try
            {
                InstalledMods.Checked(project.Manifest);
            }
            catch (InvalidDataException wrong)
            {
                Wrong(wrong.Message);
                return;
            }

            if (project.WrongIn(EditorWindow.TriedFolder) is { } fault)
            {
                Wrong(Words.Of("does_not_play", fault));
                return;
            }

            window.ChooseFile(Words.Of("save_mod"), "*.zip", saves: true, project.File ?? project.Manifest.Id + ".zip", zip =>
            {
                project.SaveTo(zip);
                Close();
            });
        });

        static string? Given(string words) => words.Trim() is { Length: > 0 } given ? given : null;
    }
}
