using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>The tiles of Ceres's three fixed warning overlays: the title and the Japanese subtitle's two lines.</summary>
public sealed partial class CeresEscapeOverlays
{
    /// <summary>Every page's tiles in tilemap order, keyed by the page's name.</summary>
    private readonly Dictionary<string, BackgroundTile[]> pages;
    /// <summary>Keeps the three warning pages.</summary>
    /// <param name="pages">Each page's tiles in tilemap order, by the page's name. The dictionary itself is kept, not a copy.</param>
    internal CeresEscapeOverlays(Dictionary<string, BackgroundTile[]> pages) => this.pages = pages;

    /// <summary>One page's tiles, in tilemap order.</summary>
    /// <param name="page">The overlay, one of the three; any other throws.</param>
    internal BackgroundTile[] PageTiles(CeresEscapeWarningPicture page) => pages[page.Name];

    /// <summary>Provides a page's tiles only when <paramref name="page"/> is one of the three overlays.</summary>
    /// <param name="page">The overlay.</param>
    /// <param name="tiles">Its tiles, or empty when it is not one of the overlays.</param>
    internal bool TryResolve(CeresEscapeWarningPicture page, out ReadOnlyMemory<BackgroundTile> tiles)
    {
        if (CeresEscapeOverlayPages.All.Contains(page))
        {
            tiles = PageTiles(page);
            return true;
        }
        tiles = default;
        return false;
    }

}
