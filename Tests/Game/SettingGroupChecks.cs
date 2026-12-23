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
        DisplaySettings display = none.Get<DisplaySettings>();
        Expect.True(display.Lights && display.Effects3D, "the lights and effects are on");
        Expect.Equal(DisplaySettings.DefaultDarkness, display.Darkness);
        Expect.Equal(HudStyles.Floating, display.HudStyle);
        Expect.Equal(ReadoutSize.Small, display.WeaponReadout);
        Expect.True(display.Filter is null, "no filter");
        Expect.True(none.Get<PlaySettings>().EndingTime is null, "the ending takes the time played");
        Expect.True(none.Get<PlaySettings>().TurnAimingDown, "turning with down held is on");
        Expect.True(none.Get<ControlSettings>().Haptics, "haptics are on");
        Expect.Equal(Schemes.ClassicScheme.Called, none.Get<ControlSettings>().ControlStyle);
        Expect.Equal(Schemes.ModernScheme.Called, none.Get<ControlSettings>().TouchScheme);
        Expect.Equal(TextSettings.DefaultLanguage, none.Get<TextSettings>().LanguageNow);
    }

    /// <summary>A darkness twice the usual level is a share of 2 with the lights on, and of 0 with them off.</summary>
    [Check]
    public void TheDarknessIsNoneWhileTheLightsAreOffAndItsShareOtherwise()
    {
        var display = new DisplaySettings { Darkness = DisplaySettings.UsualDarkness * 2 };
        Expect.Equal(2f, display.DarknessShare);
        Expect.Equal(0f, (display with { Lights = false }).DarknessShare);
    }

    /// <summary>No renderer is chosen at first; stepping on chooses each one offered in turn and then none again, and stepping back from none chooses the last.</summary>
    [Check]
    public void TheRendererIsTheComputersOwnUntilChosenAndStepsThroughAutoAndTheRenderersOffered()
    {
        Engine.Settings.DisplaySettings display = new DisplaySettings();
        Expect.True(display.ChosenRenderer is null);

        // Stepped on from AUTO, each renderer this computer's game offers is chosen in turn, and then AUTO again.
        foreach (Renderer offered in Renderer.Offered)
        {
            display = display.WithRendererStepped(1);
            Expect.Equal(offered, display.ChosenRenderer);
        }

        display = display.WithRendererStepped(1);
        Expect.True(display.ChosenRenderer is null);
        Expect.Equal(Renderer.Offered[^1], display.WithRendererStepped(-1).ChosenRenderer);
    }

    /// <summary>A darkness past either end, and a diagonal wider than the widest, are taken as the nearest allowed, whether set in play or read from the player's file.</summary>
    [Check]
    public void ALevelIsKeptBetweenNoneAndTheMost()
    {
        Expect.Equal(DisplaySettings.FullLevel, new DisplaySettings { Darkness = DisplaySettings.FullLevel + DisplaySettings.LevelStep }.Darkness);
        Expect.Equal(0, new DisplaySettings { Darkness = -DisplaySettings.LevelStep }.Darkness);
        Expect.Equal(ControlSettings.WidestDiagonal, new ControlSettings { Diagonal = 120 }.Diagonal);

        // A level written beyond its bounds by hand is read within them.
        Expect.Equal(DisplaySettings.FullLevel, Configuration(new() { ["DisplaySettings:Darkness"] = "250" }).Get<DisplaySettings>().Darkness);
    }

    /// <summary>The game has the aspect ratios 16X9 and 8X7, and reading any other from the player's file is an error that names the setting.</summary>
    [Check]
    public void AChoiceIsOneOfItsOwnAndAnotherSaysSo()
    {
        Expect.True(DisplaySettings.AspectRatios.SequenceEqual(["16X9", "8X7"]), $"the ratios are {string.Join(", ", DisplaySettings.AspectRatios)}");
        try
        {
            _ = Configuration(new() { ["DisplaySettings:AspectRatio"] = "21X9" }).Get<DisplaySettings>();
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
        configuration.Update<PlaySettings>(play => play with { EndingTime = 90 });
        Expect.Equal(90, configuration.Get<PlaySettings>().EndingTime);
        configuration.Update<PlaySettings>(play => play with { EndingTime = null });
        Expect.True(configuration.Get<PlaySettings>().EndingTime is null);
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
            options.ConfigurationOf(SettingNames.Now).Update<DisplaySettings>(display => display with { WeaponReadout = choice });
            options.Save();
            Options read = Options.Load(file, new Dictionary<string, List<string>>());
            Expect.Equal(choice, read.ConfigurationOf(SettingNames.Now).Get<DisplaySettings>().WeaponReadout);
        }
    }

    /// <summary>MODERN BANNERS is on by default, whatever the HUD (#5306).</summary>
    [Check]
    public void ModernBannersIsOnByDefault() => Expect.True(new DisplaySettings().ModernBanners, "MODERN BANNERS is on by default");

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
        DisplaySettings display = configuration.Get<DisplaySettings>();
        Expect.False(display.Lights, "the lights");
        Expect.Equal(35, display.Darkness);
        Expect.Equal(DisplaySettings.CartridgeShape, display.AspectRatio);
        Expect.Equal(HudStyles.Classic, display.HudStyle);
        // WEAPON OFF, no readout, is WEAPON SELECT CLASSIC now, the readout at its default size (#5363).
        Expect.Equal(WeaponSelectStyle.Classic, display.WeaponSelect);
        Expect.Equal(ReadoutSize.Small, display.WeaponReadout);
        Expect.True(display.Filter is null, "a filter written off is none");
        Expect.True(configuration.Get<PlaySettings>().EndingTime is null, "an ending time written off is none");
        Expect.True(configuration.Get<PlaySettings>().FastDoors, "fast doors");
        Expect.Equal("spanish", configuration.Get<TextSettings>().Language);
        ControlSettings controls = configuration.Get<ControlSettings>();
        Expect.True(controls.Moonwalk, "moonwalk");
        Expect.Equal((new Godot.Vector2I(90, 80), 132), controls.TouchPlaceOf("MODERN", "stick"));
        Expect.Equal("run", controls.TouchMappings["A"]);
        Expect.False(kept.ContainsKey("lights"), "the former name is gone from the options");
    }
}
