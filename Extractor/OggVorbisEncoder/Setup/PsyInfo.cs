using System.Linq;

namespace OggVorbisEncoder.Setup;

/// <summary>How much of one kind of block the ear is taken not to hear: what its masks are worked out by.</summary>
public class PsyInfo
{
    /// <summary>How many bands the masking is set in, half an octave each, from 62.5 hertz.</summary>
    public const int Bands = 17;
    /// <summary>How many whole decibels of spread the noise's mask is listed for.</summary>
    private const int NoiseCompandLevels = 40;
    /// <summary>How many bit rates have a mask of their own; this encoder uses the middle one alone.</summary>
    private const int NoiseCurves = 3;
    /// <summary>What <see cref="NoiseCompand"/> holds.</summary>
    private float[] _noiseCompand;
    /// <summary>What <see cref="NoiseOffset"/> holds.</summary>
    private float[][] _noiseOffset;
    /// <summary>What <see cref="ToneAtt"/> holds.</summary>
    private float[] _toneAtt;

    /// <summary>What <see cref="ToneMasterAtt"/> holds.</summary>
    private float[] _toneMasterAtt;

    /// <summary>The masking of one kind of block, each array made as long as its bands, its levels or its bit rates.</summary>
    /// <param name="blockFlag">The size of the block: 0 for short, 1 for long.</param>
    /// <param name="athAdjAtt">How far under the block's loudest the threshold of hearing is put.</param>
    /// <param name="athMaxAtt">The least its place may sink to.</param>
    /// <param name="toneMasterAtt">What is added to the whole mask of the tones, by the bit rate.</param>
    /// <param name="toneCenterBoost">What is added to a masking curve at the tone itself.</param>
    /// <param name="toneDecay">What is added besides for each eighth of an octave from it.</param>
    /// <param name="toneAbsLimit">The most a tone's mask may reach.</param>
    /// <param name="toneAtt">What is added to the curves of each band.</param>
    /// <param name="noiseMaskP">Not used by the encoder.</param>
    /// <param name="noiseMaxSuppress">The most the noise's mask may reach.</param>
    /// <param name="noiseWindowLow">How far below a line its noise is measured, in Barks.</param>
    /// <param name="noiseWindowHigh">How far above it, in Barks.</param>
    /// <param name="noiseWindowLowMin">The fewest lines below it that count.</param>
    /// <param name="noiseWindowHighMin">The fewest above it.</param>
    /// <param name="noiseWindowFixed">How many lines the second measure takes.</param>
    /// <param name="noiseOffset">What is added to the noise's mask, by the bit rate and the band.</param>
    /// <param name="noiseCompand">What is added to it by the spread of the noise.</param>
    /// <param name="maxCurveDecibel">The level the stream's loudest is taken to be played at.</param>
    /// <param name="normalize">Whether lost noise is made up for.</param>
    /// <param name="normalStart">The line from which up it is.</param>
    /// <param name="normalPartition">How many lines at a time.</param>
    /// <param name="normalThreshold">How much must have been lost for a line to be raised.</param>
    public PsyInfo(
        int blockFlag,
        float athAdjAtt,
        float athMaxAtt,
        float[] toneMasterAtt,
        float toneCenterBoost,
        float toneDecay,
        float toneAbsLimit,
        float[] toneAtt,
        int noiseMaskP,
        float noiseMaxSuppress,
        float noiseWindowLow,
        float noiseWindowHigh,
        int noiseWindowLowMin,
        int noiseWindowHighMin,
        int noiseWindowFixed,
        float[][] noiseOffset,
        float[] noiseCompand,
        float maxCurveDecibel,
        bool normalize,
        int normalStart,
        int normalPartition,
        double normalThreshold)
    {
        BlockFlag = blockFlag;
        AthAdjAtt = athAdjAtt;
        AthMaxAtt = athMaxAtt;
        ToneMasterAtt = toneMasterAtt;
        ToneCenterBoost = toneCenterBoost;
        ToneDecay = toneDecay;
        ToneAbsLimit = toneAbsLimit;
        ToneAtt = toneAtt;
        NoiseMaskP = noiseMaskP;
        NoiseMaxSuppress = noiseMaxSuppress;
        NoiseWindowLow = noiseWindowLow;
        NoiseWindowHigh = noiseWindowHigh;
        NoiseWindowLowMin = noiseWindowLowMin;
        NoiseWindowHighMin = noiseWindowHighMin;
        NoiseWindowFixed = noiseWindowFixed;
        NoiseOffset = noiseOffset;
        NoiseCompand = noiseCompand;
        MaxCurveDecibel = maxCurveDecibel;
        Normalize = normalize;
        NormalStart = normalStart;
        NormalPartition = normalPartition;
        NormalThreshold = normalThreshold;
    }

