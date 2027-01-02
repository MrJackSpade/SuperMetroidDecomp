using System.Diagnostics;
using Engine.Content;
using Engine.Core;
using Godot;

namespace MapEditor;

/// <summary>
/// The editor's window: its three screens, the bar over them and the line under them, and the dialogs over all. The program's main scene, but
/// where it was started to play a room (<see cref="PlayHere"/>), when it hands over to the game.
/// </summary>
public sealed partial class EditorWindow : Control
{
    /// <summary>The scene the game's loop is started from.</summary>
    private const string GameLoopScene = "res://engine/core/game_loop.tscn";

    /// <summary>The folder a mod is written to to be tried.</summary>
    internal static string TriedFolder => ProjectSettings.GlobalizePath("user://map_editor/tried");

    /// <summary>What the parts of the window share.</summary>
    private Editor _editor = null!;

    /// <summary>The screens.</summary>
    private RoomScreen _roomScreen = null!;

    /// <summary>The map.</summary>
    private WorldScreen _worldScreen = null!;

    /// <summary>The mod's tiles.</summary>
    private TilesScreen _tilesScreen = null!;

    /// <summary>The items and enemies the mod makes.</summary>
    private ThingsScreen _thingsScreen = null!;

    /// <summary>The bar's parts that change.</summary>
    private readonly HBoxContainer _tabs = new();

    /// <summary>The buttons to undo and do again.</summary>
    private Button _undo = null!, _redo = null!;

    /// <summary>The menu of the mod, which has its name.</summary>
    private readonly MenuButton _mod = new() { Flat = false };

    /// <summary>The line under the screens: what is going on, and what is wrong.</summary>
    private readonly Label _status = Look.Label("", Look.Quiet, 13);

    /// <summary>What is wrong, which pressing shows.</summary>
    private readonly LinkButton _problem = new();

    /// <summary>The screen shown.</summary>
    private Control _screen = null!;

    /// <summary>The keys of the tools and the turns.</summary>
    internal static Key KeyOf(Tool tool) => tool switch { Tool.Select => Key.V, Tool.Pencil => Key.B, Tool.Rectangle => Key.U, Tool.Fill => Key.G, Tool.Eraser => Key.E, _ => Key.I };

    /// <inheritdoc cref="KeyOf(Tool)"/>
    internal static Key KeyOf(Spin spin) => spin switch { MapEditor.Spin.Across => Key.X, MapEditor.Spin.Down => Key.Y, _ => Key.R };

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (PlayHere.IsAsked)
        {
            Callable.From(() => GetTree().ChangeSceneToFile(GameLoopScene)).CallDeferred();
            return;
        }

        Window window = GetWindow();
        window.ContentScaleMode = Window.ContentScaleModeEnum.Disabled;
        window.Unresizable = false;
        window.MinSize = new Vector2I(1100, 700);
        window.Size = new Vector2I(1440, 900).Min(DisplayServer.ScreenGetUsableRect(window.CurrentScreen).Size - new Vector2I(40, 80));
        window.MoveToCenter();
        GetTree().AutoAcceptQuit = false;
        Theme = Look.Theme;
        SetAnchorsPreset(LayoutPreset.FullRect);
        var ground = new ColorRect { Color = Look.Window };
        ground.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(ground);

        // The game makes its assets from the player's ROM the first time it is started: there is nothing to edit before it has.
        if (!Directory.Exists(Game.DiskAssets.ProjectFolder) || !System.IO.File.Exists(Path.Combine(Game.DiskAssets.ProjectFolder, PictureNames.File)))
        {
            window.Title = Words.Of("title");
            Open(new AskDialog(Words.Of("no_assets"), (Words.Of("close"), () => GetTree().Quit())));
            return;
        }

