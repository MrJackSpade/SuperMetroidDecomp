using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Saves;
using Godot;

namespace Game.Menus;

/// <summary>
/// IMPORT on the save screen (#4944): a saved game taken from a Super Metroid cartridge's kept memory, as an emulator
/// keeps it (<c>.srm</c>, <c>.sav</c>), into one of the game's saved games. The system's file chooser opens as the page is
/// come to; the page, in the look of the page of difficulties, has FILE (the chooser again), FROM (which of the file's
/// saved games, of those it holds), TO (which of the game's), IMPORT and BACK. Left and right step FROM and TO, as
/// confirm does. A TO that holds a game asks IMPORT to be pressed again before it is replaced. Beneath the rows, a few
/// lines in the small lettering say what the row the cursor is on stands for, or why a file was refused. The game taken
/// up is the cartridge's (<see cref="CartridgeSave"/>): what it carries, its progress, its maps and where it was saved;
/// the cartridge's controls and special settings it keeps with each file are not taken, the player's settings being one
/// set (#4647). IMPORT done, or BACK, goes back to the save screen.
/// </summary>
public partial class ImportSaveMode : RowsScreen
{
    /// <summary>The rows, top to bottom, each by the name of its words.</summary>
    private static readonly string[] Choices = ["import_file", "import_from", "import_to", "import_take", "menu_back"];

    /// <summary>Which of <see cref="Choices"/> each row is: FILE, FROM, TO, IMPORT and BACK.</summary>
    private const int FileRow = 0, FromRow = 1, ToRow = 2, TakeRow = 3, BackRow = 4;

    /// <summary>Where the description's first line stands, and how far apart its lines are.</summary>
    private const int DescriptionY = 124, DescriptionStep = 12;

    /// <summary>Where FROM's and TO's saved games stand.</summary>
    private const int ValueX = OptionsMenuLook.ScreenWidth - 7 * OptionsMenuLook.CellWidth;

    /// <summary>How many of the cartridge's saved games its kept memory holds, as many as the game's.</summary>
    private const int CartridgeSlots = 3;

    /// <summary>The lines now written beneath the rows, taken away as others are written.</summary>
    private readonly List<Label> _description = [];

    /// <summary>What the page is laid on; null until it is shown.</summary>
    private ScreenLayer? _layer;

    /// <summary>The look and the sounds of the options' menus, which the page shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>The save screen's data, for the letters it names the saved games by; null until the page is shown.</summary>
    private FileSelectData? _screen;

    /// <summary>The cartridge's saved games the chosen file holds, by its slot from nought; none before one is chosen.</summary>
    private SortedDictionary<int, CartridgeSave> _offered = [];

    /// <summary>The file's saved game chosen (FROM), and the game's slot it goes to (TO), both from nought.</summary>
    private int _from, _to;

    /// <summary>Whether IMPORT was pressed once for a TO that holds a game, and the next press replaces it.</summary>
    private bool _replacing;

    /// <summary>What the lines beneath say in place of the row's description, with its blanks filled; null for the row's own.</summary>
    private string? _said;

