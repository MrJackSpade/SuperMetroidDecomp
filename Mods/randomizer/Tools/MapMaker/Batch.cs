using TorchSharp;
using static TorchSharp.torch;

namespace MapMaker;

/// <summary>Many maps told of at once (<see cref="Snapshot"/>), as the tensors the model reads, on its device.</summary>
internal sealed class Batch : IDisposable
{
    /// <summary>Every tensor sent to the device, to be let go of together.</summary>
    private readonly List<Tensor> _all = [];

    /// <summary>Lays the maps' numbers one map after another and sends them to the device.</summary>
    /// <param name="world">The rooms the maps are of, which say how long each map's lists are.</param>
    /// <param name="maps">The maps, at least one; a map's place here is its number in the tensors.</param>
    /// <param name="device">Where the model reckons.</param>
    public Batch(World world, IReadOnlyList<Snapshot> maps, Device device)
    {
        Device = device;
        Maps = maps.Count;
        int rooms = world.Pieces.Length, ends = world.Ends.Length, areas = World.Areas.Length;
        Unused = Told<byte>(rooms, static (map, into) => map.Unused.CopyTo(into));
        X = Told<sbyte>(rooms, static (map, into) => map.X.CopyTo(into)).to(ScalarType.Int64);
        Y = Told<sbyte>(rooms, static (map, into) => map.Y.CopyTo(into)).to(ScalarType.Int64);
        Area = Told<byte>(rooms, static (map, into) => map.Area.CopyTo(into)).to(ScalarType.Int64);
        Distances = Told<byte>(Snapshot.DistanceRows * world.PartCount, static (map, into) => map.Distances.CopyTo(into)).to(ScalarType.Int64);
        Areas = Told<short>(areas * 7 + 1, static (map, into) => map.Areas.CopyTo(into));
        Match = Told<short>(ends, static (map, into) => map.Match.CopyTo(into)).to(ScalarType.Int64);
        MatchEnd = torch.where(Match.ge(0), Match + Send(world.Ends.Select(end => (long)world.FirstEnd[end.Way ^ 1]).ToArray(), [ends]), Match);
        Known = Told<byte>(Snapshot.KnownCount(world), static (map, into) => map.Known.CopyTo(into));
        Undecided = Told<byte>(2 + areas, static (map, into) => map.Undecided.CopyTo(into));
        Crossed = Each(map => (long)map.Crossed);
        NoItem = Each(map => (long)map.NoItem);
        Price = Each(map => map.Price);
        AreasToCome = Each(map => map.ToCome.Areas ? 1f : 0);
        RoomsToCome = Each(map => map.ToCome.Rooms ? 1f : 0);
        RowCount = Each(map => (long)map.Rows.Count);
        FirstRow = RowCount.cumsum(0) - RowCount;

        (int Map, Snapshot.Row Row)[] rows = [.. maps.SelectMany((map, at) => map.Rows.Select(row => (at, row)))];
        Tensor OfRow(Func<Snapshot.Row, long> what) => Send(Array.ConvertAll(rows, each => what(each.Row)), [rows.Length]);
        MapOfRow = Send(Array.ConvertAll(rows, each => (long)each.Map), [rows.Length]);
        PlaceOfRow = Send(maps.SelectMany(map => Enumerable.Range(0, map.Rows.Count).Select(place => (long)place)).ToArray(), [rows.Length]);
        MostRows = maps.Max(map => map.Rows.Count);
        RowX = OfRow(row => row.X);
        RowY = OfRow(row => row.Y);
        RowUpright = OfRow(row => row.Upright);
        RowKind = OfRow(row => row.Kind);
        RowEnd = OfRow(row => row.End);
        RowArea = OfRow(row => row.Area);
        RowReach = OfRow(row => row.Reach);
        Near = Send(rows.SelectMany(each => (long[])[each.Row.Near0.Row, each.Row.Near1.Row, each.Row.Near2.Row, each.Row.Near3.Row]).ToArray(), [rows.Length, Snapshot.Neighbours]);
        NearWays = Send(rows.SelectMany(each => (long[])[each.Row.Near0.Ways, each.Row.Near1.Ways, each.Row.Near2.Ways, each.Row.Near3.Ways]).ToArray(), [rows.Length, Snapshot.Neighbours]);
        const int cells = Snapshot.Window * Snapshot.Window;
        byte[] about = new byte[rows.Length * cells];
        for (int row = 0; row < rows.Length; row++)
        {
            for (int cell = 0; cell < cells; cell++)
                about[row * cells + cell] = (byte)((rows[row].Row.Cells >> cell) & 1);
        }

        CellsAbout = Send(about, [rows.Length, cells]);

        (int Map, Snapshot.WayQuery Way)[] ways = [.. maps.SelectMany((map, at) => map.Ways.Select(way => (at, way)))];
        Tensor OfWay(Func<Snapshot.WayQuery, long> what) => Send(Array.ConvertAll(ways, each => what(each.Way)), [ways.Length]);
        WayMap = Send(Array.ConvertAll(ways, each => (long)each.Map), [ways.Length]);
        WayMissing = OfWay(way => way.Missing);
        WayOut = OfWay(way => way.Out);
        WayBack = OfWay(way => way.Back);
        WayToOut = OfWay(way => way.ToOut);
        WayFromBack = OfWay(way => way.FromBack);
        WayNow = OfWay(way => way.Now);

        (int Map, Snapshot.NearQuery Near)[] nears = [.. maps.SelectMany((map, at) => map.Nears.Select(near => (at, near)))];
        Tensor OfNear(Func<Snapshot.NearQuery, long> what) => Send(Array.ConvertAll(nears, each => what(each.Near)), [nears.Length]);
        NearMap = Send(Array.ConvertAll(nears, each => (long)each.Map), [nears.Length]);
        NearPart = OfNear(near => near.Part);
        NearRow = OfNear(near => near.Row);
        NearDistance = OfNear(near => near.Distance);
        NearTargets = OfNear(near => near.Targets);
        NearNow = Send(nears.SelectMany(each => (long[])[each.Near.SaveTo, each.Near.SaveFrom, each.Near.RefillTo, each.Near.RefillFrom]).ToArray(), [nears.Length, 4]);

        Tensor Told<T>(int width, Action<Snapshot, Span<T>> tell) where T : unmanaged
        {
            T[] all = new T[maps.Count * width];
            _ = Parallel.For(0, maps.Count, map => tell(maps[map], all.AsSpan(map * width, width)));
            return Send(all, [maps.Count, width]);
        }

        Tensor Each<T>(Func<Snapshot, T> what) where T : unmanaged => Send(maps.Select(what).ToArray(), [maps.Count]);
    }

