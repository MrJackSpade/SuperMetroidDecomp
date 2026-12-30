using Engine.Input;

namespace Game.Menus;

/// <summary>
/// What the working of a page's rows (<see cref="RowsAsk"/>) asks of the look that draws them: which row stands at the
/// pointer, a row flashed as a tap takes it, and the corner's buttons, which are not rows. A screen of the menus' modern
/// look gives its page's (<see cref="ModernScreen"/>); a page drawn in the cartridge's look gives its own.
/// </summary>
internal interface IRowsLook
{
    /// <summary>The corner's buttons; a pointer on one is on no row.</summary>
    CornerButtons Corner { get; }

    /// <summary>The row <paramref name="pointer"/> stands on, the first being 0; null where it is on none.</summary>
    int? RowAt(Pointer pointer);

    /// <summary>Flashes <paramref name="row"/>, the first being 0, taken by a tap (#4838).</summary>
    void Flash(int row);
}
