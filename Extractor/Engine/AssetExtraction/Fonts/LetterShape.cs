namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>
/// One character of a lettering as a font holds it: how far it takes the next, and the pixels it draws in each of the
/// lettering's colours, whatever those colours are.
/// </summary>
/// <param name="advance">How far it takes the next character, in pixels.</param>
/// <param name="drawings">
/// The pixels it draws in each colour, the letter's own first (<see cref="LetteringShapes"/>), row by row, each by
/// its column and its row counted down from the top of its cell. A colour it has no pixel of is an empty list.
/// </param>
internal sealed class LetterShape(int advance, IReadOnlyList<(int X, int Y)>[] drawings)
{
    /// <summary>How far it takes the next character, in pixels.</summary>
    public int Advance { get; } = advance;

    /// <summary>Whether it draws anything, in any colour: a space does not.</summary>
    public bool IsDrawn => drawings.Any(drawing => drawing.Count > 0);

    /// <summary>The pixels it draws in the colour numbered <paramref name="colour"/>; none in one its lettering has not.</summary>
    /// <param name="colour">The colour's place among the lettering's, the letter's own being 0.</param>
    public IReadOnlyList<(int X, int Y)> Drawing(int colour) => colour < drawings.Length ? drawings[colour] : [];

    /// <summary>Whether <paramref name="other"/> is as wide and draws the same pixels in each colour, whatever the colours are.</summary>
    /// <param name="other">The same character of another lettering.</param>
    public bool SameAs(LetterShape other) => Advance == other.Advance
        && Enumerable.Range(0, LetteringShapes.MostColours).All(colour => Drawing(colour).SequenceEqual(other.Drawing(colour)));
}
