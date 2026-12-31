using System.Buffers.Binary;
using System.Globalization;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The Linux recording itself (#5893), run as root: <see cref="PerfEvent"/> opened on every online CPU, each with a ring
/// buffer the kernel writes its records into, read on a thread of its own every <see cref="ReadEvery"/> into the data the
/// recording keeps. Every record is kept but the thread switches in which no thread of the game's process goes off or on
/// the CPU, the counterpart of the Windows recording's cut (GameSwitchesFilter); each round of reading every buffer ends
/// with perf's marker, by which perf orders the CPUs' records among each other. A failure of the reading thread is thrown
/// as the recording stops.
/// </summary>
internal sealed unsafe class PerfRecorder : IDisposable
{
    /// <summary>How much of each CPU's records its ring buffer holds, in pages, a power of two: 1 MiB of 4 KiB pages, ten seconds and more of samples.</summary>
    private const int BufferPages = 256;

    /// <summary>How often the buffers are read.</summary>
    private static readonly TimeSpan ReadEvery = TimeSpan.FromMilliseconds(50);

    /// <summary>Where the kernel's page at the head of each buffer holds how far it has written, how far it has been read, and where its records are.</summary>
    private const int DataHeadAt = 1024, DataTailAt = 1032, DataOffsetAt = 1040, DataSizeAt = 1048;

    /// <summary>The game's process, whose thread switches are kept.</summary>
    private readonly int _game;

    /// <summary>Where what is read is written: perf.data's data, record after record.</summary>
    private readonly Stream _data;

    /// <summary>Each online CPU's event: its file, its buffer mapped into memory and the buffer's length.</summary>
    private readonly List<(int File, nint Buffer, nuint Length)> _cpus = [];

    /// <summary>The thread that reads the buffers, and what tells it to stop.</summary>
    private Thread? _reader;
    private volatile bool _stopping;

    /// <summary>What failed the reading thread, thrown as the recording stops.</summary>
    private Exception? _failure;

    /// <summary>A record read out of a buffer, which may be split across the buffer's end.</summary>
    private readonly byte[] _record = new byte[ushort.MaxValue + 1];

    /// <summary>The marker written after each round.</summary>
    private readonly byte[] _finishedRound = PerfRecords.FinishedRound();

    /// <summary>How many bytes of records have been written.</summary>
    public long Written { get; private set; }

    /// <summary>The ids the kernel gave the event on each CPU, which its samples carry and perf.data lists.</summary>
    public IReadOnlyList<ulong> Ids { get; }

    /// <summary>How many CPUs the system has, and how many are online.</summary>
    public (int Possible, int Online) CpuCount { get; }

    /// <summary>Opens the event on every online CPU, disabled, and maps each one's buffer.</summary>
    /// <param name="game">The game's process.</param>
    /// <param name="data">Where the records are written.</param>
    /// <exception cref="InvalidOperationException">An event could not be opened or mapped.</exception>
    public PerfRecorder(int game, Stream data)
    {
        (_game, _data) = (game, data);
        int[] online = Cpus("/sys/devices/system/cpu/online");
        CpuCount = (Cpus("/sys/devices/system/cpu/possible").Length, online.Length);
        PerfEventAttr attr = PerfEvent.Attr;
        nuint length = (nuint)((BufferPages + 1) * Native.PageSize);
        var ids = new List<ulong>();
        try
        {
            foreach (int cpu in online)
            {
                // Every process's threads on this CPU: process -1, no group.
                int file = (int)Native.SystemCall(Native.PerfEventOpen, (nint)(&attr), -1, cpu, -1, (nint)Native.PerfFlagCloseOnExec);
                if (file < 0)
                    throw Native.Fail($"perf_event_open on CPU {cpu}");
                nint buffer = Native.Map(0, length, Native.ProtRead | Native.ProtWrite, Native.MapShared, file, 0);
                _cpus.Add((file, buffer, length));
                if (buffer == -1)
                    throw Native.Fail($"Mapping CPU {cpu}'s buffer");
                ulong id;
                if (Native.Ioctl(file, Native.PerfIocId, (nint)(&id)) != 0)
                    throw Native.Fail($"Reading CPU {cpu}'s event id");
                ids.Add(id);
            }
        }
        catch
        {
            Dispose();
            throw;
        }

        Ids = ids;
    }

    /// <summary>Begins recording on every CPU, writes what names everything already running, and begins reading the buffers.</summary>
    /// <param name="named">The records that name what is running, written before any the kernel gives.</param>
    public void Start(IEnumerable<byte[]> named)
    {
        foreach ((int file, _, _) in _cpus)
        {
            if (Native.Ioctl(file, Native.PerfIocEnable, 0) != 0)
                throw Native.Fail("Enabling the event");
        }

        // Written once recording, so that nothing that starts meanwhile goes unnamed; the kernel names it again, which
        // perf takes as it takes perf record's own.
        foreach (byte[] record in named)
            Write(record);
        _reader = new Thread(ReadUntilStopped) { Name = "Perf buffers", IsBackground = true };
        _reader.Start();
    }

    /// <summary>Stops recording on every CPU and reads what is left in the buffers.</summary>
    /// <exception cref="InvalidOperationException">The reading failed.</exception>
    public void Stop()
    {
        foreach ((int file, _, _) in _cpus)
        {
            if (Native.Ioctl(file, Native.PerfIocDisable, 0) != 0)
                throw Native.Fail("Disabling the event");
        }

        _stopping = true;
        _reader?.Join();
        if (_failure is { } failure)
            throw new InvalidOperationException("Reading the CPUs' records failed.", failure);
        ReadRound();
        _data.Flush();
    }

    /// <summary>Unmaps the buffers and closes the events.</summary>
    public void Dispose()
    {
        foreach ((int file, nint buffer, nuint length) in _cpus)
        {
            if (buffer != -1)
                _ = Native.Unmap(buffer, length);
            _ = Native.Close(file);
        }

        _cpus.Clear();
    }

    /// <summary>Reads every buffer every <see cref="ReadEvery"/> until told to stop; a failure is kept for <see cref="Stop"/>.</summary>
    private void ReadUntilStopped()
    {
        try
        {
            while (!_stopping)
            {
                ReadRound();
                Thread.Sleep(ReadEvery);
            }
        }
        catch (Exception exception)
        {
            _failure = exception;
        }
    }

    /// <summary>Reads every CPU's buffer once, to what the kernel has written, and ends the round with perf's marker.</summary>
    private void ReadRound()
    {
        long before = Written;
        foreach ((_, nint buffer, _) in _cpus)
            Read(buffer);
        if (Written != before)
            Write(_finishedRound);
    }

    /// <summary>Reads one buffer's records, from where it was last read to where the kernel has written, and frees them for the kernel.</summary>
    /// <param name="buffer">The buffer's first page, the kernel's, followed by its records.</param>
    private void Read(nint buffer)
    {
        byte* page = (byte*)buffer;
        ulong head = Volatile.Read(ref *(ulong*)(page + DataHeadAt));
        ulong tail = *(ulong*)(page + DataTailAt);
        ulong offset = *(ulong*)(page + DataOffsetAt), size = *(ulong*)(page + DataSizeAt);
        byte* records = page + offset;
        while (tail < head)
        {
            Copy(records, size, tail, PerfEvent.HeaderSize);
            int length = BinaryPrimitives.ReadUInt16LittleEndian(_record.AsSpan(6));
            if (length < PerfEvent.HeaderSize)
                throw new InvalidOperationException($"The kernel wrote a record of {length} bytes.");
            Copy(records, size, tail, length);
            Span<byte> record = _record.AsSpan(0, length);
            if (Keeps(record))
                Write(record);
            tail += (ulong)length;
        }

        // Everything up to head has been copied out before the kernel is told it may write there again.
        Interlocked.MemoryBarrier();
        Volatile.Write(ref *(ulong*)(page + DataTailAt), tail);
    }

    /// <summary>Copies <paramref name="length"/> bytes of the buffer from <paramref name="at"/>, which may run over its end, into <see cref="_record"/>.</summary>
    private void Copy(byte* records, ulong size, ulong at, int length)
    {
        int start = (int)(at % size);
        int first = Math.Min(length, (int)size - start);
        new ReadOnlySpan<byte>(records + start, first).CopyTo(_record);
        if (first < length)
            new ReadOnlySpan<byte>(records, length - first).CopyTo(_record.AsSpan(first));
    }

    /// <summary>Whether a record is kept: all but a thread switch between two processes neither of which is the game.</summary>
    private bool Keeps(ReadOnlySpan<byte> record) =>
        BinaryPrimitives.ReadUInt32LittleEndian(record) != PerfEvent.RecordSwitchCpuWide
        || BinaryPrimitives.ReadInt32LittleEndian(record[PerfEvent.SwitchOtherProcess..]) == _game
        || BinaryPrimitives.ReadInt32LittleEndian(record[PerfEvent.SwitchOwnProcess..]) == _game;

    /// <summary>Writes a record into the data.</summary>
    private void Write(ReadOnlySpan<byte> record)
    {
        _data.Write(record);
        Written += record.Length;
    }

    /// <summary>The CPUs a list of the kernel's names, as "0-3,6", read from <paramref name="path"/>.</summary>
    private static int[] Cpus(string path) =>
        [.. File.ReadAllText(path).Trim().Split(',').SelectMany(range =>
        {
            string[] ends = range.Split('-');
            int first = int.Parse(ends[0], CultureInfo.InvariantCulture);
            int last = ends.Length > 1 ? int.Parse(ends[1], CultureInfo.InvariantCulture) : first;
            return Enumerable.Range(first, last - first + 1);
        })];
}
