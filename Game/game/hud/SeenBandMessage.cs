using Engine.Ui;
using Engine.Looks;
using Godot;

namespace Game;

/// <summary>
/// A message on the band of MODERN BANNERS (<see cref="VisorBand"/>), as a look of a message sees it (#5469): read from
/// <paramref name="message"/> and from <paramref name="lines"/> as the band laid them, the corner of its words at <paramref name="corner"/>.
/// </summary>
internal sealed class SeenBandMessage(VisorBand band, BandMessage message, IReadOnlyList<LaidLine> lines, Vector2I corner) : SeenMessage
{
    /// <inheritdoc/>
    public override GodotObject Seen => band;

    /// <inheritdoc/>
    public override bool IsItem => !message.IsNotice;

    /// <inheritdoc/>
    public override IReadOnlyList<MessageLine> Lines =>
        [.. lines.Select(line => new MessageLine(line.Part, corner.X + line.Place.Position.X, corner.Y + line.Place.Position.Y, line.Place.Size.X, line.Place.Size.Y,
            [.. line.Pieces.SelectMany(piece => piece.Node is BandWord word ? LettersOf(line.Letters, word, piece.Piece.Words) : [])],
            [.. line.Pieces.Where(piece => piece.Piece.Glyph.Length > 0).Select(piece => new MessageKey(LetterOf(piece.Piece.Glyph),
                corner.X + piece.Node.Position.X, corner.Y + piece.Node.Position.Y, piece.Piece.Size.X, piece.Piece.Size.Y))]))];

    /// <inheritdoc/>
    public override IReadOnlyList<double> Typed
    {
        get
        {
            float[] typed = band.State.Typed;
            return [.. lines.Select(line => (double)typed[line.Row])];
        }
    }

    /// <inheritdoc/>
    public override int HoldsFor => band.HeldFor;

    /// <inheritdoc/>
    public override int ShownFor => band.ShownFor;

    /// <inheritdoc/>
    public override bool Closing => band.IsClosing;

    private IEnumerable<MessageLetter> LettersOf(BandLetters letters, BandWord word, string text)
    {
        Vector2 at = corner + word.Position;
        LookColour colour = LookColour.Of(word.Ink);
        foreach (char character in text)
        {
            Engine.Ui.LetterFont font = letters.FontOf(character);
            int width = font.Advance(character);
            yield return new MessageLetter(character.ToString(), at.X, at.Y, width, at.Y + letters.InkTop, letters.InkHeight, font.File, colour);
            at.X += width;
        }
    }

    /// <summary>
    /// The one letter the glyph of a button at <paramref name="glyph"/> shows, by its name (<c>button_b</c>, <c>button_xbox_b</c>); none
    /// for one that shows a shape, an arrow or a word.
    /// </summary>
    internal static string? LetterOf(string glyph)
    {
        string name = System.IO.Path.GetFileNameWithoutExtension(glyph);
        name = name[(name.LastIndexOf('_') + 1)..];
        return name.Length == 1 && char.IsAsciiLetter(name[0]) ? name.ToUpperInvariant() : null;
    }
}
