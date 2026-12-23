using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>The final-line map: the four rows of the opening's Japanese subtitle line, $8B:A72B-A82A.</summary>
public sealed partial class IntroFinalLineTilemap
{
    /// <summary>The 128 map tiles in native cell order.</summary>
    private readonly BackgroundTile[] tiles;

    /// <summary>Keeps the map tiles.</summary>
    /// <param name="tiles">The tiles, 32 to a row; kept, not copied.</param>
    internal IntroFinalLineTilemap(BackgroundTile[] tiles) => this.tiles = tiles;

    /// <summary>Native cell order: 32 columns in each of four consecutive rows.</summary>
    public ReadOnlyMemory<BackgroundTile> Tiles => tiles;

}
