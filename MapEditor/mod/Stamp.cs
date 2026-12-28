using System.Collections.Immutable;
using Engine.Shared;
using Godot;

namespace MapEditor;

/// <summary>
/// Tiles in a block, as a brush paints them and a selection is turned: one tile, or as many as were copied. A place with none leaves what
/// it is painted over as it is.
/// </summary>
internal sealed record Stamp(int Columns, int Rows, ImmutableDictionary<Vector2I, Tile> Tiles)
{
    /// <summary>A brush of one tile.</summary>
    public static Stamp Of(Tile tile) => new(1, 1, ImmutableDictionary<Vector2I, Tile>.Empty.Add(Vector2I.Zero, tile.Alone));

    /// <summary>The tiles of a part of a room, those of a block of several that lies partly in it each by itself.</summary>
    public static Stamp Cut(RoomLayout from, Rect2I area) => new(area.Size.X, area.Size.Y,
        Places(area).ToImmutableDictionary(at => at - area.Position, at => BlockPart.Settled(from[at.X, at.Y], at, place => area.HasPoint(place) ? from[place.X, place.Y] : null)));

    /// <summary>Its one tile; null for a brush of several.</summary>
    public Tile? Single => Tiles.Count == 1 && Columns * Rows == 1 ? Tiles.Values.First() : null;

    /// <summary>Every place of an area, row by row.</summary>
    public static IEnumerable<Vector2I> Places(Rect2I area) =>
        from y in Enumerable.Range(area.Position.Y, area.Size.Y)
        from x in Enumerable.Range(area.Position.X, area.Size.X)
        select new Vector2I(x, y);

    /// <summary>What it changes, painted with its corner at a place.</summary>
    public IEnumerable<(Vector2I At, Tile Tile)> At(Vector2I corner) => Tiles.Select(each => (corner + each.Key, each.Value));

    /// <summary>What it changes, repeated to fill an area from its corner.</summary>
    public IEnumerable<(Vector2I At, Tile Tile)> Filling(Rect2I area)
    {
        foreach (Vector2I at in Places(area))
        {
            Vector2I from = at - area.Position;
            if (Tiles.TryGetValue(new Vector2I(from.X % Columns, from.Y % Rows), out Tile? tile))
                yield return (at, tile);
        }
    }

    /// <summary>It with every tile made what <paramref name="change"/> makes of it.</summary>
    public Stamp Each(Func<Tile, Tile> change) => this with { Tiles = Tiles.ToImmutableDictionary(each => each.Key, each => change(each.Value)) };

    /// <summary>It spun as one block, each tile moved and turned with it; null where one of its slopes cannot be.</summary>
    public Stamp? Spun(Spin spin)
    {
        Vector2I To(Vector2I at) => spin switch
        {
            Spin.Across => new(Columns - 1 - at.X, at.Y),
            Spin.Down => new(at.X, Rows - 1 - at.Y),
            _ => new(Rows - 1 - at.Y, at.X),
        };

        var tiles = ImmutableDictionary.CreateBuilder<Vector2I, Tile>();
        foreach ((Vector2I at, Tile tile) in Tiles)
        {
            if (tile.Written.Spun(spin) is not { } spun)
                return null;
            tiles[To(at)] = spun;
        }

        // A block of several tiles is said by the one at its top left, which is another of its tiles once it is spun.
        foreach ((Vector2I at, Tile first) in Tiles.Where(each => each.Value.Part?.At == Vector2I.Zero))
        {
            (_, int wide, int tall, _, Tile lead) = first.Part!;
            Vector2I[] parts = [.. Places(new Rect2I(at, new Vector2I(wide, tall))).Select(To)];
            var corner = new Vector2I(parts.Min(part => part.X), parts.Min(part => part.Y));
            foreach (Vector2I part in parts)
            {
                bool leads = part == corner;
                tiles[part] = tiles[part].With(data =>
                {
                    data.Kind = leads ? TileKind.Block : TileKind.Empty;
                    data.Block = leads ? lead.Data.Block : null;
                    data.Width = leads ? (spin == Spin.Quarter ? tall : wide) is var width and not 1 ? width : null : null;
                    data.Height = leads ? (spin == Spin.Quarter ? wide : tall) is var height and not 1 ? height : null : null;
                    data.Continues = leads ? null : [corner.X - part.X, corner.Y - part.Y];
                });
            }

            foreach ((Vector2I part, Tile tile) in BlockPart.Apart(corner, place => tiles[place]).ToArray())
                tiles[part] = tile;
        }

        return new Stamp(spin == Spin.Quarter ? Rows : Columns, spin == Spin.Quarter ? Columns : Rows, tiles.ToImmutable());
    }
}
