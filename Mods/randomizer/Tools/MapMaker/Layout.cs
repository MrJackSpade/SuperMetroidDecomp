
namespace MapMaker;

/// <summary>
/// One map being laid, as Map Rando's map generator lays one (map-gen's src/environment.rs): a room at a time, each joined
/// by a door to one laid, where nothing of the map is made invalid by it. Its model draws a shortlist of proposals and
/// chooses which of the candidates is laid (<see cref="Generator"/>); this finds the candidates, and tells the model of the
/// map with each. Where no proposal drawn is one the map can take, the map cannot be valid and is given up.
/// </summary>
internal sealed class Layout
{
    /// <summary>The map's cells across and down; and what stands for no piece, no end and no area.</summary>
    private const int Size = ModelSettings.Size, None = -1;

    /// <summary>The rooms the map is laid of.</summary>
    private readonly World _world;

    /// <summary>What each candidate is priced, as the model is told it.</summary>
    private readonly Prices _prices;

    /// <summary>Every end, by its number (<see cref="World.Ends"/>).</summary>
    private readonly End[] _ends;

    /// <summary>The map: the piece in each cell, and the open end on each edge of a cell, those passed sideways before those passed up or down.</summary>
    private readonly int[] _cells = new int[Size * Size];

    /// <summary>The number of the open end on each edge of a cell (<see cref="EdgeOf"/>), -1 for none.</summary>
    private readonly int[] _openAt = new int[2 * (Size + 1) * (Size + 1)];

    /// <summary>Whether each piece is laid, by its number.</summary>
    private readonly bool[] _laid;

    /// <summary>The cell of the map each piece's own cells are counted from; the map's first for one not laid.</summary>
    private readonly (int X, int Y)[] _at;

    /// <summary>The number of the area each piece is in, six for one not laid.</summary>
    private readonly int[] _area;

    /// <summary>The end each end is joined to, and where among those it may be joined to the last found to fit it is.</summary>
    private readonly int[] _joined, _fits;

    /// <summary>The box about each area's cells and those beyond its doors, its size in cells, and its map stations; whether each two are joined, and by how many doors all.</summary>
    private readonly (int X0, int Y0, int X1, int Y1)[] _boxes = new (int, int, int, int)[World.Areas.Length];

    /// <summary>How many cells each area's rooms take, 0 for one not begun, and how many map stations it has.</summary>
    private readonly int[] _sizes = new int[World.Areas.Length], _stations = new int[World.Areas.Length];

    /// <summary>How many doors join each two areas (<see cref="PairOf"/>).</summary>
    private readonly int[] _crossings = new int[World.Areas.Length * (World.Areas.Length - 1) / 2];

    /// <summary>The distances of the map, and of it with a candidate laid.</summary>
    private readonly Distances _distances, _tried;

    /// <summary>Where Samus gets to from the start on the map, and on it with a candidate laid.</summary>
    private readonly StartReach _start, _startTried;

    /// <summary>The ends joined to none, in the order of the edges they are on: "frontiers".</summary>
    private readonly List<End> _open = [], _openTried = [];

    // What a step works in, kept from one to the next.

    /// <summary>The proposals left till the others are tried, their placement being a candidate in as many areas as it may be, in the order they were drawn.</summary>
    private readonly List<(End Open, End End, Placement Placement)> _postponed = [];

    /// <summary>The placements tried in this step, so that none is twice.</summary>
    private readonly HashSet<Placement> _seen = [];

    /// <summary>In how many areas the joining of an open end to another is a candidate already, by the numbers of the two.</summary>
    private readonly Dictionary<(int Open, int End), int> _areasTaken = [];

    /// <summary>The rooms laid that a placement would be joined to, each once.</summary>
    private readonly List<Piece> _beside = [];

    /// <summary>The doors by which the piece last put is joined: its own part, and the part beyond.</summary>
    private readonly List<(int Part, int Other)> _doors = [];

    /// <summary>The place among the open ends of the first of each part, -1 for a part with none.</summary>
    private readonly int[] _firstRow;

    /// <summary>The candidates and the map as each would leave it, of which only the first so many are this step's.</summary>
    private readonly Snapshot[] _snapshots;

    /// <summary>Makes ready for maps laid one after another, none of which is begun until <see cref="Begin"/>.</summary>
    /// <param name="world">The rooms the maps are laid of.</param>
    /// <param name="graph">The ways through them with nothing found.</param>
    /// <param name="prices">What each choice is priced.</param>
    public Layout(World world, StartGraph graph, Prices prices)
    {
        (_world, _prices, _ends) = (world, prices, world.Ends);
        int pieces = world.Pieces.Length;
        (_laid, _at, _area) = (new bool[pieces], new (int, int)[pieces], new int[pieces]);
        (_joined, _fits) = (new int[_ends.Length], new int[_ends.Length]);
        (_distances, _tried) = (new Distances(world.PartCount), new Distances(world.PartCount));
        (_start, _startTried) = (new StartReach(graph), new StartReach(graph));
        _firstRow = new int[world.PartCount];
        _snapshots = [.. Enumerable.Range(0, ModelSettings.Candidates).Select(_ => new Snapshot(world))];
    }

    /// <summary>A room laid: its first cell, and its area.</summary>
    /// <param name="Piece">Which of the rooms was laid; each is laid once at most.</param>
    /// <param name="At">The cell of the map its own cells are counted from.</param>
    /// <param name="Area">The number of the area it is in.</param>
    internal readonly record struct Placement(Piece Piece, (int X, int Y) At, int Area);

    /// <summary>How many rooms are laid.</summary>
    public int Laid { get; private set; }

    /// <summary>Whether a room is laid, and whether an area is begun.</summary>
    /// <param name="piece">The room asked of; one only a candidate would lay is not laid.</param>
    public bool IsLaid(Piece piece) => _laid[piece.Id];

