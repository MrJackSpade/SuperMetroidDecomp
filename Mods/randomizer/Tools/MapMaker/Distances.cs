namespace MapMaker;

/// <summary>
/// How many doors are passed from each part of a room laid to each other, kept as rooms are laid, and of each part how far
/// it is to the farthest, to the nearest save, refill and open end, and from them (map-gen's graph_distance and its caches).
/// Where two open ends are as near, which of them is named is whichever came to be so near first, as there: the model is
/// told it, so the order things are added in is theirs.
/// </summary>
/// <param name="parts">How many parts the rooms have, all together.</param>
internal sealed class Distances(int parts)
{
    /// <summary>No way leads there.</summary>
    public const byte None = byte.MaxValue;

    /// <summary>How far each part is to each: a row of them for each part it is from.</summary>
    private readonly byte[] _far = new byte[parts * parts];

    /// <summary>The parts of the rooms laid, in the order they were; what is past <see cref="_actives"/> is left over.</summary>
    private readonly int[] _active = new int[parts];

    /// <summary>How many parts the rooms laid have.</summary>
    private int _actives;

    /// <summary>How far each part is to the farthest it leads to, and from the farthest that leads to it.</summary>
    public byte[] ToFarthest { get; } = new byte[parts];

    /// <summary>How far each part is from the farthest that leads to it; <see cref="None"/> for a part not laid.</summary>
    public byte[] FromFarthest { get; } = new byte[parts];

    /// <summary>The nearest of some parts to each part: how far to it and from it.</summary>
    /// <param name="parts">How many parts the rooms have, all together.</param>
    internal sealed class Nearest(int parts)
    {
        /// <summary>Whether each part is one of those the nearest is looked for among.</summary>
        public bool[] Is { get; } = new bool[parts];

        /// <summary>How far each part is to the nearest it leads to; <see cref="None"/> for none.</summary>
        public byte[] To { get; } = new byte[parts];

        /// <summary>How far each part is from the nearest that leads to it; <see cref="None"/> for none.</summary>
        public byte[] From { get; } = new byte[parts];

        /// <summary>Forgets every one, as a map is begun.</summary>
        public void Clear()
        {
            Array.Clear(Is);
            Array.Fill(To, None);
            Array.Fill(From, None);
        }

        /// <summary>Takes on what another holds, which it goes on without.</summary>
        /// <param name="other">Another of as many parts.</param>
        public void CopyFrom(Nearest other)
        {
            other.Is.CopyTo(Is, 0);
            other.To.CopyTo(To, 0);
            other.From.CopyTo(From, 0);
        }
    }

    /// <summary>How near each part is to a room to save in.</summary>
    public Nearest Save { get; } = new(parts);

    /// <summary>How near each part is to what refills Samus, the ship among it.</summary>
    public Nearest Refill { get; } = new(parts);

    /// <summary>How many open ends each part has; and of each part how far the nearest part with one is, to it and from it, and which that is, -1 for none.</summary>
    private readonly int[] _open = new int[parts];

    /// <summary>How far each part is to the nearest part with an open end that it leads to; <see cref="None"/> for none.</summary>
    public byte[] ToOpen { get; } = new byte[parts];

    /// <summary>How far each part is from the nearest part with an open end that leads to it; <see cref="None"/> for none.</summary>
    public byte[] FromOpen { get; } = new byte[parts];

    /// <summary>The part <see cref="ToOpen"/> is to, of each part.</summary>
    public int[] ToOpenPart { get; } = new int[parts];

    /// <summary>The part <see cref="FromOpen"/> is from, of each part.</summary>
    public int[] FromOpenPart { get; } = new int[parts];

    /// <summary>The parts of the rooms laid, in the order they were.</summary>
    public ReadOnlySpan<int> Active => _active.AsSpan(0, _actives);

    /// <summary>How many doors are passed from one part to another; <see cref="None"/> where no way leads.</summary>
    /// <param name="from">The number of the part set out from.</param>
    /// <param name="to">The number of the part got to.</param>
    public byte this[int from, int to] => _far[from * parts + to];

    /// <summary>The most doors passed from any part to any it leads to.</summary>
    public int Diameter => _actives == 0 ? 0 : Active.ToArray().Max(part => ToFarthest[part]);

    /// <summary>Forgets every room, as a map is begun.</summary>
    public void Clear()
    {
        Array.Fill(_far, None);
        _actives = 0;
        Array.Fill(ToFarthest, None);
        Array.Fill(FromFarthest, None);
        Save.Clear();
        Refill.Clear();
        Array.Clear(_open);
        Array.Fill(ToOpen, None);
        Array.Fill(FromOpen, None);
        Array.Fill(ToOpenPart, -1);
        Array.Fill(FromOpenPart, -1);
    }

