using System.Linq;

namespace OggVorbisEncoder.Setup;

/// <summary>What every kind of block of a stream shares of the masking: the jumps of the sound, and the coupling of channels.</summary>
public class PsyGlobal
{
    /// <summary>How many bands the sound's jumps are listened for in.</summary>
    public const int EnvelopeBands = 7;

    /// <summary>How many bit rates a packet may be tried at where its rate is managed; this encoder uses the middle one alone.</summary>
    public const int PacketBlobs = 15;

    /// <summary>The settings, each array made as long as its bands or its bit rates.</summary>
    /// <param name="eighthOctaveLines">How finely the tones' mask is worked out.</param>
    /// <param name="preEchoThreshold">How far a band must rise to be a strike.</param>
    /// <param name="postEchoThreshold">How far a band must fall to be a breaking off.</param>
    /// <param name="stretchPenalty">How much harder both are made just after a strike.</param>
    /// <param name="preEchoMinEnergy">The level anything quieter is taken for.</param>
    /// <param name="ampMaxAttPerSecond">How fast the stream's loudest dies away.</param>
    /// <param name="couplingPerKilohertz">Where the point limit is, in kilohertz.</param>
    /// <param name="couplingPointLimit">Where the point limit is, in lines, by the size of block.</param>
    /// <param name="couplingPrePointAmp">How loud a line below the point limit must be to be coupled without loss.</param>
    /// <param name="couplingPostPointAmp">How loud one above it must be.</param>
    /// <param name="slidingLowPass">The line the coupling ends at, by the size of block.</param>
    public PsyGlobal(
        int eighthOctaveLines,
        float[] preEchoThreshold,
        float[] postEchoThreshold,
        float stretchPenalty,
        float preEchoMinEnergy,
        float ampMaxAttPerSecond,
        int[] couplingPerKilohertz,
        int[][] couplingPointLimit,
        int[] couplingPrePointAmp,
        int[] couplingPostPointAmp,
        int[][] slidingLowPass)
    {
        EighthOctaveLines = eighthOctaveLines;

        PreEchoThreshold = preEchoThreshold.ToFixedLength(EnvelopeBands);
        PostEchoThreshold = postEchoThreshold.ToFixedLength(EnvelopeBands);

        StretchPenalty = stretchPenalty;
        PreEchoMinEnergy = preEchoMinEnergy;
        AmpMaxAttPerSec = ampMaxAttPerSecond;

        CouplingPerKilohertz = couplingPerKilohertz.ToFixedLength(PacketBlobs);
        CouplingPrePointAmp = couplingPrePointAmp.ToFixedLength(PacketBlobs);
        CouplingPostPointAmp = couplingPostPointAmp.ToFixedLength(PacketBlobs);

        CouplingPointLimit = couplingPointLimit.Select(s => s.ToFixedLength(PacketBlobs)).ToArray();
        SlidingLowPass = slidingLowPass.Select(s => s.ToFixedLength(PacketBlobs)).ToArray();
    }

    /// <summary>How many steps an eighth of an octave is split into as the tones' mask is worked out.</summary>
    public int EighthOctaveLines { get; }

    // for block long/short tuning; encode only 
    /// <summary>How many decibels each band must rise by to be a strike, for which short blocks are used.</summary>
    public float[] PreEchoThreshold { get; }

    /// <summary>How far each band must fall to be a breaking off, in decibels, less than nothing.</summary>
    public float[] PostEchoThreshold { get; }

    /// <summary>How many decibels more both take just after a strike; it lessens with each window since.</summary>
    public float StretchPenalty { get; }

    /// <summary>The level, in decibels, that anything quieter is taken for as jumps are looked for.</summary>
    public float PreEchoMinEnergy { get; }

    /// <summary>How the stream's loudest changes in a second, in decibels: less than nothing, as it dies away.</summary>
    public float AmpMaxAttPerSec { get; set; }

    // channel coupling config 
    /// <summary>The point limit in whole kilohertz, by the bit rate; a residue limited to it ends there.</summary>
    public int[] CouplingPerKilohertz { get; }

    /// <summary>The line from which up the noise is made up for, by the size of block, short then long, and the bit rate.</summary>
    public int[][] CouplingPointLimit { get; }

    /// <summary>
    ///     How loud a line below the point limit must be over its floor to be coupled without loss, by the bit rate, as a
    ///     step from 0, for every line, to 8, for none.
    /// </summary>
    public int[] CouplingPrePointAmp { get; set; }

    /// <summary>The same of a line above the point limit.</summary>
    public int[] CouplingPostPointAmp { get; set; }

    /// <summary>The line from which up channels are not coupled, by the size of block, short then long, and the bit rate.</summary>
    public int[][] SlidingLowPass { get; }

    /// <summary>A copy with arrays of its own, for a stream to change.</summary>
    public PsyGlobal Clone() => new PsyGlobal(
        EighthOctaveLines,
        PreEchoThreshold.ToArray(),
        PostEchoThreshold.ToArray(),
        StretchPenalty,
        PreEchoMinEnergy,
        AmpMaxAttPerSec,
        CouplingPerKilohertz.ToArray(),
        CouplingPointLimit.Select(s => s.ToArray()).ToArray(),
        CouplingPrePointAmp.ToArray(),
        CouplingPostPointAmp.ToArray(),
        SlidingLowPass.Select(s => s.ToArray()).ToArray());
}
