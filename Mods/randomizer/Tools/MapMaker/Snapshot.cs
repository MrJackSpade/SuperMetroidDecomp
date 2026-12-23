namespace MapMaker;

/// <summary>
/// A map as it would be with a candidate laid, as Map Rando's model is told it (map-gen's FeaturePlan and the tensors
/// src/engine.rs packs it in): the rooms laid and what of them is known, and each end open.
/// </summary>
/// <param name="world">The rooms the map is of, which say how long each list is.</param>
internal sealed class Snapshot(World world)
{
    /// <summary>How far each part is from others, twelve distances of each in turn.</summary>
    public const int DistanceRows = 12;

    /// <summary>The cells about an open end told of, across and down.</summary>
    public const int Window = 8;

    /// <summary>How many of the open ends nearest it an open end is told of.</summary>
    public const int Neighbours = 4;

    /// <summary>An open end: the edge it is on, its kind, number and area, how it is got to from where Samus begins, the cells about it, and the ends nearest it.</summary>
    public struct Row
    {
        /// <summary>
        /// The edge it is on (<see cref="MapMaker.End.Edge"/>) by the map's cells; its kind and its number among every end; its
        /// area's number; and three times how it is got to from where Samus begins with how it is come back from added, each 0
        /// not, 1 so and 2 so past an item, or 0 where that is settled for the map.
        /// </summary>
        public int X, Y, Upright, Kind, End, Area, Reach;

        /// <summary>Which of the cells about it are taken, row by row from the top left one, a bit each from the lowest.</summary>
        public ulong Cells;

        /// <summary>
        /// The four open ends nearest it, the nearest first: each one's place in <see cref="Rows"/>, -1 for none, and which ways
        /// lead between the two, 1 both, 2 to it and 4 from it, added together.
        /// </summary>
        public (int Row, int Ways) Near0, Near1, Near2, Near3;
    }

    /// <summary>A way a room lacks, which the map might give by two open ends, and how far it is to one and from the other.</summary>
    /// <param name="Missing">Which way it is, by its place in <see cref="World.Missing"/>.</param>
    /// <param name="Out">The open end it might go out by, by its place in <see cref="Rows"/>.</param>
    /// <param name="Back">The open end it might come back by, likewise.</param>
    /// <param name="ToOut">How many doors are passed from where it begins to the one.</param>
    /// <param name="FromBack">How many doors are passed from the other to where it is to lead.</param>
    /// <param name="Now">How many doors it passes as the map is; <see cref="MapMaker.Distances.None"/> where the map does not give it.</param>
    public readonly record struct WayQuery(int Missing, int Out, int Back, int ToOut, int FromBack, int Now);

    /// <summary>A part that might come nearer a save or refill by an open end: which of the four (to it from a save, from it to one, and so of refills), and how far each is now.</summary>
    public struct NearQuery
    {
        /// <summary>
        /// The part's number; the open end's place in <see cref="Rows"/>, -1 for none; how many doors are passed between the
        /// two; and which of the four it might shorten, 1, 2, 4 and 8 in their order, added together.
        /// </summary>
        public int Part, Row, Distance, Targets;

        /// <summary>
        /// How far each of the four is now, to the part and from it: <see cref="MapMaker.Distances.None"/> for one with no way,
        /// or that the end cannot shorten.
        /// </summary>
        public int SaveTo, SaveFrom, RefillTo, RefillFrom;
    }

    /// <summary>One for each room yet to be laid, none for one that is.</summary>
    public byte[] Unused { get; } = new byte[world.Pieces.Length];

    /// <summary>The column of the map each room's own cells are counted from; 0 for one not laid.</summary>
    public sbyte[] X { get; } = new sbyte[world.Pieces.Length];

    /// <summary>The row of the map each room's own cells are counted from; 0 for one not laid.</summary>
    public sbyte[] Y { get; } = new sbyte[world.Pieces.Length];

    /// <summary>The area of each room, six for one not laid.</summary>
    public byte[] Area { get; } = new byte[world.Pieces.Length];

    /// <summary>
    /// Twelve distances of every part, list after list, each written as one more than it is and 0 for no way: to the farthest
    /// and from it, to and from the nearest save, refill and open end. The last four are those of saves and refills again where
    /// they are final: two more than the distance, 1 for no way there will ever be, and 0 for one that may yet change.
    /// </summary>
    public byte[] Distances { get; } = new byte[DistanceRows * world.PartCount];

    /// <summary>Of the areas, whether each is begun, its box, size and map stations, and how many doors lead from one to another.</summary>
    public short[] Areas { get; } = new short[World.Areas.Length * 7 + 1];

    /// <summary>What each end is joined to, by its place among those left the other way; -1 for an end joined to none.</summary>
    public short[] Match { get; } = new short[world.Ends.Length];

    /// <summary>What of the map is known already, as a one or none for each thing it may be.</summary>
    public byte[] Known { get; } = new byte[KnownCount(world)];

    /// <summary>The room the Toilet crosses; -1 where none or it is not laid.</summary>
    public int Crossed { get; set; }

    /// <summary>Whether an item can be reached and come back from with nothing: 0 that it can, 1 that it cannot, -1 not known.</summary>
    public int NoItem { get; set; }

    /// <summary>Whether, before the candidate, it was open whether Phantoon's rooms share a neighbour, whether they share an area, and whether each landmark is in its own.</summary>
    public byte[] Undecided { get; } = new byte[2 + World.Areas.Length];

    /// <summary>The candidate's price: of its area begun so early or late, of its room at this step, and of its room in its area.</summary>
    public float Price { get; set; }

    /// <summary>Whether an area is yet to be begun, and whether a room is yet to be laid, so that their prices to come count.</summary>
    public (bool Areas, bool Rooms) ToCome { get; set; }

    /// <summary>The ends joined to none, in the order of the edges they are on.</summary>
    public List<Row> Rows { get; } = [];

    /// <summary>The ways rooms laid lack that two open ends might give, or shorten.</summary>
    public List<WayQuery> Ways { get; } = [];

    /// <summary>The parts laid that an open end might bring nearer a save or a refill.</summary>
    public List<NearQuery> Nears { get; } = [];

    /// <summary>The candidate.</summary>
    public Layout.Placement Placement { get; set; }

    /// <summary>
    /// How long <see cref="Known"/> is: whether each two areas are joined; that each way a room lacks is given or not, and
    /// within how many doors; of the Toilet, Phantoon's rooms and the landmarks; each area's size and map stations, too few,
    /// right or too many; each wet room out of Maridia or in it and each hot one of Norfair; and of the map's width and of
    /// saves and stations too near.
    /// </summary>
    /// <param name="world">The rooms, whose lacking ways, water and heat it hangs on.</param>
    public static int KnownCount(World world)
    {
        int areas = World.Areas.Length;
        return areas * (areas - 1) / 2 + 4 * world.Missing.Length + 2 * (3 + areas) + 2 * 3 * areas
            + 2 * world.Pieces.Count(piece => piece.Water > 0) + 2 * world.Pieces.Count(piece => piece.Heat > 0) + 2 * 3;
    }
}
