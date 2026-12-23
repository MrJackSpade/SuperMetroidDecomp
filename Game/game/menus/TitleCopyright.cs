using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// The copyright under the title: the cartridge's small words, a text node in letters of their own (#5395). It fades in by
/// steps of colours, as the logo does: a change of colours written for its lettering is shown on it, as the colour its letters
/// are in.
/// </summary>
public sealed partial class TitleCopyright : Node2D, IRecoloured
{
    /// <summary>The data file of its words: their name, their lettering and where they lie from its place.</summary>
    public const string WordsFile = "menus/title/copyright.json";

    /// <summary>The words.</summary>
    private readonly PixelText _words;

    /// <summary>The lettering they are written in, which is its own and no other words'.</summary>
    private readonly LetterFont _lettering;

    /// <summary>The colour the lettering has its letters in.</summary>
    private readonly Color _own;

    /// <summary>The copyright, unseen until its turn.</summary>
    /// <param name="content">The library its words' place and lettering are read from.</param>
    /// <param name="text">The game's words, its own among them.</param>
    /// <param name="at">Where on the screen it lies, in pixels.</param>
    /// <param name="outlined">Whether it is outlined in black a pixel all about, as the title's corner words are, so that it stands off the lab as they do.</param>
    /// <exception cref="ContentException">Its words' file or their lettering cannot be read.</exception>
    public TitleCopyright(ContentLibrary content, GameText text, Vector2 at, bool outlined)
    {
        ArgumentNullException.ThrowIfNull(content);
        PlacedWordsData placed = content.Data<PlacedWordsData>(WordsFile);
        (Name, Position, Visible) = ("Copyright", at, false);
        if (outlined)
        {
            var outline = new Node2D { Name = "Outline" };
            foreach (Vector2 way in Around)
            {
                PixelText copy = PlacedWords.Of(placed, way, content, text);
                copy.Modulate = Colors.Black;
                outline.AddChild(copy);
            }

            AddChild(outline);
        }

        _words = PlacedWords.Of(placed, Vector2.Zero, content, text);
        _lettering = _words.Font ?? throw new InvalidOperationException("The copyright's words were given no lettering.");
        _own = _lettering.Layers[^1].FontColor;
        AddChild(_words);
        Ink = InkOf(_words, _lettering);
    }

    /// <summary>The eight ways a pixel lies about another.</summary>
    private static readonly Vector2[] Around = [new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1)];

    /// <summary>Where its letters are drawn, from its place, the outline left out.</summary>
    public Rect2I Ink { get; }

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<ColourSwap> swaps)
    {
        ArgumentNullException.ThrowIfNull(swaps);
        _lettering.Layers[^1].FontColor = swaps.Where(swap => swap.From == _own).Select(swap => swap.To).DefaultIfEmpty(_own).First();
    }

    /// <inheritdoc/>
    public bool ShowsPicturesIn(string place) => Recolouring.LiesIn(_lettering.File, place);

    /// <summary>What the letters of <paramref name="words"/>, a line of them, fill, from what the words are placed on.</summary>
    /// <param name="words">The words, placed.</param>
    /// <param name="lettering">The lettering they are in.</param>
    /// <exception cref="InvalidOperationException">Nothing of them is drawn.</exception>
    private static Rect2I InkOf(PixelText words, LetterFont lettering)
    {
        Rect2I? all = null;
        int x = 0;
        for (int at = 0; at < words.Text.Length; at++)
        {
            char letter = words.Text[at];
            if (at > 0)
                x += lettering.Kerned(words.Text[at - 1], letter);
            if (lettering.InkOf(letter) is { } ink)
            {
                ink.Position += new Vector2I(x, 0);
                all = all?.Merge(ink) ?? ink;
            }

            x += lettering.Advance(letter);
        }

        return all is { } drawn ? new Rect2I(drawn.Position + (Vector2I)words.Position, drawn.Size)
            : throw new InvalidOperationException("The copyright's words draw nothing.");
    }
}