    /// <summary>Takes on another's distances, so that a room can be tried here and leave those as they are.</summary>
    /// <param name="other">Another of as many parts.</param>
    public void CopyFrom(Distances other)
    {
        other._far.CopyTo(_far, 0);
        other._active.CopyTo(_active, 0);
        _actives = other._actives;
        other.ToFarthest.CopyTo(ToFarthest, 0);
        other.FromFarthest.CopyTo(FromFarthest, 0);
        Save.CopyFrom(other.Save);
        Refill.CopyFrom(other.Refill);
        other._open.CopyTo(_open, 0);
        other.ToOpen.CopyTo(ToOpen, 0);
        other.FromOpen.CopyTo(FromOpen, 0);
        other.ToOpenPart.CopyTo(ToOpenPart, 0);
        other.FromOpenPart.CopyTo(FromOpenPart, 0);
    }

    /// <summary>Adds a room, each of <paramref name="joined"/> a part of it joined by a door to a part laid (add_room_part_distances).</summary>
    /// <param name="piece">The room, none of whose parts is laid yet.</param>
    /// <param name="joined">Each door of it that meets one laid: the part of it the door is of, and the part laid beyond.</param>
    public void Add(Piece piece, ReadOnlySpan<(int Part, int Other)> joined)
    {
        int before = _actives;
        for (int part = 0; part < piece.PartCount; part++)
            _active[_actives++] = piece.FirstPart + part;
        if (joined.Length == 1)
        {
            AddByOneDoor(piece, joined[0].Part, joined[0].Other, before);
        }
        else
        {
            for (int from = 0; from < piece.PartCount; from++)
            {
                for (int to = 0; to < piece.PartCount; to++)
                    Set(piece.FirstPart + from, piece.FirstPart + to, piece.PartDistances[from * piece.PartCount + to]);
            }

            foreach ((int part, int other) in joined)
            {
                AddDoor(part, other);
                AddDoor(other, part);
            }
        }

        for (int part = piece.FirstPart; part < piece.FirstPart + piece.PartCount; part++)
        {
            if (piece.HasSave)
                Mark(Save, part);
            if (piece.HasRefill)
                Mark(Refill, part);
        }
    }

    /// <summary>Counts an open end of a part (add_frontier_part).</summary>
    /// <param name="open">The number of the part the end is of; its first is what brings others nearer one.</param>
    public void AddOpen(int open)
    {
        if (++_open[open] > 1)
            return;
        foreach (int part in Active)
        {
            byte to = this[part, open], from = this[open, part];
            if (to < ToOpen[part])
                (ToOpen[part], ToOpenPart[part]) = (to, open);
            if (from < FromOpen[part])
                (FromOpen[part], FromOpenPart[part]) = (from, open);
        }
    }

    /// <summary>Counts an open end of a part no more (remove_frontier_part).</summary>
    /// <param name="open">The number of the part the end is of; where it was its last, those it was nearest look for another.</param>
    public void RemoveOpen(int open)
    {
        if (--_open[open] > 0)
            return;
        foreach (int part in Active)
        {
            if (ToOpenPart[part] == open)
                (ToOpen[part], ToOpenPart[part]) = NearestOpen(part, to: true);
            if (FromOpenPart[part] == open)
                (FromOpen[part], FromOpenPart[part]) = NearestOpen(part, to: false);
        }
    }

    /// <summary>The nearest part with an open end, the first by its number of those as near; one no way leads to where every one is so.</summary>
    /// <param name="part">The part the nearest is sought for.</param>
    /// <param name="to">Whether the way asked of is from the part to the end, or from the end to the part.</param>
    /// <returns>How far it is, and which; -1 where no part has an open end.</returns>
    private (byte Distance, int Part) NearestOpen(int part, bool to)
    {
        (byte distance, int nearest) = (None, -1);
        for (int open = 0; open < parts; open++)
        {
            if (_open[open] == 0)
                continue;
            byte far = to ? this[part, open] : this[open, part];
            if (nearest < 0 || far < distance)
                (distance, nearest) = (far, open);
        }

        return (distance, nearest);
    }

    /// <summary>Makes a part one of those the nearest is looked for among, and has every part laid look to it.</summary>
    /// <param name="nearest">Those it joins: the saves or the refills.</param>
    /// <param name="marked">The part's number.</param>
    private void Mark(Nearest nearest, int marked)
    {
        nearest.Is[marked] = true;
        foreach (int part in Active)
        {
            nearest.To[part] = Math.Min(nearest.To[part], this[part, marked]);
            nearest.From[part] = Math.Min(nearest.From[part], this[marked, part]);
        }
    }

