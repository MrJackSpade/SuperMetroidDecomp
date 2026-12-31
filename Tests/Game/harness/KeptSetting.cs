using Engine.Configuration;
using Engine.Tests;

namespace Game.Tests;

/// <summary>A setting by the key players' files keep it by, for the checks of those files; anything else has it by where it is shown (<see cref="PlayerChoices"/>).</summary>
public static class KeptSetting
{
    /// <summary>The setting kept by <paramref name="key"/> as the game reads it, as text: "true" or "false" for a switch, and nothing for one that is none. A key the game has no setting for fails the check.</summary>
    public static string Read(IConfiguration configuration, string key)
    {
        try
        {
            return ConfiguredSettings.ValueKeptAt(configuration, key);
        }
        catch (KeyNotFoundException none)
        {
            throw new CheckFailedException(none.Message);
        }
    }
}
