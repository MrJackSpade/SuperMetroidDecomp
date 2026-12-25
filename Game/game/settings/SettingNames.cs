namespace Game.Settings;

/// <summary>
/// The names the player's settings were kept under before the configuration was (#5253), each read once as the setting
/// of a group it is now (<see cref="Engine.Configuration.ConfigurationRoot"/>), so that a player keeps what they set.
/// </summary>
public static class SettingNames
{
    /// <summary>The group and the setting each former name is kept as now, by the former name.</summary>
    private static readonly Dictionary<string, (string Group, string Setting)> Former = new(StringComparer.Ordinal)
    {
        ["lights"] = ("DisplaySettings", "Lights"),
        ["darkness"] = ("DisplaySettings", "Darkness"),
        ["visor_light"] = ("DisplaySettings", "VisorLight"),
        ["effects_3d"] = ("DisplaySettings", "Effects3D"),
        ["resolution"] = ("DisplaySettings", "Resolution"),
        ["resolution_8x7"] = ("DisplaySettings", "CartridgeResolution"),
        ["aspect_ratio"] = ("DisplaySettings", "AspectRatio"),
        ["full_screen"] = ("DisplaySettings", "FullScreen"),
        ["renderer"] = ("DisplaySettings", "Renderer"),
        ["hud_style"] = ("DisplaySettings", "HudStyle"),
        ["weapon_readout"] = ("DisplaySettings", "WeaponReadout"),
        ["filter"] = ("DisplaySettings", "Filter"),
        ["reduced_motion"] = ("DisplaySettings", "ReducedMotion"),
        ["flashing"] = ("DisplaySettings", "Flashing"),
        ["control_style"] = ("ControlSettings", "ControlStyle"),
        ["touch_controls"] = ("ControlSettings", "TouchControls"),
        ["touch_scheme"] = ("ControlSettings", "TouchScheme"),
        ["touch_opacity"] = ("ControlSettings", "TouchOpacity"),
        ["deadzone"] = ("ControlSettings", "Deadzone"),
        ["diagonal"] = ("ControlSettings", "Diagonal"),
        ["auto_run"] = ("ControlSettings", "AutoRun"),
        ["moonwalk"] = ("ControlSettings", "Moonwalk"),
        ["haptics"] = ("ControlSettings", "Haptics"),
        ["background_input"] = ("ControlSettings", "BackgroundInput"),
        ["music_volume"] = ("AudioSettings", "MusicVolume"),
        ["sound_volume"] = ("AudioSettings", "SoundVolume"),
        ["stereo"] = ("AudioSettings", "Stereo"),
        ["tas_sync"] = ("PlaySettings", "TasSync"),
        ["icon_cancel"] = ("PlaySettings", "IconCancel"),
        ["accurate_time"] = ("PlaySettings", "AccurateTime"),
        ["fast_doors"] = ("PlaySettings", "FastDoors"),
        ["fast_elevators"] = ("PlaySettings", "FastElevators"),
        ["fast_saves"] = ("PlaySettings", "FastSaves"),
        ["no_save_prompt"] = ("PlaySettings", "NoSavePrompt"),
        ["no_save_pause"] = ("PlaySettings", "NoSavePause"),
        ["no_item_fanfare"] = ("PlaySettings", "NoItemFanfare"),
        ["respin"] = ("PlaySettings", "Respin"),
        ["speedkeep"] = ("PlaySettings", "Speedkeep"),
        ["infinite_space_jump"] = ("PlaySettings", "InfiniteSpaceJump"),
        ["charge_saw"] = ("PlaySettings", "ChargeSaw"),
        ["ending_time"] = ("PlaySettings", "EndingTime"),
        ["language"] = ("TextSettings", "Language"),
        ["item_descriptions"] = ("TextSettings", "ItemDescriptions"),
    };

    /// <summary>What was written "off" for none, which the configuration holds as no value.</summary>
    private const string Off = "off";

    /// <summary>
    /// Where the weapon readout's size is kept: its OFF, no readout, is WEAPON SELECT CLASSIC now, the readout keeping its
    /// default size (#5363).
    /// </summary>
    private const string WeaponReadoutKey = "DisplaySettings:WeaponReadout";

    /// <summary>The name and value a touch control's place was kept under, by its scheme and control: <c>touch_place:SCHEME:control</c>.</summary>
    private const string FormerTouchPlace = "touch_place:";

    /// <summary>The name a touch button's mapping was kept under, by its control: <c>touch_control</c>.</summary>
    private const string FormerTouchMapping = "touch_";

    /// <summary>
    /// The setting kept as <paramref name="key"/>, <paramref name="value"/>, as it is kept now: as it is where it is kept
    /// now already; at its group's path where it was kept by its former name; none for one that was "off".
    /// </summary>
    /// <param name="key">The name it is kept under: a former one, or a path of the configuration.</param>
    /// <param name="value">Its value as written.</param>
    public static (string Key, string Value)? Now(string key, string value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        if ((key == WeaponReadoutKey || key == "weapon_readout") && value.Equals(Off, StringComparison.OrdinalIgnoreCase))
            return ("DisplaySettings:WeaponSelect", nameof(WeaponSelectStyle.Classic).ToUpperInvariant());
        if (Former.TryGetValue(key, out (string Group, string Setting) now))
        {
            if (value == Off && now.Setting is "EndingTime" or "Filter")
                return null;
            string moved = now.Setting == "AspectRatio" && value == "4X3" ? WindowShape.CartridgeShape : value;
            return ($"{now.Group}:{now.Setting}", moved);
        }

        if (key.StartsWith(FormerTouchPlace, StringComparison.Ordinal))
            return ($"ControlSettings:TouchPlaces:{key[FormerTouchPlace.Length..]}", value);
        if (key.StartsWith(FormerTouchMapping, StringComparison.Ordinal))
            return ($"ControlSettings:TouchMappings:{key[FormerTouchMapping.Length..]}", value);
        return (key, value);
    }
}
