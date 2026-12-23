using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// A button as the game's messages draw it, its ground or its key (<see cref="MessageLettering.GlyphOf"/>), with the letters on
/// it written over it (#5395). The letters of a picture are what the data file beside it, named as it is, gives:
/// <c>button_a.json</c> those of <c>button_a.png</c>. One with no such file shows a shape, which is the picture's own.
/// </summary>
public sealed partial class ButtonPicture : TextureRect
{
    /// <summary>The path of the picture it shows, within the assets tree.</summary>
    public string Picture { get; private init; } = "";

    /// <summary>How large it is, in pixels.</summary>
    public Vector2I PictureSize => (Vector2I)Texture.GetSize();

    /// <summary>The button whose picture is at <paramref name="picture"/>, its letters over it in their lettering's colours.</summary>
    /// <param name="content">The library the picture, its letters and their lettering are read from.</param>
    /// <param name="text">The game's words, the letters among them.</param>
    /// <param name="picture">The picture's path within the assets tree.</param>
    public static ButtonPicture Of(ContentLibrary content, GameText text, string picture)
    {
        ArgumentNullException.ThrowIfNull(content);
        var button = new ButtonPicture { Picture = picture, Texture = content.LoadTexture(picture), MouseFilter = MouseFilterEnum.Ignore };
        if (LettersOf(content, text, picture) is { } letters)
            button.AddChild(letters);
        return button;
    }

    /// <summary>
    /// The button whose picture is at <paramref name="picture"/>, its letters cut out of it: what lies behind it shows through
    /// them. It is for a picture drawn off screen on nothing, as the visor's words are, and its letters are of a white lettering.
    /// </summary>
    /// <inheritdoc cref="Of"/>
    public static ButtonPicture CutOut(ContentLibrary content, GameText text, string picture)
    {
        ButtonPicture button = Of(content, text, picture);
        foreach (PixelText letters in button.GetChildren().OfType<PixelText>())
        {
            // White taken from white leaves nothing, neither colour nor cover.
            letters.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Sub };
            foreach (CanvasItem drawn in letters.GetChildren().OfType<CanvasItem>())
                drawn.UseParentMaterial = true;
        }

        return button;
    }

    /// <summary>The letters on the picture at <paramref name="picture"/>, placed from its corner; none for one that shows a shape.</summary>
    /// <inheritdoc cref="Of"/>
    public static PixelText? LettersOf(ContentLibrary content, GameText text, string picture)
    {
        ArgumentNullException.ThrowIfNull(content);
        string letters = System.IO.Path.ChangeExtension(picture, ".json");
        return content.Has(letters) ? PlacedWords.Of(content.Data<PlacedWordsData>(letters), Vector2.Zero, content, text) : null;
    }
}
