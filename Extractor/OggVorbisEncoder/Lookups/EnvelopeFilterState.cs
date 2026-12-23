using System;

namespace OggVorbisEncoder.Lookups;

/// <summary>What one band of one channel remembers of the windows before, by which a jump is told.</summary>
public class EnvelopeFilterState
{
    /// <summary>How many windows' levels are kept from before the one a jump is looked for at.</summary>
    private const int EnvelopePre = 16;
    /// <summary>How many windows' levels are kept in all.</summary>
    private const int EnvelopeAmp = EnvelopePre + EnvelopeLookup.EnvelopePost - 1;
    /// <summary>The band's levels in the last windows, written round and round.</summary>
    private readonly float[] _ampBuffer = new float[EnvelopeAmp];

    /// <summary>The energy of the lowest lines in the last fifteen windows, written round and round; kept by a channel's first band alone.</summary>
    private readonly float[] _nearBuffer = new float[15];
    /// <summary>Where the next level goes in its buffer.</summary>
    private int _ampPointer;
    /// <summary>The sum of the energies kept.</summary>
    private float _nearDcAcc;
    /// <summary>The sum of the energies since the buffer last came round, from which the other is begun afresh.</summary>
    private float _nearDcPartialAcc;

    /// <summary>Where the next energy goes in its buffer.</summary>
    private int _nearPointer;

    /// <summary>
    ///     The level the lowest lines spread to those above them, from their mean over the last windows: anything quieter is
    ///     taken for it, less and less up the lines.
    /// </summary>
    /// <param name="input">The energy of the window's lowest lines.</param>
    /// <returns>The level at the lowest line, in decibels, 15 below the mean's own.</returns>
    public float SpreadNearDc(float input)
    {
        // the accumulation is regularly refreshed from scratch to avoid floating point creep 
        if (_nearPointer == 0)
        {
            _nearDcAcc = _nearDcPartialAcc + input;
            _nearDcPartialAcc = input;
        }
        else
        {
            _nearDcAcc += input;
            _nearDcPartialAcc += input;
        }

        // The average is of this window and all those kept, so it is read before the oldest is taken out (libvorbis's
        // envelope.c, _ve_amp).
        var decay = _nearDcAcc;
        _nearDcAcc -= _nearBuffer[_nearPointer];
        _nearBuffer[_nearPointer] = input;

        decay *= (float)(1.0 / (_nearBuffer.Length + 1));

        _nearPointer++;
        if (_nearPointer >= _nearBuffer.Length)
            _nearPointer = 0;

        return (float)(decay.ToDecibel() * .5 - 15f);
    }

    /// <summary>How the band's level in this window and the last differs from the windows before them, and keeps the level.</summary>
    /// <param name="amplitude">The band's level in this window, in decibels.</param>
    /// <param name="stretch">How many windows before those two are compared with, up to 15.</param>
    /// <returns>How far the lower of the two is from the lowest before, and the higher from the highest.</returns>
    public Delta ConvertAmplitudeToDelta(float amplitude, int stretch)
    {
        float preMax = -99999f, preMin = 99999f;

        var p = _ampPointer;
        if (--p < 0)
            p += EnvelopeAmp;

        var postMax = Math.Max(amplitude, _ampBuffer[p]);
        var postMin = Math.Min(amplitude, _ampBuffer[p]);

        for (var i = 0; i < stretch; i++)
        {
            if (--p < 0)
                p += EnvelopeAmp;

            preMax = Math.Max(preMax, _ampBuffer[p]);
            preMin = Math.Min(preMin, _ampBuffer[p]);
        }

        _ampBuffer[_ampPointer] = amplitude;
        _ampPointer++;

        if (_ampPointer >= _ampBuffer.Length)
            _ampPointer = 0;

        return new Delta(
            postMin - preMin,
            postMax - preMax);
    }
}
