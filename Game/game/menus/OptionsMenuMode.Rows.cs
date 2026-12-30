using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <content>
/// The rows of the graphics, lighting, HUD and gameplay pages.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>The style of the HUD set, whose CLASSIC holds what it is shown by.</summary>
    private string HudStyleSet
    {
        get => new PlayerSettings(Configuration).HudStyle;
        set
        {
            var settings = new PlayerSettings(Configuration);
            settings.HudStyle = value;
        }
    }

    /// <summary>The row that opens the lighting's page, showing whether the lights are on.</summary>
    private protected OptionsRow LightingOpener() => new(Words(LightingPage), () => Make.OnOff(!Make.LightsOff()), Opens: LightingPage);

    /// <summary>The row that opens the HUD's page, showing its style.</summary>
    private protected OptionsRow HudOpener() => new(Words(HudPage), HudStyleNow, Opens: HudPage);

    /// <summary>
    /// The rows of GRAPHICS. The graphics' settings are kept on pages of their own, each opened from it: the lighting's, the
    /// HUD's (#5324), and the display's, where the filter is chosen.
    /// </summary>
    private protected virtual OptionsRow[] GraphicsRows() =>
    [
        LightingOpener(),
        HudOpener(),
        Banners(), Make.Opener(DisplayPage),
        Make.Of("Graphics:ReducedMotion"),
        Make.Of("Graphics:Flashing"),
    ];

    /// <summary>
    /// The lights' own rows. The darkness, the visor's light and the effects in depth are the lighting's sub-items: with it
    /// off they are held, the darkness at none and the effects off, the effects being lit by the lighting (#4517).
    /// </summary>
    private protected OptionsRow[] LightsRows() =>
    [
        Make.Of("Lighting:EnableLights"),
        Make.Darkness(),
        Make.Of("Lighting:VisorLight") with { Locked = Make.LightsOff, Sub = true, HeldWhy = Make.WordsIfHad("menu_held_lights") },
        Make.Effects3D(),
    ];

    /// <summary>The rows of the lighting's page. SOFT FLASHES is never held, and is drawn small as the lighting's other rows are.</summary>
    private protected virtual OptionsRow[] LightingRows() => [.. LightsRows(), Make.Of("Lighting:SoftFlashes") with { Sub = true }];

    /// <summary>
    /// The rows of the HUD's page (#5324): its style, how what Samus carries is shown on the styles that are not the
    /// cartridge's, named by <paramref name="display"/>, and the readout, named by <paramref name="readout"/>. CLASSIC shows
    /// the strip whatever the other two are set to, so they are held while it is set, and the readout while the display is
    /// CLASSIC too, which <paramref name="heldByDisplay"/> says.
    /// </summary>
    private protected OptionsRow[] HudRowsNamed(string display, string readout, string heldByDisplay, bool sub) =>
    [
        HudStyleRow(),
        Make.Of("Hud:WeaponSelect") with
        {
            Name = Words(display), Locked = () => HudStyleSet == HudStyles.Classic, Sub = sub,
            HeldWhy = Make.WordsIfHad("menu_held_hud_classic"),
        },
        Make.Of("Hud:WeaponReadout") with
        {
            Name = Words(readout), Locked = () => HudStyleSet == HudStyles.Classic || WeaponSelect == WeaponSelectStyle.Classic, Sub = sub,
            HeldWhy = Make.WordsIfHad(HudStyleSet == HudStyles.Classic ? "menu_held_hud_classic" : heldByDisplay),
        },
    ];

    /// <summary>The rows of the HUD's page.</summary>
    private protected virtual OptionsRow[] HudRows() => HudRowsNamed("menu_weapon_select", "menu_weapon_readout", "menu_held_weapon_select", sub: false);

    /// <summary>The cartridge's special settings, which it keeps with each file (#4460).</summary>
    private protected IEnumerable<OptionsRow> CartridgeRows() => Make.InGroup("menu_group_cartridge",
    [
        Make.Of("Gameplay:IconCancel"),
        Make.Of("Gameplay:Moonwalk"),
        Make.Of("Gameplay:AccurateTime"),
    ]);

    /// <summary>The options that change how Samus moves, which TAS SYNC sets aside.</summary>
    private protected OptionsRow[] MovementRows() =>
    [
        PlayFlag("Gameplay:Respin"),
        PlayFlag("Gameplay:Speedkeep"),
        PlayFlag("Gameplay:InfiniteSpaceJump"),
        PlayFlag("Gameplay:TurnAimingDown"),
        PlayFlag("Gameplay:ChargeSaw"),
    ];

    /// <summary>
    /// The rows of GAMEPLAY: TAS SYNC alone at the top, as it holds what follows; then the cartridge's special settings; then
    /// the options that change play, which TAS SYNC sets aside.
    /// </summary>
    private protected virtual OptionsRow[] GameplayRows() =>
    [
        TasSyncRow(),
        .. CartridgeRows(),
        .. Make.InGroup("menu_group_quality_of_life", Waits()),
        .. Make.InGroup("menu_group_quality_of_life", MovementRows()),
        .. Make.InGroup("menu_group_quality_of_life", Saving()),
    ];

    /// <summary>The rows of the page of what makes the game wait; none where GAMEPLAY holds them.</summary>
    private protected virtual OptionsRow[] PaceRows() => [];

    /// <summary>The style of the HUD shown now, by what the player knows it by.</summary>
    private string HudStyleNow()
    {
        HudStyles styles = _hudStyles;
        string chosen = styles.Chosen(Session);
        return styles.All(Session).First(style => style.Name == chosen).Words.ToUpperInvariant();
    }

    /// <summary>MODERN BANNERS: the item messages and the stations' notices on a band in place of the cartridge's boxes, whatever the HUD (#5306).</summary>
    private protected OptionsRow Banners() => Make.Of("Graphics:ModernBanners");

    /// <summary>The settings of what the game waits for between rooms and at an item.</summary>
    private protected OptionsRow[] Waits() =>
    [
        PlayFlag("Gameplay:FastDoors"),
        PlayFlag("Gameplay:FastElevators"),
        // The settings are kept as what they leave out, and shown as what there is: none has to be read twice over.
        Without("Gameplay:NoItemFanfare", "menu_item_fanfare"),
    ];

    /// <summary>The settings of a save station.</summary>
    private protected OptionsRow[] Saving() =>
    [
        PlayFlag("Gameplay:FastSaves"),
        Without("Gameplay:NoSavePrompt", "menu_save_prompt"),
        Without("Gameplay:NoSavePause", "menu_save_pause"),
    ];

    /// <summary>
    /// TAS SYNC, ON or OFF: switched off at once; switched on only once the player has read on its own page what it does
    /// and why, and confirmed there (#4828). A player once switched it on unknowing and found AUTO RUN doing nothing (#4825).
    /// </summary>
    private protected OptionsRow TasSyncRow() => Make.Toggle("menu_tas_sync", () => TasSync, on =>
    {
        if (!on)
        {
            TasSync = false;
            return;
        }

        _tasSyncFrom = Book.Pages[Book.Page].Name;
        Book.Ask(Book.Named(TasSyncPage));
    });

    /// <summary>TAS SYNC confirmed: switched on, and back to its row.</summary>
    private void TurnTasSyncOn()
    {
        TasSync = true;
        ShownSettings.Apply(Session);
        Book.Back();
    }

    /// <summary>
    /// The row of the setting at <paramref name="path"/>, on or off, for an option that changes play, which TAS SYNC sets
    /// aside (<see cref="CartridgePlay"/>): while play is held to the cartridge's it is held, and shows what the cartridge
    /// has, as it does nothing then whatever it is set to (#4825).
    /// </summary>
    /// <param name="path">The setting's page and its name, parted by ':'.</param>
    private OptionsRow PlayFlag(string path)
    {
        OptionsRow row = Make.Of(path);
        Func<bool> isOn = row.IsOn ?? throw new ArgumentException($"\"{path}\" is not on or off.", nameof(path));
        bool Allowed() => CartridgePlay.Allows(Session, isOn());
        return row with { Shows = () => Make.OnOff(Allowed()), IsOn = Allowed, Locked = HeldToCartridge, HeldWhy = Make.WordsIfHad("menu_held_tas_sync") };
    }

    /// <summary>
    /// The row of a setting kept as what it leaves out, NO ITEM FANFARE, shown as what there is, ITEM FANFARE: on where the
    /// setting is off, so that none has to be read twice over.
    /// </summary>
    /// <param name="path">The setting's page and its name, parted by ':'.</param>
    /// <param name="name">The name of the words of what there is.</param>
    private OptionsRow Without(string path, string name)
    {
        OptionsRow row = PlayFlag(path);
        bool IsOn() => !row.IsOn!();
        return row with { Name = Words(name), About = Make.About(name), Shows = () => Make.OnOff(IsOn()), IsOn = IsOn };
    }

    /// <summary>The row of the HUD's style, which steps through the game's own and the mods'.</summary>
    private OptionsRow HudStyleRow() => new(Words(HudStyleWords), HudStyleNow, by => _hudStyles.Step(Session, by), About: Make.About("menu_hud_style"))
    {
        Differs = () => HudStyleSet != HudStyles.Floating,
        Restores = () => HudStyleSet = HudStyles.Floating,
    };

    /// <summary>The ending's time one step on or back: off, then from nothing up by the hour, and round again.</summary>
    /// <param name="by">1 for an hour on, -1 for one back.</param>
    private void StepEndingTime(int by)
    {
        int step = Placed.EndingStep;
        int steps = Placed.EndingMost / step + 2;
        int at = EndingTime is { } minutes ? minutes / step + 1 : 0;
        at = (at + by + steps) % steps;
        EndingTime = at == 0 ? null : (at - 1) * step;
    }
}
