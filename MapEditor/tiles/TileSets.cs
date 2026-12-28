using System.Runtime.CompilerServices;
using Engine.Content;
using Engine.Shared;
using Engine.Values;
using Engine.World;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>
/// The tiles a brush may be given: for each set of graphics, every picture the game's rooms of that set are drawn with, with the ground it
/// has there most often, so that a slope's picture paints a slope of its own shape; and each kind of block.
/// </summary>
internal sealed class TileSets
{
    /// <summary>The sets of a mod's game, worked out once.</summary>
    private static readonly ConditionalWeakTable<ContentLibrary, TileSets> Made = [];

    /// <summary>The mod whose game's rooms they are read from.</summary>
    private readonly ModProject _project;

    /// <summary>The layouts of the game's rooms, by the set of graphics each is drawn with.</summary>
    private readonly ILookup<string, RoomLayout> _layouts;

    /// <summary>The pictures of each set asked for so far.</summary>
    private readonly Dictionary<string, IReadOnlyList<Tile>> _pictures = new(StringComparer.Ordinal);

    /// <summary>What a slope of each shape is beside its shape, as the game has it: how much of a run along it gets through, how it holds, and its steps.</summary>
    private readonly Dictionary<string, TileData> _slopes = new(StringComparer.Ordinal);

    /// <summary>Reads the layouts of the game's rooms.</summary>
    private TileSets(ModProject project)
    {
        _project = project;
        string[] paths = [.. project.Game.Rooms.SelectMany(room => ModProject.LayoutsOf(project.Beneath(room)!)).Distinct()];
        RoomLayout[] read = [.. paths.AsParallel().AsOrdered().Select(path => RoomLayout.Read(project.Game.Read(path, static text => text)))];
        _layouts = read.ToLookup(layout => layout.Graphics, StringComparer.Ordinal);
        foreach (IGrouping<string, Tile> shape in read.SelectMany(TilesOf).Where(tile => tile.Data.Kind == TileKind.Slope).GroupBy(tile => ShapeOf(tile.Data)))
            _slopes[shape.Key] = shape.GroupBy(tile => (tile.Data.Share, tile.Data.Holds, tile.Data.Step)).MaxBy(each => each.Count())!.First().Data;
    }

    /// <summary>The sets of a mod's game.</summary>
    public static TileSets Of(ModProject project) => Made.GetValue(project.Game, _ => new TileSets(project));

    /// <summary>The names of the sets of graphics, in order.</summary>
    public IReadOnlyList<string> Graphics => [.. _layouts.Select(set => set.Key).Where(name => name.Length > 0).Order(StringComparer.Ordinal)];

    /// <summary>The layouts drawn with a set.</summary>
    public IEnumerable<RoomLayout> LayoutsIn(string graphics) => _layouts[graphics];

    /// <summary>Every tile of a layout.</summary>
    private static IEnumerable<Tile> TilesOf(RoomLayout layout) => Stamp.Places(new Rect2I(0, 0, layout.Columns, layout.Rows)).Select(at => layout[at.X, at.Y]);

    /// <summary>A slope's shape, in words that tell it from every other.</summary>
    private static string ShapeOf(TileData slope) => $"{slope.From}:{string.Join(',', slope.Solid ?? [])}";

    /// <summary>
    /// The pictures of a set, each as a tile with its picture the way it is drawn, those its rooms show the most of first within each kind
    /// of ground: solid, slopes, and what is open.
    /// </summary>
    public IReadOnlyList<Tile> PicturesOf(string graphics)
    {
        if (_pictures.TryGetValue(graphics, out IReadOnlyList<Tile>? known))
            return known;
        var counts = new Dictionary<string, Dictionary<Tile, int>>(StringComparer.Ordinal);
        foreach (IGrouping<Tile, Tile> used in _layouts[graphics].SelectMany(TilesOf).Where(tile => tile.Picture.Length > 0).GroupBy(tile => tile))
        {
            if (Unturned(Plain(used.Key)) is not { } tile)
                continue;
            if (!counts.TryGetValue(tile.Picture, out Dictionary<Tile, int>? of))
                counts[tile.Picture] = of = [];
            of[tile] = of.GetValueOrDefault(tile) + used.Count();
        }

        return _pictures[graphics] = [.. counts.Values.Select(of => (Tile: of.MaxBy(each => each.Value).Key, Count: of.Values.Sum()))
            .OrderBy(each => IsBlank(each.Tile, graphics)).ThenBy(each => each.Tile.Data.Kind switch { TileKind.Solid => 0, TileKind.Slope => 1, _ => 2 }).ThenByDescending(each => each.Count).Select(each => each.Tile)];
    }

