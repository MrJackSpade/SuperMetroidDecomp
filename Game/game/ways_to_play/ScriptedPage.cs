using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Ui;
using Game.Cinematics;
using Godot;
using Engine.Scripting;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>
/// A page of a mod's own that is its code (#4979), opened from the mod's page among the mods: a heading, rows the code adds,
/// and a few lines it says beneath them, in the look of the game's own menus (<see cref="ScriptedRows"/>). Going back, by
/// cancel or BACK, goes to the mod's page again.
/// </summary>
/// <param name="path">Its data file, in <see cref="Folder"/>.</param>
/// <param name="mod">The mod, by its id, whose page it was opened from.</param>
[ModKind("page")]
[ModStandIn]
public partial class ScriptedPage(string path, string mod) : GameMode, Settings.IShownUnfiltered
{
    /// <summary>The folder of the assets tree mods' pages are in, which only mods give.</summary>
    public const string Folder = "pages";

    /// <summary>The page's rows; null until they are first asked for.</summary>
    private ScriptedRows? _rows;

    /// <summary>Its code as it runs, let go of as the page is left; null before it is first asked and after.</summary>
    private ModPart? _code;

    /// <summary>Whether the code has closed the page, which then goes back to the mod's.</summary>
    private bool _closed;

    /// <summary>The words the code asked for in a row, while they are typed, and the row's number; none otherwise.</summary>
    private (Typing Typing, int Row)? _typing;

    /// <summary>Its code, begun as it is first asked anything.</summary>
    private ModPart Code => _code ??= new ModPart(Session.Content, ScriptedScreen.Read(Session.Content, path).Code, this);

    /// <summary>Its rows, made as they are first asked for.</summary>
    private ScriptedRows Rows => _rows ??= ScriptedRows.For(Session, OptionsMenuLook.ScreenWidth - 7 * OptionsMenuLook.CellWidth, MovedTo);

    /// <summary>The page is opened: its rows are added here.</summary>
    [AsksMods("enter")]
    private partial void Entered();

    /// <summary>The row <paramref name="row"/> was chosen, by the number it was added as.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [AsksMods("on_chosen")]
    private partial void Chosen(int row);

    /// <summary>The cursor has come to the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [AsksMods("on_moved_to")]
    private partial void MovedTo(int row);

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added as the page is opened.</summary>
    /// <param name="name">The words of the row.</param>
    /// <returns>The row's number, the first being 1.</returns>
    [ForMods]
    private int AddRow(string name) => Rows.Add(name);

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="value">What is shown.</param>
    [ForMods]
    private void SetValue(int row, string value) => Rows.SetValue(row, value);

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what it said before.</summary>
    /// <param name="words">What is said; empty for nothing.</param>
    [ForMods]
    private void Say(string words) => Rows.Say(words);

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    /// <param name="name">The sound, by its name: its file is <c>sounds/</c>, the name, and <c>.ogg</c>.</param>
    [ForMods]
    private void PlaySound(string name) => Session.Sounds.Request(name, channel: "menu");

    /// <summary>Closes the page.</summary>
    [ForMods]
    private void Close() => _closed = true;

    /// <summary>
    /// The language the game's words are shown in (#5942): the name of its file of words, as <c>spanish</c>, one of the languages
    /// folder's; none for English, the game's own.
    /// </summary>
    [ForMods]
    private string? Language => new Settings.PlayerSettings(Session.Configuration).Language;

    /// <summary>
    /// Asks the player to type words in the row <paramref name="row"/> (#5931), as a login's name or a room's code: the keys or a
    /// touch screen's keyboard go to them, shown beside the row as they are typed, in the case they are typed in, until they are
    /// entered, which tells <c>on_typed</c>, or put away by cancel, which leaves the row as it was.
    /// </summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="typed">The words there to begin with; none for none.</param>
    [ForMods]
    private void AskText(int row, string? typed = null)
    {
        PutTypingAway();
        string before = typed ?? "";
        var entry = new LineEdit
        {
            Name = "Typed", Text = before, Modulate = Colors.Transparent, MouseFilter = Control.MouseFilterEnum.Ignore,
            VirtualKeyboardEnabled = true, CaretColumn = before.Length,
        };
        entry.TextChanged += words => Rows.SetValue(row, words);
        AddChild(entry);
        _typing = (new Typing(entry, words =>
        {
            PutTypingAway();
            Typed(row, words);
        }, () =>
        {
            PutTypingAway();
            Rows.SetValue(row, before);
        }), row);
        Rows.SetValue(row, before);
        entry.GrabFocus();
        entry.Edit();
    }

    /// <summary>The player entered the words asked for in the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    /// <param name="text">The words, in the case they were typed in.</param>
    [AsksMods("on_typed")]
    private partial void Typed(int row, string text);

    /// <summary>Takes away the words being typed, where there are any.</summary>
    private void PutTypingAway()
    {
        _typing?.Typing.Entry.QueueFree();
        _typing = null;
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        Rows.Open(this, ScriptedScreen.Read(Session.Content, path).Name, MainMenu.Named(Session, MainMenuItem.Mods), MainMenuItem.Mods);
        Entered();
        Rows.Show();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        if (Rows.Going(this) is { } going)
            return going;

        // While words are typed the keys go to them, and the rest of the input only to putting the typing away.
        if (_typing is { } typing)
        {
            typing.Typing.Step(input);
            return this;
        }
        switch (Rows.Step(input))
        {
            case ScriptedRows.Asked.Back:
                _closed = true;
                break;
            case ScriptedRows.Asked.Chosen:
                Chosen(Rows.Chosen);
                break;
        }

        return _closed ? Rows.Goes(this, () => ModsMode.For(Session, mod), sceneToo: false) : this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }
}
