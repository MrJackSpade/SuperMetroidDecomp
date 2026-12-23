using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Map;

/// <summary>Map presentation together with separately owned exploration rules.</summary>
public interface IAreaMapView
{
    /// <summary>Gets the area whose map and exploration rules are represented.</summary>
    AreaId Area { get; }
    /// <summary>How the cell at logical map coordinates within the area map looks.</summary>
    /// <param name="cell">Map tiles from the area map's top-left, as in each of these.</param>
    MapCell Cell(Position16<MapTiles> cell);
    /// <summary>Returns whether the cell can be recorded as explored, independently of its current artwork.</summary>
    /// <param name="cell">The cell Samus is in.</param>
    bool IsDiscoverable(Position16<MapTiles> cell);
    /// <summary>Returns whether downloading the area's map reveals the logical cell, without changing exploration state.</summary>
    /// <param name="cell">Any cell of the area map; the secret ones answer false.</param>
    bool IsRevealedByMapStation(Position16<MapTiles> cell);
    /// <summary>The game's slope rule; replacing its artwork must not change exploration.</summary>
    /// <param name="cell">The cell being explored.</param>
    /// <returns>Whether exploring it also explores the cell above it.</returns>
    bool RevealsCellAbove(Position16<MapTiles> cell);
}
