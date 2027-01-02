using Godot;

namespace MapEditor;

/// <summary>Makes a new area.</summary>
internal sealed partial class NewAreaDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public NewAreaDialog()
    {
    }

    /// <summary>The dialog of an editor's window. The map's pictures are those of the area shown.</summary>
    public NewAreaDialog(Editor editor)
        : base(Words.Of("new_area"), 420)
    {
        var name = new LineEdit();
        Body.AddChild(Look.Named(Words.Of("name"), name));
        Ends(Words.Of("create"), () => Tries(() =>
        {
            string made = "";
            editor.Project.Edit(state => NewArea.Make(editor.Project, state, name.Text, editor.Area, out made));
            Close();
            editor.OpenArea(made);
        }));
        Ready += name.GrabFocus;
    }
}

/// <summary>Makes a new item, or a new enemy, of one of the game's.</summary>
internal sealed partial class NewThingDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public NewThingDialog()
    {
    }

    /// <summary>The dialog of an editor's window.</summary>
    /// <param name="editor">What the window shares.</param>
    /// <param name="window">The window.</param>
    /// <param name="folder">Whether it is an item or an enemy, by its folder.</param>
    public NewThingDialog(Editor editor, EditorWindow window, string folder)
        : base(Words.Of(folder == MadeThings.Items ? "new_item" : "new_enemy"), 420)
    {
        ModProject project = editor.Project;
        IReadOnlyList<string> all = MadeThings.ToMakeFrom(project, folder);
        var name = new LineEdit();
        OptionButton from = Look.List(all.Select(Words.Named), 0, _ => { });
        Body.Holding(Look.Named(Words.Of("name"), name), Look.Named(Words.Of("made_from"), from));
        Ends(Words.Of("create"), () => Tries(() =>
        {
            string made = "";
            project.Edit(state => MadeThings.Make(project, state, folder, name.Text, all[from.Selected], out made));
            Close();
            window.ShowThings(made);
        }));
        Ready += name.GrabFocus;
    }
}

/// <summary>Saves tiles as a pattern.</summary>
internal sealed partial class SavePatternDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public SavePatternDialog()
    {
    }

    /// <summary>The dialog for some tiles.</summary>
    public SavePatternDialog(Editor editor, Stamp stamp)
        : base(Words.Of("save_pattern"), 420)
    {
        var name = new LineEdit();
        Body.AddChild(Look.Named(Words.Of("name"), name));
        Ends(Words.Of("save"), () => Tries(() =>
        {
            Pattern saved = editor.Patterns.Save(editor.Project, name.Text, stamp);
            Close();
            (editor.Brush, editor.Tool) = (saved.Stamp, Tool.Pencil);
            editor.ChooseRoom();
        }));
        Ready += name.GrabFocus;
    }
}

/// <summary>Adds a state to a room, a copy of the one shown, asked before the others.</summary>
internal sealed partial class NewStateDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public NewStateDialog()
    {
    }

    /// <summary>The dialog for a room and the state it copies.</summary>
    public NewStateDialog(Editor editor, string room, string copyOf)
        : base(Words.Of("add_state"), 420)
    {
        var name = new LineEdit();
        Body.AddChild(Look.Named(Words.Of("name"), name));
        Ends(Words.Of("add_state"), () => Tries(() =>
        {
            string added = "";
            editor.Project.Edit(state => RoomStates.Added(editor.Project, state, room, name.Text, copyOf, new Engine.Json.JsonObject().Add("fact_recorded", new Engine.Json.JsonText("")), out added));
            Close();
            editor.ShowState(added);
        }));
        Ready += name.GrabFocus;
    }
}

/// <summary>Chooses the rooms to save for another mod.</summary>
internal sealed partial class ExportRoomsDialog : Dialog
{
    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public ExportRoomsDialog()
    {
    }

    /// <summary>The dialog of an editor's window.</summary>
    public ExportRoomsDialog(Editor editor, EditorWindow window)
        : base(Words.Of("export_rooms"), 520)
    {
        ModProject project = editor.Project;
        IReadOnlyList<string> rooms = RoomExchange.RoomsOf(project);
        VBoxContainer list = new VBoxContainer().Wide();
        CheckBox[] ticks = [.. rooms.Select(room => Look.Tick($"{Words.Named(room)}  ({Words.Named(project.Room(room).Text("area"))})", room == editor.Room, _ => { }))];
        list.Holding(ticks);
        if (rooms.Count == 0)
            list.AddChild(Look.Label(Words.Of("no_rooms_changed"), Look.Quiet));
        var holds = new PanelContainer { CustomMinimumSize = new Vector2(0, 320) };
        holds.AddThemeStyleboxOverride("panel", Look.Box(Look.Field, Look.Line, 12, 8));
        Button all = Look.Button(Words.Of("choose_all"), () =>
        {
            bool on = ticks.Any(tick => !tick.ButtonPressed);
            foreach (CheckBox tick in ticks)
                tick.ButtonPressed = on;
        });
        all.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        Body.Holding(holds.Holding(Look.Scrolled(list)), all);
        Ends(Words.Of("export"), () => Tries(() =>
        {
            string[] chosen = [.. rooms.Where((_, at) => ticks[at].ButtonPressed)];
            if (chosen.Length == 0)
                throw new InvalidDataException(Words.Of("choose_rooms"));
            RoomExchange.Export(project, window.Exchange, chosen);
            if (window.Exchange.WrongIn(EditorWindow.TriedFolder) is { } fault)
                throw new InvalidDataException(Words.Of("does_not_play", fault));
            window.ChooseFile(Words.Of("export_rooms"), "*.zip", saves: true, $"{(chosen.Length == 1 ? MadeThings.IdOf(chosen[0]) : project.Manifest.Id + "_rooms")}.zip", zip =>
            {
                window.Exchange.SaveTo(zip);
                Close();
            });
        }));
    }
}
