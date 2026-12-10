using Engine.Content;
using Engine.Shared;
using Godot;
using Rebirth.Values;

namespace Engine.Ui;

/// <summary>
/// Words a screen shows where the cartridge spelt them (#4829): each by name from the game's words in the language set,
/// in its lettering, drawn by text nodes (<see cref="PixelText"/>), at its place.
/// </summary>
public static class PlacedWords
{
    /// <summary>Adds to <paramref name="parent"/> a <see cref="PixelText"/> for each of <paramref name="words"/>, named as its words are.</summary>
    /// <exception cref="ContentException">A lettering cannot be read, or has not a letter the words need.</exception>
    public static void Lay(Node parent, IEnumerable<PlacedWordsData> words, ContentLibrary content, GameText text)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(text);
        var letterings = new Dictionary<string, PixelFont>(StringComparer.Ordinal);
        foreach (PlacedWordsData placed in words)
        {
            if (!letterings.TryGetValue(placed.Lettering, out PixelFont? lettering))
                letterings[placed.Lettering] = lettering = PixelFont.Read(content, placed.Lettering);
            parent.AddChild(new PixelText
            {
                Name = placed.Words, Font = lettering, Text = text.Get(placed.Words), Position = new Vector2(placed.X, placed.Y),
            });
        }
    }

    /// <summary>The words <paramref name="placed"/>, where they lie from <paramref name="from"/>.</summary>
    /// <exception cref="ContentException">The lettering cannot be read, or has not a letter the words need.</exception>
    public static PixelText Of(PlacedWordsData placed, Vector2 from, ContentLibrary content, GameText text)
    {
        ArgumentNullException.ThrowIfNull(placed);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(text);
        return new PixelText
        {
            Name = placed.Words, Font = PixelFont.Read(content, placed.Lettering), Text = text.Get(placed.Words),
            Position = from + new Vector2(placed.X, placed.Y),
        };
    }

    /// <summary>The name of the node a worded picture's words are under (<see cref="Show"/>).</summary>
    public const string WordsNode = "Words";

    /// <summary>
    /// Has <paramref name="picture"/> show <paramref name="page"/>: its picture, and its words over it, in place of those of
    /// whatever it showed. The words are the picture's children, so that they go where it goes.
    /// </summary>
    public static void Show(Sprite2D picture, WordedPictureData page, ContentLibrary content, GameText text)
    {
        ArgumentNullException.ThrowIfNull(picture);
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(content);
        // A page that is nothing but its words has no picture.
        picture.Texture = page.Picture.Length == 0 ? null : content.LoadTexture(page.Picture);
        if (picture.GetNodeOrNull(WordsNode) is { } old)
        {
            picture.RemoveChild(old);
            old.QueueFree();
        }

        var words = new Node2D { Name = WordsNode };
        Lay(words, page.Words, content, text);
        picture.AddChild(words);
    }
}
