using SuperMetroid.Core.Progression;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed ordinary beam palette document.</summary>
/// <remarks>
/// The cartridge's stock beam colours are five contiguous sixteen-word little-endian BGR555 runs: Power, Ice, Wave,
/// Plasma and Spazer. Run <c>r = 0..4</c>, colour <c>c = 0..15</c> is at offset <c>32*r + 2*c</c> from the first; the
/// twelve beam combinations select runs through the beam palette pointer table. All 80 words match the original data.
/// Every run begins 14336, 32767; Power, Wave, Plasma and Spazer have six zero words at colour indices 9..14, while Ice
/// has none. The palette load copies exactly sixteen colours from the selected pointer; out-of-range beam selections are
/// physical pointer-table reads, not extra colour runs.
/// </remarks>
public static partial class BeamPaletteFile
{
    /// <summary>Twelve legal beam-combination pointers precede the palette data: one palette per retail combination.</summary>
    public const int SelectionCount = 12;

    /// <summary>Supported revision of the beam-palette JSON schema: the twelve retail selections and the Chainsaw's.</summary>
    public const int Version = 2;

    /// <summary>
    /// The selections the document holds: the twelve retail combinations, then the Chainsaw beam's (Spazer, Plasma and
    /// Wave, $0D), whose palette the cartridge reads through the pointer table past its end (<see cref="BeamPaletteExtractor"/>).
    /// </summary>
    public static IReadOnlyList<SamusBeamCombination> Selections { get; } =
        [.. BeamTileAtlasDefinitions.Equippable, SuperMetroid.Core.Samus.Projectiles.ChainsawBeamGraphicsDefinitions.Selection];

    /// <summary>Asset filename for the ordinary beam-combination RGB5 palettes.</summary>
    public const string FileName = "beam-palettes.json";

    /// <summary>Returns the canonical JSON key for an ordinary beam combination: the combination's written-out installed key.</summary>
    /// <param name="selection">A selection the document holds (<see cref="Selections"/>).</param>
    /// <returns><c>beam-{key}</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The document holds no palette for the selection.</exception>
    public static string Key(SamusBeamCombination selection)
    {
        if (!Selections.Contains(selection)) throw new ArgumentOutOfRangeException(nameof(selection), selection, "Beam palettes cover the retail combinations and the Chainsaw's only.");
        return $"beam-{SamusBeamCombinationKeys.Installed.Of(selection)}";
    }

    /// <summary>Strict camel-case JSON settings shared by beam palette loading and writing.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };

    /// <summary>Loads every selection's palette (<see cref="Selections"/>), rejecting duplicate or unknown properties, unsupported versions, missing keys, rows other than sixteen colors, and RGB5 channels outside 0..31; every installed colour is kept as installed.</summary>
    /// <param name="json">UTF-8 JSON stream containing the versioned beam-palette document.</param>
    /// <returns>The validated immutable palette catalog.</returns>
    public static InstalledBeamPalettes Read(Stream json)
    {
        BeamPaletteDocument document;
        try
        {
            using var parsed = JsonDocument.Parse(json);
            RejectDuplicates(parsed.RootElement);
            document = parsed.RootElement.Deserialize<BeamPaletteDocument>(global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Samus.BeamPaletteDocument>(Options))
                ?? throw new InvalidDataException("Beam palettes are null.");
        }
        catch (JsonException error) { throw new InvalidDataException("Invalid beam palette JSON.", error); }
        if (document.Version != Version || document.Palettes is null ||
            document.Palettes.Count != Selections.Count)
            throw new InvalidDataException($"Beam palettes require version {Version} and all {Selections.Count} selections.");
        var compiled = new Dictionary<SamusBeamCombination, RgbColor[]>();
        foreach (SamusBeamCombination selection in Selections)
        {
            if (!document.Palettes.TryGetValue(BeamPaletteFile.Key(selection), out var colors) ||
                colors is null || colors.Length != BeamPaletteDefinitions.ColorCount)
                throw new InvalidDataException($"Missing or incomplete beam palette {selection}.");
            compiled[selection] = new RgbColor[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                var color = colors[i];
                if (color is null || (uint)color.Red > 31 || (uint)color.Green > 31 || (uint)color.Blue > 31)
                    throw new InvalidDataException("Beam colors require RGB components from zero through 31.");
                compiled[selection][i] = color.ToRgbColor();
            }
        }
        return new InstalledBeamPalettes(compiled);
    }

    /// <summary>Serializes a beam-palette document as indented camel-case UTF-8 JSON.</summary>
    /// <param name="document">Document containing the supported version and every selection's sixteen-color RGB5 palette.</param>
    /// <returns>JSON bytes suitable for the beam-palette asset file.</returns>
    public static byte[] Write(BeamPaletteDocument document) =>
        JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Samus.BeamPaletteDocument>(Options));

    /// <summary>Rejects repeated property names before JSON deserialization can overwrite a color selection.</summary>
    private static void RejectDuplicates(JsonElement value) =>
        JsonAssetDocument.RejectDuplicateProperties(value, StringComparer.Ordinal,
            name => new InvalidDataException("Duplicate beam palette property."));
}
