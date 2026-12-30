using Engine.Shared;
using Game.Compatibility;

namespace Game.Enemies;

/// <summary>
/// The drift of the cartridge's floating enemies, the Bull and the Bang, which one set of routines reckons for both, and of
/// the mouth creature, which this game has drift as they do: along a line at a speed of which it goes nearly half, past
/// everything in the room. An angle here is in 256ths of a turn, clockwise as the screen shows it: 0 straight right and a
/// quarter turn straight down.
/// </summary>
public static class CartridgeDrift
{
    /// <summary>
    /// The angle from <paramref name="from"/> to <paramref name="to"/>: the cartridge's aim between whole pixels, which
    /// counts up from right, taken backward.
    /// </summary>
    /// <param name="from">Where the drifter is.</param>
    /// <param name="to">What it aims at.</param>
    public static int AngleToward(PixelPosition from, PixelPosition to) =>
        Turns.Wrap(-CartridgeAngles.AimAngle(to.X.Whole - from.X.Whole, to.Y.Whole - from.Y.Whole));

    /// <summary>
    /// The angle a shot going <paramref name="way"/> knocks a drifter along, as the cartridge takes it: one of the eight
    /// ways, straight or diagonal, by which ways across and down the shot was going. Anything with no direction, such as a
    /// bomb, knocks it upward.
    /// </summary>
    /// <param name="way">The way the shot was going; only the signs count.</param>
    public static int AngleOfKnock(PixelOffset way)
    {
        int across = way.X.IsZero ? 0 : way.X.IsNegative ? -1 : 1, down = way.Y.IsZero ? 0 : way.Y.IsNegative ? -1 : 1;
        return (across, down) switch
        {
            (1, 0) => 0,
            (1, 1) => Turns.PerTurn / 8,
            (0, 1) => Turns.PerTurn / 4,
            (-1, 1) => Turns.PerTurn * 3 / 8,
            (-1, 0) => Turns.PerTurn / 2,
            (-1, -1) => Turns.PerTurn * 5 / 8,
            (1, -1) => Turns.PerTurn * 7 / 8,
            _ => Turns.PerTurn * 3 / 4,
        };
    }

    /// <summary>
    /// Counts a drifter's interval between changes of speed on by one update, and says when a change is due; the count
    /// begins anew on that update.
    /// </summary>
    /// <param name="interval">The updates until its speed next changes, which is counted on.</param>
    /// <param name="next">How many updates the next interval lasts, once this one is over.</param>
    /// <returns>True on the update a change is due.</returns>
    public static bool Tick(ref Countdown interval, int next)
    {
        interval = interval.Stepped();
        if (interval.IsRunning)
            return false;
        interval = Countdown.Of(next);
        return true;
    }

    /// <summary>How far a bearing is off the line a drifter goes along, the short way round.</summary>
    /// <param name="line">The line it drifts along.</param>
    /// <param name="bearing">The angle from it to what it is after.</param>
    /// <returns>The turn between the two, from nothing to a half turn.</returns>
    public static int OffLine(int line, int bearing)
    {
        int off = Turns.Wrap(bearing - line);
        return Math.Min(off, Turns.PerTurn - off);
    }

    /// <summary>One update's drift along <paramref name="angle"/> at <paramref name="speed"/>, never below nothing.</summary>
    /// <param name="angle">The line drifted along.</param>
    /// <param name="speed">The speed, in pixels an update, whose parts finer than a 256th are dropped.</param>
    public static PixelOffset Step(int angle, Pixels speed)
    {
        int speedIn256ths = speed.Whole * 256 + speed.Fraction / 256;
        return new PixelOffset(Along(angle + Turns.PerTurn / 4, speedIn256ths), Along(angle, speedIn256ths));
    }

    /// <summary>
    /// The step along the axis whose angle is given, as the cartridge reckons it: the fine sine read coarsely in 128ths
    /// times the speed in 256ths of a pixel, halved, which is the size in 65536ths of a pixel; then reversed up or left
    /// in the turn's second half.
    /// </summary>
    /// <param name="axisAngle">The angle whose sine is the axis's share: the line's for down, and a quarter turn on for across.</param>
    /// <param name="speedIn256ths">The speed, in 256ths of a pixel an update.</param>
    private static Pixels Along(int axisAngle, int speedIn256ths)
    {
        int size = CartridgeAngles.CoarseSizeOfFineSine(axisAngle) * speedIn256ths;
        Pixels forward = Pixels.FromParts(size / Pixels.FractionsPerPixel, size % Pixels.FractionsPerPixel);
        return Turns.Wrap(axisAngle) >= Turns.PerTurn / 2 ? Reversed(-forward) : forward;
    }

    /// <summary>
    /// A step up or left as the cartridge reverses it: one whose size is whole pixels with no fraction goes one 65536th
    /// of a pixel further.
    /// </summary>
    /// <param name="step">The step, already less than nothing for up or left; one of nothing stays so.</param>
    private static Pixels Reversed(Pixels step) => step.IsNegative && step.Fraction == 0 ? step - Pixels.FromParts(0, 1) : step;
}
