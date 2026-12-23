namespace OggVorbisEncoder.Setup;

/// <summary>How many lines about each the noise is measured over at the least, in one kind of block.</summary>
public class NoiseGuard
{
    /// <summary>The fewest lines, and how many the second measure takes.</summary>
    /// <param name="low">The fewest below the line.</param>
    /// <param name="high">The fewest above it.</param>
    /// <param name="fix">How many the second measure takes.</param>
    public NoiseGuard(int low, int high, int fix)
    {
        Low = low;
        High = high;
        Fixed = fix;
    }

    /// <summary>The fewest lines below each that count, where the part of the ear's scale about it has fewer.</summary>
    public int Low { get; }
    /// <summary>The fewest lines above it that count, likewise.</summary>
    public int High { get; }
    /// <summary>How many lines about each the spread of the noise is measured over a second time, whatever the frequency.</summary>
    public int Fixed { get; }
}