    /// <summary>A tile as its picture's own ground, a block's being solid: what hides in it is not its picture's.</summary>
    private static Tile Plain(Tile tile) => tile.With(data =>
    {
        if (data.Kind == TileKind.Block)
            data.Kind = TileKind.Solid;
        (data.Block, data.Width, data.Height, data.Continues, data.Seen) = (null, null, null, null, null);
    });

    /// <summary>The tile spun until its picture lies as it is drawn; null where its slope cannot be.</summary>
    private Tile? Unturned(Tile tile)
    {
        Tile? at = tile;
        if ((at.Turn & 4) != 0)
            at = Spun(at, Spin.Quarter);
        if (at is not null && (at.Turn & 1) != 0)
            at = at.Spun(Spin.Across);
        if (at is not null && (at.Turn & 2) != 0)
            at = at.Spun(Spin.Down);
        return at;
    }

    /// <summary>A tile spun, a slope turned a quarter being as steep a one of the game's is beside its shape.</summary>
    public Tile? Spun(Tile tile, Spin spin)
    {
        Tile? spun = tile.Spun(spin);
        return spin == Spin.Quarter && spun?.Data.Kind == TileKind.Slope ? AsTheGameHas(spun) : spun;
    }

    /// <summary>A slope with all beside its shape as the game's slopes of that shape have it; as it was where the game has none.</summary>
    public Tile AsTheGameHas(Tile slope) => _slopes.TryGetValue(ShapeOf(slope.Data), out TileData? known)
        ? slope.With(data => (data.Share, data.Holds, data.Step) = (known.Share, known.Holds, known.Step)) : slope;

    /// <summary>Whether a tile's picture is nearly all one colour, as the black within rock is: it is not what a set is known by.</summary>
    private bool IsBlank(Tile tile, string graphics) => _project.Content.DrawnWith(graphics).Palette(tile.Picture).Count < 5;

    /// <summary>The tile a new room of a set is walled with: the one of rock its rooms show the most of.</summary>
    public Tile WallOf(string graphics) => _layouts[graphics].SelectMany(TilesOf).Where(tile => tile.Data.Kind == TileKind.Solid && tile.Picture.Length > 0 && !IsBlank(tile, graphics))
        .GroupBy(tile => tile).MaxBy(each => each.Count())?.Key ?? CustomTile.Solid;

    /// <summary>
    /// The blocks a brush may be given, each as large as it is and showing the picture it has once it is known: every kind there is but
    /// those a room's sand and conveyors are made of, which have no picture of their own.
    /// </summary>
    public IReadOnlyList<(string Block, Stamp Stamp)> Blocks()
    {
        var made = new List<(string, Stamp)>();
        foreach (string name in _project.Content.DataNamesIn("blocks"))
        {
            string file = $"blocks/{name}.json";
            BlockPicturesData? pictures = _project.Content.Data<BlockTypeData>(file).Pictures;
            if (pictures?.IntactWhole is { } whole)
            {
                made.Add((file, StampOf(file, whole.Across, whole.Down, at => PictureNames.Piece(whole.Picture, new Rect2I(at * whole.TileSize, whole.TileSize, whole.TileSize)))));
                continue;
            }

            (int across, int down) = SizeOf(name);
            if (pictures?.IntactParts is { } parts)
                made.Add((file, StampOf(file, across, down, at => parts[at.Y * across + at.X])));
            else if ((pictures?.Intact ?? MostShown(file)) is { } picture)
                made.Add((file, StampOf(file, across, down, _ => picture)));
        }

        return made;
    }

