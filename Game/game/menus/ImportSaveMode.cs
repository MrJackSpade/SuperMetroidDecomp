using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Saves;
using Godot;

namespace Game.Menus;

/// <summary>
/// IMPORT (#4944): a saved game taken from a Super Metroid cartridge's kept memory, as an emulator keeps it
/// (<c>.srm</c>, <c>.sav</c>), into the game's saved game the cursor was on in the choice of saved game. That opens the
/// system's file chooser itself (<see cref="Choose"/>) and comes here once a file is chosen, but for the cartridge's
/// (<see cref="FileSelectMode"/>), from which the page opens it as it is come to, and goes back where it is cancelled. In the choice of saved
/// game's own look (<see cref="SavedGameRows"/>), over its planet: IMPORT INTO and the saved game, the file's three
/// saved games as rows, SAVE 1 to SAVE 3, each with its energy and time or NO DATA, the cursor only on those it holds,
/// and under a rule which file they are in. A file of one saved game has no such page. A saved game taken into an empty
/// one is taken at once; into one that holds a game, REPLACE asks first, NO chosen first, the saved game replaced over
/// the one replacing it. A file that cannot be read, holds no saved game of Super Metroid or holds only empty ones says
/// so, alone on the page. The corner (<see cref="CornerButtons"/>) has A IMPORT, X OTHER FILE and B BACK; A CONFIRM and
/// B CANCEL while it asks; A OTHER FILE and B BACK where a file is refused. The game taken up is the cartridge's
/// (<see cref="CartridgeSave"/>): what it carries, its progress, its maps and where it was saved; the cartridge's
/// controls and special settings it keeps with each file are not taken, the player's settings being one set (#4647).
/// A game taken up, or BACK, goes back to the choice of saved game. What it does is here; each look it is shown in is a
/// mode of its own (<see cref="PlainImportSaveMode"/>, <see cref="ModernImportSaveMode"/>).
/// </summary>
public abstract partial class ImportSaveMode : GameMode, Settings.IShownUnfiltered
{
    /// <summary>Why a file's saved games are not offered: none is refused, or it cannot be read, holds no saved game of Super Metroid, holds only empty ones, or holds one the game cannot take up.</summary>
    public enum Refusal
    {
        None,
        Unreadable,
        NotASave,
        Empty,
        Failed,
    }

    /// <summary>
    /// A file read as a cartridge's kept memory: its name, the saved games it holds by its slot from nought, and why it
    /// is refused, if it is. The saved games it holds that the game cannot take up are passed over, by their slots from
    /// nought, and the player is told there are such wherever the others are offered.
    /// </summary>
    public sealed record Reading(string File, SortedDictionary<int, CartridgeSave> Offered, Refusal Refused)
    {
        /// <summary>The slots, from nought, of the saved games the file holds that the game cannot take up; the log says why for each.</summary>
        public IReadOnlyList<int> PassedOver { get; init; } = [];

        /// <summary>Whether its one saved game is asked about at once, with no list shown first: it offers one and passes none over.</summary>
        public bool OffersOneAlone => Offered.Count == 1 && PassedOver.Count == 0;
    }

    /// <summary>What the page shows.</summary>
    protected enum Page
    {
        /// <summary>Its heading alone, while the first file is chosen.</summary>
        Choosing,

        /// <summary>Which of the file's saved games to take.</summary>
        Pick,

        /// <summary>Whether the game's saved game, which holds a game, is replaced.</summary>
        Confirm,

        /// <summary>Why the file is refused.</summary>
        Refused,
    }

    /// <summary>The data file of the choice of saved game, whose pieces the page is drawn from.</summary>
    protected const string DataFile = "menus/file_select.json";

    /// <summary>How many of the cartridge's saved games its kept memory holds, as many as the game's.</summary>
    protected const int CartridgeSlots = 3;

    private FileSelectData? _data;

    /// <summary>What follows the page once it has left; null while it stays.</summary>
    private Func<GameMode>? _afterwards;

    /// <summary>The file chosen, as it was read; null until the first is.</summary>
    private Reading? _read;

    /// <summary>The file chooser's answer, waiting for the next update: the file chosen.</summary>
    private string? _chosen;

