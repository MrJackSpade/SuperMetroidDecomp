using System.Text.Json;

namespace MapMaker;

/// <summary>
/// The ways through each room with nothing but what Samus begins with, at one skill (map-gen's data/initial-item-graph.json):
/// its model is told of a map whether an item can be reached from the ship and come back from.
/// </summary>
internal sealed class StartGraph
{
    /// <summary>Reads the ways of the skill asked for, wall jumps allowed, and finds the node of each end of the rooms.</summary>
    /// <param name="file">The path of map-gen's file of the ways.</param>
    /// <param name="world">The rooms, whose ends are looked up in it.</param>
    /// <param name="roomsFile">The path of map-gen's list of the rooms, which numbers their doors as the ways do.</param>
    public StartGraph(string file, World world, string roomsFile)
    {
        using JsonDocument data = JsonDocument.Parse(File.ReadAllText(file));
        JsonElement[] nodes = [.. data.RootElement.GetProperty("nodes").EnumerateArray()];
        NodeCount = nodes.Length;
        var nodeOf = new Dictionary<(int Room, int Node), int>();
        for (int node = 0; node < nodes.Length; node++)
            nodeOf.Add((nodes[node].GetProperty("room_id").GetInt32(), nodes[node].GetProperty("node_id").GetInt32()), node);
        Start = nodeOf[ModelSettings.Start];
        Item = [.. nodes.Select(node => node.GetProperty("item").GetBoolean())];

        JsonElement[] graphs = [.. data.RootElement.GetProperty("graphs").EnumerateArray()];
        GraphCount = graphs.Length;
        Graph = Array.FindIndex(graphs, graph => graph.GetProperty("difficulty").GetString() == ModelSettings.Skill && graph.GetProperty("wall_jump").GetBoolean());
        (int From, int To)[] edges = [.. graphs[Graph].GetProperty("edges").EnumerateArray().Select(edge => (edge[0].GetInt32(), edge[1].GetInt32()))];
        Leads = [.. Enumerable.Range(0, NodeCount).Select(node => edges.Where(edge => edge.From == node).Select(edge => edge.To).ToArray())];
        Comes = [.. Enumerable.Range(0, NodeCount).Select(node => edges.Where(edge => edge.To == node).Select(edge => edge.From).ToArray())];

        // Each door's node, by its number in Map Rando's room.
        NodeOfEnd = new int[world.Ends.Length];
        EndOfNode = new int[NodeCount];
        Array.Fill(EndOfNode, -1);
        using JsonDocument rooms = JsonDocument.Parse(File.ReadAllText(roomsFile));
        RoomNodes = new int[world.Pieces.Length][];
        foreach (Piece piece in world.Pieces)
        {
            JsonElement room = rooms.RootElement[piece.Id];
            int id = room.GetProperty("room_id").GetInt32();
            RoomNodes[piece.Id] = [.. Enumerable.Range(0, NodeCount).Where(node => nodes[node].GetProperty("room_id").GetInt32() == id)];
            int[] doors = [.. room.GetProperty("doors").EnumerateArray().SelectMany(part => part.EnumerateArray()).Select(door => door.GetProperty("id").GetInt32())];
            for (int door = 0; door < doors.Length; door++)
            {
                int node = nodeOf[(id, doors[door])];
                NodeOfEnd[piece.Ends[door].Id] = node;
                EndOfNode[node] = piece.Ends[door].Id;
            }
        }
    }

    /// <summary>How many nodes the rooms have, all together: the places in them the ways lead between.</summary>
    public int NodeCount { get; }

    /// <summary>How many graphs of ways the file holds, one for each skill with wall jumps or without.</summary>
    public int GraphCount { get; }

    /// <summary>The node Samus begins at, and the number of the skill's graph.</summary>
    public int Start { get; }

    /// <summary>The place in the file of the graph read, which the model is told.</summary>
    public int Graph { get; }

    /// <summary>Whether each node is an item's place.</summary>
    public bool[] Item { get; }

    /// <summary>The nodes of its room each node leads to with nothing found.</summary>
    public int[][] Leads { get; }

