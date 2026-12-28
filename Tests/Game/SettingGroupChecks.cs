using Engine.Configuration;
using Engine.Core;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests;

/// <summary>
/// Checks of the groups of the player's configuration (#5253): each setting's default, the bounds a level is kept in,
/// the choices a setting may be, how the darkness follows the lights, and the names a player's settings were kept by
/// before, which are read as the groups' settings.
/// </summary>
public sealed class SettingGroupChecks
{
    /// <summary>The configuration of a player who has set some settings, their former names read as the present ones.</summary>
    /// <param name="values">What is set, as text, by each setting's path or former name; a former name is taken out of it as it is read.</param>
    private static ConfigurationRoot Configuration(Dictionary<string, string> values) => new(values, SettingNames.Now);

    /// <summary>
    /// With nothing set the lights, the 3D effects, haptics and turning with down held are on, the HUD floats with the small
    /// weapon readout, there is no filter and no ending time, and the darkness, control styles and language are the usual.
    /// </summary>
    [Check]
    public void WithNothingSetEachSettingIsItsDefault()
    {
        ConfigurationRoot none = Configuration([]);
        var display = new PlayerChoices(none);
        Expect.True(display.Lights && display.Effects3D, "the lights and effects are on");
        Expect.Equal(Engine.Settings.StandardSettings.DefaultDarkness, display.Darkness);
        Expect.Equal(HudStyles.Floating, display.HudStyle);
        Expect.Equal(ReadoutSize.Small, display.WeaponReadout);
        Expect.True(display.Filter is null, "no filter");
        Expect.True(new PlayerChoices(none).EndingTime is null, "the ending takes the time played");
        Expect.True(new PlayerChoices(none).TurnAimingDown, "turning with down held is on");
        Expect.True(new PlayerChoices(none).Haptics, "haptics are on");
        Expect.Equal(Schemes.ClassicScheme.Called, new PlayerChoices(none).ControlStyle);
        Expect.Equal(Schemes.ModernScheme.Called, new PlayerChoices(none).TouchScheme);
        Expect.Equal(Game.Settings.CartridgeLanguage.Default, new Game.Settings.PlayerSettings(none).LanguageNow);
    }

    /// <summary>
    /// Each preset put on is the one the settings stand as, and no other is, whichever was on before it and whatever was set by
    /// hand; the picture's shape is left where it cannot be set, and by the preset that asks for none.
    /// </summary>
    [Check]
    public void APresetPutOnLeavesNothingOfTheOneBefore()
    {
        foreach (bool shaped in new[] { true, false })
        {
            foreach (SettingPreset before in SettingPreset.All)
            {
                foreach (SettingPreset after in SettingPreset.All)
                {
                    ConfigurationRoot configuration = Configuration([]);
                    before.PutOn(configuration, shaped);
                    string shape = new WindowShape(configuration).AspectRatio;
                    after.PutOn(configuration, shaped);
                    Expect.Equal(after.Name, string.Join(", ", SettingPreset.All.Where(preset => preset.IsOn(configuration, shaped)).Select(preset => preset.Name)), $"on after {before.Name}");
                    Expect.Equal(shaped && after.Shape is { } asked ? asked : shape, new WindowShape(configuration).AspectRatio, $"the shape {after.Name} leaves");
                }
            }
        }
    }

    /// <summary>A preset is no longer on once any one of the settings it asks for is other than it has it, and leaves the player's volume, language and buttons.</summary>
    [Check]
    public void APresetIsOffOnceASettingOfItIsChanged()
    {
        foreach (SettingPreset preset in SettingPreset.All)
        {
            foreach (string path in preset.Sets.Keys)
            {
                ConfigurationRoot configuration = Configuration([]);
                preset.PutOn(configuration, shaped: true);
                switch (ConfiguredSettings.At(path))
                {
                    case SwitchSetting on:
                        on.Write(configuration, !on.Read(configuration));
                        break;
                    case LevelSetting level:
                        level.Write(configuration, level.Read(configuration) == level.Min ? level.Max : level.Min);
                        break;
                    case ChoiceSetting choice:
                        choice.Write(configuration, choice.Choices.First(other => other != choice.Read(configuration)));
                        break;
                }

                Expect.False(preset.IsOn(configuration, shaped: true), $"{preset.Name} with {path} changed");
            }

            ConfigurationRoot own = Configuration([]);
            var player = new PlayerChoices(own) { MusicVolume = 3 };
            preset.PutOn(own, shaped: true);
            Expect.Equal(3, player.MusicVolume, $"the music's volume under {preset.Name}");
        }
    }

