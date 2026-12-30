using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Godot;
using Game.Loading;

namespace Game.Menus;

/// <content>
/// What the presses do on each page: the first, which saved game, where to copy to, and yes or no.
/// </content>
public partial class FileSelectMode
{
    /// <summary>Moves on the first page: the cursor up and down its rows, and what confirming and cancelling do.</summary>
    /// <param name="input">The update's input: the menus' directions, confirm, going back and the pointer are read.</param>
    private void StepMain(GameInput input)
    {
        // With nothing saved there is nothing to copy or clear, and the cursor passes those rows by. IMPORT, on EXIT's
        // row, is there either way (#4944).
        int[] games = [.. Enumerable.Range(0, SavedGames)];
        int[] rows = AnySaved ? [.. games, CopyRow, ClearRow, ExitRow, ImportRow] : [.. games, ExitRow, ImportRow];

        (int? pointed, bool taken) = Pointed(input, rows);
        if (pointed is { } row && row != _row)
            MoveTo(row);
        else if (!taken && (input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)))
        {
            int at = Array.IndexOf(rows, _row);
            int step = input.WasAsked(GameAction.MenuUp) ? rows.Length - 1 : 1;
            MoveTo(at < 0 ? ExitRow : rows[(at + step) % rows.Length]);
        }

        if (input.AsksBack)
        {
            // The old game asks for the cursor's sound twice as cancel leaves.
            MoveSound();
            MoveSound();
            FadeOutTo(static () => new TitleMode());
            return;
        }

        if (!taken && !Confirms(input))
            return;
        if (_row < SavedGames)
        {
            Session.Slot = _row + 1;
            TakeSlotMaps(Session, _keptMaps);
            Sound(screen => screen.SelectSound);
            FrameTimeline turn = Timelines().Get("helmet_turn");
            _helmets[_row].Play(turn);
            _turnLeft = turn.Steps.Sum(step => step.Updates);
            _asking = Asking.HelmetTurns;
            return;
        }

