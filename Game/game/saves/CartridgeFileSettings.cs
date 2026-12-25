using Engine.Configuration;
using Game.Settings;

namespace Game.Saves;

/// <summary>
/// What the cartridge keeps with each file of the player's settings (#4460): the language its words are in, and its two
/// special settings, MOONWALK and ICON CANCEL. The game keeps them with the player's configuration, one shared by every
/// game (#4647).
/// </summary>
/// <param name="Language">The language, by the name of its file of words.</param>
/// <param name="Moonwalk">MOONWALK (<see cref="PlayerSettings.Moonwalk"/>).</param>
/// <param name="IconCancel">ICON CANCEL (<see cref="PlayerSettings.IconCancel"/>).</param>
public sealed record CartridgeFileSettings(string Language, bool Moonwalk, bool IconCancel)
{
    /// <summary>These settings as the player's configuration has them.</summary>
    /// <param name="configuration">The player's settings, read and not changed.</param>
    public static CartridgeFileSettings Of(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var settings = new PlayerSettings(configuration);
        return new(settings.LanguageNow, settings.Moonwalk, settings.IconCancel);
    }

    /// <summary>Makes these settings the player's in <paramref name="configuration"/>.</summary>
    /// <param name="configuration">The player's settings, of which only these three are changed.</param>
    public void ApplyTo(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var settings = new PlayerSettings(configuration);
        settings.Language = Language;
        settings.Moonwalk = Moonwalk;
        settings.IconCancel = IconCancel;
    }
}
