namespace Game;

/// <summary>What a mark of the Chozo's script is (<see cref="ChozoMark"/>).</summary>
internal enum ChozoDrawn
{
    /// <summary>A glyph of the script.</summary>
    Glyph,

    /// <summary>The caret, over the letter being read.</summary>
    Caret,

    /// <summary>A letter that is read, as the band writes it.</summary>
    Letter,

    /// <summary>A button's key, blank but for the glyph cut out of it.</summary>
    Key,
}
