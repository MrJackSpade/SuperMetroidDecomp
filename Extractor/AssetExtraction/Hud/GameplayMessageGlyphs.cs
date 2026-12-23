using static SuperMetroid.AssetExtraction.Hud.GameplayMessageTitleDefinitions;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Which characters and tiles the message boxes' text alphabet holds.</summary>
public static partial class GameplayMessageGlyphs
{
    /// <summary>True when <paramref name="tile"/> is one of the A-Z letter tiles.</summary>
    /// <param name="tile">The tile's number in the HUD's characters.</param>
    public static bool IsLetterTile(int tile) => (uint)(tile - FirstLetterTile) < LetterCount;

    /// <summary>Determines whether a character belongs to the supported title glyph alphabet.</summary>
    /// <param name="character">The character; a lower-case letter is not one.</param>
    /// <returns>Whether it is a capital letter, space, hyphen, full stop or question mark.</returns>
    public static bool IsSupportedGlyph(char character) =>
        character is ' ' or '-' or '.' or '?' or >= 'A' and <= 'Z';
}
