using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The sheets the Godot game's pictures are cut from, as the cartridge's decoded parts compose them: every family of
/// sheets, composed before anything is cut from them, each sheet its manifest and its pixels and maps.
/// </summary>
internal sealed partial class EngineSheetSource
{
    /// <summary>Each family's sheets by name.</summary>
    private readonly Dictionary<string, Dictionary<string, ConvertedSheet>> _families;

    /// <summary>The frame rectangles of each sheet that show anything, found by whichever thread first asks.</summary>
    private readonly ConcurrentDictionary<(string Family, string Sheet), Lazy<HashSet<FrameRectangle>>> _shown = new();

    /// <summary>The sheets of <paramref name="families"/>.</summary>
    internal EngineSheetSource(ComposedSheetFamilies families)
    {
        _families = new(StringComparer.Ordinal)
        {
            [AssetFamilyNames.SpriteSheetDirectoryName] = Family(families.Sprites),
            [AssetFamilyNames.RoomBlockSheetDirectoryName] = Family(families.RoomBlocks.Sheets),
            [AssetFamilyNames.BossBodySheetDirectoryName] = Family(families.BossBodies.Sheets),
            [AssetFamilyNames.EnemySheetDirectoryName] = new Dictionary<string, ConvertedSheet>(families.Enemies.Sheets, StringComparer.Ordinal),
        };
    }

    /// <summary>A family's sheets by name.</summary>
    private static Dictionary<string, ConvertedSheet> Family(IReadOnlyList<NamedConvertedSheet> sheets) =>
        sheets.ToDictionary(sheet => sheet.Name, sheet => sheet.Sheet, StringComparer.Ordinal);

    /// <summary>The sheets of <paramref name="family"/>.</summary>
    /// <exception cref="InvalidDataException">There is no such family.</exception>
    private Dictionary<string, ConvertedSheet> SheetsOf(string family) => _families.TryGetValue(family, out Dictionary<string, ConvertedSheet>? sheets)
        ? sheets
        : throw new InvalidDataException($"There is no family of sheets {family}.");

    /// <summary>The sheet of a family named <paramref name="sheet"/>.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    private ConvertedSheet Sheet(string family, string sheet) => SheetsOf(family).TryGetValue(sheet, out ConvertedSheet? found)
        ? found
        : throw new InvalidDataException($"The installation has no sheet {sheet} in {family}.");

    /// <summary>The manifest of a sheet, where the family has one of that name.</summary>
    internal bool TryGetValue((string Family, string Sheet) key, [NotNullWhen(true)] out ConvertedSheetDocument? document)
    {
        document = SheetsOf(key.Family).TryGetValue(key.Sheet, out ConvertedSheet? found) ? found.Manifest : null;
        return document is not null;
    }

    /// <summary>The manifest of a sheet.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal ConvertedSheetDocument this[(string Family, string Sheet) key] => Sheet(key.Family, key.Sheet).Manifest;

    /// <summary>Whether a family has a sheet of that name.</summary>
    internal bool ContainsKey((string Family, string Sheet) key) => SheetsOf(key.Family).ContainsKey(key.Sheet);

    /// <summary>The names of a family's sheets.</summary>
    internal IEnumerable<string> Names(string family) => SheetsOf(family).Keys;

    /// <summary>A sheet's whole image: its pixels, with its recolour regions and blending where it has them.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal SpriteImagePixels Image(string family, string sheet) => Sheet(family, sheet).Pixels;

    /// <summary>Whether one of a sheet's frames shows anything (<see cref="ConvertedSheet.Shows"/>).</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal bool Shows(string family, string sheet, ConvertedSheetFrameDocument frame) =>
        _shown.GetOrAdd((family, sheet), key => new Lazy<HashSet<FrameRectangle>>(() =>
        {
            ConvertedSheet installed = Sheet(key.Family, key.Sheet);
            return [.. installed.Manifest.Frames.Values.Select(placed => new FrameRectangle(placed.Corner, placed.Size)).Where(installed.Shows)];
        })).Value.Contains(new FrameRectangle(frame.Corner, frame.Size));
}
