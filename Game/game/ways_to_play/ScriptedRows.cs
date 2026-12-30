using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>
/// The rows a screen of a mod's code adds, and the lines it says beneath them (#4979, #5242): a heading, the rows with
/// what each is set to, and the way back. The page (<see cref="ScriptedPage"/>) and the way to play
/// (<see cref="ScriptedMode"/>) each have them. What the code has given them is here; each look they are shown in is a
/// class of its own (<see cref="PlainScriptedRows"/>, <see cref="ModernScriptedRows"/>).
/// </summary>
/// <param name="session">The game, whose text and sounds are used.</param>
/// <param name="movedTo">Told the row the cursor has come to, by its number from 1.</param>
internal abstract class ScriptedRows(GameSession session, Action<int> movedTo)
{
    /// <summary>What a press on the rows asks.</summary>
    public enum Asked
    {
        /// <summary>Nothing of the screen.</summary>
        Nothing,

        /// <summary>To go back: BACK, or cancel.</summary>
        Back,

        /// <summary>A row was chosen (<see cref="Chosen"/>).</summary>
        Chosen,
    }

    private bool _busy;

    /// <summary>
    /// The rows in the look the menus of <paramref name="session"/> are drawn in.
    /// </summary>
    /// <param name="session">The game, whose text and sounds are used.</param>
    /// <param name="valueX">Where what a row is set to stands in the game's own look, in pixels from the screen's left.</param>
    /// <param name="movedTo">Told the row the cursor has come to, by its number from 1.</param>
    public static ScriptedRows For(GameSession session, int valueX, Action<int> movedTo) =>
        MainMenu.Drawn(session) ? new ModernScriptedRows(session, movedTo) : new PlainScriptedRows(session, valueX, movedTo);

    /// <summary>The game, whose text and sounds are used.</summary>
    protected GameSession Session => session;

    /// <summary>The look and the sounds of the options' menus, which the rows share.</summary>
    protected OptionsMenuData Menu { get; } = session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);

    /// <summary>The names of the rows the code has added, in order.</summary>
    protected List<string> Names { get; } = [];

    /// <summary>What rows are set to, by their numbers from 1; a row never given anything is not there.</summary>
    protected Dictionary<int, string> Values { get; } = [];

    /// <summary>The choices of each row that has them, by its number from 1: how each is shown, and what it does.</summary>
    protected Dictionary<int, List<(string Value, string Says)>> Choices { get; } = [];

    /// <summary>What was last asked to be said; empty for nothing.</summary>
    protected string Saying { get; private set; } = "";

    /// <summary>Whether any row was added.</summary>
    public bool Any => Names.Count > 0;

    /// <summary>The row chosen last, by its number from 1.</summary>
    public int Chosen { get; protected set; }

    /// <summary>Whether the screen is at work and its rows are held until it is done.</summary>
    public bool Busy
    {
        get => _busy;
        set
        {
            if (value == _busy)
                return;
            _busy = value;
            Changed();
        }
    }

    /// <summary>Which way the row the cursor is on was stepped by a press on its marks in this update, for the code to be told as of left or right; null for none.</summary>
    public GameAction? Turned { get; protected set; }

    /// <summary>Whether the rows have been shown, after which none is added.</summary>
    protected abstract bool AreShown { get; }

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added before they are shown.</summary>
    /// <param name="name">The words of the row, in the player's language.</param>
    public int Add(string name)
    {
        if (AreShown)
            throw new InvalidOperationException("The rows are added as the screen is opened.");
        Names.Add(name);
        Changed();
        return Names.Count;
    }

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">Its number, from 1, as <see cref="Add"/> gave it.</param>
    /// <param name="value">What it is set to, in words; kept until the rows are shown where they are not yet.</param>
    /// <exception cref="ArgumentException">There is no such row.</exception>
    public void SetValue(int row, string value)
    {
        if (row < 1 || row > Names.Count)
            throw new ArgumentException($"There is no row {row}.");
        bool changed = Values.GetValueOrDefault(row) != value;
        Values[row] = value;
        if (changed)
            Changed();
        ShowValue(row, value);
    }

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what was said before; shown once the rows are.</summary>
    /// <param name="words">In the player's language, broken into lines that fit; empty for nothing.</param>
    public void Say(string words)
    {
        bool changed = Saying != words;
        Saying = words;
        if (changed)
            Changed();
        ShowSaid();
    }

    /// <summary>Gives the row <paramref name="row"/> a choice shown as <paramref name="value"/>, which does what <paramref name="says"/> says.</summary>
    /// <exception cref="ArgumentException">There is no such row.</exception>
    public void AddChoice(int row, string value, string says)
    {
        if (row < 1 || row > Names.Count)
            throw new ArgumentException($"There is no row {row}.");
        if (!Choices.TryGetValue(row, out List<(string, string)>? choices))
            Choices[row] = choices = [];
        choices.Add((value, says));
        Changed();
    }

    /// <summary>Lays the look on <paramref name="screen"/>, headed <paramref name="name"/>; the rows are shown by <see cref="Show"/>.</summary>
    /// <param name="screen">The mode the rows are of, which the look is added to and goes with.</param>
    /// <param name="name">The words of the heading, as a mod writes them.</param>
    /// <param name="from">The heading of the page it was come to from.</param>
    /// <param name="under">Which of the menu's pages it is one of.</param>
    public abstract void Open(GameMode screen, string name, string from, MainMenuItem under);

    /// <summary>Shows the rows added, the cursor on the first.</summary>
    public abstract void Show();

    /// <summary>Works the rows by an update's input, and says what was asked of the screen.</summary>
    /// <param name="input">The update's input.</param>
    public abstract Asked Step(GameInput input);

    /// <summary>Hands over to what <paramref name="then"/> gives: at once, or once the look has gone, with its scene where <paramref name="sceneToo"/>.</summary>
    public virtual GameMode Goes(GameMode screen, Func<GameMode> then, bool sceneToo)
    {
        ArgumentNullException.ThrowIfNull(then);
        return then();
    }

    /// <summary>While the look goes away: <paramref name="screen"/>, then what follows it. Null while the screen is still the player's.</summary>
    public virtual GameMode? Going(GameMode screen) => null;

    /// <summary>Something the look shows of the rows has changed.</summary>
    protected virtual void Changed()
    {
    }

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>, from 1, where the rows are shown.</summary>
    protected virtual void ShowValue(int row, string value)
    {
    }

    /// <summary>Shows what is now said (<see cref="Saying"/>), where there is somewhere to say it.</summary>
    protected virtual void ShowSaid()
    {
    }

    /// <summary>The cursor has come to stand on <paramref name="row"/>, from nought: the code is told of it.</summary>
    protected void Stood(int row) => movedTo(row + 1);

    /// <summary>Asks for one of the menus' sounds.</summary>
    /// <param name="sound">The sound's name.</param>
    protected void Sound(string sound) => session.Sounds.Request(sound, channel: "menu");

    /// <summary>The error of using the rows before they have been opened and shown.</summary>
    protected static InvalidOperationException NotOpen() => new("The rows have not been shown.");
}
