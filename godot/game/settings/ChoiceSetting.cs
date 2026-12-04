using Engine.Core;

namespace Game.Settings;

/// <summary>A setting that is one of a few named choices, the first of them its default.</summary>
public sealed class ChoiceSetting : Setting
{
    /// <summary>A setting named <paramref name="name"/> that is one of <paramref name="choices"/>, the first its default.</summary>
    public ChoiceSetting(string name, IReadOnlyList<string> choices) : base(name)
    {
        ArgumentNullException.ThrowIfNull(choices);
        if (choices.Count == 0)
            throw new ArgumentException($"The setting \"{name}\" has no choices.", nameof(choices));
        Choices = choices;
    }

    /// <summary>Its choices, in the order they are stepped through; the first is its default.</summary>
    public IReadOnlyList<string> Choices { get; }

    /// <summary>Its choice, as the layers have it.</summary>
    /// <exception cref="InvalidDataException">A layer holds a choice it does not have.</exception>
    public string In(LayeredSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.Find(Name) is not { } written)
            return Choices[0];
        return Choices.Contains(written)
            ? written
            : throw new InvalidDataException($"The setting \"{Name}\" is set to \"{written}\", which is none of its choices.");
    }

    /// <summary>Sets it in <paramref name="layer"/> to <paramref name="choice"/>.</summary>
    public void Set(Dictionary<string, string> layer, string choice)
    {
        ArgumentNullException.ThrowIfNull(layer);
        if (!Choices.Contains(choice))
            throw new ArgumentException($"The setting \"{Name}\" has no choice \"{choice}\".", nameof(choice));
        layer[Name] = choice;
    }

    /// <summary>Sets it in <paramref name="layer"/> to the choice <paramref name="by"/> steps on from what the layers have, round again past either end.</summary>
    public void Step(LayeredSettings settings, Dictionary<string, string> layer, int by)
    {
        int at = Choices.ToList().IndexOf(In(settings));
        Set(layer, Choices[(((at + by) % Choices.Count) + Choices.Count) % Choices.Count]);
    }
}
