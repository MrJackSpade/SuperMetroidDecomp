using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Her energy at the top left, in the readout's figures: a square for each tank, full or hollow, and what is left over
/// in two figures, a leading nought dimmed, flashing white to red as she is hit. Her reserves stand beside the figures
/// in amber, a square for each reserve tank filling from its bottom with what it holds, and AUTO after them while they
/// refill her energy by themselves, dimmed while they hold nothing, as the cartridge's sign is.
/// </summary>
public sealed class EnergyReadout
{
    /// <summary>How many updates the figures take to come back to white after a hit, and how much energy a tank holds.</summary>
    private const int HitFlash = 20, PerTank = Hud.EnergyPerTank;

    /// <summary>Where the square of tank <paramref name="tank"/>, from nought, begins, from the HUD's left edge, as <paramref name="at"/> has it.</summary>
    /// <param name="at">The places the data gives: the first row's and the second's, how far apart tanks are and how many a row has.</param>
    /// <param name="tank">Which tank, the first to fill being 0; one past the first row goes in the second, over the same columns.</param>
    internal static Vector2I TankAt(ReadoutEnergyData at, int tank) => new(at.Left + at.Pitch * (tank % at.TanksInARow), tank < at.TanksInARow ? at.TanksY : at.MoreTanksY);

    /// <summary>Where the square of reserve tank <paramref name="tank"/>, from nought, begins, from the HUD's left edge, as <paramref name="at"/> has it.</summary>
    internal static Vector2I ReserveAt(ReadoutEnergyData at, int tank) => new(at.ReservesX + at.Pitch * tank, at.ReservesY);

    /// <summary>How far across, from the HUD's left edge, her energy is drawn, as <paramref name="look"/> has it: as far as its figures, its tanks, its reserves and AUTO reach.</summary>
    /// <param name="look">The letterings and places it is drawn with.</param>
    /// <param name="tanks">How many tanks she has, full or empty.</param>
    /// <param name="reserveTanks">How many reserve tanks she has.</param>
    /// <param name="auto">AUTO, in the player's language, where her reserves refill her by themselves; null where they do not.</param>
    internal static int EndOf(ReadoutLook look, int tanks, int reserveTanks, string? auto)
    {
        ReadoutEnergyData at = look.Data.Energy;
        int figures = at.Left + at.Pitch + look.Figures.Cell.X;
        int full = tanks > 0 ? TankAt(at, Math.Min(tanks, at.TanksInARow) - 1).X + at.Square : 0;
        int reserves = reserveTanks > 0 ? ReserveAt(at, reserveTanks - 1).X + at.Square : 0;
        int refills = reserveTanks > 0 && auto is not null ? AutoX(at, reserveTanks) + WidthOf(look.Auto, auto) : 0;
        return Math.Max(Math.Max(figures, full), Math.Max(reserves, refills));
    }

    /// <summary>How wide <paramref name="words"/> are drawn: a cell each, or, where each letter is as wide as it is, as far as the last is drawn, without the gap after it.</summary>
    /// <param name="lettering">The lettering they are written in.</param>
    /// <param name="words">The words, one letter at least.</param>
    private static int WidthOf(LetterFont lettering, string words) =>
        lettering.IsMonospaced || lettering.InkOf(words[^1]) is not { } last ? lettering.WidthOf(words) : lettering.WidthOf(words) - lettering.Advance(words[^1]) + last.End.X;

    /// <summary>Where on the HUD what is drawn lies within its edge: a picture within its own, words as wide as they are drawn, and a rectangle as it is.</summary>
    /// <param name="drawn">One of the things a HUD's drawing holds.</param>
    internal static Rect2I InsideOf(HudDrawing.Drawn drawn) =>
        drawn.Text is { } text ? new Rect2I(drawn.Area.Position, new Vector2I(WidthOf(text.Lettering, text.Words) * drawn.Scale, drawn.Area.Size.Y))
        : drawn.Picture is not null && drawn.Edged ? drawn.Area.Grow(-drawn.Scale) : drawn.Area;

    private static int AutoX(ReadoutEnergyData at, int reserveTanks) => at.ReservesX + at.Pitch * reserveTanks + 1;

    /// <summary>How many updates it has been shown for, and the one she was last hit on; long past until she is.</summary>
    private int _updates, _hitAt = -99;

    /// <summary>An update has passed, in which she was hit or not: energy lost any other way (the room's heat, a drain, a shinespark) flashes nothing.</summary>
    /// <param name="hit">Whether a hit landed since the last update, which starts the flash over.</param>
    public void Step(bool hit)
    {
        _updates++;
        if (hit)
            _hitAt = _updates;
    }

