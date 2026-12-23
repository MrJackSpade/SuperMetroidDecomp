using System;
using System.Linq;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder.Lookups;

/// <summary>
///     Finds where a stream's sound jumps, in any channel and band, so that short blocks are used there: within a long one
///     the noise of coding it would be heard before the sound that hides it.
/// </summary>
public class EnvelopeLookup
{
    /// <summary>How many windows a band's level after a jump is taken over.</summary>
    public const int EnvelopePost = 2;

    /// <summary>How many samples lie from one window looked at to the next.</summary>
    private const int SearchStep = 64;

    /// <summary>How many samples a window looked at has.</summary>
    private const int WindowLength = 128;

    /// <summary>How many steps short of the last sample the search stops.</summary>
    private const int EnvelopeWindow = 4;

    /// <summary>The fewest windows before that a band's level is compared with.</summary>
    private const int EnvelopeMinStretch = 2;

    /// <summary>The most windows before that a band's level is compared with.</summary>
    private const int EnvelopeMaxStretch = 12; // One third full block

    /// <summary>The bands the sound is listened to in, from the lowest.</summary>
    private readonly EnvelopeBand[] _bands;

    /// <summary>What each band of each channel remembers of the windows before, channel by channel.</summary>
    private readonly EnvelopeFilterState[] _filters;

    /// <summary>The transform of a window.</summary>
    private readonly MdctLookup _mdctLookup;

    /// <summary>What each sample of a window is multiplied by before it is transformed: a sine's square.</summary>
    private readonly float[] _mdctWindow;

    /// <summary>The level, in decibels, that anything quieter is taken for, so that near silence starts no short block.</summary>
    private readonly float _minEnergy;

    /// <summary>The setup's thresholds.</summary>
    private readonly PsyGlobal _psyGlobal;

    /// <summary>The sample the search has marked up to; like the two below, it is counted from the start of the buffer.</summary>
    private int _current;

    /// <summary>The sample of the jump last found.</summary>
    private int _currentMark;

    /// <summary>The sample the next search for a jump begins at.</summary>
    private int _cursor;

    /// <summary>For each step of the buffer, 1 where the sound jumps and 0 elsewhere.</summary>
    private int[] _mark;

    /// <summary>How many windows ago the last strike was, up to twice the most looked back; half of it are looked back.</summary>
    private int _stretch;

    /// <summary>A search at a stream's beginning.</summary>
    /// <param name="psyGlobal">The setup's thresholds.</param>
    /// <param name="info">The stream's setup, for its channels and its long block's size.</param>
    public EnvelopeLookup(PsyGlobal psyGlobal, VorbisInfo info)
    {
        _psyGlobal = psyGlobal;
        var codecSetup = info.CodecSetup;

        _minEnergy = codecSetup.PsyGlobalParam.PreEchoMinEnergy;
        _cursor = codecSetup.BlockSizes[1] / 2;
        _mdctWindow = new float[WindowLength];
        _mdctLookup = new MdctLookup(WindowLength);

        for (var i = 0; i < _mdctWindow.Length; i++)
        {
            _mdctWindow[i] = (float)Math.Sin(i / (WindowLength - 1.0) * Math.PI);
            _mdctWindow[i] *= _mdctWindow[i];
        }

        _bands = new EnvelopeBand[PsyGlobal.EnvelopeBands];

        // Magic follows
        _bands[0] = new EnvelopeBand(2, 4);
        _bands[1] = new EnvelopeBand(4, 5);
        _bands[2] = new EnvelopeBand(6, 6);
        _bands[3] = new EnvelopeBand(9, 8);
        _bands[4] = new EnvelopeBand(13, 8);
        _bands[5] = new EnvelopeBand(17, 8);
        _bands[6] = new EnvelopeBand(22, 8);

        _filters = Enumerable
            .Range(0, PsyGlobal.EnvelopeBands * info.Channels)
            .Select(s => new EnvelopeFilterState())
            .ToArray();

        _mark = new int[WindowLength];
    }

    /// <summary>Counts everything back as the buffer drops its oldest samples.</summary>
    /// <param name="shift">How many samples are dropped.</param>
    public void Shift(int shift)
    {
        var smallsize = _current / SearchStep + EnvelopePost;
        var smallshift = shift / SearchStep;

        Array.Copy(_mark, smallshift, _mark, 0, smallsize - smallshift);

        _current -= shift;
        if (_currentMark >= 0)
            _currentMark -= shift;
        _cursor -= shift;
    }

    /// <summary>Whether the sound jumps anywhere in a run of samples already searched.</summary>
    /// <param name="beginWindow">The first sample.</param>
    /// <param name="endWindow">The sample past the last.</param>
    public bool Mark(int beginWindow, int endWindow)
    {
        if ((_currentMark >= beginWindow) && (_currentMark < endWindow))
            return true;

        var first = beginWindow / SearchStep;
        var last = endWindow / SearchStep;

        for (var i = first; i < last; i++)
            if (_mark[i] != 0)
                return true;

        return false;
    }

