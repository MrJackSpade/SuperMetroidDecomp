using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// The choice of saved game in the menus' modern look (<see cref="ModernScreen"/>), shown in place of the cartridge's
/// (<see cref="FileSelectMode"/>) but where play is held to the cartridge's (<see cref="MainMenu.SavesOf"/>): the saved games
/// there are, each with where it was saved and when, and a new one while there is room for it; and its buttons in the
/// display's bottom right corner (<see cref="CornerButtons"/>), which act on the saved game the cursor is on. COPY goes
/// into an empty saved game at once, and with none asks which to replace; CLEAR asks first, and can be undone for a while;
/// each question has NO chosen first. IMPORT opens the system's file chooser over the page, which stays as it is if it is
/// cancelled: a file of one saved game going into an empty one is taken at once, as a copy is, and any other goes on to
/// IMPORT's page (<see cref="ImportSaveMode"/>). Choosing a saved game takes it up, and choosing a new one goes on to its
/// page (<see cref="NewGameMode"/>). It is come to on the saved game last saved.
/// </summary>
public partial class SavedGamesMode : GameMode, Settings.IShownUnfiltered, Engine.Core.ITakes<Compatibility.KeptExploredMaps>, Engine.Core.ITakes<Game.Settings.HudStyles>, Engine.Core.ITakes<ReleaseCheck>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private Game.Settings.HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Game.Settings.HudStyles>.Take(Game.Settings.HudStyles service) => _hudStyles = service;

    /// <summary>The session's check for a newer release, handed as this is made.</summary>
    private ReleaseCheck _release = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ReleaseCheck>.Take(ReleaseCheck service) => _release = service;

    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private Compatibility.KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.KeptExploredMaps>.Take(Compatibility.KeptExploredMaps service) => _keptMaps = service;

    /// <summary>The data file of the choice of saved game, whose sounds it is heard by.</summary>
    private const string DataFile = "menus/file_select.json";

    /// <summary>How many updates the bar is pressed for before what was chosen is gone to.</summary>
    private const int PressShown = 7;

    /// <summary>The updates a saved game cleared can be brought back for: eight seconds, long enough to read what was done and answer.</summary>
    private const int UndoStays = 480;

    /// <summary>What the page asks.</summary>
    private enum Asking
    {
        /// <summary>Which saved game to play, or what else to do.</summary>
        Main,

        /// <summary>Nothing: the bar of the saved game chosen is pressed.</summary>
        Chosen,

        /// <summary>Which saved game to replace with a copy.</summary>
        CopyTo,

        /// <summary>Whether to replace it.</summary>
        CopyConfirm,

        /// <summary>Whether to clear the saved game.</summary>
        ClearConfirm,
    }

    /// <summary>A take a tap asked for, waiting out its flash (#4838).</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>The saved games as the page speaks of them, each read again only once it has been saved again.</summary>
    private readonly Dictionary<int, (DateTime At, SavedGame Game)> _saved = [];

    private FileSelectData? _data;
    private ModernScreen? _modern;

    /// <summary>The top of the page, where the title's menus are listed.</summary>
    private MenuTop? _top;

    /// <summary>What follows once the screen has gone; null while it is the player's.</summary>
    private Func<GameMode?>? _afterwards;

    private Asking _asking;

    /// <summary>The row the cursor is on on the first page: a saved game, from 0, or <see cref="ImportRow"/>.</summary>
    private int _row;

    /// <summary>The saved game the cursor is on where one to replace is asked for, from 0.</summary>
    private int _target;

    /// <summary>The saved game to copy or to clear, and the one to copy it over, from 0.</summary>
    private int _from, _to;

    /// <summary>Whether the answer chosen is yes, where it asks whether.</summary>
    private bool _yes;

    /// <summary>How many updates of the bar being pressed are left.</summary>
    private int _pressLeft;

    /// <summary>The saved game, from nought, a file chosen for IMPORT goes into, and the file, waiting for the next update; none while the chooser is open or none was chosen.</summary>
    private (int To, string File)? _chosen;

    /// <summary>When each saved game was saved, the first being the first's, null where it holds nothing: asked of the disk only as the screen opens and as one is changed on it (<see cref="AskSaves"/>), as the page goes by it on every update.</summary>
    private DateTime?[] _savedAt = [];

    /// <summary>The saved game a copy was made in while the screen has been open, from nought.</summary>
    private int? _copied;

    /// <summary>The saved game cleared last, from nought, with all it held, while it can still be brought back; null for none.</summary>
    private (int Slot, SaveData Save, DateTime At, string Named, int Left)? _cleared;

    /// <summary>Whether the screen goes on into a saved game, rather than its page alone going.</summary>
    private bool _toPlay;

    /// <summary>How many saved games the game keeps (<see cref="GameDefinition.SaveSlots"/>).</summary>
    private int SavedGames => Session.Saves.Slots;

    /// <summary>The row of IMPORT, which has one only where nothing is saved.</summary>
    private int ImportRow => SavedGames;

    private ModernScreen Modern => _modern ?? throw NotShown();

    /// <summary>Whether any saved game holds anything.</summary>
    private bool AnySaved => Enumerable.Range(0, SavedGames).Any(Holds);

    /// <summary>The saved game last saved, from nought, which the player goes on with; null where none holds one.</summary>
    private int? Latest => Enumerable.Range(0, SavedGames).Where(Holds).Cast<int?>().MaxBy(game => _savedAt[game!.Value]);

    /// <summary>The first saved game that holds nothing, from nought, where a new one goes; null where all hold one.</summary>
    private int? FreeSlot => Enumerable.Range(0, SavedGames).Cast<int?>().FirstOrDefault(game => !Holds(game!.Value));

    /// <summary>
    /// The rows of the first page: the saved games there are, then a new one while there is room for it; where there are none,
    /// a new one and IMPORT.
    /// </summary>
    private int[] Listed => AnySaved
        ? [.. Enumerable.Range(0, SavedGames).Where(Holds), .. FreeSlot is { } free ? new[] { free } : []]
        : [0, ImportRow];

    /// <summary>The saved games a copy may replace: all but the one copied.</summary>
    private int[] CopyTargets => [.. Enumerable.Range(0, SavedGames).Where(game => game != _from)];

    /// <summary>The rows of the page shown, by the saved game each is.</summary>
    private int[] Shown => _asking == Asking.CopyTo ? CopyTargets : Listed;

    /// <summary>Whether it asks whether, its rows then being the two answers.</summary>
    private bool AsksWhether => _asking is Asking.CopyConfirm or Asking.ClearConfirm;

    /// <summary>Whether X brings back the saved game cleared, rather than copying the one the cursor is on.</summary>
    private bool Undoes => _cleared is not null && _asking == Asking.Main;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<FileSelectData>(DataFile);
        AskSaves();
        _row = Latest ?? Listed[0];
        _modern = new ModernScreen(this, Session, depth: 10);
        _top = new MenuTop(Session, _release, _modern, MainMenuItem.SavedGames, MoveSound, MoveSound);
        ShowPage();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ModernScreen modern = Modern;
        modern.Step();
        if (_afterwards is { } then)
        {
            if (!(_toPlay ? modern.Ended : modern.Gone))
                return this;
            _afterwards = null;
            return then() ?? this;
        }

        MenuTop top = _top ?? throw NotShown();
        if (!top.HasCorner)
            ShowCorner();
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (_asking == Asking.Main && top.Step(input, first: _row == Listed[0]))
        {
            if (top.Goes is { } goes)
                LeaveTo(goes.Then, toTitle: !goes.ToLinked, toLinked: goes.ToLinked);
            return this;
        }

        if (_chosen is { } chosen && _asking == Asking.Main)
        {
            _chosen = null;
            Import(chosen.To, chosen.File);
            return this;
        }

        switch (_asking)
        {
            case Asking.Main:
                StepMain(input);
                break;
            case Asking.Chosen:
                // The press of the bar is seen first. A saved game goes on into play through black; an empty one on to the
                // page of a new game, on the same scene.
                if (--_pressLeft > 0)
                    break;
                _toPlay = Holds(Session.Slot - 1);
                LeaveTo(() => GameLoad.OfChosen(Session, _hudStyles));
                break;
            case Asking.CopyTo:
                StepCopyTo(input);
                break;
            case Asking.CopyConfirm:
            case Asking.ClearConfirm:
                StepConfirm(input);
                break;
            default:
                throw new InvalidOperationException($"The saved games have no question {_asking}.");
        }

        return this;
    }

    /// <summary>
    /// Moves on the first page: the cursor up and down its rows, round past either end; X copies the saved game it is on, or
    /// brings back the one cleared, Y clears it, SELECT imports; and what confirming and going back do. A press on one of the
    /// corner's buttons takes no row.
    /// </summary>
    private void StepMain(GameInput input)
    {
        StepUndo();
        CornerButtons corner = Modern.Corner;
        bool held = _row < SavedGames && Holds(_row);
        if (corner.Pressed(input, Data.Controls.X) && (Undoes || held))
        {
            if (Undoes)
                Undo();
            else
                BeginCopy();
            return;
        }

        if (corner.Pressed(input, Data.Controls.Y) && held)
        {
            MoveSound();
            (_from, _yes) = (_row, false);
            Show(Asking.ClearConfirm);
            return;
        }

        if (corner.Pressed(input, Data.Controls.Select))
        {
            MoveSound();
            ChooseImport(FreeSlot ?? _row);
            return;
        }

        int[] rows = Listed;
        (int? pointed, bool taken) = Pointed(input, rows);
        if (pointed is { } row && row != _row)
            MoveTo(row);
        else if (!taken && (input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)))
            MoveTo(rows[(Array.IndexOf(rows, _row) + (input.WasAsked(GameAction.MenuUp) ? rows.Length - 1 : 1)) % rows.Length]);

        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
        {
            BackSound();
            LeaveTo(static () => new TitleMode(TitleMode.Beginning.AtRest), toTitle: true);
            return;
        }

        if (!taken && !Confirms(input) && !corner.Pressed(input, Data.Controls.A))
            return;
        if (_row == ImportRow)
        {
            MoveSound();
            ChooseImport(0);
            return;
        }

        Session.Slot = _row + 1;
        FileSelectMode.TakeSlotMaps(Session, _keptMaps);
        // A tap has pressed the bar already, and waited for it to be seen.
        bool tapped = taken && !input.Pointer.Pressed;
        if (!tapped)
            Modern.Page.Flash(Array.IndexOf(rows, _row));
        Sound(screen => screen.SelectSound);
        _pressLeft = tapped ? 0 : PressShown;
        _asking = Asking.Chosen;
    }

    /// <summary>Copies the saved game the cursor is on: at once while there is room for one more, and otherwise asking which to replace.</summary>
    private void BeginCopy()
    {
        _from = _row;
        if (FreeSlot is { } free)
        {
            _to = free;
            Sound(screen => screen.ConfirmSound);
            Copy();
            return;
        }

        MoveSound();
        _target = CopyTargets[0];
        Show(Asking.CopyTo);
    }

    /// <summary>Moves on the page that asks which saved game to replace, the cursor stopping at the first and at the last.</summary>
    private void StepCopyTo(GameInput input)
    {
        int[] rows = CopyTargets;
        int at = Array.IndexOf(rows, _target);
        (int? pointed, bool taken) = Pointed(input, rows);
        int next = input.WasAsked(GameAction.MenuUp) ? Math.Max(0, at - 1) : input.WasAsked(GameAction.MenuDown) ? Math.Min(rows.Length - 1, at + 1) : at;
        if (pointed is { } marked && marked != _target)
            MoveTo(marked);
        else if (next != at && !taken)
            MoveTo(rows[next]);

        CornerButtons corner = Modern.Corner;
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
        {
            BackSound();
            ShowMain(_from);
            return;
        }

        if (!taken && !Confirms(input) && !corner.Pressed(input, Data.Controls.A))
            return;
        MoveSound();
        (_to, _yes) = (_target, false);
        Show(Asking.CopyConfirm);
    }

    /// <summary>Moves on a page that asks whether: its answers stand side by side, and going back is no. No goes back to what was asked before.</summary>
    private void StepConfirm(GameInput input)
    {
        (int? pointed, bool taken) = Pointed(input, [0, 1]);
        bool yes = pointed is { } answer ? answer == 0 : !taken && MenuQuestion.Turned(input) is { } turned ? turned : _yes;
        if (yes != _yes)
        {
            _yes = yes;
            MoveSound();
            ShowPage();
            if (!taken)
                return;
        }

        CornerButtons corner = Modern.Corner;
        bool declined;
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
        {
            BackSound();
            declined = true;
        }
        else if (taken || Confirms(input) || corner.Pressed(input, Data.Controls.A))
        {
            Sound(screen => screen.ConfirmSound);
            declined = !_yes;
        }
        else
        {
            return;
        }

        bool copying = _asking == Asking.CopyConfirm;
        if (declined && copying)
            Show(Asking.CopyTo);
        else if (declined)
            ShowMain(_from);
        else if (copying)
            Copy();
        else
            Clear();
    }

    /// <summary>Copies the saved game asked about over the other, and goes back to the first page on the copy.</summary>
    private void Copy()
    {
        Session.Saves.Copy(_from + 1, _to + 1);
        _copied = _to;
        AskSaves();
        ShowMain(_to);
    }

    /// <summary>Clears the saved game asked about, keeping what it held to be brought back, and goes back to the first page.</summary>
    private void Clear()
    {
        _cleared = (_from, Session.Saves.Read(_from + 1), Session.Saves.SavedAt(_from + 1), Saved(_from).Named, UndoStays);
        Session.Saves.Clear(_from + 1);
        if (_copied == _from)
            _copied = null;
        // Clearing a file starts a new one, as the cartridge has it: every copy of the explored map it keeps is cleared,
        // and the live map is loaded from one that is now empty.
        _keptMaps.ClearAll();
        AskSaves();
        ShowMain(Listed[0]);
    }

    /// <summary>Lets go of the saved game cleared once it has been offered back long enough.</summary>
    private void StepUndo()
    {
        if (_cleared is not { } cleared)
            return;
        // Another game put in its place, as by IMPORT, is not written over.
        _cleared = cleared.Left > 1 && !Holds(cleared.Slot) ? cleared with { Left = cleared.Left - 1 } : null;
        if (_cleared is null)
            ShowPage();
    }

    /// <summary>Brings back the saved game cleared, saved when it was, the cursor on it.</summary>
    private void Undo()
    {
        if (_cleared is not { } cleared)
            return;
        _cleared = null;
        Session.Saves.Write(cleared.Slot + 1, cleared.Save, cleared.At);
        AskSaves();
        Sound(screen => screen.ConfirmSound);
        ShowMain(cleared.Slot);
    }

    /// <summary>
    /// Opens a chooser for IMPORT into saved game <paramref name="slot"/>, from nought: cancelled, the page stays as it is; a
    /// file chosen is read on the next update (<see cref="Import"/>).
    /// </summary>
    private void ChooseImport(int slot) => ImportSaveMode.Choose(this, Session, file => _chosen = (slot, file));

    /// <summary>
    /// Reads the file chosen for IMPORT into saved game <paramref name="slot"/>, from nought: one saved game going into an
    /// empty one is taken at once, as a copy is, the cursor on it; otherwise IMPORT's page shows what the file holds.
    /// </summary>
    private void Import(int slot, string file)
    {
        ImportSaveMode.Reading reading = ImportSaveMode.Read(file, Session.Content);
        if (reading.Refused != ImportSaveMode.Refusal.None || !ImportSaveMode.TakesAtOnce(Session, slot, reading))
        {
            LeaveTo(() => new ImportSaveMode(slot, reading));
            return;
        }

        Sound(screen => screen.ConfirmSound);
        ImportSaveMode.Take(Session, reading, reading.Offered.Keys.First(), slot);
        AskSaves();
        ShowMain(slot);
    }

    /// <summary>
    /// The row the pointer asks for on the page shown, of <paramref name="rows"/>, those the cursor can be on: the row it
    /// marks, as it moves onto it or presses it, and whether it takes it (<see cref="Pointer.Asks"/>), for a tap only once its
    /// flash has played (#4838).
    /// </summary>
    private (int? Marks, bool Takes) Pointed(GameInput input, int[] rows)
    {
        ModernPage page = Modern.Page;
        int? over = Modern.Corner.On(input.Pointer) || page.RowAt(input.Pointer) is not { } at ? null : rows[at];
        (int? marks, bool takes) = input.Pointer.Asks(over);
        return (marks, _tapTake.Taken(takes, input.Pointer.Tapped,
            () => page.Flash(Array.IndexOf(rows, marks ?? throw new InvalidOperationException("A tap took no row.")))));
    }

    /// <summary>Moves the cursor onto <paramref name="row"/> of the page shown, with the sound of it moving.</summary>
    private void MoveTo(int row)
    {
        if (_asking == Asking.Main)
            _row = row;
        else
            _target = row;
        MoveSound();
        ShowPage();
    }

    /// <summary>Asks the disk which saved games hold something, and since when.</summary>
    private void AskSaves() =>
        _savedAt = [.. Enumerable.Range(1, SavedGames).Select(slot => Session.Saves.Has(slot) ? Session.Saves.SavedAt(slot) : (DateTime?)null)];

    /// <summary>Whether saved game <paramref name="game"/>, from nought, holds anything.</summary>
    private bool Holds(int game) => _savedAt[game] is not null;

    /// <summary>Saved game <paramref name="game"/>, from nought, as the page speaks of it.</summary>
    private SavedGame Saved(int game)
    {
        DateTime at = _savedAt[game] ?? throw new InvalidOperationException($"Saved game {game + 1} holds nothing.");
        if (!_saved.TryGetValue(game, out (DateTime At, SavedGame Game) kept) || kept.At != at)
            _saved[game] = kept = (at, SavedGame.In(Session, game + 1));
        // A copy says so until it is cleared or the screen is left: it is otherwise the same as what it was made from.
        return _copied == game ? kept.Game with { Card = kept.Game.Card with { When = Session.Text.Get("menus_just_copied") } } : kept.Game;
    }

    /// <summary>Has the screen go, and then <paramref name="then"/>: into a saved game (<see cref="_toPlay"/>), with its scene <paramref name="toTitle"/>, or its page alone.</summary>
    /// <param name="then">The mode that follows, or null to stay, as the program ends.</param>
    /// <param name="toTitle">Whether the scene goes with the page.</param>
    /// <param name="toLinked">Whether another of the menus along the top follows, whose list then stays.</param>
    private void LeaveTo(Func<GameMode?> then, bool toTitle = false, bool toLinked = false)
    {
        _afterwards = then;
        if (_toPlay)
            Modern.End(toPlay: true);
        else
            Modern.Leave(sceneToo: toTitle, toLinked: toLinked);
    }

    /// <summary>Shows the first page, the cursor on <paramref name="row"/>.</summary>
    private void ShowMain(int row)
    {
        _row = row;
        Show(Asking.Main);
    }

    /// <summary>Asks <paramref name="asking"/> from now on.</summary>
    private void Show(Asking asking)
    {
        _asking = asking;
        ShowPage();
    }

    /// <summary>
    /// The corner's buttons, B BACK rightmost: on the first page, X COPY, Y CLEAR and SEL IMPORT where the cursor's saved game
    /// holds one, and A NEW GAME and SEL IMPORT where it holds none, with X UNDO in either while a saved game cleared can be
    /// brought back; while choosing where a copy goes, A COPY; on a page that asks whether, A CONFIRM and B CANCEL.
    /// </summary>
    private void ShowCorner()
    {
        // The corner is laid for the display it is shown on, so not before the page is: every update lays it again.
        CornerButtons corner = Modern.Corner;
        if (!corner.IsInsideTree())
            return;
        CornerButtons.Button back = new(Data.Controls.B, "menu_back"), import = new(Data.Controls.Select, "file_import"), begins = new(Data.Controls.A, "new_game_heading");
        CornerButtons.Button[] undo = Undoes ? [new(Data.Controls.X, "menus_undo")] : [];
        corner.Show(_asking switch
        {
            Asking.CopyTo => [back, new(Data.Controls.A, "file_copy")],
            Asking.CopyConfirm or Asking.ClearConfirm => [new(Data.Controls.B, "mods_cancel"), new(Data.Controls.A, "mods_confirm")],
            _ when _row == ImportRow => [back, new(Data.Controls.A, "file_import")],
            _ when !AnySaved => [back, .. undo, begins],
            _ when Holds(_row) => [back, import, new(Data.Controls.Y, "file_clear"), .. Undoes ? undo : [new(Data.Controls.X, "file_copy")], MenuTop.Play(_row == Latest)],
            _ => [back, import, .. undo, begins],
        });
    }

    /// <summary>Shows the page as it now stands.</summary>
    private void ShowPage()
    {
        ShowCorner();
        ModernSheet sheet = AsksWhether ? Question() : _asking == Asking.CopyTo ? Replaced() : First();
        Modern.Page.Show(_asking is Asking.Main or Asking.Chosen ? sheet.Linked(Session, _release, MainMenuItem.SavedGames) : sheet);
    }

    /// <summary>The first page: the saved games, or where nothing is saved what there is to do instead of a list and a map with nothing on them.</summary>
    private ModernSheet First()
    {
        // What was just done: that a saved game was cleared, while it can be brought back.
        string? told = Undoes ? Words("menus_cleared", ("save", _cleared!.Value.Named)) : null;
        string heading = MainMenu.Named(Session, MainMenuItem.SavedGames);
        int at = Array.IndexOf(Listed, _row);
        return AnySaved
            ? new ModernSheet(heading, [.. Listed.Select(RowOf)], at) { Cards = true, Told = told }
            : new ModernSheet(heading,
                [new ModernRow(Words("menus_new_game")) { Under = Words("menus_new_game_about") }, new ModernRow(Words("menus_import_save")) { Under = Words("menus_import_save_about") }], at)
            {
                Large = true, Notice = Words("menus_saves_none"), Told = told, Seen = (int)MainMenuItem.Settings,
            };
    }

    /// <summary>The page that asks which saved game a copy replaces.</summary>
    private ModernSheet Replaced() =>
        new(Words("menus_replace_which"), [.. CopyTargets.Select(RowOf)], Array.IndexOf(CopyTargets, _target))
        {
            Cards = true, Notice = Words("menus_replace_with", ("save", Saved(_from).Named)),
        };

    /// <summary>The question whether to replace a saved game or to clear one, with what it costs.</summary>
    private ModernSheet Question()
    {
        bool copying = _asking == Asking.CopyConfirm;
        return new ModernSheet(Words(copying ? "menus_replace_ask" : "menus_clear_ask"), MenuQuestion.Answers(Session.Text, copying ? "menus_replace" : "file_clear"), _yes ? 0 : 1)
        {
            Asks = true,
            Notice = copying ? Words("menus_replace_costs", ("from", Saved(_from).Named), ("to", Saved(_to).Named)) : Words("menus_clear_costs", ("save", Saved(_from).Named)),
        };
    }

    /// <summary>The row of saved game <paramref name="game"/>, from nought: what it holds, or that a new one is begun there.</summary>
    private ModernRow RowOf(int game) => Holds(game)
        ? new ModernRow(Saved(game).Named) { Save = Saved(game).Card, Behind = Saved(game).Scene }
        : new ModernRow(Words("menus_new_game"), Value: Words("menus_new_game"), About: Words("menus_new_game_about"));

    private string Words(string name, params (string, string)[] fills) => Session.Text.Get(name, fills);

    /// <summary>Whether a choice is confirmed: by confirm or by the pause button.</summary>
    private static bool Confirms(GameInput input) => input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause);

    private void MoveSound() => Sound(screen => screen.MoveSound);

    private void BackSound() => Sound(static _ => Data.Sounds.MenuBack);

    private void Sound(Func<FileSelectData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The saved games have not been shown.");
}
