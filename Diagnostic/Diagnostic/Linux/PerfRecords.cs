using System.Buffers.Binary;
using System.Text;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The records perf.data holds that the recording writes itself rather than takes from the kernel (#5893): what names the
/// threads, processes and modules already there as it begins (<see cref="ProcSnapshot"/>), as <c>perf record</c> writes
/// them, and the marker that ends each round of reading every CPU's buffer. Each but the marker ends with the sample fields
/// the event's records carry (<see cref="PerfEvent.SampleIdSize"/>), left as nothing, as perf leaves them on its own.
/// </summary>
internal static class PerfRecords
{
    /// <summary>The marker written after each round of reading every CPU's buffer, by which perf orders what came before it.</summary>
    public static byte[] FinishedRound()
    {
        byte[] record = new byte[PerfEvent.HeaderSize];
        WriteHeader(record, PerfEvent.RecordFinishedRound, 0);
        return record;
    }

    /// <summary>A thread's name.</summary>
    /// <param name="process">Its process.</param>
    /// <param name="thread">The thread.</param>
    /// <param name="name">Its name, as the kernel gives it.</param>
    public static byte[] Comm(int process, int thread, string name)
    {
        byte[] text = Padded(name);
        byte[] record = new byte[PerfEvent.HeaderSize + 8 + text.Length + PerfEvent.SampleIdSize];
        WriteHeader(record, PerfEvent.RecordComm, 0);
        BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(8), process);
        BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(12), thread);
        text.CopyTo(record, 16);
        return record;
    }

    /// <summary>
    /// The kernel's own code, as perf names it: <c>[kernel.kallsyms]_text</c> from the address of <c>_text</c> to the end
    /// of memory, which perf reads the kernel's symbols against.
    /// </summary>
    /// <param name="text">The address of the kernel's <c>_text</c>.</param>
    public static byte[] KernelMmap(ulong text)
    {
        byte[] name = Padded("[kernel.kallsyms]_text");
        byte[] record = new byte[PerfEvent.HeaderSize + 32 + name.Length + PerfEvent.SampleIdSize];
        WriteHeader(record, PerfEvent.RecordMmap, PerfEvent.MiscKernel);
        // The kernel's records are the "process" -1's.
        BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(8), -1);
        BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(12), 0);
        BinaryPrimitives.WriteUInt64LittleEndian(record.AsSpan(16), text);
        BinaryPrimitives.WriteUInt64LittleEndian(record.AsSpan(24), ulong.MaxValue - text);
        BinaryPrimitives.WriteUInt64LittleEndian(record.AsSpan(32), text);
        name.CopyTo(record, 40);
        return record;
    }

    /// <summary>A file, or memory, mapped as code into a process.</summary>
    /// <param name="map">The mapping, as /proc gives it.</param>
    public static byte[] Mmap2(ProcSnapshot.Mapping map)
    {
        byte[] name = Padded(map.Path);
        byte[] record = new byte[PerfEvent.HeaderSize + 64 + name.Length + PerfEvent.SampleIdSize];
        WriteHeader(record, PerfEvent.RecordMmap2, map.BuildId is null ? (ushort)0 : PerfEvent.MiscMmapBuildId);
        Span<byte> body = record.AsSpan(PerfEvent.HeaderSize);
        BinaryPrimitives.WriteInt32LittleEndian(body, map.Process);
        BinaryPrimitives.WriteInt32LittleEndian(body[4..], map.Process);
        BinaryPrimitives.WriteUInt64LittleEndian(body[8..], map.Start);
        BinaryPrimitives.WriteUInt64LittleEndian(body[16..], map.End - map.Start);
        BinaryPrimitives.WriteUInt64LittleEndian(body[24..], map.Offset);
        if (map.BuildId is { } id)
        {
            // The build id in place of the device and inode: its size, two bytes left as nothing, and up to 20 bytes of it.
            body[32] = (byte)id.Length;
            id.CopyTo(body[36..]);
        }
        else
        {
            BinaryPrimitives.WriteUInt32LittleEndian(body[32..], map.Major);
            BinaryPrimitives.WriteUInt32LittleEndian(body[36..], map.Minor);
            BinaryPrimitives.WriteUInt64LittleEndian(body[40..], map.Inode);
        }

        BinaryPrimitives.WriteUInt32LittleEndian(body[56..], map.Protection);
        BinaryPrimitives.WriteUInt32LittleEndian(body[60..], map.Sharing);
        name.CopyTo(body[64..]);
        return record;
    }

    /// <summary>Writes a record's header: its kind, its misc bits and its size, which is the whole record's.</summary>
    private static void WriteHeader(byte[] record, uint kind, ushort misc)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(record, kind);
        BinaryPrimitives.WriteUInt16LittleEndian(record.AsSpan(4), misc);
        BinaryPrimitives.WriteUInt16LittleEndian(record.AsSpan(6), checked((ushort)record.Length));
    }

    /// <summary>A name as a record holds it: its bytes, ended with nothing and padded with nothing to a multiple of eight.</summary>
    private static byte[] Padded(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        byte[] padded = new byte[(bytes.Length / 8 + 1) * 8];
        bytes.CopyTo(padded, 0);
        return padded;
    }
}
