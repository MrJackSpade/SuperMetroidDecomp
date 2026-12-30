using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>
/// A mod's rows (<see cref="ScriptedRows"/>) in the menus' modern look: each with what it is set to, and beside them each
/// of its choices with what it does; BACK is the corner's, and the page the screen was come to from stands at its top.
/// The look says itself that the screen works, and goes back meanwhile.
/// </summary>
/// <param name="session">The game, whose text and sounds are used.</param>
/// <param name="movedTo">Told the row the cursor has come to, by its number from 1.</param>
internal sealed class ModernScriptedRows(GameSession session, Action<int> movedTo) : ScriptedRows(session, movedTo)
{
    private ModernScreen? _modern;
    private Func<GameMode>? _afterwards;
    private string _heading = "", _from = "";
    private MainMenuItem _under;

    /// <summary>Whether a tap's take of a row waits out its flash.</summary>
    private readonly RowsAsk _rows = new();

    /// <summary>Whether what the look shows has changed since it was last shown.</summary>
    private bool _stale;

    /// <summary>Whether the rows have been shown.</summary>
    private bool _shown;

    /// <summary>The row the cursor is on, the first being 0.</summary>
    private int Row { get; set; }

    /// <inheritdoc/>
    protected override bool AreShown => _shown;

    /// <inheritdoc/>
    protected override void Changed() => _stale = true;

    /// <inheritdoc/>
    public override void Open(GameMode screen, string name, string from, MainMenuItem under)
    {
        (_heading, _from, _under) = (name, from, under);
        _modern = new ModernScreen(screen, Session, depth: 10);
    }

    /// <inheritdoc/>
    public override void Show()
    {
        _shown = true;
        Stand(0);
    }

    /// <summary>Moves the cursor to <paramref name="row"/>, from nought, with the menus' sound of a move.</summary>
    private void MoveTo(int row)
    {
        Sound(Menu.MoveSound);
        Stand(row);
    }

    /// <summary>The cursor stands on <paramref name="row"/>, from nought: the code is told, and the page shown as it now is.</summary>
    private void Stand(int row)
    {
        Row = row;
        Stood(row);
        ShowModern();
    }

    /// <inheritdoc/>
    public override GameMode Goes(GameMode screen, Func<GameMode> then, bool sceneToo)
    {
        _afterwards = then;
        (_modern ?? throw NotOpen()).Leave(sceneToo);
        return screen;
    }

    /// <inheritdoc/>
    public override GameMode? Going(GameMode screen)
    {
        if (_afterwards is not { } then || _modern is not { } modern)
            return null;
        modern.Step();
        return modern.Gone ? then() : screen;
    }

    /// <summary>The words of a mod as the modern look has them: one line, those all in capitals in sentence case.</summary>
    private string Said(string words) => ModernWords.Cased(Session.Text, words.Replace('\n', ' '));

    /// <summary>What a mod says of a choice or a row, ended as a sentence, as the game's own explanations are.</summary>
    private string Told(string words) => Said(words) is { Length: > 0 } said && char.IsLetterOrDigit(said[^1]) ? said + "." : Said(words);

    private void ShowModern()
    {
        ModernScreen modern = _modern ?? throw NotOpen();
        _stale = false;
        string on = Said(Session.Text.Get("menu_on")), off = Said(Session.Text.Get("menu_off"));
        ModernRow RowOf(string name, int row)
        {
            string value = Said(Values.GetValueOrDefault(row, ""));
            if (!Choices.TryGetValue(row, out List<(string Value, string Says)>? given))
                // What is done with all that is set stands apart from it, and heavier.
                return new ModernRow(Said(name), value.Length > 0 ? ModernMark.None : ModernMark.Opens, value, Held: Busy, About: row == Row + 1 && Saying.Length > 0 ? Told(Saying) : null) { Acts = Choices.Count > 0 };
            (string Choice, string Says)[] choices = [.. given.Select(choice => (Said(choice.Value), Told(choice.Says)))];
            bool flips = choices.Length == 2 && choices.All(choice => choice.Choice == on || choice.Choice == off);
            return new ModernRow(Said(name), flips ? ModernMark.Switch : ModernMark.Choice, flips ? "" : value, On: flips && value == on, Held: Busy)
            {
                Help = new ModernHelp("", choices), HeldAsSet = true, Group = "",
            };
        }

        modern.Page.Show(new ModernSheet(_heading, [.. Names.Select((name, index) => RowOf(name, index + 1))], Row)
        {
            AboutStays = true, From = _from, Seen = (int)_under,
        });
    }

    /// <inheritdoc/>
    public override Asked Step(GameInput input)
    {
        ModernScreen modern = _modern ?? throw NotOpen();
        Turned = null;
        // As it now stands: a job done, or a value the code has set, since the last update.
        if (_stale)
            ShowModern();
        modern.Step();
        CornerButtons corner = modern.Corner;
        bool chooses = Choices.ContainsKey(Row + 1);
        var back = new CornerButtons.Button(Data.Controls.B, "menu_back");
        corner.Show(Busy ? [back] : [back, chooses ? new(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name) : MenuTop.Select]);
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B) || (input.Pointer.Pressed && modern.Page.TabAt(input.Pointer) is not null))
        {
            Sound(Data.Sounds.MenuBack);
            return Asked.Back;
        }

        if (Busy)
            return Asked.Nothing;
        // A press on a choice's marks steps it that way, and one on the corner's CHANGE; the buttons that step it are the page's own.
        bool StepsBack(bool taken)
        {
            if (!(taken && input.Pointer.At is { } at && modern.Page.StepAt(at) is < 0) && !(chooses && corner.TapsMark(input, GameAction.Left.Name)))
                return false;
            Turned = GameAction.MenuLeft;
            return true;
        }

        RowsAsk.Asked asked = _rows.Step(modern, input, () => Row, Names.Count, MoveTo, StepsBack,
            () => chooses ? input.Pointer.Pressed && corner.Pressed(input, GameAction.Left.Name) : corner.Pressed(input, Data.Controls.A));
        if (asked is not (RowsAsk.Asked.Taken or RowsAsk.Asked.TakenByPointer))
            return Asked.Nothing;
        Sound(Menu.SelectSound);
        Chosen = Row + 1;
        return Asked.Chosen;
    }
}