    /// <summary>The colour of her figures now: white, or on its way from the colour of a hit back to it.</summary>
    /// <param name="look">Whose data gives the colour of a hit.</param>
    public Color FiguresColour(ReadoutLook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        int since = _updates - _hitAt;
        return since < HitFlash ? WeaponReadoutRules.Mix(Colors.White, new Color(look.Data.Hurt), WeaponReadoutRules.Thirds(Math.Max(0, 1 - since / (float)HitFlash))) : Colors.White;
    }

    /// <summary>
    /// Draws <paramref name="energy"/> of <paramref name="tanks"/> tanks' worth, its figures turning from the one value to the
    /// other where it lies between two (<see cref="EnergyRoll"/>), and beside it <paramref name="reserve"/> of
    /// <paramref name="reserveTanks"/> reserve tanks' worth, <paramref name="auto"/> after them where it is given, the HUD's left edge
    /// at <paramref name="left"/>. Gives where among what is drawn on it the first of its two figures is, the second after it.
    /// </summary>
    /// <param name="on">The HUD's drawing, which it is added to: the tanks, then the two figures, then the reserves.</param>
    /// <param name="look">The pictures, places and colours it is drawn with.</param>
    /// <param name="left">What its places are moved by, to the display's left edge and in from it.</param>
    /// <param name="energy">All she has, a hundred of it to each full tank and the rest in the figures.</param>
    /// <param name="tanks">How many tanks she has, full or empty.</param>
    /// <param name="reserve">How much energy her reserves hold.</param>
    /// <param name="reserveTanks">How many reserve tanks she has; with none nothing of them is drawn.</param>
    /// <param name="auto">AUTO, in the player's language, where her reserves refill her by themselves; null where they do not.</param>
    public int Draw(HudDrawing on, ReadoutLook look, Vector2I left, double energy, int tanks, int reserve, int reserveTanks, string? auto)
    {
        ArgumentNullException.ThrowIfNull(on);
        ArgumentNullException.ThrowIfNull(look);
        var pen = new ReadoutPen(on, left, 1);
        ReadoutEnergyData at = look.Data.Energy;
        int whole = (int)Math.Floor(energy);
        double share = energy - whole;
        for (int tank = 0; tank < tanks; tank++)
        {
            (int x, int y) = TankAt(at, tank);
            if (tank < whole / PerTank)
                pen.Fill(x, y, at.Square, at.Square, new Color(look.Data.Tank));
            else
                pen.Hollow(x, y, at.Square, new Color(look.Data.EmptyTank));
        }

        int over = Math.Max(0, whole) % PerTank, next = Math.Max(0, whole + 1) % PerTank;
        Color figures = FiguresColour(look);
        // A leading nought is dimmed, as a count's is; at nought both noughts are the figure, so neither is.
        int first = on.All.Count;
        Figure(over / 10, next / 10, at.Left, over is > 0 and < 10 ? Dimmed(figures) : figures);
        Figure(over % 10, next % 10, at.Left + at.Pitch, figures);

        // Each reserve square fills from its bottom, a row for each fifth it holds; what it does not hold is hollow, as an
        // empty tank is: its edge alone.
        Color full = new(look.Data.Reserve), hollow = new(look.Data.EmptyReserve);
        for (int square = 0; square < reserveTanks; square++)
        {
            (int x, int y) = ReserveAt(at, square);
            int rows = (int)Math.Ceiling(Math.Clamp(reserve - PerTank * square, 0, PerTank) / (PerTank / (float)at.Square));
            pen.Hollow(x, y, at.Square, hollow);
            if (rows > 0)
                pen.FillWithin(x, y + at.Square - rows, at.Square, rows, full);
        }

        if (reserveTanks > 0 && auto is not null)
            pen.Words(auto, look.Auto, look.AutoDark, look.Picture(look.Data.AutoGlow), AutoX(at, reserveTanks), at.ReservesY, reserve > 0 ? full : hollow);
        return first;

        void Figure(int going, int coming, int x, Color tint)
        {
            if (share == 0 || going == coming)
                pen.Figure(look, going, x, at.FiguresY, tint);
            else
                pen.Turning(look, going, coming, share, x, at.FiguresY, tint);
        }
    }

    /// <summary>The colour a leading nought is drawn in beside a figure of <paramref name="figures"/>.</summary>
    /// <param name="figures">What the other figure is drawn in, which this darkens, flash and all.</param>
    internal static Color Dimmed(Color figures) => WeaponReadoutRules.Mix(figures, Colors.Black, 0.68f);
}