    /// <summary>Marks the jumps in the samples come since it was last asked, and looks for one after the block being written.</summary>
    /// <param name="pcm">Each channel's samples.</param>
    /// <param name="pcmCurrent">How many samples a channel there are.</param>
    /// <param name="centerWindow">The sample the middle of the block being written is at.</param>
    /// <param name="testWindow">The sample the next block would reach if it were long.</param>
    /// <returns>1 where the next block may be long, 0 where a jump before that asks for a short one, and -1 for too few samples to tell.</returns>
    public int Search(
        float[][] pcm,
        int pcmCurrent,
        int centerWindow,
        int testWindow)
    {
        var first = _current / SearchStep;
        var last = pcmCurrent / SearchStep - EnvelopeWindow;

        if (first < 0)
            first = 0;

        // make sure we have enough storage to match the PCM; the marks already made are kept
        var requiredStorage = last + EnvelopeWindow + EnvelopePost;
        if (requiredStorage > _mark.Length)
            Array.Resize(ref _mark, requiredStorage);

        for (var j = first; j < last; j++)
        {
            var ret = 0;

            _stretch++;
            if (_stretch > EnvelopeMaxStretch * 2)
                _stretch = EnvelopeMaxStretch * 2;

            for (var channel = 0; channel < pcm.Length; channel++)
                ret |= AmpPcm(
                    pcm[channel],
                    SearchStep * j,
                    channel * PsyGlobal.EnvelopeBands);

            _mark[j + EnvelopePost] = 0;
            if ((ret & 1) != 0)
            {
                _mark[j] = 1;
                _mark[j + 1] = 1;
            }

            if ((ret & 2) != 0)
            {
                _mark[j] = 1;
                if (j > 0)
                    _mark[j - 1] = 1;
            }

            if ((ret & 4) != 0)
                _stretch = -1;
        }

        _current = last * SearchStep;

        var l = _cursor;

        while (l < _current - SearchStep)
        {
            // account for postecho working back one window 
            if (l >= testWindow)
                return 1;

            _cursor = l;

            if (_mark[l / SearchStep] != 0)
                if (l > centerWindow)
                {
                    _currentMark = l;
                    return l >= testWindow ? 1 : 0;
                }

            l += SearchStep;
        }

        return -1;
    }

    /// <summary>Looks at one window of one channel: whether any of its bands has struck or broken off.</summary>
    /// <param name="pcm">The channel's samples.</param>
    /// <param name="pcmOffset">The window's first sample.</param>
    /// <param name="filterOffset">Where the channel's bands begin among the filters.</param>
    /// <returns>Bits: 1 for a strike, 2 for a breaking off, and 4 for a strike too, by which the looking back begins again.</returns>
    private int AmpPcm(
        float[] pcm,
        int pcmOffset,
        int filterOffset)
    {
        var ret = 0;

        // we want to have a 'minimum bar' for energy, else we're just
        // basing blocks on quantization noise that outweighs the signal
        // itself (for low power signals) 
        Span<float> vec = stackalloc float[WindowLength];

        // stretch is used to gradually lengthen the number of windows considered previous-to-potential-trigger 
        var penalty = _psyGlobal.StretchPenalty - (_stretch / 2 - EnvelopeMinStretch);

        if (penalty < 0f)
            penalty = 0f;

        if (penalty > _psyGlobal.StretchPenalty)
            penalty = _psyGlobal.StretchPenalty;

        // window and transform 
        for (var i = 0; i < vec.Length; i++)
            vec[i] = pcm[pcmOffset + i] * _mdctWindow[i];

        _mdctLookup.Forward(vec, vec);

        // near-DC spreading function; ampPtr has nothing to do with
        // psychoacoustics, just sidelobe leakage and window size 
        var temp = (float)(vec[0] * vec[0] + .7 * vec[1] * vec[1] + .2 * vec[2] * vec[2]);
        var decay = _filters[filterOffset].SpreadNearDc(temp);

        // perform spreading and limiting, also smooth the spectrum.  yes,
        // the MDCT results in all real coefficients, but it still *behaves*
        // like real/imaginary pairs 
        for (var i = 0; i < WindowLength / 2; i += 2)
        {
            var val = vec[i] * vec[i] + vec[i + 1] * vec[i + 1];
            val = val.ToDecibel() * .5f;

            if (val < decay)
                val = decay;

            if (val < _minEnergy)
                val = _minEnergy;

            vec[i >> 1] = val;
            decay -= 8;
        }

        // perform preecho/postecho triggering by band 
        for (var j = 0; j < _bands.Length; j++)
        {
            // accumulate amplitude 
            float acc = 0;
            for (var i = 0; i < _bands[j].Window.Length; i++)
                acc += vec[i + _bands[j].Begin] * _bands[j].Window[i];

            acc *= _bands[j].Total;

            // convert amplitude to delta 
            var stretch = Math.Max(EnvelopeMinStretch, _stretch / 2);
            var delta = _filters[filterOffset + j].ConvertAmplitudeToDelta(acc, stretch);

            // look at min/max, decide trigger 
            if (delta.Max > _psyGlobal.PreEchoThreshold[j] + penalty)
            {
                ret |= 1;
                ret |= 4;
            }

            if (delta.Min < _psyGlobal.PostEchoThreshold[j] - penalty)
                ret |= 2;
        }

        return ret;
    }
}
