using Engine.Input;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// Moving a mod in the order on INSTALLED itself, so that where it stands among the others is seen as it moves: Y MOVE picks
/// up the mod the cursor is on, and its row says MOVING. Up and down carry it a place, the list laid out again in the new
/// order each time; A, or Y again, puts it down where it is, and a press on another row puts it down there. B puts it back
/// where it was picked up. The mods are laid over the assets again once it is put down in another place.
/// </summary>
public partial class ModsMode
{
    /// <summary>The mod carried, by its id, and the place in the order it was picked up from; none while none is.</summary>
    private (string Id, int From)? _carrying;

    /// <summary>Takes the update's input for the mod carried: nothing else on the page is taken meanwhile.</summary>
    private void StepCarrying((string Id, int From) carrying, GameInput input)
    {
        CornerButtons corner = _corner ?? throw NotShown();
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
        {
            CarryTo(carrying.Id, carrying.From, sounded: false);
            _carrying = null;
            Sound(_ => Data.Sounds.MenuBack);
            ShowRows(_row);
            return;
        }

        if (input.WasPressed(GameAction.Confirm) || corner.Pressed(input, Data.Controls.A) || corner.Pressed(input, Data.Controls.Y))
        {
            PutDown(carrying);
            return;
        }

        // A click, or a tap, on a row puts the mod down in that row's place; a finger put down to drag is no press.
        if (input.Pointer.Pressed && (input.Touches.Count == 0 || input.Pointer.Tapped) && !corner.On(input.Pointer) && RowAt(input.Pointer) is { } pressed)
        {
            CarryTo(carrying.Id, pressed, sounded: false);
            PutDown(carrying);
            return;
        }

        int by = input.WasAsked(GameAction.MenuUp) ? -1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (by != 0)
            CarryTo(carrying.Id, Math.Clamp(_row + by, 0, _shown.Length - 1), sounded: true);
    }

    /// <summary>Moves the mod <paramref name="id"/>, on the row the cursor is on, to the place <paramref name="to"/>, the cursor with it.</summary>
    private void CarryTo(string id, int to, bool sounded)
    {
        if (to == _row)
            return;
        Mods.Move(id, to - _row);
        _row = to;
        if (sounded)
            Sound(menu => menu.MoveSound);
        ShowRows(_row);
    }

    /// <summary>Puts the mod carried down where it now stands, laying the mods again where that is not where it was.</summary>
    private void PutDown((string Id, int From) carrying)
    {
        _carrying = null;
        Sound(menu => menu.SelectSound);
        if (_row != carrying.From)
            Changed(null);
        else
            ShowRows(_row);
    }
}
