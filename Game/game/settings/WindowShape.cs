using Engine.Configuration;
using Engine.Core;

namespace Game.Settings;

/// <summary>The shape and size of the game's window on a computer, as the player's settings have it (#4446, #4469): the machine's, not a game's.</summary>
/// <param name="configuration">The player's configuration, read each time a setting is asked for.</param>
public readonly partial struct WindowShape(IConfiguration configuration)
{
    /// <summary>
    /// The shape of the cartridge's own picture, the standard screen (256 by 224), as ASPECT RATIO names it: a window
    /// of it shows the standard screen whole and nothing past it, at the scale its height
    /// <see cref="CartridgeResolution"/> names, its pixels square (#4540).
    /// </summary>
    public const string CartridgeShape = "8X7";

    /// <summary>The wide shape, as ASPECT RATIO names it.</summary>
    public const string Wide = "16X9";

    /// <summary>Where the RESOLUTION of each shape is set: the wide window's, and the cartridge's own shape's.</summary>
    public const string ResolutionPath = "Display:Resolution", CartridgeResolutionPath = "Display:CartridgeResolution";

    /// <summary>What the settings are read from and written to.</summary>
    private IConfiguration Configuration => configuration;

    /// <summary>
    /// RESOLUTION (#4446) of the 16X9 window on a computer: its height, sixteen wide for every nine high; 720 by default,
    /// 1280x720, as the game opens (#4445). Each shape has its own (<see cref="ResolutionNow"/>, #4643).
    /// </summary>
    [Configuration(ResolutionPath, Key = "DisplaySettings:Resolution", Default = 720, Choices = [720, 900, 1080, 1440, 2160], Order = 20, Row = typeof(Menus.ResolutionRows))]
    [Configuration(ResolutionPath, Layout = "Modern", Order = 20, Row = typeof(Menus.ModernResolutionRows))]
    public partial int Resolution { get; set; }

    /// <summary>
    /// RESOLUTION of the 8X7 window (#4643): its height, each a whole multiple of the standard screen's, three times it to
    /// nine; 672 by default, 768x672.
    /// </summary>
    [Configuration(CartridgeResolutionPath, Key = "DisplaySettings:CartridgeResolution", Default = 672, Choices = [672, 896, 1120, 1344, 1568, 1792, 2016], Unlisted = true)]
    public partial int CartridgeResolution { get; set; }

    /// <summary>
    /// ASPECT RATIO (#4469): the window's shape on a computer, as width by height, written as the menus' lettering can
    /// show it: 16X9 by default, or 8X7, the cartridge's own picture (<see cref="CartridgeShape"/>). 4X3, which it offered
    /// before, is read as 8X7 (#4540, <see cref="SettingNames"/>).
    /// </summary>
    [Configuration("Display:AspectRatio", Key = "DisplaySettings:AspectRatio", Default = Wide, Choices = [Wide, CartridgeShape], Order = 10, Row = typeof(Menus.AspectRatioRows))]
    public partial string AspectRatio { get; set; }

    /// <summary>Whether the window is the cartridge's own shape.</summary>
    public bool CartridgeShaped => AspectRatio == CartridgeShape;

    /// <summary>The RESOLUTION of the shape set: each shape keeps its own.</summary>
    public int ResolutionNow => CartridgeShaped ? CartridgeResolution : Resolution;

    /// <summary>Steps the RESOLUTION of the shape set <paramref name="by"/> on among its own, round again past either end.</summary>
    /// <param name="by">How many resolutions on, less than nothing for back.</param>
    public void StepResolution(int by)
    {
        ChoiceSetting setting = ResolutionSetting;
        setting.Write(configuration, Choices.Stepped(setting.Read(configuration), setting.Choices, by));
    }

    /// <summary>Whether the RESOLUTION of the shape set is other than a new player has it.</summary>
    public bool ResolutionDiffers => ResolutionSetting.Read(configuration) != FirstResolution;

    /// <summary>Puts the RESOLUTION of each shape back as a new player has it, so that it does not matter whether the shape is put back before it or after.</summary>
    public void RestoreResolution()
    {
        foreach (string path in new[] { ResolutionPath, CartridgeResolutionPath })
        {
            var setting = (ChoiceSetting)ConfiguredSettings.At(path);
            setting.Write(configuration, setting.Read(new ConfigurationRoot([], static (key, value) => (key, value))));
        }
    }

    private ChoiceSetting ResolutionSetting => (ChoiceSetting)ConfiguredSettings.At(CartridgeShaped ? CartridgeResolutionPath : ResolutionPath);

    private string FirstResolution => ResolutionSetting.Read(new ConfigurationRoot([], static (key, value) => (key, value)));

    /// <summary>The window's size the aspect ratio set and its resolution name.</summary>
    public Godot.Vector2I WindowSize
    {
        get
        {
            string[] ratio = AspectRatio.Split('X');
            int height = ResolutionNow;
            return new Godot.Vector2I(height * int.Parse(ratio[0], System.Globalization.CultureInfo.InvariantCulture) / int.Parse(ratio[1], System.Globalization.CultureInfo.InvariantCulture), height);
        }
    }

    /// <summary>
    /// The window the aspect ratio set asks for filling <paramref name="screen"/> (#4717, #4718): at 16X9 the whole
    /// screen, whatever its shape; at 8X7 the standard screen at the largest whole scale the screen holds, the rest of the
    /// screen padded.
    /// </summary>
    /// <param name="screen">The size of the screen it fills, in pixels.</param>
    public Godot.Vector2I FullScreenSize(Godot.Vector2I screen)
    {
        if (!CartridgeShaped)
            return screen;
        Godot.Vector2I standard = GameSession.StandardScreen;
        int scale = Math.Max(1, Math.Min(screen.X / standard.X, screen.Y / standard.Y));
        return standard * scale;
    }
}
