using System.Runtime.InteropServices;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// The frames a keyed voice plays, counted from its key-on: its sample from the start, then the loop entry the bank
/// resolves for its source over and over, and silence before the start. A sample that ends without a loop goes on into
/// its loop entry here too; the DSP has released such a voice to zero gain by then, so nothing reads it audibly. The
/// frames are held as arrays because the band-limited read takes many of them every cycle.
/// </summary>
internal readonly partial struct PlayedSamples : IFrameSource
{
    /// <summary>The keyed sample's frames, or null for a voice never keyed.</summary>
    private readonly short[]? start;
    /// <summary>The loop entry's sample's frames.</summary>
    private readonly short[]? loop;
    /// <summary>Where the loop entry starts in its sample.</summary>
    private readonly int loopStart;
    /// <summary>The loop's length in frames.</summary>
    private readonly int period;

    /// <summary>Follows <paramref name="sample"/> into <paramref name="entry"/>.</summary>
    internal PlayedSamples(ManagedPcmSample sample, PcmLoopEntry entry)
    {
        start = Frames(sample);
        loop = Frames(entry.Sample);
        loopStart = entry.Cursor;
        period = loop.Length - loopStart;
    }

    /// <inheritdoc />
    public void Read(int first, Span<double> into)
    {
        if (start is null)
        {
            into.Clear();
            return;
        }

        // Before the sample, nothing; then the keyed sample's frames; then round and round the loop.
        int at = 0;
        for (; at < into.Length && first + at < 0; at++)
            into[at] = 0;
        for (; at < into.Length && first + at < start.Length; at++)
            into[at] = start[first + at];
        if (at == into.Length)
            return;
        int inLoop = loopStart + (int)((first + at - (long)start.Length) % period);
        for (; at < into.Length; at++)
        {
            into[at] = loop![inLoop];
            if (++inLoop == loop.Length)
                inLoop = loopStart;
        }
    }

    /// <summary>The sample's frames as the array that holds them.</summary>
    /// <exception cref="InvalidDataException">The sample's frames are not array-backed.</exception>
    private static short[] Frames(ManagedPcmSample sample) =>
        MemoryMarshal.TryGetArray(sample.Samples, out ArraySegment<short> segment) && segment.Offset == 0 && segment.Array is { } array && array.Length == segment.Count
            ? array
            : throw new InvalidDataException($"Sample '{sample.Id}' is not held in an array of its own.");
}
