using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A room's tile grid. It owns every tile's collision, the state of every block, and the drawing of its tiles. The
/// layout is an asset the room names; a room scene never stores its tiles. Terrain does not know the player, enemies
/// or weapons: it is told a rectangle touched it or a hit landed on it, and answers from its tiles' and blocks' rules.
/// </summary>
[Tool]
public partial class Terrain : Node2D, ITerrainShape, Ui.IRecoloured
{
    /// <summary>The colours of its tiles' pictures shown as others, made the first time any is asked for.</summary>
    private Ui.Recolouring? _recolouring;

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<ColourSwap> swaps) => (_recolouring ??= new Ui.Recolouring(this)).Recolour(source, swaps);

    /// <inheritdoc/>
    public bool ShowsPicturesIn(string place)
    {
        if (_content is not { } content)
            return false;
        if (!_showsPicturesIn.TryGetValue(place, out bool shows))
        {
            shows = _tiles.Any(row => row.Any(tile => tile.Picture.Length > 0 && Ui.Recolouring.LiesIn(content.Named(tile.Picture), place)));
            _showsPicturesIn[place] = shows;
        }

        return shows;
    }

    /// <summary>Whether the tiles in place show a picture from each place asked about since they last changed.</summary>
    private readonly Dictionary<string, bool> _showsPicturesIn = new(StringComparer.Ordinal);

    /// <summary>The layout's data file, as a path within the assets tree.</summary>
    [Export(PropertyHint.File)]
    public string LayoutFile { get; set; } = "";

    /// <summary>
    /// How far the terrain is shown from where it is, in pixels: a wall that rattles is shown shifted while it does.
    /// It changes nothing about where the terrain is.
    /// </summary>
    public Vector2I ShownShift
    {
        get => new((int)Position.X - _thrown.X, (int)Position.Y - _thrown.Y);
        set => Position = value + _thrown;
    }

    private Vector2I _thrown;

    /// <summary>
    /// How far a shake of the room throws the terrain this update, beyond where it is shown at rest
    /// (<see cref="ShownShift"/>, which it leaves as it is). The room says, each time it shows itself.
    /// </summary>
    internal Vector2I Thrown
    {
        get => _thrown;
        set
        {
            Vector2I rest = ShownShift;
            _thrown = value;
            Position = rest + value;
        }
    }

    /// <summary>The loaded layout.</summary>
    private TerrainLayout? _layout;

    /// <summary>How many updates the terrain has been stepped, and whether any of its tiles steps through pictures.</summary>
    private long _updates;
    private bool _hasMovingTiles;

    /// <summary>The tiles in place right now, by row then column: the layout's, with any patches applied.</summary>
    private TileDefinition[][] _tiles = [];

    /// <summary>The block covering each tile, by row then column; null where there is none.</summary>
    private Block?[][] _blockAt = [];

    /// <summary>The sounds of the blocks that have broken and not yet been asked for: one for each block, in the order they broke.</summary>
    private readonly List<string> _breakSounds = [];
    private readonly List<string> _brokenFacts = [];

    /// <summary>The tiles a revealing ability sees, by row and column, with how many more updates each is shown as seen.</summary>
    private readonly Dictionary<(int Row, int Column), int> _seenTiles = [];

    /// <summary>Every block, in reading order of its top-left tile.</summary>
    private readonly List<Block> _blocks = [];

    /// <summary>
    /// The reactions a read halfway through a tile has set off (<see cref="TakeHitHalfway"/>), each a block of its own
    /// that lives out its reaction holding a room object place, and is gone as it ends.
    /// </summary>
    private readonly List<Block> _halfwayReactions = [];

    /// <summary>The block types loaded so far, by data file.</summary>
    private readonly Dictionary<string, BlockType> _blockTypes = new(StringComparer.Ordinal);

    /// <summary>The tiles each applied patch replaced, by patch name, for taking it back.</summary>
    private readonly Dictionary<string, TileDefinition[][]> _replacedBy = new(StringComparer.Ordinal);

    /// <summary>Where the layout came from, for loading block types and pictures.</summary>
    private ContentLibrary? _content;

    /// <summary>The pictures its tiles show, packed together so that its passes over them draw in a few draw calls; made as its layout loads.</summary>
    private TileAtlas? _atlas;

    /// <summary>
    /// What each tile showed when its pieces were last drawn: its picture, whether it lay in the wall's layer, and whether
    /// it cast a shadow, by row and column; how a change finds the pieces it touches (<see cref="ChangedPieces"/>).
    /// </summary>
    private string[][] _drawnPicture = [];
    private bool[][] _drawnInWall = [];
    private bool[][] _drawnCasting = [];

    /// <summary>
    /// Raised when what some tiles show has changed, with the pieces they lie in (<see cref="TileChunks"/>, by row and
    /// column of pieces), or null when every piece is to be drawn again.
    /// </summary>
    internal event Action<IReadOnlyCollection<Vector2I>?>? PiecesChanged;

    /// <summary>Whether it has a layout loaded, and so tiles to draw.</summary>
    internal bool HasLayout => _layout is not null;

    /// <summary>The loaded layout.</summary>
    /// <exception cref="InvalidOperationException">No layout has been loaded.</exception>
    private TerrainLayout Layout => _layout ?? throw new InvalidOperationException("The terrain has no layout loaded.");

    /// <summary>The name of the set of graphics the layout is drawn with; empty when the layout names none.</summary>
    public string Graphics => Layout.Graphics;

    /// <summary>The width and height of a tile, in pixels.</summary>
    public int TileSize => Layout.TileSize;

    /// <summary>The room's width, in pixels.</summary>
    public int WidthInPixels => Layout.Columns * Layout.TileSize;

    /// <summary>The room's height, in pixels.</summary>
    public int HeightInPixels => Layout.Rows * Layout.TileSize;

    /// <summary>Every block, in reading order.</summary>
    public IReadOnlyList<Block> Blocks => _blocks;

    /// <summary>Loads the layout this terrain names and puts every tile and block in its starting state.</summary>
    public void Load(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (LayoutFile.Length == 0)
            throw new InvalidOperationException($"The terrain \"{Name}\" names no layout file.");
        _layout = TerrainLayout.Read(content.ReadData(LayoutFile));
        // A picture of rock is one the room shows mostly on its solid tiles: a false wall is a few open tiles showing
        // the walls' pictures. A picture the room shows mostly in the open is the open's (the plain black every tile of
        // Ceres Ridley's room shows, the room itself drawn by its floor and backdrop), not rock, wherever it lies.
        _rockPictures = [.. _layout.Tiles.SelectMany(row => row)
            .Concat(_layout.Patches.Values.SelectMany(patch => patch.Tiles.SelectMany(row => row)))
            .Where(tile => tile.Picture.Length > 0 && tile.Kind is TileKind.Solid or TileKind.Empty)
            .GroupBy(tile => tile.Picture)
            .Where(shown => shown.Count(tile => tile.Kind == TileKind.Solid) > shown.Count(tile => tile.Kind == TileKind.Empty))
            .Select(shown => shown.Key)];

        // A block type shared by every set of graphics names its pictures with the set left out: the layout's is put in.
        _content = content.DrawnWith(_layout.Graphics);
        _atlas = new TileAtlas(_content, _layout.TileSize);
        _drawnPicture = [];
        ShowCells();
        _seenTiles.Clear();
        _updates = 0;
        _tiles = _layout.Tiles.Select(row => row.ToArray()).ToArray();
        _replacedBy.Clear();
        _blocks.Clear();
        _halfwayReactions.Clear();
        ShowTilesInPlace();
    }

    /// <summary>Puts a named patch of the layout in place. Applying one already applied changes nothing.</summary>
    /// <exception cref="ArgumentException">The layout has no patch of that name.</exception>
    public void ApplyPatch(string name)
    {
        TerrainPatch patch = PatchNamed(name);
        if (_replacedBy.ContainsKey(name))
            return;
        var replaced = new TileDefinition[patch.Tiles.Length][];
        for (int row = 0; row < patch.Tiles.Length; row++)
        {
            replaced[row] = new TileDefinition[patch.Tiles[row].Length];
            for (int column = 0; column < patch.Tiles[row].Length; column++)
            {
                replaced[row][column] = _tiles[patch.Row + row][patch.Column + column];
                _tiles[patch.Row + row][patch.Column + column] = patch.Tiles[row][column];
            }
        }

        _replacedBy[name] = replaced;
        ShowTilesInPlace();
    }

    /// <summary>Takes a named patch back, restoring the tiles it replaced. Taking back one not applied changes nothing.</summary>
    public void RevertPatch(string name)
    {
        TerrainPatch patch = PatchNamed(name);
        if (!_replacedBy.Remove(name, out TileDefinition[][]? replaced))
            return;
        for (int row = 0; row < replaced.Length; row++)
        {
            for (int column = 0; column < replaced[row].Length; column++)
                _tiles[patch.Row + row][patch.Column + column] = replaced[row][column];
        }

        ShowTilesInPlace();
    }

    /// <summary>
    /// Takes up the tiles in place after they changed, by the layout loading or a patch coming or going: their
    /// blocks, whether any of them steps through pictures, and where their pictures come from.
    /// </summary>
    private void ShowTilesInPlace()
    {
        _continuedBy = null;
        _hasMovingTiles = _tiles.Any(row => row.Any(tile => tile.Frames.Count > 0));
        _showsPicturesIn.Clear();
        RebuildBlocks();
        PackPictures();
        Redraw();
    }

    /// <summary>
    /// Packs into its atlas every picture its tiles can show as they are and as its patches would have them: each
    /// tile's picture, every frame of one that steps through pictures, and the one it shows when seen through, and the
    /// part of each drawn in front; and what its blocks show now. A picture a block shows later is packed as it is first
    /// shown.
    /// </summary>
    private void PackPictures()
    {
        if (_atlas is null || _content is null)
            return;
        var pictures = new HashSet<string>(StringComparer.Ordinal);
        IEnumerable<TileDefinition> tiles = _tiles.SelectMany(row => row)
            .Concat(Layout.Patches.Values.SelectMany(patch => patch.Tiles.SelectMany(row => row)));
        foreach (TileDefinition tile in tiles)
        {
            pictures.Add(tile.Picture);
            pictures.UnionWith(tile.Frames);
            if (tile.SeenPicture is { } seen)
                pictures.Add(seen);
        }

        for (int row = 0; row < _tiles.Length; row++)
        {
            for (int column = 0; column < _tiles[row].Length; column++)
                pictures.Add(PictureShownAt(row, column));
        }

        pictures.Remove("");
        var fronts = pictures.Select(_content.FrontOf).OfType<string>().ToList();
        _atlas.Pack(pictures.Concat(fronts));
    }

    /// <summary>Whether the layout has a patch of a name.</summary>
    public bool HasPatch(string name) => Layout.Patches.ContainsKey(name);

    /// <summary>The layout's patches by name, for play begun in a room under way, which applies those it finds applied.</summary>
    internal IReadOnlyDictionary<string, TerrainPatch> Patches => Layout.Patches;

    /// <summary>Whether a named patch is in place.</summary>
    public bool IsPatchApplied(string name) => _replacedBy.ContainsKey(name);

    /// <summary>
    /// Whether a body could pass through the tile at <paramref name="column"/> and <paramref name="row"/>: open space, a
    /// slope, or a block that is not solid now or gives way when stood on. A tile past the terrain's edges is not.
    /// </summary>
    public bool IsPassable(int column, int row)
    {
        if (row < 0 || column < 0 || row >= _tiles.Length || column >= _tiles[row].Length)
            return false;
        if (_blockAt[row][column] is { } block)
            return !block.IsSolid || block.Type.BreaksWhenStoodOn;
        return _tiles[row][column].Kind != TileKind.Solid;
    }

    /// <inheritdoc/>
    public bool IsSolidIn(PixelRect rect, SlopeTreatment slopes)
    {
        if (rect.IsEmpty)
            return false;
        if (rect.Left < 0 || rect.Top < 0 || rect.Right > WidthInPixels || rect.Bottom > HeightInPixels)
            return true;

        int size = TileSize;
        for (int row = rect.Top / size; row <= (rect.Bottom - 1) / size; row++)
        {
            for (int column = rect.Left / size; column <= (rect.Right - 1) / size; column++)
            {
                // A tile a block covers is as solid as the block, whatever it is itself: a block of several tiles
                // covers tiles that are laid as open space.
                if (_blockAt[row][column] is { } block)
                {
                    if (Stands(block))
                        return true;
                    continue;
                }

                TileDefinition tile = _tiles[row][column];
                switch (tile.Kind)
                {
                    case TileKind.Empty:
                    case TileKind.Block:
                        break;
                    case TileKind.Solid:
                        return true;
                    case TileKind.Slope:
                        if (SlopeStops(tile, column, row, rect, slopes))
                            return true;
                        break;
                    default:
                        throw new InvalidOperationException($"Undefined tile kind {tile.Kind}.");
                }
            }
        }

        return false;
    }

    /// <inheritdoc/>
    public EdgeStop StopsEdge(PixelRect edge, int across, int down, SlopeTreatment slopes, bool fromRight = false)
    {
        if (edge.IsEmpty)
            return EdgeStop.None;
        int size = TileSize;
        if (down != 0)
        {
            int y = edge.Top, row = TileOf(y, size), top = row * size;
            int middle = edge.Left + edge.Width / 2;
            int firstColumn = TileOf(edge.Left, size), lastColumn = TileOf(edge.Right - 1, size);
            for (int offset = 0; offset <= lastColumn - firstColumn; offset++)
            {
                int column = fromRight ? lastColumn - offset : firstColumn + offset;
                int left = column * size;
                var tile = new PixelRect(left, top, size, size);
                SlopeShape? slope = SlopeOrSolidAt(row, column, out bool solid);
                if (solid)
                    return new EdgeStop(true, down > 0 ? y - top + 1 : top + size - y, false) { Tile = tile };
                if (slope is null || slopes == SlopeTreatment.Ignore || (slope.HoldsMiddle && slopes == SlopeTreatment.IgnoreMiddleHeld))
                    continue;
                if (slope.HoldsMiddle && slopes == SlopeTreatment.ClimbUnderMiddle)
                {
                    // Only the body's middle column meets such a slope; a floor stops only a move down and a ceiling
                    // only a move up, and each stops a move that would end resting exactly against it as well.
                    if (TileOf(middle, size) != column)
                        continue;
                    int solidPixels = slope.SolidAt(middle - left);
                    if (down > 0 && !slope.FromTop && y >= top + size - solidPixels - 1)
                        return new EdgeStop(true, y - (top + size - solidPixels - 1), true) { Tile = tile };
                    // A ceiling's stop says how far back its surface lies, for a mover that rests against it.
                    if (down < 0 && slope.FromTop && y <= top + solidPixels)
                        return new EdgeStop(true, top + solidPixels - y, true) { Tile = tile };
                    continue;
                }

                int first = Math.Max(edge.Left, left) - left, end = Math.Min(edge.Right, left + size) - left;
                if (slope.IsSolidIn(first, end, y - top, y - top + 1))
                {
                    // A shape cut in steps stops the move at the start of the step it would have ended in, and a move
                    // down onto it leaves the body held as sloped ground holds it.
                    int back = slope.Step > 1 ? BackToStep(slope.Step, y - top, down) : BackOutOf(slope, first, end, y - top, y - top + 1, 0, down);
                    return new EdgeStop(true, back, false)
                    {
                        Tile = tile, PutsOnSlope = down > 0 && slope.Step > 1, BackToTile = down > 0 ? y - top + 1 : top + size - y,
                    };
                }
            }

            return EdgeStop.None;
        }

        int x = edge.Left, tileColumn = TileOf(x, size), tileLeft = tileColumn * size;
        for (int row = TileOf(edge.Top, size); row <= TileOf(edge.Bottom - 1, size); row++)
        {
            SlopeShape? slope = SlopeOrSolidAt(row, tileColumn, out bool solid);
            if (solid)
                return new EdgeStop(true, across > 0 ? x - tileLeft + 1 : tileLeft + size - x, false) { Tile = new PixelRect(tileLeft, row * size, size, size) };

            // To a mover that takes it for a whole wall, sloped ground that holds things up by their middle stops the
            // edge as a solid tile does.
            if (slope is { HoldsMiddle: true } && slopes == SlopeTreatment.WallMiddleHeld)
                return new EdgeStop(true, across > 0 ? x - tileLeft + 1 : tileLeft + size - x, false) { Tile = new PixelRect(tileLeft, row * size, size, size) };

            // Sloped ground that holds things up by their middle stops no move across it.
            if (slope is null || slopes == SlopeTreatment.Ignore ||
                (slope.HoldsMiddle && slopes is SlopeTreatment.IgnoreMiddleHeld or SlopeTreatment.ClimbUnderMiddle))
                continue;
            int top = row * size;
            int first = Math.Max(edge.Top, top) - top, end = Math.Min(edge.Bottom, top + size) - top;
            if (slope.IsSolidIn(x - tileLeft, x - tileLeft + 1, first, end))
            {
                int back = slope.Step > 1 ? BackToStep(slope.Step, x - tileLeft, across) : BackOutOf(slope, x - tileLeft, x - tileLeft + 1, first, end, across, 0);
                return new EdgeStop(true, back, false)
                {
                    Tile = new PixelRect(tileLeft, top, size, size), BackToTile = across > 0 ? x - tileLeft + 1 : tileLeft + size - x,
                };
            }
        }

        return EdgeStop.None;
    }

    /// <summary>
    /// What a shot meets that leads with <paramref name="edge"/>: a strip one pixel thick lying across its way, tried
    /// where the shot's move ended. The shot is stopped only when every tile the strip lies in stops it, so one that
    /// grazes open space beside a wall flies on; and its hit lands on every tile reached, whether it is stopped or not.
    /// </summary>
    /// <remarks>
    /// A solid tile and an intact solid block stop it. A slope cut in steps stops it where the strip lies in its solid
    /// part. A slope that holds things up by their middle answers only in the tile in line with the shot's own
    /// middle, and by the middle's place within a tile, not the strip's: where that is in the slope's solid part the
    /// shot is stopped whatever the rest of the strip lies in, and the tiles after it along the strip are not
    /// reached. An edge any part of which lies outside the room meets nothing.
    /// </remarks>
    /// <param name="edge">The strip the shot leads with, one pixel thick.</param>
    /// <param name="across">Whether the shot is moving across, its strip a column of pixels; otherwise down or up, its strip a row.</param>
    /// <param name="middleX">The column of the shot's middle.</param>
    /// <param name="middleY">The row of the shot's middle.</param>
    /// <param name="stopsToo">
    /// Says whether a tile's square that the terrain leaves open stops a shot all the same, as a way out of the room
    /// does: open to whoever leaves by it, it is a wall to a shot.
    /// </param>
    public ShotEdgeMeeting MeetShotEdge(PixelRect edge, bool across, int middleX, int middleY, Func<PixelRect, bool> stopsToo)
    {
        ArgumentNullException.ThrowIfNull(stopsToo);
        if (edge.IsEmpty || edge.Left < 0 || edge.Top < 0 || edge.Right > WidthInPixels || edge.Bottom > HeightInPixels)
            return ShotEdgeMeeting.Nothing;

        int size = TileSize;
        bool everyTileStops = true;

        // Across, the strip lies in one column of tiles and its rows are taken from the top; down, in one row, its
        // columns taken from the left.
        for (int row = edge.Top / size; row <= (edge.Bottom - 1) / size; row++)
        {
            for (int column = edge.Left / size; column <= (edge.Right - 1) / size; column++)
            {
                int left = column * size, top = row * size;
                bool stops;
                if (_blockAt[row][column] is { } block)
                {
                    stops = Stands(block);
                }
                else
                {
                    TileDefinition tile = _tiles[row][column];
                    switch (tile.Kind)
                    {
                        case TileKind.Empty:
                        case TileKind.Block:
                            stops = stopsToo(new PixelRect(left, top, size, size));
                            break;
                        case TileKind.Solid:
                            stops = true;
                            break;
                        case TileKind.Slope:
                            SlopeShape slope = tile.Slope ?? throw new InvalidOperationException("A slope tile has no shape.");
                            if (!slope.HoldsMiddle)
                            {
                                stops = slope.IsSolidIn(
                                    Math.Max(edge.Left, left) - left, Math.Min(edge.Right, left + size) - left,
                                    Math.Max(edge.Top, top) - top, Math.Min(edge.Bottom, top + size) - top);
                                break;
                            }

                            bool inLine = across ? TileOf(middleY, size) == row : TileOf(middleX, size) == column;
                            int within = Within(middleX, size), down = Within(middleY, size);
                            if (inLine && slope.IsSolidIn(within, within + 1, down, down + 1))
                            {
                                // The slope's surface ends the strip there: what lies beyond along it is not reached.
                                PixelRect reached = across
                                    ? new PixelRect(edge.Left, edge.Top, edge.Width, Math.Min(edge.Bottom, top + size) - edge.Top)
                                    : new PixelRect(edge.Left, edge.Top, Math.Min(edge.Right, left + size) - edge.Left, edge.Height);
                                return new ShotEdgeMeeting(true, reached);
                            }

                            stops = false;
                            break;
                        default:
                            throw new InvalidOperationException($"Undefined tile kind {tile.Kind}.");
                    }
                }

                everyTileStops &= stops;
            }
        }

        return new ShotEdgeMeeting(everyTileStops, edge);
    }

    /// <summary>Where a pixel column or row lies within its tile, counted from the tile's left or top.</summary>
    private static int Within(int pixel, int size) => ((pixel % size) + size) % size;

    /// <inheritdoc/>
    public int? SlopeRestRow(int x, int y, bool ceiling)
    {
        if (x < 0 || y < 0 || x >= WidthInPixels || y >= HeightInPixels)
            return null;
        int size = TileSize, row = y / size, column = x / size;
        if (SlopeOrSolidAt(row, column, out _) is not { HoldsMiddle: true } slope || slope.FromTop != ceiling)
            return null;
        int solidPixels = slope.SolidAt(x - column * size);
        return ceiling ? row * size + solidPixels : row * size + size - solidPixels - 1;
    }

    /// <summary>The tile row or column a pixel row or column lies in, counted on beyond the room's first for a pixel before it.</summary>
    private static int TileOf(int pixel, int size) => pixel >= 0 ? pixel / size : -((-pixel + size - 1) / size);

    /// <summary>
    /// What stands at a tile for a move tried where it ends: its shape when it is sloped ground, and whether it is
    /// solid all through, as a solid tile, an intact solid block and everything beyond the room are.
    /// </summary>
    private SlopeShape? SlopeOrSolidAt(int row, int column, out bool solid)
    {
        solid = false;
        if (row < 0 || column < 0 || row >= Layout.Rows || column >= Layout.Columns)
        {
            solid = true;
            return null;
        }

        if (_blockAt[row][column] is { } block)
        {
            solid = Stands(block);
            return null;
        }

        TileDefinition tile = _tiles[row][column];
        switch (tile.Kind)
        {
            case TileKind.Empty:
            case TileKind.Block:
                return null;
            case TileKind.Solid:
                solid = true;
                return null;
            case TileKind.Slope:
                return tile.Slope ?? throw new InvalidOperationException("A slope tile has no shape.");
            default:
                throw new InvalidOperationException($"Undefined tile kind {tile.Kind}.");
        }
    }

    /// <summary>
    /// How many pixels back, against the way of a move, a strip lying in a sloped tile's solid part comes clear of
    /// it, or out of the tile. The strip is given in the tile's own columns and rows, each range ending just past its
    /// last.
    /// </summary>
    private static int BackOutOf(SlopeShape slope, int firstColumn, int endColumn, int firstRow, int endRow, int across, int down)
    {
        int size = slope.Columns;
        for (int back = 1; ; back++)
        {
            int column = firstColumn - across * back, columnEnd = endColumn - across * back;
            int row = firstRow - down * back, rowEnd = endRow - down * back;
            if (column < 0 || columnEnd > size || row < 0 || rowEnd > size || !slope.IsSolidIn(column, columnEnd, row, rowEnd))
                return back;
        }
    }

    /// <summary>
    /// How many pixels back, against the way of a move, an edge lying in a shape cut in steps comes to the start of
    /// the step it lies in: one past the step's first pixel on the side the move came from. <paramref name="at"/> is
    /// the edge's pixel within the tile along the move.
    /// </summary>
    private static int BackToStep(int step, int at, int way) => way > 0 ? at % step + 1 : step - at % step;

    /// <inheritdoc/>
    public bool HasSlopeIn(PixelRect rect)
    {
        if (rect.IsEmpty)
            return false;
        int size = TileSize;
        int firstRow = Math.Max(0, rect.Top / size), lastRow = Math.Min(Layout.Rows - 1, (rect.Bottom - 1) / size);
        int firstColumn = Math.Max(0, rect.Left / size), lastColumn = Math.Min(Layout.Columns - 1, (rect.Right - 1) / size);
        for (int row = firstRow; row <= lastRow; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                TileDefinition tile = _tiles[row][column];
                if (tile.Kind == TileKind.Slope && SlopeIsSolidIn(tile, column, row, rect))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The shares, in 256ths, that the sloped tiles in the pixel column <paramref name="x"/> between the rows
    /// <paramref name="top"/> and <paramref name="bottom"/> (not included) let through of a move across them on the
    /// ground: one for each such tile that is a floor's and holds things up by its middle, from the top down. One
    /// that lets all of the move through is listed with the rest, by the whole share: the move is counted anew at each
    /// slope, and the counting itself drops what is finer than the slopes count. A ceiling's slope, and one that is a
    /// step or a wall, takes nothing from a move on the ground.
    /// </summary>
    public IReadOnlyList<int> GroundSharesIn(int x, int top, int bottom)
    {
        var shares = new List<int>();
        if (x < 0 || x >= WidthInPixels || bottom <= top)
            return shares;
        int size = TileSize, column = x / size;
        int firstRow = Math.Max(0, top / size), lastRow = Math.Min(Layout.Rows - 1, (bottom - 1) / size);
        for (int row = firstRow; row <= lastRow; row++)
        {
            if (_blockAt[row][column] is null && _tiles[row][column] is { Kind: TileKind.Slope, Slope: { HoldsMiddle: true, FromTop: false } slope })
                shares.Add(slope.Share);
        }

        return shares;
    }

    /// <summary>
    /// The share, in 256ths, that the sloped ground at a pixel of the room lets through of a move along it, where that
    /// ground holds things up by their middle, a floor's or a ceiling's; all of the move anywhere else. What crawls
    /// along a floor or ceiling goes across by this share of its speed.
    /// </summary>
    public int SlopeShareAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= WidthInPixels || y >= HeightInPixels)
            return SlopeShape.WholeShare;
        int size = TileSize, row = y / size, column = x / size;
        return _blockAt[row][column] is null && _tiles[row][column] is { Kind: TileKind.Slope, Slope: { HoldsMiddle: true } slope }
            ? slope.Share
            : SlopeShape.WholeShare;
    }

    /// <summary>
    /// The places the room's objects share (<see cref="RoomObjectPlaces"/>), which a block's reaction takes one of; the
    /// room gives the terrain its own as it is set up. A terrain with none keeps no count.
    /// </summary>
    public RoomObjectPlaces Places { get; set; } = new(0);

    /// <summary>
    /// Whether <paramref name="block"/> stands in the way: it is solid, and one a room object holds up holds a place or
    /// could take one. With every place held and none its own it is as air, as the cartridge's special and bombable
    /// blocks are when no PLM can be spawned for them.
    /// </summary>
    private bool Stands(Block block) => block.IsSolid && (!block.Type.HeldByRoomObject || Places.Holds(block) || !Places.IsFull);

    /// <summary>
    /// Tells the terrain the player's body met <paramref name="blocks"/> on this update: each a room object holds up
    /// takes a place as it is met, which it keeps while its reaction is under way.
    /// </summary>
    public void Meet(IEnumerable<Block> blocks)
    {
        ArgumentNullException.ThrowIfNull(blocks);
        foreach (Block block in blocks)
        {
            if (block.Type.HeldByRoomObject && !block.Broken)
                Places.TakeFor(block);
        }
    }

    /// <summary>The intact blocks <paramref name="rect"/> overlaps.</summary>
    public IReadOnlyList<Block> BlocksIn(PixelRect rect) =>
        _blocks.Where(block => !block.Broken && rect.Overlaps(block.Rect)).ToList();

    /// <summary>
    /// Lands a hit on the terrain within <paramref name="area"/>. Each intact block there is revealed if the hit carries
    /// a kind that reveals it, and broken if it carries a kind that breaks it. A block broken goes on standing in the
    /// way until the terrain's own step (<see cref="Step"/>), which comes after the player has moved: what struck it
    /// earlier in the update, a shot or a burst, has not opened it to that update's moves. A hit that opens the way
    /// <paramref name="atOnce"/> leaves nothing standing, as what a body breaks by moving into it does. Returns the
    /// blocks broken.
    /// </summary>
    public IReadOnlyList<Block> TakeHit(Hit hit, PixelRect area, bool atOnce = false)
    {
        var broken = new List<Block>();
        bool revealed = false;
        foreach (Block block in BlocksIn(area))
        {
            // A block reacts by a room object it raises, which takes one of the room's places: with none free it does
            // not react at all.
            bool reacts = (block.Hidden && hit.CarriesAny(block.Type.HiddenUntil)) || hit.CarriesAny(block.Type.BrokenBy);
            if (reacts && !Places.TakeFor(block))
                continue;
            if (block.Hidden && hit.CarriesAny(block.Type.HiddenUntil))
            {
                block.Reveal();
                revealed = true;
            }

            if (hit.CarriesAny(block.Type.BrokenBy))
            {
                block.Break(standsYet: !atOnce);
                NoteBroken(block, hit);
                broken.Add(block);
            }
        }

        // A block uncovered and left standing looks different from then on, as one broken does.
        if (revealed || broken.Count > 0)
            Redraw();
        return broken;
    }

    /// <summary>
    /// Lands a hit where a scan reads halfway through the tile at <paramref name="column"/>, <paramref name="row"/>: on
    /// the block the layout says such a read finds there (<see cref="TerrainLayout.Halfway"/>), if any, and if the hit
    /// breaks it. Each such hit sets off a reaction of its own, whatever the ones before it are doing, as the read finds
    /// the same block every time: a block made for it, which takes one of the room's object places and lives out its
    /// breaking and regrowing holding it, and changes nothing of the tile itself. With no place free nothing comes of
    /// the hit. A cartridge's Wave scan past the room's ceiling reads so (#4123).
    /// </summary>
    public void TakeHitHalfway(Hit hit, int column, int row)
    {
        ArgumentNullException.ThrowIfNull(hit);
        ContentLibrary content = _content ?? throw new InvalidOperationException("The terrain has no layout loaded.");
        if (!Layout.Halfway.TryGetValue((column, row), out string? file))
            return;
        if (!_blockTypes.TryGetValue(file, out BlockType? type))
            _blockTypes[file] = type = BlockType.Read(content.ReadData(file));
        if (!hit.CarriesAny(type.BrokenBy))
            return;
        var reaction = new Block(type, new PixelRect(column * TileSize, row * TileSize, TileSize, TileSize));
        if (!Places.TakeFor(reaction))
            return;
        reaction.Break(standsYet: true);
        NoteBroken(reaction, hit);
        _halfwayReactions.Add(reaction);
    }

    /// <summary>Tells the terrain something stands with its feet along <paramref name="feet"/>'s bottom edge.</summary>
    public void StandOn(PixelRect feet)
    {
        // What stands on a block meets it: one a room object holds up takes its place, and gives way only by it.
        foreach (Block block in BlocksIn(new PixelRect(feet.Left, feet.Bottom, feet.Width, 1)))
        {
            if (block.Type.HeldByRoomObject && !Places.TakeFor(block))
                continue;
            block.StandOn();
        }
    }

    /// <summary>Tells the terrain that a line has latched onto <paramref name="block"/>.</summary>
    public void LatchedOnto(Block block)
    {
        ArgumentNullException.ThrowIfNull(block);
        block.LatchOnto();
    }

    /// <summary>
    /// Tells the terrain that a line latched onto <paramref name="block"/> has let go. A block that can be latched
    /// onto only once breaks, unless it is one that breaks so long after it was latched onto.
    /// </summary>
    public void LetGoOf(Block block)
    {
        ArgumentNullException.ThrowIfNull(block);
        if (block.Type.Contact != BlockContact.LatchOnce || block.Broken || block.Type.LatchedUpdates > 0)
            return;
        block.Break();
        NoteBroken(block, by: null);
        Redraw();
    }

    /// <summary>Keeps the sound of a block that has just broken, under a hit or under nothing that is one, to be asked for.</summary>
    private void NoteBroken(Block block, Hit? by)
    {
        string sound = block.Type.BreakSoundFor(by);
        if (sound.Length > 0)
            _breakSounds.Add(sound);
        // Its fact is recorded as it breaks only where it shows no breaking; one that does records it after the last
        // picture of that has shown.
        if (block.Type.Records.Length > 0 && block.Type.Breaking is null)
            _brokenFacts.Add(block.Type.Records);
    }

    /// <summary>The facts the blocks that broke since this was last asked record, for the room to record.</summary>
    public IReadOnlyList<string> TakeBrokenFacts()
    {
        string[] facts = [.. _brokenFacts];
        _brokenFacts.Clear();
        return facts;
    }

    /// <summary>Shows every hidden block in <paramref name="area"/> that a revealing ability reveals, through this update.</summary>
    public void RevealBySight(PixelRect area)
    {
        foreach (Block block in BlocksIn(area).Where(block => block.Hidden && block.Type.RevealedBySight))
            block.SeeBySight();
        Redraw();
    }

    /// <summary>
    /// Whether the tile at a point of the room draws a picture now: scenery, as against open space. A block broken
    /// away shows none where it lay, as the cartridge's level data shows nothing there. A point outside the room's
    /// tiles has none.
    /// </summary>
    public bool ShowsTileAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= WidthInPixels || y >= HeightInPixels)
            return false;
        return PictureShownAt(y / TileSize, x / TileSize).Length > 0;
    }

    /// <summary>
    /// Shows the tile at a point of the room as a revealing ability sees it, through this update, if it looks
    /// otherwise seen: a tile that names a picture for that. Returns whether it does.
    /// </summary>
    public bool SeeTileAt(int x, int y)
    {
        int size = TileSize;
        if (x < 0 || y < 0 || x >= WidthInPixels || y >= HeightInPixels)
            return false;
        (int row, int column) = (y / size, x / size);
        // A tile the scope sees as nothing that is no block either, only a picture of the room's background (the wall of
        // Spore Spawn's room, its face), keeps its picture: seen as nothing, it left the room's black behind it, and the
        // room's background was gone wherever the scope looked (the owner's, 2026-12-01).
        TileDefinition looked = _tiles[row][column];
        if (looked.SeenPicture is null || (looked.SeenPicture.Length == 0 && looked.Kind == TileKind.Empty))
            return false;
        if (!_seenTiles.ContainsKey((row, column)))
            Redraw();
        _seenTiles[(row, column)] = 2;
        return true;
    }

    /// <summary>Plays one update of the terrain: its animations (<see cref="StepAnimations"/>) and its changes (<see cref="StepChanges"/>).</summary>
    public void Step()
    {
        StepAnimations();
        StepChanges();
    }

    /// <summary>
    /// Moves the terrain's moving tiles on by one update, and lets a tile sight showed on the update before look as
    /// it always does again.
    /// </summary>
    public void StepAnimations()
    {
        _updates++;
        bool changed = _hasMovingTiles;

        // A tile seen this update is shown so through it; unseen the next, it looks as it always does again.
        foreach ((int Row, int Column) seen in _seenTiles.Keys.ToList())
        {
            if (--_seenTiles[seen] <= 0)
            {
                _seenTiles.Remove(seen);
                changed = true;
            }
        }

        if (changed)
            Redraw();
    }

    /// <summary>
    /// Moves every block's timers on by one update: blocks being stood on give way, and broken ones regrow when their
    /// time is up, whatever stands in their space.
    /// </summary>
    public void StepChanges()
    {
        bool changed = false;
        foreach (Block block in _blocks)
        {
            bool stood = !block.Broken, reacted = block.IsReacting;
            changed |= block.Step();
            if (stood && block.Broken)
                NoteBroken(block, by: null);
            if (block.HasShownItsBreaking && block.Type.Records.Length > 0)
                _brokenFacts.Add(block.Type.Records);

            // A block whose reaction was over as this update began gives its room object's place back: the room object
            // leaves on the update after the one it set the block back on.
            if (!reacted)
                Places.Free(block);
        }

        // A reaction a read halfway through a tile set off lives out its time, and is gone with its place as it ends.
        foreach (Block reaction in _halfwayReactions.ToList())
        {
            if (reaction.IsReacting)
            {
                reaction.Step();
                continue;
            }

            Places.Free(reaction);
            _halfwayReactions.Remove(reaction);
        }

        if (changed)
            Redraw();
    }

    /// <summary>The sounds of the blocks that broke since this was last asked: one for each block, in the order they broke.</summary>
    public IReadOnlyList<string> TakeBreakSounds()
    {
        string[] sounds = [.. _breakSounds];
        _breakSounds.Clear();
        return sounds;
    }

    /// <summary>The patch of the given name.</summary>
    private TerrainPatch PatchNamed(string name) =>
        Layout.Patches.TryGetValue(name, out TerrainPatch? patch)
            ? patch
            : throw new ArgumentException($"The layout {LayoutFile} has no patch named \"{name}\".", nameof(name));

    /// <summary>Whether a slope tile stops a body covering <paramref name="rect"/>, by the way its mover treats slopes.</summary>
    private bool SlopeStops(TileDefinition tile, int column, int row, PixelRect rect, SlopeTreatment slopes)
    {
        bool holdsMiddle = tile.Slope is { HoldsMiddle: true };
        switch (slopes)
        {
            case SlopeTreatment.Ignore:
                return false;
            case SlopeTreatment.IgnoreMiddleHeld when holdsMiddle:
                return false;
            case SlopeTreatment.ClimbUnderMiddle when holdsMiddle:
                // Only the body's middle column meets the slope.
                return SlopeIsSolidIn(tile, column, row, new PixelRect(rect.Left + rect.Width / 2, rect.Top, 1, rect.Height));
            case SlopeTreatment.WholeUnlessMiddleHeld when !holdsMiddle:
                return true;
            case SlopeTreatment.Climb:
            case SlopeTreatment.Wall:
            case SlopeTreatment.ClimbUnderMiddle:
            case SlopeTreatment.IgnoreMiddleHeld:
            case SlopeTreatment.WallMiddleHeld:
            case SlopeTreatment.WholeUnlessMiddleHeld:
                return SlopeIsSolidIn(tile, column, row, rect);
            default:
                throw new InvalidOperationException($"Undefined way {slopes} of treating slopes.");
        }
    }

    /// <summary>Whether a slope tile has a solid pixel inside a rectangle of the room.</summary>
    private bool SlopeIsSolidIn(TileDefinition tile, int column, int row, PixelRect rect)
    {
        SlopeShape shape = tile.Slope ?? throw new InvalidOperationException("A slope tile has no shape.");
        int size = TileSize;
        int left = column * size, top = row * size;
        return shape.IsSolidIn(
            Math.Max(rect.Left, left) - left, Math.Min(rect.Right, left + size) - left,
            Math.Max(rect.Top, top) - top, Math.Min(rect.Bottom, top + size) - top);
    }

    /// <summary>Makes a fresh block for every block tile in place. A block of several tiles is named by its top-left tile.</summary>
    private void RebuildBlocks()
    {
        ContentLibrary content = _content ?? throw new InvalidOperationException("The terrain has no layout loaded.");
        // A block that is still where it was, and still the same type, keeps its state through a patch.
        var before = _blocks.ToDictionary(block => (block.Rect, block.Type));
        _blocks.Clear();
        _blockAt = _tiles.Select(row => new Block?[row.Length]).ToArray();
        int size = TileSize;
        for (int row = 0; row < _tiles.Length; row++)
        {
            for (int column = 0; column < _tiles[row].Length; column++)
            {
                TileDefinition tile = _tiles[row][column];
                if (tile.Kind != TileKind.Block || _blockAt[row][column] is not null)
                    continue;
                if (!_blockTypes.TryGetValue(tile.Block, out BlockType? type))
                    _blockTypes[tile.Block] = type = BlockType.Read(content.ReadData(tile.Block));
                if (row + tile.BlockHeight > _tiles.Length || column + tile.BlockWidth > _tiles[row].Length)
                    throw new ContentException(LayoutFile, $"the block at column {column}, row {row} runs off the layout.");

                var rect = new PixelRect(column * size, row * size, tile.BlockWidth * size, tile.BlockHeight * size);
                Block block = before.TryGetValue((rect, type), out Block? kept) ? kept : new Block(type, rect);
                _blocks.Add(block);
                for (int y = 0; y < tile.BlockHeight; y++)
                {
                    // Each tile it covers keeps its own picture; the block only says how solid they are and what they show of it.
                    for (int x = 0; x < tile.BlockWidth; x++)
                        _blockAt[row + y][column + x] = block;
                }
            }
        }
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        // In the editor a room scene shows its real terrain through the same path the game uses.
        if (Godot.Engine.IsEditorHint() && LayoutFile.Length > 0 && _layout is null)
            Load(ContentLibrary.ForProject());
    }

    /// <inheritdoc/>
    /// <summary>
    /// Its layers of tiles, from the back (<see cref="TerrainLayer"/>): the mid-ground, the wall tiles, and the
    /// foreground. The terrain draws nothing itself: each layer draws its own tiles at its own depth.
    /// </summary>
    private TerrainLayer? _midGround, _wall, _foreground;

    /// <summary>Makes its layers of tiles, once: in the editor too, as they are the room's picture.</summary>
    private void MakeLayers()
    {
        if (_wall is not null)
            return;
        _midGround = new TerrainLayer { Name = "MidGround", Is = TerrainLayer.Kind.MidGround, ZAsRelative = false, ZIndex = RoomDepth.MidGround, UseParentMaterial = true };
        _wall = new TerrainLayer { Name = "Wall", Is = TerrainLayer.Kind.Wall, UseParentMaterial = true };
        _foreground = new TerrainLayer { Name = "Foreground", Is = TerrainLayer.Kind.Foreground, ZAsRelative = false, ZIndex = RoomDepth.TilesInFront, UseParentMaterial = true };
        foreach (TerrainLayer layer in (TerrainLayer[])[_midGround, _wall, _foreground])
        {
            AddChild(layer, forceReadableName: false, InternalMode.Back);
            TerrainLayer.Kind kind = layer.Is;
            TileChunks.DrawFor(this, layer, (on, tiles) => DrawLayer(on, kind, tiles));
        }
    }

    /// <summary>The layer of tiles the tile at a row and column is drawn in, behind the room's things: the wall's or the mid-ground's.</summary>
    private TerrainLayer.Kind LayerOf(int row, int column) =>
        _blockAt[row][column] is not null || _tiles[row][column].Kind != TileKind.Empty ? TerrainLayer.Kind.Wall : TerrainLayer.Kind.MidGround;

    /// <summary>Draws one of its layers of the tiles in <paramref name="tiles"/> (rows and columns) on <paramref name="on"/>, as they are now.</summary>
    private void DrawLayer(CanvasItem on, TerrainLayer.Kind layer, Rect2I tiles)
    {
        if (layer == TerrainLayer.Kind.Foreground)
            DrawFront(on, solid: null, tiles);
        else
            DrawTiles(on, layer, tiles);
    }

    /// <summary>
    /// The shadows its solid tiles cast and the light on its tiles and on the solid part in front, made as it first
    /// enters play on the main canvas; none in the editor. While they are, the tiles themselves take no light.
    /// </summary>
    private TerrainShadows? _shadows;

    /// <summary>Whether light meets its rock: it is lit (in play on the main canvas) and its shadows are built.</summary>
    internal bool HasShadows => _shadows is { IsBuilt: true };

    /// <summary>
    /// Whether light meets rock at <paramref name="at"/>, a point on the canvas (<see cref="TerrainShadows.StopsLightAt"/>).
    /// Asked only of a terrain whose light meets its rock (<see cref="HasShadows"/>).
    /// </summary>
    internal bool StopsLightAt(Vector2 at) =>
        (_shadows ?? throw new InvalidOperationException($"The terrain of \"{GetParent()?.Name}\" is not lit: nothing asks where light meets its rock.")).StopsLightAt(at);

    /// <summary>The point of the room nearest <paramref name="at"/>, a point on the canvas: itself where it lies within the room.</summary>
    internal Vector2 NearestWithin(Vector2 at)
    {
        Vector2 local = ToLocal(at);
        return ToGlobal(new Vector2(Math.Clamp(local.X, 0, WidthInPixels - 1), Math.Clamp(local.Y, 0, HeightInPixels - 1)));
    }

    private TerrainLight? _light, _frontLight, _midLight;
    private AirLight? _air;

    /// <summary>The air over the open pixels of the tiles' pieces drawn in front, as over the wall beside them.</summary>
    private AirLight? _frontAir;

    /// <summary>The light on the room's pictures of its rock other than its tiles: a turning floor's (<see cref="LightAlso"/>).</summary>
    private readonly List<TerrainLight> _alsoLit = [];

    /// <summary>
    /// Has <paramref name="light"/> read how deep in rock each pixel of the room lies, as its tiles' light does: the
    /// light on a picture of the room's rock that is not its tiles. Where the terrain is not lit, it reads none, and
    /// lights nothing.
    /// </summary>
    internal void LightAlso(TerrainLight light)
    {
        _alsoLit.Add(light);
        FollowLight();
    }

    /// <summary>
    /// Turns its shadows, and the air's reading of the rock, with the room as it is shown turned
    /// (<see cref="Room.ShownTurn"/>): the room's rock is drawn turned, so where light stops turns with it.
    /// </summary>
    internal void TurnLight(Transform2D turn)
    {
        if (_shadows is null || _shadows.Transform == turn)
            return;
        _shadows.Transform = turn;
        _air?.Turn(turn);
        _frontAir?.Turn(turn);
    }

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        MakeLayers();

        // Only play on the main canvas is lit: not the editor, nor a room a screen lays over everything.
        if (_shadows is not null || Godot.Engine.IsEditorHint() || GetCanvasLayerNode() is not null)
            return;
        _shadows = new TerrainShadows { Name = "Shadows", Of = this };
        AddChild(_shadows, forceReadableName: false, InternalMode.Back);
        // Lit, the layers take no light themselves: each has its own light, drawn at its own depth, as it is.
        foreach (TerrainLayer layer in (TerrainLayer[])[_midGround!, _wall!, _foreground!])
            layer.LightMask = 0;
        _light = new TerrainLight { Name = "Light", LightMask = BehindFront.Lit };
        AddChild(_light, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _light, (on, tiles) => DrawTiles(on, TerrainLayer.Kind.Wall, tiles));
        _midLight = new TerrainLight { Name = "MidGroundLight", RoomPlace = this, ZAsRelative = false, ZIndex = RoomDepth.MidGround, LightMask = BehindFront.Lit };
        AddChild(_midLight, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _midLight, (on, tiles) => DrawTiles(on, TerrainLayer.Kind.MidGround, tiles));
        _air = new AirLight { Name = "Air", Of = this };
        AddChild(_air, forceReadableName: false, InternalMode.Back);
        LightFront();
        if (_layout is not null)
            FollowLight();
    }

    /// <summary>
    /// Lit, the solid part in front takes its light as the tiles do, faded into the rock, and the open part in front
    /// (grass, a machine she passes behind) about its outline only (<see cref="EdgeLight"/>): once both the light and
    /// the parts in front are made, whichever is made first (a layout is loaded before the terrain enters play).
    /// </summary>
    private void LightFront()
    {
        if (_shadows is null || _frontLight is not null)
            return;
        _frontLight = new TerrainLight { Name = "FrontLight", ZAsRelative = false, ZIndex = RoomDepth.TilesInFront, LightMask = 1 | GlowLight.Mask };
        AddChild(_frontLight, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _frontLight, (on, tiles) => DrawFront(on, solid: true, tiles));
        // A tile's picture goes on into the next tile's: its edge is no outline. Its pictures lie in the atlas's cells.
        _frontOpenLight = new EdgeLight
        {
            Name = "FrontOpenLight", PastEdgeCovered = true, ZAsRelative = false, ZIndex = RoomDepth.TilesInFront,
        };
        AddChild(_frontOpenLight, forceReadableName: false, InternalMode.Back);
        ShowCells();
        TileChunks.DrawFor(this, _frontOpenLight, (on, tiles) => DrawFront(on, solid: false, tiles));
        // The tiles' pieces drawn in front (a slope's and a block's, eight pixels square) hold some of the cave wall's
        // open pixels beside the rock: the air glows over them as over the wall beside them, and nowhere in rock.
        _frontAir = new AirLight { Name = "FrontAir", ZAsRelative = false, ZIndex = RoomDepth.TilesInFront, LightMask = AirLight.FrontMask };
        AddChild(_frontAir, forceReadableName: false, InternalMode.Back);
        TileChunks.DrawFor(this, _frontAir, (on, tiles) => DrawFront(on, solid: null, tiles));
    }

    private EdgeLight? _frontOpenLight;

    /// <summary>
    /// Tells the light on the open part in front where its pictures lie in the atlas, once both are made, whichever is
    /// made first: a terrain may enter play before its layout loads, and its atlas is made as the layout loads.
    /// </summary>
    private void ShowCells()
    {
        if (_frontOpenLight is not null && _atlas is not null && _layout is not null)
            _frontOpenLight.Cells = (_layout.TileSize, TileAtlas.Inset, _atlas.Cell);
    }

    /// <summary>Has the shadows and the light on its tiles follow the tiles as they are now.</summary>
    private void FollowLight()
    {
        if (_shadows is null)
            return;
        _shadows.Follow();
        if (_shadows.Depth is not { } depth)
            return;
        var size = new Vector2(Columns * TileSize, Rows * TileSize);
        _light?.Follow(depth, size);
        _midLight?.Follow(depth, size);
        _frontLight?.Follow(depth, size);
        _air?.Follow(depth, size);
        _frontAir?.Follow(depth, size);
        foreach (TerrainLight also in _alsoLit)
            also.Follow(depth, size);
    }

    /// <summary>How many rows of tiles the layout has.</summary>
    internal int Rows => Layout.Rows;

    /// <summary>For each tile that open tiles continue (<see cref="TileDefinition.Continues"/>), those tiles; made when first asked after the tiles change.</summary>
    private Dictionary<Vector2I, List<Vector2I>>? _continuedBy;

    /// <summary>
    /// The places, in the room's pixels, of the open tiles that continue a tile lying within <paramref name="area"/>:
    /// on the cartridge such a cell is met as the block it continues, so what stands on that block reaches over it.
    /// </summary>
    internal IEnumerable<PixelRect> ContinuingInto(PixelRect area)
    {
        if (_continuedBy is null)
        {
            _continuedBy = [];
            for (int row = 0; row < _tiles.Length; row++)
            {
                for (int column = 0; column < _tiles[row].Length; column++)
                {
                    if (_tiles[row][column].Continues is not { } way)
                        continue;
                    var into = new Vector2I(column + way.X, row + way.Y);
                    if (!_continuedBy.TryGetValue(into, out List<Vector2I>? cells))
                        _continuedBy[into] = cells = [];
                    cells.Add(new Vector2I(column, row));
                }
            }
        }

        int size = TileSize;
        for (int row = Math.Max(0, area.Top / size); row <= (area.Top + area.Height - 1) / size; row++)
        {
            for (int column = Math.Max(0, area.Left / size); column <= (area.Left + area.Width - 1) / size; column++)
            {
                if (!_continuedBy.TryGetValue(new Vector2I(column, row), out List<Vector2I>? cells))
                    continue;
                foreach (Vector2I cell in cells)
                    yield return new PixelRect(cell.X * size, cell.Y * size, size, size);
            }
        }
    }

    /// <summary>How many columns of tiles the layout has.</summary>
    internal int Columns => Layout.Columns;

    /// <summary>
    /// The tile pictures light falls on through and through, as on a thing standing in the room rather than on rock
    /// (the experiment of #3999): the Chozo statues built of tiles. Each is as the room's layouts name it.
    /// </summary>
    [Export]
    public string[] LitThrough { get; set; } = [];

    /// <summary>
    /// The room's solid pixels as the terrain is now, row by row, as light meets them (the experiment of #3999): a solid
    /// block wherever the picture it shows now is drawn (a spike block's gaps between its spikes are open), a solid tile
    /// wherever its picture is drawn (a pillar's clear pixels about it are open: light falls past it and on its edges),
    /// a slope wherever it is solid on its own side of its line and its picture is drawn (a rough ledge built of slopes
    /// is lit about its own outline, not about the half tiles its line cuts, #4334); an open tile drawn as the room's
    /// rock wherever its picture is drawn, as a solid tile (<see cref="DrawnAsRock"/>); none of a solid tile, slope or
    /// block that draws nothing, as light follows what is drawn (the owner's, 2026-12-01: the closed gaps between a
    /// floor's posts over the Crateria Super Room's acid, solid and drawn as nothing, shut its light in); none of a
    /// tile light falls through (<see cref="LitThrough"/>). A slope's shape and a picture's drawn pixels are worked out
    /// once each.
    /// </summary>
    internal bool[] SolidPixels()
    {
        var litThrough = LitThrough.ToHashSet();
        int size = TileSize, width = WidthInPixels;
        var solid = new bool[width * HeightInPixels];
        var shapes = new Dictionary<TileDefinition, bool[]>();
        for (int row = 0; row < _tiles.Length; row++)
        {
            for (int column = 0; column < _tiles[row].Length; column++)
            {
                TileDefinition tile = _tiles[row][column];
                bool[]? shape = null;
                // A solid block stops light where its picture is drawn, as a solid tile does: a spike block's gaps
                // between its spikes let it through. One that shows nothing lets it all through.
                if (_blockAt[row][column] is { } block)
                {
                    string shown = PictureShownAt(row, column);
                    if (!block.IsSolid || shown.Length == 0)
                        continue;
                    shape = DrawnPixels(shown);
                }
                else if (!(DrawnAsRock(tile) || tile.Kind == TileKind.Slope) || tile.Picture.Length == 0 || litThrough.Contains(tile.Picture))
                    continue;
                else if (tile.Kind != TileKind.Slope)
                    shape = DrawnPixels(tile.Picture);
                else if (!shapes.TryGetValue(tile, out shape))
                {
                    // A slope stops light where it is solid on its own side of its line and its picture is drawn: a
                    // rough ledge's clear pixels let it through (#4334), and the rock pictured on the open side of a
                    // slope's line does not stop it, as it does not stop Samus.
                    bool[] drawn = DrawnPixels(tile.Picture);
                    shape = new bool[size * size];
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                            shape[y * size + x] = drawn[y * size + x] && SlopeStops(tile, column, row, new PixelRect(column * size + x, row * size + y, 1, 1), SlopeTreatment.Climb);
                    }

                    shapes[tile] = shape;
                }

                if (shape is null)
                    continue;
                for (int y = 0; y < size; y++)
                {
                    int at = (row * size + y) * width + column * size;
                    for (int x = 0; x < size; x++)
                        solid[at + x] = shape[y * size + x];
                }
            }
        }

        return solid;
    }

    /// <summary>Each tile picture's drawn pixels, row by row, worked out once: those not clear.</summary>
    private readonly Dictionary<string, bool[]> _drawnPixels = [];

    /// <summary>Which of a tile picture's pixels are drawn, those at least half opaque, row by row.</summary>
    private bool[] DrawnPixels(string picture)
    {
        if (_drawnPixels.TryGetValue(picture, out bool[]? known))
            return known;
        ContentLibrary content = _content ?? throw new InvalidOperationException("The terrain has no content to read its tiles' pictures from.");
        Texture2D texture = content.LoadTexture(picture);
        Image image = (texture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : texture).GetImage();
        if (image.IsCompressed())
            image.Decompress();
        int size = TileSize;
        if (image.GetWidth() != size || image.GetHeight() != size)
            throw new InvalidOperationException($"The tile picture \"{picture}\" is {image.GetWidth()} by {image.GetHeight()}, not a tile's {size}.");
        var drawn = new bool[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
                drawn[y * size + x] = image.GetPixel(x, y).A >= 0.5f;
        }

        return _drawnPixels[picture] = drawn;
    }

    /// <summary>
    /// Whether the tile at a row and column casts a shadow: one drawn as rock all through (<see cref="DrawnAsRock"/>),
    /// or a block that is solid now.
    /// </summary>
    internal bool CastsShadow(int row, int column) =>
        _blockAt[row][column] is { } block ? block.IsSolid : DrawnAsRock(_tiles[row][column]);

    /// <summary>The pictures the layout's solid tiles show, its patches' with them: the room's rock as it is drawn.</summary>
    private HashSet<string> _rockPictures = [];

    /// <summary>
    /// Whether a tile is drawn as rock, as light meets it: a solid tile, or an open one showing a picture of rock (one
    /// the room shows mostly on its solid tiles), as a false wall Samus passes through. Light follows what is drawn (#4324): a wall drawn whole
    /// takes light as rock, and the rock beside it shows no lit edge that gives its secret away.
    /// </summary>
    private bool DrawnAsRock(TileDefinition tile) =>
        tile.Kind == TileKind.Solid || (tile.Kind == TileKind.Empty && tile.Picture.Length > 0 && _rockPictures.Contains(tile.Picture));

    /// <summary>
    /// Draws on <paramref name="on"/> the pictures, as they are now, of the tiles in <paramref name="tiles"/> (rows and
    /// columns) that lie in one layer, or of all of them for none: for a pass over its tiles drawn in pieces
    /// (<see cref="TileChunks"/>), its own or something that shows its tiles again somewhere else (<see cref="LitTiles"/>).
    /// </summary>
    internal void DrawTiles(CanvasItem on, TerrainLayer.Kind? layer, Rect2I tiles)
    {
        if (_layout is null || _atlas is null)
            return;
        int size = TileSize;
        for (int row = tiles.Position.Y; row < Math.Min(tiles.End.Y, _tiles.Length); row++)
        {
            for (int column = tiles.Position.X; column < Math.Min(tiles.End.X, _tiles[row].Length); column++)
            {
                if (layer is { } only && LayerOf(row, column) != only)
                    continue;
                string picture = PictureShownAt(row, column);
                if (picture.Length == 0)
                    continue;
                (Texture2D page, Rect2 region) = _atlas.Get(picture);
                on.DrawTextureRectRegion(page, new Rect2(column * size, row * size, size, size), region);
            }
        }
    }

    /// <summary>
    /// Draws on <paramref name="front"/> the part of the picture that lies in front of the things standing in the room,
    /// of the tiles in <paramref name="tiles"/> (rows and columns) whose picture has such a part beside it: those that
    /// cast shadows (that are solid) or those that do not, as <paramref name="solid"/> says, or all of them for none.
    /// </summary>
    internal void DrawFront(CanvasItem front, bool? solid, Rect2I tiles)
    {
        if (_layout is null || _content is null || _atlas is null)
            return;
        int size = TileSize;
        for (int row = tiles.Position.Y; row < Math.Min(tiles.End.Y, _tiles.Length); row++)
        {
            for (int column = tiles.Position.X; column < Math.Min(tiles.End.X, _tiles[row].Length); column++)
            {
                if (solid is { } only && CastsShadow(row, column) != only)
                    continue;
                string picture = PictureShownAt(row, column);
                if (picture.Length == 0 || _content.FrontOf(picture) is not { } part)
                    continue;
                (Texture2D page, Rect2 region) = _atlas.Get(part);
                front.DrawTextureRectRegion(page, new Rect2(column * size, row * size, size, size), region);
            }
        }
    }

    /// <summary>
    /// The picture the tile at a row and column shows now; empty for one that shows nothing. Read also by what follows
    /// the tiles as they change (<see cref="TilesChanged"/>): a hot room's glow.
    /// </summary>
    internal string PictureShownAt(int row, int column)
    {
        TileDefinition tile = _tiles[row][column];
        string picture = tile.SeenPicture is { } seen && _seenTiles.ContainsKey((row, column)) ? seen : tile.PictureAt(_updates);

        // A block is drawn at every tile it covers, as it is now.
        if (_blockAt[row][column] is { } block)
        {
            int size = TileSize;
            int part = (row - block.Rect.Top / size) * (block.Rect.Width / size) + column - block.Rect.Left / size;
            picture = block.PictureNow(picture, part);
        }

        return picture;
    }

    /// <summary>Raised whenever what its tiles show may have changed: a block broken or grown back, a patch applied or taken back.</summary>
    internal event Action? TilesChanged;

    /// <summary>
    /// Has the pieces of its passes over its tiles drawn again where the tiles show something new (or all of them once
    /// its tiles are first shown), and their lights follow, and tells whoever follows its tiles.
    /// </summary>
    private void Redraw()
    {
        TilesChanged?.Invoke();
        MakeLayers();
        IReadOnlyCollection<Vector2I>? changed = ChangedPieces();
        if (changed is null || changed.Count > 0)
            PiecesChanged?.Invoke(changed);
        FollowLight();
        ShowBackdropColour();
    }

    /// <summary>
    /// The pieces (<see cref="TileChunks"/>, by row and column of pieces) whose tiles show something other than they did
    /// when last drawn: another picture, another layer, or a shadow cast or no longer cast; null when every piece is to
    /// be drawn, the tiles being shown for the first time. Takes what each tile shows now as what is drawn.
    /// </summary>
    private IReadOnlyCollection<Vector2I>? ChangedPieces()
    {
        bool first = _drawnPicture.Length != _tiles.Length;
        if (first)
        {
            _drawnPicture = [.. _tiles.Select(row => new string[row.Length])];
            _drawnInWall = [.. _tiles.Select(row => new bool[row.Length])];
            _drawnCasting = [.. _tiles.Select(row => new bool[row.Length])];
        }

        var changed = new HashSet<Vector2I>();
        for (int row = 0; row < _tiles.Length; row++)
        {
            for (int column = 0; column < _tiles[row].Length; column++)
            {
                string picture = PictureShownAt(row, column);
                bool inWall = LayerOf(row, column) == TerrainLayer.Kind.Wall, casting = CastsShadow(row, column);
                if (!first && picture == _drawnPicture[row][column] && inWall == _drawnInWall[row][column] && casting == _drawnCasting[row][column])
                    continue;

                _drawnPicture[row][column] = picture;
                _drawnInWall[row][column] = inWall;
                _drawnCasting[row][column] = casting;
                changed.Add(new Vector2I(column / TileChunks.Size, row / TileChunks.Size));
            }
        }

        return first ? null : changed;
    }

    /// <summary>The colour shown wherever nothing of the room is drawn, where the layout gives one: one pixel of it, spread over the room.</summary>
    private Sprite2D? _backdropColour;

    /// <summary>
    /// Shows the layout's backdrop colour behind everything, over the whole of the room, or takes it away for a
    /// layout that gives none. It is a picture of that one colour, so it takes the terrain's changes of colour with
    /// the tiles.
    /// </summary>
    private void ShowBackdropColour()
    {
        if (_layout?.Backdrop is not { } colour)
        {
            _backdropColour?.Hide();
            return;
        }

        if (_backdropColour is null)
        {
            _backdropColour = new Sprite2D
            {
                Name = "BackdropColour", Centered = false, ZAsRelative = false, ZIndex = RoomDepth.BackdropColour, UseParentMaterial = true,
                LightMask = Backdrop.FarLightMask,
            };
            AddChild(_backdropColour, forceReadableName: false, InternalMode.Back);
        }

        var pixel = Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
        pixel.SetPixel(0, 0, colour);
        _backdropColour.Texture = ImageTexture.CreateFromImage(pixel);
        _backdropColour.Scale = new Vector2(_tiles.Length == 0 ? 0 : _tiles[0].Length * TileSize, _tiles.Length * TileSize);
        _backdropColour.Show();
    }
}
