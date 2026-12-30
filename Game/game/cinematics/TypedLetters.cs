using Engine.Ui;

namespace Game.Cinematics;

/// <summary>
/// Words a cinematic types out a letter at a time: how many of their characters are shown, and how many more updates
/// until the next. The cinematic says how long each letter shows, and what else comes with a letter, as each of the
/// cartridge's typed texts has a pace of its own; this keeps the count and shows the letters.
/// </summary>
public sealed class TypedLetters
{
    /// <summary>What comes with a letter, taking no time of its own.</summary>
    public enum Along
    {
        /// <summary>A space comes with the letter after it.</summary>
        SpacesBefore,

        /// <summary>Going on to the next line comes with the letter before it.</summary>
        LineEndsAfter,
    }

    /// <summary>The words being typed; null until some are begun.</summary>
    private PixelText? _words;

    /// <summary>How many characters of the words are shown.</summary>
    public int Shown { get; private set; }

    /// <summary>How many more updates until the next letter, or until whatever the cinematic has follow the last.</summary>
    public int Wait { get; set; }

    /// <summary>Whether every character of the words is shown.</summary>
    public bool IsWhole => Shown >= Words.Text.Length;

    /// <summary>Begins on words, none of them typed yet. The wait is left as it is, for the cinematic to set.</summary>
    /// <param name="words">What shows the words, which shows as many of them as are typed.</param>
    public void Begin(PixelText words)
    {
        ArgumentNullException.ThrowIfNull(words);
        (_words, Shown) = (words, 0);
    }

    /// <summary>Counts one update off the wait, and returns whether there is still some of it left.</summary>
    public bool Waits()
    {
        if (Wait > 0)
            Wait--;
        return Wait > 0;
    }

    /// <summary>Shows the next letter, and what comes along with it.</summary>
    /// <param name="along">What comes with the letter.</param>
    public void TypeNext(Along along)
    {
        PixelText words = Words;
        string text = words.Text;
        Shown++;
        switch (along)
        {
            case Along.SpacesBefore:
                while (Shown < text.Length && char.IsWhiteSpace(text[Shown - 1]))
                    Shown++;
                break;

            case Along.LineEndsAfter:
                while (Shown < text.Length && char.IsControl(text[Shown]))
                    Shown++;
                break;

            default:
                throw new InvalidOperationException($"Nothing named {along} comes along with a typed letter.");
        }

        words.VisibleCharacters = Shown;
    }

    /// <summary>The words being typed, once some are begun.</summary>
    private PixelText Words => _words ?? throw new InvalidOperationException("No words are being typed.");
}