    /// <summary>The file chooser's answer, waiting for the next update: the files chosen, none where it was cancelled.</summary>
    private string[]? _chosen;

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        _screen = Session.Content.Data<FileSelectData>("menus/file_select.json");
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _layer = layer;
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("import_heading"), 0, OptionsMenuLook.ScreenWidth));
        MenuRows rows = OptionsMenuLook.Rows([.. Choices.Select((choice, row) => new MenuRows.Row(Session.Text.Get(choice), AtFoot: row == BackRow))],
            OptionsMenuLook.NameX, new MenuRows.Column(ValueX));
        layer.AddChild(rows);
        var fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(fade);
        return new Laid(rows, cursor, fade, data.MoveSound);
    }

    /// <summary>The page opens on the choice of a file.</summary>
    protected override void OnShown()
    {
        ShowValues();
        Choose();
    }

    /// <summary>The file chosen is read as the chooser gives it.</summary>
    /// <param name="input">The update's input.</param>
    protected override GameMode? BeforeRows(GameInput input)
    {
        if (_chosen is { } chosen)
        {
            _chosen = null;
            if (chosen.Length > 0)
                Read(chosen[0]);
        }

        return null;
    }

    /// <summary>What was said beneath is taken away as the cursor moves, and IMPORT is to be pressed twice again.</summary>
    protected override void OnMoved()
    {
        _said = null;
        _replacing = false;
    }

    /// <inheritdoc/>
    protected override void OnRowChosen(int row) => Describe();

    /// <summary>Left and right step FROM and TO back and on.</summary>
    /// <param name="row">The row the cursor is on.</param>
    protected override bool TakesSides(int row) => row is FromRow or ToRow;

    /// <inheritdoc/>
    protected override void TakeSide(int row, int by) => StepChoice(by);

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        Sound(Data.SelectSound);
        switch (row)
        {
            case FileRow:
                Choose();
                return this;
            case FromRow or ToRow:
                StepChoice(1);
                return this;
            case TakeRow:
                return Import();
            default:
                FadeOutTo(static () => new FileSelectMode());
                return this;
        }
    }

    /// <summary>Opens a chooser for a cartridge's kept memory (<see cref="FileChooser"/>); its answer is taken up on the next update.</summary>
    private void Choose() =>
        FileChooser.Show(this, Session.Text.Get("import_choose"), "", DisplayServer.FileDialogMode.OpenFile,
            ["*.srm", "*.sav"], (chose, files) => _chosen = chose ? files : []);

    /// <summary>
    /// Reads the file <paramref name="path"/> names as a cartridge's kept memory: the saved games it holds, by the
    /// cartridge's own rule of its checksums, are offered as FROM. A file that cannot be read, or holds none, is said so.
    /// </summary>
    /// <param name="path">What the chooser gave: a path, or on some systems an address only the engine's file access opens.</param>
    private void Read(string path)
    {
        // The chooser may name the file by an address only the engine's own file access can open.
        byte[] bytes = Godot.FileAccess.GetFileAsBytes(path);
        _offered = [];
        _replacing = false;
        if (bytes.Length == 0)
        {
            GD.PrintErr($"IMPORT: {path} cannot be read: {Godot.FileAccess.GetOpenError()}.");
            Say(Session.Text.Get("import_unreadable"));
            ShowValues();
            return;
        }

        bool refused = false;
        if (bytes.Length >= CartridgeSave.KeptBytes)
        {
            for (int slot = 0; slot < CartridgeSlots; slot++)
            {
                if (!CartridgeSave.Holds(bytes, slot))
                    continue;
                try
                {
                    _offered[slot] = CartridgeSave.OfSlot(bytes, slot, Session.Content);
                }
                catch (InvalidDataException exception)
                {
                    // A saved game the game cannot take up is not offered: the page says so, and the log why.
                    GD.PrintErr($"IMPORT: saved game {slot + 1} of {path} cannot be taken up: {exception}");
                    refused = true;
                }
            }
        }

        _from = _offered.Count > 0 ? _offered.Keys.First() : 0;
        if (refused)
        {
            Say(Session.Text.Get("import_failed"));
        }
        else if (_offered.Count == 0)
        {
            GD.PrintErr($"IMPORT: {path} ({bytes.Length} bytes) holds no saved game of Super Metroid.");
            Say(Session.Text.Get("import_not_a_save"));
        }
        else
        {
            _said = null;
        }

        ShowValues();
        Describe();
    }

    /// <summary>Steps FROM among the file's saved games, or TO among the game's, <paramref name="by"/> on, round past either end.</summary>
    /// <param name="by">1 to step on, -1 to step back.</param>
    private void StepChoice(int by)
    {
        _replacing = false;
        _said = null;
        if (Row == FromRow)
        {
            if (_offered.Count == 0)
                return;
            int[] slots = [.. _offered.Keys];
            int at = Array.IndexOf(slots, _from);
            _from = slots[(((at + by) % slots.Length) + slots.Length) % slots.Length];
        }
        else
        {
            _to = (((_to + by) % Session.Definition.SaveSlots) + Session.Definition.SaveSlots) % Session.Definition.SaveSlots;
        }

        ShowValues();
        Describe();
    }

    /// <summary>
    /// Takes FROM up into TO: where TO holds a game, only once IMPORT has been pressed again for it. Then back to the save
    /// screen, which shows the game taken up.
    /// </summary>
    private GameMode Import()
    {
        if (!_offered.TryGetValue(_from, out CartridgeSave? save))
        {
            Say(Session.Text.Get("import_file_description"));
            return this;
        }

        if (Session.Saves.Has(_to + 1) && !_replacing)
        {
            _replacing = true;
            Say(Session.Text.Get("import_confirm", ("slot", SlotName(_to))));
            return this;
        }

        Session.Saves.Write(_to + 1, save.Data);
        GD.Print($"IMPORT: the cartridge's saved game {_from + 1} taken up into saved game {_to + 1}: {save.Data.Room} at {save.Data.EntryPoint}.");
        foreach (string missing in save.NotCarried)
            GD.Print("IMPORT: not carried: " + missing);
        FadeOutTo(static () => new FileSelectMode());
        return this;
    }

    /// <summary>Goes back to the save screen.</summary>
    protected override GameMode Back()
    {
        Sound(Data.SelectSound);
        FadeOutTo(static () => new FileSelectMode());
        return this;
    }

    /// <summary>The letter the save screen names the saved game <paramref name="slot"/> (from nought) by.</summary>
    /// <param name="slot">A saved game of the game's, or of the file's, which go by the same letters.</param>
    private string SlotName(int slot) => Session.Text.Get((_screen ?? throw NotShown()).SlotNames[slot]);

    /// <summary>Writes beside FROM and TO the letters of the saved games they are on; a dash for FROM while the file holds none.</summary>
    private void ShowValues()
    {
        MenuRows rows = Rows;
        rows.Show(FromRow, _offered.Count > 0 ? SlotName(_from) : "-");
        rows.Show(ToRow, SlotName(_to));
    }

    /// <summary>Has the lines beneath the rows say <paramref name="words"/>, its blanks filled, in place of the row's description.</summary>
    /// <param name="words">In the player's language, a line apiece, until the cursor moves or a choice is stepped.</param>
    private void Say(string words)
    {
        _said = words;
        Describe();
    }

    /// <summary>The row's description: what FILE is for, the file's saved game FROM names, or what TO holds; on IMPORT and BACK, none.</summary>
    private string? Description() => Row switch
    {
        FileRow => Session.Text.Get("import_file_description"),
        FromRow when _offered.TryGetValue(_from, out CartridgeSave? save) => Session.Text.Get("import_from_description",
            ("slot", SlotName(_from)), ("time", Played(save.Data.PlayUpdates)), ("energy", $"{save.Data.Amounts.GetValueOrDefault(Game.Data.Amounts.Energy)}")),
        FromRow => Session.Text.Get("import_file_description"),
        ToRow => Session.Text.Get(Session.Saves.Has(_to + 1) ? "import_to_held" : "import_to_empty", ("slot", SlotName(_to))),
        _ => null,
    };

    /// <summary>The time played, as hours and minutes, the cartridge's sixty updates a second.</summary>
    /// <param name="updates">How long the saved game has been played, in updates.</param>
    private static string Played(long updates)
    {
        long minutes = updates / (60 * 60);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    /// <summary>Writes beneath the rows what is said, or the row's description.</summary>
    private void Describe()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Label line in _description)
            line.QueueFree();
        _description.Clear();
        if ((_said ?? Description()) is not { } words)
            return;
        string[] lines = words.Split('\n');
        for (int at = 0; at < lines.Length; at++)
        {
            int x = (OptionsMenuLook.ScreenWidth - lines[at].Length * OptionsMenuLook.CellWidth) / 2;
            Label line = OptionsMenuLook.Words($"Description{at}", lines[at], OptionsMenuLook.Lettering.Small, x, DescriptionY + at * DescriptionStep);
            layer.AddChild(line);
            _description.Add(line);
        }
    }

    /// <summary>The look and the sounds of the options' menus, as read when the page was laid out.</summary>
    private OptionsMenuData Data => _data ?? throw NotShown();

    /// <summary>The error of using the page before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The page of IMPORT has not been shown.");
}