    /// <summary>The picture the game's rooms show most often on a block with none of its own; null where they show none.</summary>
    private string? MostShown(string block) => _layouts.SelectMany(set => set).SelectMany(TilesOf).Where(tile => tile.Written.Data.Block == block && tile.Picture.Length > 0)
        .GroupBy(tile => tile.Picture).MaxBy(each => each.Count())?.Key;

    /// <summary>How many tiles a block is across and down, as its file's name ends in saying.</summary>
    public static (int Across, int Down) SizeOf(string block)
    {
        string name = Path.GetFileNameWithoutExtension(block);
        return name.Length > 3 && name[^2] == 'x' && char.IsAsciiDigit(name[^1]) && char.IsAsciiDigit(name[^3]) ? (name[^3] - '0', name[^1] - '0') : (1, 1);
    }

    /// <summary>A block as a brush paints it. A layout has its first tile say what it is, and the others that they go on from it.</summary>
    private static Stamp StampOf(string block, int across, int down, Func<Vector2I, string> pictureAt)
    {
        var tiles = System.Collections.Immutable.ImmutableDictionary.CreateBuilder<Vector2I, Tile>();
        foreach (Vector2I at in Stamp.Places(new Rect2I(0, 0, across, down)))
        {
            tiles.Add(at, Tile.Of(at == Vector2I.Zero
                ? new TileData { Kind = TileKind.Block, Block = block, Picture = pictureAt(at), Width = across > 1 ? across : null, Height = down > 1 ? down : null }
                : new TileData { Kind = TileKind.Empty, Picture = pictureAt(at), Continues = [-at.X, -at.Y] }));
        }

        return new Stamp(across, down, across * down == 1 ? tiles.ToImmutable() : System.Collections.Immutable.ImmutableDictionary.CreateRange(BlockPart.Apart(Vector2I.Zero, at => tiles[at]).Select(each => KeyValuePair.Create(each.At, each.Tile))));
    }

    /// <summary>The ways a tile may behave: open, solid, a slope, and each block of one tile by its file.</summary>
    public IReadOnlyList<string> Behaviours => ["open", "solid", "slope", .. _project.Content.DataNamesIn("blocks").Where(name => SizeOf(name) == (1, 1)).Select(name => $"blocks/{name}.json")];

    /// <summary>How a tile behaves, as <see cref="Behaviours"/> says it.</summary>
    public static string BehaviourOf(Tile tile) => tile.Data.Kind switch
    {
        TileKind.Empty => "open",
        TileKind.Solid => "solid",
        TileKind.Slope => "slope",
        _ => tile.Data.Block ?? "solid",
    };

    /// <summary>The tile behaving another way, its picture as it was: as a slope it has the shape its picture has in the game, or else a plain one.</summary>
    public Tile Behaving(Tile tile, string behaviour, string graphics)
    {
        if (tile.Part is not null && BehaviourOf(tile) == behaviour)
            return tile;
        Tile plain = tile.With(data =>
        {
            (data.Block, data.Width, data.Height, data.Continues, data.Solid, data.From, data.Share, data.Holds, data.Step) = (null, null, null, null, null, null, null, null, null);
            data.Kind = behaviour switch { "open" => TileKind.Empty, "solid" => TileKind.Solid, "slope" => TileKind.Slope, _ => TileKind.Block };
            if (data.Kind == TileKind.Block)
                data.Block = behaviour;
        });
        if (behaviour != "slope")
            return plain;
        Tile? shape = PicturesOf(graphics).FirstOrDefault(known => known.Picture == tile.Picture && known.Data.Kind == TileKind.Slope);
        if (shape is not null && (tile.Turn & 4) != 0)
            shape = Spun(shape, Spin.Quarter);
        // What a quarter leaves of the turn is flips, which each slope can be made by.
        while (shape is not null && ((shape.Turn ^ tile.Turn) & 3) is var left and not 0)
            shape = shape.Spun((left & 1) != 0 ? Spin.Across : Spin.Down);
        List<int> solid = [.. shape?.Data.Solid ?? Enumerable.Range(1, Tile.Size)];
        return AsTheGameHas(plain.With(data => (data.Solid, data.From) = (solid, shape?.Data.From)));
    }
}