    /// <summary>Whether the first choice of a file was cancelled, which leaves the page on the next update.</summary>
    private bool _cancelled;

    /// <summary>
    /// How the rows of its pages are worked (<see cref="RowsAsk"/>), which share the take a tap asked for, waiting out its
    /// flash (#4838): the file's saved games, which go round, and the one moved to may be taken on the same update; the two
    /// answers of the page that asks whether, on which a move ends the update; and those of a refused file's page, where the
    /// look has them, which the buttons turn even as a tap takes one.
    /// </summary>
    private readonly RowsAsk _pickRows, _confirmRows, _refusedRows;

    /// <summary>The page for the game's saved game <paramref name="to"/>, from nought: of <paramref name="reading"/>, the file chosen, or with none, which opens the chooser itself.</summary>
    /// <param name="to">The game's saved game, from nought.</param>
    /// <param name="reading">The file chosen, or none.</param>
    /// <param name="answersSideBySide">Whether the look has the two answers of a page that asks side by side, left and right going to each; else one over the other, up or down changing the answer.</param>
    private protected ImportSaveMode(int to, Reading? reading, bool answersSideBySide)
    {
        (To, _read) = (to, reading);
        var tap = new TapTake();
        _pickRows = new RowsAsk { Tap = tap, Mark = RowsAsk.PointerMark.ForButtonsWhereItMoves, MoveEnds = false };
        _confirmRows = new RowsAsk { Tap = tap, Mark = RowsAsk.PointerMark.ForButtonsWhereItMoves, MarkEnds = true, SideBySide = answersSideBySide };
        _refusedRows = new RowsAsk { Tap = tap, Mark = RowsAsk.PointerMark.ForButtons, MoveEnds = false, MovesThoughTaken = true, SideBySide = answersSideBySide };
    }

    /// <summary>
    /// The page in the look the menus of <paramref name="session"/> are drawn in, for the game's saved game
    /// <paramref name="to"/>, from nought: showing <paramref name="reading"/>, the file chosen, or with none, opening the
    /// chooser itself.
    /// </summary>
    public static ImportSaveMode For(GameSession session, int to, Reading? reading = null) =>
        MainMenu.Drawn(session) ? new ModernImportSaveMode(to, reading) : new PlainImportSaveMode(to, reading);

    /// <summary>What the page shows now.</summary>
    protected Page Shown { get; private set; }

    /// <summary>The game's saved game the file's goes to, from nought.</summary>
    protected int To { get; }

    /// <summary>The file's saved game the cursor is on, from nought.</summary>
    protected int Row { get; private set; }

    /// <summary>Whether the page that asks has its first answer chosen.</summary>
    protected bool Yes { get; private set; }

    /// <summary>The file chosen, as it was read; an error before one is.</summary>
    protected Reading Chosen => _read ?? throw new InvalidOperationException("IMPORT has no file yet.");

    /// <summary>
    /// Opens a chooser for a cartridge's kept memory over <paramref name="over"/> (<see cref="FileChooser"/>);
    /// <paramref name="chosen"/> is given the file chosen, or <paramref name="cancelled"/> is called where none is.
    /// </summary>
    public static void Choose(Node over, GameSession session, Action<string> chosen, Action? cancelled = null)
    {
        ArgumentNullException.ThrowIfNull(session);
        FileChooser.Show(over, session.Text.Get("import_choose"), "", DisplayServer.FileDialogMode.OpenFile, ["*.srm,*.sav"], (chose, files) =>
        {
            if (chose && files.Length > 0)
                chosen(files[0]);
            else
                cancelled?.Invoke();
        });
    }

    /// <summary>Reads the file <paramref name="path"/> names as a cartridge's kept memory (<see cref="Of"/>).</summary>
    public static Reading Read(string path, ContentLibrary content)
    {
        // The chooser may name the file by an address only the engine's own file access can open.
        byte[] bytes = Godot.FileAccess.GetFileAsBytes(path);
        if (bytes.Length == 0)
            GD.PrintErr($"IMPORT: {path} cannot be read: {Godot.FileAccess.GetOpenError()}.");
        Reading reading = Of(path.GetFile(), bytes, content);
        if (reading.Refused is Refusal.NotASave or Refusal.Empty)
            GD.PrintErr($"IMPORT: {path} ({bytes.Length} bytes) holds no saved game of Super Metroid.");
        return reading;
    }

