using System;

namespace OggVorbisEncoder.Lookups;

/// <summary>A band the sound's jumps are listened for in, some of a small window's levels side by side.</summary>
public class EnvelopeBand
{
    /// <summary>A band whose levels are weighed by half a sine, the middle ones the most.</summary>
    /// <param name="begin">The first level it takes.</param>
    /// <param name="windowLength">How many it takes.</param>
    public EnvelopeBand(
        int begin,
        int windowLength)
    {
        Begin = begin;
        Window = new float[windowLength];

        for (var i = 0; i < Window.Length; i++)
        {
            Window[i] = (float)Math.Sin((i + .5) / Window.Length * Math.PI);
            Total += Window[i];
        }

        Total = (float)(1.0 / Total);
    }

    /// <summary>The first level it takes, each level being of two lines of the window's transform.</summary>
    public int Begin { get; }
    /// <summary>How much each level it takes counts.</summary>
    public float[] Window { get; }
    /// <summary>One over the sum of those weights, which makes the weighed sum a mean.</summary>
    public float Total { get; }
}
