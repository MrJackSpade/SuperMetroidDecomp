namespace Game.Settings;

/// <summary>Which of the cartridge's own languages, English or Japanese, a language's words are built on.</summary>
public static class CartridgeLanguage
{
    /// <summary>The language a player has who has chosen none: English, as on a new file.</summary>
    public const string Default = "english";

    /// <summary>The name of the words, in each language's file, that say which of the cartridge's languages it is built on.</summary>
    private const string Words = "cartridge_language";

    /// <summary>Which of the cartridge's own languages <paramref name="session"/>'s words are built on.</summary>
    /// <param name="session">The game, by the words it shows now.</param>
    public static string Of(Engine.Core.GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return Of(session.Text);
    }

    /// <summary>Which of the cartridge's own languages <paramref name="words"/> are built on.</summary>
    /// <param name="words">A language's words, which say it of themselves.</param>
    public static string Of(Engine.Shared.GameText words)
    {
        ArgumentNullException.ThrowIfNull(words);
        return words.Get(Words);
    }
}
