using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// One sheet family's converted sheets (#1635), as its composer yields them to the picture store, which writes their
/// pictures once for the whole extraction and then their manifests into the family's directory.
/// </summary>
/// <param name="Directory">The family's directory, directly under the content directory the store is written to.</param>
/// <param name="Sheets">The family's sheets, each under its written name.</param>
internal sealed partial record ConvertedSheetFamily(string Directory, IReadOnlyList<NamedConvertedSheet> Sheets)
{
    /// <summary>
    /// <paramref name="sheets"/>, each converted as the assets hold it (#1633); the sheets convert in parallel, each
    /// into its own place, so the order stays the sheets' own.
    /// </summary>
    /// <param name="sheets">The composed sheets, each under its written name.</param>
    internal static NamedConvertedSheet[] Convert(IReadOnlyList<NamedComposedSheet> sheets)
    {
        Ensure.NotNull(sheets);
        var installed = new NamedConvertedSheet[sheets.Count];
        ExtractionWork.For(0, sheets.Count, index =>
        {
            ComposedSpriteSheet sheet = Ensure.NotNull(sheets[index].Sheet);
            installed[index] = new NamedConvertedSheet(sheets[index].Name,
                SheetConversion.Convert(sheet.Manifest, sheet.Size, sheet.Pixels, sheet.Inks) with { ShownWhole = sheet.ShownWhole });
        });
        return installed;
    }
}
