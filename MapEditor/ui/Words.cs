using Engine.Json;

namespace MapEditor;

/// <summary>
/// Every word the editor shows, by its name, from its one file of them (<c>words.json</c>). What the game's files name in words of
/// their own, a room or an enemy, is shown by that name (<see cref="Named"/>), but for one the file gives better words.
/// </summary>
internal static partial class Words
{
    /// <summary>The file, which the program carries within it.</summary>
    private const string File = "MapEditor.words.json";

    /// <summary>The words, by their names.</summary>
    private static readonly Lazy<Dictionary<string, string>> All = new(() =>
        ((JsonObject)JsonValue.Parse(Read())).Members.ToDictionary(each => each.Key, each => ((JsonText)each.Value).Value, StringComparer.Ordinal));

    /// <summary>The file's text.</summary>
    private static string Read()
    {
        using var reader = new StreamReader(typeof(Words).Assembly.GetManifestResourceStream(File) ?? throw new FileNotFoundException($"The program carries no {File}."));
        return reader.ReadToEnd();
    }

    /// <summary>The words named <paramref name="name"/>, with each of <paramref name="given"/> written in place of <c>{0}</c>, <c>{1}</c> and on.</summary>
    public static string Of(string name, params object[] given)
    {
        string words = All.Value.TryGetValue(name, out string? found) ? found : throw new KeyNotFoundException($"{File} has no words named \"{name}\".");
        return given.Length == 0 ? words : string.Format(System.Globalization.CultureInfo.InvariantCulture, words, given);
    }

    /// <summary>What to call something a file names: <c>enemies/armored_zoomer.json</c> or <c>starts_facing</c>.</summary>
    /// <param name="name">A file's path, or a name in lower-case words joined by underscores.</param>
    public static string Named(string name)
    {
        string own = name[(name.LastIndexOf('/') + 1)..];
        own = own.Contains('.', StringComparison.Ordinal) ? own[..own.IndexOf('.', StringComparison.Ordinal)] : own;
        if (All.Value.TryGetValue("name:" + own, out string? given))
            return given;
        // A number at the end of a name is a word of its own, as in the second of three rooms.
        string[] words = [.. NumberAtEnd().Replace(own, " $1").Split(['_', '-', ' '], StringSplitOptions.RemoveEmptyEntries)];
        return string.Join(' ', words.Select((word, at) => at > 0 && word is "of" or "to" or "in" or "on" or "the" or "and" ? word : char.ToUpperInvariant(word[0]) + word[1..]));
    }

    /// <summary>What to call a setting, or a word it takes: as <see cref="Named"/>, with no capital but its first.</summary>
    /// <param name="name">The name in lower-case words joined by underscores.</param>
    public static string Setting(string name) =>
        All.Value.TryGetValue("name:" + name, out string? given) ? given : name.Length == 0 ? "" : char.ToUpperInvariant(name[0]) + name[1..].Replace('_', ' ');

    /// <summary>The figures a name ends in, straight after a letter.</summary>
    [System.Text.RegularExpressions.GeneratedRegex(@"(?<=[a-z])(\d+)$")]
    private static partial System.Text.RegularExpressions.Regex NumberAtEnd();

    /// <summary>The name a file is given for something a person called <paramref name="called"/>: lower-case letters, figures and underscores; empty where it has none of them.</summary>
    public static string FileNameOf(string called)
    {
        string kept = new([.. called.ToLowerInvariant().Select(letter => char.IsAsciiLetterOrDigit(letter) ? letter : '_')]);
        return string.Join('_', kept.Split('_', StringSplitOptions.RemoveEmptyEntries));
    }
}
