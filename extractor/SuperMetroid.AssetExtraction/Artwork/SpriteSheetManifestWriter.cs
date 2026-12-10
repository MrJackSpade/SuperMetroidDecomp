using System.Text.Json;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>Writes extracted sprite-sheet manifests with the settings the game reads them with.</summary>
public static partial class SpriteSheetManifestWriter
{
    /// <summary>Serializes an extracted sheet manifest.</summary>
    public static byte[] Write(ConvertedSheetDocument document) =>
        JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Artwork.ConvertedSheetDocument>(SpriteSheetManifest.Options));
}
