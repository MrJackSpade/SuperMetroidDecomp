namespace Fonts;

/// <summary>
/// A glyph's contours as polygons. Each curve is cut into <see cref="Steps"/> straight lines, or, where it is none, taken
/// as a line to its end.
/// </summary>
/// <param name="steps">How many straight lines each curve is cut into; 1 or fewer takes it as one line.</param>
internal sealed class Outline(int steps) : IPen
{
    /// <summary>The points of the contour being drawn.</summary>
    private List<(double X, double Y)> _points = [];

    /// <summary>How many straight lines each curve is cut into.</summary>
    public int Steps { get; } = steps;

    /// <summary>The contours drawn whole, each its corners in order, the last joined to the first, in the font's units.</summary>
    public List<List<(double X, double Y)>> Contours { get; } = [];

    /// <summary>Begins a contour; one not closed is lost.</summary>
    /// <param name="point">Where it begins.</param>
    public void MoveTo((double X, double Y) point) => _points = [point];

    /// <summary>Goes on with a straight line.</summary>
    /// <param name="point">Where it ends.</param>
    public void LineTo((double X, double Y) point) => _points.Add(point);

    /// <summary>Goes on with a curve, cut into straight lines.</summary>
    /// <param name="control">The point it bends toward.</param>
    /// <param name="end">Where it ends.</param>
    public void QCurveTo((double X, double Y) control, (double X, double Y) end)
    {
        if (Steps <= 1)
        {
            _points.Add(end);
            return;
        }
        (double X, double Y) start = _points[^1];
        for (int step = 1; step <= Steps; step++)
        {
            double t = (double)step / Steps;
            _points.Add(((1 - t) * (1 - t) * start.X + 2 * (1 - t) * t * control.X + t * t * end.X,
                         (1 - t) * (1 - t) * start.Y + 2 * (1 - t) * t * control.Y + t * t * end.Y));
        }
    }

    /// <summary>Ends the contour, which joins <see cref="Contours"/>.</summary>
    public void ClosePath()
    {
        Contours.Add(_points);
        _points = [];
    }

    /// <summary>The outline of a font's glyph, its components' with it.</summary>
    /// <param name="font">The font file the glyph is read from.</param>
    /// <param name="glyph">The glyph's number in it.</param>
    /// <param name="steps">How many straight lines each curve is cut into.</param>
    public static Outline Of(TrueTypeFont font, int glyph, int steps)
    {
        var outline = new Outline(steps);
        font.Draw(glyph, outline);
        return outline;
    }

    /// <summary>Whether (x, y) is inside the contours, by their winding.</summary>
    /// <param name="contours">Closed contours, a hole wound the other way about.</param>
    /// <param name="x">The place across, in the contours' own units.</param>
    /// <param name="y">The place up, in the same.</param>
    public static bool Inside(List<List<(double X, double Y)>> contours, double x, double y)
    {
        int winding = 0;
        foreach (List<(double X, double Y)> contour in contours)
        {
            for (int index = 0; index < contour.Count; index++)
            {
                (double x0, double y0) = contour[index];
                (double x1, double y1) = contour[(index + 1) % contour.Count];
                double side = (x1 - x0) * (y - y0) - (x - x0) * (y1 - y0);
                if (y0 <= y && y < y1 && side > 0)
                    winding++;
                else if (y1 <= y && y < y0 && side < 0)
                    winding--;
            }
        }
        return winding != 0;
    }

    /// <summary>The greatest number that divides two, by which a font's brick is found; 0 with a number gives the number.</summary>
    /// <param name="a">A length in the font's units, or the greatest divisor found so far; its sign does not matter.</param>
    /// <param name="b">The next length, likewise.</param>
    public static int Gcd(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return Math.Abs(a);
    }
}