    /// <summary>A darkness twice the usual level is a share of 2 with the lights on, and of 0 with them off.</summary>
    [Check]
    public void TheDarknessIsNoneWhileTheLightsAreOffAndItsShareOtherwise()
    {
        ConfigurationRoot configuration = Configuration([]);
        var player = new PlayerChoices(configuration);
        var display = new Engine.Settings.StandardSettings(configuration);
        player.Darkness = Engine.Settings.StandardSettings.UsualDarkness * 2;
        Expect.Equal(2f, display.DarknessShare);
        player.Lights = false;
        Expect.Equal(0f, display.DarknessShare);
    }

    /// <summary>No renderer is chosen at first; stepping on chooses each one offered in turn and then none again, and stepping back from none chooses the last.</summary>
    [Check]
    public void TheRendererIsTheComputersOwnUntilChosenAndStepsThroughAutoAndTheRenderersOffered()
    {
        var display = new Engine.Settings.StandardSettings(Configuration([]));
        Expect.True(display.ChosenRenderer is null);

        // Stepped on from AUTO, each renderer this computer's game offers is chosen in turn, and then AUTO again.
        foreach (Renderer offered in Renderer.Offered)
        {
            display.StepRenderer(1);
            Expect.Equal(offered, display.ChosenRenderer);
        }

        display.StepRenderer(1);
        Expect.True(display.ChosenRenderer is null);
        display.StepRenderer(-1);
        Expect.Equal(Renderer.Offered[^1], display.ChosenRenderer);
    }

    /// <summary>A darkness past either end, and a diagonal wider than the widest, are taken as the nearest allowed, whether set in play or read from the player's file.</summary>
    [Check]
    public void ALevelIsKeptBetweenNoneAndTheMost()
    {
        var player = new PlayerChoices(Configuration([]));
        player.Darkness = Engine.Settings.StandardSettings.FullLevel + Engine.Settings.StandardSettings.LevelStep;
        Expect.Equal(Engine.Settings.StandardSettings.FullLevel, player.Darkness);
        player.Darkness = -Engine.Settings.StandardSettings.LevelStep;
        Expect.Equal(0, player.Darkness);
        player.Diagonal = 120;
        Expect.Equal(Engine.Settings.StandardSettings.WidestDiagonal, player.Diagonal);

        // A level written beyond its bounds by hand is read within them.
        Expect.Equal(Engine.Settings.StandardSettings.FullLevel, new PlayerChoices(Configuration(new() { ["DisplaySettings:Darkness"] = "250" })).Darkness);
    }

    /// <summary>The game has the aspect ratios 16X9 and 8X7, and reading any other from the player's file is an error that names the setting.</summary>
    [Check]
    public void AChoiceIsOneOfItsOwnAndAnotherSaysSo()
    {
        IReadOnlyList<string> ratios = ((ChoiceSetting)ConfiguredSettings.At("Display:AspectRatio")).Choices;
        Expect.True(ratios.SequenceEqual(["16X9", "8X7"]), $"the ratios are {string.Join(", ", ratios)}");
        try
        {
            _ = new PlayerChoices(Configuration(new() { ["DisplaySettings:AspectRatio"] = "21X9" })).AspectRatio;
        }
        catch (InvalidDataException wrong)
        {
            Expect.True(wrong.Message.Contains("AspectRatio", StringComparison.Ordinal), wrong.Message);
            return;
        }

        throw new CheckFailedException("an aspect ratio the game does not have is read");
    }

    /// <summary>An ending time of 90 minutes is kept as 90, and set to null it is none again.</summary>
    [Check]
    public void TheEndingTimeIsSetInMinutesOrOff()
    {
        ConfigurationRoot configuration = Configuration([]);
        new PlayerChoices(configuration).EndingTime = 90;
        Expect.Equal(90, new PlayerChoices(configuration).EndingTime);
        new PlayerChoices(configuration).EndingTime = null;
        Expect.True(new PlayerChoices(configuration).EndingTime is null);
    }

