namespace OggVorbisEncoder.Lookups;

/// <summary>How a band's level has changed from the windows before to the last two, in decibels.</summary>
public struct Delta
{
    /// <summary>A change of a band's level.</summary>
    /// <param name="min">How far the quietest has risen, less than nothing where it has fallen.</param>
    /// <param name="max">How far the loudest has risen, less than nothing where it has fallen.</param>
    public Delta(
        float min,
        float max)
    {
        Min = min;
        Max = max;
    }

    /// <summary>How far the quietest has risen; far enough below 0, the sound has broken off.</summary>
    public float Min;

    /// <summary>How far the loudest has risen; far enough above 0, a sound has struck.</summary>
    public float Max;
}