    /// <summary>The nodes of its room that lead to each node with nothing found.</summary>
    public int[][] Comes { get; }

    /// <summary>The node of each end, by the end's number.</summary>
    public int[] NodeOfEnd { get; }

    /// <summary>The end each node is of, by its number; -1 for a node that is no door.</summary>
    public int[] EndOfNode { get; }

    /// <summary>The nodes of each room, by the room's number.</summary>
    public int[][] RoomNodes { get; }
}

/// <summary>
/// Of each place of the rooms laid, whether Samus gets there from where she begins, and back, with nothing found: 0 not,
/// 1 so, 2 so by a way past an item (map-gen's InitialItemState).
/// </summary>
/// <param name="graph">The ways through the rooms with nothing found.</param>
internal sealed class StartReach(StartGraph graph)
{
    /// <summary>Of each node, how it is got to from where she begins, and how it is come back from: 0, 1 or 2 as above.</summary>
    private readonly byte[] _out = new byte[graph.NodeCount], _back = new byte[graph.NodeCount];

    /// <summary>The nodes newly got to, whose ways on are yet to be followed.</summary>
    private readonly Stack<int> _next = new();

    /// <summary>Forgets every room, as a map is begun.</summary>
    public void Clear()
    {
        Array.Clear(_out);
        Array.Clear(_back);
    }

    /// <summary>Takes on what another holds, so that a room can be tried here and leave that as it is.</summary>
    /// <param name="other">Another of the same graph.</param>
    public void CopyFrom(StartReach other)
    {
        other._out.CopyTo(_out, 0);
        other._back.CopyTo(_back, 0);
    }

    /// <summary>Adds a room, each end joined as <paramref name="joined"/> says.</summary>
    /// <param name="piece">The room's number.</param>
    /// <param name="joined">Of each end, by its number, that of the end it is joined to; -1 for none.</param>
    public void Add(int piece, int[] joined)
    {
        Spread(_out, graph.Leads, piece, joined);
        Spread(_back, graph.Comes, piece, joined);
    }

    /// <summary>Whether an item is reached and come back from.</summary>
    public bool HasItem
    {
        get
        {
            for (int node = 0; node < _out.Length; node++)
            {
                if (graph.Item[node] && _out[node] > 0 && _back[node] > 0)
                    return true;
            }

            return false;
        }
    }

    /// <summary>What is told of an end: how it is got to, and how it is come back from, each 0 to 2.</summary>
    /// <param name="end">The number of an end of a room laid.</param>
    public (int Out, int Back) At(int end) => (_out[graph.NodeOfEnd[end]], _back[graph.NodeOfEnd[end]]);

    /// <summary>Finds what a room newly laid adds to the nodes got to, in it and on through its doors.</summary>
    /// <param name="reached">How each node is got to, changed in place: only ever from 0 to 1 or 2, or from 1 to 2.</param>
    /// <param name="ways">The nodes each node leads on to; for the way back, those that lead to it.</param>
    /// <param name="piece">The room's number.</param>
    /// <param name="joined">Of each end, by its number, that of the end it is joined to; -1 for none.</param>
    private void Spread(byte[] reached, int[][] ways, int piece, int[] joined)
    {
        _next.Clear();
        foreach (int node in graph.RoomNodes[piece])
        {
            if (node == graph.Start)
            {
                reached[node] = (byte)(graph.Item[node] ? 2 : 1);
                _next.Push(node);
            }

            if (Across(node) is >= 0 and int other && reached[other] != 0)
                _next.Push(other);
        }

        while (_next.TryPop(out int node))
        {
            foreach (int way in ways[node])
                Reach(node, way);
            if (Across(node) is >= 0 and int other)
                Reach(node, other);
        }

        int Across(int node) => graph.EndOfNode[node] is >= 0 and int end && joined[end] is >= 0 and int met ? graph.NodeOfEnd[met] : -1;

        void Reach(int from, int to)
        {
            byte value = graph.Item[to] ? (byte)2 : reached[from];
            if (value <= reached[to])
                return;
            reached[to] = value;
            _next.Push(to);
        }
    }
}
