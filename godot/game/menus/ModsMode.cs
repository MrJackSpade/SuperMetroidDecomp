using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Game.Sprites;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page of mods (#4860), MODS on the title's own menu, in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>). It lists the mods installed (<see cref="InstalledMods"/>) in the player's order, each
/// switched ON or OFF, and below them IMPORT, FROM GITHUB and BACK:
/// <list type="bullet">
/// <item>IMPORT opens the system's file chooser for a mod's archive (a zip) to install, or a SpriteSomething sprite sheet
/// (a PNG), which is made into a sprite set and installed as a mod of its own.</item>
/// <item>FROM GITHUB asks for a GitHub repository, <c>owner/repository</c>, and installs the mod its newest release
/// carries: the release's one zip, checked against the SHA-256 GitHub publishes for it.</item>
/// </list>
/// A mod chosen opens its own rows: ENABLED, MOVE UP and MOVE DOWN in the order, UPDATE from the repository its manifest
/// names (where it names one) to the newest release there, UNINSTALL, and BACK. Beneath the rows, a line or two say what
/// the mod the cursor is on is, what is under way, and what came of it; a failure says why and leaves what was installed
/// as it was. Whatever changes the mods lays them again over the assets at once (<see cref="ShownSettings.Apply"/>).
/// Nothing is downloaded but as the player asks. Cancel, or BACK, goes back; from the list, to the title at its rest. The
/// pointer marks the row it moves onto and chooses the one it presses (#4627), and a tap flashes what it takes (#4838).
/// </summary>
public partial class ModsMode : GameMode
{
    /// <summary>Where the values stand across, where the rows end, and where the lines beneath them stand and how far apart.</summary>
    private const int ValueX = 200, RowsBottom = 184, LinesY = 192, LineStep = 10;

    /// <summary>How many characters of the small lettering fit across the screen, and of a mod's name before its value.</summary>
    private const int LineLetters = OptionsMenuLook.ScreenWidth / OptionsMenuLook.CellWidth, NameLetters = (ValueX - OptionsMenuLook.NameX) / OptionsMenuLook.CellWidth - 1;

    /// <summary>What a row does.</summary>
    private enum Act
    {
        OpenMod,
        Import,
        FromGitHub,
        Back,
        Switch,
        MoveUp,
        MoveDown,
        Update,
        Uninstall,
    }

    /// <summary>A row: what it does, and on the list, the mod it opens.</summary>
    private readonly record struct Row(Act Act, string? Mod = null);

    private OptionsMenuData? _data;
    private ScreenLayer? _layer;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private Control? _heading;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private readonly TapTake _tapTake = new();
    private readonly List<Label> _lines = [];

    /// <summary>The rows shown, and the one the cursor is on.</summary>
    private Row[] _shown = [];
    private int _row;

    /// <summary>The mod whose rows are shown; null while the list is.</summary>
    private string? _mod;

    /// <summary>What was last done, said beneath the rows until the cursor moves; null for what the cursor's row is.</summary>
    private string? _said;

    /// <summary>The work under way (an install, a download), whose end says what came of it; null while none is.</summary>
    private Task<string>? _work;

    /// <summary>Where the repository is typed, while FROM GITHUB asks for one.</summary>
    private LineEdit? _entry;

    private InstalledMods Mods => Session.Mods;

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        ShowRows(0);
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(_fade.Levels);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        ScreenFade fade = _fade ?? throw NotShown();
        if (!fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then();
        }

        // While work is under way, or a repository is typed, the page waits for it.
        if (_work is { } work)
        {
            if (work.IsCompleted)
                Finish(work);
            return this;
        }

        if (_entry is not null)
            return this;
        if (input.AsksBack)
            return GoBack();

        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => (_rows ?? throw NotShown()).Flash(_row));
        int move = input.WasAsked(GameAction.MenuUp) ? _shown.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % _shown.Length);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        Sound(menu => menu.SelectSound);
        Take(_shown[_row]);
        return this;
    }

    /// <summary>Does what <paramref name="row"/> does.</summary>
    private void Take(Row row)
    {
        switch (row.Act)
        {
            case Act.OpenMod:
                _mod = row.Mod;
                _said = null;
                ShowRows(0);
                return;
            case Act.Back:
                GoBack();
                return;
            case Act.Import:
                ChooseFile();
                return;
            case Act.FromGitHub:
                AskRepository();
                return;
            case Act.Switch:
                InstalledMod shown = Mods.Find(ModShown());
                Mods.Switch(shown.Id, !shown.On);
                Changed(null);
                return;
            case Act.MoveUp:
            case Act.MoveDown:
                Mods.Move(ModShown(), row.Act == Act.MoveUp ? -1 : 1);
                Changed(null);
                return;
            case Act.Update:
                InstalledMod updated = Mods.Find(ModShown());
                Begin(InstallFromGitHub(updated.Manifest.Source ?? throw new InvalidOperationException("UPDATE is offered for a mod with no source."), updated.Release));
                return;
            case Act.Uninstall:
                InstalledMod gone = Mods.Find(ModShown());
                Mods.Uninstall(gone.Id);
                _mod = null;
                Changed(Session.Text.Get("mods_uninstalled", ("name", NameOf(gone))));
                return;
        }
    }

    /// <summary>Goes back: from a mod's rows to the list, the cursor on it; from the list to the title at its rest.</summary>
    private ModsMode GoBack()
    {
        Sound(menu => menu.SelectSound);
        if (_mod is { } mod)
        {
            _mod = null;
            _said = null;
            ShowRows(Math.Max(0, Array.FindIndex(ListRows(), row => row.Mod == mod)));
            return this;
        }

        ScreenFade fade = _fade ?? throw NotShown();
        fade.FadeOut(fade.Levels);
        _afterFade = static () => new TitleMode(TitleMode.Beginning.FromMods);
        return this;
    }

    /// <summary>Lays the mods again over the assets, as they now are, and shows the rows again, saying <paramref name="said"/>.</summary>
    private void Changed(string? said)
    {
        ShownSettings.Apply(Session);
        _said = said;
        ShowRows(_mod is null ? Math.Min(_row, ListRows().Length - 1) : _row);
    }

    /// <summary>Opens the system's file chooser for a mod's archive or a sprite sheet to install.</summary>
    private void ChooseFile()
    {
        Error shown = DisplayServer.FileDialogShow(Session.Text.Get("mods_choose"), "", "", false, DisplayServer.FileDialogMode.OpenFile,
            ["*.zip", "*.png"], Callable.From<bool, string[], int>(FileChosen));
        if (shown != Error.Ok)
            Say(Session.Text.Get("menu_chooser_failed", ("error", $"{shown}")));
    }

    /// <summary>Installs the file the player chose, apart from play: an archive as it is, a sprite sheet as the sprite set it makes.</summary>
    private void FileChosen(bool chose, string[] files, int filter)
    {
        if (!chose || files.Length == 0)
            return;

        // The chooser may name the file by an address only the engine's own file access can open, so it is read here.
        byte[] bytes = Godot.FileAccess.GetFileAsBytes(files[0]);
        if (bytes.Length == 0)
        {
            Say(Session.Text.Get("mods_file_unreadable", ("error", $"{Godot.FileAccess.GetOpenError()}")));
            return;
        }

        if (files[0].EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            Rebirth.Values.ModManifestData manifest = SpriteManifest(files[0]);
            Begin(Task.Run(() => Installed(Mods.InstallMade(manifest, folder => SamusSpriteImport.Make(bytes, ContentLibrary.ForProject(), folder)))));
        }
        else
            Begin(Task.Run(() => Installed(Mods.Install(bytes, release: null))));
    }

    /// <summary>
    /// The manifest of the sprite set made from the sheet at <paramref name="file"/>: named for the sheet, its id the sheet's
    /// name in lower case with whatever an id cannot hold made '-', after "sprite-".
    /// </summary>
    private static Rebirth.Values.ModManifestData SpriteManifest(string file)
    {
        string name = Path.GetFileNameWithoutExtension(Uri.UnescapeDataString(file[(file.LastIndexOfAny(['/', '\\']) + 1)..]));
        string id = new([.. name.ToLowerInvariant().Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '-')]);
        return new Rebirth.Values.ModManifestData { Id = $"sprite-{id}", Name = name, Version = "1" };
    }

    /// <summary>Shows where the repository is typed, beneath the rows; typed and entered, its mod is installed, and cancel puts it away.</summary>
    private void AskRepository()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        Say(Session.Text.Get("mods_repository"));
        LineEdit entry = _entry = OptionsMenuLook.Entry("Repository", OptionsMenuLook.NameX, LinesY + LineStep, OptionsMenuLook.ScreenWidth - 2 * OptionsMenuLook.NameX);
        entry.TextSubmitted += typed =>
        {
            PutEntryAway();
            Begin(InstallFromGitHub(RepositoryOf(typed), installed: null));
        };
        entry.GuiInput += pressed =>
        {
            if (pressed.IsActionPressed("ui_cancel"))
            {
                PutEntryAway();
                ShowLines();
            }
        };
        layer.AddChild(entry);
        entry.GrabFocus();
    }

    private void PutEntryAway()
    {
        _entry?.QueueFree();
        _entry = null;
    }

    /// <summary>The repository <paramref name="typed"/> names: <c>owner/repository</c>, or GitHub's address of one.</summary>
    private static string RepositoryOf(string typed)
    {
        string repository = typed.Trim();
        foreach (string start in (string[])["https://github.com/", "http://github.com/", "github.com/"])
        {
            if (repository.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                repository = repository[start.Length..];
        }

        return repository.TrimEnd('/');
    }

    /// <summary>
    /// Installs the mod the newest release of <paramref name="repository"/> carries (<see cref="ModRelease.InstallNewest"/>),
    /// saying what came of it: the mod installed, or that the release installed is the newest.
    /// </summary>
    private async Task<string> InstallFromGitHub(string repository, string? installed) =>
        await ModRelease.InstallNewest(Mods, repository, installed, GetTree()) is { } mod ? Installed(mod) : Session.Text.Get("mods_up_to_date");

    /// <summary>What is said of a mod installed.</summary>
    private string Installed(InstalledMod mod) => Session.Text.Get("mods_installed", ("name", NameOf(mod)), ("version", mod.Manifest.Version.ToUpperInvariant()));

    /// <summary>Begins <paramref name="work"/>, saying so until it ends.</summary>
    private void Begin(Task<string> work)
    {
        _work = work;
        Say(Session.Text.Get("mods_working"));
    }

    /// <summary>Says what came of the work that ended, laying the mods again; a failure is said and written to the log in full.</summary>
    private void Finish(Task<string> work)
    {
        _work = null;
        if (work.Exception is { } failed)
        {
            Exception why = failed.InnerException ?? failed;
            GD.PushError($"The mod could not be installed: {why}");
            Changed(Session.Text.Get("mods_failed", ("why", why.Message.ToUpperInvariant())));
            return;
        }

        Changed(work.Result);
    }

    /// <summary>The id of the mod whose rows are shown.</summary>
    private string ModShown() => _mod ?? throw new InvalidOperationException("No mod's rows are shown.");

    /// <summary>The list's rows: each mod, then IMPORT, FROM GITHUB and BACK.</summary>
    private Row[] ListRows() => [.. Mods.All.Select(mod => new Row(Act.OpenMod, mod.Id)), new(Act.Import), new(Act.FromGitHub), new(Act.Back)];

    /// <summary>A mod's rows; UPDATE only where its manifest names a repository to update from.</summary>
    private static Row[] ModRows(InstalledMod mod) =>
        [new(Act.Switch), new(Act.MoveUp), new(Act.MoveDown), .. mod.Manifest.Source is null ? Array.Empty<Row>() : [new(Act.Update)], new(Act.Uninstall), new(Act.Back)];

    /// <summary>Lays the rows of the list, or of the mod shown, the cursor on <paramref name="row"/>, under their heading.</summary>
    private void ShowRows(int row)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        OptionsMenuData data = _data ?? throw NotShown();
        InstalledMod? mod = _mod is { } id ? Mods.Find(id) : null;
        _shown = mod is null ? ListRows() : ModRows(mod);
        _heading?.QueueFree();
        _heading = OptionsMenuLook.Heading(Session, data, mod is null ? Session.Text.Get("mods_heading") : NameOf(mod), 0, OptionsMenuLook.ScreenWidth);
        layer.AddChild(_heading);
        _rows?.QueueFree();
        _rows = new MenuRows([.. _shown.Select(each => new MenuRows.Row(RowWords(each)))], OptionsMenuLook.NameX, new MenuRows.Column(ValueX), bottom: RowsBottom);
        layer.AddChild(_rows);
        for (int at = 0; at < _shown.Length; at++)
        {
            if (ValueOf(_shown[at]) is { } value)
                _rows.Show(at, value);
        }

        _row = Math.Clamp(row, 0, _shown.Length - 1);
        PlaceCursor();
    }

    /// <summary>The words a row is named by.</summary>
    private string RowWords(Row row) => row.Act switch
    {
        Act.OpenMod => Fitted(NameOf(Mods.Find(row.Mod ?? throw new InvalidOperationException("A mod's row names no mod."))), NameLetters),
        Act.Import => Session.Text.Get("mods_import"),
        Act.FromGitHub => Session.Text.Get("mods_from_github"),
        Act.Back => Session.Text.Get("menu_back"),
        Act.Switch => Session.Text.Get("mods_enabled"),
        Act.MoveUp => Session.Text.Get("mods_move_up"),
        Act.MoveDown => Session.Text.Get("mods_move_down"),
        Act.Update => Session.Text.Get("mods_update"),
        _ => Session.Text.Get("mods_uninstall"),
    };

    /// <summary>What a row shows beside its name: whether a mod is switched on; nothing for the rest.</summary>
    private string? ValueOf(Row row) => row.Act switch
    {
        Act.OpenMod => OnOff(Mods.Find(row.Mod ?? throw new InvalidOperationException("A mod's row names no mod.")).On),
        Act.Switch => OnOff(Mods.Find(ModShown()).On),
        _ => null,
    };

    private string OnOff(bool on) => Session.Text.Get(on ? "menu_on" : "menu_off");

    /// <summary>A mod's name as the page shows it, in capitals, as the lettering draws them.</summary>
    private static string NameOf(InstalledMod mod) => mod.Manifest.Name.ToUpperInvariant();

    /// <summary>As much of <paramref name="words"/> as <paramref name="letters"/> characters hold.</summary>
    private static string Fitted(string words, int letters) => words.Length <= letters ? words : words[..letters];

    /// <summary>Moves the cursor onto <paramref name="row"/>, with the sound of it moving; what was said goes.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        _said = null;
        Sound(menu => menu.MoveSound);
        PlaceCursor();
    }

    private void PlaceCursor()
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = (_rows ?? throw NotShown()).Choose(_row);
        cursor.ShowPlace();
        ShowLines();
    }

    /// <summary>Says <paramref name="said"/> beneath the rows.</summary>
    private void Say(string said)
    {
        _said = said;
        ShowLines();
    }

    /// <summary>
    /// Writes beneath the rows what was last said, or else what the cursor's row is: a mod's version and maker, and that it
    /// changes play, which TAS SYNC sets aside; on the list with none installed, that none are.
    /// </summary>
    private void ShowLines()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Label line in _lines)
            line.QueueFree();
        _lines.Clear();
        string? words = _said;
        string? described = _shown[_row] is { Act: Act.OpenMod, Mod: { } listed } ? listed : _mod;
        if (words is null && described is { } id)
        {
            InstalledMod mod = Mods.Find(id);
            string about = Session.Text.Get("mods_version", ("version", mod.Manifest.Version.ToUpperInvariant()));
            if (mod.Manifest.Author.Length > 0)
                about += " " + Session.Text.Get("mods_author", ("author", mod.Manifest.Author.ToUpperInvariant()));
            words = mod.ChangesPlay ? $"{about} {Session.Text.Get("mods_changes_play")}" : about;
        }
        else if (words is null && _mod is null && Mods.All.Count == 0)
            words = Session.Text.Get("mods_none");

        if (words is null)
            return;
        IReadOnlyList<string> lines = OptionsMenuLook.Wrapped(words, LineLetters);
        for (int at = 0; at < Math.Min(lines.Count, 2); at++)
        {
            string text = Fitted(lines[at], LineLetters);
            int x = (OptionsMenuLook.ScreenWidth - text.Length * OptionsMenuLook.CellWidth) / 2;
            Label line = OptionsMenuLook.Words($"Line{at}", text, OptionsMenuLook.Lettering.Small, x, LinesY + at * LineStep);
            layer.AddChild(line);
            _lines.Add(line);
        }
    }

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page of mods has not been shown.");
}
