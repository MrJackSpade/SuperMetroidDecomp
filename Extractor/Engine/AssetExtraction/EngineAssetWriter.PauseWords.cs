using Rebirth.Values;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pause screen's words (#4829): the areas' names over its frame, its buttons' names, the equipment page's headings
/// and names of equipment and the reserves' mode, which the cartridge draws as pictures, cut from them into letterings of
/// their own (<see cref="CutWords"/>); and the reserves' figures, a cell each, as a lettering of the ten.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The words on each of the bar's buttons, lit.</summary>
    private static readonly IReadOnlyDictionary<PauseButtonLabel, string> ButtonWords = new Dictionary<PauseButtonLabel, string>
    {
        [PauseButtonLabel.Map] = "MAP",
        [PauseButtonLabel.Samus] = "SAMUS",
        [PauseButtonLabel.Exit] = "EXIT",
    };

    /// <summary>The name of each piece of equipment the equipment page lists, as the cartridge spells it.</summary>
    private static readonly IReadOnlyDictionary<PauseEquipmentLabelId, string> LabelWords = new Dictionary<PauseEquipmentLabelId, string>
    {
        [PauseEquipmentLabelId.Charge] = "CHARGE",
        [PauseEquipmentLabelId.Ice] = "ICE",
        [PauseEquipmentLabelId.Wave] = "WAVE",
        [PauseEquipmentLabelId.Spazer] = "SPAZER",
        [PauseEquipmentLabelId.Plasma] = "PLASMA",
        [PauseEquipmentLabelId.Varia] = "VARIA SUIT",
        [PauseEquipmentLabelId.Gravity] = "GRAVITY SUIT",
        [PauseEquipmentLabelId.MorphBall] = "MORPHING BALL",
        [PauseEquipmentLabelId.Bombs] = "BOMB",
        [PauseEquipmentLabelId.SpringBall] = "SPRING BALL",
        [PauseEquipmentLabelId.ScrewAttack] = "SCREW ATTACK",
        [PauseEquipmentLabelId.HiJump] = "HI-JUMP BOOTS",
        [PauseEquipmentLabelId.SpaceJump] = "SPACE JUMP",
        [PauseEquipmentLabelId.SpeedBooster] = "SPEED BOOSTER",
        [PauseEquipmentLabelId.Hyper] = "HYPER",
    };

    /// <summary>
    /// The equipment page's headings: the characters each is drawn with, in order along its row, and its words. The
    /// page's title, SAMUS, is slanted, its letters reaching over one another's edges, and is told apart by where its letters
    /// stand (<see cref="EquipmentTitle"/>).
    /// </summary>
    private static readonly (int[] Tiles, string Text, string Name)[] HeadingWords =
    [
        ([0x0F6, 0x0F7, 0x0F8], "SUIT", "pause_heading_suit"),
        ([0x107, 0x108, 0x109, 0x10A], "SUPPLY", "pause_heading_supply"),
        ([0x1B0, 0x1B1, 0x1B2], "MISC.", "pause_heading_misc"),
        ([0x0F9, 0x0FA, 0x0FB], "BEAM", "pause_heading_beam"),
        ([0x0A0, 0x0A1, 0x0A2], "BOOTS", "pause_heading_boots"),
    ];

    /// <summary>The slanted letters of the equipment page's title (#5395).</summary>
    private readonly PlacedLettering _equipmentTitleLetters = new("pause/samus_letters.json");

    /// <summary>The letters of the shoulder buttons, L and R, and those of START, on the strip of the pause screen's buttons (#5395).</summary>
    private readonly PlacedLettering _shoulderLetters = new("pause/shoulder_letters.json"), _startLetters = new("pause/start_letters.json");

    /// <summary>The colour of the letters on the shoulder buttons.</summary>
    private static readonly RgbaPixel ShoulderInk = new(66, 0, 140);

    /// <summary>Black, the colour of START's letters.</summary>
    private static readonly RgbaPixel Black = new(0, 0, 0);

    /// <summary>
    /// SAMUS, the equipment page's title, on the bar across its top. The cartridge draws its last S with the foot a pixel
    /// longer to the left than its first: that pixel stays the bar's, as a font draws a letter one way.
    /// </summary>
    private PlacedLetters EquipmentTitle() =>
        new(_equipmentTitleLetters, Words("pause_heading_samus", "SAMUS"), "SAMUS", 40, 7, White, [(104, 9), (113, 11), (124, 9), (134, 8), (143, 9)]);

    /// <summary>L and R on their buttons and START on its own, on the strip along the pause screen's foot.</summary>
    private PlacedLetters[] ButtonRowLetters() =>
    [
        new(_shoulderLetters, ButtonLetter('L'), "L", 6, 4, ShoulderInk, [(23, 3)]),
        new(_shoulderLetters, ButtonLetter('R'), "R", 6, 4, ShoulderInk, [(230, 4)]),
        new(_startLetters, Words("pause_start", "START"), "START", 10, 4, Black, [(135, 2), (138, 3), (142, 3), (146, 3), (150, 3)]),
    ];

    /// <summary>Writes the letterings of the title and of the strip's buttons, once their letters are taken.</summary>
    private void WritePauseLetterings()
    {
        _equipmentTitleLetters.Write(_tree, White);
        _shoulderLetters.Write(_tree, ShoulderInk);
        _startLetters.Write(_tree, Black);
    }

    /// <summary>The first character of the alphabet the frame spells the areas' names in, a letter a character.</summary>
    private const int AreaNameFirstLetter = 0x030;

    /// <summary>The pause screen's pictures as the cartridge lays them out, by name; null until one is first asked for.</summary>
    private Dictionary<string, ScreenPictureSubject>? _pauseSubjects;

    /// <summary>The pause screen's picture <paramref name="frame"/> as the cartridge lays it out.</summary>
    /// <param name="frame">The picture's name on the pause screen's sheet; one it does not hold throws.</param>
    private ScreenPictureSubject PauseSubject(string frame)
    {
        _pauseSubjects ??= PausePictureSheet.Subjects(_cartridge.Maps).ToDictionary(subject => subject.Name, StringComparer.Ordinal);
        return _pauseSubjects.TryGetValue(frame, out ScreenPictureSubject? subject) ? subject
            : throw new InvalidDataException($"The pause screen has no picture {frame}.");
    }

    /// <summary>The name of <paramref name="area"/> the frame spells over its backdrop: its letters' cells, and the words they spell.</summary>
    /// <param name="area">The area, which has a backdrop of its own.</param>
    /// <exception cref="InvalidDataException">The backdrop spells no name.</exception>
    private WordArt AreaNameOf(AreaId area)
    {
        string frame = PauseFramePictures.BackdropFrame(area);
        ScreenPictureSubject subject = PauseSubject(frame);
        int width = subject.Size.X;
        for (int row = 0; row < subject.Size.Y; row++)
        {
            bool IsLetter(int column) => subject.Tiles[row * width + column] is { } tile
                && tile.Tile >= AreaNameFirstLetter && tile.Tile < AreaNameFirstLetter + 26;
            int[] letters = [.. Enumerable.Range(0, width).Where(IsLetter)];
            if (letters.Length == 0)
                continue;
            int first = letters[0], last = letters[^1];
            string text = new([.. Enumerable.Range(first, last - first + 1)
                .Select(column => IsLetter(column) ? (char)('A' + subject.Tiles[row * width + column]!.Value.Tile - AreaNameFirstLetter) : ' ')]);
            return new WordArt(first, row, last - first + 1, 1, text, LetterInk.AllButDarkest, $"pause_area_{Named(area)}", "pause_area", Cells: true);
        }

        throw new InvalidDataException($"The pause screen's backdrop {frame} spells no area's name.");
    }

    /// <summary>
    /// The words of <paramref name="subject"/>, a page that spells them in the alphabet of a letter a cell the areas'
    /// names are in: each run of letters along a row, a cell between two of them a space; named from
    /// <paramref name="prefix"/> and the words. Words after a picture in the cell before them, as a legend's after its
    /// button, begin where they begin in every language (<see cref="WordArt.FromLeft"/>).
    /// </summary>
    /// <param name="subject">The page as the cartridge lays it out.</param>
    /// <param name="prefix">What the names of its words begin with.</param>
    /// <param name="family">The lettering the words are cut into, shared with others of its name.</param>
    private static IEnumerable<WordArt> CellWordsOf(ScreenPictureSubject subject, string prefix, string family)
    {
        int width = subject.Size.X;
        for (int row = 0; row < subject.Size.Y; row++)
        {
            bool IsLetter(int column) => column >= 0 && column < width && subject.Tiles[row * width + column] is { } tile
                && tile.Tile >= AreaNameFirstLetter && tile.Tile < AreaNameFirstLetter + 26;
            int column = 0;
            while (column < width)
            {
                if (!IsLetter(column))
                {
                    column++;
                    continue;
                }

                int first = column;
                while (IsLetter(column) || (IsLetter(column + 1) && IsLetter(column - 1)))
                    column++;
                string text = new([.. Enumerable.Range(first, column - first)
                    .Select(at => IsLetter(at) ? (char)('A' + subject.Tiles[row * width + at]!.Value.Tile - AreaNameFirstLetter) : ' ')]);
                bool afterPicture = first > 0 && subject.Tiles[row * width + first - 1] is not null;
                yield return new WordArt(first, row, column - first, 1, text, LetterInk.AllButDarkest, $"{prefix}_{Slug(text)}", family, Cells: true, FromLeft: afterPicture);
            }
        }
    }

    /// <summary>The words <paramref name="text"/> filling the whole of the picture <paramref name="frame"/>.</summary>
    /// <param name="sheet">The sheet the picture is on.</param>
    /// <param name="frame">The picture, whose size in cells, rounded up, is the words'.</param>
    /// <param name="text">The words it shows.</param>
    /// <param name="ink">Which of its colours the letters are.</param>
    /// <param name="name">The name the game finds the words by.</param>
    /// <param name="family">The lettering they are cut into, shared with others of its name.</param>
    private WordArt WholeWord(SpriteSheetId sheet, string frame, string text, LetterInk ink, string name, string family)
    {
        (int width, int height, _, _) = _sheets.SpriteSize(sheet, frame);
        return new WordArt(0, 0, (width + Cell - 1) / Cell, (height + Cell - 1) / Cell, text, ink, name, family);
    }

    /// <summary>The name of the equipment <paramref name="label"/> on its label, after its bullet, on <paramref name="row"/>.</summary>
    /// <param name="label">The equipment the label names.</param>
    /// <param name="row">The cell row of the picture the name is on, from 0.</param>
    private WordArt LabelWord(PauseEquipmentLabelId label, int row)
    {
        ScreenPictureSubject subject = PauseSubject(label == PauseEquipmentLabelId.Hyper
            ? PauseEquipmentPictures.HyperBeamsFrame
            : PauseEquipmentPictures.LabelFrame(label, PauseEquipmentLabelState.Enabled));
        return new WordArt(1, row, subject.Size.X - 1, 1, LabelWords[label], LetterInk.Darkest, $"pause_{Slug(LabelWords[label])}", "pause_label", FromLeft: true);
    }

    /// <summary>The reserves' mode line, MODE and the mode in brackets: white and grey letters on black.</summary>
    /// <param name="text">The whole line as shown; what follows its open bracket names it.</param>
    private WordArt ModeWord(string text) =>
        new(0, 0, 7, 1, text, LetterInk.AllButDarkest, $"pause_reserve_{Slug(text[(text.IndexOf('[', StringComparison.Ordinal) + 1)..])}", "pause_mode");

    /// <summary>The equipment page's headings, each where the base's characters spell it, in the middle of the gap its box's top line leaves for it.</summary>
    private IEnumerable<WordArt> BaseHeadings
    {
        get
        {
            ScreenPictureSubject subject = PauseSubject(PauseEquipmentPictures.BaseFrame);
            int width = subject.Size.X;
            foreach ((int[] tiles, string text, string name) in HeadingWords)
            {
                int at = Enumerable.Range(0, subject.Tiles.Length - tiles.Length + 1).Where(cell => cell % width + tiles.Length <= width)
                    .Where(cell => tiles.Select((tile, index) => subject.Tiles[cell + index] is { } shown && shown.Tile == tile).All(spells => spells))
                    .DefaultIfEmpty(-1).First();
                if (at < 0)
                    throw new InvalidDataException($"The equipment page's base does not spell its heading {text}.");
                yield return new WordArt(at % width, at / width, tiles.Length, 1, text, LetterInk.AllButDarkest, name, "pause_heading", InGap: true);
            }
        }
    }

    /// <summary>
    /// A lettering of a cell a character: <paramref name="given"/>, each the picture <paramref name="frames"/> names in
    /// the same place, side by side; written to <paramref name="name"/>, and its data file given back.
    /// </summary>
    /// <param name="sheet">The sheet the pictures are on.</param>
    /// <param name="frames">Each character's picture, a cell wide and all as high as the first.</param>
    /// <param name="given">The characters, one for each picture in the same order.</param>
    /// <param name="name">Where in the tree the lettering goes, without its extension.</param>
    /// <exception cref="InvalidDataException">A picture is not a cell.</exception>
    /// <param name="advance">How far one character lies from the next, when not a cell.</param>
    /// <param name="shades">The shades the pictures are drawn in.</param>
    /// <remarks>A character the pictures give more than once is written once, in the drawing they show most often.</remarks>
    private string CellLettering(SpriteSheetId sheet, IReadOnlyList<string> frames, string given, string name, int? advance = null, params string[] shades)
    {
        int tall = _sheets.SpriteSize(sheet, frames[0]).Height;
        var lettering = new LetteringCells(name, tall, advance);
        for (int index = 0; index < frames.Count; index++)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(sheet, frames[index], shades);
            if (width != Cell || height != tall)
                throw new InvalidDataException($"The picture {frames[index]} of a lettering is {width} by {height}, not a cell wide and {tall} high.");
            lettering.Add(given[index], pixels, frames[index]);
        }

        return lettering.Write(_tree);
    }
}