        _editor = new Editor(GameDefinition.OfProject());
        Make();
        _editor.Changed += Refresh;
        _editor.Open(_editor.Project.Rooms.First(room => room.EndsWith("/landing_site.room", StringComparison.Ordinal)));
    }

    /// <summary>Makes the window's parts.</summary>
    private void Make()
    {
        _roomScreen = new RoomScreen(_editor, this);
        _worldScreen = new WorldScreen(_editor, this);
        _tilesScreen = new TilesScreen(_editor, this);
        _thingsScreen = new ThingsScreen(_editor, this);
        _screen = _roomScreen;
        _undo = Look.Button(Words.Of("undo"), _editor.Project.Undo, "Ctrl+Z");
        _redo = Look.Button(Words.Of("redo"), _editor.Project.Redo, "Ctrl+Y");
        PopupMenu menu = _mod.GetPopup();
        menu.AddItem(Words.Of("new_mod"), 0);
        menu.AddItem(Words.Of("open_mod"), 1);
        menu.AddSeparator();
        menu.AddItem(Words.Of("export_rooms"), 2);
        menu.AddItem(Words.Of("import_rooms"), 3);
        menu.AddSeparator();
        menu.AddItem(Words.Of("room_image"), 4);
        menu.AddItem(Words.Of("area_image"), 5);
        menu.AddItem(Words.Of("map_image"), 6);
        menu.IdPressed += Choose;
        _problem.AddThemeColorOverride("font_color", Look.Accent);
        _problem.Pressed += () =>
        {
            if (_editor.Problems() is not [var (_, room, thing), ..])
                return;
            ShowRoom();
            _editor.Tool = Tool.Select;
            _editor.Open(room, thing);
        };
        var under = new PanelContainer();
        under.AddThemeStyleboxOverride("panel", Look.Box(Look.Panel, null, 12, 5, 0));
        var over = new PanelContainer();
        over.AddThemeStyleboxOverride("panel", Look.Box(Look.Panel, null, 12, 8, 0));
        var all = new VBoxContainer();
        all.AddThemeConstantOverride("separation", 1);
        all.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(all.Holding(
            over.Holding(new HBoxContainer().Holding(_mod, _tabs, new Control().Wide(), _undo, _redo, Look.Button(Words.Of("play_here"), Play, "F5"),
                Look.Main(Words.Of("save_mod"), () => Open(new SaveModDialog(_editor, this)), "Ctrl+S"))),
            _roomScreen, _worldScreen, _tilesScreen, _thingsScreen, under.Holding(new HBoxContainer().Holding(_status.Wide(), _problem))));
    }

    /// <summary>Draws the window again of what is so now.</summary>
    private void Refresh()
    {
        ModProject project = _editor.Project;
        _mod.Text = project.Manifest.Name + "  ▾";
        GetWindow().Title = $"{project.Manifest.Name}{(project.IsUnsaved ? " *" : "")} - {Words.Of("title")}";
        _tabs.Clear();
        foreach ((string name, Control screen) in new (string, Control)[] { ("world", _worldScreen), ("room", _roomScreen), ("tiles_tab", _tilesScreen), ("things_tab", _thingsScreen) })
        {
            _tabs.AddChild(Look.Choice(Words.Of(name), screen == _screen, () => Show(screen)));
            screen.Visible = screen == _screen;
        }

        (_undo.Disabled, _redo.Disabled) = (!project.Can.Undo, !project.Can.Redo);
        _status.Text = _editor.Placing is { } placing ? Words.Of("placing", placing.IsDoor ? Words.Of("a_door") : Words.Named(placing.What)) : Words.Named(_editor.Room);
        IReadOnlyList<(string Words, string Room, string Thing)> problems = _editor.Problems();
        _problem.Text = problems.Count == 0 ? "" : problems.Count == 1 ? problems[0].Words : Words.Of("and_more", problems[0].Words, problems.Count - 1);
        if (_screen == _roomScreen)
            _roomScreen.Refresh();
        else if (_screen == _worldScreen)
            _worldScreen.Refresh();
        else if (_screen == _thingsScreen)
            _thingsScreen.Refresh();
        else
            _tilesScreen.Refresh();
    }

    /// <summary>Does what a line of the mod's menu says.</summary>
    private void Choose(long line)
    {
        switch (line)
        {
            case 0:
                Leaving(() => _editor.Begin(null));
                break;
            case 1:
                Leaving(() => ChooseFile(Words.Of("open_mod"), "*.zip", saves: false, "", _editor.Begin));
                break;
            case 2:
                Open(new ExportRoomsDialog(_editor, this));
                break;
            case 3:
                ChooseFile(Words.Of("import_rooms"), "*.zip", saves: false, "", Import);
                break;
            case 4:
                SaveImage("room_image", MadeThings.IdOf(_editor.Room), () => RoomPicture.Of(_editor, _editor.Room, _editor.State));
                break;
            case 5:
                SaveImage("area_image", _editor.Area, () => RoomPicture.OfArea(_editor, _editor.Area));
                break;
            case 6:
                SaveImage("map_image", _editor.Area + "_map", () => RoomPicture.OfMap(_editor.Project, _editor.Area));
                break;
        }
    }

    /// <summary>A mod of its own that rooms are put in as they are saved for another mod, or read from as they come from one.</summary>
    internal ModProject Exchange => _exchange ??= new ModProject(_editor.Project.Definition, ProjectSettings.GlobalizePath("user://map_editor/exchange"), _editor.Project.Game.WithNothingLaid());

    /// <summary>What <see cref="Exchange"/> gives, made as it is first needed.</summary>
    private ModProject? _exchange;

    /// <summary>Takes the rooms of another mod's zip into the one open, asking first where that has some of them already.</summary>
    internal void Import(string zip)
    {
        Exchange.Begin(zip);
        if (RoomExchange.RoomsOf(Exchange).Count == 0)
        {
            Tell(Words.Of("no_rooms_in", Path.GetFileName(zip)));
            return;
        }

        IReadOnlyList<string> clashes = RoomExchange.Clashes(_editor.Project, Exchange);
        if (clashes.Count == 0)
            Take(new HashSet<string>());
        else
        {
            Open(new AskDialog(Words.Of("import_replaces", string.Join(", ", clashes.Select(Words.Named))), (Words.Of("cancel"), null), (Words.Of("keep_mine"), () => Take(clashes.ToHashSet(StringComparer.Ordinal))),
                (Words.Of("replace"), () => Take(new HashSet<string>()))));
        }

        void Take(IReadOnlySet<string> kept)
        {
            if (RoomExchange.Import(_editor.Project, Exchange, kept) is [var first, ..])
                _editor.Open(first);
        }
    }

    /// <summary>Saves a picture as a PNG.</summary>
    /// <param name="title">The name of the words for what it is of.</param>
    /// <param name="named">What it is called to begin with.</param>
    /// <param name="make">Makes the picture.</param>
    private void SaveImage(string title, string named, Func<Image> make) => ChooseFile(Words.Of(title), "*.png", saves: true, named + ".png", file =>
    {
        _editor.Project.LayMade();
        using Image picture = make();
        if (picture.SavePng(file) is var error and not Error.Ok)
            throw new IOException(Words.Of("not_saved", file, error));
    });

    /// <summary>A button that opens a tile to be drawn: one of the mod's own itself, and one of the game's as a copy.</summary>
    internal Button EditTileButton(Tile tile)
    {
        string own = _editor.OwnTileOf(tile);
        return Look.Button(Words.Of(own.Length > 0 ? "edit_tile" : "edit_tile_copy"), () => ShowTiles(makesNew: false, own.Length > 0 ? own : _editor.CopyTile(tile)));
    }

    /// <summary>Shows the items and enemies the mod makes, with one open.</summary>
    internal void ShowThings(string open)
    {
        Show(_thingsScreen);
        _thingsScreen.Open(open);
    }

    /// <summary>Shows a screen.</summary>
    private void Show(Control screen)
    {
        _screen = screen;
        Refresh();
    }

    /// <summary>Shows the room open.</summary>
    internal void ShowRoom() => Show(_roomScreen);

    /// <summary>Shows the mod's tiles.</summary>
    /// <param name="makesNew">Whether a new one is made and opened.</param>
    /// <param name="open">The path of the one to open; empty for the one open.</param>
    internal void ShowTiles(bool makesNew, string open = "")
    {
        Show(_tilesScreen);
        if (makesNew)
            _tilesScreen.Make();
        else if (open.Length > 0)
            _tilesScreen.Open(open);
    }

    /// <summary>Opens a dialog over the window.</summary>
    internal void Open(Dialog dialog)
    {
        dialog.Theme = Look.Theme;
        AddChild(dialog);
    }

    /// <summary>
    /// Opens a file of the mod's code in a window of its own, beside the editor's, to be changed there while the room is seen: what is
    /// typed is taken as the code is left and as the window is closed.
    /// </summary>
    /// <param name="file">The file's path in the mod.</param>
    internal void OpenCode(string file)
    {
        var pane = new CodePane(_editor, null);
        var ground = new PanelContainer { Theme = Look.Theme };
        ground.AddThemeStyleboxOverride("panel", Look.Box(Look.Window, null, 12, 8, 8));
        ground.SetAnchorsPreset(LayoutPreset.FullRect);
        var window = new Window { Title = file, Size = new Vector2I(760, 640), ForceNative = true, WrapControls = false };
        window.AddChild(ground.Holding(pane));
        window.CloseRequested += () =>
        {
            pane.Take();
            window.QueueFree();
        };
        AddChild(window);
        pane.Show(file);
        window.PopupCentered();
    }

    /// <summary>Tells something.</summary>
    internal void Tell(string words) => Open(new AskDialog(words));

    /// <summary>Asks before something that is hard to take back.</summary>
    internal void Ask(string words, string yes, Action does) => Open(new AskDialog(words, (Words.Of("cancel"), null), (yes, does)));

    /// <summary>Does something that may not be done with what it is given, and tells why where it is not.</summary>
    internal void Try(Action does)
    {
        try
        {
            does();
        }
        catch (Exception wrong) when (wrong is InvalidDataException or ContentException or IOException or UnauthorizedAccessException or Engine.Json.JsonReadException)
        {
            GD.PushWarning(wrong.ToString());
            Tell(wrong.Message);
        }
    }

    /// <summary>Has a file chosen in the system's own window.</summary>
    /// <param name="title">What it is for.</param>
    /// <param name="kind">The files shown, as "*.zip".</param>
    /// <param name="saves">Whether it is to be written.</param>
    /// <param name="named">What it is called to begin with, or its whole path.</param>
    /// <param name="chosen">Told the file.</param>
    internal void ChooseFile(string title, string kind, bool saves, string named, Action<string> chosen)
    {
        string folder = Path.GetDirectoryName(named) is { Length: > 0 } own ? own : OS.GetSystemDir(OS.SystemDir.Documents);
        DisplayServer.FileDialogShow(title, folder, Path.GetFileName(named), false, saves ? DisplayServer.FileDialogMode.SaveFile : DisplayServer.FileDialogMode.OpenFile, [kind],
            Callable.From((bool status, string[] files, int _) =>
            {
                if (!status || files.Length == 0)
                    return;
                string file = saves && !Path.HasExtension(files[0]) ? files[0] + kind[1..] : files[0];
                Try(() => chosen(file));
            }));
    }

    /// <summary>Turns what is marked out, or the brush, or the tile being drawn.</summary>
    internal void Spin(Spin spin)
    {
        if (_screen == _tilesScreen)
            _tilesScreen.Spin(spin);
        else if (!_editor.Spin(spin))
            _status.Text = Words.Of("cannot_turn");
    }

    /// <summary>Plays the open room in a window of its own, the mod as it is now laid over the game.</summary>
    private void Play()
    {
        if (_editor.Project.WrongIn(TriedFolder) is { } wrong)
        {
            Tell(Words.Of("does_not_play", wrong));
            return;
        }

        IReadOnlyList<string> ways = _editor.Project.WaysInto(_editor.Room, TriedFolder);
        if (ways.Count == 0)
        {
            Tell(Words.Of("no_way_in"));
            return;
        }

        // The door chosen is the one Samus comes in by.
        string[] arguments = PlayHere.Arguments(_editor.Room, TriedFolder, _editor.Door is { } door && ways.Contains(door.WayOut) ? door.WayOut : ways[0]);
        if (Game.DiskAssets.IsFolderAsked)
            arguments = [.. arguments, Game.DiskAssets.FolderArgument + Game.DiskAssets.ProjectFolder];
#if TOOLS
        // Run from its project, the program is Godot's, which is told the project first.
        arguments = ["--path", ProjectSettings.GlobalizePath("res://"), "--", .. arguments];
#endif
        using Process? playing = Process.Start(new ProcessStartInfo(OS.GetExecutablePath(), arguments) { UseShellExecute = false });
    }

    /// <summary>Asks whether to save what is not yet, and goes on once that is settled.</summary>
    private void Leaving(Action then)
    {
        if (!_editor.Project.IsUnsaved)
        {
            then();
            return;
        }

        Open(new AskDialog(Words.Of("unsaved", _editor.Project.Manifest.Name), (Words.Of("cancel"), null), (Words.Of("do_not_save"), then), (Words.Of("save_mod"), () => Open(new SaveModDialog(_editor, this)))));
    }

    /// <inheritdoc/>
    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest && _editor is not null)
            Leaving(() => GetTree().Quit());
        else if (what == NotificationWMCloseRequest)
            GetTree().Quit();
    }

    /// <inheritdoc/>
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (_editor is null || @event is not InputEventKey { Pressed: true } key || GetChildren().OfType<Dialog>().Any(dialog => !dialog.IsQueuedForDeletion()))
            return;
        if (key.CtrlPressed)
        {
            switch (key.Keycode)
            {
                case Key.Z when key.ShiftPressed:
                case Key.Y:
                    _editor.Project.Redo();
                    break;
                case Key.Z:
                    _editor.Project.Undo();
                    break;
                case Key.S:
                    // What is being typed is taken first.
                    GetViewport().GuiReleaseFocus();
                    Open(new SaveModDialog(_editor, this));
                    break;
                case Key.C when _editor.Region is not null:
                    _editor.Copy();
                    break;
                default:
                    return;
            }
        }
        else if (Enum.GetValues<Spin>().Cast<Spin?>().FirstOrDefault(spin => KeyOf(spin!.Value) == key.Keycode) is { } spin)
            Spin(spin);
        else if (_screen == _roomScreen && Enum.GetValues<Tool>().Cast<Tool?>().FirstOrDefault(tool => KeyOf(tool!.Value) == key.Keycode) is { } tool)
            _roomScreen.Take(tool);
        else if (key.Keycode == Key.F5)
        {
            GetViewport().GuiReleaseFocus();
            Play();
        }
        else if (key.Keycode == Key.Delete && _screen == _roomScreen)
            _editor.Delete();
        else if (key.Keycode == Key.Escape)
            _editor.ChooseRoom();
        else
            return;
        GetViewport().SetInputAsHandled();
    }
}
