using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen play stops on at a failure of a mod (#4974), in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>): which mod, the file and the line where there is one, and what is wrong, over two rows:
/// TITLE, and MODS, which opens the mod's own page, or the mods' where it is not installed. As it opens it asks the
/// repository the mod came from, beside the page, for an update of it; where there is one, UPDATE stands above the two,
/// and installs it and opens the mod's own page (<see cref="ModFailureWork"/>). Nothing of the game it stopped
/// goes on: every row leaves it. The whole of the failure is in the log (<see cref="GameSession.Step(Engine.Input.InputSample)"/>).
/// The menus' modern look has a screen of its own for it (<see cref="ModernModFailureMode"/>).
/// </summary>
/// <param name="failure">What went wrong, in which mod.</param>
public partial class ModFailureMode(ModFailure failure) : RowsScreen, IModFailureScreen, Settings.IShownUnfiltered
{
    /// <summary>Where the lines of what is wrong stand, how far apart, how many of them there is room for, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 36, LineStep = 9, LinesMost = 13, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where TITLE stands, beneath the lines, UPDATE's place above it; and where what is said of the update stands, under the rows.</summary>
    private const int TitleY = 176, SaidY = 214;

    /// <summary>Where the bar of the update's download stands, in the place of the rows, and how tall it is.</summary>
    private const int MeasureX = 48, MeasureY = TitleY + OptionsMenuLook.RowStep, MeasureHeight = 6;

    /// <summary>The screen that tells of <paramref name="failure"/> in <paramref name="session"/>: the modern menus' where they are drawn, else this one.</summary>
    /// <param name="session">The game that was stopped.</param>
    /// <param name="failure">What went wrong, in which mod.</param>
    public static GameMode Of(GameSession session, ModFailure failure) =>
        MainMenu.Drawn(session) ? new ModernModFailureMode(failure) : new ModFailureMode(failure);

    /// <inheritdoc/>
    public ModFailure Failure => failure;

    /// <summary>The mod that failed may be the one the controls go by.</summary>
    public override bool IsOnGameControls => true;

    /// <summary>What the screen does; null until it is shown.</summary>
    private ModFailureWork? _work;

    /// <summary>What points at the row it is on; null until the screen is shown.</summary>
    private CinematicSprite? _cursor;

    /// <summary>What the screen is laid on; null until it is shown.</summary>
    private ScreenLayer? _layer;

    /// <summary>What is said under the rows of the update; null while nothing is.</summary>
    private Label? _said;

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
        OptionsMenuData data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("mod_failure_heading"), 0, OptionsMenuLook.ScreenWidth));
        IReadOnlyList<string> lines = Lines();
        for (int at = 0; at < Math.Min(lines.Count, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words(Session.Content, $"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        layer.AddChild(_measure);
        _work = new ModFailureWork(Session, failure, GetTree());
        MenuRows rows = MakeRows();
        _work.Ask();
        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <summary>Lays out the rows now offered: UPDATE above the others once an update of the mod is known, TITLE standing where it stood.</summary>
    private MenuRows MakeRows()
    {
        string[] choices = Work.Choices;
        MenuRows rows = OptionsMenuLook.Rows(Session.Content, [.. choices.Select(choice => new MenuRows.Row(Session.Text.Get(choice)))], OptionsMenuLook.NameX, values: null,
            firstRowY: TitleY - Array.IndexOf(choices, ModFailureWork.Title) * OptionsMenuLook.RowStep);
        (_layer ?? throw NotShown()).AddChild(rows);
        return rows;
    }

    /// <summary>Says the words <paramref name="name"/> names under the rows, in place of what was said.</summary>
    /// <param name="name">What the game's text has the words under, one short line of them.</param>
    private void Say(string name)
    {
        _said?.QueueFree();
        _said = OptionsMenuLook.Words(Session.Content, "Said", Session.Text.Get(name), OptionsMenuLook.Lettering.Small, LinesX, SaidY);
        (_layer ?? throw NotShown()).AddChild(_said);
    }

    /// <summary>Shows the bar of the update's download in place of the rows and the cursor, or them in place of it.</summary>
    /// <param name="installing">True as the installing begins, false where it has failed and the rows come back.</param>
    private void ShowInstalling(bool installing)
    {
        _measure.Visible = installing;
        Rows.Visible = !installing;
        (_cursor ?? throw NotShown()).Visible = !installing;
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
        ModFailureWork work = Work;
        string on = work.Choices[Row];
        switch (work.Step())
        {
            // While the update is fetched the screen waits for it.
            case ModFailureWork.Turn.Waits:
                _measure.Value = work.Done;
                return this;
            case ModFailureWork.Turn.UpdateFailed:
                ShowInstalling(false);
                Say("mod_failure_not_updated");
                return this;
            case ModFailureWork.Turn.Updated:
                return work.LeaveUpdated();
            case ModFailureWork.Turn.AskingFailed:
                Say("mod_failure_unasked");
                break;
            case ModFailureWork.Turn.UpdateOffered:
                // The cursor stays on the row it was on, which UPDATE has moved down.
                Rows.QueueFree();
                ShowRows(MakeRows(), Array.IndexOf(work.Choices, on));
                break;
        }

        return null;
    }

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        ModFailureWork work = Work;
        if (work.Choices[row] != ModFailureWork.Update)
            return work.Leave(work.Choices[row]);
        work.BeginUpdate();
        ShowInstalling(true);
        Say("mods_working");
        _measure.Value = 0;
        return this;
    }

    /// <inheritdoc/>
    protected override GameMode Back() => Work.Leave(ModFailureWork.Title);

    /// <summary>What the screen does, once it is shown.</summary>
    private ModFailureWork Work => _work ?? throw NotShown();

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The screen of a mod's failure has not been shown.");
}
