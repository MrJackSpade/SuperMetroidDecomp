namespace Game;

/// <summary>
/// The slide of the pause screen as a page is turned: whether the screen as it shows is held, to slide away as the page
/// turned to is put in place; which way it slides; and how many more updates the page turned to slides in for. What is
/// held and what moves it are the pause screen's.
/// </summary>
internal sealed class PauseSlide
{
    /// <summary>How many more updates of a page sliding in take nothing from the player, counted in the game's updates.</summary>
    private int _left;

    /// <summary>Whether the page showing is held, to slide away as the page turned to is put in place.</summary>
    internal bool Held { get; private set; }

    /// <summary>Whether the page is turned forward, by R, the screen then sliding that way, or back.</summary>
    internal bool Forward { get; private set; }

    /// <summary>Notes which way the page is turned, before the screen is held.</summary>
    /// <param name="forward">Whether it is turned forward, by R, or back.</param>
    internal void Toward(bool forward) => Forward = forward;

    /// <summary>Notes the screen held, to slide away the way the page is turned.</summary>
    /// <param name="forward">Whether it is turned forward, by R, or back.</param>
    internal void Hold(bool forward) => (Held, Forward) = (true, forward);

    /// <summary>The screen held slides away and is held no more, and the page turned to slides in for <paramref name="updates"/>.</summary>
    /// <param name="updates">How many updates the page takes to slide in.</param>
    internal void Begin(int updates) => (Held, Forward, _left) = (false, false, updates);

    /// <summary>The page turned to is taken as slid in, whatever was left of its slide.</summary>
    internal void EndIn() => _left = 0;

    /// <summary>Plays an update of a page sliding in, where one still is, and says whether one was.</summary>
    internal bool StepIn()
    {
        if (_left == 0)
            return false;
        _left--;
        return true;
    }
}
