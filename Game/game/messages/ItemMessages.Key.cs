using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Godot;
using Game.Menus;

namespace Game.Messages;

/// <summary>The white key of a button as the messages' band draws it, for a screen that shows which button does something.</summary>
public static partial class ItemMessages
{
    /// <summary>
    /// The white key shown beside what the input named <paramref name="action"/> does: that of the controller's
    /// button as the messages' band shows it, or on a keyboard the key's name in <paramref name="letters"/> cut out of a key as
    /// a visor's key is (<see cref="Keycap"/>).
    /// </summary>
    /// <param name="session">The game, whose schemes and bindings say which button the input is on.</param>
    /// <param name="action">The input's name.</param>
    /// <param name="letters">The lettering of the words the key stands beside.</param>
    /// <returns>The key, to be laid by its corner; null where the button has no name, or the letters have not all of it.</returns>
    internal static TextureRect? KeyOf(GameSession session, string action, LetterFont letters)
    {
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;
        if (Glyph(session, lettering, action) is { } glyph)
            return ButtonPicture.CutOut(session.Content, session.Text, KeyOfGlyph(VisorBand.DataOf(session.Content), glyph));
        string name = NameOfButton(session, action);
        return name.Length == 0 || !name.All(letters.Has) ? null
            : new TextureRect { Texture = Keycap(Written(name, letters)), MouseFilter = Control.MouseFilterEnum.Ignore };
    }

    /// <summary>How far a key stands out from its letters: at each side, and above and below.</summary>
    private const int KeySide = 2, KeyTop = 1;

    /// <summary>
    /// <paramref name="letters"/> as a key: a white key with its corners cut round, a pixel taller than the letters above and
    /// below and two wider each side, the letters cut out of it.
    /// </summary>
    /// <param name="letters">A key's name on nothing, whose ink alone is looked at and not its colour.</param>
    private static ImageTexture Keycap(Image letters)
    {
        Rect2I ink = letters.GetUsedRect();
        int width = ink.Size.X + 2 * KeySide, height = ink.Size.Y + 2 * KeyTop;
        Image key = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool corner = (x == 0 || x == width - 1) && (y == 0 || y == height - 1);
                // In range before reading: a release build's GetPixel does not check, and reads past the image.
                bool letter = x >= KeySide && x < width - KeySide && y >= KeyTop && y < height - KeyTop
                    && letters.GetPixel(ink.Position.X + x - KeySide, ink.Position.Y + y - KeyTop) is { A: > 0 };
                key.SetPixel(x, y, corner || letter ? Colors.Transparent : Colors.White);
            }
        }

        return ImageTexture.CreateFromImage(key);
    }

    /// <summary><paramref name="words"/> as a picture of the letters alone, on nothing, without the shadow the lettering draws under them.</summary>
    /// <param name="words">One line of words, each letter one the lettering has.</param>
    /// <param name="letters">The lettering they are written in.</param>
    private static Image Written(string words, LetterFont letters)
    {
        TextServer server = TextServerManager.GetPrimaryInterface();
        Rid font = letters.Face.GetRids()[0];
        var size = new Vector2I(letters.Size, 0);
        int ascent = (int)server.FontGetAscent(font, letters.Size), x = 0;
        Image written = Image.CreateEmpty(letters.WidthOf(words), letters.Cell.Y, false, Image.Format.Rgba8);
        for (int at = 0; at < words.Length; at++)
        {
            if (at > 0)
                x += letters.Kerned(words[at - 1], words[at]);
            long glyph = server.FontGetGlyphIndex(font, letters.Size, words[at], 0);
            server.FontRenderGlyph(font, size, glyph);
            long texture = server.FontGetGlyphTextureIdx(font, size, glyph);
            var place = (Rect2I)server.FontGetGlyphUVRect(font, size, glyph);
            if (texture >= 0 && place.HasArea())
            {
                Image letter = server.FontGetTextureImage(font, size, texture).GetRegion(place);
                letter.Convert(Image.Format.Rgba8);
                written.BlitRect(letter, new Rect2I(Vector2I.Zero, place.Size), new Vector2I(x, ascent) + (Vector2I)server.FontGetGlyphOffset(font, size, glyph));
            }

            x += letters.Advance(words[at]);
        }

        return written;
    }
}
