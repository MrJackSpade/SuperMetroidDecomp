using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Mods.Redux;

/// <summary>The options of the Super Metroid Redux mod shown among the settings, each the same switch as on the mod's page.</summary>
public sealed class ReduxSettingsChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    private const string Redux = "redux", Coloured = "coloured_samus", Shown = "Coloured Samus";

    /// <summary>
    /// With Redux on, GRAPHICS ends with its Coloured Samus under the mod's name, over a paused game too: switched there, it
    /// is switched on the mod's page, and its files are laid or taken away at once.
    /// </summary>
    [Check]
    public void AModsOptionIsSwitchedInTheSettingsAsOnItsPage()
    {
        using GlitchPlay play = Settings([new ProjectMod(Redux, Coloured)]);
        Expect.Equal((Shown, "Super Metroid Redux"), (Page(play).Rows[^1].Name, Page(play).Rows[^1].Group));
        bool IsOn() => play.Session.Mods.Find(Redux).Options.First(option => option.Id == Coloured).On;
        bool IsLaid() => play.Session.Content.WhereOf("samus/colours.json").Contains(Coloured, StringComparison.Ordinal);
        Expect.True(IsOn() && IsLaid(), "it is on and laid as the settings open");

        // From the row of tabs, down to the page's last row, the mod's.
        for (int row = 0; row < Page(play).Rows.Count; row++)
            Press(play, GameAction.MenuDown);
        Press(play, GameAction.MenuRight);
        play.Step();
        Expect.False(IsOn() || IsLaid(), "switched off, it is off on the mod's page and its files are not laid");
        Press(play, GameAction.MenuRight);
        play.Step();
        Expect.True(IsOn() && IsLaid(), "switched on again, its files are laid");
    }

    /// <summary>With no mod on, or the mod switched off, the settings are the game's own.</summary>
    [Check]
    public void WithNoSuchModOnTheSettingsAreTheGamesOwn()
    {
        string[] none;
        using (GlitchPlay play = Settings([]))
            none = Labels(play);
        using GlitchPlay off = Settings([new ProjectMod(Redux, Coloured)], static mods => mods.Switch(Redux, on: false));
        Expect.True(none.Length > 0, "GRAPHICS shows its settings");
        Expect.Equal(string.Join("|", none), string.Join("|", Labels(off)));
    }

    /// <summary>An option that changes play stays on its mod's page, whatever tab the mod asks for, and so does one that asks for a tab there is none of.</summary>
    [Check]
    public void OnlyAnOptionOfLookOrSoundIsShownAndOnlyOnATabThereIs()
    {
        using GlitchPlay play = Settings([new ProjectMod(Redux)], static mods => mods.Install(static folder =>
        {
            foreach ((string option, string file) in new[] { ("looks", "samus/colours.json"), ("plays", "decisions.json"), ("lost", "samus/colours.json") })
                File.WriteAllText(InstalledMods.PlaceIn(folder, $"options/{option}/{file}"), "{}");
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), """
                { "id": "mine", "name": "Mine",
                  "options": [ { "id": "looks", "name": "Looks", "on": false }, { "id": "plays", "name": "Plays", "on": false }, { "id": "lost", "name": "Lost", "on": false } ],
                  "settings": { "looks": "graphics", "plays": "graphics", "lost": "nowhere" } }
                """);
        }));
        string[] labels = Labels(play);
        Expect.True(labels.Contains("Looks"), "an option of look is shown");
        Expect.False(labels.Contains("Plays"), "an option that changes play is not");
        Expect.False(labels.Contains("Lost"), "nor is one asking for a tab there is none of");
    }

    /// <summary>Every option the project's own mods ask to be shown among the settings is shown there: on a tab there is, and of look or sound alone.</summary>
    [Check]
    public void EveryOptionTheProjectsModsAskForIsShown()
    {
        string folder = Path.Combine(Path.GetTempPath(), "mod-settings-" + Guid.NewGuid().ToString("N"));
        try
        {
            InstalledMod redux = ProjectMods.InstallInto(folder, [new ProjectMod(Redux)]).Find(Redux);
            foreach ((string id, string tab) in redux.Manifest.Settings ?? throw new CheckFailedException("Redux asks for no setting."))
            {
                Expect.True(Engine.Configuration.ConfiguredSettings.Categories.Any(category => category.ModTab == tab), $"{id} asks for the tab {tab}");
                Expect.False(redux.Options.First(option => option.Id == id).ChangesPlay, $"{id} changes play");
            }
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>A paused game's settings on GRAPHICS, the modern look's, with <paramref name="mods"/>, set up further by <paramref name="set"/>.</summary>
    private static GlitchPlay Settings(ProjectMod[] mods, Action<InstalledMods>? set = null)
    {
        GlitchRoom room = GlitchRoom.Open("mod_settings", 16, 16, (_, row) => row == 12);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: mods, tasSync: false);
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        set?.Invoke(play.Session.Mods);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, "the pause screen comes into use");
        play.Step(Actions.MenuPageLeft);
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, "L drops the settings");
        play.Steps(60);
        return play;
    }

    /// <summary>The page of settings shown.</summary>
    private static ModernSheet Page(GlitchPlay play) => play.Session.Mode!.FindChildren("*", "Control", true, false).OfType<ModernPage>().Single().Shown
        ?? throw new CheckFailedException("The settings show no page.");

    /// <summary>The names of the settings shown.</summary>
    private static string[] Labels(GlitchPlay play) => [.. Page(play).Rows.Select(row => row.Name)];

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    private static void Press(GlitchPlay play, GameAction action)
    {
        play.Step();
        play.Step(action);
    }

    private static void StepUntil(GlitchPlay play, Func<bool> done, string what)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step();
            if (done())
                return;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
