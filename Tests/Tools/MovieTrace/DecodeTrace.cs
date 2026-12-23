using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Text.Json.Nodes;

namespace MovieTrace;

/// <summary>
/// Decodes a committed compact movie trace with the playthroughs' layout, to check the layout as reconstructed and to look
/// at what the records hold: <c>decode-trace &lt;trace folder&gt; [first update] [count]</c>.
/// </summary>
internal static class DecodeTrace
{
    /// <summary>The playthrough layout ("movie-desync"), as Tests/Tools/ReplayTraceCompactor/layouts.json gives it: where each run starts, and how long it is.</summary>
    private static readonly (int Start, int Length)[] Ranges = BuildRanges();

    /// <summary>The layout's runs, each said for what it holds, put in ascending order of address.</summary>
    private static (int Start, int Length)[] BuildRanges()
    {
        List<(int Start, int Length)> ranges =
        [
            (0x05b6, 2),                      // the NMI counter
            (0x05e5, 2),                      // the random number
            (0x0629, 0x0650 - 0x0629),        // the sound queues
            (0x079b, 2),                      // the room
            (0x090f, 0x0915 + 2 - 0x090f),    // the view: X part, X, Y part, Y
            (0x093f, 2),                      // Ceres status
            (0x0943, 0x0948 - 0x0943),        // the escape's time
            (0x0998, 2),                      // the game state
            (0x099c, 2),                      // the door's function
            (0x09a2, 0x09a8 + 2 - 0x09a2),    // equipment and beams, switched on and owned
            (0x09c2, 0x09d6 + 2 - 0x09c2),    // energy to reserves
            (0x0a1c, 2),                      // her pose
            (0x0a94, 0x0a98 - 0x0a94),        // her animation
            (0x0af6, 0x0afc + 2 - 0x0af6),    // her place
            (0x0b2c, 0x0b30 - 0x0b2c),        // her speed down
            (0x0b42, 0x0b4c - 0x0b42),        // her speeds across
            (0x0b64, 0x0c2c - 0x0b64),        // her shots
            (0x0dba, 0x0dc0 - 0x0dba),        // slope and total speed
            .. Enumerable.Range(0, 32).Select(slot => (0x0f78 + slot * 64, 0x1e)),
            (0x0fa8, 0x0fae - 0x0fa8),        // Ridley's words (inside enemy slot 0's stride, after its prefix)
            (0x106a, 0x106e - 0x106a),        // the baby's velocity
            (0x1997, 18 * 2),                 // what enemies launch: kinds
            (0x1a4b, 18 * 2),                 // their places across
            (0x1a93, 18 * 2),                 // their places down
            (0x1b23, 0x1bb3 - 0x1b23),        // their variables to timers
            (0x1f51, 2),                      // the cinematic's function
            (0x2000, 2),                      // Ridley's tail function
            (0x2020, 20 * 7),                 // Ridley's tail
            (0x8026, 2),                      // Ridley's getaway
        ];
        return [.. ranges.OrderBy(range => range.Start).ThenBy(range => range.Length)];
    }

    /// <summary>Where each run's bytes begin in a record's payload.</summary>
    private static readonly Dictionary<int, int> Offsets = BuildOffsets();

    /// <summary>How many bytes of the cartridge's memory a record holds.</summary>
    private static readonly int Payload = Ranges.Sum(range => range.Length);

    /// <summary>Where in a payload each run begins, by the address it starts at, the runs lying one after another.</summary>
    private static Dictionary<int, int> BuildOffsets()
    {
        var offsets = new Dictionary<int, int>();
        int at = 0;
        foreach ((int start, int length) in Ranges)
        {
            offsets[start] = at;
            at += length;
        }
        return offsets;
    }

    /// <summary>Where in a payload one byte of the cartridge's memory lies.</summary>
    /// <param name="address">The byte's address; one the layout does not keep is an error.</param>
    private static int OffsetOf(int address)
    {
        foreach ((int start, int length) in Ranges)
        {
            if (start <= address && address < start + length)
                return Offsets[start] + address - start;
        }
        throw new KeyNotFoundException($"0x{address:x}");
    }

    /// <summary>A 16-bit cell of the cartridge's memory in a record.</summary>
    /// <param name="payload">The record's bytes, its differences already undone.</param>
    /// <param name="address">The address of the cell's low byte.</param>
    private static int Word(byte[] payload, int address)
    {
        int at = OffsetOf(address);
        return payload[at] | (payload[at + 1] << 8);
    }

