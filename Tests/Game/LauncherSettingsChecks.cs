using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Engine.Configuration;
using Engine.Core;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests;

/// <summary>
/// Checks of the settings RecompLauncher shows on the game's page (#4672), as <c>recomplauncher.json</c> names them:
/// each writes one of the game's own settings into the options file, by its path in the configuration (#5253), as text
/// the game reads, with a value the game keeps as it is, and the launcher's default is the game's.
/// </summary>
public sealed class LauncherSettingsChecks
{
    /// <summary>The options file's layer the launcher writes into.</summary>
    private const string Layer = "Settings/";

    /// <summary>Each setting the launcher lists has the default the game has, and each of its choices sets that same setting to a value the game reads back unchanged.</summary>
    [Check]
    public void EverySettingTheLauncherShowsIsOneOfTheGamesWithItsChoicesAndDefault()
    {
        JsonElement settings = Manifest().GetProperty("settings");
        Expect.True(settings.GetArrayLength() > 0);
        foreach (JsonElement row in settings.EnumerateArray())
        {
            string id = row.GetProperty("id").GetString() ?? "";
            (string path, string fallback) = Default(row.GetProperty("defaults"));
            Expect.Equal(KeptSetting.Read(new ConfigurationRoot(new Dictionary<string, string>(), SettingNames.Now), path), fallback);
            foreach (JsonElement choice in row.GetProperty("choices").EnumerateArray())
            {
                (string chosenPath, string value) = Default(choice.GetProperty("set"));
                Expect.Equal(path, chosenPath);
                Expect.Equal(value, KeptSetting.Read(new ConfigurationRoot(new Dictionary<string, string> { [path] = value }, SettingNames.Now), path), $"{id}: \"{value}\" is not a value the game keeps as {path}.");
            }
        }
    }

    /// <summary>An options file with nothing but a resolution, full screen and a darkness, all written as text as the launcher does, gives the game those settings.</summary>
    [Check]
    public void AnOptionsFileWrittenAsTheLauncherWritesItIsReadByTheGame()
    {
        string folder = Path.Combine(Path.GetTempPath(), "game-checks", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string file = Path.Combine(folder, "options.json");
            File.WriteAllText(file, """{ "Settings": { "DisplaySettings:Resolution": "1080", "DisplaySettings:FullScreen": "true", "DisplaySettings:Darkness": "35" } }""");
            Options options = Options.Load(file, new Dictionary<string, List<string>>());
            var display = new PlayerChoices(options.ConfigurationOf(SettingNames.Now));
            Expect.Equal(1080, display.Resolution);
            Expect.True(display.FullScreen);
            Expect.Equal(35, display.Darkness);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>The game's <c>recomplauncher.json</c>.</summary>
    private static JsonElement Manifest()
    {
        string path = Engine.Tests.RepositoryFolder.Of("Game", "recomplauncher.json");
        return JsonDocument.Parse(File.ReadAllText(path)).RootElement.Clone();
    }

    /// <summary>
    /// The one key a setting's values name and the value given it, which is text in the options file: the launcher reads
    /// the value as JSON, so it is written quoted.
    /// </summary>
    /// <param name="values">The object of the launcher's file, of one key; more, or a key outside the settings, fails the check.</param>
    /// <returns>The setting's path within the options file's settings, its group and its name with a colon between, and the value's text.</returns>
    private static (string Path, string Value) Default(JsonElement values)
    {
        JsonProperty only = values.EnumerateObject().Single();
        Expect.True(only.Name.StartsWith(Layer, StringComparison.Ordinal), $"{only.Name} is not in the options file's settings.");
        JsonElement written = JsonDocument.Parse(only.Value.GetString() ?? "").RootElement;
        Expect.Equal(JsonValueKind.String, written.ValueKind);
        return (only.Name[Layer.Length..], written.GetString() ?? "");
    }
}
