using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen play stops on at a failure of a mod (#4974), in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>): which mod, the file and the line where there is one, and what is wrong, over two rows:
/// TITLE, and MODS, which opens the mod's own page, or the mods' where it is not installed. As it opens it asks the
/// repository the mod came from, beside the page, for an update of it (<see cref="ModRepository.UpdateOf"/>); where there is
/// one, UPDATE stands above the two, and installs it and opens the mod's own page. Nothing of the game it stopped
/// goes on: every row leaves it. The whole of the failure is in the log (<see cref="GameSession.Step(Engine.Input.InputSample)"/>).
/// </summary>
/// <param name="failure">What went wrong, in which mod.</param>
public partial class ModFailureMode(ModFailure failure) : RowsScreen, Settings.IShownUnfiltered
{
    /// <summary>The rows, each by the name of its words.</summary>
    private const string Title = "mod_failure_title", Mods = "mods_heading", Update = "mods_update";

    /// <summary>What went wrong, in which mod.</summary>
    public ModFailure Failure => failure;

    /// <summary>Where the lines of what is wrong stand, how far apart, how many of them there is room for, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 36, LineStep = 9, LinesMost = 13, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where TITLE stands, beneath the lines, UPDATE's place above it; and where what is said of the update stands, under the rows.</summary>
    private const int TitleY = 176, SaidY = 214;

    /// <summary>Where the bar of the update's download stands, in the place of the rows, and how tall it is.</summary>
    private const int MeasureX = 48, MeasureY = TitleY + OptionsMenuLook.RowStep, MeasureHeight = 6;

    /// <summary>The mod that failed may be the one the controls go by.</summary>
    public override bool IsOnGameControls => true;

    /// <summary>The look and the sounds of the options' menus, which the screen shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>What points at the row it is on; null until the screen is shown.</summary>
    private CinematicSprite? _cursor;

    /// <summary>What the screen is laid on; null until it is shown.</summary>
    private ScreenLayer? _layer;

    /// <summary>What is said under the rows of the update; null while nothing is.</summary>
    private Label? _said;

    /// <summary>The page in the modern look, over its own, which it hides; null elsewhere.</summary>
    private ModernScreen? _modern;

    /// <summary>What the modern page says of the update under its heading; null while nothing is.</summary>
    private string? _told;

    /// <summary>A take a tap asked for, waiting out its flash.</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>The rows shown, top to bottom, and the one the cursor is on.</summary>
    private string[] _choices = [Title, Mods];

    /// <summary>The asking for an update of the mod, run beside the page; null once it has ended, or where there is nowhere to ask.</summary>
    private Task<RepositoryMod?>? _asking;

    /// <summary>The update offered; null while none is.</summary>
    private RepositoryMod? _update;

    /// <summary>The installing of the update, which the page waits for; null while none is under way.</summary>
    private Task<InstalledMod>? _installing;

    /// <summary>How far the update's download has come; hidden while there is none.</summary>
    private readonly ProgressBar _measure = new()
    {
        Name = "Measure",
        MinValue = 0,
        MaxValue = 1,
        Step = 0,
        ShowPercentage = false,
        Visible = false,
        Position = new Vector2(MeasureX, MeasureY),
        Size = new Vector2(OptionsMenuLook.ScreenWidth - 2 * MeasureX, MeasureHeight),
    };

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("mod_failure_heading"), 0, OptionsMenuLook.ScreenWidth));
        IReadOnlyList<string> lines = Lines();
        for (int at = 0; at < Math.Min(lines.Count, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words($"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        if (MainMenu.Drawn(Session))
        {
            layer.Visible = false;
            _modern = new ModernScreen(this, Session, depth: 10);
            ModernPage.Dress(_measure);
        }

        ((Node?)_modern?.Layer ?? layer).AddChild(_measure);
        MenuRows rows = MakeRows();
        if (Session.Mods.Has(failure.Mod) && Session.Mods.Find(failure.Mod) is { Manifest.Source: not null } mod)
            _asking = ModRepository.UpdateOf(mod, NuGetVersion.Running(), GitHub.Of(Session.Definition, GetTree()));
        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <summary>Lays out the rows now offered: UPDATE above the others once an update of the mod is known, TITLE standing where it stood.</summary>
    private MenuRows MakeRows()
    {
        _choices = _update is null ? [Title, Mods] : [Update, Title, Mods];
        MenuRows rows = OptionsMenuLook.Rows([.. _choices.Select(choice => new MenuRows.Row(Session.Text.Get(choice)))], OptionsMenuLook.NameX, values: null,
            firstRowY: TitleY - Array.IndexOf(_choices, Title) * OptionsMenuLook.RowStep);
        (_layer ?? throw NotShown()).AddChild(rows);
        return rows;
    }

    /// <summary>Says the words <paramref name="name"/> names under the rows, in place of what was said.</summary>
    /// <param name="name">What the game's text has the words under, one short line of them.</param>
    private void Say(string name)
    {
        if (_modern is not null)
        {
            _told = ModernWords.Cased(Session.Text.Get(name));
            ShowModern();
            return;
        }

        _said?.QueueFree();
        _said = OptionsMenuLook.Words("Said", Session.Text.Get(name), OptionsMenuLook.Lettering.Small, LinesX, SaidY);
        (_layer ?? throw NotShown()).AddChild(_said);
    }

    /// <summary>Offers the update the asking found, if any; one that failed is said, and written to the log in full.</summary>
    /// <param name="asking">The asking, over: its result is null where the mod has no update.</param>
    private void AskingEnded(Task<RepositoryMod?> asking)
    {
        _asking = null;
        if (asking.Exception is { } failed)
        {
            GD.PushError($"No update of the mod \"{failure.Mod}\" could be asked for: {failed.InnerException ?? failed}");
            Say("mod_failure_unasked");
            return;
        }

        _update = asking.Result;
        if (_update is null)
            return;

        // The cursor stays on the row it was on, which UPDATE has moved down.
        string on = _choices[Row];
        Rows.QueueFree();
        ShowRows(MakeRows(), Array.IndexOf(_choices, on));
    }

    /// <summary>Begins installing <paramref name="update"/>, the rows put away for the bar of its download until it ends.</summary>
    /// <param name="update">The mod as its repository now has it, installed over the one that failed.</param>
    private void BeginUpdate(RepositoryMod update)
    {
        Sound(Data.SelectSound);
        ShowInstalling(true);
        Say("mods_working");
        _measure.Value = 0;
        _installing = ModRepository.Install(Session.Mods, update, GitHub.Of(Session.Definition, GetTree()), new Progress<double>(done => _measure.Value = done));
    }

    /// <summary>Shows the bar of the update's download in place of the rows and the cursor, or them in place of it.</summary>
    /// <param name="installing">True as the installing begins, false where it has failed and the rows come back.</param>
    private void ShowInstalling(bool installing)
    {
        _measure.Visible = installing;
        if (_modern is not null && !installing)
            _told = null;
        Rows.Visible = !installing;
        (_cursor ?? throw NotShown()).Visible = !installing;
    }

    /// <summary>Opens the updated mod's page, the mods laid again with it; an update that failed is said, and written to the log in full.</summary>
    /// <param name="installing">The installing, over; one that failed leaves this screen up with its rows.</param>
    private GameMode InstallingEnded(Task<InstalledMod> installing)
    {
        _installing = null;
        if (installing.Exception is { } failed)
        {
            GD.PushError($"The mod \"{failure.Mod}\" could not be updated: {failed.InnerException ?? failed}");
            ShowInstalling(false);
            Say("mod_failure_not_updated");
            return this;
        }

        GameMode next = Leave(Mods);
        Session.LayModsAgain();
        return next;
    }

    /// <summary>The lines that say what is wrong, each no longer than fits.</summary>
    private IReadOnlyList<string> Lines() =>
        [.. Wrong(Session.Text, failure, static words => words.ToUpperInvariant(), "mod_failure_line").SelectMany(line => (string[])[.. line.Split('\n').SelectMany(part => OptionsMenuLook.Wrapped(part, LineLetters)), ""])];

    /// <summary>
    /// The mod <paramref name="failure"/> is of, where in it, and what is wrong, each written as <paramref name="written"/> has
    /// it, a file's line by the words of <paramref name="text"/> named <paramref name="line"/>.
    /// </summary>
    internal static IEnumerable<string> Wrong(GameText text, ModFailure failure, Func<string, string> written, string line)
    {
        yield return written(failure.Name);
        if (failure.File is { } file)
            yield return failure.Line > 0 ? text.Get(line, ("file", written(file)), ("line", $"{failure.Line}")) : written(file);
        yield return failure.Words is { } words ? text.Get(words.Name, [.. words.Given.Select(given => (given.Item1, written(given.Item2)))])
            : written(failure.Problem ?? "");
    }

    /// <inheritdoc/>
    protected override GameMode? BeforeRows(GameInput input)
    {
        // While the update is fetched the screen waits for it; the answer of whether there is one is taken as it comes.
        if (_installing is { } installing)
            return installing.IsCompleted ? InstallingEnded(installing) : this;
        if (_asking is { IsCompleted: true } asking)
            AskingEnded(asking);
        return _modern is { } modern ? StepModern(modern, input) : null;
    }

    /// <summary>Plays one update of the page in the modern look.</summary>
    private GameMode StepModern(ModernScreen modern, GameInput input)
    {
        modern.Step();
        CornerButtons corner = modern.Corner;
        corner.Show([new CornerButtons.Button(Controls.B, "menus_quit_to_title"), new CornerButtons.Button(Controls.A, "menus_select")]);
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (input.AsksBack || corner.Pressed(input, Controls.B))
            return Back();

        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : modern.Page.RowAt(input.Pointer));
        if (pointed is { } row && row != Row)
            MoveTo(row);
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => modern.Page.Flash(Row));
        int move = input.WasAsked(GameAction.MenuUp) ? _choices.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((Row + move) % _choices.Length);
            return this;
        }

        return taken || input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || corner.Pressed(input, Controls.A) ? Take(Row) : this;
    }

    /// <inheritdoc/>
    protected override void OnRowChosen(int row) => ShowModern();

    /// <summary>Shows the page as it now stands: what can be done about it, and under that the mod and what is wrong with it.</summary>
    private void ShowModern()
    {
        if (_modern is not { } modern)
            return;
        modern.Page.Show(new ModernSheet(Session.Text.Get("menus_mod_failed"),
            [.. _choices.Select(choice => new ModernRow(Session.Text.Get(choice switch { Update => "menus_update", Title => "menus_quit_to_title", _ => "menus_mod_page" }), ModernMark.Opens))], Row)
        {
            Notice = _told, Words = string.Join('\n', Wrong(Session.Text, failure, static words => words, "menus_mod_failed_line")), Seen = (int)MainMenuItem.Mods,
        });
        if (modern.Layer.IsInsideTree())
        {
            Rect2 display = ScreenLayer.WholeDisplayAround(modern.Page);
            (_measure.Position, _measure.Size) = (new Vector2(display.Position.X + 14, display.End.Y - 24), new Vector2(80, 2));
        }
    }

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        if (_choices[row] != Update)
            return Leave(_choices[row]);
        BeginUpdate(_update ?? throw new InvalidOperationException("UPDATE is shown with no update offered."));
        return this;
    }

    /// <inheritdoc/>
    protected override GameMode Back() => Leave(Title);

    /// <summary>Leaves the game that was stopped for good, with the sound of a choice, and gives what follows.</summary>
    /// <param name="choice"><see cref="Title"/> for the title from its beginning; any other for the page of mods, at the one that failed.</param>
    private GameMode Leave(string choice)
    {
        Sound(Data.SelectSound);

        // The game it stopped is left for good: either page is come to with no game.
        Session.BeginAgain();
        Settings.ShownSettings.Apply(Session);
        return choice == Title ? new TitleMode(TitleMode.Beginning.Afresh) : new ModsMode(failure.Mod);
    }

    /// <summary>The look and the sounds of the options' menus, as read when the page was laid out.</summary>
    private OptionsMenuData Data => _data ?? throw NotShown();

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The screen of a mod's failure has not been shown.");
}
