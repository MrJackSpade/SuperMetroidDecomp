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
/// The page of mods (#4860), MODS on the title's own menu, a mod manager in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>): INSTALLED, BROWSE, IMPORT and BACK.
/// <list type="bullet">
/// <item>INSTALLED lists the mods installed (<see cref="InstalledMods"/>) in the player's order, each switched ON or OFF.
/// A mod chosen shows its details, and rows to switch it, to switch each of its options (#4859), named as the mod names
/// them, what each does said beneath while the cursor is on it, to move it in the order, update it from the repository
/// it came from, and uninstall it.</item>
/// <item>BROWSE lists the mods the repositories offer the running game (<see cref="ModRepository"/>): the project's own,
/// always, and those the player added. SEARCH narrows the list to the mods whose name, maker, id or description holds what
/// is typed, and REPOSITORIES adds and removes the player's. A mod chosen shows its details, and INSTALL, UPDATE where a
/// newer version than the one installed is offered, and UNINSTALL.</item>
/// <item>IMPORT opens the system's file chooser for a mod's archive (a zip) made for the running game, or a SpriteSomething
/// sprite sheet (a PNG), which is made into a sprite set and installed as a mod of its own.</item>
/// </list>
/// Beneath the rows, a line or two say what the row the cursor is on is, what is under way, and what came of it; a failure
/// says why and leaves what was installed as it was. Whatever changes the mods lays them again over the assets at once
/// (<see cref="ShownSettings.Apply"/>). Nothing is downloaded but as the player asks: a repository is read as BROWSE opens.
/// Cancel, or BACK, goes back a page; from the first, to the title at its rest. The pointer marks the row it moves onto and
/// chooses the one it presses (#4627), and a tap flashes what it takes (#4838).
/// </summary>
public partial class ModsMode : GameMode
{
    /// <summary>Where the values stand across, where the rows end, and where the lines beneath them stand and how far apart.</summary>
    private const int ValueX = 200, RowsBottom = 184, LinesY = 192, LineStep = 10;

    /// <summary>Where a mod's details stand, how many lines of them, and where the rows under them begin.</summary>
    private const int DetailsX = 8, DetailsY = MenuRows.PageFirstRowY, DetailLines = 6, DetailRowsY = DetailsY + DetailLines * LineStep + 4;

    /// <summary>
    /// How many characters fit: of the small lettering across the screen, and of its details; of a row's name before its
    /// value, and of one with none; and of a heading.
    /// </summary>
    private const int LineLetters = OptionsMenuLook.ScreenWidth / OptionsMenuLook.CellWidth, DetailLetters = LineLetters - 2 * DetailsX / OptionsMenuLook.CellWidth,
        NameLetters = (ValueX - OptionsMenuLook.NameX) / OptionsMenuLook.CellWidth - 1, WideLetters = (OptionsMenuLook.ScreenWidth - OptionsMenuLook.NameX) / OptionsMenuLook.CellWidth - 1,
        HeadingLetters = LineLetters - 4;

    /// <summary>The pages.</summary>
    private enum Page
    {
        Top,
        Installed,
        InstalledMod,
        Browse,
        Offered,
        Repositories,
        Repository,
    }

    /// <summary>What a row does.</summary>
    private enum Act
    {
        Installed,
        Browse,
        Import,
        Back,
        OpenInstalled,
        Switch,
        SwitchOption,
        MoveUp,
        MoveDown,
        Update,
        Uninstall,
        Search,
        Repositories,
        OpenOffered,
        Install,
        OpenRepository,
        AddRepository,
        RemoveRepository,
    }

    /// <summary>A row: what it does, and what it names: a mod installed, an option of the mod shown, a mod offered, or a repository.</summary>
    private readonly record struct Row(Act Act, string? Key = null);

    private OptionsMenuData? _data;
    private ScreenLayer? _layer;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private Control? _heading;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private readonly TapTake _tapTake = new();
    private readonly List<Label> _lines = [];
    private readonly List<Label> _details = [];

    /// <summary>The page shown, what it is of (a mod installed's id, a mod offered's key, a repository), its rows, and the one the cursor is on.</summary>
    private Page _page;
    private string? _key;
    private Row[] _shown = [];
    private int _row;

