using Engine.Configuration;
using Engine.Core;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>The row of the HUD's style, which steps through the game's own and the mods', named STYLE on its page.</summary>
[SettingRows("Hud:Style")]
public partial class HudStyleRows : SettingsRows, ITakes<HudStyles>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private HudStyles _styles = null!;

    /// <inheritdoc/>
    void ITakes<HudStyles>.Take(HudStyles service) => _styles = service;

    /// <summary>The style of the HUD set, by its name as it is kept.</summary>
    [Configuration("Hud:Style")]
    private partial string HudStyle { get; set; }

    /// <summary>The name of the words the row is named by.</summary>
    protected virtual string Named => "menu_style";

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
    [
        new(Words(Named), Now, by => _styles.Step(Session, by), About: Make.About("menu_hud_style"))
        {
            Differs = () => HudStyle != HudStyles.Floating,
            Restores = () => HudStyle = HudStyles.Floating,
        },
    ];

    /// <summary>The style of the HUD shown now, by what the player knows it by.</summary>
    private string Now()
    {
        string chosen = _styles.Chosen(Session);
        return _styles.All(Session).First(style => style.Name == chosen).Words.ToUpperInvariant();
    }
}

/// <summary>The row of the HUD's style in the menus' modern look, named HUD STYLE.</summary>
[SettingRows("Hud:Style", Layout = "Modern")]
public sealed class ModernHudStyleRows : HudStyleRows
{
    /// <inheritdoc/>
    protected override string Named => "menu_hud_style";
}

/// <summary>
/// The row of how what Samus carries is shown on the styles of the HUD that are not the cartridge's (#5324): held while the
/// style is CLASSIC, which shows the strip whatever it is set to. Named WEAPON SELECT.
/// </summary>
[SettingRows("Hud:WeaponSelect")]
public partial class WeaponSelectRows : SettingsRows
{
    /// <summary>The style of the HUD set, whose CLASSIC holds the row.</summary>
    [Configuration("Hud:Style")]
    private partial string HudStyle { get; }

    /// <summary>The name of the words the row is named by.</summary>
    protected virtual string Named => "menu_weapon_select";

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
        [Make.Of(Setting) with { Name = Words(Named), Locked = () => HudStyle == HudStyles.Classic, HeldWhy = Make.WordsIfHad("menu_held_hud_classic") }];
}

/// <summary>The row of how what Samus carries is shown, in the menus' modern look: WEAPON DISPLAY.</summary>
[SettingRows("Hud:WeaponSelect", Layout = "Modern")]
public sealed class ModernWeaponSelectRows : WeaponSelectRows
{
    /// <inheritdoc/>
    protected override string Named => "menu_weapon_display";
}

/// <summary>
/// The row of the HUD's readout: held while the style is CLASSIC, and while what Samus carries is shown as on the cartridge,
/// saying which holds it. Named WEAPON READOUT.
/// </summary>
[SettingRows("Hud:WeaponReadout")]
public partial class WeaponReadoutRows : SettingsRows
{
    /// <summary>The style of the HUD set, whose CLASSIC holds the row.</summary>
    [Configuration("Hud:Style")]
    private partial string HudStyle { get; }

    /// <summary>How what Samus carries is shown, whose CLASSIC holds the row.</summary>
    [Configuration("Hud:WeaponSelect")]
    private partial WeaponSelectStyle WeaponSelect { get; }

    /// <summary>The name of the words the row is named by, and of those saying it is held while what Samus carries is shown as on the cartridge.</summary>
    protected virtual (string Row, string HeldBySelect) Names => ("menu_weapon_readout", "menu_held_weapon_select");

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
    [
        Make.Of(Setting) with
        {
            Name = Words(Names.Row), Locked = () => HudStyle == HudStyles.Classic || WeaponSelect == WeaponSelectStyle.Classic,
            HeldWhy = Make.WordsIfHad(HudStyle == HudStyles.Classic ? "menu_held_hud_classic" : Names.HeldBySelect),
        },
    ];
}

/// <summary>The row of the HUD's readout in the menus' modern look: WEAPON SWITCHER, held while WEAPON DISPLAY is CLASSIC.</summary>
[SettingRows("Hud:WeaponReadout", Layout = "Modern")]
public sealed class ModernWeaponReadoutRows : WeaponReadoutRows
{
    /// <inheritdoc/>
    protected override (string Row, string HeldBySelect) Names => ("menu_weapon_switcher", "menu_held_weapon_display");
}
