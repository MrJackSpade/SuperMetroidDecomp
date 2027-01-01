using Engine.Values;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The cell of Ceres's map the scanner's room is, which is this game's own and none of the cartridge's: the room is among the project's own
/// files (<c>rooms/ceres/scanner_room.room</c>), off the bottom left of the stairs, and the map beside the cartridge's cells.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The area the room is in.</summary>
    private const string ScannerRoomArea = "ceres";

    /// <summary>Where the room is on the area's map.</summary>
    private const int ScannerRoomColumn = 14, ScannerRoomRow = 17;

    /// <summary>Where Ridley's room is, whose cell has its one way out on its left: the scanner's is that one turned about, its way out on its right.</summary>
    private const int RidleysRoomColumn = 20, RidleysRoomRow = 17;

    /// <summary>Adds the room's cell to Ceres's map.</summary>
    /// <param name="ceres">The map, with every cell of the cartridge's.</param>
    /// <exception cref="InvalidDataException">The map has no cell for Ridley's room, or has one where the scanner's is.</exception>
    private static void AddScannerRoom(AreaData ceres)
    {
        const string shows = "scanner_room";
        if (ceres.Cells.Any(cell => (cell.Column, cell.Row) == (ScannerRoomColumn, ScannerRoomRow)))
            throw new InvalidDataException("Ceres's map has a cell of the cartridge's where the scanner's room is.");
        AreaCellData ridleys = ceres.Cells.Find(cell => (cell.Column, cell.Row) == (RidleysRoomColumn, RidleysRoomRow))
            ?? throw new InvalidDataException("Ceres's map has no cell for Ridley's room, which the scanner's room is drawn from.");
        TilePlaceData tile = ceres.Tiles[ridleys.Shows];
        ceres.Tiles[shows] = new TilePlaceData { Column = tile.Column, Row = tile.Row, Turn = (tile.Turn ?? 0) ^ 1 };
        ceres.Cells.Add(new AreaCellData { Column = ScannerRoomColumn, Row = ScannerRoomRow, Shows = shows });
    }
}
