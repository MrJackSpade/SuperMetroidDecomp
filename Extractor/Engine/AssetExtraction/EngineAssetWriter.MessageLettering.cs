using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The lettering the Godot game writes its item messages in (#4480 to #4500), in place of the cartridge's pictures of
/// them: each item's message is its name over the manual's description of it and how it is used in the control style
/// set, the box sized to its words. The letters are the cartridge's own capitals, the characters its message boxes'
/// titles are spelled in, in the ink of the titles and in the ink of the panels' words; the buttons and the items' icons
/// are those the cartridge's panels show. The cartridge has no letters of the panels' small words to spell other words
/// with: those are drawn two letters to a character, whole words of them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The folder of the lettering.</summary>
    private const string LetteringFolder = "messages/lettering";

    /// <summary>The width of a written box, in pixels: the cartridge's panels'.</summary>
    private const int WrittenBoxWidth = 208;

    /// <summary>The edge of a written box about its words, in pixels: a character's cell.</summary>
    private const int WrittenBoxMargin = 8;

    /// <summary>The size of a character of the cartridge's messages, in pixels each way.</summary>
    private const int Cell = 8;

    /// <summary>
    /// Each character of the lettering, the character of the HUD's that draws it, and which of its four inks is the
    /// letter's; the others show nothing. The letters, the hyphen and the stops are the titles' (their letter is the
    /// first ink, the box the last); the figures are the HUD's small ones (their letter is the first ink, their edge
    /// the second); the ampersand is the panels' (its letter is the second ink).
    /// </summary>
    private static IReadOnlyList<(char Character, int Tile, int Ink)> LetteringCharacters()
    {
        var characters = new List<(char, int, int)>();
        for (int letter = 0; letter < GameplayMessageTitleDefinitions.LetterCount; letter++)
            characters.Add(((char)('A' + letter), GameplayMessageTitleDefinitions.FirstLetterTile + letter, 1));
        // The HUD's small figures run 1 to 9, then 0.
        for (int figure = 0; figure < 10; figure++)
            characters.Add(((char)('0' + figure), figure == 0 ? 0x45 : 0x3B + figure, 1));
        characters.AddRange([('.', 0xFA, 1), (',', 0xFB, 1), ('\'', 0xFD, 1), ('?', 0xFE, 1), ('!', 0xFF, 1), ('-', 0xCF, 1), ('&', 0xC8, 2)]);
        return characters;
    }

    /// <summary>
    /// The cells of each item's icon in its panel, the cartridge's "select [icon]", and the Bombs' picture of Samus
    /// rolling up (#4787): its first column, how many columns it takes, its first row and how many rows.
    /// </summary>
    private static readonly IReadOnlyDictionary<GameplayMessageId, (int Column, int Columns, int Row, int Rows)> IconCells =
        new Dictionary<GameplayMessageId, (int, int, int, int)>
        {
            [GameplayMessageId.MissileTank] = (9, 3, 3, 2),
            [GameplayMessageId.SuperMissileTank] = (10, 2, 3, 2),
            [GameplayMessageId.PowerBombTank] = (8, 2, 3, 2),
            [GameplayMessageId.GrappleBeam] = (8, 2, 3, 2),
            [GameplayMessageId.XrayScope] = (8, 2, 3, 2),
            [GameplayMessageId.Bombs] = (5, 4, 2, 3),
        };

    /// <summary>
    /// The shapes the cartridge has no letter for, each kept with the extractor (<see cref="Shape"/>) on the grid of its
    /// letters, under the name a message's glyph is kept under, with the cartridge letter whose ink and ground it is drawn in:
    /// PlayStation's face buttons, each in the letter's nearest its own colour (cross blue as X, circle orange as B, square
    /// pink as A, triangle green as Y); and the directional pad's ways (<c>{down}</c>), which the cartridge writes as words, an
    /// arrow each, as Select's, the cartridge's buttons that are not face buttons.
    /// </summary>
    private static readonly (string Name, ControllerButton InkOf, string Made)[] DrawnGlyphs =
    [
        ("cross", ControllerButton.X, "PlayStation's cross"), ("circle", ControllerButton.B, "PlayStation's circle"),
        ("square", ControllerButton.A, "PlayStation's square"), ("triangle", ControllerButton.Y, "PlayStation's triangle"),
        ("up", ControllerButton.Select, "the directional pad's up, an arrow"), ("down", ControllerButton.Select, "the directional pad's down, an arrow"),
        ("left", ControllerButton.Select, "the directional pad's left, an arrow"), ("right", ControllerButton.Select, "the directional pad's right, an arrow"),
    ];

    /// <summary>
    /// Xbox's face-button colours, by the cartridge letter each recolours, kept under <c>xbox_</c> and the letter: A green,
    /// B red, X blue, Y yellow, each a colour the console can show.
    /// </summary>
    private static readonly (ControllerButton Letter, string Name, RgbaPixel Ink)[] XboxColours =
    [
        (ControllerButton.A, "a", new RgbaPixel(64, 184, 48)),
        (ControllerButton.B, "b", new RgbaPixel(232, 48, 40)),
        (ControllerButton.X, "x", new RgbaPixel(40, 104, 232)),
        (ControllerButton.Y, "y", new RgbaPixel(248, 200, 24)),
    ];

    /// <summary>The cell of each panel's button: where the missile's panel shows it.</summary>
    private const int ButtonColumn = 21, ButtonRow = 4;

    /// <summary>
    /// Writes the lettering of the written messages, once for all the sets of graphics, as the pictures it is cut from
    /// are the same in each (which this checks): the fonts, a cell of the box, each button's glyph and key, with the letters on
    /// them, and each item's icon.
    /// Gives back the part of how a message is shown that names them.
    /// </summary>
    /// <param name="family">The family of the messages' sheets.</param>
    /// <param name="graphicsSets">The name of every set of graphics that has such a sheet, at least one.</param>
    /// <exception cref="InvalidDataException">The sets of graphics do not all show the messages alike, or a picture is not as the lettering takes it to be.</exception>
    private MessageLetteringData WriteMessageLettering(string family, IReadOnlyList<string> graphicsSets)
    {
        string first = graphicsSets[0];
        // What the lettering is cut from is drawn alike for every set of graphics, or one lettering could not serve them all.
        (RgbaPixel[] Pixels, int Width, int Height) Picture(string set, ShownMessage form)
        {
            var picture = _sheets.PictureOf(family, "Messages." + set, form.FrameName);
            foreach (string other in graphicsSets.Where(other => other != set))
            {
                if (!_sheets.PictureOf(family, "Messages." + other, form.FrameName).Pixels.AsSpan().SequenceEqual(picture.Pixels))
                    throw new InvalidDataException($"The message {form.FrameName} is drawn otherwise for {other} than for {set}: one lettering cannot be cut from it for both.");
            }

            return picture;
        }

        var energyTank = Picture(first, new ShownMessage(GameplayMessageId.EnergyTank, null, null));
        var speedBooster = Picture(first, new ShownMessage(GameplayMessageId.SpeedBooster, ControllerButton.B, null));
        // The box is the colour the title's border row shows in its middle; the titles' ink is the title's one other
        // colour; the words' ink is the one colour the speed booster's line of words shows besides the box and its button.
        RgbaPixel box = energyTank.Pixels[energyTank.Width / 2];
        RgbaPixel titleInk = OnlyOtherColour(energyTank.Pixels, box, "the energy tank's title");
        var line = new List<RgbaPixel>();
        for (int y = ButtonRow * Cell; y < (ButtonRow + 1) * Cell; y++)
        {
            for (int x = 0; x < speedBooster.Width; x++)
            {
                if (x / Cell != 16)
                    line.Add(speedBooster.Pixels[y * speedBooster.Width + x]);
            }
        }

        RgbaPixel wordInk = OnlyOtherColour([.. line.Where(pixel => pixel.A != 0)], box, "the speed booster's words");

        string Cut(string name, (RgbaPixel[] Pixels, int Width, int Height) picture, int column, int columns, int row, int rows) =>
            CutAs($"{LetteringFolder}/{name}.png", name, picture, column, columns, row, rows);

        string CutAs(string path, string name, (RgbaPixel[] Pixels, int Width, int Height) picture, int column, int columns, int row, int rows)
        {
            var pixels = new RgbaPixel[columns * Cell * rows * Cell];
            for (int y = 0; y < rows * Cell; y++)
                picture.Pixels.AsSpan((row * Cell + y) * picture.Width + column * Cell, columns * Cell).CopyTo(pixels.AsSpan(y * columns * Cell, columns * Cell));
            return SharedPicture(path, pixels, columns * Cell, rows * Cell, PictureSource.Made($"the lettering {name}, cut in cells from a message's picture"));
        }

        // A button's picture is its ground alone: the letter on it is the messages' own, in the button's ink, and lies on it as the
        // file beside the picture says (#5395). Its key on the visor is a whole white key, and its letter lies on that in white,
        // which the band cuts out of it.
        var glyphs = new Dictionary<string, string>(StringComparer.Ordinal);
        string onKey = WriteLettering("on_key", White);
        var inks = new Dictionary<RgbaPixel, string>();
        void Lettered(string control, string name, char letter, bool[] inked, RgbaPixel ground, RgbaPixel ink)
        {
            if (!inked.AsSpan().SequenceEqual(MessageLetterInk(letter)))
                throw new InvalidDataException($"The button {name} is not drawn with the messages' own {letter}.");
            if (!inks.TryGetValue(ink, out string? lettering))
                inks[ink] = lettering = WriteLettering($"on_button_{ink.R:x2}{ink.G:x2}{ink.B:x2}", ink);
            string words = ButtonLetter(letter);
            glyphs[control] = Ground(name, ground);
            WriteLettersOn(glyphs[control], new PlacedWordsData { Words = words, Lettering = lettering });
            (string key, PlaceData at) = Key(name, inked, blank: true);
            WriteLettersOn(key, new PlacedWordsData { Words = words, Lettering = onKey, X = at.X, Y = at.Y });
        }

        foreach (ControllerButton button in GameplayMessageBoxDefinitions.Buttons.GlyphOrder)
        {
            (RgbaPixel[] cell, RgbaPixel ground, RgbaPixel ink) = LetterCell(button);
            bool[] inked = [.. cell.Select(pixel => pixel == ink)];
            string name = ButtonPictureName(button);
            if (button == ControllerButton.Select)
                Select(ControlName(button), name, inked, ground, ink);
            else
                Lettered(ControlName(button), name, char.ToUpperInvariant(name.Single()), inked, ground, ink);
        }

        // SELECT's button says SEL, in narrow letters of its own, seven pixels tall. It has a second key a pixel less tall, for the
        // title's words, whose letters are six: on that the row just above the letters' middle is left out.
        void Select(string control, string name, bool[] inked, RgbaPixel ground, RgbaPixel ink)
        {
            const int high = 7, dropped = 2;
            PlacedWordsData Letters(PlacedLettering lettering, bool[] shape, int rows) => lettering.Take(
                [.. shape.Select(inside => inside ? ink : ground)], Cell, new PlacedLetters(lettering, Words("button_select", "SEL"), "SEL", 0, rows, ink, [(0, 2), (3, 2), (6, 2)]), name);

            var letters = new PlacedLettering($"{LetteringFolder}/select_letters.json");
            PlacedWordsData words = Letters(letters, inked, high);
            letters.Write(_tree, ink);
            glyphs[control] = Ground(name, ground);
            WriteLettersOn(glyphs[control], words);
            (string key, PlaceData at) = Key(name, inked, blank: true);
            WriteLettersOn(key, new PlacedWordsData { Words = words.Words, Lettering = letters.Write(_tree, White, $"{LetteringFolder}/select_on_key.json"), X = at.X, Y = at.Y });

            bool[] low = [.. inked.Take(dropped * Cell), .. inked.Skip((dropped + 1) * Cell), .. new bool[Cell]];
            var lowLetters = new PlacedLettering($"{LetteringFolder}/select_on_low_key.json");
            Letters(lowLetters, low, high - 1);
            (key, at) = Key(name + "_low", low, blank: true);
            WriteLettersOn(key, new PlacedWordsData { Words = words.Words, Lettering = lowLetters.Write(_tree, White), X = at.X, Y = at.Y });
        }

        // A letter's cell, its ground (its bottom row, all ground) and its ink (the cell's one other colour).
        (RgbaPixel[] Cell, RgbaPixel Ground, RgbaPixel Ink) LetterCell(ControllerButton button)
        {
            var letter = Picture(first, new ShownMessage(GameplayMessageId.MissileTank, button, null));
            RgbaPixel ground = letter.Pixels[((ButtonRow + 1) * Cell - 1) * letter.Width + ButtonColumn * Cell];
            RgbaPixel[] cell = [.. Enumerable.Range(0, Cell * Cell).Select(at => letter.Pixels[(ButtonRow * Cell + at / Cell) * letter.Width + ButtonColumn * Cell + at % Cell])];
            return (cell, ground, OnlyOtherColour(cell, ground, $"the {button} glyph"));
        }

        // A button's picture without its letter.
        string Ground(string name, RgbaPixel ground)
        {
            string path = $"{LetteringFolder}/button_{name}.png";
            _tree.WritePicture(path, Cell, Cell, [.. Enumerable.Repeat(ground, Cell * Cell)], PictureSource.Made($"the ground of the button {name}, whose letter is written on it"));
            return path;
        }

        // The letters on a picture lie as the data file beside it, named as it is, says.
        void WriteLettersOn(string picture, PlacedWordsData letters) => _tree.WriteData(Path.ChangeExtension(picture, ".json"), letters.Serialize());

        // A button's glyph as the visor shows it (#5121): a white key, the glyph's ink cut out of it unless the key is blank,
        // with two pixels of key either side of the ink, one above and one below, and its corners cut. Gives where in it the
        // glyph's cell lies.
        (string Picture, PlaceData Cell) Key(string name, bool[] inked, bool blank)
        {
            int[] across = [.. Enumerable.Range(0, Cell).Where(x => Enumerable.Range(0, Cell).Any(y => inked[y * Cell + x]))];
            int[] down = [.. Enumerable.Range(0, Cell).Where(y => Enumerable.Range(0, Cell).Any(x => inked[y * Cell + x]))];
            int width = across[^1] - across[0] + 5, height = down[^1] - down[0] + 3;
            var pixels = new RgbaPixel[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int atX = across[0] + x - 2, atY = down[0] + y - 1;
                    bool cut = (x == 0 || x == width - 1) && (y == 0 || y == height - 1);
                    if (!cut && (blank || !(atX >= 0 && atX < Cell && atY >= 0 && atY < Cell && inked[atY * Cell + atX])))
                        pixels[y * width + x] = White;
                }
            }

            string path = $"{LetteringFolder}/key_{name}.png";
            _tree.WritePicture(path, width, height, pixels, PictureSource.Made(blank ? $"a blank white key for the letters of button_{name}" : $"a white key with the ink of button_{name} cut out of it"));
            return (path, Place(2 - across[0], 1 - down[0]));
        }

        foreach ((string name, ControllerButton inkOf, string made) in DrawnGlyphs)
        {
            (_, RgbaPixel ground, RgbaPixel ink) = LetterCell(inkOf);
            bool[] shape = Shape(name).Ink;
            string path = $"{LetteringFolder}/button_{name}.png";
            _tree.WritePicture(path, Cell, Cell, [.. shape.Select(inked => inked ? ink : ground)], PictureSource.Made($"{made}, drawn on the grid of the cartridge's button letters"));
            glyphs[name] = path;
            Key(name, shape, blank: false);
        }

        // The cartridge's letters in Xbox's colours: each letter's ink made the colour of its button on an Xbox pad.
        foreach ((ControllerButton button, string letter, RgbaPixel colour) in XboxColours)
        {
            (RgbaPixel[] cell, RgbaPixel ground, RgbaPixel ink) = LetterCell(button);
            Lettered("xbox_" + letter, "xbox_" + letter, char.ToUpperInvariant(letter.Single()), [.. cell.Select(pixel => pixel == ink)], ground, colour);
        }

        var icons = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((GameplayMessageId message, (int column, int columns, int row, int rows)) in IconCells)
        {
            var form = new ShownMessage(message, ControllerButton.X, null);
            // The Bombs' picture of Samus is drawn otherwise in Crocomire's set of graphics, a room the Bombs' message is
            // never shown in: it is cut in the usual colours.
            var picture = message == GameplayMessageId.Bombs ? _sheets.PictureOf(family, "Messages." + first, form.FrameName) : Picture(first, form);
            // The grapple beam's icon and the X-ray scope's are those the HUD shows as they are selected (#5558).
            string name = MessageName(message) + "_icon";
            HudIcon? shown = message switch { GameplayMessageId.GrappleBeam => HudIcon.Grapple, GameplayMessageId.XrayScope => HudIcon.XRay, _ => null };
            icons[MessageName(message)] = shown is { } icon
                ? CutAs(HudPicturePath((_cartridge.Maps.Game.GameplayHud.Icon(icon, added: true, HudIconShade.Selected)
                    ?? throw new InvalidDataException($"The HUD shows nothing for {icon} when it is selected.")).Image), name, picture, column, columns, row, rows)
                : Cut(name, picture, column, columns, row, rows);
        }

        return new MessageLetteringData
        {
            TitleFont = WriteLettering("title_font", titleInk),
            TextFont = WriteLettering("text_font", wordInk),
            Box = Cut("box", energyTank, energyTank.Width / 2 / Cell, 1, 0, 1),
            Width = WrittenBoxWidth,
            Margin = WrittenBoxMargin,
            Glyphs = glyphs,
            Icons = icons,
        };
    }

    /// <summary>
    /// Writes a lettering of the cartridge's message letters (<see cref="LetteringCharacters"/>) in <paramref name="ink"/>,
    /// named <paramref name="name"/>, and gives back its data file: each letter its character's ink, all else clear.
    /// </summary>
    /// <param name="name">What it is called, which names its files.</param>
    /// <param name="ink">The one colour its letters are drawn in.</param>
    private string WriteLettering(string name, RgbaPixel ink)
    {
        IReadOnlyList<(char Character, int Tile, int Ink)> characters = LetteringCharacters();
        var strip = new RgbaPixel[Cell * characters.Count * Cell];
        for (int index = 0; index < characters.Count; index++)
        {
            bool[] inked = MessageLetterInk(characters[index].Character);
            for (int at = 0; at < inked.Length; at++)
                strip[at / Cell * Cell * characters.Count + index * Cell + at % Cell] = inked[at] ? ink : default;
        }

        return Lettering.FromStrip(strip, new string([.. characters.Select(character => character.Character)]), Cell, Cell)
            .Write(_tree, $"{LetteringFolder}/{name}.json");
    }

    /// <summary>Which pixels of its cell, row by row, the messages' letter <paramref name="character"/> inks, as the HUD's characters draw it.</summary>
    /// <param name="character">One of <see cref="LetteringCharacters"/>.</param>
    private bool[] MessageLetterInk(char character)
    {
        CartridgeAddressSpace cartridge = _cartridge.Cartridge;
        (_, int tile, int letterInk) = LetteringCharacters().Single(each => each.Character == character);
        int address = CartridgeTables.MapSourceDefinitions.Artwork.HudCharacters + tile * 16;
        var inked = new bool[Cell * Cell];
        for (int y = 0; y < Cell; y++)
        {
            byte low = cartridge.ReadCartridgeByte(address + y * 2), high = cartridge.ReadCartridgeByte(address + y * 2 + 1);
            for (int x = 0; x < Cell; x++)
            {
                int bit = 7 - x;
                inked[y * Cell + x] = (((low >> bit) & 1) | (((high >> bit) & 1) << 1)) == letterInk;
            }
        }

        return inked;
    }

    /// <summary>The one colour of <paramref name="pixels"/> besides the clear and <paramref name="box"/>.</summary>
    /// <param name="pixels">The pixels of a picture on the message box.</param>
    /// <param name="box">The box's own colour, which is passed over.</param>
    /// <param name="what">What the picture shows, named in a failure.</param>
    /// <exception cref="InvalidDataException">There is not exactly one.</exception>
    private static RgbaPixel OnlyOtherColour(IEnumerable<RgbaPixel> pixels, RgbaPixel box, string what)
    {
        RgbaPixel[] others = [.. pixels.Where(pixel => pixel.A != 0 && pixel != box).Distinct()];
        return others.Length == 1 ? others[0]
            : throw new InvalidDataException($"The lettering takes its ink from {what}, which shows {others.Length} colours besides its box, not one.");
    }
}