    /// <inheritdoc cref="IsLaid"/>
    /// <param name="area">The number of the area asked of.</param>
    public bool IsBegun(int area) => _sizes[area] > 0;

    /// <summary>How many ends of the rooms laid are joined to none.</summary>
    public int Open => _open.Count;

    /// <summary>The candidates to choose from, with the map as each would leave it.</summary>
    public ReadOnlySpan<Snapshot> Candidates => _snapshots.AsSpan(0, _candidates);

    /// <summary>How many candidates this step has.</summary>
    private int _candidates;

    /// <summary>
    /// Begins a map anew: its one candidate is the room with the ship, anywhere on it (sample_initial_placement), in the one
    /// area the landmarks keep it in.
    /// </summary>
    /// <param name="rng">The map's own luck, which places the ship.</param>
    /// <exception cref="InvalidOperationException">The ship alone makes the map invalid.</exception>
    public void Begin(Random rng)
    {
        Array.Fill(_cells, None);
        Array.Fill(_openAt, None);
        Array.Clear(_laid);
        Array.Clear(_at);
        Array.Clear(_fits);
        Array.Fill(_area, World.Areas.Length);
        Array.Fill(_joined, None);
        Array.Clear(_boxes);
        Array.Clear(_sizes);
        Array.Clear(_stations);
        Array.Clear(_crossings);
        Array.Clear(_facing);
        _distances.Clear();
        _start.Clear();
        Laid = 0;
        _candidates = 0;
        FindOpen(_open);
        Piece ship = _world.Start;
        var placement = new Placement(ship, (rng.Next(-ship.Box.X0, Size - ship.Box.X1), rng.Next(-ship.Box.Y0, Size - ship.Box.Y1)), ship.Landmark);
        if (!Try(placement))
            throw new InvalidOperationException($"{ship.Name} alone at {placement.At} is no valid beginning of a map.");
    }

    /// <summary>Lays a candidate.</summary>
    /// <param name="candidate">Which, by its place among <see cref="Candidates"/>.</param>
    public void Take(int candidate)
    {
        Placement placement = _snapshots[candidate].Placement;
        Put(placement);
        AddTo(_distances, _start, placement.Piece);
        FindOpen(_open);
    }

    /// <summary>Whether a map with every room laid is valid in what is known only of such a one: the Toilet crosses a room, and no two parts are too far apart.</summary>
    public bool IsValid => ToiletCrosses().Count == 1 && _distances.Diameter <= ModelSettings.MostDiameter;

    /// <summary>
    /// Finds the candidates among the proposals drawn, each an open end by its place, and an end and area by their number,
    /// in the order they are to be tried (get_proposal_candidates_with_outcomes); whether there is one.
    /// </summary>
    /// <param name="opens">The open end each proposal is for, by its place among <see cref="OpenEnds"/>; -1 past the last.</param>
    /// <param name="proposals">What each proposes: the number of an end not laid times the number of areas, and the area's own number besides.</param>
    public bool Offer(ReadOnlySpan<short> opens, ReadOnlySpan<short> proposals)
    {
        int areas = World.Areas.Length;
        _candidates = 0;
        _postponed.Clear();
        _seen.Clear();
        _areasTaken.Clear();

        // A proposal of the room that Phantoon's or his map room wants beside it is tried before any other, until one is taken.
        Piece? counterpart = (_laid[_world.PhantoonBoss.Id], _laid[_world.PhantoonMap.Id]) switch
        {
            (true, false) => _world.PhantoonMap,
            (false, true) => _world.PhantoonBoss,
            _ => null,
        };
        for (int at = 0; at < opens.Length && counterpart is not null && _candidates == 0; at++)
        {
            if (opens[at] >= 0 && _ends[proposals[at] / areas].Piece == counterpart)
                Propose(_open[opens[at]], _ends[proposals[at] / areas], proposals[at] % areas);
        }

        for (int at = 0; at < opens.Length && _candidates < ModelSettings.Candidates; at++)
        {
            if (opens[at] >= 0)
                Propose(_open[opens[at]], _ends[proposals[at] / areas], proposals[at] % areas);
        }

        foreach ((_, _, Placement placement) in _postponed)
        {
            if (_candidates < ModelSettings.Candidates && _seen.Add(placement))
                _ = Try(placement);
        }

        return _candidates > 0;

        void Propose(End open, End end, int area)
        {
            (int X, int Y) by = _at[open.Piece.Id];
            var placement = new Placement(end.Piece, (open.Beyond.X + by.X - end.At.X, open.Beyond.Y + by.Y - end.At.Y), area);
            if (!Fits(placement.Piece, placement.At) || !AreaTakes(placement) || _seen.Contains(placement))
                return;
            if (_areasTaken.GetValueOrDefault((open.Id, end.Id)) >= ModelSettings.AreasPerPlacement)
            {
                _postponed.Add((open, end, placement));
                return;
            }

            _ = _seen.Add(placement);
            if (Try(placement))
                _areasTaken[(open.Id, end.Id)] = _areasTaken.GetValueOrDefault((open.Id, end.Id)) + 1;
        }
    }

