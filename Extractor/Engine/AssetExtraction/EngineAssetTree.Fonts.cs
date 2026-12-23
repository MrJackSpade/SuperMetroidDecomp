using SuperMetroid.AssetExtraction.Engine.Fonts;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tree's fonts (#5395): each a TrueType file of the letters that several letterings may be drawn in, each in colours of
/// its own (<see cref="LetteringFont"/>).
/// </summary>
/// <remarks>
/// Which letterings are one font is known only once every lettering has been given, so the tree keeps the shapes of each as
/// it is written (<see cref="GiveLettering"/>) and writes the fonts when the rest is done (<see cref="WriteFonts"/>).
/// </remarks>
internal sealed partial class EngineAssetTree
{
    /// <summary>The shapes of every lettering written, by its data file. Taken around by <see cref="_writtenGate"/>.</summary>
    private readonly Dictionary<string, LetteringShapes> _letterings = new(StringComparer.Ordinal);

    /// <summary>
    /// Keeps the shapes of a lettering for the font it is one of. One given again by the same file is kept once: its picture
    /// and its data file are held to be the same as the first's as they are written.
    /// </summary>
    /// <param name="lettering">The lettering's shapes, completed.</param>
    internal void GiveLettering(LetteringShapes lettering)
    {
        ArgumentNullException.ThrowIfNull(lettering);
        lock (_writtenGate)
            _letterings.TryAdd(lettering.File, lettering);
    }

    /// <summary>Writes the font of every set of letter shapes, once every lettering has been given.</summary>
    internal void WriteFonts()
    {
        LetteringShapes[] letterings;
        lock (_writtenGate)
            letterings = [.. _letterings.Values];
        foreach (LetteringFont font in LetteringFont.Join(letterings))
        {
            WriteFont(font.File, font.Write());

            // Each lettering's data names the font it is one of, and the colours it shows that font's letters in.
            foreach (LetteringShapes lettering in font.Letterings)
            {
                global::Engine.Values.LetterFontData data = lettering.Data;
                (data.Font, data.Size, data.Colours) = (font.File, font.Size, [.. lettering.Colours]);
                WriteData(lettering.File, data.Serialize());
            }
        }
    }

    /// <summary>
    /// Writes the font at <paramref name="path"/>. Another given at the path must be the same, as every file must; and where
    /// the tree refuses a picture drawn twice (<see cref="WritePicture"/>), a font written twice is refused with them.
    /// </summary>
    /// <param name="path">The font's path within the tree, ending in <c>.ttf</c>.</param>
    /// <param name="font">The whole file, not changed by the caller afterwards.</param>
    /// <exception cref="ArgumentException">The path is not a TrueType file's.</exception>
    /// <exception cref="InvalidOperationException">(From the writing) A different font was already given at the path.</exception>
    internal void WriteFont(string path, byte[] font)
    {
        ArgumentNullException.ThrowIfNull(font);
        if (!path.EndsWith(".ttf", StringComparison.Ordinal))
            throw new ArgumentException($"A font is written as a TrueType file, which {path} is not named as.", nameof(path));
        NoteGiven(path);
        Write(path, font);
    }
}
