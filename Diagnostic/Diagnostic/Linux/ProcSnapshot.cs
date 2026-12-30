using System.Buffers.Binary;
using System.Globalization;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// What /proc says of the processes already running as the recording begins (#5893), which the kernel's own records
/// begin too late to name: every thread's name, every mapping of code into a process, with the build id of the file
/// mapped where it has one, and the address of the kernel's code. <c>perf record</c> writes the same from the same place.
/// Read as root, which sees every process.
/// </summary>
internal static class ProcSnapshot
{
    /// <summary>A mapping of code into a process, as its <c>maps</c> gives it.</summary>
    /// <param name="Process">The process.</param>
    /// <param name="Start">Where the mapping begins.</param>
    /// <param name="End">Where it ends.</param>
    /// <param name="Offset">Where in the file it begins.</param>
    /// <param name="Major">The file's device's major number.</param>
    /// <param name="Minor">Its minor number.</param>
    /// <param name="Inode">The file's inode.</param>
    /// <param name="Protection">mmap's protection bits: read, write, execute.</param>
    /// <param name="Sharing">mmap's sharing: shared or private.</param>
    /// <param name="Path">The file's path, or what the kernel names memory of no file by.</param>
    /// <param name="BuildId">The file's build id, or none.</param>
    public sealed record Mapping(int Process, ulong Start, ulong End, ulong Offset, uint Major, uint Minor, ulong Inode,
        uint Protection, uint Sharing, string Path, byte[]? BuildId);

    /// <summary>What perf names code in memory that no file holds.</summary>
    private const string Anonymous = "//anon";

    /// <summary>The records that name everything running now: each process's threads, and its code.</summary>
    /// <returns>The records, in the order perf writes them: a process's threads, then its mappings.</returns>
    public static IEnumerable<byte[]> Records()
    {
        var buildIds = new Dictionary<string, byte[]?>(StringComparer.Ordinal);
        foreach (int process in Numbered("/proc"))
        {
            // A process may end while it is read: what it no longer has is passed over, as perf passes it over.
            List<byte[]> records = [];
            try
            {
                foreach (int thread in Numbered($"/proc/{process}/task"))
                    records.Add(PerfRecords.Comm(process, thread, File.ReadAllText($"/proc/{process}/task/{thread}/comm").TrimEnd('\n')));
                foreach (Mapping map in Mappings(process, buildIds))
                    records.Add(PerfRecords.Mmap2(map));
            }
            catch (Exception ended) when ((ended is DirectoryNotFoundException or FileNotFoundException) && !Directory.Exists($"/proc/{process}"))
            {
                continue;
            }

            foreach (byte[] record in records)
                yield return record;
        }
    }

    /// <summary>The address of the kernel's <c>_text</c>, which only root is shown.</summary>
    /// <returns>The address.</returns>
    /// <exception cref="InvalidOperationException">/proc/kallsyms gives no address of _text.</exception>
    public static ulong KernelText()
    {
        foreach (string line in File.ReadLines("/proc/kallsyms"))
        {
            string[] parts = line.Split(' ');
            if (parts.Length >= 3 && parts[2] == "_text")
            {
                ulong address = ulong.Parse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                if (address == 0)
                    throw new InvalidOperationException("/proc/kallsyms hides the kernel's addresses (kernel.kptr_restrict).");
                return address;
            }
        }

        throw new InvalidOperationException("/proc/kallsyms names no _text.");
    }

