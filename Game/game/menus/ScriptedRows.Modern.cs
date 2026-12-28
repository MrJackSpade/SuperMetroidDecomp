using Engine.Core;
using Engine.Input;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// The rows in the modern look: each with what it is set to, and beside them each of
/// its choices with what it does; BACK is the corner's, and the page the screen was come to from stands at its top.
/// </summary>
internal sealed partial class ScriptedRows
{
    private readonly Dictionary<int, List<(string Value, string Says)>> _choices = [];
    private ModernScreen? _modern;
    private Func<GameMode>? _afterwards;
    private string _heading = "", _from = "";
    private MainMenuItem _under;

    /// <summary>Whether a tap's take of a row waits out its flash.</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>The row the cursor is on, the first being 0.</summary>
    private int Row => (_cursor ?? throw NotOpen()).Row;

    /// <summary>Whether the screen is at work and its rows are held until it is done.</summary>
    public bool Busy
    {
        get => _busy;
        set => (_stale, _busy) = (_stale || value != _busy, value);
    }

    private bool _busy;

    /// <summary>Whether what the modern look shows has changed since it was last shown.</summary>
    private bool _stale;

    /// <summary>Whether the rows are in the modern look, which says itself that the screen works and goes back meanwhile.</summary>
    public bool Modern => _modern is not null;

    /// <summary>Which way the row the cursor is on was stepped by a press on its marks in this update, for the code to be told as of left or right; null for none.</summary>
    public GameAction? Turned { get; private set; }

    /// <summary>Gives the row <paramref name="row"/> a choice shown as <paramref name="value"/>, which does what <paramref name="says"/> says.</summary>
    /// <exception cref="ArgumentException">There is no such row.</exception>
    public void AddChoice(int row, string value, string says)
    {
        if (row < 1 || row > _names.Count)
            throw new ArgumentException($"There is no row {row}.");
        if (!_choices.TryGetValue(row, out List<(string, string)>? choices))
            _choices[row] = choices = [];
        choices.Add((value, says));
        _stale = true;
    }

    /// <summary>Hands over to what <paramref name="then"/> gives: at once, or once the modern look has gone, with its scene where <paramref name="sceneToo"/>.</summary>
    public GameMode Goes(GameMode screen, Func<GameMode> then, bool sceneToo)
    {
        if (_modern is not { } modern)
            return then();
        _afterwards = then;
        modern.Leave(sceneToo);
        return screen;
    }

    /// <summary>While the modern look goes away: <paramref name="screen"/>, then what follows it. Null while the screen is still the player's.</summary>
    public GameMode? Going(GameMode screen)
    {
        if (_afterwards is not { } then || _modern is not { } modern)
            return null;
        modern.Step();
        return modern.Gone ? then() : screen;
    }

    /// <summary>The words of a mod as the modern look has them: one line, those all in capitals in sentence case.</summary>
    private static string Said(string words) => ModernWords.Cased(words.Replace('\n', ' '));

    /// <summary>What a mod says of a choice or a row, ended as a sentence, as the game's own explanations are.</summary>
    private static string Told(string words) => Said(words) is { Length: > 0 } said && char.IsLetterOrDigit(said[^1]) ? said + "." : Said(words);

    private void ShowModern()
    {
        if (_modern is not { } modern)
            return;
        _stale = false;
        string on = Said((_session ?? throw NotOpen()).Text.Get("menu_on")), off = Said(_session.Text.Get("menu_off"));
        ModernRow RowOf(string name, int row)
        {
            string value = Said(_values.GetValueOrDefault(row, ""));
            if (!_choices.TryGetValue(row, out List<(string Value, string Says)>? given))
                // What is done with all that is set stands apart from it, and heavier.
                return new ModernRow(Said(name), value.Length > 0 ? ModernMark.None : ModernMark.Opens, value, Held: Busy, About: row == Row + 1 && _saying.Length > 0 ? Told(_saying) : null) { Acts = _choices.Count > 0 };
            (string Choice, string Says)[] choices = [.. given.Select(choice => (Said(choice.Value), Told(choice.Says)))];
            bool flips = choices.Length == 2 && choices.All(choice => choice.Choice == on || choice.Choice == off);
            return new ModernRow(Said(name), flips ? ModernMark.Switch : ModernMark.Choice, flips ? "" : value, On: flips && value == on, Held: Busy)
            {
                Help = new ModernHelp("", choices), HeldAsSet = true, Group = "",
            };
        }

        modern.Page.Show(new ModernSheet(_heading, [.. _names.Select((name, index) => RowOf(name, index + 1))], Row)
        {
            AboutStays = true, From = _from, Seen = (int)_under,
        });
    }

    private Asked StepModern(ModernScreen modern, GameInput input)
    {
        Turned = null;
        // As it now stands: a job done, or a value the code has set, since the last update.
        if (_stale)
            ShowModern();
        modern.Step();
        CornerButtons corner = modern.Corner;
        bool chooses = _choices.ContainsKey(Row + 1);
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
        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : modern.Page.RowAt(input.Pointer));
        if (pointed is { } row && row != Row)
            _cursor!.MoveTo(row);
        // A press on a choice's marks steps it that way, and one on the corner's CHANGE; the buttons that step it are the page's own.
        if ((taken && input.Pointer.At is { } at && modern.Page.StepAt(at) is < 0) || (chooses && corner.TapsMark(input, GameAction.Left.Name)))
        {
            Turned = GameAction.MenuLeft;
            return Asked.Nothing;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => modern.Page.Flash(Row));
        int move = input.WasAsked(GameAction.MenuUp) ? _names.Count - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            _cursor!.MoveTo((Row + move) % _names.Count);
            return Asked.Nothing;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause) && !(chooses ? input.Pointer.Pressed && corner.Pressed(input, GameAction.Left.Name) : corner.Pressed(input, Data.Controls.A)))
            return Asked.Nothing;
        Sound((_data ?? throw NotOpen()).SelectSound);
        Chosen = Row + 1;
        return Asked.Chosen;
    }
}
