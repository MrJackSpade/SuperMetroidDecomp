namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>
/// The outline of a shape of pixels: the edge between the pixels it draws and those it does not, traced as closed lines
/// from corner to corner. Drawn at a whole number of screen pixels to each of its own, it gives back the same pixels.
/// </summary>
/// <remarks>
/// Every line runs with the shape at its right hand, so it goes round a shape clockwise and round a hole in one the other
/// way, which is how a TrueType font tells the two apart. Where two pixels touch only at a corner, the line turns right
/// there and keeps to the pixel it is going round: the two are two lines that meet in a point, neither crossing the other,
/// and neither pixel is lost or joined to its neighbour.
/// </remarks>
internal static class PixelOutline
{
    /// <summary>The ways a line runs along the side of a pixel, each a quarter turn to the right of the one before: right, down, left and up.</summary>
    private static readonly (int X, int Y)[] Ways = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    /// <summary>The outline of <paramref name="pixels"/>.</summary>
    /// <param name="pixels">Each pixel drawn, by its column and its row counted down, in any order; each once.</param>
    /// <returns>Each closed line, by its corners in order, in pixels, the rows counted down; none for no pixels.</returns>
    public static List<List<(int X, int Y)>> Of(IReadOnlyList<(int X, int Y)> pixels)
    {
        var drawn = new HashSet<(int X, int Y)>(pixels);

        // Each side of a pixel that no other pixel lies against, by the corner it runs from and the way it runs.
        var sides = new HashSet<(int X, int Y, int Way)>();
        foreach ((int x, int y) in pixels)
        {
            if (!drawn.Contains((x, y - 1)))
                sides.Add((x, y, 0));
            if (!drawn.Contains((x + 1, y)))
                sides.Add((x + 1, y, 1));
            if (!drawn.Contains((x, y + 1)))
                sides.Add((x + 1, y + 1, 2));
            if (!drawn.Contains((x - 1, y)))
                sides.Add((x, y + 1, 3));
        }

        // Every closed line runs right somewhere, so each is found from the top side of a pixel.
        var lines = new List<List<(int X, int Y)>>();
        foreach ((int x, int y) in pixels)
        {
            if (sides.Contains((x, y, 0)))
                lines.Add(Follow(sides, (x, y, 0)));
        }

        return lines;
    }

    /// <summary>Follows the closed line that <paramref name="first"/> is a side of until it comes back to it, taking its sides out of <paramref name="sides"/>.</summary>
    /// <param name="sides">The sides not yet part of a line, <paramref name="first"/> among them.</param>
    /// <param name="first">The side the line is followed from.</param>
    /// <returns>The line's corners in order, those alone where it turns.</returns>
    private static List<(int X, int Y)> Follow(HashSet<(int X, int Y, int Way)> sides, (int X, int Y, int Way) first)
    {
        var corners = new List<(int X, int Y)>();
        (int X, int Y, int Way) side = first;
        do
        {
            int x = side.X + Ways[side.Way].X, y = side.Y + Ways[side.Way].Y;

            // To the right before straight on, and straight on before to the left. One of the three is always there: every
            // corner has as many sides running from it as to it.
            (int X, int Y, int Way) next = (x, y, (side.Way + 1) % 4);
            if (!sides.Contains(next))
                next = (x, y, side.Way);
            if (!sides.Contains(next))
                next = (x, y, (side.Way + 3) % 4);
            if (!sides.Remove(next))
                throw new InvalidOperationException($"The outline of a shape ends at ({x}, {y}), without coming back to where it began.");
            if (next.Way != side.Way)
                corners.Add((x, y));
            side = next;
        }
        while (side != first);

        return corners;
    }
}
