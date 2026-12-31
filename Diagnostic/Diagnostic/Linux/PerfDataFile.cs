using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// Writes a <c>perf.data</c> file (#5893), the format perf's own documentation gives (perf.data-file-format.txt), which
/// <c>perf report</c> and <c>perf script</c> read: its header; the one event recorded (<see cref="PerfEvent"/>) and the
/// ids it has on each CPU; the records; and after them the features that say what machine they were recorded on: its
/// architecture, its CPUs, its kernel's release, the event's name, the command that recorded it and the clock its times are by.
/// </summary>
internal static class PerfDataFile
{
    /// <summary>"PERFILE2", the magic the file begins with, read as a little-endian number.</summary>
    private const ulong Magic = 0x32454c4946524550;

    /// <summary>The header's size: the magic, its own size, an event's size, three sections and the bits of the features.</summary>
    private const int HeaderSize = 104;

    /// <summary>The features written, by perf's numbers for them, in that order.</summary>
    private const int OsRelease = 4, Arch = 6, NrCpus = 7, Cmdline = 11, EventDesc = 12, ClockId = 23;

    /// <summary>The clock's resolution perf.data says its times have, in nanoseconds.</summary>
    private const ulong ClockResolution = 1;

    /// <summary>Writes the file.</summary>
    /// <param name="path">The file's path.</param>
    /// <param name="ids">The event's ids, one for each CPU.</param>
    /// <param name="cpus">How many CPUs the system has and has online.</param>
    /// <param name="records">The records, record after record, as they are to be read.</param>
    /// <param name="command">The command that recorded them, a word each.</param>
    public static void Write(string path, IReadOnlyList<ulong> ids, (int Possible, int Online) cpus, Stream records, IReadOnlyList<string> command)
    {
        PerfEventAttr attr = PerfEvent.Attr;
        byte[] attrBytes = MemoryMarshal.AsBytes(new ReadOnlySpan<PerfEventAttr>(ref attr)).ToArray();
        long attrsAt = HeaderSize, attrsSize = PerfEventAttr.Size + 16;
        long idsAt = attrsAt + attrsSize, idsSize = ids.Count * 8L;
        long dataAt = idsAt + idsSize, dataSize = records.Length - records.Position;

        (int Number, byte[] Content)[] features =
        [
            (OsRelease, Text(File.ReadAllText("/proc/sys/kernel/osrelease").Trim())),
            (Arch, Text(RuntimeInformation.OSArchitecture switch
            {
                Architecture.X64 => "x86_64",
                Architecture.Arm64 => "aarch64",
                var other => throw new PlatformNotSupportedException($"perf names no architecture {other}."),
            })),
            (NrCpus, [.. UInt32(checked((uint)cpus.Possible)), .. UInt32(checked((uint)cpus.Online))]),
            (Cmdline, [.. UInt32(checked((uint)command.Count)), .. command.SelectMany(Text)]),
            (EventDesc, EventDescription(attrBytes, ids)),
            (ClockId, UInt64(ClockResolution)),
        ];

        using var file = new FileStream(path, FileMode.Create, FileAccess.Write);
        Span<byte> header = stackalloc byte[HeaderSize];
        BinaryPrimitives.WriteUInt64LittleEndian(header, Magic);
        BinaryPrimitives.WriteUInt64LittleEndian(header[8..], HeaderSize);
        BinaryPrimitives.WriteUInt64LittleEndian(header[16..], (ulong)attrsSize);
        Section(header[24..], attrsAt, attrsSize);
        Section(header[40..], dataAt, dataSize);
        // The event types' section, which perf no longer reads, is empty.
        foreach ((int number, _) in features)
            header[72 + (number / 8)] |= (byte)(1 << (number % 8));
        file.Write(header);

        file.Write(attrBytes);
        Span<byte> idsSection = stackalloc byte[16];
        Section(idsSection, idsAt, idsSize);
        file.Write(idsSection);
        foreach (ulong id in ids)
            file.Write(UInt64(id));

        records.CopyTo(file);
        if (file.Position != dataAt + dataSize)
            throw new InvalidOperationException($"perf.data's records end at {file.Position}, not at {dataAt + dataSize}.");

        // Each feature's section, in the order of their numbers, then their contents.
        long contentAt = file.Position + (features.Length * 16L);
        Span<byte> section = stackalloc byte[16];
        foreach ((_, byte[] content) in features)
        {
            Section(section, contentAt, content.Length);
            file.Write(section);
            contentAt += content.Length;
        }

        foreach ((_, byte[] content) in features)
            file.Write(content);
    }

    /// <summary>The event's description: how many events, the size of one, and the event, its ids and its name.</summary>
    private static byte[] EventDescription(byte[] attr, IReadOnlyList<ulong> ids) =>
    [
        .. UInt32(1), .. UInt32((uint)attr.Length),
        .. attr, .. UInt32((uint)ids.Count), .. Text(PerfEvent.Name), .. ids.SelectMany(UInt64),
    ];

    /// <summary>Writes a section's place: where it begins and how long it is.</summary>
    private static void Section(Span<byte> into, long at, long size)
    {
        BinaryPrimitives.WriteUInt64LittleEndian(into, (ulong)at);
        BinaryPrimitives.WriteUInt64LittleEndian(into[8..], (ulong)size);
    }

    /// <summary>A string as perf.data's features hold it: its length, then it, ended with nothing and padded with nothing to 64 bytes.</summary>
    private static byte[] Text(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        int length = (bytes.Length / 64 + 1) * 64;
        byte[] held = new byte[4 + length];
        BinaryPrimitives.WriteUInt32LittleEndian(held, (uint)length);
        bytes.CopyTo(held, 4);
        return held;
    }

    private static byte[] UInt32(uint value)
    {
        byte[] bytes = new byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        return bytes;
    }

    private static byte[] UInt64(ulong value)
    {
        byte[] bytes = new byte[8];
        BinaryPrimitives.WriteUInt64LittleEndian(bytes, value);
        return bytes;
    }
}
