using Godot;

namespace Game.Menus;

/// <summary>
/// When and how the map of a saved game in the style of the HUD (<see cref="VisorSaveMap"/>) moves, by the updates it has been shown: the
/// planet comes up, its land in colour, then the name of the area saved in; the areas' maps light up across it from the place
/// saved at; and the view closes in on that area until its map is at its own
/// size, its name going to its place over it. Once the game is taken up the map closes onto the HUD's own, and has turned into it as it gets there.
/// With REDUCED MOTION on each picture fades out before the next fades in.
/// </summary>
public static class VisorSaveMapMotion
{
    /// <summary>The updates the planet's title comes up on, and the name of the area saved in, and the view begins to close in on.</summary>
    public const int TitleOn = 22, NamesOn = 34, ClosesInFrom = 128;

    /// <summary>The update the areas' maps begin to light up across the planet's land on, or as the view begins to close in where that is sooner; how long that takes; and how long the area's own map then takes to come up over it.</summary>
    public const int MapsFrom = 72, MapsFor = 36, AreaMapFor = 8;

    /// <summary>How many updates lie between one sound of the maps lighting up and the next.</summary>
    public const int LightsHeardEvery = 4;

    /// <summary>How many updates the planet's title fades out in as the view begins to close in.</summary>
    public const int TitleOffFor = 6;

    /// <summary>How many updates the view closes in for.</summary>
    public const int ClosesInFor = 48;

    /// <summary>The updates after the view begins to close in on which the words come up, and from which the area's map takes an answer.</summary>
    public const int WordsAfter = ClosesInFor - 2, AnswersAfter = WordsAfter;

    /// <summary>The update after the view begins to close in on which the words under the map come up, a little after those over it.</summary>
    public const int AnswersOn = WordsAfter + 6;

    /// <summary>How many updates the words fade out in before the game is loaded.</summary>
    public const int WordsOffFor = 8;

    /// <summary>How many updates the whole of it has to go in before it is left: its lines, five at most, power off an update apart, the display's whole last.</summary>
    public const int AllOffFor = 10;

    /// <summary>How many updates the area's map takes to close onto the HUD's, which takes its place on the next: fewer than the room takes to come up in.</summary>
    public const int ClosesOntoFor = 27;

    /// <summary>How many updates each picture fades in or out for with REDUCED MOTION on.</summary>
    public const int FadesFor = 12;

    /// <summary>How far the view has closed in on the area <paramref name="updates"/> after it began to, from none to one.</summary>
    public static float ClosedIn(int updates) => EaseInOut(Along(updates, ClosesInFor));

    /// <summary>How much of the way across the planet its maps have lit up <paramref name="updates"/> after they began to.</summary>
    public static float MapsLit(int updates) => Along(updates, MapsFor);

    /// <summary>Whether the maps are heard to light up <paramref name="updates"/> after they began to.</summary>
    public static bool LightsHeard(int updates) => updates is > 0 and <= MapsFor && updates % LightsHeardEvery == 0;

    /// <summary>Whether words are heard to come up on the update <paramref name="shown"/>, <paramref name="into"/> of them since the view began to close in: the title and the name only where they come before it does.</summary>
    public static bool WordsHeard(int shown, int into) => (into < 0 && shown is TitleOn or NamesOn) || into == WordsAfter;

    /// <summary>How bright the area's own map is over the planet's <paramref name="updates"/> after the maps began to light up.</summary>
    public static float AreaMapLit(int updates) => Along(updates - MapsFor, AreaMapFor);

    /// <summary>How bright the labels on the area's map are <paramref name="updates"/> after the view began to close in: they come once it is near its own size.</summary>
    public static float LabelsLit(int updates) => Along(updates - ClosesInFor + 8, 10);

    /// <summary>How bright all of it is with REDUCED MOTION on, shown for <paramref name="shown"/> updates, <paramref name="into"/> of them since the planet began to give way to the area's map.</summary>
    public static float Faded(int shown, int into) =>
        into < 0 ? Along(shown, FadesFor) : into < FadesFor ? Math.Min(Along(shown, FadesFor), 1 - Along(into, FadesFor)) : Along(into - FadesFor, FadesFor);

    /// <summary>
    /// How much of each thing shows <paramref name="updates"/> after the area's map began to close onto the HUD's, so that it is
    /// the HUD's by the time it is there: the marker of the place saved at goes, the HUD's cells come up under the map's own,
    /// which then go, and what lies under the HUD's cells and about them comes last.
    /// </summary>
    public static (float Marker, float HudCells, float OwnCells, float Under, float Border) Becoming(int updates) =>
        (1 - Along(updates, 8), Along(updates - 2, 6), 1 - Along(updates - 8, 10), Along(updates - 8, 14), Along(updates - 15, ClosesOntoFor - 15));

    /// <summary>
    /// What of the screen the area's map shows through <paramref name="updates"/> after it began to close from
    /// <paramref name="from"/> onto <paramref name="onto"/>, and where the corner of the cell she is in then lies, which lay at
    /// <paramref name="cellFrom"/> and comes to <paramref name="cellOnto"/>. The map keeps its size, which is the HUD's,
    /// and a cell of it, <paramref name="size"/> pixels each way, shows whole or not at all.
    /// </summary>
    public static (Rect2I Window, Vector2I Cell) Closing(int updates, Rect2I from, Rect2I onto, Vector2I cellFrom, Vector2I cellOnto, int size)
    {
        float come = EaseInOut(Along(updates, ClosesOntoFor));
        Vector2I cell = Between(cellFrom, cellOnto, come);
        Vector2I at = cell + Whole(from.Position - cellFrom, onto.Position - cellOnto), end = cell + Whole(from.End - cellFrom, onto.End - cellOnto);
        return (new Rect2I(at, end - at), cell);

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
