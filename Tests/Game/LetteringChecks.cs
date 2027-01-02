using Engine.Content;
using Engine.Tests;
using Engine.Ui;
using Godot;
using Engine.Values;

namespace Game.Tests;

/// <summary>Checks of the letterings, and of the fonts they are drawn in.</summary>
public sealed class LetteringChecks
{
    /// <summary>
    /// The menus' lettering falls back on the flags' font for the flags beside the languages' names (#4870). A label
    /// stands each line of words in the middle of the tallest line any of its fonts has, so a flags' font of taller lines
    /// put the large lettering's words half a pixel down, off the game's pixels, and a filter then lost a line of them
    /// (#5221): its lines stand no taller than the lettering's own.
    /// </summary>
    [Check]
    public void TheFlagsTheLetteringFallsBackOnStandNoTallerThanItsOwnLetters()
    {
        // The letterings as the menus make them from menus/lettering.json, through words drawn in each.
        ContentLibrary content = ProjectContent.Library();
        foreach (Menus.OptionsMenuLook.Lettering lettering in new[] { Menus.OptionsMenuLook.Lettering.Large, Menus.OptionsMenuLook.Lettering.Small })
        {
            Label words = Menus.OptionsMenuLook.Words(content, "Words", "A", lettering, 0, 0);
            try
            {
                LabelSettings settings = words.LabelSettings;
                var font = (FontVariation)settings.Font;
                foreach (int size in Enumerable.Range(1, 4).Select(times => settings.FontSize * times))
                    Expect.Equal($"{lettering} {size}: {font.BaseFont.GetHeight(size)}", $"{lettering} {size}: {font.GetHeight(size)}");
            }
            finally
            {
                words.Free();
            }
        }
    }

    /// <summary>
    /// An accented capital of a low lettering stands on the line of its letter, its mark a row above the cell, and has every stroke of the letter:
    /// an É that lost its middle bar is read as a C with a dot. Ñ alone may lose a row, a step of a diagonal six rows high. The letterings are
    /// those of the messages, of the CLASSIC strip and of the credits.
    /// </summary>
    [Check]
    public void AnAccentedCapitalKeepsTheShapeOfItsLetter()
    {
        ContentLibrary content = ProjectContent.Library();
        foreach (string file in new[]
        {
            "messages/lettering/text_font.json", "messages/lettering/title_font.json", "hud/strip_energy.json",
            "cinematics/ending/credits_small_1.json", "cinematics/ending/credits_small_2.json", "cinematics/ending/credits_small_4.json",
        })
        {
            LetterFont font = LetterFont.Read(content, file);
            foreach ((string accented, char plain) in new[] { ("ÀÁÂÃÄ", 'A'), ("ÈÉÊË", 'E'), ("Ñ", 'N'), ("ÌÍÎÏ", 'I'), ("ÒÓÔÕÖ", 'O'), ("ÙÚÛÜ", 'U'), ("Ý", 'Y') })
            {
                string strokes = string.Join('/', RowsOf(font, plain));
                foreach (char letter in accented)
                {
                    Expect.True(font.InkOf(letter) is { } ink && font.InkOf(plain) is { } line && ink.End.Y == line.End.Y && ink.Position.Y < 0, $"{letter} of {file} stands on the line of {plain}, its mark above the cell: {font.InkOf(letter)}, {font.InkOf(plain)}");
                    if (plain != 'N')
                        Expect.Equal(strokes, string.Join('/', RowsOf(font, letter).Skip(2)), $"{letter} of {file}, below its mark and the clear row");
                }
            }
        }

        // The rows a letter draws, without its outline, each as text; rows alike one after another are one.
        static List<string> RowsOf(LetterFont font, char character)
        {
            TextServer server = TextServerManager.GetPrimaryInterface();
            Rid face = font.Face.GetRids()[0];
            var size = new Vector2I(font.Size, 0);
            long glyph = server.FontGetGlyphIndex(face, font.Size, character, 0);
            server.FontRenderGlyph(face, size, glyph);
            Image drawn = server.FontGetTextureImage(face, size, server.FontGetGlyphTextureIdx(face, size, glyph)).GetRegion((Rect2I)server.FontGetGlyphUVRect(face, size, glyph));
            int left = (int)server.FontGetGlyphOffset(face, size, glyph).X;
            var rows = new List<string>();
            for (int y = 0; y < drawn.GetHeight(); y++)
            {
                string row = string.Concat(Enumerable.Range(0, font.Cell.X).Select(x => x >= left && x - left < drawn.GetWidth() && drawn.GetPixel(x - left, y).A > 0 ? '#' : '.'));
                if (rows.Count == 0 ? row.Contains('#') : row != rows[^1])
                    rows.Add(row);
            }

            if (rows[^1].All(pixel => pixel == '.'))
                rows.RemoveAt(rows.Count - 1);
            return rows;
        }
    }

    /// <summary>
    /// The letters on the buttons the messages draw are words over the buttons' grounds (#5395), and those on the keys the visor
    /// shows them as lie two pixels in from the key's sides and one from its top and foot; a button with a shape on it has none.
    /// </summary>
    [Check]
    public void TheLettersOnTheButtonsAreWords()
    {
        ContentLibrary content = ProjectContent.Library();
        Dictionary<string, string> glyphs = content.Data<MessageBoxStyleData>("messages/box.json").Written.Glyphs, keys = VisorBand.DataOf(content).Keys;
        string[] lettered = ["a", "b", "x", "y", "l", "r", "select", "xbox_a", "xbox_b", "xbox_x", "xbox_y"];
        foreach ((string control, string glyph) in glyphs)
        {
            bool words = lettered.Contains(control);
            Expect.Equal(words, content.Has(LettersOf(glyph)), $"the button {control}'s letters");
            Expect.Equal(words, content.Has(LettersOf(keys[glyph])), $"the letters of the button {control}'s key");
            if (!words)
                continue;
            string name = control == "select" ? "button_select" : $"button_{control[^1]}";
            Expect.Equal(name, content.Data<PlacedWordsData>(LettersOf(glyph)).Words);
            Expect.Equal(name, content.Data<PlacedWordsData>(LettersOf(keys[glyph])).Words);
            LiesOnItsKey(content, keys[glyph], control == "select" ? "SEL" : name[^1..].ToUpperInvariant());
        }

        LiesOnItsKey(content, "messages/lettering/key_select_low.png", "SEL");
    }

