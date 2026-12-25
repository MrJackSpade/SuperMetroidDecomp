using Engine.Configuration;
using Engine.Tests;

namespace Game.Tests;

/// <summary>A setting by the key players' files keep it by, for the checks of those files; anything else has it by where it is shown (<see cref="PlayerChoices"/>).</summary>
public static class KeptSetting
{
    /// <summary>The setting kept by <paramref name="key"/> as the game reads it, as text: "true" or "false" for a switch, and nothing for one that is none. A key the game has no setting for fails the check.</summary>
    public static string Read(IConfiguration configuration, string key)
    {
        string[] names = key.Split(':');
        Type section = typeof(PlayerChoices).Assembly.GetType($"Engine.Configuration.Generated.{names[0]}") ?? throw new CheckFailedException($"No setting is kept in {names[0]}.");
        System.Reflection.PropertyInfo setting = section.GetProperty(names[1]) ?? throw new CheckFailedException($"No setting is kept by {key}.");
        object group = typeof(ConfigurationBinder).GetMethod(nameof(ConfigurationBinder.Get))!.MakeGenericMethod(section).Invoke(null, [configuration])!;
        return setting.GetValue(group) is var value && value is bool on ? (on ? "true" : "false") : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "";
    }
}
