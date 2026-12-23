using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Letters the cartridge draws as part of a picture that nothing but where they stand tells apart from it (#5395): a
/// button's letter in a ring of its own colour, the slanted SAMUS over the equipment page, whose letters reach over one
/// another's edges, the small words of the copyright. Each is said by the columns it stands in, and is taken out of the
/// picture into a lettering of just the letters drawn, which the game writes the words in where the cartridge drew them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Some words a picture draws, by where each of their letters stands.</summary>
    /// <param name="Lettering">The lettering the letters are taken into.</param>
    /// <param name="Name">The name the game finds the words by.</param>
    /// <param name="Text">What they say, a space where two letters are parted by one.</param>
    /// <param name="Top">The row of the picture the letters' first row is on, from 0.</param>
    /// <param name="Rows">How many rows high the letters are, a cell's at most.</param>
    /// <param name="Ink">The one colour the letters are drawn in.</param>
    /// <param name="Letters">Each letter's first column in the picture and how many it is wide, the spaces left out.</param>
    private sealed record PlacedLetters(PlacedLettering Lettering, string Name, string Text, int Top, int Rows, RgbaPixel Ink, (int Left, int Width)[] Letters);

    /// <summary>
    /// A lettering of the letters taken out of pictures by where they stand, each as wide as it is drawn. It is written as
    /// it is drawn, with no letter added: what is written in it is the same in every language.
    /// </summary>
    /// <param name="file">The data file it is written to, which the words written in it name.</param>
    private sealed class PlacedLettering(string file)
    {
        /// <summary>Each letter's ink, a cell high from its first row, and how wide it is, by character.</summary>
        private readonly Dictionary<char, (bool[] Ink, int Width)> _letters = [];

        /// <summary>The characters in the order they were first taken.</summary>
        private readonly List<char> _order = [];

        /// <summary>How far the second of each two letters side by side begins after the first.</summary>
        private readonly Dictionary<string, int> _steps = new(StringComparer.Ordinal);

        /// <summary>How far the letter after a space begins after the letter before it, by the letter before it.</summary>
        private readonly Dictionary<char, int> _stepsOverSpace = [];

        /// <summary>
        /// Takes <paramref name="words"/> out of <paramref name="pixels"/>, each letter's place taking the colour beside it,
        /// and gives them back placed where they were.
        /// </summary>
        /// <param name="pixels">The picture, row by row, which is changed.</param>
        /// <param name="width">How many pixels a row of it has.</param>
        /// <param name="words">The words, and where their letters stand.</param>
        /// <param name="from">The picture, named in a failure.</param>
        /// <exception cref="InvalidDataException">A letter does not stand where it is said to, or is drawn or laid otherwise than before.</exception>
        public PlacedWordsData Take(RgbaPixel[] pixels, int width, PlacedLetters words, string from)
        {
            string text = words.Text.Replace(" ", "", StringComparison.Ordinal);
            if (text.Length != words.Letters.Length || words.Rows > Cell)
                throw new InvalidDataException($"The words {words.Text} of {from} are {text.Length} letters in {words.Rows} rows, and are given {words.Letters.Length} places.");
            var drawn = (RgbaPixel[])pixels.Clone();
            for (int index = 0; index < text.Length; index++)
            {
                (int left, int wide) = words.Letters[index];
                var ink = new bool[wide * Cell];
                for (int y = 0; y < words.Rows; y++)
                {
                    int row = (words.Top + y) * width;
                    for (int x = 0; x < wide; x++)
                    {
                        if (drawn[row + left + x] != words.Ink)
                            continue;
                        ink[y * wide + x] = true;
                        pixels[row + left + x] = Beside(drawn.AsSpan(row, width), left + x, words.Ink, from);
                    }
                }

                // A letter fills the columns it is said to stand in, from its first to its last.
                if (!Enumerable.Range(0, Cell).Any(y => ink[y * wide]) || !Enumerable.Range(0, Cell).Any(y => ink[y * wide + wide - 1]))
                    throw new InvalidDataException($"The {text[index]} of the words {words.Text} is not drawn in columns {left} to {left + wide - 1} of {from}.");
                if (_letters.TryAdd(text[index], (ink, wide)))
                    _order.Add(text[index]);
                else if (_letters[text[index]] is var known && (known.Width != wide || !known.Ink.AsSpan().SequenceEqual(ink)))
                    throw new InvalidDataException($"The {text[index]} of the words {words.Text} in {from} is drawn otherwise than {file} has it.");
            }

            for (int at = 0, letter = 0; at < words.Text.Length; at++)
            {
                if (words.Text[at] == ' ')
                    continue;
                if (letter > 0)
                {
                    int step = words.Letters[letter].Left - words.Letters[letter - 1].Left;
                    bool alike = words.Text[at - 1] == ' '
                        ? _stepsOverSpace.TryAdd(text[letter - 1], step) || _stepsOverSpace[text[letter - 1]] == step
                        : _steps.TryAdd(text.Substring(letter - 1, 2), step) || _steps[text.Substring(letter - 1, 2)] == step;
                    if (!alike)
                        throw new InvalidDataException($"The {text[letter]} of the words {words.Text} in {from} stands otherwise after the {text[letter - 1]} than {file} has it.");
                }

                letter++;
            }

            return new PlacedWordsData { Words = words.Name, Lettering = file, X = words.Letters[0].Left, Y = words.Top, Centred = InMiddle(words.Letters[0].Left, words.Letters[^1].Left + words.Letters[^1].Width - words.Letters[0].Left, width) };
        }

        /// <summary>The colour of the nearest pixel to the left of <paramref name="at"/> on its row that is not ink, or to its right where there is none.</summary>
        /// <param name="row">The row as it was drawn.</param>
        /// <param name="at">The column of a pixel of ink.</param>
        /// <param name="ink">The colour of the ink.</param>
        /// <param name="from">The picture, named in a failure.</param>
        private static RgbaPixel Beside(ReadOnlySpan<RgbaPixel> row, int at, RgbaPixel ink, string from)
        {
            int left = row[..at].LastIndexOfAnyExcept(ink), right = row[at..].IndexOfAnyExcept(ink);
            return left >= 0 ? row[left] : right >= 0 ? row[at + right] : throw new InvalidDataException($"A row of {from} is nothing but the ink of its letters.");
        }

        /// <summary>
        /// Writes the letters taken so far, in <paramref name="colour"/>, to <paramref name="to"/>, or to the lettering's own
        /// file, and gives the file back. The same letters in another colour are the same font (<see cref="Fonts.LetteringFont"/>).
        /// </summary>
        /// <param name="tree">The tree it is written into.</param>
        /// <param name="colour">The colour the letters are shown in.</param>
        /// <param name="to">The data file; null for its own.</param>
        public string Write(EngineAssetTree tree, RgbaPixel colour, string? to = null)
        {
            // A letter takes the next as far on as its words lay the most distant after it, a nearer one being kerned so;
            // and one no other follows, a clear column past its own.
            var advances = _order.ToDictionary(letter => letter, letter => _steps.Where(step => step.Key[0] == letter)
                .Select(step => step.Value).DefaultIfEmpty(_letters[letter].Width + 1).Max());
            var kerning = _steps.Where(step => step.Value != advances[step.Key[0]]).ToDictionary(step => step.Key, step => step.Value - advances[step.Key[0]], StringComparer.Ordinal);
            int[] spaces = [.. _stepsOverSpace.Select(step => step.Value - advances[step.Key]).Distinct()];
            if (spaces.Length > 1 || spaces.Any(space => space <= 0))
                throw new InvalidDataException($"The spaces of {file} are {string.Join(" and ", spaces)} pixels wide, not one width.");
            int cell = _letters.Values.Select(letter => letter.Width).Concat(advances.Values).Concat(spaces).Max();
            var lettering = new Lettering(cell, Cell, proportional: true) { Kerning = kerning };
            foreach (char letter in _order)
            {
                (bool[] ink, int width) = _letters[letter];
                var pixels = new RgbaPixel[cell * Cell];
                for (int at = 0; at < ink.Length; at++)
                {
                    if (ink[at])
                        pixels[at / width * cell + at % width] = colour;
                }

                lettering.Add(letter, pixels, advances[letter]);
            }

            foreach (int space in spaces)
                lettering.Add(' ', new RgbaPixel[cell * Cell], space);
            return lettering.WriteAsDrawn(tree, to ?? file);
        }
    }
}