    /// <summary>Where the tensors are, and what is reckoned with them must be.</summary>
    public Device Device { get; }

    /// <summary>How many maps there are.</summary>
    public int Maps { get; }

    // Of each map.
    /// <summary>Whether each room is yet to be laid (<see cref="Snapshot.Unused"/>), a row for each map.</summary>
    public Tensor Unused { get; }

    /// <summary>The column of the map each room's first cell is in; 0 for one not laid.</summary>
    public Tensor X { get; }

    /// <summary>The row of the map each room's first cell is in; 0 for one not laid.</summary>
    public Tensor Y { get; }

    /// <summary>The number of the area each room is in, six for one not laid.</summary>
    public Tensor Area { get; }

    /// <summary>The distances of every part, twelve lists of them one after another (<see cref="Snapshot.Distances"/>).</summary>
    public Tensor Distances { get; }

    /// <summary>What is told of the areas (<see cref="Snapshot.Areas"/>).</summary>
    public Tensor Areas { get; }

    /// <summary>What each end is joined to: by its place among those left the other way, and by its number; -1 for none.</summary>
    public Tensor Match { get; }

    /// <summary>The number among every end of what each end is joined to; -1 for one joined to none.</summary>
    public Tensor MatchEnd { get; }

    /// <summary>What of each map is known already, a one or none for each thing (<see cref="Snapshot.Known"/>).</summary>
    public Tensor Known { get; }

    /// <summary>What was open of each map before its last room (<see cref="Snapshot.Undecided"/>), whose turning out right is worth something still.</summary>
    public Tensor Undecided { get; }

    /// <summary>The room the Toilet crosses on each map; -1 for none.</summary>
    public Tensor Crossed { get; }

    /// <summary>Whether an item can be reached and come back from on each map: 0 that it can, 1 that it cannot, -1 not known.</summary>
    public Tensor NoItem { get; }

    /// <summary>The price of the last room laid on each map (<see cref="Snapshot.Price"/>).</summary>
    public Tensor Price { get; }

    /// <summary>One for each map with an area yet to be begun, and none for the others.</summary>
    public Tensor AreasToCome { get; }

    /// <summary>One for each map with a room yet to be laid, and none for the others.</summary>
    public Tensor RoomsToCome { get; }

    /// <summary>How many open ends each map has.</summary>
    public Tensor RowCount { get; }

    /// <summary>Where each map's open ends begin among those of every map.</summary>
    public Tensor FirstRow { get; }

    // Of each open end, those of one map after another's.

