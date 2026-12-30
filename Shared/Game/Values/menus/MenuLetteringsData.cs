namespace Rebirth.Values.Game;

/// <summary>The two letterings the game's own menus write their words in, and the font both fall back on.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MenuLetteringsData
{
    /// <summary>The font file of the flags beside the languages' names, a path within the assets tree: both letterings, and the modern menus', fall back on it for the characters they lack.</summary>
    public string Flags { get; set; } = "";

    /// <summary>The large lettering, of a page's main entries.</summary>
    public MenuLetteringData Large { get; set; } = new();

    /// <summary>The small lettering, of an entry's sub-items.</summary>
    public MenuLetteringData Small { get; set; } = new();
}
