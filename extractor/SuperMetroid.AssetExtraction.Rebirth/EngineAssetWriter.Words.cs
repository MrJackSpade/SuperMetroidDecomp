
namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's words. Whatever writes something that shows words gives them here under the name the Godot game asks
/// for them by, and they are written together as the text file of each language.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The languages the Godot game's options offer.</summary>
    private static readonly string[] Languages = ["english", "japanese"];

    /// <summary>The words given so far, by name: in English, and in Japanese where no other Japanese is given.</summary>
    private readonly SortedDictionary<string, string> _words = new(StringComparer.Ordinal);

    /// <summary>
    /// The words given in Japanese where the cartridge's Japanese differs from its English, by name (#4829): the options
    /// pages the cartridge spells in each language. The cartridge's other words are English in both.
    /// </summary>
    private readonly SortedDictionary<string, string> _japaneseWords = new(StringComparer.Ordinal);

    /// <summary>Taken around each change of <see cref="_words"/>, which parts written at once give.</summary>
    private readonly Lock _wordsGate = new();

    /// <summary>Gives the words the Godot game asks for by <paramref name="name"/>, and gives the name back.</summary>
    /// <exception cref="InvalidOperationException">Other words were already given under the name.</exception>
    private string Words(string name, string words)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(words);
        lock (_wordsGate)
        {
            if (_words.TryGetValue(name, out string? given) && given != words)
                throw new InvalidOperationException($"The words named {name} are given twice, as \"{given}\" and as \"{words}\".");
            _words[name] = words;
        }

        return name;
    }

    /// <summary>Gives the Japanese words the Godot game asks for by <paramref name="name"/> in Japanese, and gives the name back.</summary>
    /// <exception cref="InvalidOperationException">Other Japanese words were already given under the name.</exception>
    private string JapaneseWords(string name, string words)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(words);
        lock (_wordsGate)
        {
            if (_japaneseWords.TryGetValue(name, out string? given) && given != words)
                throw new InvalidOperationException($"The Japanese words named {name} are given twice, as \"{given}\" and as \"{words}\".");
            _japaneseWords[name] = words;
        }

        return name;
    }

    /// <summary>Writes the words given, once for each language.</summary>
    private void WriteWords()
    {
        foreach (string language in Languages)
        {
            // A file of words is one object of text by name, which the game reads as it is.
            var data = new Rebirth.Json.JsonWriter();
            data.BeginObject();
            var inLanguage = new SortedDictionary<string, string>(_words, StringComparer.Ordinal);
            if (language == "japanese")
            {
                foreach ((string name, string words) in _japaneseWords)
                    inLanguage[name] = words;
            }

            foreach ((string name, string words) in inLanguage)
            {
                data.Name(name);
                data.String(words);
            }

            data.EndObject();
            _tree.WriteData($"text/{language}.json", data.ToString());
        }
    }
}