    /// <summary>The version of the game running; null for a developer's build, which every mod is made for.</summary>
    private NuGetVersion? _running;

    /// <summary>The mods the repositories offer, once read; null until BROWSE reads them, and again when the repositories change.</summary>
    private IReadOnlyList<RepositoryMod>? _offered;

    /// <summary>What BROWSE is narrowed to; empty for every mod.</summary>
    private string _search = "";

    /// <summary>What was last done, said beneath the rows until the cursor moves; null for what the cursor's row is.</summary>
    private string? _said;

    /// <summary>The work under way (an install, a download), whose end gives what the page does with what came of it; null while none is.</summary>
    private Task<Action>? _work;

    /// <summary>Where words are typed, while a repository or a search is asked for.</summary>
    private LineEdit? _entry;

    private InstalledMods Mods => Session.Mods;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _running = NuGetVersion.Running();
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        Open(Page.Top, null, 0);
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

        // While work is under way, or words are typed, the page waits for it.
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
            case Act.Installed:
                Open(Page.Installed, null, 0);
                return;
            case Act.Browse:
                Open(Page.Browse, null, 0);
                if (_offered is null)
                    Begin(Browse());
                return;
            case Act.Import:
                ChooseFile();
                return;
            case Act.Back:
                GoBack();
                return;
            case Act.OpenInstalled:
                Open(Page.InstalledMod, row.Key, 0);
                return;
            case Act.Switch:
                InstalledMod shown = Mods.Find(KeyShown());
                Mods.Switch(shown.Id, !shown.On);
                Changed(null);
                return;
            case Act.SwitchOption:
                Mods.SwitchOption(KeyShown(), Key(row), !OptionOf(row).On);
                Changed(null);
                return;
            case Act.MoveUp:
            case Act.MoveDown:
                Mods.Move(KeyShown(), row.Act == Act.MoveUp ? -1 : 1);
                Changed(null);
                return;
            case Act.Update when _page == Page.InstalledMod:
                InstalledMod updated = Mods.Find(KeyShown());
                Begin(Then(ModRepository.Update(Mods, updated, _running, GetTree()), mod => Changed(mod is null ? Session.Text.Get("mods_up_to_date") : Installed(mod))));
                return;
            case Act.Update:
            case Act.Install:
                Begin(Then(ModRepository.Install(Mods, OfferedShown(), GetTree()), mod => Changed(Installed(mod))));
                return;
            case Act.Uninstall:
                string id = _page == Page.InstalledMod ? KeyShown() : OfferedShown().Id;
                string name = NameOf(Mods.Find(id).Manifest);
                Mods.Uninstall(id);
                if (_page == Page.InstalledMod)
                    _page = Page.Installed;
                Changed(Session.Text.Get("mods_uninstalled", ("name", name)));
                return;
            case Act.Search:
                Ask("Search", Session.Text.Get("mods_search_prompt"), _search, typed =>
                {
                    _search = typed.Trim();
                    Open(Page.Browse, null, 0);
                });
                return;
            case Act.Repositories:
                Open(Page.Repositories, null, 0);
                return;
            case Act.OpenOffered:
                Open(Page.Offered, row.Key, 0);
                return;
            case Act.OpenRepository:
                Open(Page.Repository, row.Key, 0);
                return;
            case Act.AddRepository:
                Ask("Repository", Session.Text.Get("mods_repository"), "", typed => Begin(AddRepository(RepositoryOf(typed))));
                return;
            case Act.RemoveRepository:
                string removed = KeyShown();
                Mods.RemoveSource(removed);
                _offered = null;
                _page = Page.Repositories;
                Changed(Session.Text.Get("mods_removed", ("repository", removed.ToUpperInvariant())));
                return;
        }
    }

    /// <summary>Goes back a page, the cursor on what it came from; from the first page, to the title at its rest.</summary>
    private ModsMode GoBack()
    {
        Sound(menu => menu.SelectSound);
        string? from = _key;
        Row[] Rows(Page page) => RowsOf(page, null);
        int At(Page page, Func<Row, bool> came) => Math.Max(0, Array.FindIndex(Rows(page), row => came(row)));
        switch (_page)
        {
            case Page.Top:
                ScreenFade fade = _fade ?? throw NotShown();
                fade.FadeOut(fade.Levels);
                _afterFade = static () => new TitleMode(TitleMode.Beginning.FromMods);
                return this;
            case Page.Installed:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Installed));
                return this;
            case Page.InstalledMod:
                Open(Page.Installed, null, At(Page.Installed, row => row.Key == from));
                return this;
            case Page.Browse:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Browse));
                return this;
            case Page.Offered:
                Open(Page.Browse, null, At(Page.Browse, row => row.Key == from));
                return this;
            case Page.Repositories:
                Open(Page.Browse, null, At(Page.Browse, row => row.Act == Act.Repositories));
                if (_offered is null)
                    Begin(Browse());
                return this;
            default:
                Open(Page.Repositories, null, At(Page.Repositories, row => row.Key == from));
                return this;
        }
    }

    /// <summary>Shows <paramref name="page"/>, of <paramref name="key"/>, the cursor on <paramref name="row"/>; what was said goes.</summary>
    private void Open(Page page, string? key, int row)
    {
        (_page, _key, _said) = (page, key, null);
        ShowRows(row);
    }

    /// <summary>Lays the mods again over the assets, as they now are, and shows the page again, saying <paramref name="said"/>.</summary>
    private void Changed(string? said)
    {
        ShownSettings.Apply(Session);
        _said = said;
        ShowRows(_row);
    }

    /// <summary>Reads the mods every repository offers: the project's, then the player's, in the order they were added.</summary>
    private async Task<Action> Browse()
    {
        var offered = new List<RepositoryMod>();
        foreach (string repository in Repositories())
            offered.AddRange((await ModRepository.List(repository, _running, GetTree())).Mods);
        return () =>
        {
            _offered = offered;
            _said = null;
            ShowRows(_row);
        };
    }

    /// <summary>Reads <paramref name="repository"/>, and adds it, as GitHub writes its name, to the places mods are found in.</summary>
    private async Task<Action> AddRepository(string repository)
    {
        (string found, _) = await ModRepository.List(repository, _running, GetTree());
        return () =>
        {
            if (!Repositories().Contains(found, StringComparer.OrdinalIgnoreCase))
                Mods.AddSource(found);
            _offered = null;
            Changed(Session.Text.Get("mods_added", ("repository", found.ToUpperInvariant())));
        };
    }

    /// <summary>The repositories mods are found in: the project's, always, then the player's.</summary>
    private IEnumerable<string> Repositories() => [GitHub.Project, .. Mods.Sources];

    /// <summary>Work that ends by doing <paramref name="then"/> with what <paramref name="work"/> gives.</summary>
    private static async Task<Action> Then<T>(Task<T> work, Action<T> then)
    {
        T done = await work;
        return () => then(done);
    }

    /// <summary>Opens the system's file chooser for a mod's archive or a sprite sheet to install.</summary>
    private void ChooseFile()
    {
        Error shown = DisplayServer.FileDialogShow(Session.Text.Get("mods_choose"), "", "", false, DisplayServer.FileDialogMode.OpenFile,
            ["*.zip", "*.png"], Callable.From<bool, string[], int>(FileChosen));
        if (shown != Error.Ok)
            Say(Session.Text.Get("menu_chooser_failed", ("error", $"{shown}")));
    }

    /// <summary>
    /// Installs the file the player chose, apart from play: an archive as it is, where it is made for the running game; a
    /// sprite sheet as the sprite set it makes.
    /// </summary>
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

        NuGetVersion? running = _running;
        if (files[0].EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            string manifest = SpriteManifest(files[0]).Serialize();
            Begin(Then(Task.Run(() => Mods.Install(folder =>
            {
                SamusSpriteImport.Make(bytes, ContentLibrary.ForProject(), folder);
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), manifest);
            })), mod => Changed(Installed(mod))));
        }
        else
        {
            Begin(Then(Task.Run(() => Mods.Install(folder =>
            {
                InstalledMods.Unpack(bytes, folder);
                MadeFor(InstalledMods.ManifestOf(File.ReadAllText(Path.Combine(folder, InstalledMods.ManifestFile))), running);
            })), mod => Changed(Installed(mod))));
        }
    }

    /// <summary>
    /// Checks that the mod <paramref name="manifest"/> describes gives its version as NuGet writes one, and is made for a
    /// game of version <paramref name="running"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">Its version is not a version, its game versions are not a range, or they do not take that version in.</exception>
    private static void MadeFor(Rebirth.Values.ModManifestData manifest, NuGetVersion? running)
    {
        VersionRange range;
        try
        {
            NuGetVersion.Parse(manifest.Version);
            range = VersionRange.Parse(manifest.GameVersions);
        }
        catch (FormatException wrong)
        {
            throw new InvalidDataException($"The mod's {InstalledMods.ManifestFile} is wrong: {wrong.Message}", wrong);
        }

        if (!range.Takes(running))
            throw new InvalidDataException($"{manifest.Name} is made for game versions {range}, not {running}.");
    }

    /// <summary>
    /// The manifest of the sprite set made from the sheet at <paramref name="file"/>: named for the sheet, its id the sheet's
    /// name in lower case with whatever an id cannot hold made '-', after "sprite-", made for every game version.
    /// </summary>
    private static Rebirth.Values.ModManifestData SpriteManifest(string file)
    {
        string name = Path.GetFileNameWithoutExtension(Uri.UnescapeDataString(file[(file.LastIndexOfAny(['/', '\\']) + 1)..]));
        string id = new([.. name.ToLowerInvariant().Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '-')]);
        return new Rebirth.Values.ModManifestData { Id = $"sprite-{id}", Name = name, Version = "1", GameVersions = "0" };
    }

    /// <summary>
    /// Asks for words, saying <paramref name="prompt"/>, beneath the rows, <paramref name="typed"/> already there; entered,
    /// they go to <paramref name="entered"/>, and cancel puts the asking away.
    /// </summary>
    private void Ask(string name, string prompt, string typed, Action<string> entered)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        Say(prompt);
        LineEdit entry = _entry = OptionsMenuLook.Entry(name, OptionsMenuLook.NameX / 2, LinesY + LineStep, OptionsMenuLook.ScreenWidth - OptionsMenuLook.NameX);
        entry.Text = typed.ToUpperInvariant();
        entry.CaretColumn = entry.Text.Length;
        entry.TextSubmitted += words =>
        {
            PutEntryAway();
            _said = null;
            entered(words);
        };
        entry.GuiInput += pressed =>
        {
            if (pressed.IsActionPressed("ui_cancel"))
            {
                PutEntryAway();
                Say(null);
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

    /// <summary>What is said of a mod installed.</summary>
    private string Installed(InstalledMod mod) => Session.Text.Get("mods_installed", ("name", NameOf(mod.Manifest)), ("version", mod.Manifest.Version.ToUpperInvariant()));

    /// <summary>Begins <paramref name="work"/>, saying so until it ends.</summary>
    private void Begin(Task<Action> work)
    {
        _work = work;
        Say(Session.Text.Get("mods_working"));
    }

    /// <summary>Does with what came of the work that ended what it asks; a failure is said and written to the log in full.</summary>
    private void Finish(Task<Action> work)
    {
        _work = null;
        if (work.Exception is { } failed)
        {
            Exception why = failed.InnerException ?? failed;
            GD.PushError($"The mods could not be worked on: {why}");
            Changed(Session.Text.Get("mods_failed", ("why", why.Message.ToUpperInvariant())));
            return;
        }

        work.Result();
    }

    /// <summary>What the page shown is of.</summary>
    private string KeyShown() => _key ?? throw new InvalidOperationException($"The page {_page} is of nothing.");

    /// <summary>The mod offered whose details are shown.</summary>
    private RepositoryMod OfferedShown() => OfferedOf(KeyShown());

    /// <summary>The mod offered that <paramref name="key"/> names.</summary>
    private RepositoryMod OfferedOf(string key) =>
        (_offered ?? throw new InvalidOperationException("No mods offered have been read.")).FirstOrDefault(mod => KeyOf(mod) == key)
        ?? throw new KeyNotFoundException($"No mod offered is {key}.");

    /// <summary>What names a mod offered: its repository and its id, as one repository's mod is not another's.</summary>
    private static string KeyOf(RepositoryMod mod) => $"{mod.Repository}|{mod.Id}";

    /// <summary>The mod installed under <paramref name="id"/>; none where none is.</summary>
    private InstalledMod? InstalledAs(string id) => Mods.All.FirstOrDefault(mod => mod.Id == id);

    /// <summary>The rows of <paramref name="page"/>, of <paramref name="key"/>.</summary>
    private Row[] RowsOf(Page page, string? key) => page switch
    {
        Page.Top => [new(Act.Installed), new(Act.Browse), new(Act.Import), new(Act.Back)],
        Page.Installed => [.. Mods.All.Select(mod => new Row(Act.OpenInstalled, mod.Id)), new(Act.Back)],
        Page.InstalledMod => key is { } id && Mods.Find(id) is var mod
            ? [new(Act.Switch), .. mod.Options.Select(option => new Row(Act.SwitchOption, option.Id)), new(Act.MoveUp), new(Act.MoveDown), .. mod.Manifest.Source is null ? Array.Empty<Row>() : [new(Act.Update)], new(Act.Uninstall), new(Act.Back)]
            : throw new InvalidOperationException("A mod's page is of no mod."),
        Page.Browse => [new(Act.Search), new(Act.Repositories), .. Found().Select(mod => new Row(Act.OpenOffered, KeyOf(mod))), new(Act.Back)],
        Page.Offered => OfferedRows(OfferedOf(key ?? throw new InvalidOperationException("A mod's page is of no mod."))),
        Page.Repositories => [.. Repositories().Select(repository => new Row(Act.OpenRepository, repository)), new(Act.AddRepository), new(Act.Back)],
        _ => IsProject(key) ? [new(Act.Back)] : [new(Act.RemoveRepository), new(Act.Back)],
    };

    /// <summary>The rows of a mod offered: INSTALL where none of its id is installed; else UPDATE where it is newer, and UNINSTALL.</summary>
    private Row[] OfferedRows(RepositoryMod offered) => InstalledAs(offered.Id) is { } installed
        ? [.. NewerThan(offered, installed) ? [new Row(Act.Update)] : Array.Empty<Row>(), new(Act.Uninstall), new(Act.Back)]
        : [new(Act.Install), new(Act.Back)];

    /// <summary>
    /// Whether <paramref name="offered"/> is newer than <paramref name="installed"/>, the mod of its id: never where that
    /// one came from another repository, or from none.
    /// </summary>
    private static bool NewerThan(RepositoryMod offered, InstalledMod installed) =>
        string.Equals(installed.Manifest.Source, offered.Repository, StringComparison.OrdinalIgnoreCase) && offered.IsNewerThan(installed);

    /// <summary>The mods offered that BROWSE shows: those whose name, maker, id or description holds what was searched for.</summary>
    private IEnumerable<RepositoryMod> Found() => (_offered ?? []).Where(mod => _search.Length == 0
        || new[] { mod.Manifest.Name, mod.Manifest.Author, mod.Id, mod.Manifest.Description }.Any(words => words?.Contains(_search, StringComparison.OrdinalIgnoreCase) == true));

    private static bool IsProject(string? repository) => string.Equals(repository, GitHub.Project, StringComparison.OrdinalIgnoreCase);

    /// <summary>The manifest of the mod whose details the page shows; none on a page of no mod.</summary>
    private Rebirth.Values.ModManifestData? ManifestShown() => _page switch
    {
        Page.InstalledMod => Mods.Find(KeyShown()).Manifest,
        Page.Offered => OfferedShown().Manifest,
        _ => null,
    };

    /// <summary>Lays the rows of the page shown, the cursor on <paramref name="row"/>, under their heading, with its details.</summary>
    private void ShowRows(int row)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        OptionsMenuData data = _data ?? throw NotShown();
        _shown = RowsOf(_page, _key);
        _heading?.QueueFree();
        _heading = OptionsMenuLook.Heading(Session, data, Fitted(HeadingOf(), HeadingLetters), 0, OptionsMenuLook.ScreenWidth);
        layer.AddChild(_heading);
        ShowDetails();
        bool detailed = _page is Page.InstalledMod or Page.Offered or Page.Repository;
        _rows?.QueueFree();
        _rows = new MenuRows([.. _shown.Select(each => new MenuRows.Row(RowWords(each)))], OptionsMenuLook.NameX, new MenuRows.Column(ValueX),
            firstRowY: detailed ? DetailRowsY : MenuRows.PageFirstRowY, bottom: RowsBottom);
        layer.AddChild(_rows);
        for (int at = 0; at < _shown.Length; at++)
        {
            if (ValueOf(_shown[at]) is { } value)
                _rows.Show(at, value);
        }

        _row = Math.Clamp(row, 0, _shown.Length - 1);
        PlaceCursor();
    }

    /// <summary>The heading of the page shown.</summary>
    private string HeadingOf() => _page switch
    {
        Page.Top => Session.Text.Get("mods_heading"),
        Page.Installed => Session.Text.Get("mods_installed_list"),
        Page.Browse => Session.Text.Get("mods_browse"),
        Page.Repositories => Session.Text.Get("mods_repositories"),
        Page.Repository => KeyShown().ToUpperInvariant(),
        _ => NameOf(ManifestShown() ?? throw new InvalidOperationException("A mod's page is of no mod.")),
    };

    /// <summary>
    /// Writes, under the heading of a page of a mod, its details: its version and maker, the game versions it is made for,
    /// the repository it is from, that it changes play (which TAS SYNC sets aside), and what it does, as much as fits; on a
    /// repository's page, its name whole.
    /// </summary>
    private void ShowDetails()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Label line in _details)
            line.QueueFree();
        _details.Clear();
        var lines = new List<string>();
        if (ManifestShown() is { } manifest)
        {
            lines.Add(About(manifest));
            lines.Add(Session.Text.Get("mods_game_versions", ("versions", manifest.GameVersions.ToUpperInvariant())));
            if (manifest.Source is { } source)
                lines.AddRange(OptionsMenuLook.Wrapped(Session.Text.Get("mods_source", ("repository", source.ToUpperInvariant())), DetailLetters));
            if (_page == Page.InstalledMod && Mods.Find(KeyShown()).ChangesPlay)
                lines.Add(Session.Text.Get("mods_changes_play"));
            if (manifest.Description is { } description)
                lines.AddRange(OptionsMenuLook.Wrapped(description.ToUpperInvariant(), DetailLetters));
        }
        else if (_page == Page.Repository)
        {
            lines.AddRange(OptionsMenuLook.Wrapped(KeyShown().ToUpperInvariant(), DetailLetters));
            if (IsProject(_key))
                lines.Add(Session.Text.Get("mods_default"));
        }

        for (int at = 0; at < Math.Min(lines.Count, DetailLines); at++)
        {
            Label line = OptionsMenuLook.Words($"Detail{at}", Fitted(lines[at], DetailLetters), OptionsMenuLook.Lettering.Small, DetailsX, DetailsY + at * LineStep);
            layer.AddChild(line);
            _details.Add(line);
        }
    }

    /// <summary>A mod installed's version and maker, and that it changes play, where it does.</summary>
    private string Described(InstalledMod mod) => mod.ChangesPlay ? $"{About(mod.Manifest)} {Session.Text.Get("mods_changes_play")}" : About(mod.Manifest);

    /// <summary>A mod's version, and its maker where it names one.</summary>
    private string About(Rebirth.Values.ModManifestData manifest)
    {
        string about = Session.Text.Get("mods_version", ("version", manifest.Version.ToUpperInvariant()));
        return manifest.Author.Length > 0 ? $"{about} {Session.Text.Get("mods_author", ("author", manifest.Author.ToUpperInvariant()))}" : about;
    }

    /// <summary>The words a row is named by.</summary>
    private string RowWords(Row row) => row.Act switch
    {
        Act.Installed => Session.Text.Get("mods_installed_list"),
        Act.Browse => Session.Text.Get("mods_browse"),
        Act.Import => Session.Text.Get("mods_import"),
        Act.Back => Session.Text.Get("menu_back"),
        Act.OpenInstalled => Fitted(NameOf(Mods.Find(Key(row)).Manifest), NameLetters),
        Act.Switch => Session.Text.Get("mods_enabled"),
        Act.SwitchOption => Fitted(OptionOf(row).Name.ToUpperInvariant(), NameLetters),
        Act.MoveUp => Session.Text.Get("mods_move_up"),
        Act.MoveDown => Session.Text.Get("mods_move_down"),
        Act.Update => Session.Text.Get("mods_update"),
        Act.Uninstall => Session.Text.Get("mods_uninstall"),
        Act.Search => Session.Text.Get("mods_search"),
        Act.Repositories => Session.Text.Get("mods_repositories"),
        Act.OpenOffered => Fitted(NameOf(OfferedOf(Key(row)).Manifest), NameLetters),
        Act.Install => Session.Text.Get("mods_install"),
        Act.OpenRepository => Fitted(Key(row).ToUpperInvariant(), WideLetters),
        Act.AddRepository => Session.Text.Get("mods_add_repository"),
        _ => Session.Text.Get("mods_remove"),
    };

    /// <summary>
    /// What a row shows beside its name: whether a mod installed, or an option of it, is switched on; what was searched
    /// for; of a mod offered, that it is installed, or that a newer version is.
    /// </summary>
    private string? ValueOf(Row row) => row.Act switch
    {
        Act.OpenInstalled => OnOff(Mods.Find(Key(row)).On),
        Act.Switch => OnOff(Mods.Find(KeyShown()).On),
        Act.SwitchOption => OnOff(OptionOf(row).On),
        Act.Search => _search.Length == 0 ? null : Fitted(_search.ToUpperInvariant(), (OptionsMenuLook.ScreenWidth - ValueX) / OptionsMenuLook.CellWidth),
        Act.OpenOffered => OfferedOf(Key(row)) is var offered && InstalledAs(offered.Id) is { } installed
            ? Session.Text.Get(NewerThan(offered, installed) ? "mods_update" : "mods_installed_list")
            : null,
        _ => null,
    };

    private static string Key(Row row) => row.Key ?? throw new InvalidOperationException($"A row {row.Act} names nothing.");

    /// <summary>The option of the mod shown that <paramref name="row"/> names.</summary>
    private InstalledOption OptionOf(Row row) => Mods.Find(KeyShown()).Options.FirstOrDefault(option => option.Id == Key(row))
        ?? throw new KeyNotFoundException($"The mod \"{KeyShown()}\" has no option \"{Key(row)}\".");

    private string OnOff(bool on) => Session.Text.Get(on ? "menu_on" : "menu_off");

    /// <summary>A mod's name as the page shows it, in capitals, as the lettering draws them.</summary>
    private static string NameOf(Rebirth.Values.ModManifestData manifest) => manifest.Name.ToUpperInvariant();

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

    /// <summary>Says <paramref name="said"/> beneath the rows; null for what the cursor's row is.</summary>
    private void Say(string? said)
    {
        _said = said;
        ShowLines();
    }

    /// <summary>
    /// Writes beneath the rows what was last said, or else what the cursor's row is: of a mod listed, its version and
    /// maker; of an option, what it does; of a repository, its name whole, and that the project's is the default; on a list with nothing in it, that it
    /// has nothing.
    /// </summary>
    private void ShowLines()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Label line in _lines)
            line.QueueFree();
        _lines.Clear();
        Row row = _shown[_row];
        string? words = _said ?? row.Act switch
        {
            Act.OpenInstalled => Described(Mods.Find(Key(row))),
            Act.SwitchOption => OptionOf(row).Description?.ToUpperInvariant(),
            Act.OpenOffered => About(OfferedOf(Key(row)).Manifest),
            Act.OpenRepository => IsProject(row.Key) ? $"{Key(row).ToUpperInvariant()} {Session.Text.Get("mods_default")}" : Key(row).ToUpperInvariant(),
            _ when _page == Page.Installed && Mods.All.Count == 0 => Session.Text.Get("mods_none"),
            _ when _page == Page.Browse && _offered is not null && !Found().Any() => Session.Text.Get("mods_found_none"),
            _ => null,
        };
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