    /// <summary>The size of the block: 0 for short, 1 for long.</summary>
    public int BlockFlag { get; set; }

    /// <summary>How far under the block's loudest line the threshold of hearing is put, in decibels, less than nothing.</summary>
    public float AthAdjAtt { get; set; }
    /// <summary>The least that threshold's place may sink to in a quiet block, in decibels.</summary>
    public float AthMaxAtt { get; set; }

    /// <summary>What is added to the whole mask of the tones, in decibels, at each of three bit rates; the middle one is used.</summary>
    public float[] ToneMasterAtt
    {
        get { return _toneMasterAtt; }
        private set { _toneMasterAtt = value.ToFixedLength(NoiseCurves); }
    }

    /// <summary>What is added to a masking curve at the tone itself, in decibels.</summary>
    public float ToneCenterBoost { get; set; }
    /// <summary>What is added to the curve besides for each eighth of an octave from the tone, in decibels, until the two cancel out.</summary>
    public float ToneDecay { get; set; }
    /// <summary>The most a tone's mask may reach, in decibels.</summary>
    public float ToneAbsLimit { get; set; }

    /// <summary>What is added to the masking curves of each band, in decibels, from the lowest band.</summary>
    public float[] ToneAtt
    {
        get { return _toneAtt; }
        private set { _toneAtt = value.ToFixedLength(Bands); }
    }

    /// <summary>Not used by the encoder, and 1 in every setup.</summary>
    public int NoiseMaskP { get; }
    /// <summary>The most the noise's mask may reach, in decibels.</summary>
    public float NoiseMaxSuppress { get; set; }
    /// <summary>How far below a line its noise is measured, in Barks, the bands the ear hears in.</summary>
    public float NoiseWindowLow { get; }
    /// <summary>How far above a line its noise is measured, in Barks.</summary>
    public float NoiseWindowHigh { get; }
    /// <summary>The fewest lines below it that count, where that part of the scale has fewer.</summary>
    public int NoiseWindowLowMin { get; set; }
    /// <summary>The fewest lines above it that count, likewise.</summary>
    public int NoiseWindowHighMin { get; set; }
    /// <summary>How many lines about each the spread of the noise is measured over a second time, whatever the frequency.</summary>
    public int NoiseWindowFixed { get; set; }

    /// <summary>What is added to the noise's mask, in decibels, at each of three bit rates, of which the middle one is used, in each band.</summary>
    public float[][] NoiseOffset
    {
        get { return _noiseOffset; }
        private set
        {
            var fixedValue = value.Select(s => s.ToFixedLength(Bands).ToArray());
            _noiseOffset = fixedValue.ToArray().ToFixedLength(NoiseCurves);
        }
    }

    /// <summary>What is added to the noise's own level for its mask, in decibels, at each whole decibel of its spread from 0 to 39.</summary>
    public float[] NoiseCompand
    {
        get { return _noiseCompand; }
        private set { _noiseCompand = value.ToFixedLength(NoiseCompandLevels); }
    }

    /// <summary>The level, in decibels, the stream's loudest is taken to be played at, by which a tone's masking curve is chosen.</summary>
    public float MaxCurveDecibel { get; set; }

    /// <summary>Whether noise that is lost in the rounding is made up for, as it is in every stream's setup.</summary>
    public bool Normalize { get; set; }
    /// <summary>The line from which up it is made up for.</summary>
    public int NormalStart { get; set; }
    /// <summary>How many lines at a time the channels are rounded and coupled, and lost noise made up for.</summary>
    public int NormalPartition { get; set; }
    /// <summary>How much must have been lost, of a line's least height, for a line to be raised to it.</summary>
    public double NormalThreshold { get; set; }

    /// <summary>A copy with arrays of its own, for a stream to change.</summary>
    public PsyInfo Clone() => new PsyInfo(
        BlockFlag,
        AthAdjAtt,
        AthMaxAtt,
        ToneMasterAtt.ToArray(),
        ToneCenterBoost,
        ToneDecay,
        ToneAbsLimit,
        ToneAtt.ToArray(),
        NoiseMaskP,
        NoiseMaxSuppress,
        NoiseWindowLow,
        NoiseWindowHigh,
        NoiseWindowLowMin,
        NoiseWindowHighMin,
        NoiseWindowFixed,
        NoiseOffset.Select(s => s.ToArray()).ToArray(),
        NoiseCompand.ToArray(),
        MaxCurveDecibel,
        Normalize,
        NormalStart,
        NormalPartition,
        NormalThreshold);
}
