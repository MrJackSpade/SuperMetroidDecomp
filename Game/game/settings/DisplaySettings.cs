using Engine.Shared;
using Engine.Core;

namespace Game.Settings;

/// <summary>How what Samus carries is shown on the HUD styles that are not the cartridge's (<see cref="DisplaySettings.WeaponSelect"/>).</summary>
public enum WeaponSelectStyle
{
    /// <summary>In the weapon readout at the bottom right; the default.</summary>
    Modern,

    /// <summary>As the strip's icons and counts, in the HUD's top row.</summary>
    Classic,
}

/// <summary>The size of the weapon readout (<see cref="DisplaySettings.WeaponReadout"/>).</summary>
public enum ReadoutSize
{
    /// <summary>A screen pixel for each of its pixels.</summary>
    Small,

    /// <summary>Twice that size, for a small screen held in the hand.</summary>
    Large,
}

/// <summary>
/// How this game is shown (#5253): what any game's display has (<see cref="Engine.Settings.DisplaySettings"/>), and its
/// own: the shapes and sizes of its window, its HUD, its banners and her visor's light. The section of the configuration
/// named for it; each setting's default is its own.
/// </summary>
public sealed record DisplaySettings : Engine.Settings.DisplaySettings
{
    /// <summary>The VISOR LIGHT a player starts with, at which her cone shows in the air as it did before it could be set.</summary>
    public const int DefaultVisorLight = 70;

    /// <summary>How far a step of VISOR LIGHT goes.</summary>
    public const int VisorLightStep = LevelStep / 2;

    /// <summary>
    /// The shape of the cartridge's own picture, the standard screen (256 by 224), as ASPECT RATIO names it: a window
    /// of it shows the standard screen whole and nothing past it, at the scale its height
    /// <see cref="CartridgeResolution"/> names, its pixels square (#4540).
    /// </summary>
    public const string CartridgeShape = "8X7";

    /// <summary>ASPECT RATIO's choices: 16X9, and the cartridge's own shape.</summary>
    public static readonly IReadOnlyList<string> AspectRatios = ["16X9", CartridgeShape];

    /// <summary>RESOLUTION's choices for the 16X9 window, each its height.</summary>
    public static readonly IReadOnlyList<int> Resolutions = [720, 900, 1080, 1440, 2160];

    /// <summary>RESOLUTION's choices for the 8X7 window, each a whole multiple of the standard screen's height, three times it to nine.</summary>
    public static readonly IReadOnlyList<int> CartridgeResolutions = [672, 896, 1120, 1344, 1568, 1792, 2016];

    /// <summary>
    /// VISOR LIGHT: how strongly Samus's visor cone shows in the room's air, from none up, at
    /// <see cref="DefaultVisorLight"/> as it showed before it could be set. What her beam lights is not changed by it,
    /// but for none, which puts her beam out altogether and leaves the glint on her glass (#4738).
    /// </summary>
    public int VisorLight { get; init => field = Math.Clamp(value, 0, FullLevel); } = DefaultVisorLight;

    /// <summary>
    /// RESOLUTION (#4446) of the 16X9 window on a computer: its height, sixteen wide for every nine high; 720 by default,
    /// 1280x720, as the game opens (#4445). A setting of the machine, not of a game. Each shape has its own
    /// (<see cref="ResolutionNow"/>, #4643).
    /// </summary>
    public int Resolution { get; init => field = Choices.Of(value, Resolutions, nameof(Resolution)); } = 720;

    /// <summary>
    /// RESOLUTION of the 8X7 window (#4643): its height, the window the standard screen at that scale; 672 by default,
    /// 768x672. The machine's, as <see cref="Resolution"/>.
    /// </summary>
    public int CartridgeResolution { get; init => field = Choices.Of(value, CartridgeResolutions, nameof(CartridgeResolution)); } = 672;

    /// <summary>
    /// ASPECT RATIO (#4469): the window's shape on a computer, as width by height, written as the menus' lettering can
    /// show it: 16X9 by default, or 8X7, the cartridge's own picture (<see cref="CartridgeShape"/>). The machine's, as
    /// <see cref="Resolution"/>. 4X3, which it offered before, is read as 8X7 (#4540, <see cref="SettingNames"/>).
    /// </summary>
    public string AspectRatio { get; init => field = Choices.Of(value, AspectRatios, nameof(AspectRatio)); } = "16X9";

    /// <summary>
    /// How the HUD is shown, by the style's name: one of the game's own, floating by default (#5252), or a mod's
    /// (<see cref="HudStyles"/>).
    /// </summary>
    public string HudStyle { get; init => field = HudStyles.Kept(value); } = HudStyles.Floating;

    /// <summary>
    /// MODERN BANNERS (#5306): the item messages and the stations' and the ship's notices, the save's question among them,
    /// are shown on a band across the display (<see cref="VisorBand"/>) in place of the cartridge's boxes, whatever the HUD's
    /// style, an item's words first in the Chozo's script (<see cref="ChozoScript"/>, #5402). A mod's style may have the band
    /// curve; with the game's own it lies flat. On by default.
    /// </summary>
    public bool ModernBanners { get; init; } = true;

    /// <summary>
    /// WEAPON SELECT (#5308, #5324): on the HUD styles that are not the cartridge's, MODERN, the default, shows what Samus
    /// carries and her energy in the weapon readout at the bottom right, at the size <see cref="WeaponReadout"/> sets;
    /// CLASSIC shows no readout, and the HUD's top row shows the strip's icons and counts in its place.
    /// </summary>
    public WeaponSelectStyle WeaponSelect { get; init; } = WeaponSelectStyle.Modern;

    /// <summary>The weapon readout (#4813) on the HUD styles that are not the cartridge's: small by default.</summary>
    public ReadoutSize WeaponReadout { get; init; } = ReadoutSize.Small;

    /// <summary>Whether the weapon readout is shown: with WEAPON SELECT MODERN, at its size; with CLASSIC, not at all (#5363).</summary>
    public bool ShowsReadout => WeaponSelect == WeaponSelectStyle.Modern;

    /// <summary>VISOR LIGHT as a share of its most.</summary>
    public float VisorLightShare => VisorLight / (float)FullLevel;

    /// <summary>The scale the weapon readout is drawn at.</summary>
    public int ReadoutScale => WeaponReadout == ReadoutSize.Large ? 2 : 1;

    /// <summary>Whether the window is the cartridge's own shape.</summary>
    public bool CartridgeShaped => AspectRatio == CartridgeShape;

    /// <summary>The RESOLUTION of the shape set: each shape keeps its own.</summary>
    public int ResolutionNow => CartridgeShaped ? CartridgeResolution : Resolution;

    /// <summary>These settings with the RESOLUTION of the shape set at <paramref name="height"/>.</summary>
    /// <param name="height">The window's height, in the screen's pixels.</param>
    public DisplaySettings WithResolution(int height) => CartridgeShaped ? this with { CartridgeResolution = height } : this with { Resolution = height };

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