    /// <summary>
    /// The trace's records in order, each with its number, the movie's frame, where the cartridge's processor stood and its bytes
    /// whole. A trace of another size than the layout or its own manifest says is an error.
    /// </summary>
    /// <param name="folder">The trace's folder.</param>
    private static IEnumerable<(int Index, uint Frame, uint ProgramCounter, byte[] Payload)> Records(string folder)
    {
        JsonNode manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(folder, "compact-manifest.json")))!;
        if (manifest["payloadBytes"]!.GetValue<int>() != Payload)
            throw new InvalidDataException($"the layout comes to {Payload} bytes; the trace's payload is {manifest["payloadBytes"]}");
        byte[] raw;
        using (FileStream file = File.OpenRead(Path.Combine(folder, "expected.bin.gz")))
        using (var unpacked = new GZipStream(file, CompressionMode.Decompress))
        using (var copy = new MemoryStream())
        {
            unpacked.CopyTo(copy);
            raw = copy.ToArray();
        }
        int size = 8 + Payload;
        int count = manifest["recordCount"]!.GetValue<int>();
        if (raw.Length != size * count)
            throw new InvalidDataException($"{raw.Length} bytes is not {count} records of {size}");
        var previous = new byte[Payload];
        for (int index = 0; index < count; index++)
        {
            uint frame = BinaryPrimitives.ReadUInt32LittleEndian(raw.AsSpan(index * size));
            uint programCounter = BinaryPrimitives.ReadUInt32LittleEndian(raw.AsSpan(index * size + 4));
            var next = new byte[Payload];
            for (int at = 0; at < Payload; at++)
                next[at] = (byte)(previous[at] ^ raw[index * size + 8 + at]);
            previous = next;
            yield return (index, frame, programCounter, previous);
        }
    }

    /// <summary>A number in hexadecimal, <c>0x</c> before it, as the tool prints one.</summary>
    /// <param name="value">What is written: a word of the cartridge's memory, or an update's buttons.</param>
    /// <param name="digits">The fewest digits to write it in, noughts before it.</param>
    private static string Hex(int value, int digits) => "0x" + value.ToString("x" + digits.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>Prints a line for each update asked for that has a record: its buttons and the cartridge's state, room and Samus. Gives 0.</summary>
    /// <param name="args">The trace's folder, then perhaps the first update, 0 unless told, and how many, 12 unless told.</param>
    public static int Run(string[] args)
    {
        if (args.Length is < 1 or > 3)
            throw new ArgumentException("usage: decode-trace <trace folder> [first update] [count]");
        string folder = args[0];
        int first = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 0;
        int count = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 12;
        JsonNode updates;
        using (FileStream file = File.OpenRead(Path.Combine(folder, "updates.json.gz")))
        using (var unpacked = new GZipStream(file, CompressionMode.Decompress))
            updates = JsonNode.Parse(unpacked)!;
        JsonArray all = updates["updates"]!.AsArray();
        Dictionary<int, JsonNode> byRecord = all.Where(update => update!["expectedRecord"] is JsonValue)
            .GroupBy(update => update!["expectedRecord"]!.GetValue<int>()).ToDictionary(group => group.Key, group => group.Last()!);
        string firstShown = all[0]!.ToJsonString();
        Console.WriteLine($"payload {Payload} bytes; updates {all.Count} ; first update {(firstShown.Length > 300 ? firstShown[..300] : firstShown)}");
        int shown = 0;
        foreach ((int index, uint frame, _, byte[] payload) in Records(folder))
        {
            if (!byRecord.TryGetValue(index, out JsonNode? update) || update["update"]!.GetValue<int>() < first)
                continue;
            string kind = update["kind"]!.ToString();
            kind = kind.Length > 14 ? kind[..14] : kind;
            Console.WriteLine($"update {update["update"]!.GetValue<int>(),7} frame {frame,7} {kind,-14} in {Hex(update["input"]!.GetValue<int>(), 4)} "
                              + $"state {Hex(Word(payload, 0x0998), 2)} room {Hex(Word(payload, 0x079b), 4)} rng {Hex(Word(payload, 0x05e5), 4)} "
                              + $"Samus {Word(payload, 0x0af6)}.{Word(payload, 0x0af8):x4},{Word(payload, 0x0afa)}.{Word(payload, 0x0afc):x4} "
                              + $"energy {Word(payload, 0x09c2)} view {Word(payload, 0x0911)},{Word(payload, 0x0915)}");
            if (++shown >= count)
                break;
        }
        return 0;
    }
}
