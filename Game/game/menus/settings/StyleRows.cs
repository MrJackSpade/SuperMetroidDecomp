using Engine.Configuration;
using Engine.Core;
using Engine.Ui;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// STYLE, Samus's scheme of keys and controllers, stepped through the schemes there are; under TAS SYNC the cartridge's,
/// CLASSIC, whatever is set (#4825). The Mapping page's rows go by the style, so MAPPING is its sub-item (#4454).
/// </summary>
[SettingRows("Controls:Style")]
public sealed partial class StyleRows : SettingsRows, ITakes<SamusSchemes>
{
    /// <summary>The session's control schemes, handed as this is made.</summary>
    private SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void ITakes<SamusSchemes>.Take(SamusSchemes service) => _schemes = service;

    /// <summary>The control style set, by its scheme's name.</summary>
    [Configuration("Controls:Style")]
    private partial string ControlStyle { get; set; }

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
    [
        SchemeRow(Make, _schemes, Session, "menu_style", SchemeFor.Physical, () => Session.Schemes.Play.Name) with
        {
            Locked = () => CartridgePlay.Holds(Session), HeldWhy = Make.WordsIfHad(OptionRows.HeldByPlay), About = Make.About("menu_style"),
            Differs = () => ControlStyle != ClassicScheme.Called,
            Restores = () => ControlStyle = ClassicScheme.Called,
        },
        Make.Opener(OptionsMenuMode.MappingPage, sub: true),
    ];

    /// <summary>The row, named by the words named <paramref name="name"/>, that steps through the control schemes for <paramref name="what"/>, showing the one played with, whose name is <paramref name="played"/>.</summary>
    /// <param name="make">What makes the menu's rows.</param>
    /// <param name="schemes">The session's control schemes.</param>
    /// <param name="session">The game.</param>
    /// <param name="name">What the game's text has the row's words under.</param>
    /// <param name="what">Whether they are the schemes of keys and controllers, or of the touch screen.</param>
    /// <param name="played">Asked for the scheme's name each time the row is shown.</param>
    internal static OptionsRow SchemeRow(OptionRows make, SamusSchemes schemes, GameSession session, string name, SchemeFor what, Func<string> played) =>
        new(make.Words(name), () => schemes.For(session, what).First(scheme => scheme.Name == played()).Words.ToUpperInvariant(),
            by => schemes.Step(session, what, by));
}