    /// <summary>The numbers that name the folders in <paramref name="folder"/>: processes in /proc, threads in a task folder.</summary>
    private static IEnumerable<int> Numbered(string folder) =>
        Directory.EnumerateDirectories(folder)
            .Select(Path.GetFileName)
            .Select(name => int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out int number) ? number : -1)
            .Where(number => number > 0)
            .Order();

    /// <summary>The mappings of code into <paramref name="process"/>.</summary>
    /// <param name="process">The process.</param>
    /// <param name="buildIds">The build ids already read, by path.</param>
    private static IEnumerable<Mapping> Mappings(int process, Dictionary<string, byte[]?> buildIds)
    {
        foreach (string line in File.ReadAllLines($"/proc/{process}/maps"))
        {
            // start-end perms offset major:minor inode [path]
            string[] parts = line.Split(' ', 6, StringSplitOptions.RemoveEmptyEntries);
            string permissions = parts[1];
            if (permissions[2] != 'x')
                continue;
            string[] range = parts[0].Split('-');
            string[] device = parts[3].Split(':');
            ulong inode = ulong.Parse(parts[4], CultureInfo.InvariantCulture);
            string path = parts.Length > 5 ? parts[5].Trim() : "";
            bool isFile = inode != 0 && path.StartsWith('/');
            byte[]? buildId = null;
            // Read through the process's own root, as a process in a container of its own (Steam's, Flatpak's) names its
            // files as that container sees them, and so cached by that path.
            string seen = $"/proc/{process}/root{path}";
            if (isFile && !path.EndsWith(" (deleted)", StringComparison.Ordinal) && !buildIds.TryGetValue(seen, out buildId))
                buildIds[seen] = buildId = ElfBuildId.Of(seen);
            yield return new Mapping(
                process,
                Hex(range[0]), Hex(range[1]), Hex(parts[2]),
                (uint)Hex(device[0]), (uint)Hex(device[1]), inode,
                (permissions[0] == 'r' ? 1u : 0) | (permissions[1] == 'w' ? 2u : 0) | 4u,
                permissions[3] == 's' ? 1u : 2u,
                path.Length == 0 ? Anonymous : path,
                buildId);
        }
    }

    /// <summary>A number /proc writes in hexadecimal.</summary>
    private static ulong Hex(string text) => ulong.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
}

/// <summary>
/// The GNU build id of an ELF file (#5893), which names the exact build of a program or library so that its symbols can be
/// found for it on another machine: the descriptor of its NT_GNU_BUILD_ID note, read from the notes its program headers
/// point to.
/// </summary>
internal static class ElfBuildId
{
    /// <summary>The note type, and its owner's name, of a build id.</summary>
    private const uint BuildIdNote = 3;

    /// <summary>The program header type of notes.</summary>
    private const uint NoteHeader = 4;

    /// <summary>The longest build id perf.data's records hold.</summary>
    private const int Longest = 20;

    /// <summary>The build id of the ELF file at <paramref name="path"/>, or none for a file that is not 64-bit ELF or has none.</summary>
    /// <param name="path">The file.</param>
    /// <returns>Its build id, at most 20 bytes, or none.</returns>
    public static byte[]? Of(string path)
    {
        using FileStream file = File.OpenRead(path);
        Span<byte> header = stackalloc byte[64];
        if (file.Read(header) < 64 || !header[..4].SequenceEqual("\x7fELF"u8) || header[4] != 2 || header[5] != 1)
            return null;
        ulong programHeaders = BinaryPrimitives.ReadUInt64LittleEndian(header[32..]);
        int entrySize = BinaryPrimitives.ReadUInt16LittleEndian(header[54..]);
        int entries = BinaryPrimitives.ReadUInt16LittleEndian(header[56..]);
        byte[] entry = new byte[entrySize];
        for (int index = 0; index < entries; index++)
        {
            file.Seek((long)programHeaders + (index * entrySize), SeekOrigin.Begin);
            file.ReadExactly(entry);
            if (BinaryPrimitives.ReadUInt32LittleEndian(entry) != NoteHeader)
                continue;
            ulong offset = BinaryPrimitives.ReadUInt64LittleEndian(entry.AsSpan(8));
            ulong size = BinaryPrimitives.ReadUInt64LittleEndian(entry.AsSpan(32));
            byte[] notes = new byte[size];
            file.Seek((long)offset, SeekOrigin.Begin);
            file.ReadExactly(notes);
            if (Find(notes) is { } id)
                return id;
        }

        return null;
    }

    /// <summary>The build id among <paramref name="notes"/>, or none.</summary>
    private static byte[]? Find(ReadOnlySpan<byte> notes)
    {
        int at = 0;
        while (at + 12 <= notes.Length)
        {
            int nameSize = (int)BinaryPrimitives.ReadUInt32LittleEndian(notes[at..]);
            int descriptorSize = (int)BinaryPrimitives.ReadUInt32LittleEndian(notes[(at + 4)..]);
            uint type = BinaryPrimitives.ReadUInt32LittleEndian(notes[(at + 8)..]);
            int name = at + 12;
            int descriptor = name + Aligned(nameSize);
            if (descriptor + descriptorSize > notes.Length)
                return null;
            if (type == BuildIdNote && nameSize == 4 && notes.Slice(name, 4).SequenceEqual("GNU\0"u8))
                return notes.Slice(descriptor, Math.Min(descriptorSize, Longest)).ToArray();
            at = descriptor + Aligned(descriptorSize);
        }

        return null;
    }

    /// <summary>A note's field size, padded to four bytes.</summary>
    private static int Aligned(int size) => (size + 3) & ~3;
}