    /// <summary>
    /// The saved games <paramref name="kept"/>, a cartridge's kept memory from the file <paramref name="file"/>, holds by
    /// the cartridge's own rule of its checksums. Nothing is unreadable; less than a cartridge keeps holds no saved game;
    /// as much as it keeps, every checksum failing, holds only empty ones; where one the game cannot take up is all it
    /// holds, it is refused for that.
    /// </summary>
    public static Reading Of(string file, ReadOnlySpan<byte> kept, ContentLibrary content)
    {
        SortedDictionary<int, CartridgeSave> offered = [];
        if (kept.Length == 0)
            return new Reading(file, offered, Refusal.Unreadable);
        if (kept.Length < CartridgeSave.KeptBytes)
            return new Reading(file, offered, Refusal.NotASave);
        List<int> passedOver = [];
        for (int slot = 0; slot < CartridgeSlots; slot++)
        {
            if (!CartridgeSave.Holds(kept, slot))
                continue;
            try
            {
                offered[slot] = CartridgeSave.OfSlot(kept, slot, content);
            }
            catch (InvalidDataException exception)
            {
                // A saved game the game cannot take up is not offered: the log says why, and the player is told one
                // was passed over.
                GD.PrintErr($"IMPORT: saved game {slot + 1} of {file} cannot be taken up: {exception}");
                passedOver.Add(slot);
            }
        }

        Refusal refused = offered.Count > 0 ? Refusal.None
            : passedOver.Count > 0 ? Refusal.Failed
            : kept.Length == CartridgeSave.KeptBytes ? Refusal.Empty
            : Refusal.NotASave;
        return new Reading(file, offered, refused) { PassedOver = passedOver };
    }

