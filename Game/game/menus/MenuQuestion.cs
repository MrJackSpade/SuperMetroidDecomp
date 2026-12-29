using System.Globalization;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// A question asked in the place of a menu's page, answered by what it asks to do or by leaving it be, which is chosen first, so
/// that a stray press does nothing; going back leaves it be.
/// </summary>
internal sealed class MenuQuestion
{
    private static readonly CornerButtons.Button[] Buttons = [new(Data.Controls.B, "mods_cancel"), new(Data.Controls.A, "mods_confirm")];

    private readonly ModernScreen _screen;
    private readonly GameText _text;
    private readonly string _asks;
    private readonly string? _costs;
    private readonly Action _moved, _selected, _declined;
    private bool _yes, _left;

    /// <summary>Asks the words named <paramref name="asks"/>, saying under them those named <paramref name="costs"/>.</summary>
    public MenuQuestion(ModernScreen screen, GameText text, string asks, Action moved, Action selected, Action declined, string? costs = null)
    {
        (_screen, _text, _asks, _moved, _selected, _declined, _costs) = (screen, text, asks, moved, selected, declined, costs);
        Show();
    }

    /// <summary>The answer <paramref name="input"/> goes to, of two side by side: whether the first; null where it goes to neither.</summary>
    public static bool? Turned(GameInput input) => input.WasAsked(GameAction.MenuLeft) ? true : input.WasAsked(GameAction.MenuRight) ? false : null;

    /// <summary>Plays one update; the answer, once there is one: no, the page then back in its place, or yes, once all has gone dark.</summary>
    public bool? Step(GameInput input)
    {
        if (_left)
            return _screen.Ended ? true : null;
        CornerButtons corner = _screen.Corner;
        corner.Show(Buttons);
        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : _screen.Page.RowAt(input.Pointer));
        bool yes = pointed is { } row ? row == 0 : Turned(input) ?? _yes;
        if (yes != _yes)
        {
            _yes = yes;
            _moved();
            Show();
        }

        bool back = input.AsksBack || corner.Pressed(input, Data.Controls.B);
        if (!back && !taken && !input.WasPressed(GameAction.Confirm) && !corner.Pressed(input, Data.Controls.A))
            return null;
        if (!back && _yes)
        {
            _selected();
            _left = true;
            _screen.End();
            return null;
        }

        _declined();
        _screen.Page.Ask(null);
        return false;
    }

    private void Show() => _screen.Page.Ask(new ModernSheet(_text.Get(_asks), Answers(_text, "menus_quit"), _yes ? 0 : 1) { Asks = true, Notice = _costs is { } costs ? _text.Get(costs) : null });

    /// <summary>The two answers: what is asked about, by the words named <paramref name="does"/>, and leaving it be.</summary>
    public static ModernRow[] Answers(GameText text, string does) => [new(ModernWords.Cased(text.Get(does))), new(ModernWords.Cased(text.Get("mods_cancel")))];
}
