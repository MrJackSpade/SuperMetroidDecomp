using System.IO.Compression;
using System.Text.Json;

namespace Game.Tests.Movies;

/// <summary>
/// One of the recorded movies as the repository keeps it (<c>Tests/TestFixtures/replay-traces/&lt;name&gt;</c>): the
/// game's own updates the movie comes to once hardware lag is left out, each with the buttons the cartridge read on
/// it, and with them the cartridge's record of chosen cells of its memory as each update ended. This is the oracle's
/// side of a movie's check: it names the cartridge's addresses, and nothing of the game learns them from it.
/// </summary>
/// <remarks>
/// The files are the compact trace <c>Tests/Tools/ReplayTraceCompactor</c> writes, read as they are: <c>compact-manifest.json</c>,
/// <c>updates.json.gz</c> (the converter's list of updates), <c>initial.wram.gz</c> (the cartridge's whole memory as
/// the movie's first update began) and <c>expected.bin.gz</c> (every record in the order captured: two 32-bit words,
/// the movie's frame and where the cartridge stood, then the layout's cells in ascending order of address, each
/// record's cells given as their difference from the record before). The layouts are <see cref="TraceLayouts"/>'s.
/// A movie recorded on a ROM hack names the project's mods the game plays it with, and the scheme of theirs its buttons are
/// read by (<c>recordedWith</c> and <c>scheme</c> of the updates, #5894), and the game's settings its ROM always plays with
/// (<c>settings</c>); one recorded on the cartridge names none.
/// </remarks>
public sealed class MovieTrace : IDisposable
{
    /// <summary>The two 32-bit words before a record's cells, and before the starting memory.</summary>
    private const int RecordHeaderBytes = 8;

    /// <summary>How much memory the cartridge has: what <see cref="InitialMemory"/> holds.</summary>
    public const int MemoryBytes = 0x20000;

    /// <summary>The trace's folder, which the starting memory is read from when it is asked for.</summary>
    private readonly string _folder;
    /// <summary>The layout's runs of the cartridge's memory: the address each starts at and its length in bytes.</summary>
    private readonly (int Start, int Length)[] _ranges;
    /// <summary>The records, unpacked as they are read, standing at the next one.</summary>
    private readonly Stream _records;
    /// <summary>The cells of the record last read, run after run; all nought before the first.</summary>
    private readonly byte[] _cells;
    /// <summary>Room for one record as the file holds it, its header and its cells' differences.</summary>
    private readonly byte[] _read;
    /// <summary>Where in <see cref="_cells"/> each of <see cref="_ranges"/> begins.</summary>
    private readonly int[] _offsets;
    /// <summary>How many records have been read, one more than the number of the last.</summary>
    private int _recordsRead;

    /// <summary>A trace whose files have been opened and found to agree, with no record read yet.</summary>
    /// <param name="folder">The trace's folder, whose own name is the movie's.</param>
    /// <param name="layout">The name of the layout the records are kept in.</param>
    /// <param name="updates">The movie's updates, in order.</param>
    /// <param name="recordCount">How many records the manifest says there are.</param>
    /// <param name="startsFromReset">Whether the movie begins as the console is switched on, and not from a snapshot.</param>
    /// <param name="movieSha256">The SHA-256 of the movie's own file, in hexadecimal digits.</param>
    /// <param name="records">The records, unpacked, from the first; the trace closes it.</param>
    /// <param name="recordedWith">The project's mods the movie is played with, each with its options switched on; none for the cartridge.</param>
    /// <param name="scheme">The scheme the movie's buttons are read by; null for the game's own on the cartridge's controls.</param>
    /// <param name="settings">The game's settings the movie is played with switched on, by their keys; none for the cartridge.</param>
    private MovieTrace(string folder, string layout, IReadOnlyList<MovieUpdate> updates, int recordCount, bool startsFromReset, string movieSha256,
        IReadOnlyList<ProjectMod> recordedWith, RecordedScheme? scheme, IReadOnlyList<string> settings, Stream records)
    {
        (_folder, Layout, Updates, RecordCount, StartsFromReset, MovieSha256, RecordedWith, Scheme, Settings, _records) =
            (folder, layout, updates, recordCount, startsFromReset, movieSha256, recordedWith, scheme, settings, records);
        Name = Path.GetFileName(Path.TrimEndingDirectorySeparator(folder));
        _ranges = TraceLayouts.Of(layout);
        int length = 0;
        _offsets = new int[_ranges.Length];
        for (int index = 0; index < _ranges.Length; index++)
        {
            _offsets[index] = length;
            length += _ranges[index].Length;
        }

        _cells = new byte[length];
        _read = new byte[RecordHeaderBytes + length];
    }

