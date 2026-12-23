using System.Collections.Frozen;

namespace SuperMetroid.Core.Frontend.Map.Artwork;

/// <summary>Immutable map-arrow anchors; no controller bindings.</summary>
public sealed partial class MapArrowPresentation
{
    /// <summary>The four validated direction entries, with no neutral arrow selection.</summary>
    private readonly FrozenDictionary<MapScrollDirection, MapArrowVisual> visuals;

    /// <summary>Retains the directional visuals the extractor validated.</summary>
    /// <param name="left">The arrow shown while the map scrolls further left.</param>
    /// <param name="right">The one for the right.</param>
    /// <param name="up">The one for up.</param>
    /// <param name="down">The one for down.</param>
    internal MapArrowPresentation(MapArrowVisual left, MapArrowVisual right, MapArrowVisual up, MapArrowVisual down) =>
        visuals = new Dictionary<MapScrollDirection, MapArrowVisual>
        {
            [MapScrollDirection.Left] = left,
            [MapScrollDirection.Right] = right,
            [MapScrollDirection.Up] = up,
            [MapScrollDirection.Down] = down,
        }.ToFrozenDictionary();

    /// <summary>Selects the authored visual for a named map-scroll direction.</summary>
    /// <param name="direction">One of the four ways a map scrolls.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="direction"/> is no direction, which has no arrow.</exception>
    public MapArrowVisual Get(MapScrollDirection direction) => Ensure.Listed(visuals, direction);
}