        MoveSound();
        if (_row == CopyRow)
            FadeOutTo(() => BeginData(Asking.CopyFrom));
        else if (_row == ClearRow)
            FadeOutTo(() => BeginData(Asking.ClearWhich));
        else if (_row == ImportRow)
            FadeOutTo(() => ImportSaveMode.For(Session, Math.Clamp(Session.Slot, 1, SavedGames) - 1));
        else
            FadeOutTo(static () => new TitleMode());
    }

    /// <summary>Moves on a page that asks which saved game: only ones that hold something can be pointed at, and the way out.</summary>
    /// <param name="input">The update's input; going back, or confirming on the way out, leads to the main page.</param>
    private void StepWhich(GameInput input)
    {
        bool up = input.WasAsked(GameAction.MenuUp);
        (int? pointed, bool taken) = Pointed(input, [.. Enumerable.Range(0, DataExitRow + 1).Where(row => row == DataExitRow || Session.Saves.Has(row + 1))]);
        if (pointed is { } marked && marked != _dataRow)
        {
            MoveTo(marked);
        }
        else if (!taken && (up || input.WasAsked(GameAction.MenuDown)))
        {
            // Up wins when both are pressed.
            for (int row = _dataRow + (up ? -1 : 1); row >= 0 && row <= DataExitRow; row += up ? -1 : 1)
            {
                if (row != DataExitRow && !Session.Saves.Has(row + 1))
                    continue;
                MoveTo(row);
                break;
            }
        }

        bool confirmed = taken || Confirms(input);
        if (input.AsksBack || (confirmed && _dataRow == DataExitRow))
        {
            MoveSound();
            FadeOutTo(BackToMain);
            return;
        }

        if (!confirmed)
            return;
        MoveSound();
        _from = _dataRow;
        if (_asking == Asking.CopyFrom)
        {
            _dataRow = CopyTargets[0];
            Show(Asking.CopyTo);
        }
        else
        {
            _yes = true;
            Show(Asking.ClearConfirm);
        }
    }

    /// <summary>The rows the cursor can point at when it asks what to copy over: the other two saved games, and the way out.</summary>
    private int[] CopyTargets => [.. Enumerable.Range(0, SavedGames).Where(game => game != _from), DataExitRow];

    /// <summary>Moves on the page that asks which saved game to copy over.</summary>
    /// <param name="input">The update's input; going back leads to the page before, and confirming on the way out to the main one.</param>
    private void StepCopyTo(GameInput input)
    {
        int[] rows = CopyTargets;
        int at = Array.IndexOf(rows, _dataRow);
        (int? pointed, bool taken) = Pointed(input, rows);

        // The cursor stops at the first row and at the last.
        int next = input.WasAsked(GameAction.MenuUp) ? Math.Max(0, at - 1) : input.WasAsked(GameAction.MenuDown) ? Math.Min(rows.Length - 1, at + 1) : at;
        if (pointed is { } marked && marked != _dataRow)
            MoveTo(marked);
        else if (next != at && !taken)
            MoveTo(rows[next]);

        if (input.AsksBack)
        {
            MoveSound();
            _dataRow = _from;
            Show(Asking.CopyFrom);
            return;
        }

        if (!taken && !Confirms(input))
            return;
        MoveSound();
        if (_dataRow == DataExitRow)
        {
            FadeOutTo(BackToMain);
            return;
        }

        _to = _dataRow;
        _yes = true;
        Show(Asking.CopyConfirm);
    }

    /// <summary>Moves on a page that asks whether: up and down change the answer, cancelling is no.</summary>
    /// <param name="input">The update's input; an answer of yes copies or clears on the spot.</param>
    private void StepConfirm(GameInput input)
    {
        // The answers are rows of their own, yes above no.
        (int? pointed, bool taken) = Pointed(input, [0, 1]);
        if (pointed is { } answer && answer == 0 != _yes)
        {
            _yes = answer == 0;
            MoveSound();
            PlaceCursor();
            if (!taken)
                return;
        }
        else if (!taken && (input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)))
        {
            _yes = !_yes;
            MoveSound();
            PlaceCursor();
            return;
        }

        bool declined;
        if (input.AsksBack)
        {
            MoveSound();
            declined = true;
        }
        else if (taken || Confirms(input))
        {
            Sound(screen => screen.ConfirmSound);
            declined = !_yes;
        }
        else
        {
            return;
        }

        bool copying = _asking == Asking.CopyConfirm;
        if (declined)
        {
            _dataRow = copying ? _to : _from;
            Show(copying ? Asking.CopyTo : Asking.ClearWhich);
            return;
        }

        if (copying)
        {
            Session.Saves.Copy(_from + 1, _to + 1);
        }
        else
        {
            // Clearing a file starts a new one, as the cartridge has it: every copy of the explored map it keeps is
            // cleared, and the live map is loaded from one that is now empty.
            Session.Saves.Clear(_from + 1);
            _keptMaps.ClearAll();
        }
        Show(copying ? Asking.CopyDone : Asking.ClearDone);
    }

    /// <summary>Whether a choice is confirmed: by confirm or by the pause button, the cartridge's A or Start.</summary>
    /// <param name="input">The update's input, of which only what was newly pressed counts.</param>
    private static bool Confirms(GameInput input) => input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause);

    /// <summary>
    /// The row the pointer asks for on the page shown, of <paramref name="rows"/>, those the cursor can be on: the row it
    /// marks, as it moves onto it or presses it, and whether it takes it (<see cref="Pointer.Asks"/>).
    /// </summary>
    /// <param name="input">The update's input, of which the pointer is read.</param>
    /// <param name="rows">The rows that answer it; over any other it asks for nothing.</param>
    /// <returns>The row marked, null for none; and whether it is taken, for a tap only once its flash has played.</returns>
    private (int? Marks, bool Takes) Pointed(GameInput input, IReadOnlyCollection<int> rows)
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        int[] rowsDown = RowsDown();
        Vector2? beside = input.Pointer.Beside(cursor);
        int? over = CursorRows.At(beside, rowsDown, OptionsMenuLook.ScreenWidth);

        // IMPORT shares EXIT's row, half the screen across (#4944): the pointer on that row from IMPORT's cursor on points at it.
        if (_asking == Asking.Main && over == ExitRow && beside is { } on && on.X >= Place("cursor_import").X.Whole)
            over = ImportRow;
        (int? marks, bool takes) = input.Pointer.Asks(over is { } row && rows.Contains(row) ? row : null);

        // A tap flashes what it takes, and takes it once the flash has played (#4838): IMPORT flashes the row it shares.
        takes = _tapTake.Taken(takes, input.Pointer.Tapped, () => CursorRows.Flash(cursor.GetParent(), rowsDown,
            (marks ?? throw new InvalidOperationException("A tap took no row.")) == ImportRow ? ExitRow : marks.Value, OptionsMenuLook.ScreenWidth));
        return (marks, takes);
    }

    /// <summary>
    /// Where the cursor stands down the page shown beside each of its rows, top to bottom: on the first page the saved
    /// games, copying, clearing and leaving (IMPORT, on leaving's row, is found across it, <see cref="Pointed"/>); on a page that asks whether, yes and no; on the others the saved games and
    /// the way out.
    /// </summary>
    private int[] RowsDown()
    {
        FileSelectData data = ScreenData();
        return _asking switch
        {
            Asking.Main => [.. data.MainSlots.Take(SavedGames).Select(slot => slot.Cursor.Y), .. new[] { "cursor_copy", "cursor_clear", "cursor_exit" }.Select(Down)],
            Asking.CopyConfirm or Asking.ClearConfirm => [Down("cursor_yes"), Down("cursor_no")],
            _ => [.. data.DataSlots.Take(SavedGames).Select(slot => slot.Cursor.Y), Down("cursor_data_exit")],
        };

        int Down(string place) => data.Places[place].Y;
    }

    /// <summary>Moves the cursor onto <paramref name="row"/> of the page shown, with the sound of it moving.</summary>
    /// <param name="row">Which row, the first being 0; the main page's rows are remembered apart from the others'.</param>
    private void MoveTo(int row)
    {
        if (_asking == Asking.Main)
            _row = row;
        else
            _dataRow = row;
        MoveSound();
        PlaceCursor();
    }
}
