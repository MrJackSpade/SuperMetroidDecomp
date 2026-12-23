using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>Transfer records of the escape-timer character pages.</summary>
public static partial class EscapeTimerTilePages
{
    /// <summary>The typed tile asset extracted for the page.</summary>
    /// <param name="page">The transfer page.</param>
    public static ArtworkId AssetOf(EscapeTimerTilePage page) => page switch
    {
        EscapeTimerTilePage.First => ArtworkId.EscapeTimerFirstTiles,
        EscapeTimerTilePage.Second => ArtworkId.EscapeTimerSecondTiles,
        _ => throw new InvalidOperationException($"Undefined {nameof(EscapeTimerTilePage)} {page}."),
    };

    /// <summary>Each timer page, by the typed tile asset extracted for it.</summary>
    private static readonly Dictionary<ArtworkId, EscapeTimerTilePage> PagesByAsset =
        Enum.GetValues<EscapeTimerTilePage>().ToDictionary(AssetOf);

    /// <summary>The timer page <paramref name="asset"/> is extracted for, when it is one.</summary>
    /// <param name="asset">Any artwork, the timer's or not.</param>
    /// <param name="page">The page it is; the enum's default where it is none, which says nothing.</param>
    /// <returns>Whether <paramref name="asset"/> is one of the timer's pages.</returns>
    public static bool TryPageOf(ArtworkId asset, out EscapeTimerTilePage page) => PagesByAsset.TryGetValue(asset, out page);
}
