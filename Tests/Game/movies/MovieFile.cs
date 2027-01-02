using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace Game.Tests.Movies;

/// <summary>
/// A movie's own file, as its recorder wrote it: the buttons held on every frame of the movie. A trace's updates carry
/// their own buttons; the file is read for the frames the cartridge spends inside one update, reading the controller
/// itself: a message box's.
/// </summary>
public sealed class MovieFile
{
    /// <summary>
    /// The folders the repository's movies are kept under, from its root: the fixtures, and the owner's own recordings,
    /// which are in a checkout only where they have been fetched.
    /// </summary>
    private static readonly string[] MovieFolders = ["Tests/TestFixtures", "Tests/GlitchDemos"];

    /// <summary>How much memory the cartridge keeps while switched off.</summary>
    private const int KeptBytes = 0x2000;

    /// <summary>The buttons held on each frame of the movie, as the cartridge's controller word has them.</summary>
    private readonly int[] _frames;

    /// <summary>A movie already read from its recorder's format.</summary>
    /// <param name="frames">The buttons held on each frame, from the movie's first.</param>
    /// <param name="keptMemory">The cartridge's kept memory at the start; empty for a movie begun from a snapshot.</param>
    private MovieFile(int[] frames, byte[] keptMemory) => (_frames, KeptMemory) = (frames, keptMemory);

    /// <summary>
    /// The cartridge's kept memory as the movie is switched on with it: its saved games, if it holds any
    /// (<see cref="Game.Saves.CartridgeSave"/>). Empty for a movie that begins from a snapshot: its start is the snapshot's.
    /// </summary>
    public byte[] KeptMemory { get; }

    /// <summary>The cartridge's buttons held on <paramref name="frame"/> of the movie, as its controller word has them.</summary>
    /// <param name="frame">The frame, counted from nought at the movie's start, those of hardware lag among them.</param>
    public int ButtonsOn(int frame) => _frames[frame];

    /// <summary>Reads the movie file of <paramref name="trace"/>, from the repository at <paramref name="repository"/>.</summary>
    /// <exception cref="InvalidDataException">No movie of the repository's is the one the trace was made from, or it is of a kind this does not read.</exception>
    /// <param name="trace">The trace, whose digest of the movie finds the file: the repository's movie with that SHA-256.</param>
    /// <param name="repository">The folder the files' paths begin from: the checkout, or a device's copy of the part of it needed.</param>
    public static MovieFile Of(MovieTrace trace, string repository)
    {
        ArgumentNullException.ThrowIfNull(trace);
        // The trace's movie is the one of the repository's movies whose SHA-256 is the one the trace was made from.
        foreach (string folder in MovieFolders.Select(folder => Path.Combine(repository, folder)).Where(Directory.Exists))
        {
            foreach (string file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Where(file => file.EndsWith(".smv", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".lsmv", StringComparison.OrdinalIgnoreCase))
                .Order(StringComparer.Ordinal))
            {
                byte[] bytes = File.ReadAllBytes(file);
                if (!string.Equals(Convert.ToHexString(Sha256.Hash(bytes)), trace.MovieSha256, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (bytes.AsSpan(0, 4).SequenceEqual("SMV\x1a"u8))
                    return FromSnes9x(bytes);
                if (bytes.AsSpan(0, 4).SequenceEqual("PK\x03\x04"u8))
                    return FromLsnes(bytes);
                throw new InvalidDataException($"{file} is neither a Snes9x nor an lsnes movie.");
            }
        }

        throw new InvalidDataException($"No movie file in the repository has the SHA-256 {trace.MovieSha256} that the trace \"{trace.Name}\" was made from.");
    }


    /// <summary>A Snes9x movie of one controller: a 16-bit word a frame, and before them the cartridge's kept memory or a snapshot.</summary>
    /// <param name="movie">The whole of the <c>.smv</c> file.</param>
    private static MovieFile FromSnes9x(byte[] movie)
    {
        const int FrameCountField = 0x10, ControllerCountField = 0x14, OptionsField = 0x15, StateOffsetField = 0x18, ControllerOffsetField = 0x1c;
        const byte StartsFromReset = 0x01;
        if (movie[ControllerCountField] != 1)
            throw new InvalidDataException("Only movies of one controller are read.");
        int count = BinaryPrimitives.ReadInt32LittleEndian(movie.AsSpan(FrameCountField));
        int offset = BinaryPrimitives.ReadInt32LittleEndian(movie.AsSpan(ControllerOffsetField));
        var frames = new int[count + 1];
        for (int frame = 0; frame <= count; frame++)
            frames[frame] = BinaryPrimitives.ReadUInt16LittleEndian(movie.AsSpan(offset + 2 * frame));
        if ((movie[OptionsField] & StartsFromReset) == 0)
            return new MovieFile(frames, []);

        // The kept memory the cartridge is switched on with, which Snes9x may have packed.
        int start = BinaryPrimitives.ReadInt32LittleEndian(movie.AsSpan(StateOffsetField));
        byte[] saved = movie.AsSpan(start, offset - start).ToArray();
        if (saved.Length >= 2 && saved[0] == 0x1f && saved[1] == 0x8b)
        {
            using var packed = new GZipStream(new MemoryStream(saved), CompressionMode.Decompress);
            using var whole = new MemoryStream();
            packed.CopyTo(whole);
            saved = whole.ToArray();
        }

        if (saved.Length < KeptBytes)
            throw new InvalidDataException("The movie's kept memory is shorter than the cartridge's.");
        return new MovieFile(frames, saved[..KeptBytes]);
    }

    /// <summary>An lsnes movie recorded from switching on with one controller: a line of text a frame.</summary>
    /// <param name="movie">The whole of the <c>.lsmv</c> file, a zip archive.</param>
    private static MovieFile FromLsnes(byte[] movie)
    {
        using var archive = new ZipArchive(new MemoryStream(movie), ZipArchiveMode.Read);
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (entry.FullName.StartsWith("moviesram", StringComparison.Ordinal) || entry.FullName.StartsWith("savestate", StringComparison.Ordinal))
                throw new InvalidDataException($"The lsnes movie's member {entry.FullName} is a start this does not read.");
        }

        ZipArchiveEntry input = archive.GetEntry("input") ?? throw new InvalidDataException("The lsnes movie has no input.");
        using var reader = new StreamReader(input.Open(), Encoding.UTF8);
        var frames = new List<int>();
        foreach (string raw in reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            string line = raw.TrimEnd('\r');
            int bar = line.IndexOf('|');
            string pad = bar < 0 ? "" : line[(bar + 1)..];
            if (!line.StartsWith('F') || pad.Length != 12)
                throw new InvalidDataException($"The lsnes movie's input line {frames.Count} is not one frame of one controller.");
            // The buttons in the order B Y Select Start Up Down Left Right A X L R: the cartridge's word from its top bit down.
            int word = 0;
            for (int index = 0; index < 12; index++)
            {
                if (pad[index] != '.')
                    word |= 1 << (15 - index);
            }

            frames.Add(word);
        }

        // With no kept memory of its own, lsnes switches the cartridge on with every byte of it set.
        var kept = new byte[KeptBytes];
        Array.Fill(kept, (byte)0xff);
        return new MovieFile([.. frames], kept);
    }
}
