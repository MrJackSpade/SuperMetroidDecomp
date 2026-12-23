using System;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder.Lookups;

/// <summary>What the masking keeps of a stream from one block to the next: how loud it has been.</summary>
public class PsyGlobalLookup
{
    /// <summary>The level, in decibels, that stands for silence.</summary>
    private const int NegativeInfinite = -9999;

    /// <summary>The setup, for how fast the level dies away.</summary>
    private readonly PsyGlobal _psyGlobal;

    /// <summary>The level kept, never less than silence.</summary>
    private float _ampMax;

    /// <summary>A stream that has been silent so far.</summary>
    /// <param name="global">The setup, for how fast the level dies away.</param>
    public PsyGlobalLookup(PsyGlobal global)
    {
        _psyGlobal = global;
        AmpMax = NegativeInfinite;
    }

    /// <summary>The loudest the stream has been, in decibels, as far as it has died away since.</summary>
    public float AmpMax
    {
        get { return _ampMax; }
        private set { _ampMax = Math.Max(NegativeInfinite, value); }
    }

    /// <summary>Lets the level die away for as long as a block lasts.</summary>
    /// <param name="n">Half the block's samples, which is how far it moves the stream on.</param>
    /// <param name="sampleRate">How many samples a second a channel has.</param>
    public void DecayAmpMax(int n, int sampleRate)
    {
        var secs = (float)n / sampleRate;
        AmpMax += secs * _psyGlobal.AmpMaxAttPerSec;
    }

    /// <summary>Raises the level to a block's loudest line, where that is over it; it dies away from there in the blocks after.</summary>
    /// <param name="level">The loudest line, in decibels.</param>
    public void RaiseAmpMax(float level)
    {
        if (level > AmpMax)
            AmpMax = level;
    }
}
