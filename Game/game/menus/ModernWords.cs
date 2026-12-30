using System.Runtime.CompilerServices;
using Engine.Shared;

namespace Game.Menus;

/// <summary>
/// How the modern menus write the game's words, which are told in capitals: in sentence case. Which words keep their
/// capitals, and which are names, the game's text says (<c>menus_case_kept</c>, <c>menus_case_names</c>), so each language
/// says its own.
/// </summary>
internal static class ModernWords
{
    /// <summary>The words that keep their capitals, names and short forms, and the names as they are written, of a text.</summary>
    private sealed record Rules(HashSet<string> Kept, string[] Names);

    /// <summary>The rules read so far, for as long as their text is.</summary>
    private static readonly ConditionalWeakTable<GameText, Rules> Read = [];

    /// <summary>The rules <paramref name="text"/> gives: short forms apart by spaces, names by commas, as words told in capitals do not say which are names.</summary>
    private static Rules Of(GameText text) => Read.GetValue(text, static text => new Rules(
        [.. text.Get("menus_case_kept").Split(' ', StringSplitOptions.RemoveEmptyEntries)],
        [.. text.Get("menus_case_names").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)]));

    /// <summary>The game's capitalised words in sentence case, keeping the names and short forms of <paramref name="text"/>; words already cased as they are.</summary>
    internal static string Cased(GameText text, string words)
    {
        if (words.Any(char.IsLower) || !words.Any(char.IsLetter))
            return words;
        Rules rules = Of(text);
        string[] parts = words.Split(' ');
        bool first = true;
        for (int index = 0; index < parts.Length; index++)
        {
            string part = parts[index];
            if (part.Length == 0)
                continue;
            // A before another word is the article, not the button.
            if (!rules.Kept.Contains(part.TrimEnd(':', ',', '.', '>')) || (part == "A" && index < parts.Length - 1))
            {
                string lower = part.ToLowerInvariant();
                part = first && char.IsLetter(lower[0]) ? char.ToUpperInvariant(lower[0]) + lower[1..] : lower;
            }

            if (part.Any(letter => char.IsLetterOrDigit(letter) || letter >= '\uE000'))
                first = part.EndsWith('.') || part.EndsWith('?') || part.EndsWith('!');
            parts[index] = part;
        }

        return Named(rules, string.Join(' ', parts));
    }

    /// <summary>
    /// A mod's option as the game's own settings are written, in sentence case: its maker's "Heavy Physics" is "Heavy
    /// physics", a word with capitals past its first letter staying as it is.
    /// </summary>
    internal static string AsOption(GameText text, string name)
    {
        Rules rules = Of(text);
        string[] parts = name.Split(' ');
        return Named(rules, string.Join(' ', parts.Select((part, index) => index == 0 || part.Skip(1).Any(char.IsUpper) || rules.Kept.Contains(part) ? part : part.ToLowerInvariant())));
    }

    /// <summary><paramref name="words"/> with the names in them written as names.</summary>
    private static string Named(Rules rules, string words) => rules.Names.Aggregate(words, (said, name) => said.Replace(name, name, StringComparison.OrdinalIgnoreCase));
}
