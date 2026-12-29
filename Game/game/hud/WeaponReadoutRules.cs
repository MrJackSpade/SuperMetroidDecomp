using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The rules of the weapon readout (<see cref="WeaponReadout"/>): where its parts lie in its column, how a count is
/// coloured and laid out, how its meter is cut into sections, and how its colours keep to what the console could show.
/// </summary>
public static class WeaponReadoutRules
{
    /// <summary>How wide the column is: odd, as every part in it is, so each part centres on the same pixel.</summary>
    public const int Column = 17;

    /// <summary>How tall the column is, from the top of the item's picture to the dots' bottom.</summary>
    public const int Height = 30;

    /// <summary>How far the figures' pitch is: five pixels and a gap.</summary>
    public const int FigurePitch = 6;

    /// <summary>How much an expansion holds, the smallest section the meter has.</summary>
    public const int Expansion = 5;

    /// <summary>The most sections the meter has.</summary>
    public const int MostSections = 8;

    /// <summary>How full a count is: full, low (a quarter of what she can carry or less), or empty.</summary>
    public enum Level
    {
        /// <summary>More than a quarter of what she can carry.</summary>
        Full,

        /// <summary>A quarter of what she can carry or less, but some.</summary>
        Low,

        /// <summary>None left.</summary>
        Empty,
    }

    /// <summary>How full <paramref name="amount"/> of <paramref name="capacity"/> is.</summary>
    /// <param name="amount">What she has, which may read below nought.</param>
    /// <param name="capacity">The most she can carry.</param>
    public static Level LevelOf(int amount, int capacity) =>
        amount <= 0 ? Level.Empty : amount * 4 <= capacity ? Level.Low : Level.Full;

    /// <summary>How much each of the meter's sections holds: an expansion, or ten, twenty-five or fifty where there would be more than eight.</summary>
    /// <param name="capacity">The most she can carry, which the sections together hold.</param>
    public static int PerSection(int capacity)
    {
        foreach (int per in new[] { Expansion, 10, 25, 50, 100 })
        {
            if (capacity <= per * MostSections)
                return per;
        }
        return (capacity + MostSections - 1) / MostSections;
    }

    /// <summary>
    /// The meter's sections, from the left of the column: each its left edge and width, a pixel apart, the last running
    /// to the column's right edge.
    /// </summary>
    /// <param name="capacity">The most she can carry, which says how many sections there are; one at least.</param>
    public static (int From, int Width)[] Sections(int capacity)
    {
        int per = PerSection(capacity);
        int count = Math.Max(1, (capacity + per - 1) / per);
        double pitch = (double)Column / count;
        var sections = new (int, int)[count];
        for (int index = 0; index < count; index++)
        {
            int from = Round(index * pitch), to = Round((index + 1) * pitch);
            sections[index] = (from, to - from - (index < count - 1 ? 1 : 0));
        }
        return sections;
    }

    /// <summary>The most a count shows: three figures fill the column.</summary>
    public const int MostShown = 999;

    /// <summary>How many figures a count is shown in: as many as what she can carry needs, or as the count needs where that is more, three at most.</summary>
    /// <param name="amount">The count shown, which widens the row where it needs more figures than the most she can carry.</param>
    /// <param name="capacity">The most she can carry, by which a small count has noughts before it.</param>
    public static int Slots(int amount, int capacity) => Math.Max(Figures(Math.Min(amount, MostShown)), Figures(Math.Min(capacity, MostShown)));

    /// <summary>Where, from the column's left, a row of <paramref name="slots"/> figures starts so it centres.</summary>
    /// <param name="slots">How many figures the row has, leading noughts among them, 1 to 3.</param>
    public static int FiguresFrom(int slots) => (Column - (slots * FigurePitch - 1)) / 2;

    /// <summary>Where, from the column's left, a row of <paramref name="count"/> two-pixel dots a pixel apart starts.</summary>
    /// <param name="count">How many things Select steps through, a dot for each; more than six reach past the column.</param>
    public static int DotsFrom(int count) => (Column - (count * 3 - 1)) / 2;

    /// <summary>
    /// The count shown <paramref name="elapsed"/> updates into a climb from <paramref name="from"/> to
    /// <paramref name="to"/>, as a station counts it: one step every two updates, the climb taking 12 to 90 updates.
    /// </summary>
    /// <param name="from">The count shown as the climb began.</param>
    /// <param name="to">What she has now, shown once the climb is over.</param>
    /// <param name="elapsed">How many updates have passed since it began.</param>
    public static int Climbing(int from, int to, int elapsed)
    {
        int lasts = ClimbUpdates(from, to);
        return elapsed >= lasts ? to : from + Round((double)(to - from) * elapsed / lasts);
    }

    /// <summary>How many updates a climb from <paramref name="from"/> to <paramref name="to"/> takes.</summary>
    /// <param name="from">The count shown as it begins.</param>
    /// <param name="to">The count it ends at, whose distance from there sets how long it takes.</param>
    public static int ClimbUpdates(int from, int to) => Math.Clamp((to - from) * 2, 12, 90);

    /// <summary>A colour as the console shows it: five bits a channel, the top bits repeated below.</summary>
    /// <param name="colour">Any colour; how clear it is is dropped, and what is given back is solid.</param>
    public static Color Snap(Color colour)
    {
        static float Channel(float value)
        {
            int n = Math.Clamp((int)Math.Round(value * 255), 0, 255);
            return ((n >> 3) << 3 | n >> 5) / 255f;
        }
        return new Color(Channel(colour.R), Channel(colour.G), Channel(colour.B));
    }

    /// <summary><paramref name="from"/> taken <paramref name="share"/> of the way to <paramref name="to"/>, each channel rounded to a whole step.</summary>
    /// <param name="from">What a share of 0 gives.</param>
    /// <param name="to">What a share of 1 gives.</param>
    /// <param name="share">How far between them, from 0 to 1.</param>
    public static Color Mix(Color from, Color to, float share)
    {
        static float Channel(float a, float b, float t) => (float)Math.Round((a + (b - a) * t) * 255) / 255f;
        return new Color(Channel(from.R, to.R, share), Channel(from.G, to.G, share), Channel(from.B, to.B, share));
    }

    /// <summary>A fade's share in thirds, as the console fades by a few colours and not by transparency.</summary>
    /// <param name="share">How far a smooth fade would have come, from 0 to 1, taken to the nearest third.</param>
    public static float Thirds(float share) => (float)Math.Round(share * 3) / 3;

    /// <summary>How many figures a number is written in, one at least.</summary>
    /// <param name="value">A count or a capacity, already held to the most that is shown.</param>
    private static int Figures(int value) => Math.Max(1, value.ToString(System.Globalization.CultureInfo.InvariantCulture).Length);

    /// <summary>The nearest whole number, a half always going up.</summary>
    /// <param name="value">A place in the column in parts of a pixel, or a count part of the way through a climb.</param>
    private static int Round(double value) => (int)Math.Floor(value + 0.5);
}