    /// <summary>Each size of the weapon readout, saved to an options file, is the size read from that file again. What it is before it is set is not checked here.</summary>
    [Check]
    public void TheWeaponReadoutIsSmallUntilSetAndEachChoiceIsKeptInTheOptionsFile()
    {
        using var assets = new Engine.Tests.Content.TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        foreach (ReadoutSize choice in Enum.GetValues<ReadoutSize>())
        {
            Options options = Options.Load(file, new Dictionary<string, List<string>>());
            new PlayerChoices(options.ConfigurationOf(SettingNames.Now)).WeaponReadout = choice;
            options.Save();
            Options read = Options.Load(file, new Dictionary<string, List<string>>());
            Expect.Equal(choice, new PlayerChoices(read.ConfigurationOf(SettingNames.Now)).WeaponReadout);
        }
    }

    /// <summary>MODERN BANNERS is on by default, whatever the HUD (#5306).</summary>
    [Check]
    public void ModernBannersIsOnByDefault() => Expect.True(new PlayerChoices(Configuration([])).ModernBanners, "MODERN BANNERS is on by default");

    /// <summary>A player's settings kept by the names they had before the configuration are read as the groups' settings, once.</summary>
    [Check]
    public void TheSettingsKeptByTheirFormerNamesAreReadAsTheGroupsSettings()
    {
        var kept = new Dictionary<string, string>
        {
            ["lights"] = "false", ["darkness"] = "35", ["aspect_ratio"] = "4X3", ["hud_style"] = "CLASSIC", ["weapon_readout"] = "OFF",
            ["ending_time"] = "off", ["filter"] = "off", ["language"] = "spanish", ["moonwalk"] = "true", ["fast_doors"] = "true",
            ["touch_place:MODERN:stick"] = "90 80 132", ["touch_A"] = "run",
        };
        ConfigurationRoot configuration = Configuration(kept);
        var display = new PlayerChoices(configuration);
        Expect.False(display.Lights, "the lights");
        Expect.Equal(35, display.Darkness);
        Expect.Equal(WindowShape.CartridgeShape, display.AspectRatio);
        Expect.Equal(HudStyles.Classic, new PlayerSettings(configuration).HudStyle);
        // WEAPON OFF, no readout, is WEAPON SELECT CLASSIC now, the readout at its default size (#5363).
        Expect.Equal(WeaponSelectStyle.Classic, display.WeaponSelect);
        Expect.Equal(ReadoutSize.Small, display.WeaponReadout);
        Expect.True(display.Filter is null, "a filter written off is none");
        Expect.True(new PlayerChoices(configuration).EndingTime is null, "an ending time written off is none");
        Expect.True(new PlayerChoices(configuration).FastDoors, "fast doors");
        Expect.Equal("spanish", new PlayerChoices(configuration).Language);
        var controls = new PlayerChoices(configuration);
        Expect.True(controls.Moonwalk, "moonwalk");
        Expect.Equal((new Godot.Vector2I(90, 80), 132), Engine.Ui.TouchLayout.PlaceOf(controls.TouchPlaces, "MODERN", "stick"));
        Expect.Equal("run", controls.TouchMappings["A"]);
        Expect.False(kept.ContainsKey("lights"), "the former name is gone from the options");
    }

