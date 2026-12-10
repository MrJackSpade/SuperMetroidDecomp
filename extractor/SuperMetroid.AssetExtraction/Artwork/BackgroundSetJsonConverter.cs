using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>Reads and writes a <see cref="BackgroundSet"/> in an extracted document by its written key (#2520).</summary>
internal sealed partial class BackgroundSetJsonConverter() : WrittenKeyJsonConverter<BackgroundSet>(BackgroundSetKeys.Written);
