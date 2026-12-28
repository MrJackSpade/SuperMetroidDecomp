using Engine.Configuration;
using Game.Settings;

namespace Game.Tests;

/// <summary>
/// The player's settings for a check to set and read, each by the path it is shown at, as the class that goes by it has it
/// (<see cref="ConfigurationAttribute"/>); what each does is said there.
/// </summary>
/// <param name="configuration">The configuration of the play, or of the options, the check is of.</param>
public sealed partial class PlayerChoices(IConfiguration configuration)
{
    /// <summary>What the settings are read from and written to.</summary>
    private IConfiguration Configuration { get; } = configuration;

    [Configuration("Gameplay:TasSync")]
    public partial bool TasSync { get; set; }

    [Configuration("Gameplay:IconCancel")]
    public partial bool IconCancel { get; set; }

    [Configuration("Gameplay:Moonwalk")]
    public partial bool Moonwalk { get; set; }

    [Configuration("Debug:EndingTime")]
    public partial int? EndingTime { get; set; }

    [Configuration("Gameplay:FastDoors")]
    public partial bool FastDoors { get; set; }

    [Configuration("Gameplay:FastElevators")]
    public partial bool FastElevators { get; set; }

    [Configuration("Gameplay:FastSaves")]
    public partial bool FastSaves { get; set; }

    [Configuration("Gameplay:NoSavePrompt")]
    public partial bool NoSavePrompt { get; set; }

    [Configuration("Gameplay:NoSavePause")]
    public partial bool NoSavePause { get; set; }

    [Configuration("Gameplay:NoItemFanfare")]
    public partial bool NoItemFanfare { get; set; }

    [Configuration("Gameplay:Respin")]
    public partial bool Respin { get; set; }

    [Configuration("Gameplay:Speedkeep")]
    public partial bool Speedkeep { get; set; }

    [Configuration("Gameplay:InfiniteSpaceJump")]
    public partial bool InfiniteSpaceJump { get; set; }

    [Configuration("Gameplay:TurnAimingDown")]
    public partial bool TurnAimingDown { get; set; }

    [Configuration("Gameplay:ChargeSaw")]
    public partial bool ChargeSaw { get; set; }

    [Configuration("Controls:Style")]
    public partial string ControlStyle { get; set; }

    [Configuration("Controls:AutoRun")]
    public partial bool AutoRun { get; set; }

    [Configuration("Controls:Haptics")]
    public partial bool Haptics { get; set; }

    [Configuration("Gamepad:Diagonal")]
    public partial int Diagonal { get; set; }

    [Configuration("Touch:TouchControls")]
    public partial bool? TouchControls { get; set; }

    [Configuration("Touch:Scheme")]
    public partial string TouchScheme { get; set; }

    [Configuration("Touch:Mappings")]
    public partial IReadOnlyDictionary<string, string> TouchMappings { get; set; }

    [Configuration("Touch:Places")]
    public partial IReadOnlyDictionary<string, string> TouchPlaces { get; set; }

    [Configuration("Text:Language")]
    public partial string? Language { get; set; }

    [Configuration("Audio:Stereo")]
    public partial bool Stereo { get; set; }

    [Configuration("Audio:Bgm")]
    public partial int MusicVolume { get; set; }

    [Configuration("Lighting:EnableLights")]
    public partial bool Lights { get; set; }

    [Configuration("Lighting:Darkness")]
    public partial int Darkness { get; set; }

    [Configuration("Lighting:VisorLight")]
    public partial int VisorLight { get; set; }

    [Configuration("Lighting:3dEffects")]
    public partial bool Effects3D { get; set; }

    [Configuration("Lighting:SoftFlashes")]
    public partial bool SoftFlashes { get; set; }

    [Configuration("Graphics:Flashing")]
    public partial bool Flashing { get; set; }

    [Configuration("Graphics:ReducedMotion")]
    public partial bool ReducedMotion { get; set; }

    [Configuration("Graphics:ModernBanners")]
    public partial bool ModernBanners { get; set; }

    [Configuration("Filter:Preset")]
    public partial string? Filter { get; set; }

    [Configuration("Display:FullScreen")]
    public partial bool FullScreen { get; set; }

    [Configuration("Display:Renderer")]
    public partial string Renderer { get; set; }

    [Configuration("Display:AspectRatio")]
    public partial string AspectRatio { get; set; }

    [Configuration("Display:Resolution")]
    public partial int Resolution { get; set; }

    [Configuration("Hud:Style")]
    public partial string HudStyle { get; set; }

    [Configuration("Hud:WeaponSelect")]
    public partial WeaponSelectStyle WeaponSelect { get; set; }

    [Configuration("Hud:WeaponReadout")]
    public partial ReadoutSize WeaponReadout { get; set; }

    /// <summary>Puts a touch control of a scheme where a player would, <paramref name="width"/> wide.</summary>
    public void PutTouch(string scheme, string control, Godot.Vector2I at, int width) =>
        TouchPlaces = new Dictionary<string, string>(TouchPlaces) { [$"{scheme}:{control}"] = $"{at.X} {at.Y} {width}" };
}
