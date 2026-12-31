using Engine.Configuration;

namespace Game.Settings;

/// <summary>
/// The player's settings as <paramref name="configuration"/> has them, for what is handed a game or a configuration and has
/// none of its own: the game's definition, and rules that are no object's. A thing with a configuration reads a setting by a
/// property of its own (<see cref="ConfigurationAttribute"/>).
/// </summary>
/// <param name="configuration">The player's configuration, read each time a setting is asked for.</param>
public readonly partial struct PlayerSettings(IConfiguration configuration)
{
    /// <summary>What the settings are read from and written to.</summary>
    private IConfiguration Configuration => configuration;

    /// <summary>
    /// The player's choice of play held to the cartridge's frame for frame (#4375): play goes by the cartridge's own view,
    /// and the options that change what happens in play are set aside (<see cref="CartridgePlay"/>). Off by default.
    /// </summary>
    [Configuration("Gameplay:TasSync", Key = "PlaySettings:TasSync", Order = 10)]
    public partial bool TasSync { get; set; }

    /// <summary>
    /// The cartridge's ICON CANCEL, a special setting it keeps with each file (#4460): on, a new room finds Samus with the
    /// beam alone selected; off, an item chosen stays chosen through a door. Off by default, as on a new file.
    /// </summary>
    [Configuration("Gameplay:IconCancel", Key = "PlaySettings:IconCancel", Order = 20, Group = "menu_group_cartridge")]
    public partial bool IconCancel { get; set; }

    /// <summary>The cartridge's MOONWALK, a special setting it keeps with each file (#4460): walking backwards while aiming. Off by default.</summary>
    [Configuration("Gameplay:Moonwalk", Key = "ControlSettings:Moonwalk", Order = 30, Group = "menu_group_cartridge")]
    public partial bool Moonwalk { get; set; }

    /// <summary>ACCURATE TIME (#3035): the ending's clear time shows every update the game was under way, to the second. Off by default.</summary>
    [Configuration("Gameplay:AccurateTime", Key = "PlaySettings:AccurateTime", Order = 40, Group = "menu_group_cartridge")]
    public partial bool AccurateTime { get; }

    /// <summary>The time, in minutes, the ending takes the game to have been cleared in, in place of the time played; none for the time played.</summary>
    [Configuration("Debug:EndingTime", Key = "PlaySettings:EndingTime", Order = 90)]
    public partial int? EndingTime { get; set; }

    /// <summary>FAST SAVES: a save station works for one second in place of the cartridge's 2.8. Off by default.</summary>
    [Configuration("Gameplay:FastSaves", Key = "PlaySettings:FastSaves", Order = 130, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Pace:FastSaves", Layout = "Modern", Order = 40, Group = "menu_group_saving")]
    public partial bool FastSaves { get; }

    /// <summary>NO SAVE PROMPT: a save station asks nothing and saves as its work ends. Off by default.</summary>
    [Configuration("Gameplay:NoSavePrompt", Key = "PlaySettings:NoSavePrompt", Order = 140, Group = "menu_group_quality_of_life", ChangesPlay = true, Inverted = true)]
    [Configuration("Pace:NoSavePrompt", Layout = "Modern", Order = 50, Group = "menu_group_saving")]
    public partial bool NoSavePrompt { get; }

    /// <summary>NO SAVE PAUSE: that a save is done shows in a notice play goes on under, which closes by itself. On by default.</summary>
    [Configuration("Gameplay:NoSavePause", Key = "PlaySettings:NoSavePause", Default = true, Order = 150, Group = "menu_group_quality_of_life", ChangesPlay = true, Inverted = true)]
    [Configuration("Pace:NoSavePause", Layout = "Modern", Order = 60, Group = "menu_group_saving")]
    public partial bool NoSavePause { get; }

    /// <summary>VARIA's no item fanfare (#3026): a short sound in place of an item's fanfare (the class NoItemFanfare). Off by default.</summary>
    [Configuration("Gameplay:NoItemFanfare", Key = "PlaySettings:NoItemFanfare", Order = 70, Group = "menu_group_quality_of_life", ChangesPlay = true, Inverted = true)]
    [Configuration("Pace:NoItemFanfare", Layout = "Modern", Order = 30, Group = "menu_group_rooms")]
    public partial bool NoItemFanfare { get; }

    /// <summary>The control STYLE (#4295): CLASSIC, the default, MODERN, CUSTOM, or a mod's (<see cref="Schemes.SamusSchemes"/>).</summary>
    [Configuration("Controls:Style", Key = "ControlSettings:ControlStyle", Default = Schemes.ClassicScheme.Called, Order = 10, Group = "menu_group_play")]
    public partial string ControlStyle { get; set; }

    /// <summary>The scheme of the controls laid over play (#4814): MODERN, the default (#4839), CLASSIC, or a mod's.</summary>
    [Configuration("Touch:Scheme", Key = "ControlSettings:TouchScheme", Default = Schemes.ModernScheme.Called, Order = 20, Row = typeof(Menus.TouchSchemeRows))]
    public partial string TouchScheme { get; set; }

    /// <summary>The input each of the touch screen's buttons is mapped to by the player, by the control it is for (#4814).</summary>
    [Configuration("Touch:Mappings", Key = "ControlSettings:TouchMappings", Order = 50)]
    public partial IReadOnlyDictionary<string, string> TouchMappings { get; set; }

    /// <summary>How solid every touch control laid over play is (<see cref="Engine.Ui.TouchOverlay"/>).</summary>
    [Configuration("Touch:TouchOpacity", Row = typeof(Menus.TouchOpacityRows))]
    public partial int TouchOpacity { get; }

    /// <summary>AUTO RUN (#4290): Samus runs without the run held, as in the Game Boy Advance games. Off by default.</summary>
    [Configuration("Controls:AutoRun", Key = "ControlSettings:AutoRun", Order = 20, Group = "menu_group_play", ChangesPlay = true)]
    public partial bool AutoRun { get; set; }

    /// <summary>
    /// The LANGUAGE of the game's words (#4460): the name of its file of words, one of the files of the languages folder
    /// (#4834); none while the player has chosen none, and English is shown.
    /// </summary>
    [Configuration("Text:Language", Key = "TextSettings:Language", Order = 10)]
    public partial string? Language { get; set; }

    /// <summary>ITEM DESCRIPTIONS (#4787): an item's message is its name over the manual's description of it; off, it is the cartridge's own words. On by default.</summary>
    [Configuration("Text:ItemDescriptions", Key = "TextSettings:ItemDescriptions", Default = true, Order = 20)]
    public partial bool ItemDescriptions { get; }

    /// <summary>REDUCED MOTION: what shakes, flickers or slides for show alone holds steady or fades in its place. Off by default.</summary>
    [Configuration("Graphics:ReducedMotion", Order = 50)]
    public partial bool ReducedMotion { get; }

    /// <summary>FLASHING (#5082), as the player goes by it (<see cref="Engine.Actors.Player"/>). On by default.</summary>
    [Configuration("Graphics:Flashing", Order = 60)]
    public partial bool Flashing { get; }

    /// <summary>The filter the picture is drawn through (#4288), by the name the game knows it by; none by default.</summary>
    [Configuration("Display:Filter", Key = "DisplaySettings:Filter", Order = 50)]
    public partial string? Filter { get; set; }

    /// <summary>
    /// MODERN BANNERS (#5306): the item messages and the stations' and the ship's notices, the save's question among them,
    /// are shown on a band across the display (<see cref="VisorBand"/>) in place of the cartridge's boxes, whatever the HUD's
    /// style, an item's words first in the Chozo's script (<see cref="ChozoScript"/>, #5402). A mod's style may have the band
    /// curve; with the game's own it lies flat. On by default.
    /// </summary>
    [Configuration("Graphics:ModernBanners", Key = "DisplaySettings:ModernBanners", Default = true, Order = 30)]
    [Configuration("Hud:ModernBanners", Layout = "Modern", Order = 40)]
    public partial bool ModernBanners { get; }

    /// <summary>
    /// How the HUD is shown, by the style's name as it is kept: one of the game's own, floating by default (#5252), or a
    /// mod's (<see cref="HudStyles"/>).
    /// </summary>
    [Configuration("Hud:Style", Key = "DisplaySettings:HudStyle", Default = HudStyles.Floating, Order = 10, Row = typeof(Menus.HudStyleRows))]
    [Configuration("Hud:Style", Layout = "Modern", Order = 10, Row = typeof(Menus.ModernHudStyleRows))]
    private partial string KeptHudStyle { get; set; }

    /// <summary>How the HUD is shown, by the style's name: one of the game's own by that name however its letters were kept.</summary>
    public string HudStyle
    {
        get => HudStyles.Kept(KeptHudStyle);
        set => KeptHudStyle = value;
    }

    /// <summary>
    /// WEAPON SELECT (#5308, #5324): on the HUD styles that are not the cartridge's, MODERN, the default, shows what Samus
    /// carries and her energy in the weapon readout at the bottom right, at the size <see cref="WeaponReadout"/> sets;
    /// CLASSIC shows no readout, and the HUD's top row shows the strip's icons and counts in its place.
    /// </summary>
    [Configuration("Hud:WeaponSelect", Key = "DisplaySettings:WeaponSelect", Default = WeaponSelectStyle.Modern, Order = 20, Row = typeof(Menus.WeaponSelectRows))]
    [Configuration("Hud:WeaponSelect", Layout = "Modern", Order = 20, Sub = true, Row = typeof(Menus.ModernWeaponSelectRows))]
    public partial WeaponSelectStyle WeaponSelect { get; }

    /// <summary>The weapon readout (#4813) on the HUD styles that are not the cartridge's: small by default.</summary>
    [Configuration("Hud:WeaponReadout", Key = "DisplaySettings:WeaponReadout", Default = ReadoutSize.Small, Order = 30, Row = typeof(Menus.WeaponReadoutRows))]
    [Configuration("Hud:WeaponReadout", Layout = "Modern", Order = 30, Sub = true, Row = typeof(Menus.ModernWeaponReadoutRows))]
    public partial ReadoutSize WeaponReadout { get; }

    /// <summary>Whether the weapon readout is shown: with WEAPON SELECT MODERN, at its size; with CLASSIC, not at all (#5363).</summary>
    public bool ShowsReadout => WeaponSelect == WeaponSelectStyle.Modern;

    /// <summary>The language of the game's words: the one chosen, or English.</summary>
    public string LanguageNow => Language ?? CartridgeLanguage.Default;

    /// <summary>Chooses the language <paramref name="by"/> steps on from the one now among <paramref name="languages"/>, round again past either end.</summary>
    /// <exception cref="InvalidOperationException">The language now is not one of them.</exception>
    /// <param name="languages">The languages there are, by the names of their files of words, in the order they are stepped through.</param>
    /// <param name="by">How many languages on, less than nothing for back.</param>
    public void StepLanguage(IReadOnlyList<string> languages, int by)
    {
        ArgumentNullException.ThrowIfNull(languages);
        if (!languages.Contains(LanguageNow))
            throw new InvalidOperationException($"The language set, \"{LanguageNow}\", is not one of the game's: {string.Join(", ", languages)}.");
        Language = Choices.Stepped(LanguageNow, languages, by);
    }

    /// <summary>
    /// The input of CLASSIC the touch screen's button for the cartridge's control <paramref name="control"/> gives (#4814): the
    /// one the player mapped it to on the TOUCH MAPPING page, or, while it is not mapped, the one the player has on that
    /// control; none where there is neither.
    /// </summary>
    /// <param name="options">The player's options, for the control each action is on.</param>
    /// <param name="control">The cartridge's control the button stands for.</param>
    public string? TouchActionOf(Engine.Core.Options options, string control)
    {
        ArgumentNullException.ThrowIfNull(options);
        return TouchMappings.GetValueOrDefault(control)
            ?? Data.Actions.Play.Select(action => action.Name).FirstOrDefault(action => Schemes.CartridgeControls.ControlOf(options, action) == control);
    }

    /// <summary>Maps the touch screen's button for <paramref name="control"/> to <paramref name="action"/>.</summary>
    /// <param name="control">The control the button stands for.</param>
    /// <param name="action">The name of the input of CLASSIC it is to give.</param>
    public void MapTouch(string control, string action) => TouchMappings = new Dictionary<string, string>(TouchMappings) { [control] = action };
}
