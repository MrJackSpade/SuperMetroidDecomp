using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests;

/// <summary>
/// Words of the game's screens fit where they are laid in every language: none lies over a picture's drawing, over other
/// words or past the screen's edge, and the English lie where the cartridge laid them (#5395).
/// </summary>
public sealed class TranslatedWordsFitChecks
{
    /// <summary>
    /// The mark of a saved game on Hard ends no further right than its time does, on the main page and on the others; the
    /// English begins where the time does.
    /// </summary>
    [Check]
    public void TheMarkOfHardEndsNoFurtherThanTheTimeAboveIt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        FileSelectData data = content.Data<FileSelectData>("menus/file_select.json");
        var wrong = new List<string>();
        foreach ((string language, GameText text) in Languages(content))
        {
            foreach (FileSlotData slot in data.MainSlots.Concat(data.DataSlots))
            {
                PixelText mark = FileSelectMode.HardMark(data, PixelPosition.FromWhole(slot.Time.X, slot.Time.Y), content, text);
                float end = mark.Position.X + mark.GetMinimumSize().X, timeEnd = slot.Time.X + (data.ColonColumn + 3) * data.GlyphWidth;
                if (end > timeEnd || (language == "english" && mark.Position.X != slot.Time.X))
                    wrong.Add($"{language}'s \"{mark.Text}\" from {mark.Position.X} to {end}, under a time from {slot.Time.X} to {timeEnd}");
                mark.Free();
            }
        }

        Expect.Equal("", string.Join("; ", wrong));
    }

    /// <summary>
    /// The words of the options' first page, of a saved game's map, of the equipment page's headings and of the reserves' mode
    /// lie where their pictures show nothing, clear of one another; the English lie at the places their data gives.
    /// </summary>
    [Check]
    public void TheWordsOfAPictureLieClearOfItsDrawingAndOfOneAnother()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        PauseEquipmentData equipment = content.Data<PauseData>("pause/pause.json").Equipment;
        WordedPictureData options = content.Data<OptionsMenuData>("menus/options.json").Primary;
        List<(string Picture, List<PlacedWordsData> Words)> pictures =
        [
            (options.Picture, options.Words),
            .. new[] { equipment.Base, equipment.Reserve.Auto, equipment.Reserve.Manual }
                .Concat(content.Data<SaveMapData>("menus/save_map.json").Room.Frames.Values).Select(shown => (shown.Picture, shown.Words)),
        ];
        var wrong = new List<string>();
        foreach ((string picture, List<PlacedWordsData> words) in pictures)
        {
            Image drawn = content.LoadTexture(picture).GetImage();
            foreach ((string language, GameText text) in Languages(content))
            {
                var parent = new Node2D();
                PlacedWords.Lay(parent, words, content, text);
                PixelText[] laid = [.. parent.GetChildren().Cast<PixelText>()];
                Expect.Equal(words.Count, laid.Length);
                for (int index = 0; index < laid.Length; index++)
                {
                    Rect2I area = AreaOf(laid[index]);
                    string said = $"{language}'s \"{laid[index].Text}\" on {picture}";
                    if (language == "english" && area.Position != new Vector2I(words[index].X, words[index].Y))
                        wrong.Add($"{said} is moved to {area.Position}");
                    // SAMUS stands over the one pixel of its last letter's foot that the cartridge draws and a font cannot (#5395).
                    if (words[index].Words != "pause_heading_samus" && ShowsUnder(drawn, area))
                        wrong.Add($"{said} lies over its drawing");
                    if (laid.Take(index).Any(other => AreaOf(other).Intersects(area)))
                        wrong.Add($"{said} lies over other words");
                }

                parent.Free();
            }
        }

        Expect.Equal("", string.Join("; ", wrong));
    }

    /// <summary>The message that the game is saved ends at least a letter's cell before its box does.</summary>
    [Check]
    public void TheMessageThatTheGameIsSavedEndsInsideItsBox()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        NoticeData notice = content.Data<MessageBoxStyleData>("messages/box.json").Notices["save_completed"];
        LetterFont lettering = LetterFont.Read(content, notice.Lettering);
        Image box = content.LoadTexture(notice.Picture).GetImage();
        var wrong = new List<string>();
        foreach ((string language, GameText text) in Languages(content))
        {
            string said = text.Get(notice.Words);
            int last = notice.Lines[0].X + lettering.WidthOf(said) + lettering.Cell.X - 1;
            if (last >= box.GetWidth() || box.GetPixel(last, notice.Lines[0].Y).A == 0)
                wrong.Add($"{language}'s \"{said}\"");
        }

        Expect.Equal("", string.Join("; ", wrong));
    }

    /// <summary>Every language's words, laid out as the game lays them out in that language.</summary>
    /// <param name="content">The library they are read from.</param>
    private static IEnumerable<(string Language, GameText Text)> Languages(ContentLibrary content)
    {
        GameDefinition game = ProjectDefinition.Loaded;
        foreach (string language in content.DataNamesIn(game.LanguagesFolder))
        {
            GameText words = GameText.Read(content, $"{game.LanguagesFolder}/{language}.json");
            string layout = game.LayoutLanguage(words) ?? language;
            yield return (language, layout == language ? words : words.LaidOutAs(GameText.Read(content, $"{game.LanguagesFolder}/{layout}.json")));
        }
    }

    /// <summary>The pixels <paramref name="words"/> take on what they are laid on: each letter's cell or width, and the cell's height.</summary>
    /// <param name="words">The words, laid at their place.</param>
    private static Rect2I AreaOf(PixelText words) => new((Vector2I)words.Position, (Vector2I)words.GetMinimumSize());

    /// <summary>Whether <paramref name="picture"/> shows anything but its black ground in <paramref name="area"/>.</summary>
    /// <param name="picture">The picture words are laid on.</param>
    /// <param name="area">The pixels the words take.</param>
    private static bool ShowsUnder(Image picture, Rect2I area)
    {
        // A closing bracket's own space after it may lie past the picture's side, as the cartridge's does: only what is on the picture is looked at.
        Rect2I on = area.Intersection(new Rect2I(Vector2I.Zero, picture.GetSize()));
        for (int y = on.Position.Y; y < on.End.Y; y++)
        {
            for (int x = on.Position.X; x < on.End.X; x++)
            {
                if (picture.GetPixel(x, y) is { A: > 0 } shown && (shown.R > 0 || shown.G > 0 || shown.B > 0))
                    return true;
            }
        }

        return false;
    }
}