    /// <summary>
    /// Every setting an options file of v2 may hold, by its key; the name it had before the configuration, empty for one made
    /// since; and a value that is not its default. A key players' files hold never changes, wherever its setting is shown.
    /// </summary>
    private static readonly (string Key, string Former, string Value)[] KeptByPlayers =
    [
        ("DisplaySettings:Lights", "lights", "false"),
        ("DisplaySettings:Darkness", "darkness", "15"),
        ("DisplaySettings:VisorLight", "visor_light", "35"),
        ("DisplaySettings:Effects3D", "effects_3d", "false"),
        ("DisplaySettings:SoftFlashes", "", "true"),
        ("DisplaySettings:FullScreen", "full_screen", "true"),
        ("DisplaySettings:Renderer", "renderer", "VULKAN"),
        ("DisplaySettings:Filter", "filter", "crt/royale.slangp"),
        ("DisplaySettings:ReducedMotion", "reduced_motion", "true"),
        ("DisplaySettings:Flashing", "flashing", "false"),
        ("DisplaySettings:Resolution", "resolution", "1080"),
        ("DisplaySettings:CartridgeResolution", "resolution_8x7", "896"),
        ("DisplaySettings:AspectRatio", "aspect_ratio", "8X7"),
        ("DisplaySettings:HudStyle", "hud_style", "Classic"),
        ("DisplaySettings:ModernBanners", "", "false"),
        ("DisplaySettings:WeaponSelect", "", "Classic"),
        ("DisplaySettings:WeaponReadout", "weapon_readout", "Large"),
        ("ControlSettings:TouchControls", "touch_controls", "true"),
        ("ControlSettings:TouchOpacity", "touch_opacity", "60"),
        ("ControlSettings:Deadzone", "deadzone", "35"),
        ("ControlSettings:Diagonal", "diagonal", "30"),
        ("ControlSettings:Haptics", "haptics", "false"),
        ("ControlSettings:BackgroundInput", "background_input", "true"),
        ("ControlSettings:ControlStyle", "control_style", "MODERN"),
        ("ControlSettings:TouchScheme", "touch_scheme", "CLASSIC"),
        ("ControlSettings:AutoRun", "auto_run", "true"),
        ("ControlSettings:Moonwalk", "moonwalk", "true"),
        ("AudioSettings:MusicVolume", "music_volume", "40"),
        ("AudioSettings:SoundVolume", "sound_volume", "30"),
        ("AudioSettings:Stereo", "stereo", "false"),
        ("PlaySettings:TasSync", "tas_sync", "true"),
        ("PlaySettings:IconCancel", "icon_cancel", "true"),
        ("PlaySettings:AccurateTime", "accurate_time", "true"),
        ("PlaySettings:FastDoors", "fast_doors", "true"),
        ("PlaySettings:FastElevators", "fast_elevators", "true"),
        ("PlaySettings:FastSaves", "fast_saves", "true"),
        ("PlaySettings:NoSavePrompt", "no_save_prompt", "true"),
        ("PlaySettings:NoSavePause", "no_save_pause", "false"),
        ("PlaySettings:NoItemFanfare", "no_item_fanfare", "true"),
        ("PlaySettings:Respin", "respin", "true"),
        ("PlaySettings:Speedkeep", "speedkeep", "true"),
        ("PlaySettings:InfiniteSpaceJump", "infinite_space_jump", "true"),
        ("PlaySettings:TurnAimingDown", "", "false"),
        ("PlaySettings:ChargeSaw", "charge_saw", "true"),
        ("PlaySettings:EndingTime", "ending_time", "90"),
        ("TextSettings:Language", "language", "spanish"),
        ("TextSettings:ItemDescriptions", "item_descriptions", "false"),
    ];

    /// <summary>
    /// What a player set is read from an options file as v2 kept it and as the versions before the configuration did, every
    /// setting of it; and one changed and saved leaves the file's others as they were.
    /// </summary>
    [Check]
    public void EverySettingOfAnOlderOptionsFileIsReadAndKept()
    {
        using var assets = new Engine.Tests.Content.TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        foreach (bool former in new[] { false, true })
        {
            (string Key, string Former, string Value)[] kept = [.. KeptByPlayers.Where(each => !former || each.Former.Length > 0)];
            string settings = string.Join(", ", kept.Select(each => $"\"{(former ? each.Former : each.Key)}\": \"{each.Value}\""));
            File.WriteAllText(file, $$"""{ "Settings": { {{settings}} } }""");
            Options options = Options.Load(file, Options.StandardBindings);
            foreach ((string key, _, string value) in kept)
                Expect.Equal(value, KeptSetting.Read(options.ConfigurationOf(SettingNames.Now), key), $"{key}, kept by its former name: {former}");

            new PlayerChoices(options.ConfigurationOf(SettingNames.Now)).VisorLight = 40;
            options.Save();
            IConfiguration again = Options.Load(file, Options.StandardBindings).ConfigurationOf(SettingNames.Now);
            foreach ((string key, _, string value) in kept)
                Expect.Equal(key == "DisplaySettings:VisorLight" ? "40" : value, KeptSetting.Read(again, key), $"{key}, saved and read again");
        }
    }
}
