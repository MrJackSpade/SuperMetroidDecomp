using System.Collections.Concurrent;
using Engine.Shared;
using Engine.Values;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>A way a tile, or a block of tiles, is turned by one press of a button.</summary>
internal enum Spin
{
    /// <summary>Left for right.</summary>
    Across,

    /// <summary>Top for bottom.</summary>
    Down,

    /// <summary>A quarter clockwise.</summary>
    Quarter,
}

/// <summary>
/// One tile of a room as its layout writes it (<see cref="TileData"/>): its picture, how that is turned, and how it behaves. The same
/// tile is always the same object, so that tiles are told apart by what they are. Never changed once made.
/// </summary>
internal sealed class Tile
{
    /// <summary>Every tile made so far, by what it is written as.</summary>
    private static readonly ConcurrentDictionary<string, Tile> Known = new(StringComparer.Ordinal);

    /// <summary>The width and height of a tile, in pixels.</summary>
    public const int Size = 16;

    /// <summary>A tile of what a layout writes.</summary>
    private Tile(TileData data, string key, BlockPart? part = null) => (Data, Key, Part) = (data, key, part);

    /// <summary>What a layout writes of it by itself, which nothing changes.</summary>
    public TileData Data { get; }

    /// <summary>What tells it from every other: it as JSON, and for a tile of a block of several, which of the block's it is before that.</summary>
    public string Key { get; }

    /// <summary>Which tile of a block of several it is; null for one of none.</summary>
    public BlockPart? Part { get; }

    /// <summary>The tile as a layout writes it where the whole of its block is about it.</summary>
    public Tile Written => Part?.Written ?? this;

    /// <summary>The tile as one of no block of several.</summary>
    public Tile Alone => Part is null ? this : Of(Data);

    /// <summary>Open space that shows nothing.</summary>
    public static Tile Empty { get; } = Of(new TileData { Kind = TileKind.Empty });

    /// <summary>The tile <paramref name="data"/> writes.</summary>
    public static Tile Of(TileData data)
    {
        string key = data.Serialize();
        return Known.GetOrAdd(key, static (written, made) => new Tile(made, written), data);
    }

    /// <summary>The tile that is <paramref name="part"/> of a block of several.</summary>
    public static Tile Of(BlockPart part) =>
        Known.GetOrAdd($"{part.Block} {part.Columns}x{part.Rows} {part.At} {part.Written.Key}", static (key, made) => new Tile(made.Alone(), key, made), part);

    /// <summary>The tile with <paramref name="change"/> made to a copy of what is written of it, and so one of no block of several.</summary>
    public Tile With(Action<TileData> change)
    {
        var copy = new TileData();
        copy.Deserialize(Alone.Key);
        change(copy);
        return Of(copy);
    }

    /// <summary>The picture it shows, or the first of those it steps through; empty for none.</summary>
    public string Picture => Data.Picture is { Length: > 0 } one ? one : Data.Pictures is { Count: > 0 } many ? many[0] : "";

    /// <summary>How its picture is turned, as its layout writes it.</summary>
    public int Turn => Data.Turn ?? 0;

    /// <summary>Whether nothing passes through it, slopes left aside.</summary>
    public bool IsSolid => Data.Kind is TileKind.Solid or TileKind.Block;

    /// <summary>The number that says how a picture turned as <paramref name="turn"/> says is turned once spun again.</summary>
    public static int Spun(int turn, Spin spin) => spin switch
    {
        Spin.Across => turn ^ 1,
        Spin.Down => turn ^ 2,
        // A quarter clockwise swaps the axes and then left for right: a flip across becomes one down, and one down one across.
        _ => ((turn ^ 4) & 4) | ((turn & 1) << 1) | (((turn >> 1) & 1) ^ 1),
    };

    /// <summary>
    /// The tile spun, its ground with its picture; null for a slope whose ground cannot be told once it is turned a quarter, as one that
    /// is neither open nor solid along a whole side.
    /// </summary>
    public Tile? Spun(Spin spin)
    {
        int[]? solid = Data.Solid is { } columns ? [.. columns] : null;
        SlopeAnchor? from = Data.From;
        if (solid is not null)
        {
            switch (spin)
            {
                case Spin.Across:
                    Array.Reverse(solid);
                    break;
                case Spin.Down:
                    from = from == SlopeAnchor.Top ? null : SlopeAnchor.Top;
                    break;
                default:
                    if (Quarter(solid, from == SlopeAnchor.Top) is not { } turned)
                        return null;
                    (solid, from) = (turned.Solid, turned.FromTop ? SlopeAnchor.Top : null);
                    break;
            }
        }

        return With(data =>
        {
            // A block's own picture cut from a larger one is the same whichever way the block lies.
            if (data.Picture?.StartsWith(Engine.Content.PictureNames.LaidFolder, StringComparison.Ordinal) != true && Picture.Length > 0)
                data.Turn = Spun(Turn, spin) is var turn and not 0 ? turn : null;
            if (solid is not null)
                (data.Solid, data.From) = ([.. solid], from);
        });
    }

    /// <summary>A slope's columns once it is turned a quarter clockwise; null where they are no longer columns from one edge.</summary>
    private static (int[] Solid, bool FromTop)? Quarter(int[] columns, bool fromTop)
    {
        var filled = new bool[Size, Size];
        for (int x = 0; x < Size; x++)
        {
            for (int y = 0; y < Size; y++)
            {
                if (fromTop ? y < columns[x] : y >= Size - columns[x])
                    filled[Size - 1 - y, x] = true;
            }
        }

        foreach (bool top in new[] { false, true })
        {
            var made = new int[Size];
            bool whole = true;
            for (int x = 0; x < Size && whole; x++)
            {
                int count = Enumerable.Range(0, Size).Count(y => filled[x, y]);
                whole = Enumerable.Range(0, Size).All(y => filled[x, y] == (top ? y < count : y >= Size - count));
                made[x] = count;
            }

            if (whole)
                return (made, top);
        }

        return null;
    }
}
