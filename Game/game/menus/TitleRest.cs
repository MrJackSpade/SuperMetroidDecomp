namespace Game.Menus;

/// <summary>
/// The title at rest, but in a movie: it offers to begin (Start, confirm, or the pointer
/// anywhere), with MODS, SETTINGS and QUIT in its corner, each marked with a button of the game's own, and UPDATE in the
/// top right once a newer full release is known. QUIT, or going back, asks first whether to quit, NO chosen, so that a stray press does not leave the game: left and right choose, confirm or Start takes the choice, and going back, or QUIT again, closes
/// the box.
/// </summary>
/// <param name="Asking">Whether it is asking whether to quit.</param>
/// <param name="YesChosen">Whether YES is chosen in the box that asks.</param>
public readonly record struct TitleRest(bool Asking = false, bool YesChosen = false)
{
    /// <summary>
    /// What the title does with one update's press: where it stands after it, where it goes on to and the sound it
    /// makes. The settings' button wins over going back, as the two share a key on the keys.
    /// </summary>
    /// <param name="press">What was pressed and pointed at in the update.</param>
    /// <param name="updateOffered">Whether UPDATE is shown; while it is not, its button does nothing.</param>
    public (TitleRest Next, TitleTake Take, TitleSound Sound) After(TitlePress press, bool updateOffered)
    {
        if (!Asking)
        {
            if (press.Settings || press.Taken == TitleSpot.Settings)
                return (this, TitleTake.Settings, TitleSound.Select);
            if (press.Mods || press.Taken == TitleSpot.Mods)
                return (this, TitleTake.Mods, TitleSound.Select);
            if (updateOffered && (press.Update || press.Taken == TitleSpot.Update))
                return (this, TitleTake.Update, TitleSound.Select);
            if (press.Quit || press.Back || press.Taken == TitleSpot.Quit)
                return (new TitleRest(Asking: true), TitleTake.None, TitleSound.Select);
            if (press.Start || press.Taken == TitleSpot.Elsewhere)
                return (this, TitleTake.SavedGames, TitleSound.Select);
            return (this, TitleTake.None, TitleSound.None);
        }

        if (press.Taken is TitleSpot.Yes)
            return (this with { YesChosen = true }, TitleTake.Quit, TitleSound.Select);
        if (press.Taken is TitleSpot.No || press.Back || press.Quit)
            return (default, TitleTake.None, TitleSound.Select);
        if (press.Start)
            return YesChosen ? (this, TitleTake.Quit, TitleSound.Select) : (default, TitleTake.None, TitleSound.Select);
        bool yes = press.Marked switch
        {
            TitleSpot.Yes => true,
            TitleSpot.No => false,
            _ => press.Across ? !YesChosen : YesChosen,
        };
        return yes == YesChosen ? (this, TitleTake.None, TitleSound.None) : (this with { YesChosen = yes }, TitleTake.None, TitleSound.Move);
    }

    /// <summary>
    /// How the corner's buttons are marked: with the game's own buttons' glyphs, as play marks them, except on a phone
    /// or tablet played by touch, with no controller connected (a handheld's own controls are one).
    /// </summary>
    /// <param name="controllerConnected">Whether any controller is connected, played on or not.</param>
    /// <param name="mobile">Whether the game runs on a phone's or tablet's system.</param>
    public static TitleMark MarkOf(bool controllerConnected, bool mobile) =>
        controllerConnected || !mobile ? TitleMark.Glyph : TitleMark.None;
}