    /// <summary>Adds a room joined by one door alone, which brings no two parts laid nearer (add_single_attachment_room_distances).</summary>
    /// <param name="piece">The room, its parts among those laid already.</param>
    /// <param name="part">The part of it the door is of.</param>
    /// <param name="other">The part laid that the door leads to.</param>
    /// <param name="before">How many parts were laid before the room's own.</param>
    private void AddByOneDoor(Piece piece, int part, int other, int before)
    {
        int count = piece.PartCount, first = piece.FirstPart, at = part - first;
        for (int from = 0; from < count; from++)
        {
            for (int to = 0; to < count; to++)
                Write(first + from, first + to, piece.PartDistances[from * count + to]);
        }

        for (int own = 0; own < count; own++)
        {
            byte out_ = piece.PartDistances[own * count + at], back = piece.PartDistances[at * count + own];
            for (int index = 0; index < before; index++)
            {
                int old = _active[index];
                if (out_ != None)
                    Write(first + own, old, Sum(Sum(out_, 1), this[other, old]));
                if (back != None)
                    Write(old, first + own, Sum(Sum(this[old, other], 1), back));
            }
        }

        // Out by the door and back by it, two doors.
        for (int from = 0; from < count; from++)
        {
            for (int to = 0; to < count; to++)
                Write(first + from, first + to, Sum(Sum(piece.PartDistances[from * count + at], 2), piece.PartDistances[at * count + to]));
        }

        for (int own = first; own < first + count; own++)
        {
            byte to = this[own, other], from = this[other, own];
            Save.To[own] = Sum(to, Save.To[other]);
            Save.From[own] = Sum(Save.From[other], from);
            Refill.To[own] = Sum(to, Refill.To[other]);
            Refill.From[own] = Sum(Refill.From[other], from);
            (ToOpen[own], ToOpenPart[own]) = (Sum(to, ToOpen[other]), ToOpenPart[other]);
            (FromOpen[own], FromOpenPart[own]) = (Sum(FromOpen[other], from), FromOpenPart[other]);
        }
    }

    /// <summary>Writes how far one part is to another where that is nearer than was written, and what it changes of the farthest; the nearest are not looked to.</summary>
    /// <param name="from">The part set out from.</param>
    /// <param name="to">The part got to.</param>
    /// <param name="distance">How many doors are passed.</param>
    private void Write(int from, int to, byte distance)
    {
        if (distance >= this[from, to])
            return;
        _far[from * parts + to] = distance;
        if (ToFarthest[from] == None || distance > ToFarthest[from])
            ToFarthest[from] = distance;
        if (FromFarthest[to] == None || distance > FromFarthest[to])
            FromFarthest[to] = distance;
    }

    /// <summary>Adds the way through a door from one part to another, and every nearer way by it (add_graph_distance_edge).</summary>
    /// <param name="from">The part the door is left from.</param>
    /// <param name="to">The part it is come into.</param>
    private void AddDoor(int from, int to)
    {
        if (1 < this[from, to])
            Set(from, to, 1);
        for (int one = 0; one < _actives; one++)
        {
            int source = _active[one];
            byte reached = Sum(this[source, from], 1);
            if (reached == None)
                continue;
            for (int other = 0; other < _actives; other++)
            {
                int target = _active[other];
                byte distance = Sum(reached, this[to, target]);
                if (distance < this[source, target])
                    Set(source, target, distance);
            }
        }
    }

    /// <summary>Brings one part nearer to another, and what is kept of the two with it (set_graph_distance).</summary>
    /// <param name="from">The part set out from.</param>
    /// <param name="to">The part got to.</param>
    /// <param name="distance">How many doors are passed now, no more than before.</param>
    private void Set(int from, int to, byte distance)
    {
        byte old = this[from, to];
        if (old == distance)
            return;
        _far[from * parts + to] = distance;
        if (ToFarthest[from] == None || distance > ToFarthest[from])
        {
            ToFarthest[from] = distance;
        }
        else if (old == ToFarthest[from])
        {
            byte farthest = 0;
            foreach (int part in Active)
                farthest = this[from, part] is not None and byte far && far > farthest ? far : farthest;
            ToFarthest[from] = farthest;
        }

        if (FromFarthest[to] == None || distance > FromFarthest[to])
        {
            FromFarthest[to] = distance;
        }
        else if (old == FromFarthest[to])
        {
            byte farthest = 0;
            foreach (int part in Active)
                farthest = this[part, to] is not None and byte far && far > farthest ? far : farthest;
            FromFarthest[to] = farthest;
        }

        Near(Save);
        Near(Refill);
        if (_open[to] > 0 && distance < ToOpen[from])
            (ToOpen[from], ToOpenPart[from]) = (distance, to);
        if (_open[from] > 0 && distance < FromOpen[to])
            (FromOpen[to], FromOpenPart[to]) = (distance, from);

        void Near(Nearest nearest)
        {
            if (nearest.Is[to] && distance < nearest.To[from])
                nearest.To[from] = distance;
            if (nearest.Is[from] && distance < nearest.From[to])
                nearest.From[to] = distance;
        }
    }

    /// <summary>Two distances together: <see cref="None"/> where either is, or where they come to as many.</summary>
    /// <param name="one">The way's first stretch, in doors.</param>
    /// <param name="other">The stretch from there on, in doors too.</param>
    private static byte Sum(byte one, byte other) =>
        one == None || other == None ? None : (byte)Math.Min(one + other, None);
}