    /// <summary>The movie's name: its folder's.</summary>
    public string Name { get; }

    /// <summary>The name of the layout the records are kept in.</summary>
    public string Layout { get; }

    /// <summary>The movie's updates, in order.</summary>
    public IReadOnlyList<MovieUpdate> Updates { get; }

    /// <summary>How many records the trace holds.</summary>
    public int RecordCount { get; }

    /// <summary>Whether the movie begins as the console is switched on; otherwise it begins from a snapshot of the cartridge mid-game.</summary>
    public bool StartsFromReset { get; }

    /// <summary>The SHA-256 of the movie's own file, in capital hexadecimal digits.</summary>
    public string MovieSha256 { get; }

    /// <summary>The project's mods the movie is played with, each with its options switched on: those of the ROM hack it was recorded on, none for the cartridge.</summary>
    public IReadOnlyList<ProjectMod> RecordedWith { get; }

    /// <summary>The mods' scheme the movie's buttons are read by; null for the game's own, on the cartridge's controls.</summary>
    public RecordedScheme? Scheme { get; }

    /// <summary>The game's settings the movie is played with switched on, by their keys in the player's configuration: what the ROM hack it was recorded on always does that the game has as a setting; none for the cartridge.</summary>
    public IReadOnlyList<string> Settings { get; }

    /// <summary>The record last read (<see cref="ReadTo"/>): the movie's frame it was captured on. None before the first.</summary>
    public int RecordFrame { get; private set; }

