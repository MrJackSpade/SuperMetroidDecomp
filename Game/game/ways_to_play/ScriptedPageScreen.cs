using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Game.Menus;
using Godot;

namespace Game.WaysToPlay;

/// <summary>
/// What a page of a mod's own (<see cref="ScriptedPage"/>) is on the screen, apart from what its code may read, set and
/// answer: its data file and the mod it was opened from, its rows, the words typed in one, and its going back to the mod's page.
/// </summary>
public abstract partial class ScriptedPageScreen : GameMode, IHasModCode
{
    /// <summary>Its data file, in <see cref="ScriptedPage.Folder"/>.</summary>
    private string _path = "";

    /// <summary>The mod, by its id, whose page it was opened from.</summary>
    private string _mod = "";

    /// <summary>The page's rows; null until they are first asked for.</summary>
    private ScriptedRows? _rows;

    /// <summary>Whether the code has closed the page, which then goes back to the mod's.</summary>
    private bool _closed;

    /// <summary>The words the code asked for in a row, while they are typed, and the row's number; none otherwise.</summary>
    private (Typing Typing, int Row)? _typing;

    /// <summary>
    /// The page whose data file is <paramref name="path"/>, opened from the page of <paramref name="mod"/>: made as the class
    /// whose members its code answers, which its data names.
    /// </summary>
    /// <param name="path">Its data file, in <see cref="ScriptedPage.Folder"/>.</param>
    /// <param name="mod">The mod, by its id, whose page it was opened from.</param>
    /// <returns>The page, not yet in control.</returns>
    public static ScriptedPage Of(string path, string mod)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(mod);
        var page = (ScriptedPage)ModClass.For(typeof(ScriptedPage)).Make();
        ScriptedPageScreen screen = page;
        (screen._path, screen._mod) = (path, mod);
        return page;
    }

    /// <inheritdoc/>
    (ContentLibrary Content, string File)? IHasModCode.ModCode =>
        HasTakenControl ? (Session.Content, ScriptedScreen.Read(Session.Content, _path).Code) : null;

    /// <summary>Its rows, made as they are first asked for.</summary>
    private protected ScriptedRows Rows => _rows ??= ScriptedRows.For(Session, OptionsMenuLook.ScreenWidth - 7 * OptionsMenuLook.CellWidth, MovedTo);

    /// <summary>The page is opened: its rows are added here.</summary>
    protected abstract void Entered();

    /// <summary>The row <paramref name="row"/> was chosen, by the number it was added as.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    protected abstract void Chosen(int row);

    /// <summary>The cursor has come to the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    protected abstract void MovedTo(int row);

    /// <summary>The player entered the words asked for in the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    /// <param name="text">The words, in the case they were typed in.</param>
    protected abstract void Typed(int row, string text);

    /// <summary>Has the page go back to the mod's, as the update ends.</summary>
    private protected void MarkClosed() => _closed = true;

    /// <summary>
    /// Has the player type words in the row <paramref name="row"/>, beginning with <paramref name="typed"/>, in place of any
    /// being typed: shown beside the row as they are typed, until they are entered, which tells <see cref="Typed"/>, or put
    /// away, which leaves the row as it was.
    /// </summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="typed">The words there to begin with; none for none.</param>
    private protected void BeginTyping(int row, string? typed)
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

    /// <summary>Takes away the words being typed, where there are any.</summary>
    private void PutTypingAway()
    {
        _typing?.Typing.Entry.QueueFree();
        _typing = null;
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        Rows.Open(this, ScriptedScreen.Read(Session.Content, _path).Name, MainMenu.Named(Session, MainMenuItem.Mods), MainMenuItem.Mods);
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

        return _closed ? Rows.Goes(this, () => ModsMode.For(Session, _mod), sceneToo: false) : this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        (this as IModded)?.LetGoOfCode();
    }
}
