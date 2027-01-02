using Engine.Json;
using Engine.Values;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>
/// The tiles of a room, read from its layout's file and written back to one: each tile that was in the file keeps its letter, so that
/// a mod's file says no more than what is changed. Every tile of a block of several is one of its own (<see cref="BlockPart"/>). Never
/// changed once made; a change is a new one.
/// </summary>
internal sealed class RoomLayout
{
    /// <summary>All the file says beside its rows: its legend, patches, graphics and the colour behind it.</summary>
    private readonly TerrainLayoutData _rest;

    /// <summary>The tiles, row by row.</summary>
    private readonly Tile[] _tiles;

    /// <summary>
    /// The order its file gives its keys in, which it is written in again, so that a file laid over it says nothing of the order: a layout
    /// read through a layer of the game's own files stands in that layer's order. Empty for a new one, written in the order of its data.
    /// </summary>
    private readonly IReadOnlyList<string> _order;

    /// <summary>
    /// The rows its file writes, letter by letter, which it writes again where a place's tile is still the one its letter names: a file
    /// may name one tile by two letters, as a layer over it adds a letter of its own. Null for a new one, or one of another size.
    /// </summary>
    private readonly IReadOnlyList<string>? _letters;

    /// <summary>A layout of the tiles given.</summary>
    private RoomLayout(TerrainLayoutData rest, int columns, int rows, Tile[] tiles, IReadOnlyList<string> order, IReadOnlyList<string>? letters) =>
        (_rest, Columns, Rows, _tiles, _order, _letters) = (rest, columns, rows, tiles, order, letters);

    /// <summary>How many tiles it is across.</summary>
    public int Columns { get; }

    /// <summary>How many tiles it is down.</summary>
    public int Rows { get; }

    /// <summary>The set of graphics it is drawn with.</summary>
    public string Graphics => _rest.Graphics ?? "";

    /// <summary>The colour behind the room, black where it gives none.</summary>
    public Color Behind => _rest.Backdrop is { Length: > 0 } colour ? Color.FromHtml(colour) : Colors.Black;

    /// <summary>Every picture its tiles show.</summary>
    public IEnumerable<string> Pictures => _tiles.SelectMany(tile => tile.Data.Pictures is { Count: > 0 } several ? several : [tile.Picture]).Where(picture => picture.Length > 0).Distinct();

    /// <summary>The tile at a place in it.</summary>
    public Tile this[int column, int row] => _tiles[row * Columns + column];

    /// <summary>Whether a place is within it.</summary>
    public bool Has(int column, int row) => column >= 0 && row >= 0 && column < Columns && row < Rows;

    /// <summary>A layout of open space.</summary>
    public static RoomLayout Open(int columns, int rows, string graphics) =>
        new(new TerrainLayoutData { TileSize = Tile.Size, Backdrop = "000000", Graphics = graphics }, columns, rows, [.. Enumerable.Repeat(Tile.Empty, columns * rows)], [], null);

