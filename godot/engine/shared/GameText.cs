using Engine.Content;

namespace Engine.Shared;

/// <summary>
/// The game's words: every message, menu label, narration line and credit, each under a name, in one language.
/// Nothing in the game writes its own words; it asks for them by name.
/// </summary>
/// <remarks><code>{ "missile_tank": "MISSILE TANK", "save_prompt": "Would you like to save?" }</code></remarks>
public sealed class GameText
{
    private readonly string _file;
    private readonly Dictionary<string, string> _texts;

    private GameText(string file, Dictionary<string, string> texts)
    {
        _file = file;
        _texts = texts;
    }

    /// <summary>Reads the words in a language's data file.</summary>
    public static GameText Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        content.ReadData(path, json =>
        {
            var reader = new Rebirth.Json.JsonReader(json);
            reader.BeginObject();
            while (reader.NextProperty(out string name))
            {
                if (!texts.TryAdd(name, reader.ReadString()))
                    throw reader.Twice();
            }

            reader.End();
        });
        return new(path, texts);
    }

    /// <summary>Whether there are words under <paramref name="name"/>.</summary>
    public bool Has(string name) => _texts.ContainsKey(name);

    /// <summary>The words under <paramref name="name"/>.</summary>
    /// <exception cref="ContentException">The file has no words under that name.</exception>
    public string Get(string name) =>
        _texts.TryGetValue(name, out string? text) ? text : throw new ContentException(_file, $"has no words named \"{name}\".");

    /// <summary>
    /// The words under <paramref name="name"/> with each of <paramref name="fills"/> written in place of its placeholder, the
    /// placeholder's name in braces (<c>"PRESS L1 {seconds}"</c>): a language puts each where its words have it.
    /// </summary>
    /// <exception cref="ContentException">The file has no words under that name, or they have no place for one of the fills.</exception>
    public string Get(string name, params ReadOnlySpan<(string Placeholder, string Words)> fills)
    {
        string text = Get(name);
        foreach ((string placeholder, string words) in fills)
        {
            string mark = "{" + placeholder + "}";
            if (!text.Contains(mark, StringComparison.Ordinal))
                throw new ContentException(_file, $"has no {mark} in the words named \"{name}\".");
            text = text.Replace(mark, words, StringComparison.Ordinal);
        }

        return text;
    }
}
