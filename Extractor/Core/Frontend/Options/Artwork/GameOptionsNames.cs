using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Input;

namespace SuperMetroid.Core.Frontend.Options.Artwork;

/// <summary>
/// Names the options document's pictures, headings, controller labels and toggles
/// (<see cref="GameOptionsPresentationDefinitions"/>).
/// </summary>
public static partial class GameOptionsNames
{
    /// <summary>The name the pictures of options page <paramref name="page"/> are filed under.</summary>
    /// <param name="page">The screen; a settings screen's name ends with its language's.</param>
    public static string PageName(GameOptionsScreen page) =>
        Ensure.NotNull(page).Language is { } language
            ? $"{GameOptionsPresentationDefinitions.PageNames[page.Page]}.{LanguageName(language)}"
            : GameOptionsPresentationDefinitions.PageNames[page.Page];

    /// <summary>The name <paramref name="language"/>'s pictures are filed under (#2560).</summary>
    /// <param name="language">English or Japanese.</param>
    private static string LanguageName(TextLanguage language) =>
        GameOptionsPresentationDefinitions.LanguageNames[language];

    /// <summary>The JSON name of a menu layout's heading sprite.</summary>
    /// <param name="page">The page the heading stands over, in either language.</param>
    internal static string HeadingSpriteName(GameOptionsPage page) =>
        GameOptionsPresentationDefinitions.HeadingSpriteNames[page];


    /// <summary>The JSON name of an assignable button's glyph.</summary>
    /// <param name="button">One button an action can be bound to; any other, or several at once, throws.</param>
    public static string ControllerLabelName(ControllerButton button) =>
        Ensure.Listed(GameOptionsPresentationDefinitions.ControllerLabelNames, button);

    /// <summary>The JSON name of a special setting's visual.</summary>
    /// <param name="toggle">A setting of the special page.</param>
    public static string ToggleName(GameOptionsToggle toggle) =>
        GameOptionsPresentationDefinitions.ToggleNames[toggle];


    /// <summary>The menus' picture of the options screen's backdrop page (#1467).</summary>
    public const string BackgroundFrame = "Options.Background";

    /// <summary>The menus' picture of <paramref name="page"/>, less its labels, language highlights and toggle choices (#1467).</summary>
    /// <param name="page">The screen, by whose <see cref="PageName"/> the picture's ends.</param>
    public static string PageFrame(GameOptionsScreen page) => $"Options.Page.{PageName(page)}";

    /// <summary>
    /// The menus' picture of the primary page's English and Japanese labels with the Japanese one or the English one
    /// highlighted, which the extractor composes whole (#1467, #1780).
    /// </summary>
    /// <param name="language">The one highlighted, being the one chosen.</param>
    public static string LanguageFrame(TextLanguage language) => $"Options.Language.{LanguageName(language)}";

    /// <summary>The menus' picture of controller action <paramref name="action"/>'s label naming <paramref name="button"/> (#1467, #1985).</summary>
    /// <param name="action">What pressing the button does; the label stands on its row.</param>
    /// <param name="button">The button the action is bound to.</param>
    public static string ControllerLabelFrame(ControllerAction action, ControllerButton button) =>
        $"Options.Controller.{GameOptionsPresentationDefinitions.ControllerActionNames[action]}.{ControllerLabelName(button)}";

    /// <summary>
    /// The menus' picture of <paramref name="toggle"/>'s two choices on <paramref name="page"/>, the enabled one or the
    /// disabled one selected (#1467).
    /// </summary>
    /// <param name="page">The special settings' screen, whose language the choices are written in.</param>
    /// <param name="toggle">The two-way setting pictured, named in the picture's name after the page.</param>
    /// <param name="enabled">Whether it is on, so that its first choice is the selected one.</param>
    public static string ToggleFrame(GameOptionsScreen page, GameOptionsToggle toggle, bool enabled) =>
        $"Options.Toggle.{PageName(page)}.{ToggleName(toggle)}.{(enabled ? "On" : "Off")}";

}
