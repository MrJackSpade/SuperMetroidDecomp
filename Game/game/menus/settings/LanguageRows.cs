using Engine.Configuration;
using Engine.Shared;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// LANGUAGE, the language of the game's words, the cartridge's ENGLISH TEXT and JAPANESE TEXT (#4460), shown by its own name
/// and its country's flag (#4870); left and right step through the languages the game offers, English first, the others in the
/// order of their names, and the page is shown again in the one set.
/// </summary>
[SettingRows("Text:Language")]
public sealed partial class LanguageRows : SettingsRows
{
    /// <summary>The LANGUAGE chosen, by the name of its file of words; none while none is.</summary>
    [Configuration("Text:Language")]
    private partial string? Language { get; set; }

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
        [new(Words("menu_language"), () => $"{Words("language")} {Words("language_flag")}", Step, About: Make.About("menu_language"))];

    /// <summary>Sets the language <paramref name="by"/> on from the one set, round again past either end, and shows the page again in it.</summary>
    /// <param name="by">1 to step on, -1 to step back.</param>
    private void Step(int by)
    {
        string[] languages = [.. Session.Languages.OrderBy(language => language != CartridgeLanguage.Default)];
        if (languages.Length == 0)
            return;
        int at = Math.Max(0, Array.IndexOf(languages, new PlayerSettings(Configuration).LanguageNow));
        Language = languages[Choices.SteppedAt(at, by, languages.Length)];
        ShownSettings.Apply(Session);
        Menu.LayOut();
    }
}