    /// <summary>Opens the trace in <paramref name="folder"/>.</summary>
    /// <exception cref="InvalidDataException">The folder does not hold a compact trace of a known layout, or its files disagree.</exception>
    /// <param name="folder">A movie's folder under <c>replay-traces</c>, or a copy of one.</param>
    public static MovieTrace Open(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(folder, "compact-manifest.json")));
        JsonElement about = manifest.RootElement;
        string layout = about.GetProperty("layout").GetString() ?? "";
        int payload = TraceLayouts.Of(layout).Sum(range => range.Length);
        if (about.GetProperty("payloadBytes").GetInt32() != payload)
            throw new InvalidDataException($"The trace in {folder} keeps {about.GetProperty("payloadBytes").GetInt32()} bytes a record; the layout \"{layout}\" comes to {payload}.");

        var updates = new List<MovieUpdate>();
        bool startsFromReset;
        string movieSha256;
        List<ProjectMod> recordedWith = [];
        RecordedScheme? scheme = null;
        List<string> settings = [];
        using (var packed = new GZipStream(File.OpenRead(Path.Combine(folder, "updates.json.gz")), CompressionMode.Decompress))
        using (JsonDocument list = JsonDocument.Parse(packed))
        {
            startsFromReset = list.RootElement.GetProperty("startsFromReset").GetBoolean();
            movieSha256 = list.RootElement.GetProperty("movieSha256").GetString() ?? "";
            // A trace of the cartridge alone, as every one made before #5894 is, names no mods and no scheme.
            if (list.RootElement.TryGetProperty("recordedWith", out JsonElement mods))
            {
                foreach (JsonElement mod in mods.EnumerateArray())
                    recordedWith.Add(new ProjectMod(mod.GetProperty("id").GetString()!, [.. mod.GetProperty("options").EnumerateArray().Select(static option => option.GetString()!)]));
            }

            if (list.RootElement.TryGetProperty("scheme", out JsonElement named) && named.ValueKind != JsonValueKind.Null)
                scheme = new RecordedScheme(named.GetProperty("name").GetString()!, [.. named.GetProperty("setupInputs").EnumerateArray().Select(static input => input.GetString()!)],
                    named.GetProperty("autoRunAsMoonwalk").GetBoolean());
            if (list.RootElement.TryGetProperty("settings", out JsonElement switched))
                settings.AddRange(switched.EnumerateArray().Select(static setting => setting.GetString()!));
            foreach (JsonElement update in list.RootElement.GetProperty("updates").EnumerateArray())
                updates.Add(MovieUpdate.Read(update));
        }

        var records = new GZipStream(File.OpenRead(Path.Combine(folder, "expected.bin.gz")), CompressionMode.Decompress);
        return new MovieTrace(folder, layout, updates, about.GetProperty("recordCount").GetInt32(), startsFromReset, movieSha256, recordedWith, scheme, settings, records);
    }

    /// <summary>The cartridge's whole memory as the movie's first update began: <see cref="MemoryBytes"/> bytes.</summary>
    /// <exception cref="InvalidDataException">The trace's starting memory is not that long.</exception>
    public byte[] InitialMemory()
    {
        using var packed = new GZipStream(File.OpenRead(Path.Combine(_folder, "initial.wram.gz")), CompressionMode.Decompress);
        using var whole = new MemoryStream();
        packed.CopyTo(whole);
        byte[] bytes = whole.ToArray();
        if (bytes.Length != RecordHeaderBytes + MemoryBytes)
            throw new InvalidDataException($"The starting memory of {Name} is {bytes.Length} bytes; {RecordHeaderBytes + MemoryBytes} were expected.");
        return bytes[RecordHeaderBytes..];
    }

    /// <summary>
    /// Reads on to the record numbered <paramref name="record"/>, which must not lie before the one last read: the
    /// records are kept as differences, so they are read in order, once.
    /// </summary>
    /// <exception cref="InvalidOperationException">The record lies before the one last read.</exception>
    /// <exception cref="InvalidDataException">The trace ends before the record.</exception>
    /// <param name="record">The record's number, from nought; that of the one last read reads nothing more.</param>
    public void ReadTo(int record)
    {
        if (record < _recordsRead - 1)
            throw new InvalidOperationException($"Record {record} of {Name} lies before record {_recordsRead - 1}, which has been read: a trace is read in order.");
        while (_recordsRead <= record)
        {
            _records.ReadExactly(_read);
            RecordFrame = BitConverter.ToInt32(_read, 0);
            for (int index = 0; index < _cells.Length; index++)
                _cells[index] ^= _read[RecordHeaderBytes + index];
            _recordsRead++;
        }
    }

    /// <summary>The 16-bit cell at <paramref name="address"/> of the cartridge's memory, in the record last read.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The layout does not keep that cell.</exception>
    /// <param name="address">The address of the cell's low byte, from the start of the cartridge's working memory.</param>
    public int Word(int address)
    {
        int at = OffsetOf(address);
        return _cells[at] | (_cells[at + 1] << 8);
    }

    /// <summary>Whether the layout keeps the <paramref name="bytes"/> cells from <paramref name="address"/> of the cartridge's memory.</summary>
    /// <param name="address">The address of the first byte.</param>
    /// <param name="bytes">How many bytes from there; they must all lie in one run of the layout.</param>
    public bool Keeps(int address, int bytes) =>
        _ranges.Any(range => address >= range.Start && address + bytes <= range.Start + range.Length);

    /// <summary>Where in <see cref="_cells"/> the 16-bit cell at an address of the cartridge's memory lies.</summary>
    /// <param name="address">The address of the cell's low byte; its high byte must lie in the same run.</param>
    /// <exception cref="ArgumentOutOfRangeException">The layout does not keep both of its bytes.</exception>
    private int OffsetOf(int address)
    {
        for (int index = 0; index < _ranges.Length; index++)
        {
            (int start, int length) = _ranges[index];
            if (address >= start && address + 1 < start + length)
                return _offsets[index] + address - start;
        }

        throw new ArgumentOutOfRangeException(nameof(address), $"The layout \"{Layout}\" does not keep the cell ${address:X4}.");
    }

    /// <inheritdoc/>
    public void Dispose() => _records.Dispose();
}

/// <summary>
/// The scheme of the mods a movie recorded on a ROM hack reads its buttons by (#5894): its name, and the input of it that each of
/// the cartridge's controls of play is, in the order the cartridge keeps their buttons: shot, jump, dash, item cancel, item
/// select, angle down, angle up. The hack keeps those buttons where the cartridge does and gives them its own meanings.
/// </summary>
/// <param name="Name">The scheme's name, one the mods give.</param>
/// <param name="SetupInputs">The scheme's input on each of the cartridge's controls of play, in their order.</param>
public sealed record RecordedScheme(string Name, IReadOnlyList<string> SetupInputs, bool AutoRunAsMoonwalk);