    /// <summary>Whether <paramref name="reading"/> is taken into the game's saved game <paramref name="to"/>, from nought, at once: it offers one saved game, and that one is empty.</summary>
    public static bool TakesAtOnce(GameSession session, int to, Reading reading)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(reading);
        return reading.OffersOneAlone && !session.Saves.Has(to + 1);
    }

    /// <summary>Takes the file's saved game <paramref name="from"/> into the game's saved game <paramref name="to"/>, both from nought.</summary>
    public static void Take(GameSession session, Reading reading, int from, int to)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(reading);
        CartridgeSave save = reading.Offered[from];
        session.Saves.Write(to + 1, save.Data);
        GD.Print($"IMPORT: the cartridge's saved game {from + 1} taken up into saved game {to + 1}: {save.Data.Room} at {save.Data.EntryPoint}.");
        foreach (string missing in save.NotCarried)
            GD.Print("IMPORT: not carried: " + missing);
    }

    /// <summary>Builds the look, with nothing of a file shown yet.</summary>
    protected abstract void Lay();

    /// <summary>
    /// Plays one update of the look itself: null where the page is ready to be worked, false while it comes or goes, true
    /// on the update its going ends.
    /// </summary>
    protected abstract bool? StepLook();

    /// <summary>Shows <see cref="Shown"/> afresh: its heading, and its rows, question or words.</summary>
    protected abstract void ShowPage();

    /// <summary>Shows the row or the answer now chosen, on the page already shown.</summary>
    protected abstract void ShowChoice();

    /// <summary>The corner's buttons, which the look lays.</summary>
    protected abstract CornerButtons Corner { get; }

    /// <summary>The corner's buttons where the file is refused.</summary>
    protected abstract CornerButtons.Button[] RefusedButtons { get; }

    /// <summary>
    /// Where the look has the rows of the page shown and how it flashes one, each row counted among those the cursor can be
    /// on (<see cref="RowsShown"/>), the first being 0; and the corner's buttons.
    /// </summary>
    private protected abstract IRowsLook RowsLook { get; }

    /// <summary>The rows of the page shown the cursor can be on: the file's saved games it holds, by their slots from nought, or the two answers.</summary>
    private protected int[] RowsShown => Shown == Page.Pick ? [.. Chosen.Offered.Keys] : [0, 1];

    /// <summary>Whether a refused file's page offers answers, another file and the way back, and stands on the first; else A alone chooses another file.</summary>
    protected abstract bool RefusedAsks { get; }

    /// <summary>The sound of going back.</summary>
    protected abstract string BackSound { get; }

    /// <summary>Begins the look's going.</summary>
    protected abstract void BeginLeaving();

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<FileSelectData>(DataFile);
        Lay();
        if (_read is { } reading)
        {
            ShowReading(reading);
            return;
        }

        Show(Page.Choosing);
        Choose(this, Session, file => _chosen = file, () => _cancelled = true);
    }

    /// <summary>The file chosen is read as the chooser gives it.</summary>
    /// <param name="input">The update's input.</param>
    public override GameMode Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (StepLook() is { } ended)
        {
            if (!ended || _afterwards is not { } then)
                return this;
            _afterwards = null;
            return then();
        }

        ShowCorner();
        if (_chosen is { } chosen)
        {
            _chosen = null;
            Reading reading = Read(chosen, Session.Content);
            if (reading.Refused == Refusal.None && TakesAtOnce(Session, To, reading))
                return TakeAndLeave(reading, reading.Offered.Keys.First());
            ShowReading(reading);
            return this;
        }

        switch (Shown)
        {
            case Page.Choosing:
                return _cancelled ? GoBack() : this;
            case Page.Pick:
                return StepPick(input);
            case Page.Confirm:
                return StepConfirm(input);
            default:
                return StepRefused(input);
        }
    }

    /// <summary>Moves on the page of the file's saved games: up and down among those it holds, A takes one, X chooses another file, B goes back.</summary>
    private GameMode StepPick(GameInput input)
    {
        CornerButtons corner = Corner;
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            return GoBack();
        if (corner.Pressed(input, Data.Controls.X))
        {
            ChooseAgain();
            return this;
        }

        // Up or down moves the cursor though the file offers one saved game alone, back onto it, with the sound of a move.
        int[] rows = RowsShown;
        RowsAsk.Asked asked = _pickRows.Step(RowsLook, input, () => Array.IndexOf(rows, Row), rows.Length, at => MoveTo(rows[at]),
            moveAsked: () => input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)
                ? (Array.IndexOf(rows, Row) + (input.WasAsked(GameAction.MenuUp) ? rows.Length - 1 : 1)) % rows.Length
                : null);
        if (asked is not (RowsAsk.Asked.Taken or RowsAsk.Asked.TakenByPointer))
            return this;
        if (!Session.Saves.Has(To + 1))
            return TakeAndLeave(Chosen, Row);
        Sound(screen => screen.MoveSound);
        Yes = false;
        Show(Page.Confirm);
        return this;
    }

    /// <summary>Moves on the page that asks whether: the answer changes; NO or B goes back to the file's saved games, or where the file has only one, to the choice of saved game.</summary>
    private GameMode StepConfirm(GameInput input)
    {
        RowsAsk.Asked asked = _confirmRows.Step(RowsLook, input, () => Yes ? 0 : 1, 2, Answer);
        if (asked is RowsAsk.Asked.Marked or RowsAsk.Asked.Moved)
            return this;

        CornerButtons corner = Corner;
        bool declined;
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            declined = true;
        else if (asked is RowsAsk.Asked.Taken or RowsAsk.Asked.TakenByPointer)
            declined = !Yes;
        else
            return this;

        if (!declined)
            return TakeAndLeave(Chosen, Row);
        if (Chosen.OffersOneAlone)
            return GoBack();
        Sound(screen => screen.MoveSound);
        Show(Page.Pick);
        return this;
    }

    /// <summary>Moves on the page of a refused file: A chooses another file, B goes back; where the page asks, A takes the answer chosen of the two.</summary>
    private GameMode StepRefused(GameInput input)
    {
        CornerButtons corner = Corner;
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            return GoBack();
        // Another file and the way back are answers side by side.
        bool taken = RefusedAsks
            ? _refusedRows.Step(RowsLook, input, () => Yes ? 0 : 1, 2, Answer) is (RowsAsk.Asked.Taken or RowsAsk.Asked.TakenByPointer)
            : Confirms(input) || corner.Pressed(input, Data.Controls.A);
        if (!taken)
            return this;
        if (RefusedAsks && !Yes)
            return GoBack();
        ChooseAgain();
        return this;
    }

    /// <summary>Chooses answer <paramref name="answer"/> of the two a page asks, the first being 0, with the sound of a move.</summary>
    private void Answer(int answer)
    {
        Yes = answer == 0;
        Sound(screen => screen.MoveSound);
        ShowChoice();
    }

    /// <summary>Opens the file chooser again; a file chosen is read on the next update.</summary>
    private void ChooseAgain()
    {
        Sound(screen => screen.MoveSound);
        Choose(this, Session, file => _chosen = file);
    }

    /// <summary>Shows <paramref name="reading"/>: the file's saved games, the cursor on the first; the question at once where it offers one; or why it is refused.</summary>
    private void ShowReading(Reading reading)
    {
        _read = reading;
        Yes = false;
        if (reading.Refused != Refusal.None || reading.Offered.Count == 0)
        {
            Yes = RefusedAsks;
            Show(Page.Refused);
            return;
        }

        Row = reading.Offered.Keys.First();
        Show(reading.OffersOneAlone ? Page.Confirm : Page.Pick);
    }

    /// <summary>Shows <paramref name="page"/>.</summary>
    private void Show(Page page)
    {
        Shown = page;
        ShowPage();
        ShowCorner();
        ShowChoice();
    }

    /// <summary>Why the file is refused, in words.</summary>
    protected string RefusedWords() => Session.Text.Get(Chosen.Refused switch
    {
        Refusal.Unreadable => "import_unreadable",
        Refusal.Empty => "import_empty",
        Refusal.Failed => "import_failed",
        _ => "import_not_a_save",
    });

    /// <summary>The corner's buttons, B BACK rightmost: X OTHER FILE and A IMPORT on the file's saved games; A CONFIRM and B CANCEL while it asks; and the look's own where the file is refused.</summary>
    private void ShowCorner()
    {
        // The corner is laid for the display it is shown on, so not before the page is: every update lays it again.
        CornerButtons corner = Corner;
        if (!corner.IsInsideTree())
            return;
        corner.Show(Shown switch
        {
            Page.Choosing => [],
            Page.Pick => [new(Data.Controls.B, "menu_back"), new(Data.Controls.X, "import_other_file"), new(Data.Controls.A, "file_import")],
            Page.Confirm => [new(Data.Controls.B, "mods_cancel"), new(Data.Controls.A, "mods_confirm")],
            _ => RefusedButtons,
        });
    }

    /// <summary>Puts the cursor on the file's saved game <paramref name="row"/>, from nought, with the sound of a move.</summary>
    private void MoveTo(int row)
    {
        Row = row;
        Sound(screen => screen.MoveSound);
        ShowCorner();
        ShowChoice();
    }

    /// <summary>Puts the cursor on the file's saved game <paramref name="row"/>, from nought, with no sound: for a picture taken of the page.</summary>
    internal void Mark(int row)
    {
        Row = row;
        ShowCorner();
        ShowChoice();
    }

    /// <summary>Takes the file's saved game <paramref name="from"/> up into the game's, then goes back to the choice of saved game, which shows it.</summary>
    private ImportSaveMode TakeAndLeave(Reading reading, int from)
    {
        Sound(screen => screen.ConfirmSound);
        Take(Session, reading, from, To);
        LeaveTo(() => MainMenu.SavesOf(Session));
        return this;
    }

    /// <summary>Goes back to the choice of saved game.</summary>
    private ImportSaveMode GoBack()
    {
        Session.Sounds.Request(BackSound, channel: "menu");
        LeaveTo(() => MainMenu.SavesOf(Session));
        return this;
    }

    private void LeaveTo(Func<GameMode> then)
    {
        BeginLeaving();
        _afterwards = then;
    }

    /// <summary>Whether a choice is confirmed: by confirm or by the pause button, the cartridge's A or Start.</summary>
    private static bool Confirms(GameInput input) => input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause);

    private void Sound(Func<FileSelectData, string> sound) => Session.Sounds.Request(sound(Screen()), channel: "menu");

    /// <summary>The choice of saved game's data, once the page is shown.</summary>
    protected FileSelectData Screen() => _data ?? throw NotShown();

    /// <summary>The error of using the page before it has been entered.</summary>
    protected static InvalidOperationException NotShown() => new("The page of IMPORT has not been shown.");
}
