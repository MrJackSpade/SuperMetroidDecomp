using Engine.Configuration;

namespace Game.Settings;

/// <summary>
/// Settings that go together, all put on at once: how the original was, how the game plays with what has been added to it,
/// and what makes it easier to see and to play. Each says every setting that sets it apart from the others, so that going
/// from one to another leaves nothing of the first; buttons, volume and the language are the player's own, and stay.
/// </summary>
/// <param name="Name">The name of the words it is named by.</param>
/// <param name="Shape">The shape of the picture it asks for, where the window's can be set; null for one that leaves it.</param>
/// <param name="HudStyle">The style of the HUD it asks for.</param>
/// <param name="Sets">What it asks of the other settings, by their paths: on or off, a level, or a choice by its name.</param>
public sealed record SettingPreset(string Name, string? Shape, string HudStyle, IReadOnlyDictionary<string, object> Sets)
{
    /// <summary>How dark rooms are where they are to be easy to see in.</summary>
    private const int EasyDarkness = 10;

    /// <summary>
    /// How the original has every setting that a preset asks for. The cartridge's own options, which are the player's in it
    /// too, are none of them; a HUD that has no readout leaves how it is shown.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, object> AsOriginal = new Dictionary<string, object>
    {
        ["Graphics:ModernBanners"] = false, ["Lighting:EnableLights"] = false, ["Lighting:SoftFlashes"] = false, ["Graphics:Flashing"] = true, ["Graphics:ReducedMotion"] = false,
        ["Gameplay:FastDoors"] = false, ["Gameplay:FastElevators"] = false, ["Gameplay:FastSaves"] = false, ["Gameplay:NoSavePrompt"] = false, ["Gameplay:NoSavePause"] = false,
        ["Gameplay:NoItemFanfare"] = false, ["Gameplay:Respin"] = false, ["Gameplay:Speedkeep"] = false, ["Gameplay:InfiniteSpaceJump"] = false, ["Gameplay:TurnAimingDown"] = false,
        ["Gameplay:ChargeSaw"] = false, ["Controls:AutoRun"] = false, ["Audio:Stereo"] = false, ["Text:ItemDescriptions"] = false,
    };

    /// <summary>What the presets that are not the original ask for alike, of how the game is seen and read.</summary>
    private static readonly IReadOnlyDictionary<string, object> Lit = With(AsOriginal, new Dictionary<string, object>
    {
        ["Graphics:ModernBanners"] = true, ["Lighting:EnableLights"] = true, ["Lighting:3dEffects"] = true, ["Hud:WeaponSelect"] = nameof(WeaponSelectStyle.Modern),
        ["Text:ItemDescriptions"] = true, ["Gameplay:NoSavePause"] = true, ["Gameplay:TurnAimingDown"] = true,
    });

    /// <summary>Every preset, in the order they are listed.</summary>
    public static readonly IReadOnlyList<SettingPreset> All =
    [
        new("menu_preset_original", WindowShape.CartridgeShape, HudStyles.Classic, AsOriginal),
        new("menu_preset_modern", WindowShape.Wide, HudStyles.Floating, With(Lit, new Dictionary<string, object>
        {
            ["Hud:WeaponReadout"] = nameof(ReadoutSize.Small), ["Lighting:Darkness"] = Engine.Settings.StandardSettings.DefaultDarkness, ["Audio:Stereo"] = true,
            ["Gameplay:FastDoors"] = true, ["Gameplay:FastElevators"] = true, ["Gameplay:FastSaves"] = true, ["Gameplay:NoItemFanfare"] = true,
        })),
        new("menu_preset_accessible", null, HudStyles.Floating, With(Lit, new Dictionary<string, object>
        {
            ["Hud:WeaponReadout"] = nameof(ReadoutSize.Large), ["Lighting:Darkness"] = EasyDarkness, ["Lighting:SoftFlashes"] = true, ["Graphics:Flashing"] = false,
            ["Graphics:ReducedMotion"] = true, ["Gameplay:InfiniteSpaceJump"] = true, ["Controls:AutoRun"] = true,
        })),
    ];

    /// <summary>Whether the settings stand as it has them.</summary>
    /// <param name="settings">The player's settings.</param>
    /// <param name="shaped">Whether the picture's shape can be set.</param>
    public bool IsOn(IConfiguration settings, bool shaped) =>
        new PlayerSettings(settings).HudStyle == HudStyle && (!shaped || Shape is null || new WindowShape(settings).AspectRatio == Shape)
        && Sets.All(set => Read(settings, set.Key).Equals(set.Value));

    /// <summary>Puts it on.</summary>
    /// <param name="settings">The player's settings.</param>
    /// <param name="shaped">Whether the picture's shape can be set.</param>
    public void PutOn(IConfiguration settings, bool shaped)
    {
        var player = new PlayerSettings(settings);
        player.HudStyle = HudStyle;
        var window = new WindowShape(settings);
        if (shaped && Shape is { } shape)
            window.AspectRatio = shape;
        foreach ((string path, object value) in Sets)
            Write(settings, path, value);
    }

    /// <summary><paramref name="sets"/> with what <paramref name="others"/> asks for in place of its own.</summary>
    private static Dictionary<string, object> With(IReadOnlyDictionary<string, object> sets, Dictionary<string, object> others)
    {
        var both = new Dictionary<string, object>(sets);
        foreach ((string path, object value) in others)
            both[path] = value;
        return both;
    }

    private static object Read(IConfiguration settings, string path) => ConfiguredSettings.At(path) switch
    {
        SwitchSetting on => on.Read(settings),
        LevelSetting level => level.Read(settings),
        ChoiceSetting choice => choice.Read(settings),
        var other => throw new ArgumentException($"No preset sets a {other.GetType().Name}.", nameof(path)),
    };

    private static void Write(IConfiguration settings, string path, object value)
    {
        switch (ConfiguredSettings.At(path))
        {
            case SwitchSetting on:
                on.Write(settings, (bool)value);
                break;
            case LevelSetting level:
                level.Write(settings, (int)value);
                break;
            case ChoiceSetting choice:
                choice.Write(settings, (string)value);
                break;
            case var other:
                throw new ArgumentException($"No preset sets a {other.GetType().Name}.", nameof(path));
        }
    }
}
