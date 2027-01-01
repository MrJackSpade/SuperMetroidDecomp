using Engine.Configuration;
using Engine.Ui;

namespace Game.Menus;

/// <summary>VISOR LIGHT, a sub-item of the lighting: held while the lights are off, its strength shown as set.</summary>
[SettingRows("Lighting:VisorLight")]
public sealed class VisorLightRows : LitRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => [HeldByLights(Make.Of(Setting))];
}

/// <summary>DIAGONAL in the menus' modern look, where it stands as everywhere but shows its width in degrees.</summary>
[SettingRows("Gamepad:Diagonal", Layout = "Modern")]
public sealed partial class ModernDiagonalRows : SettingsRows
{
    /// <summary>How wide each of a stick's diagonals is, in degrees; this class makes its row in the modern look.</summary>
    [Configuration("Gamepad:Diagonal")]
    [Configuration("Gamepad:Diagonal", Layout = "Modern", Order = 30)]
    private partial int Diagonal { get; }

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => [Make.Of(Setting) with { Shows = () => Session.Text.Get("menus_degrees", ("degrees", $"{Diagonal}")) }];
}
