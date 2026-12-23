namespace SuperMetroid.AssetExtraction.Assets;

/// <summary>
/// The layout of an artwork's character sheet: characters run sixteen to a row, so a character's number is its row times
/// sixteen plus its column. Artwork that picks characters out of a sheet names them by row and column.
/// </summary>
public static partial class CharacterSheetGrid
{
    /// <summary>The characters in one sheet row.</summary>
    public const int CharactersPerRow = 16;

    /// <summary>The number of the character at <paramref name="row"/> and <paramref name="column"/>.</summary>
    /// <param name="row">The sheet row, from 0 at the top; it has no upper limit here.</param>
    /// <param name="column">The place in the row, 0 through 15.</param>
    /// <exception cref="ArgumentOutOfRangeException">The column is past the row's sixteen, or either is below zero.</exception>
    public static int Cell(int row, int column) => (uint)column < CharactersPerRow && row >= 0
        ? row * CharactersPerRow + column
        : throw new ArgumentOutOfRangeException(nameof(column), column, "A sheet row holds columns 0 through 15.");
}