    /// <summary>The layout a file's JSON writes.</summary>
    public static RoomLayout Read(string json)
    {
        var data = new TerrainLayoutData();
        data.Deserialize(json);
        Dictionary<string, Tile> legend = data.Tiles.ToDictionary(each => each.Key, each => Tile.Of(each.Value), StringComparer.Ordinal);
        int columns = data.Rows[0].Length;
        Tile[] written = [.. data.Rows.SelectMany(row => row.Select(letter => legend[letter.ToString()]))];
        var tiles = (Tile[])written.Clone();
        var room = new Rect2I(0, 0, columns, data.Rows.Count);
        foreach (Vector2I at in Stamp.Places(room))
        {
            Tile lead = written[at.Y * columns + at.X];
            if (!BlockPart.Leads(lead))
                continue;
            // One that is not all there, or lies over another tile's ground, is left as it is written.
            var covered = new Rect2I(at, BlockPart.SizeOf(lead));
            if (!room.Encloses(covered) || Stamp.Places(covered).Any(part => tiles[part.Y * columns + part.X] is { Part: not null } || (part != at && written[part.Y * columns + part.X].Data.Kind != TileKind.Empty)))
                continue;
            foreach ((Vector2I part, Tile tile) in BlockPart.Apart(at, place => written[place.Y * columns + place.X]))
                tiles[part.Y * columns + part.X] = tile;
        }

        return new RoomLayout(data, columns, data.Rows.Count, tiles, [.. ((JsonObject)JsonValue.Parse(json)).Members.Select(member => member.Key)], data.Rows);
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
        foreach (Tile tile in _tiles.Select(each => each.Written))
        {
            if (letters.ContainsKey(tile))
                continue;
            free.MoveNext();
            letters.Add(tile, free.Current);
            legend.Add(free.Current.ToString(), tile.Data);
        }

        var written = (JsonObject)JsonValue.Parse(new TerrainLayoutData
        {
            TileSize = _rest.TileSize, Tiles = legend, Patches = _rest.Patches, Backdrop = _rest.Backdrop, Halfway = _rest.Halfway, Graphics = _rest.Graphics,
            Rows = [.. Enumerable.Range(0, Rows).Select(row => string.Concat(Enumerable.Range(0, Columns).Select(column => LetterAt(column, row))))],
        }.Serialize());
        var ordered = new JsonObject();
        foreach (string key in _order.Where(key => written[key] is not null).Concat(written.Members.Select(member => member.Key).Where(key => !_order.Contains(key))))
            ordered.Add(key, written[key]!);
        return ordered + "\n";

        // The letter its file gives the place, where that still names its tile; or else the first that names it.
        char LetterAt(int column, int row)
        {
            Tile tile = this[column, row].Written;
            if (_letters is { } rows && rows[row][column] is var given && legend.TryGetValue(given.ToString(), out TileData? named) && Tile.Of(named) == tile)
                return given;
            return letters[tile];
        }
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
    /// The layout with tiles changed. Those a block of several has left once it loses one are blocks of one tile.
    /// </summary>
    public RoomLayout With(IEnumerable<(Vector2I At, Tile Tile)> changes)
    {
        var tiles = (Tile[])_tiles.Clone();
        foreach ((Vector2I at, Tile tile) in changes.Where(change => Has(change.At.X, change.At.Y)))
            tiles[at.Y * Columns + at.X] = tile;
        return Settled(_rest, Columns, Rows, tiles, _order, _letters);
    }

    /// <summary>
    /// The layout as it is drawn with patches of its file laid over it, in order, as things of its room lay them as it is entered:
    /// each tile of a patch in place of the one under it.
    /// </summary>
    /// <exception cref="InvalidDataException">The file has no patch of one of the names.</exception>
    public RoomLayout Patched(IEnumerable<string> patches)
    {
        string[] laid = [.. patches];
        return laid.Length == 0 ? this : With(laid.SelectMany(name =>
        {
            TerrainPatchData patch = _rest.Patches?.GetValueOrDefault(name) ?? throw new InvalidDataException($"The layout has no patch \"{name}\".");
            return patch.Rows.SelectMany((letters, row) => letters.Select((letter, column) =>
                (new Vector2I(patch.Column + column, patch.Row + row), Tile.Of(_rest.Tiles[letter.ToString()]))));
        }));
    }

    /// <summary>A layout of the tiles given, those of blocks of several that are not whole each by itself.</summary>
    private static RoomLayout Settled(TerrainLayoutData rest, int columns, int rows, Tile[] tiles, IReadOnlyList<string> order, IReadOnlyList<string>? letters)
    {
        var room = new Rect2I(0, 0, columns, rows);
        return new RoomLayout(rest, columns, rows, [.. Stamp.Places(room).Select(at =>
            BlockPart.Settled(tiles[at.Y * columns + at.X], at, place => room.HasPoint(place) ? tiles[place.Y * columns + place.X] : null))], order, letters);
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

        return Settled(_rest, columns, rows, tiles, _order, null);
    }

    /// <summary>The names of the patches of its tiles its file gives, which things of its room lay.</summary>
    public IReadOnlyList<string> PatchNames => [.. (_rest.Patches?.Keys ?? Enumerable.Empty<string>()).Order(StringComparer.Ordinal)];

    /// <summary>The layout drawn with another set of graphics.</summary>
    public RoomLayout DrawnWith(string graphics) => new(
        new TerrainLayoutData { TileSize = _rest.TileSize, Tiles = _rest.Tiles, Patches = _rest.Patches, Backdrop = _rest.Backdrop, Halfway = _rest.Halfway, Graphics = graphics },
        Columns, Rows, _tiles, _order, _letters);
}
