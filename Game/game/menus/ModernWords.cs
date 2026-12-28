namespace Game.Menus;

/// <summary>How the modern menus write the game's words, which are told in capitals: in sentence case.</summary>
internal static class ModernWords
{
    /// <summary>The words that keep their capitals in sentence case: names and short forms.</summary>
    private static readonly HashSet<string> Kept = ["HUD", "SFX", "TAS", "SYNC", "3D", "CRT", "GBA", "SNES", "FPS", "UI", "MSU-1", "LCD", "VSYNC", "HDR", "MSAA", "FXAA", "SMAA", "TAA", "VARIA", "OK", "L", "R", "A", "B", "X", "Y"];

    /// <summary>Names of the game's world, and of what a mod's words speak of, as they are written: words told in capitals do not say which are names.</summary>
    private static readonly string[] Names =
    [
        "Super Metroid", "OpenGL", "Mother Brain", "Mini-Kraid", "Kraid", "Tourian", "Maridia", "Gravity Suit", "Phantoon", "Draygon", "Ridley", "Spore Spawn", "Crocomire", "Botwoon", "Golden Torizo",
        "Torizo", "Chozo", "Zebes", "Ceres", "Crateria", "Brinstar", "Norfair", "Wrecked Ship", "Metroid", "Plasma", "Metal Pirate", "Map Rando", "Samus",
    ];

    /// <summary>The game's capitalised words in sentence case, keeping names and short forms; words already cased as they are.</summary>
    internal static string Cased(string words)
    {
        if (words.Any(char.IsLower) || !words.Any(char.IsLetter))
            return words;
        string[] parts = words.Split(' ');
        bool first = true;
        for (int index = 0; index < parts.Length; index++)
        {
            string part = parts[index];
            if (part.Length == 0)
                continue;
            // A before another word is the article, not the button.
            if (!Kept.Contains(part.TrimEnd(':', ',', '.', '>')) || (part == "A" && index < parts.Length - 1))
            {
                string lower = part.ToLowerInvariant();
                part = first && char.IsLetter(lower[0]) ? char.ToUpperInvariant(lower[0]) + lower[1..] : lower;
            }

            if (part.Any(letter => char.IsLetterOrDigit(letter) || letter >= '\uE000'))
                first = part.EndsWith('.') || part.EndsWith('?') || part.EndsWith('!');
            parts[index] = part;
        }

        return Named(string.Join(' ', parts));
    }

    /// <summary>
    /// A mod's option as the game's own settings are written, in sentence case: its maker's "Heavy Physics" is "Heavy
    /// physics", a word with capitals past its first letter staying as it is.
    /// </summary>
    internal static string AsOption(string name)
    {
        string[] parts = name.Split(' ');
        return Named(string.Join(' ', parts.Select((part, index) => index == 0 || part.Skip(1).Any(char.IsUpper) || Kept.Contains(part) ? part : part.ToLowerInvariant())));
    }

    /// <summary><paramref name="words"/> with the names in them written as names.</summary>
    private static string Named(string words) => Names.Aggregate(words, (said, name) => said.Replace(name, name, StringComparison.OrdinalIgnoreCase));
}