    /// <summary>The number of the map each open end is of.</summary>
    public Tensor MapOfRow { get; }

    /// <summary>Which of its map's open ends each is, and the most any map has.</summary>
    public Tensor PlaceOfRow { get; }

    /// <summary>The most open ends any of the maps has.</summary>
    public int MostRows { get; }

    /// <summary>The column of the map the edge each open end is on is at the left of.</summary>
    public Tensor RowX { get; }

    /// <summary>The row of the map the edge each open end is on is at the top of.</summary>
    public Tensor RowY { get; }

    /// <summary>One for each open end passed up or down, and none for one passed sideways.</summary>
    public Tensor RowUpright { get; }

    /// <summary>The kind of each open end: 0 a door, 1 an elevator's, 2 sand's.</summary>
    public Tensor RowKind { get; }

    /// <summary>The number of each open end among every end.</summary>
    public Tensor RowEnd { get; }

    /// <summary>The number of the area each open end's room is in.</summary>
    public Tensor RowArea { get; }

    /// <summary>How each open end is got to from where Samus begins and come back from (<see cref="Snapshot.Row.Reach"/>).</summary>
    public Tensor RowReach { get; }

    /// <summary>Whether each of the 64 cells about each open end is taken, row by row.</summary>
    public Tensor CellsAbout { get; }

    /// <summary>The four open ends nearest each, by their places among its map's own; -1 where there are fewer.</summary>
    public Tensor Near { get; }

    /// <summary>Which ways lead between each open end and each of those four: 1 both, 2 to it, 4 from it, added together.</summary>
    public Tensor NearWays { get; }

    // Of each way a room lacks that the map might give.

    /// <summary>The number of the map each way is lacking on.</summary>
    public Tensor WayMap { get; }

    /// <summary>Which of the ways the rooms lack each is, by its place in <see cref="World.Missing"/>.</summary>
    public Tensor WayMissing { get; }

    /// <summary>The open end each might go out by, by its place among its map's own.</summary>
    public Tensor WayOut { get; }

    /// <summary>The open end each might come back by, by its place among its map's own.</summary>
    public Tensor WayBack { get; }

    /// <summary>How many doors are passed from where each way begins to the end it goes out by.</summary>
    public Tensor WayToOut { get; }

    /// <summary>How many doors are passed from the end each way comes back by to where it is to lead.</summary>
    public Tensor WayFromBack { get; }

    /// <summary>How many doors each way passes as the map is; <see cref="MapMaker.Distances.None"/> where the map does not give it yet.</summary>
    public Tensor WayNow { get; }

    // Of each part that may come nearer a save or a refill.

    /// <summary>The number of the map each part is on.</summary>
    public Tensor NearMap { get; }

    /// <summary>The number of each part.</summary>
    public Tensor NearPart { get; }

    /// <summary>The open end each might come nearer by, by its place among its map's own.</summary>
    public Tensor NearRow { get; }

    /// <summary>How many doors are passed between each part and that end.</summary>
    public Tensor NearDistance { get; }

    /// <summary>Which of the four each might come nearer: 1 from a save, 2 to a save, 4 from a refill, 8 to a refill, added together.</summary>
    public Tensor NearTargets { get; }

    /// <summary>How far each of the four is now, in that order; <see cref="MapMaker.Distances.None"/> for one with no way, or not asked of.</summary>
    public Tensor NearNow { get; }

    /// <summary>Lets go of every tensor, as the maps have been judged.</summary>
    public void Dispose()
    {
        foreach (Tensor tensor in _all)
            tensor.Dispose();
    }

    /// <summary>Makes a tensor of some numbers on the device, let go of with the rest.</summary>
    /// <typeparam name="T">The numbers' type, which is the tensor's: a byte, signed or not, a short, a long or a float.</typeparam>
    /// <param name="values">The numbers, in the order the tensor holds them.</param>
    /// <param name="shape">How many there are along each of its sides.</param>
    /// <exception cref="ArgumentException">The numbers are of another type.</exception>
    private Tensor Send<T>(T[] values, long[] shape) where T : unmanaged
    {
        Tensor sent = values switch
        {
            byte[] bytes => tensor(bytes, shape, ScalarType.Byte, Device),
            sbyte[] bytes => tensor(bytes, shape, ScalarType.Int8, Device),
            short[] shorts => tensor(shorts, shape, ScalarType.Int16, Device),
            long[] longs => tensor(longs, shape, ScalarType.Int64, Device),
            float[] floats => tensor(floats, shape, ScalarType.Float32, Device),
            _ => throw new ArgumentException($"{typeof(T)} is no number a tensor is of."),
        };
        _all.Add(sent);
        return sent;
    }
}
