using Engine.Input;
using Engine.Ui;
using Game.Data;

namespace Game.Menus;

/// <summary>
/// How the player works the rows of a menu's page, an update at a time: the pointer marks the row it moves onto, and a
/// press there takes it; a tap flashes what it takes, and takes it once the flash has played (#4838); up and down go round
/// the rows, up winning when both are asked; and confirm, pause or the corner's A takes the row marked. The screen keeps
/// which row it is on, and says what a take does. What a page does otherwise it sets as it makes this, each setting
/// beginning as the pages of the menus' modern look (<see cref="ModernPage"/>) that list rows one under another have it.
/// Where the rows stand, and how one flashes, is the look's (<see cref="IRowsLook"/>).
/// </summary>
internal sealed class RowsAsk
{
    /// <summary>What the player asked of the rows in an update.</summary>
    public enum Asked
    {
        /// <summary>Nothing that moves off the row or takes it.</summary>
        Nothing,

        /// <summary>The buttons moved to another row.</summary>
        Moved,

        /// <summary>The pointer took the row it is on, by a press or by a tap whose flash has played.</summary>
        TakenByPointer,

        /// <summary>A button took the row marked.</summary>
        Taken,

        /// <summary>The screen took the update for something of its own beside the rows: the pointer's press, or what it does before the buttons move.</summary>
        Aside,

        /// <summary>The pointer moved the cursor to a row it did not take, which ended the update (<see cref="MarkEnds"/>).</summary>
        Marked,
    }

    /// <summary>What a row the pointer marks is to the buttons' move on the same update.</summary>
    public enum PointerMark
    {
        /// <summary>Nothing: the buttons move from the row the pointer marked.</summary>
        BesideButtons,

        /// <summary>The update's move, where it moved the cursor: the buttons then move nothing.</summary>
        ForButtonsWhereItMoves,

        /// <summary>The update's move, though the cursor was on the row already: the buttons then move nothing.</summary>
        ForButtons,
    }

    /// <summary>A take a tap asked for, waiting out its flash: the screen's own where its pages share one.</summary>
    public TapTake Tap { get; init; } = new();

    /// <summary>What a row the pointer marks is to the buttons' move.</summary>
    public PointerMark Mark { get; init; }

    /// <summary>Whether the update ends on a row the pointer moved the cursor to and did not take.</summary>
    public bool MarkEnds { get; init; }

    /// <summary>Whether a move by the buttons ends the update; else the row moved to may be taken on it.</summary>
    public bool MoveEnds { get; init; } = true;

    /// <summary>Whether the cursor stops at the first row and at the last, where it otherwise goes round.</summary>
    public bool StopsAtEnds { get; init; }

    /// <summary>Whether the rows stand side by side: left goes to the first and right to the last, left winning, and up and down do nothing.</summary>
    public bool SideBySide { get; init; }

    /// <summary>Whether the buttons move the cursor on the update the pointer takes a row, which is then the row taken.</summary>
    public bool MovesThoughTaken { get; init; }

    /// <summary>Whether a tap flashes the row it takes and takes it once the flash has played; else it takes it at once, as a click does.</summary>
    public bool TapFlashes { get; init; } = true;

    /// <summary>Whether the pause button takes the row marked, as confirm does.</summary>
    public bool PauseTakes { get; init; } = true;

    /// <summary>Plays one update of the rows <paramref name="look"/> shows.</summary>
    /// <param name="look">Where the rows stand, and the corner's buttons, which are not rows: a screen of the modern look, or a page's own.</param>
    /// <param name="input">The update's input.</param>
    /// <param name="row">The row the screen is on, asked again after each move.</param>
    /// <param name="rows">How many rows there are.</param>
    /// <param name="moveTo">Moves the screen to a row, with its sound.</param>
    /// <param name="aside">Asked once the pointer has marked its row, with whether it pressed there: whether the screen takes the update for something of its own.</param>
    /// <param name="cornerTakes">Whether the corner's button takes the row marked; the corner's A where none is given.</param>
    /// <param name="moveAsked">The row the buttons ask to move to, where the screen says it itself; null where they ask for none.</param>
    /// <param name="beforeMove">Asked once a tap's take is settled, before the buttons move, with whether the pointer takes its row: whether the screen takes the update for something of its own.</param>
    public Asked Step(IRowsLook look, GameInput input, Func<int> row, int rows, Action<int> moveTo, Func<bool, bool>? aside = null, Func<bool>? cornerTakes = null,
        Func<int?>? moveAsked = null, Func<bool, bool>? beforeMove = null)
    {
        CornerButtons corner = look.Corner;
        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : look.RowAt(input.Pointer));
        bool marked = false;
        if (pointed is { } at && at != row())
        {
            moveTo(at);
            marked = true;
        }

        if (aside?.Invoke(taken) == true)
            return Asked.Aside;
        if (TapFlashes)
            taken = Tap.Taken(taken, input.Pointer.Tapped, () => look.Flash(row()));
        if (marked && !taken && MarkEnds)
            return Asked.Marked;
        if (beforeMove?.Invoke(taken) == true)
            return Asked.Aside;
        bool markMoves = Mark switch
        {
            PointerMark.ForButtons => pointed is not null,
            PointerMark.ForButtonsWhereItMoves => marked,
            _ => false,
        };
        bool moved = false;
        if ((!taken || MovesThoughTaken) && !markMoves && (moveAsked is null ? MoveAsked(input, row(), rows) : moveAsked()) is { } to)
        {
            moveTo(to);
            if (MoveEnds)
                return Asked.Moved;
            moved = true;
        }

        if (taken)
            return Asked.TakenByPointer;
        if (input.WasPressed(GameAction.Confirm) || (PauseTakes && input.WasPressed(GameAction.Pause)) || (cornerTakes?.Invoke() ?? corner.Pressed(input, Controls.A)))
            return Asked.Taken;
        return moved ? Asked.Moved : Asked.Nothing;
    }

    /// <summary>The row the buttons ask to move to from row <paramref name="at"/> of <paramref name="rows"/>; null where they ask for none.</summary>
    private int? MoveAsked(GameInput input, int at, int rows)
    {
        if (SideBySide)
        {
            int? side = input.WasAsked(GameAction.MenuLeft) ? 0 : input.WasAsked(GameAction.MenuRight) ? rows - 1 : null;
            return side == at ? null : side;
        }

        if (StopsAtEnds)
        {
            int next = input.WasAsked(GameAction.MenuUp) ? Math.Max(0, at - 1) : input.WasAsked(GameAction.MenuDown) ? Math.Min(rows - 1, at + 1) : at;
            return next == at ? null : next;
        }

        int move = input.WasAsked(GameAction.MenuUp) ? rows - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        return move == 0 ? null : (at + move) % rows;
    }
}
