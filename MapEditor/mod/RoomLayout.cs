using Engine.Json;
using Engine.Values;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>
/// The tiles of a room, read from its layout's file and written back to one: each tile that was in the file keeps its letter, so that
/// a mod's file says no more than what is changed. Never changed once made; a change is a new one.
/// </summary>
internal sealed class RoomLayout
{
    /// <summary>All the file says beside its rows: its legend, patches, graphics and the colour behind it.</summary>
    private readonly TerrainLayoutData _rest;

    /// <summary>The tiles, row by row.</summary>
    private readonly Tile[] _tiles;

    /// <summary>A layout of the tiles given.</summary>
    private RoomLayout(TerrainLayoutData rest, int columns, int rows, Tile[] tiles) => (_rest, Columns, Rows, _tiles) = (rest, columns, rows, tiles);

    /// <summary>How many tiles it is across.</summary>
    public int Columns { get; }

    /// <summary>How many tiles it is down.</summary>
    public int Rows { get; }

    /// <summary>The set of graphics it is drawn with.</summary>
    public string Graphics => _rest.Graphics ?? "";

    /// <summary>The colour behind the room, black where it gives none.</summary>
    public Color Behind => _rest.Backdrop is { Length: > 0 } colour ? Color.FromHtml(colour) : Colors.Black;

    /// <summary>The tile at a place in it.</summary>
    public Tile this[int column, int row] => _tiles[row * Columns + column];

    /// <summary>Whether a place is within it.</summary>
    public bool Has(int column, int row) => column >= 0 && row >= 0 && column < Columns && row < Rows;

    /// <summary>A layout of open space.</summary>
    public static RoomLayout Open(int columns, int rows, string graphics) =>
        new(new TerrainLayoutData { TileSize = Tile.Size, Backdrop = "000000", Graphics = graphics }, columns, rows, [.. Enumerable.Repeat(Tile.Empty, columns * rows)]);

    /// <summary>The layout a file's JSON writes.</summary>
    public static RoomLayout Read(string json)
    {
        var data = new TerrainLayoutData();
        data.Deserialize(json);
        Dictionary<string, Tile> legend = data.Tiles.ToDictionary(each => each.Key, each => Tile.Of(each.Value), StringComparer.Ordinal);
        return new RoomLayout(data, data.Rows[0].Length, data.Rows.Count, [.. data.Rows.SelectMany(row => row.Select(letter => legend[letter.ToString()]))]);
    }

    /// <summary>The layout's file.</summary>
    public string Write()
    {
        var letters = new Dictionary<Tile, char>();
        var legend = new Dictionary<string, TileData>(StringComparer.Ordinal);
        foreach ((string letter, TileData data) in _rest.Tiles)
        {
            legend.Add(letter, data);
            letters.TryAdd(Tile.Of(data), letter[0]);
        }

        using IEnumerator<char> free = Letters().Where(letter => !legend.ContainsKey(letter.ToString())).GetEnumerator();
        foreach (Tile tile in _tiles)
        {
            if (letters.ContainsKey(tile))
                continue;
            free.MoveNext();
            letters.Add(tile, free.Current);
            legend.Add(free.Current.ToString(), tile.Data);
        }

        return JsonValue.Parse(new TerrainLayoutData
        {
            TileSize = _rest.TileSize, Tiles = legend, Patches = _rest.Patches, Backdrop = _rest.Backdrop, Halfway = _rest.Halfway, Graphics = _rest.Graphics,
            Rows = [.. Enumerable.Range(0, Rows).Select(row => string.Concat(Enumerable.Range(0, Columns).Select(column => letters[this[column, row]])))],
        }.Serialize()) + "\n";
    }

    /// <summary>The letters a tile may be named by, those a person can tell apart first.</summary>
    private static IEnumerable<char> Letters()
    {
        foreach ((char from, char to) in new[] { ('A', 'Z'), ('a', 'z'), ('0', '9'), ('À', 'ɏ'), ('А', 'я'), ('一', '鿿') })
        {
            for (char letter = from; letter <= to; letter++)
                yield return letter;
        }
    }

    /// <summary>
    /// The layout with tiles changed. A block of several tiles that loses one is gone, and those it had left stay as pictures alone.
    /// </summary>
    public RoomLayout With(IEnumerable<(Vector2I At, Tile Tile)> changes)
    {
        var tiles = (Tile[])_tiles.Clone();
        (Vector2I At, Tile Tile)[] given = [.. changes.Where(change => Has(change.At.X, change.At.Y))];
        foreach ((Vector2I at, _) in given)
        {
            foreach (Vector2I part in BlockAt(tiles, at))
                tiles[part.Y * Columns + part.X] = tiles[part.Y * Columns + part.X].With(PictureAlone);
        }

        foreach ((Vector2I at, Tile tile) in given)
            tiles[at.Y * Columns + at.X] = tile;
        return new RoomLayout(_rest, Columns, Rows, tiles);
    }

    /// <summary>The layout at another size, its top left as it was and open space where it is larger.</summary>
    /// <exception cref="InvalidDataException">It would cut off a part of the room that changes as it is played.</exception>
    public RoomLayout Resized(int columns, int rows)
    {
        if (_rest.Patches?.Values.Any(patch => patch.Column + patch.Rows[0].Length > columns || patch.Row + patch.Rows.Count > rows) == true
            || _rest.Halfway?.Any(each => each.Column >= columns || each.Row >= rows) == true)
            throw new InvalidDataException(Words.Of("cannot_shrink"));
        var tiles = new Tile[columns * rows];
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
                tiles[row * columns + column] = Has(column, row) ? this[column, row] : Tile.Empty;
        }

        return new RoomLayout(_rest, columns, rows, tiles);
    }

    /// <summary>The layout drawn with another set of graphics.</summary>
    public RoomLayout DrawnWith(string graphics) => new(
        new TerrainLayoutData { TileSize = _rest.TileSize, Tiles = _rest.Tiles, Patches = _rest.Patches, Backdrop = _rest.Backdrop, Halfway = _rest.Halfway, Graphics = graphics },
        Columns, Rows, _tiles);

    /// <summary>Leaves of a tile its picture alone, open to pass through.</summary>
    private static void PictureAlone(TileData data) =>
        (data.Kind, data.Block, data.Width, data.Height, data.Continues) = (TileKind.Empty, null, null, null, null);

    /// <summary>Every tile of the block of several that covers a place; none where none does.</summary>
    private IEnumerable<Vector2I> BlockAt(Tile[] tiles, Vector2I at)
    {
        Tile here = tiles[at.Y * Columns + at.X];
        if (!here.IsOfLargeBlock)
            return [];
        Vector2I first = here.Data.Continues is { } steps ? at + new Vector2I(steps[0], steps[1]) : at;
        if (!Has(first.X, first.Y) || tiles[first.Y * Columns + first.X].Data is not { Kind: TileKind.Block } block)
            return [at];
        return from y in Enumerable.Range(0, block.Height ?? 1)
               from x in Enumerable.Range(0, block.Width ?? 1)
               where Has(first.X + x, first.Y + y)
               select first + new Vector2I(x, y);
    }
}