    /// <summary>The open ends, in order.</summary>
    public ReadOnlySpan<End> OpenEnds => System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_open);

    /// <summary>Makes a placement a candidate, where it leaves nothing of the map invalid (evaluate_resolved_proposal_action); whether it does.</summary>
    /// <param name="placement">One that fits, in an area that takes it; the map is left as it was.</param>
    private bool Try(Placement placement)
    {
        if (PutsNear(placement) || PutsStationsTogether(placement))
            return false;
        int area = placement.Area;
        (bool pair, bool trio) = (PhantoonsShare() is null, PhantoonsTogether() is null);
        Snapshot snapshot = _snapshots[_candidates];
        snapshot.Undecided[0] = pair ? (byte)1 : (byte)0;
        snapshot.Undecided[1] = trio ? (byte)1 : (byte)0;
        for (int landmark = 0; landmark < World.Areas.Length; landmark++)
            snapshot.Undecided[2 + landmark] = LandmarksLaid(landmark) ? (byte)0 : (byte)1;

        (int X0, int Y0, int X1, int Y1) box = _boxes[area];
        Span<int> crossings = stackalloc int[_crossings.Length];
        _crossings.CopyTo(crossings);
        Put(placement);
        bool valid = DoorsValid() && ToiletCrosses().Count <= 1 && PhantoonsShare() != false && PhantoonsTogether() != false && AreasValid();
        if (valid)
        {
            _tried.CopyFrom(_distances);
            _startTried.CopyFrom(_start);
            AddTo(_tried, _startTried, placement.Piece);
            valid = WaysValid();
        }

        if (valid)
        {
            Tell(snapshot, placement);
            _candidates++;
        }

        TakeBack(placement, box);
        crossings.CopyTo(_crossings);
        return valid;
    }

    // ---------------------------------------------------------------- what a placement may be

    /// <summary>
    /// Whether a piece there fits: it and the cells beyond its doors within the map, and clashing with none laid, whose cells
    /// it may not lie over, nor a door of either open on the other but where one meets it, nor the Toilet cross where it may
    /// not (candidate_intersects_placed_room, has_geometry_intersection).
    /// </summary>
    /// <param name="piece">A piece not laid.</param>
    /// <param name="at">The cell of the map its own would be counted from.</param>
    private bool Fits(Piece piece, (int X, int Y) at)
    {
        if (at.X + piece.Box.X0 < 0 || at.Y + piece.Box.Y0 < 0 || at.X + piece.Box.X1 >= Size || at.Y + piece.Box.Y1 >= Size)
            return false;
        int faced = 0;
        foreach ((int cellX, int cellY) in piece.Cells)
        {
            (int x, int y) = (cellX + at.X, cellY + at.Y);
            if (_cells[y * Size + x] != None)
                return false;
            faced += _facing[y * Size + x];
        }

        foreach (End end in piece.Ends)
        {
            (int x, int y) = (end.Beyond.X + at.X, end.Beyond.Y + at.Y);
            if (_cells[y * Size + x] == None)
                continue;
            int met = _openAt[EdgeOf(end, at)];
            if (met == None || _ends[met].Way != (end.Way ^ 1) || _ends[met].Kind != end.Kind)
                return false;
            faced--;
        }

        // A door laid that opens on one of its cells is one of those that meet its own.
        if (faced != 0)
            return false;
        Piece toilet = _world.Toilet;
        if (piece != toilet)
            return !_laid[toilet.Id] || !World.Crosses(piece, at, _at[toilet.Id]) || piece.ToiletColumns.Contains(_at[toilet.Id].X - at.X);
        foreach (Piece other in _world.Pieces)
        {
            if (_laid[other.Id] && World.Crosses(other, _at[other.Id], at) && !other.ToiletColumns.Contains(at.X - _at[other.Id].X))
                return false;
        }

        return true;
    }

    /// <summary>How many open ends laid have each cell beyond them.</summary>
    private readonly int[] _facing = new int[Size * Size];

    /// <summary>The place in <see cref="_openAt"/> of the edge an end is on, the same for two ends that meet.</summary>
    /// <param name="end">The end, of a piece laid or not.</param>
    /// <param name="at">The cell of the map its piece's own are counted from.</param>
    private static int EdgeOf(End end, (int X, int Y) at)
    {
        (int x, int y, int upright) = end.Edge;
        return (upright * (Size + 1) + y + at.Y) * (Size + 1) + x + at.X;
    }

    /// <summary>
    /// Whether a placement's area is one not begun, or that of a room it joins (proposal_placement_area_valid), it stays within
    /// the area's width and height, and the Toilet is in the area of the room it crosses (candidate_area_valid).
    /// </summary>
    /// <param name="placement">One not laid, that fits where it is.</param>
    private bool AreaTakes(Placement placement)
    {
        (Piece piece, (int X, int Y) at, int area) = placement;
        bool takes = _sizes[area] == 0;
        foreach (End end in piece.Ends)
            takes |= _openAt[EdgeOf(end, at)] is >= 0 and int met && _area[_ends[met].Piece.Id] == area;
        if (!takes)
            return false;
        (int x0, int y0, int x1, int y1) = BoxWith(placement);
        if (x1 - x0 >= ModelSettings.AreaWidth || y1 - y0 >= ModelSettings.AreaHeight)
            return false;
        Piece toilet = _world.Toilet;
        if (piece != toilet)
            return !_laid[toilet.Id] || _area[toilet.Id] == area || !World.Crosses(piece, at, _at[toilet.Id]);
        foreach (Piece other in _world.Pieces)
        {
            if (_laid[other.Id] && _area[other.Id] != area && World.Crosses(other, _at[other.Id], at))
                return false;
        }

        return true;
    }

    /// <summary>The box an area would have with a placement in it, its corners' cells within it.</summary>
    /// <param name="placement">One not laid, in the area it is asked of; an area not begun has its box alone.</param>
    private (int X0, int Y0, int X1, int Y1) BoxWith(Placement placement)
    {
        (int x0, int y0, int x1, int y1) = placement.Piece.Box;
        (x0, y0, x1, y1) = (x0 + placement.At.X, y0 + placement.At.Y, x1 + placement.At.X, y1 + placement.At.Y);
        (int X0, int Y0, int X1, int Y1) box = _boxes[placement.Area];
        return _sizes[placement.Area] == 0 ? (x0, y0, x1, y1) : (Math.Min(box.X0, x0), Math.Min(box.Y0, y0), Math.Max(box.X1, x1), Math.Max(box.Y1, y1));
    }

    /// <summary>Whether a placement would put two rooms to save in, or two with a refill station, joined or one room apart (connects_nearby_rooms).</summary>
    /// <param name="placement">One not laid; the rooms it would be joined to are left in <see cref="_beside"/>.</param>
    private bool PutsNear(Placement placement)
    {
        // The rooms laid that it would be joined to, each once.
        _beside.Clear();
        foreach (End end in placement.Piece.Ends)
        {
            if (_openAt[EdgeOf(end, placement.At)] is >= 0 and int met && !_beside.Contains(_ends[met].Piece))
                _beside.Add(_ends[met].Piece);
        }

        return Near(placement.Piece, static piece => piece.HasSave) || Near(placement.Piece, static piece => piece.HasRefillStation);
    }

    /// <summary>Whether two rooms with a thing would be joined, or one room apart, were a piece joined to the rooms in <see cref="_beside"/>.</summary>
    /// <param name="piece">The piece, which may have the thing itself or come between two that do.</param>
    /// <param name="has">Whether a room has the thing asked of.</param>
    private bool Near(Piece piece, Func<Piece, bool> has)
    {
        int beside = 0;
        foreach (Piece other in _beside)
        {
            if (has(other))
                beside++;
            if (!has(piece))
                continue;
            foreach (End end in other.Ends)
            {
                if (_joined[end.Id] != None && has(_ends[_joined[end.Id]].Piece))
                    return true;
            }
        }

        return beside > (has(piece) ? 0 : 1);
    }

    /// <summary>Whether a placement would give the area of Phantoon's rooms a map station besides the Wrecked Ship's own (violates_phantoon_map_station_area).</summary>
    /// <param name="placement">One not laid: one of Phantoon's rooms, one with a map station, or any other, which never would.</param>
    private bool PutsStationsTogether(Placement placement)
    {
        Piece map = _world.PhantoonMap;
        return placement.Piece.IsPhantoons
            ? _stations[placement.Area] > (_laid[map.Id] && _area[map.Id] == placement.Area ? 1 : 0)
            : placement.Piece.HasMapStation && (placement.Area == map.Landmark || IsPhantoonsArea(_world.PhantoonBoss) || IsPhantoonsArea(map) || IsPhantoonsArea(_world.PhantoonSave));

        bool IsPhantoonsArea(Piece piece) => _laid[piece.Id] && _area[piece.Id] == placement.Area;
    }

    // ---------------------------------------------------------------- what a map may be

    /// <summary>Whether a room not laid fits where it would meet each open end (door_outcome).</summary>
    private bool DoorsValid()
    {
        for (int at = 0; at < _ends.Length; at++)
        {
            End end = _ends[at];
            if (!_laid[end.Piece.Id] || _joined[at] != None)
                continue;
            (int x, int y) = (end.Beyond.X + _at[end.Piece.Id].X, end.Beyond.Y + _at[end.Piece.Id].Y);
            bool met = false;
            // The one last found to fit it is tried first: most often it does still.
            for (int tries = 0; tries < end.Compatible.Length; tries++)
            {
                int index = (_fits[at] + tries) % end.Compatible.Length;
                End other = end.Compatible[index];
                if (!_laid[other.Piece.Id] && Fits(other.Piece, (x - other.At.X, y - other.At.Y)))
                {
                    (met, _fits[at]) = (true, index);
                    break;
                }
            }

            if (!met)
                return false;
        }

        return true;
    }

    /// <summary>
    /// Whether each way a room of several parts lacks is given by the map within <see cref="ModelSettings.MostReturn"/> doors,
    /// or may yet be: out by one open end and back by another, two doors more (connection_outcome, return_distance_outcome).
    /// </summary>
    private bool WaysValid()
    {
        foreach (MissingWay way in _world.Missing)
        {
            if (!_laid[way.Piece.Id] || _tried[way.From, way.To] <= ModelSettings.MostReturn)
                continue;
            if (_tried.ToOpen[way.From] + _tried.FromOpen[way.To] + 2 > ModelSettings.MostReturn)
                return false;
        }

        return true;
    }

    /// <summary>How many rooms the Toilet crosses, and the last of them: one at most of a valid map and one of a whole one (toilet_outcome); none while it is not laid.</summary>
    private (int Count, int Last) ToiletCrosses()
    {
        Piece toilet = _world.Toilet;
        (int count, int last) = (0, None);
        if (!_laid[toilet.Id])
            return (count, last);
        foreach (Piece piece in _world.Pieces)
        {
            if (piece != toilet && _laid[piece.Id] && World.Crosses(piece, _at[piece.Id], _at[toilet.Id]))
                (count, last) = (count + 1, piece.Id);
        }

        return (count, last);
    }

    /// <summary>Whether Phantoon's room and the Wrecked Ship's map room are joined to one room between them; null where they may yet be (phantoon_pair_outcome).</summary>
    private bool? PhantoonsShare()
    {
        Piece? boss = Neighbour(_world.PhantoonBoss), map = Neighbour(_world.PhantoonMap);
        if (boss is null && map is null)
            return null;
        if (boss is not null && map is not null)
            return boss == map;
        Piece beside = (boss ?? map)!, wanted = boss is null ? _world.PhantoonBoss : _world.PhantoonMap;
        if (_laid[wanted.Id])
            return false;
        int way = wanted.Ends.Single().Way ^ 1;
        return beside.Ends.Any(end => end.Way == way && _joined[end.Id] == None) ? null : false;
    }

    /// <summary>The room a room of one door is joined to; null while it is not laid or its door is open.</summary>
    /// <param name="piece">A room with one end alone, as Phantoon's and the Wrecked Ship's map room are.</param>
    private Piece? Neighbour(Piece piece) =>
        _laid[piece.Id] && _joined[piece.Ends.Single().Id] is >= 0 and int met ? _ends[met].Piece : null;

    /// <summary>Whether Phantoon's three rooms are in one area; null where they may yet be (phantoon_area_outcome).</summary>
    private bool? PhantoonsTogether()
    {
        (int laid, int area) = (0, None);
        foreach (Piece piece in (ReadOnlySpan<Piece>)[_world.PhantoonBoss, _world.PhantoonMap, _world.PhantoonSave])
        {
            if (!_laid[piece.Id])
                continue;
            if (laid++ > 0 && _area[piece.Id] != area)
                return false;
            area = _area[piece.Id];
        }

        return laid == 3 ? true : laid > 0 && !IsOpen(area) ? false : null;
    }

    /// <summary>Whether an area may grow yet: whether an end of one of its rooms is joined to none.</summary>
    /// <param name="area">The area's number.</param>
    private bool IsOpen(int area)
    {
        for (int at = 0; at < _ends.Length; at++)
        {
            if (_joined[at] == None && _laid[_ends[at].Piece.Id] && _area[_ends[at].Piece.Id] == area)
                return true;
        }

        return false;
    }

    /// <summary>Whether every room kept in an area (<see cref="Piece.Landmark"/>) is laid.</summary>
    /// <param name="area">The area's number.</param>
    private bool LandmarksLaid(int area)
    {
        foreach (Piece piece in _world.Pieces)
        {
            if (piece.Landmark == area && !_laid[piece.Id])
                return false;
        }

        return true;
    }

    /// <summary>
    /// Whether each area is of a size it may be, with one map station and the rooms it is to have, or may yet be: one none of
    /// whose ends is open any more grows no more (area_bucket_outcomes, vanilla_area_outcomes).
    /// </summary>
    private bool AreasValid()
    {
        foreach (Piece piece in _world.Pieces)
        {
            if (piece.Landmark != None && _laid[piece.Id] && _area[piece.Id] != piece.Landmark)
                return false;
        }

        for (int area = 0; area < _sizes.Length; area++)
        {
            if (_sizes[area] > ModelSettings.MostArea || _stations[area] > 1)
                return false;
            if (_sizes[area] > 0 && (_sizes[area] < ModelSettings.LeastArea || _stations[area] != 1 || !LandmarksLaid(area)) && !IsOpen(area))
                return false;
        }

        return true;
    }

    // ---------------------------------------------------------------- laying

    /// <summary>Finds the ends of the rooms laid that are joined to none, in the order of the edges they are on.</summary>
    /// <param name="open">The list they are put in, emptied first.</param>
    private void FindOpen(List<End> open)
    {
        open.Clear();
        for (int at = 0; at < _ends.Length; at++)
        {
            if (_joined[at] == None && _laid[_ends[at].Piece.Id])
                open.Add(_ends[at]);
        }

        open.Sort((one, other) => Order(one).CompareTo(Order(other)));

        // By the edge it is on: across, then down, those passed sideways first.
        (int, int, int) Order(End end)
        {
            (int x, int y, int upright) = end.Edge;
            (int X, int Y) at = _at[end.Piece.Id];
            return (x + at.X, y + at.Y, upright);
        }
    }

    /// <summary>Lays a placement in all but the distances and the list of open ends: its cells, its area and the doors it meets, which are left in <see cref="_doors"/>.</summary>
    /// <param name="placement">One that fits.</param>
    private void Put(Placement placement)
    {
        (Piece piece, (int X, int Y) at, int area) = placement;
        _boxes[area] = BoxWith(placement);
        (_laid[piece.Id], _at[piece.Id], _area[piece.Id]) = (true, at, area);
        _sizes[area] += piece.Cells.Length;
        _stations[area] += piece.HasMapStation ? 1 : 0;
        Laid++;
        foreach ((int x, int y) in piece.Cells)
            _cells[(y + at.Y) * Size + x + at.X] = piece.Id;
        _doors.Clear();
        foreach (End end in piece.Ends)
        {
            int edge = EdgeOf(end, at);
            if (_openAt[edge] is >= 0 and int met)
            {
                (_openAt[edge], _joined[end.Id], _joined[met]) = (None, met, end.Id);
                Face(_ends[met], -1);
                _doors.Add((end.Part, _ends[met].Part));
                if (_area[_ends[met].Piece.Id] is int other && other != area)
                    _crossings[PairOf(area, other)]++;
            }
            else
            {
                _openAt[edge] = end.Id;
                Face(end, 1);
            }
        }
    }

    /// <summary>Takes a placement back, the last laid; <paramref name="box"/> is its area's box without it.</summary>
    /// <param name="placement">The one last put; how many doors join each two areas is left to be put back by whoever tried it.</param>
    /// <param name="box">The box its area had, which goes unused where the area is left with no room.</param>
    private void TakeBack(Placement placement, (int, int, int, int) box)
    {
        (Piece piece, (int X, int Y) at, int area) = placement;
        foreach (End end in piece.Ends)
        {
            int edge = EdgeOf(end, at);
            if (_joined[end.Id] is >= 0 and int met)
            {
                (_openAt[edge], _joined[end.Id], _joined[met]) = (met, None, None);
                Face(_ends[met], 1);
            }
            else
            {
                _openAt[edge] = None;
                Face(end, -1);
            }
        }

        foreach ((int x, int y) in piece.Cells)
            _cells[(y + at.Y) * Size + x + at.X] = None;
        Laid--;
        _stations[area] -= piece.HasMapStation ? 1 : 0;
        _sizes[area] -= piece.Cells.Length;
        _boxes[area] = _sizes[area] == 0 ? default : box;
        (_laid[piece.Id], _at[piece.Id], _area[piece.Id]) = (false, default, World.Areas.Length);
    }

    /// <summary>Counts an open end, or one no longer open, at the cell beyond it (<see cref="_facing"/>).</summary>
    /// <param name="end">An end of a piece laid.</param>
    /// <param name="by">One for an end opened, and -1 for one joined or taken back.</param>
    private void Face(End end, int by)
    {
        (int X, int Y) at = _at[end.Piece.Id];
        _facing[(end.Beyond.Y + at.Y) * Size + end.Beyond.X + at.X] += by;
    }

    /// <summary>The place in <see cref="_crossings"/> of two areas, whichever is given first.</summary>
    /// <param name="one">The number of one.</param>
    /// <param name="other">The number of another.</param>
    private static int PairOf(int one, int other)
    {
        (int low, int high) = (Math.Min(one, other), Math.Max(one, other));
        return low * (2 * World.Areas.Length - low - 1) / 2 + high - low - 1;
    }

    /// <summary>Adds the piece last put to distances and to where Samus gets from the start, its doors in order (step_impl).</summary>
    /// <param name="distances">Those it is added to: the map's own, or those a candidate is tried on.</param>
    /// <param name="start">Where Samus gets to that it is added to, of the same two.</param>
    /// <param name="piece">The piece last put, its doors in <see cref="_doors"/>.</param>
    private void AddTo(Distances distances, StartReach start, Piece piece)
    {
        distances.Add(piece, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_doors));
        foreach (End end in piece.Ends)
        {
            if (_joined[end.Id] is >= 0 and int met)
                distances.RemoveOpen(_ends[met].Part);
            else
                distances.AddOpen(end.Part);
        }

        start.Add(piece.Id, _joined);
    }

    // ---------------------------------------------------------------- what the model is told

    /// <summary>Tells of the map as it is with a placement laid, its distances those of <see cref="_tried"/> (feature_plan_with_occupancy).</summary>
    /// <param name="snapshot">What is told, written over but for <see cref="Snapshot.Undecided"/>, which is of the map before.</param>
    /// <param name="placement">The candidate, put on the map as this is called.</param>
    private void Tell(Snapshot snapshot, Placement placement)
    {
        int areas = World.Areas.Length, step = Laid - 1;
        snapshot.Placement = placement;
        for (int piece = 0; piece < _laid.Length; piece++)
        {
            snapshot.Unused[piece] = _laid[piece] ? (byte)0 : (byte)1;
            (snapshot.X[piece], snapshot.Y[piece]) = ((sbyte)_at[piece].X, (sbyte)_at[piece].Y);
            snapshot.Area[piece] = (byte)_area[piece];
        }

        int begun = _sizes.Count(size => size > 0);
        snapshot.ToCome = (begun < areas, Laid < _world.Pieces.Length);
        snapshot.Price = _prices.OfRoomAtStep(placement.Piece.Id, step) + _prices.OfRoomInArea(placement.Piece.Id, placement.Area)
            + (_sizes[placement.Area] == placement.Piece.Cells.Length ? _prices.OfAreaInOrder(begun - 1, placement.Area) : 0);

        TellDistances(snapshot.Distances);
        for (int area = 0; area < areas; area++)
        {
            (int x0, int y0, int x1, int y1) = _boxes[area];
            ReadOnlySpan<int> told = [_sizes[area] > 0 ? 1 : 0, x0, x1, y0, y1, _sizes[area], _stations[area]];
            for (int at = 0; at < told.Length; at++)
                snapshot.Areas[at * areas + area] = (short)told[at];
        }

        snapshot.Areas[^1] = (short)_crossings.Sum();
        for (int end = 0; end < _ends.Length; end++)
            snapshot.Match[end] = (short)(_joined[end] == None ? None : _joined[end] - _world.FirstEnd[_ends[end].Way ^ 1]);
        (int crossed, int room) = ToiletCrosses();
        snapshot.Crossed = crossed == 1 ? room : None;
        TellKnown(snapshot.Known);
        TellRows(snapshot);
        TellWays(snapshot.Ways);
        TellNears(snapshot.Nears);
    }

    /// <summary>Tells how far each part is to and from the farthest, the nearest save, refill and open end, and which of those to saves and refills are final.</summary>
    /// <param name="told">What is written over, as <see cref="Snapshot.Distances"/> says.</param>
    private void TellDistances(Span<byte> told)
    {
        Distances far = _tried;
        int parts = _world.PartCount, row = 0;
        Copy(far.ToFarthest, told);
        Copy(far.FromFarthest, told);
        Copy(far.Save.To, told);
        Copy(far.Save.From, told);
        Copy(far.Refill.To, told);
        Copy(far.Refill.From, told);
        Copy(far.ToOpen, told);
        Copy(far.FromOpen, told);
        told[(row * parts)..].Clear();
        foreach (int part in far.Active)
        {
            told[row * parts + part] = Final(far.Save.To[part], far.ToOpen[part]);
            told[(row + 1) * parts + part] = Final(far.Save.From[part], far.FromOpen[part]);
            told[(row + 2) * parts + part] = Final(far.Refill.To[part], far.ToOpen[part]);
            told[(row + 3) * parts + part] = Final(far.Refill.From[part], far.FromOpen[part]);
        }

        void Copy(byte[] distances, Span<byte> told)
        {
            for (int part = 0; part < parts; part++)
                told[row * parts + part] = (byte)(distances[part] == Distances.None ? 0 : distances[part] + 1);
            row++;
        }

        // A distance no open end can shorten any more is final, and told as two more; that there is none, and will be, as one.
        static byte Final(byte now, byte open) => (byte)(
            now != Distances.None && now <= open ? Math.Min((int)now, 253) + 2
            : now == Distances.None && open == Distances.None ? 1
            : 0);
    }

    /// <summary>Tells what of the map can turn out no other way, whatever is laid after.</summary>
    /// <param name="told">What is written over, in the order <see cref="Snapshot.KnownCount"/> says; both numbers of a thing are none while it is open.</param>
    /// <exception cref="InvalidOperationException">What is told is not as long as it is to be.</exception>
    private void TellKnown(Span<byte> told)
    {
        told.Clear();
        int at = 0;
        foreach (int crossings in _crossings)
            told[at++] = crossings > 0 ? (byte)1 : (byte)0;
        foreach (MissingWay way in _world.Missing)
            Outcome(told, _laid[way.Piece.Id] && _tried[way.From, way.To] != Distances.None ? 0 : None);
        foreach (MissingWay way in _world.Missing)
            Outcome(told, _laid[way.Piece.Id] && _tried[way.From, way.To] <= ModelSettings.MostReturn ? 0 : None);
        Outcome(told, None); // the Toilet's, known only of a whole map
        Outcome(told, PhantoonsShare() == true ? 0 : None);
        Outcome(told, PhantoonsTogether() == true ? 0 : None);
        for (int area = 0; area < _sizes.Length; area++)
            Outcome(told, LandmarksLaid(area) ? 0 : None);
        Span<bool> closed = stackalloc bool[_sizes.Length];
        for (int area = 0; area < closed.Length; area++)
            closed[area] = _sizes[area] > 0 && !IsOpen(area);
        for (int what = 0; what < 2; what++)
        {
            // Of size and of map stations: too few, right, or too many. An area closed has them right, the map being valid.
            foreach (bool done in closed)
            {
                told[at + 1] = done ? (byte)1 : (byte)0;
                at += 3;
            }
        }

        foreach (Piece piece in _world.Pieces)
        {
            if (piece.Water > 0)
                InArea(told, closed, piece, ModelSettings.Maridia);
        }

        foreach (Piece piece in _world.Pieces)
        {
            if (piece.Heat > 0)
                InArea(told, closed, piece, ModelSettings.Norfair);
        }

        // How far apart its parts are, and that no two saves or stations are near, are known only of a whole map.
        at += 2 * 3;
        if (at != told.Length)
            throw new InvalidOperationException($"{at} things known of a map are told, not {told.Length}.");

        void InArea(Span<byte> told, ReadOnlySpan<bool> closed, Piece piece, int area) =>
            Outcome(told, _laid[piece.Id] ? (_area[piece.Id] == area ? 1 : 0) : closed[area] ? 0 : None);

        void Outcome(Span<byte> told, int outcome)
        {
            if (outcome != None)
                told[at + outcome] = 1;
            at += 2;
        }
    }

    /// <summary>Tells of each open end, and whether an item can be got to and come back from; and finds the first open end of each part.</summary>
    /// <param name="snapshot">What is told: its open ends and <see cref="Snapshot.NoItem"/> are written over.</param>
    private void TellRows(Snapshot snapshot)
    {
        snapshot.Rows.Clear();
        FindOpen(_openTried);
        bool hasItem = _startTried.HasItem, isOut = false, isBack = false;
        foreach (End end in _openTried)
        {
            (int outward, int back) = _startTried.At(end.Id);
            (isOut, isBack) = (isOut || outward > 0, isBack || back > 0);
        }

        snapshot.NoItem = hasItem ? 0 : isOut && isBack ? None : 1;
        Array.Fill(_firstRow, None);
        Span<(int Row, int Far)> near = stackalloc (int, int)[Snapshot.Neighbours];
        for (int at = 0; at < _openTried.Count; at++)
        {
            End end = _openTried[at];
            (int x, int y, int upright) = EdgeOn(end);
            if (_firstRow[end.Part] == None)
                _firstRow[end.Part] = at;
            (int outward, int back) = _startTried.At(end.Id);

            // The nearest of the others, the first of those as near.
            near.Fill((None, int.MaxValue));
            for (int other = 0; other < _openTried.Count; other++)
            {
                if (other == at)
                    continue;
                (int otherX, int otherY, _) = EdgeOn(_openTried[other]);
                int far = Math.Abs(otherX - x) + Math.Abs(otherY - y), place = near.Length;
                while (place > 0 && far < near[place - 1].Far)
                    place--;
                if (place == near.Length)
                    continue;
                near[place..^1].CopyTo(near[(place + 1)..]);
                near[place] = (other, far);
            }

            snapshot.Rows.Add(new Snapshot.Row
            {
                X = x, Y = y, Upright = upright, Kind = end.Kind, End = end.Id, Area = _area[end.Piece.Id],
                Reach = snapshot.NoItem == None ? outward * 3 + back : 0,
                Cells = CellsAbout(x, y),
                Near0 = Ways(near[0].Row), Near1 = Ways(near[1].Row), Near2 = Ways(near[2].Row), Near3 = Ways(near[3].Row),
            });

            (int, int) Ways(int other)
            {
                if (other == None)
                    return (None, 0);
                int part = _openTried[other].Part;
                bool there = _tried[end.Part, part] != Distances.None, here = _tried[part, end.Part] != Distances.None;
                return (other, (there && here ? 1 : 0) | (there ? 2 : 0) | (here ? 4 : 0));
            }
        }

        (int X, int Y, int Upright) EdgeOn(End end)
        {
            (int x, int y, int upright) = end.Edge;
            (int X, int Y) by = _at[end.Piece.Id];
            return (x + by.X, y + by.Y, upright);
        }
    }

    /// <summary>Which of the cells about an edge are taken, row by row, a bit each.</summary>
    /// <param name="x">The column of the cell right of the edge, or over or under it: four columns before it are told of, and three after.</param>
    /// <param name="y">The row of the cell under the edge, or beside it, likewise; cells off the map are told as free.</param>
    private ulong CellsAbout(int x, int y)
    {
        const int window = Snapshot.Window;
        ulong cells = 0;
        for (int down = 0; down < window; down++)
        {
            for (int across = 0; across < window; across++)
            {
                (int cellX, int cellY) = (x - window / 2 + across, y - window / 2 + down);
                if ((uint)cellX < Size && (uint)cellY < Size && _cells[cellY * Size + cellX] != None)
                    cells |= 1ul << (down * window + across);
            }
        }

        return cells;
    }

    /// <summary>Tells of each way a room laid lacks that two open ends might give, or give by fewer doors than the map does.</summary>
    /// <param name="told">The list they are put in, emptied first.</param>
    private void TellWays(List<Snapshot.WayQuery> told)
    {
        told.Clear();
        for (int missing = 0; missing < _world.Missing.Length; missing++)
        {
            (Piece piece, int from, int to) = _world.Missing[missing];
            if (!_laid[piece.Id] || _tried.ToOpenPart[from] == None || _tried.FromOpenPart[to] == None)
                continue;
            int now = _tried[from, to], toOut = _tried.ToOpen[from], fromBack = _tried.FromOpen[to];
            if (now == Distances.None || toOut + fromBack + 2 < now)
                told.Add(new Snapshot.WayQuery(missing, _firstRow[_tried.ToOpenPart[from]], _firstRow[_tried.FromOpenPart[to]], toOut, fromBack, now));
        }
    }

    /// <summary>Tells of each part an open end might bring nearer a save or a refill, once for both ways where it is by the same end and as far.</summary>
    /// <param name="told">The list they are put in, emptied first.</param>
    private void TellNears(List<Snapshot.NearQuery> told)
    {
        told.Clear();
        Distances far = _tried;
        foreach (int part in far.Active)
        {
            // To the part, by the open end nearest it that leads to it; and from it, by the nearest it leads to.
            Snapshot.NearQuery to = Query(part, far.FromOpen[part], far.FromOpenPart[part]), from = Query(part, far.ToOpen[part], far.ToOpenPart[part]);
            if (Shortens(to, far.Save.From[part]))
                (to.Targets, to.SaveTo) = (to.Targets | 1, far.Save.From[part]);
            if (Shortens(from, far.Save.To[part]))
                (from.Targets, from.SaveFrom) = (from.Targets | 2, far.Save.To[part]);
            if (Shortens(to, far.Refill.From[part]))
                (to.Targets, to.RefillTo) = (to.Targets | 4, far.Refill.From[part]);
            if (Shortens(from, far.Refill.To[part]))
                (from.Targets, from.RefillFrom) = (from.Targets | 8, far.Refill.To[part]);
            if (to.Targets != 0 && from.Targets != 0 && to.Row == from.Row && to.Distance == from.Distance)
            {
                (to.Targets, to.SaveFrom, to.RefillFrom) = (to.Targets | from.Targets, from.SaveFrom, from.RefillFrom);
                told.Add(to);
                continue;
            }

            if (from.Targets != 0)
                told.Add(from);
            if (to.Targets != 0)
                told.Add(to);
        }

        Snapshot.NearQuery Query(int part, byte distance, int open) => new()
        {
            Part = part, Distance = distance, Row = distance == Distances.None ? None : _firstRow[open],
            SaveTo = Distances.None, SaveFrom = Distances.None, RefillTo = Distances.None, RefillFrom = Distances.None,
        };

        static bool Shortens(Snapshot.NearQuery query, byte now) => query.Row != None && (now == Distances.None || query.Distance + 1 < now);
    }

    // ---------------------------------------------------------------- the map written

    /// <summary>The map as the pool holds it: where every room lies, each area moved to the middle of its own map, and where every exit leads.</summary>
    public PoolMap Written()
    {
        // An area's own map is 64 cells by 32, its first row left clear.
        const int width = 64, height = 31, firstRow = 1;
        var boxes = new (int X0, int Y0, int X1, int Y1)[World.Areas.Length];
        Array.Fill(boxes, (Size, Size, -1, -1));
        foreach (Piece piece in _world.Pieces)
        {
            ref (int X0, int Y0, int X1, int Y1) box = ref boxes[_area[piece.Id]];
            (int X, int Y) by = _at[piece.Id];
            foreach ((int x, int y) in piece.Cells)
                box = (Math.Min(box.X0, x + by.X), Math.Min(box.Y0, y + by.Y), Math.Max(box.X1, x + by.X), Math.Max(box.Y1, y + by.Y));
        }

        var places = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (Piece piece in _world.Pieces)
        {
            (int x0, int y0, int x1, int y1) = boxes[_area[piece.Id]];
            (int X, int Y) shift = ((width - (x1 - x0 + 1)) / 2 - x0, firstRow + (height - (y1 - y0 + 1)) / 2 - y0);
            foreach ((Room room, (int X, int Y) at) in piece.Rooms)
                places[PoolMap.NameOf(room.Scene)] = $"{World.Areas[_area[piece.Id]]}|{at.X + _at[piece.Id].X + shift.X}|{at.Y + _at[piece.Id].Y + shift.Y}";
        }

        foreach (Room room in _world.Kept)
            places[PoolMap.NameOf(room.Scene)] = $"{room.Area}|{room.Cell.X}|{room.Cell.Y}";

        int[] all = [.. _world.Fixed];
        foreach (End end in _ends)
            all[end.Exit.Id] = _ends[_joined[end.Id]].Exit.Id;
        foreach ((int exit, int main) in _world.Follows)
            all[exit] = all[main];
        var leads = new SortedDictionary<string, string>(StringComparer.Ordinal);
        List<Exit> exits = _world.Scenes.Exits;
        for (int exit = 0; exit < all.Length; exit++)
        {
            if (all[exit] != None)
                leads[$"{PoolMap.NameOf(exits[exit].Room)}|{exits[exit].Name}"] = $"{PoolMap.NameOf(exits[all[exit]].Room)}|{exits[all[exit]].Name}";
        }

        var map = new PoolMap();
        foreach ((string room, string place) in places)
            map.Places[room] = place;
        foreach ((string exit, string to) in leads)
            map.Leads[exit] = to;
        return map;
    }
}