    /// <summary>The data file of the letters on the picture at <paramref name="picture"/>.</summary>
    /// <param name="picture">The picture's path.</param>
    private static string LettersOf(string picture) => System.IO.Path.ChangeExtension(picture, ".json");

    /// <summary>Checks that <paramref name="words"/> fill the key at <paramref name="key"/> but for its rim.</summary>
    /// <param name="content">The library the key and its lettering are read from.</param>
    /// <param name="key">The key's picture, by its path.</param>
    /// <param name="words">The letters on it.</param>
    private static void LiesOnItsKey(ContentLibrary content, string key, string words)
    {
        PlacedWordsData placed = content.Data<PlacedWordsData>(LettersOf(key));
        LetterFont font = LetterFont.Read(content, placed.Lettering);
        var size = (Vector2I)content.LoadTexture(key).GetSize();
        Expect.Equal(new Rect2I(2, 1, size.X - 4, size.Y - 2), Filled(font, words, new Vector2I(placed.X, placed.Y)), $"where {words} lies on {key}");
    }

    /// <summary>What <paramref name="words"/>, a line of <paramref name="font"/>'s letters, fill, their first cell at <paramref name="at"/>.</summary>
    /// <param name="font">The lettering, which draws each of them.</param>
    /// <param name="words">The words.</param>
    /// <param name="at">Where their first cell's corner is.</param>
    private static Rect2I Filled(LetterFont font, string words, Vector2I at)
    {
        Rect2I? all = null;
        for (int letter = 0; letter < words.Length; letter++)
        {
            if (font.InkOf(words[letter]) is not { } ink)
                continue;
            // As wide as the words are up to and with the letter, less the letter itself, is how far along it stands.
            ink.Position += at + new Vector2I(font.WidthOf(words[..(letter + 1)]) - font.Advance(words[letter]), 0);
            all = all?.Merge(ink) ?? ink;
        }

        return all ?? throw new InvalidOperationException($"The words {words} draw nothing.");
    }

    /// <summary>
    /// The copyright under the title is words (#5395), whose letters fill the 80 by 8 pixels the cartridge's picture of it did, and
    /// its fade shows them in the greys it ends on white from, one at each step.
    /// </summary>
    [Check]
    public void TheCopyrightIsWordsThatFadeIn()
    {
        ContentLibrary content = ProjectContent.Library();
        TitleFadingData copyright = content.Data<TitleData>("menus/title.json").Opening.Copyright;
        PlacedWordsData placed = content.Data<PlacedWordsData>(Menus.TitleCopyright.WordsFile);
        Expect.Equal("", copyright.Picture);
        LetterFont font = LetterFont.Read(content, placed.Lettering);
        Expect.Equal(new Rect2I(0, 0, 80, 8), Filled(font, "©1994 Nintendo", new Vector2I(placed.X, placed.Y)));
        Expect.True(copyright.Fade.Steps.All(step => step.Colours.Keys.SequenceEqual([placed.Lettering]) && step.Colours[placed.Lettering].Keys.SequenceEqual(["ffffff"])),
            "each step of its fade changes the colour of its letters and nothing else");
        Expect.Equal("ffffff", copyright.Fade.Steps[^1].Colours[placed.Lettering]["ffffff"]);
    }

    /// <summary>
    /// SAMUS over the equipment page, L, R and START on the pause screen's bar and the letters in the rings of the menus' legends
    /// are words (#5395), the bar's and the pages' among those of the pictures they were drawn in.
    /// </summary>
    [Check]
    public void TheLettersThatWereDrawnInThePagesAreWords()
    {
        ContentLibrary content = ProjectContent.Library();
        PauseData pause = content.Data<PauseData>("pause/pause.json");
        Expect.Equal("pause_heading_samus", pause.Equipment.Base.Words[^1].Words);
        Expect.Equal("button_l button_r pause_start", string.Join(" ", pause.Frame.SelectMany(picture => picture.Words).Select(words => words.Words)));
        Expect.Equal(new Rect2I(104, 40, 48, 7), Laid(pause.Equipment.Base.Words[^1], "SAMUS"));

        OptionsMenuData options = content.Data<OptionsMenuData>("menus/options.json");
        Expect.Equal("button_a button_b", Ringed(options.Primary.Words));
        foreach (WordedPictureData page in options.Special.Values)
            Expect.Equal("button_a", Ringed(page.Words));
        foreach (PlacedPictureData frame in content.Data<SaveMapData>("menus/save_map.json").Room.Frames.Values)
            Expect.Equal("button_a button_b", Ringed(frame.Words));

        static string Ringed(IEnumerable<PlacedWordsData> words) =>
            string.Join(" ", words.Select(each => each.Words).Where(name => name.StartsWith("button_", StringComparison.Ordinal)));

        Rect2I Laid(PlacedWordsData placed, string words) => Filled(LetterFont.Read(content, placed.Lettering), words, new Vector2I(placed.X, placed.Y));
    }
}
