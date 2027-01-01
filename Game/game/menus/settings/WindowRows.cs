using Engine.Configuration;
using Engine.Core;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// ASPECT RATIO, the window's shape, on a computer alone (#4446): it holds in full screen too (#4645), and is shown with a
/// colon, 16:9. The machine's, as the buttons are, and kept with the options.
/// </summary>
[SettingRows("Display:AspectRatio")]
public sealed class AspectRatioRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
        !GameLoop.WindowIsSettable ? [] : [Make.Of(Setting) with { Shows = () => new WindowShape(Configuration).AspectRatio.Replace('X', ':') }];
}

/// <summary>
/// RESOLUTION, the window's size, the one its shape has of its own, on a computer alone (#4446): held while the window fills
/// the screen, whose size there is the screen's own.
/// </summary>
[SettingRows("Display:Resolution")]
public partial class ResolutionRows : SettingsRows
{
    /// <summary>FULL SCREEN, which holds the window's size.</summary>
    [Configuration("Display:FullScreen")]
    private partial bool FullScreen { get; }

    /// <summary>The window's size, <paramref name="lines"/>, as its row shows it.</summary>
    /// <param name="lines">Its height in lines.</param>
    protected virtual string Shown(string lines) => lines;

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
        !GameLoop.WindowIsSettable ? [] :
        [
            Make.Of(Setting) with
            {
                Shows = () => Shown($"{new WindowShape(Configuration).ResolutionNow}"), Changes = by => new WindowShape(Configuration).StepResolution(by),
                Locked = () => FullScreen, HeldWhy = Make.WordsIfHad("menu_held_full_screen"),
                Differs = () => new WindowShape(Configuration).ResolutionDiffers, Restores = () => new WindowShape(Configuration).RestoreResolution(),
            },
        ];
}

/// <summary>RESOLUTION in the menus' modern look, its size shown in lines.</summary>
[SettingRows("Display:Resolution", Layout = "Modern")]
public sealed class ModernResolutionRows : ResolutionRows
{
    /// <inheritdoc/>
    protected override string Shown(string lines) => Session.Text.Get("menus_lines", ("lines", lines));
}

/// <summary>FULL SCREEN, on a computer alone (#4446): the machine's, as the buttons are, and kept with the options.</summary>
[SettingRows("Display:FullScreen")]
public sealed partial class FullScreenRows : SettingsRows
{
    /// <summary>FULL SCREEN, the setting this class makes the row of.</summary>
    [Configuration("Display:FullScreen")]
    private partial bool FullScreen { get; }

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !GameLoop.WindowIsSettable ? [] : [Make.Of(Setting) with { IsOn = () => FullScreen }];
}
