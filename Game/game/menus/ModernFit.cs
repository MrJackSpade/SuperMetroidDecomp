using Godot;

namespace Game.Menus;

/// <summary>
/// Fitting words into the room the modern menus have for them: how wide words are in a font at a size, words cut short
/// with an ellipsis, broken into lines, kept to whole sentences, and a heading made smaller until it fits. It measures
/// and cuts; it draws nothing.
/// </summary>
internal static class ModernFit
{
    /// <summary>How wide <paramref name="words"/> are in <paramref name="font"/> at <paramref name="size"/>.</summary>
    internal static float Wide(Font font, string words, int size) => font.GetStringSize(words, HorizontalAlignment.Left, -1, size).X;

    /// <summary><paramref name="words"/>, cut short with an ellipsis where they are wider than <paramref name="width"/>.</summary>
    internal static string Fit(Font font, string words, int size, float width)
    {
        if (Wide(font, words, size) <= width)
            return words;
        string kept = words.TrimEnd('…');
        while (kept.Length > 1 && Wide(font, kept + "…", size) > width)
            kept = kept[..^1].TrimEnd();
        return kept + "…";
    }

    /// <summary>A heading at the largest size, to <paramref name="size"/>, that it is no wider than <paramref name="width"/> at; cut short where it is even at an answer's.</summary>
    internal static (string Words, int Size) Sized(Font font, string words, int size, float width)
    {
        while (size > ModernPage.AnswerSize && Wide(font, words, size) > width)
            size--;
        return (Fit(font, words, size, width), size);
    }

    /// <summary><paramref name="words"/> broken into lines no wider than <paramref name="width"/>, cut short past the <paramref name="most"/>.</summary>
    internal static List<string> Lines(Font font, string words, int size, float width, int most)
    {
        var lines = new List<string>();
        foreach (string paragraph in words.Split('\n'))
        {
            string line = "";
            foreach (string word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string longer = line.Length == 0 ? word : $"{line} {word}";
                if (line.Length > 0 && Wide(font, longer, size) > width)
                {
                    lines.Add(line);
                    line = word;
                }
                else
                {
                    line = longer;
                }
            }

            if (line.Length > 0)
                lines.Add(line);
        }

        if (lines.Count > most)
        {
            lines.RemoveRange(most, lines.Count - most);
            lines[^1] = Fit(font, lines[^1] + "…", size, width);
        }

        return lines;
    }

    /// <summary>As many of the sentences of <paramref name="words"/> as take no more than <paramref name="most"/> lines; its first, where that alone takes more.</summary>
    internal static string WholeSentences(Font font, string words, int size, float width, int most)
    {
        if (Lines(font, words, size, width, int.MaxValue).Count <= most)
            return words;
        string kept = "";
        for (int at = 0; at < words.Length; at++)
        {
            bool ends = words[at] is '.' or '!' or '?' && (at + 1 == words.Length || char.IsWhiteSpace(words[at + 1]));
            if (!ends && words[at] != '\n')
                continue;
            string longer = words[..(at + 1)].TrimEnd();
            if (Lines(font, longer, size, width, int.MaxValue).Count > most)
                break;
            kept = longer;
        }

        return kept.Length > 0 ? kept : words;
    }
}
