using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Game.Cinematics;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page a new game opens on, before its opening (#3038): DIFFICULTY, with NORMAL and HARD, in the look of the Godot
/// game's own menus (<see cref="OptionsMenuLook"/>). Up and down move between the two; confirm, or Start, chooses one,
/// and the opening follows, the game it begins kept on that difficulty with its file for the whole of it
/// (<see cref="HardModeRules"/>). Beneath the choices, a few lines in the small lettering say what the difficulty the cursor
/// is on is, and change as it moves (#4649). Cancel, or BACK (#4845), goes back to the options the game was started from. The pointer
/// marks the row it moves onto and chooses the one it presses (#4627). It fades in and out as the
/// options do. Under TAS SYNC no new game opens on it, as none does on the cartridge
/// (<see cref="SuperMetroid.CreateModeForNewGame"/>).
/// </summary>
public partial class DifficultyMode : RowsScreen
{
    /// <summary>
    /// The rows, top to bottom, each by the name of its words: the difficulties, what each is, a line at a time, named for it
    /// with "_description"; and BACK, which leaves the page as cancel does, so that it can be left by touch (#4845).
    /// </summary>
    private static readonly string[] Choices = ["difficulty_normal", "difficulty_hard", "menu_back"];

    /// <summary>Which of <see cref="Choices"/> is HARD, and which BACK; the one before them is NORMAL.</summary>
    private const int HardRow = 1, BackRow = 2;

    /// <summary>Where the description's first line stands, and how far apart its lines are.</summary>
    private const int DescriptionY = 104, DescriptionStep = 12;

    /// <summary>The lines now written beneath the choices, taken away as the cursor moves; none on BACK.</summary>
    private readonly List<Label> _description = [];

    /// <summary>What the page is laid on; null until it is shown.</summary>
    private ScreenLayer? _layer;

    /// <summary>The look and the sounds of the options' menus, which the page shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>The look and the sounds of the options' menus, as read when the page was laid out.</summary>
    private OptionsMenuData Data => _data ?? throw NotShown();

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _layer = layer;
        // Its heading wrapped in the cartridge's frame over its choices in the large white lettering, as the options' (#4458).
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("difficulty_heading"), 0, OptionsMenuLook.ScreenWidth));
        // BACK stands at the page's foot, below the description, as the file select's EXIT does (#4849).
        MenuRows rows = OptionsMenuLook.Rows([.. Choices.Select((choice, row) => new MenuRows.Row(Session.Text.Get(choice), AtFoot: row == BackRow))], OptionsMenuLook.NameX, values: null);
        layer.AddChild(rows);
        var fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(fade);
        return new Laid(rows, cursor, fade, data.MoveSound);
    }

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        if (row == BackRow)
            return Back();
        Sound(Data.SelectSound);
        // The new game begins with its difficulty recorded.
        string[] facts = row == HardRow ? [HardModeRules.Fact] : [];
        // While a mod gives a way to play, the choice of them comes first.
        FadeOutTo(() => WaysToPlayMode.AreIn(Session.Content) ? new WaysToPlayMode(facts) : AsTheGameBegins(Session, facts));
        return this;
    }

    /// <summary>What follows the choice of the game itself for a new game that begins with <paramref name="facts"/> recorded: the game's beginning, its opening, or the gunship where its data has it begin there (<see cref="GameLoad.OfNewGameBegun"/>).</summary>
    /// <param name="session">The game, whose content says where a new game begins.</param>
    /// <param name="facts">What is recorded as so from its start, its difficulty where that is Hard.</param>
    internal static GameMode AsTheGameBegins(GameSession session, IReadOnlyList<string> facts) => GameLoad.OfNewGameBegun(session, facts);

    /// <summary>Goes back to the choice of saved game, the cartridge's options not stopped at on the way (#4460).</summary>
    protected override GameMode Back()
    {
        Sound(Data.SelectSound);
        FadeOutTo(static () => new FileSelectMode());
        return this;
    }

    /// <summary>Writes beneath the choices what the difficulty the cursor is on is, each line in the middle of the screen; on BACK, nothing.</summary>
    /// <param name="row">The row the cursor has come onto.</param>
    protected override void OnRowChosen(int row)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Label line in _description)
            line.QueueFree();
        _description.Clear();
        if (row == BackRow)
            return;
        string[] lines = Session.Text.Get(Choices[row] + "_description").Split('\n');
        for (int at = 0; at < lines.Length; at++)
        {
            int x = (OptionsMenuLook.ScreenWidth - lines[at].Length * OptionsMenuLook.CellWidth) / 2;
            Label line = OptionsMenuLook.Words($"Description{at}", lines[at], OptionsMenuLook.Lettering.Small, x, DescriptionY + at * DescriptionStep);
            layer.AddChild(line);
            _description.Add(line);
        }
    }

    /// <summary>The error of using the page before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The page of difficulties has not been shown.");
}
