using Godot;

namespace Game.Menus;

/// <summary>
/// When and how the map of a saved game in the style of the HUD (<see cref="VisorSaveMap"/>) moves, by the updates it has been shown: the
/// planet comes up, its land in colour, then the name of the area saved in; the areas' maps light up across it from the place
/// saved at; and the view closes in on that area until its map is at its own
/// size, its name going to its place over it. Once the game is taken up the map closes onto the HUD's own, and has turned into it as it gets there.
/// With REDUCED MOTION on each picture fades out before the next fades in.
/// </summary>
/// <remarks>Its times are its data's (<see cref="HudSaveMapMotionData"/>), which each of these is given.</remarks>
public static class VisorSaveMapMotion
{
    /// <summary>The update after the view begins to close in on which the words come up, as <paramref name="at"/> has it.</summary>
    public static int WordsAfter(HudSaveMapMotionData at) => at.ClosesInFor - at.WordsBeforeClosedIn;

    /// <summary>The update after the view begins to close in from which the area's map takes an answer, as <paramref name="at"/> has it.</summary>
    public static int AnswersAfter(HudSaveMapMotionData at) => WordsAfter(at);

    /// <summary>The update after the view begins to close in on which the words under the map come up, a little after those over it, as <paramref name="at"/> has it.</summary>
    public static int AnswersOn(HudSaveMapMotionData at) => WordsAfter(at) + at.AnswersAfterWords;

    /// <summary>How far the view has closed in on the area <paramref name="updates"/> after it began to, from none to one.</summary>
    public static float ClosedIn(HudSaveMapMotionData at, int updates) => EaseInOut(Along(updates, at.ClosesInFor));

    /// <summary>How much of the way across the planet its maps have lit up <paramref name="updates"/> after they began to.</summary>
    public static float MapsLit(HudSaveMapMotionData at, int updates) => Along(updates, at.MapsFor);

    /// <summary>Whether the maps are heard to light up <paramref name="updates"/> after they began to.</summary>
    public static bool LightsHeard(HudSaveMapMotionData at, int updates) => updates > 0 && updates <= at.MapsFor && updates % at.LightsHeardEvery == 0;

    /// <summary>Whether words are heard to come up on the update <paramref name="shown"/>, <paramref name="into"/> of them since the view began to close in: the title and the name only where they come before it does.</summary>
    public static bool WordsHeard(HudSaveMapMotionData at, int shown, int into) => (into < 0 && (shown == at.TitleOn || shown == at.NamesOn)) || into == WordsAfter(at);

    /// <summary>How bright the area's own map is over the planet's <paramref name="updates"/> after the maps began to light up.</summary>
    public static float AreaMapLit(HudSaveMapMotionData at, int updates) => Along(updates - at.MapsFor, at.AreaMapFor);

    /// <summary>How bright the labels on the area's map are <paramref name="updates"/> after the view began to close in: they come once it is near its own size.</summary>
    public static float LabelsLit(HudSaveMapMotionData at, int updates) => Along(updates - at.ClosesInFor + 8, 10);

    /// <summary>How bright all of it is with REDUCED MOTION on, shown for <paramref name="shown"/> updates, <paramref name="into"/> of them since the planet began to give way to the area's map.</summary>
    public static float Faded(HudSaveMapMotionData at, int shown, int into) =>
        into < 0 ? Along(shown, at.FadesFor) : into < at.FadesFor ? Math.Min(Along(shown, at.FadesFor), 1 - Along(into, at.FadesFor)) : Along(into - at.FadesFor, at.FadesFor);

    /// <summary>
    /// How much of each thing shows <paramref name="updates"/> after the area's map began to close onto the HUD's, so that it is
    /// the HUD's by the time it is there: the marker of the place saved at goes, the HUD's cells come up under the map's own,
    /// which then go, and what lies under the HUD's cells and about them comes last.
    /// </summary>
    public static (float Marker, float HudCells, float OwnCells, float Under, float Border) Becoming(HudSaveMapMotionData at, int updates) =>
        (1 - Along(updates, 8), Along(updates - 2, 6), 1 - Along(updates - 8, 10), Along(updates - 8, 14), Along(updates - 15, at.ClosesOntoFor - 15));

    /// <summary>
    /// What of the screen the area's map shows through <paramref name="updates"/> after it began to close from
    /// <paramref name="from"/> onto <paramref name="onto"/>, and where the corner of the cell she is in then lies, which lay at
    /// <paramref name="cellFrom"/> and comes to <paramref name="cellOnto"/>. The map keeps its size, which is the HUD's,
    /// and a cell of it, <paramref name="size"/> pixels each way, shows whole or not at all.
    /// </summary>
    public static (Rect2I Window, Vector2I Cell) Closing(HudSaveMapMotionData at, int updates, Rect2I from, Rect2I onto, Vector2I cellFrom, Vector2I cellOnto, int size)
    {
        float come = EaseInOut(Along(updates, at.ClosesOntoFor));
        Vector2I cell = Between(cellFrom, cellOnto, come);
        Vector2I corner = cell + Whole(from.Position - cellFrom, onto.Position - cellOnto), end = cell + Whole(from.End - cellFrom, onto.End - cellOnto);
        return (new Rect2I(corner, end - corner), cell);

        // How far a side is from the cell, in whole cells.
        Vector2I Whole(Vector2I first, Vector2I last) => (Vector2I)(((Vector2)first).Lerp(last, come) / size).Round() * size;
    }

    /// <summary>How many cells about hers, whose corner lies at <paramref name="cellFrom"/>, all show at some time as the window goes from <paramref name="from"/> to <paramref name="onto"/>: as far each way as its further side, however far from her the map was moved.</summary>
    public static Vector2I CellsAbout(Rect2I from, Rect2I onto, Vector2I cellFrom, int size)
    {
        Vector2I far = (cellFrom - from.Position).Max(from.End - cellFrom).Max(onto.Size) / size + Vector2I.One;
        return 2 * far + Vector2I.One;
    }

    private static Vector2I Between(Vector2I from, Vector2I to, float come) => (Vector2I)((Vector2)from).Lerp(to, come).Round();

    /// <summary>How much of <paramref name="lasts"/> updates has gone by after <paramref name="updates"/>, from none to one.</summary>
    private static float Along(int updates, int lasts) => Math.Clamp(updates / (float)lasts, 0, 1);

    /// <summary>How far a move has come at <paramref name="t"/> of it, slow at both its ends.</summary>
    private static float EaseInOut(float t) => t * t * (3 - 2 * t);
}
