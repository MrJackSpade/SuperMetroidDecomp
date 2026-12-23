using System.Collections.Immutable;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>The staff credits' text, drawn at the cartridge's fixed row cadence.</summary>
public sealed partial class CreditsPresentation
{
    /// <summary>Each roll line with its text, in roll order, drawn on demand at the cartridge's fixed cadence.</summary>
    private readonly RollLineText[] lines;

    /// <summary>Each roll line with its text, in roll order.</summary>
    internal IEnumerable<(CreditsRollLine Placed, CreditsLine Line)> RollLines => lines.Select(line => (line.Placed, line.Text));

    /// <summary>Retains the lines.</summary>
    /// <param name="lines">Every line, in roll order.</param>
    private CreditsPresentation(RollLineText[] lines)
    {
        this.lines = lines;
    }

    /// <summary>Draws one staff-roll tilemap row, blank rows included.</summary>
    /// <param name="index">Zero-based compiled row index.</param>
    /// <returns>Thirty-two tiles.</returns>
    public ReadOnlySpan<BackgroundTile> GetRow(int index)
    {
        if ((uint)index >= CreditsPresentationDefinitions.RowCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        foreach (RollLineText line in lines)
        {
            int row = RowsOf(line.Placed.Top);
            if (index < row)
                return BlankRow();
            if (index < row + RowsOf(line.Placed.Height))
                return RenderLine(line.Placed.Role, line.Text, bottom: index != row);
        }
        return BlankRow();
    }

    /// <summary>The rows of the cartridge's credits row stream <paramref name="pixels"/> of the roll cover.</summary>
    /// <param name="pixels">A distance down the roll.</param>
    /// <exception cref="InvalidDataException">The distance is not whole rows.</exception>
    internal static int RowsOf(int pixels) => pixels % CreditsPresentationDefinitions.RowHeight == 0
        ? pixels / CreditsPresentationDefinitions.RowHeight
        : throw new InvalidDataException($"The credits roll's {pixels}-pixel distance is not whole rows of the cartridge's credits row stream.");
    /// <summary>The credits of <paramref name="lines"/>, which must be the roll's lines in its order.</summary>
    /// <param name="lines">Each line's text, column and colour.</param>
    /// <exception cref="InvalidDataException">The lines are not the roll's, or do not fill its rows.</exception>
    internal static CreditsPresentation Create(CreditsLine[] lines)
    {
        ImmutableArray<CreditsRollLine> roll = CreditsRollLines.Lines;
        if (!lines.Select(line => line.Role).SequenceEqual(roll.Select(line => line.Role)))
            throw new InvalidDataException("The credits' lines must be the roll's, in its order.");
        int rows = roll.Sum(placed => RowsOf(placed.Role.SpaceBefore) + RowsOf(CreditsRollLines.HeightOf(placed.Role.Style)))
            + RowsOf(CreditsRollDefinitions.TrailingSpace);
        if (rows != CreditsPresentationDefinitions.RowCount)
            throw new InvalidDataException($"Credits drew {rows} rows; expected {CreditsPresentationDefinitions.RowCount}.");
        return new([.. roll.Zip(lines, (placed, line) => new RollLineText(placed, line))]);
    }

    /// <summary>Places a line's glyphs in its colour variant into one fixed-width row.</summary>
    /// <param name="definition">What the line is, of which the letters' size is read.</param>
    /// <param name="line">Its text, column and colour.</param>
    /// <param name="bottom">Whether the row is the lower one of a large line.</param>
    private static BackgroundTile[] RenderLine(CreditsLineDefinition definition, CreditsLine line, bool bottom)
    {
        BackgroundTile[] row = BlankRow();
        for (int index = 0; index < line.Text.Length; index++)
            row[line.Column + index] = InVariant(
                CreditsGlyphs.CompileGlyph(line.Text[index], definition.Style, bottom), line.Palette);
        return row;
    }
    /// <summary>Shows a visible glyph in <paramref name="colourVariant"/> while leaving blank tiles untouched.</summary>
    /// <param name="glyph">The glyph's tile.</param>
    /// <param name="colourVariant">The background palette, 0 through 7.</param>
    private static BackgroundTile InVariant(BackgroundTile glyph, int colourVariant) =>
        glyph == CreditsPresentationDefinitions.BlankTile
            ? glyph
            : glyph with { ColourVariant = colourVariant };

    /// <summary>One staff line on the roll with its text.</summary>
    /// <param name="Placed">The line's role and where it lies on the roll.</param>
    /// <param name="Text">The line's text, column and colour.</param>
    private sealed partial record RollLineText(CreditsRollLine Placed, CreditsLine Text);

    /// <summary>Allocates a 32-tile row filled with the credits' compiled blank tile.</summary>
    private static BackgroundTile[] BlankRow() =>
        Enumerable.Repeat(CreditsPresentationDefinitions.BlankTile,
            CreditsPresentationDefinitions.TilemapWidth).ToArray();
}
