using System.Globalization;

namespace Engine.Core;

/// <summary>
/// A game's own settings, read from a stack of layers, each a set of values by name as text: a name is read from the
/// topmost layer that holds it, and from the default its reader gives when none does. A game session stacks two: the
/// home layer, set before a game is begun, which every new game starts from (<see cref="Options.Settings"/>), and over
/// it the game's layer, set while a game is played, which overrides the home layer for that game alone and is kept
/// with its save (<see cref="SaveData.Settings"/>). A setting is written to one layer, chosen by whoever writes it.
/// </summary>
public sealed class LayeredSettings
{
    private readonly IReadOnlyList<Dictionary<string, string>> _layers;

    /// <summary>The settings of <paramref name="bottomToTop"/>, each over the one before.</summary>
    public LayeredSettings(params Dictionary<string, string>[] bottomToTop)
    {
        ArgumentNullException.ThrowIfNull(bottomToTop);
        if (bottomToTop.Length == 0)
            throw new ArgumentException("Settings are read from at least one layer.", nameof(bottomToTop));
        _layers = bottomToTop;
    }

    /// <summary>The value of <paramref name="name"/> in the topmost layer that holds it; null when none does.</summary>
    public string? Find(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        for (int layer = _layers.Count - 1; layer >= 0; layer--)
        {
            if (_layers[layer].TryGetValue(name, out string? value))
                return value;
        }

        return null;
    }

    /// <summary>A setting that is on or off, <paramref name="fallback"/> when no layer holds it.</summary>
    /// <exception cref="InvalidDataException">The value held is not "true" or "false".</exception>
    public bool Flag(string name, bool fallback) => Find(name) switch
    {
        null => fallback,
        "true" => true,
        "false" => false,
        { } other => throw new InvalidDataException($"The setting \"{name}\" is \"{other}\", which is neither \"true\" nor \"false\"."),
    };

    /// <summary>A setting that is a whole number, <paramref name="fallback"/> when no layer holds it.</summary>
    /// <exception cref="InvalidDataException">The value held is not a whole number.</exception>
    public int Number(string name, int fallback) => Find(name) switch
    {
        null => fallback,
        { } text when int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) => value,
        { } other => throw new InvalidDataException($"The setting \"{name}\" is \"{other}\", which is not a whole number."),
    };

    /// <summary>A flag as a layer holds it.</summary>
    public static string Written(bool value) => value ? "true" : "false";

    /// <summary>A whole number as a layer holds it.</summary>
    public static string Written(int value) => value.ToString(CultureInfo.InvariantCulture);
}
