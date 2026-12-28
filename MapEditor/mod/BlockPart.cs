using Engine.Shared;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>
/// Which tile of a block of several a tile is. A layout says such a block by its top left tile alone, and has the others open with a
/// picture; the editor has each of them a block of one tile, changed as any other is. The whole block is written again as its layout had
/// it for as long as every tile of it is there, and once one is changed those left are the blocks of one tile they are shown as.
/// </summary>
/// <param name="Block">The data file of the block's kind.</param>
/// <param name="Columns">How many tiles the block is across.</param>
/// <param name="Rows">How many tiles the block is down.</param>
/// <param name="At">The tile's place in it, from its top left.</param>
/// <param name="Written">The tile as the layout writes it.</param>
internal sealed record BlockPart(string Block, int Columns, int Rows, Vector2I At, Tile Written)
{
    /// <summary>Whether a tile, as a layout writes it, says a block of several.</summary>
    public static bool Leads(Tile written) => written.Data.Kind == TileKind.Block && SizeOf(written) != Vector2I.One;

    /// <summary>How many tiles a block is across and down, by the tile a layout says it by.</summary>
    public static Vector2I SizeOf(Tile lead) => new(lead.Data.Width ?? 1, lead.Data.Height ?? 1);

    /// <summary>The tiles of a block of several, each a tile of its own.</summary>
    /// <param name="corner">The place of its top left.</param>
    /// <param name="written">The tile a layout writes at each of its places.</param>
    public static IEnumerable<(Vector2I At, Tile Tile)> Apart(Vector2I corner, Func<Vector2I, Tile> written)
    {
        Tile lead = written(corner);
        Vector2I size = SizeOf(lead);
        return Stamp.Places(new Rect2I(Vector2I.Zero, size)).Select(at => (corner + at, Tile.Of(new BlockPart(lead.Data.Block!, size.X, size.Y, at, written(corner + at)))));
    }

    /// <summary>A tile where it lies: itself, or a block of one tile where the rest of its block is not about it.</summary>
    /// <param name="tile">The tile.</param>
    /// <param name="at">Its place.</param>
    /// <param name="tileAt">The tile at a place; null for a place that has none.</param>
    public static Tile Settled(Tile tile, Vector2I at, Func<Vector2I, Tile?> tileAt) => tile.Part is not { } part
        || Stamp.Places(new Rect2I(Vector2I.Zero, part.Columns, part.Rows)).All(other => tileAt(at - part.At + other)?.Part is { } beside
            && beside.At == other && (beside.Block, beside.Columns, beside.Rows) == (part.Block, part.Columns, part.Rows))
        ? tile : tile.Alone;

    /// <summary>What the tile is by itself, as a layout writes it: a block of one tile, of the same kind.</summary>
    public TileData Alone() => Written.With(data =>
    {
        string size = $"{TileSets.SizeOf(Block).Across}x{TileSets.SizeOf(Block).Down}.json";
        data.Kind = TileKind.Block;
        data.Block = Block.EndsWith(size, StringComparison.Ordinal) ? Block[..^size.Length] + "1x1.json" : Block;
        (data.Width, data.Height, data.Continues) = (null, null, null);
    }).Data;
}
