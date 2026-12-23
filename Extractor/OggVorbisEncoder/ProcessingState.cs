using System;
using OggVorbisEncoder.Lookups;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder;

/// <summary>
///     Buffers the current vorbis audio analysis/synthesis state.
///     The DSP state belongs to a specific logical bitstream
/// </summary>
public class ProcessingState
{
    // .345 is a hack; the original ToDecibel estimation used on IEEE 754
    // compliant machines had an error that returned dB values about a third
    // of a decibel too high.  The error was harmless because tunings
    // implicitly took that into account.  However, fixing the error
    // in the estimator requires changing all the tunings as well.
    // For now, it's easier to sync things back up here, and
    // recalibrate the tunings in the next major model upgrade. 
    /// <summary>What is added to every level turned into decibels.</summary>
    private const float DecibelOffset = .345f;

    /// <summary>What was worked out once for the stream.</summary>
    private readonly LookupCollection _lookups;

    /// <summary>The samples not yet done with, by the channel; the oldest are dropped as blocks are written.</summary>
    private readonly float[][] _pcm;

    // The arrays each size of block is analysed in (BlockFor), and the buffer each packet is written in.
    /// <summary>The arrays a short block is analysed in, and a long one; each null until the first of its size.</summary>
    private readonly BlockArrays[] _blocks = new BlockArrays[2];

    /// <summary>The buffer each packet is written in, one after another.</summary>
    private readonly EncodeBuffer _packet = new();

    /// <summary>The stream's setup.</summary>
    private readonly VorbisInfo _vorbisInfo;

    /// <summary>Which of <see cref="Block.Windows"/> a short block has, and a long one.</summary>
    private readonly int[] _window;

    /// <summary>The sample of <see cref="_pcm"/> the middle of the block to be written next is at.</summary>
    private int _centerWindow;

    /// <summary>The size of the block to be written next: 0 for short, 1 for long.</summary>
    private int _currentWindow;

    /// <summary>The sample of <see cref="_pcm"/> past the last real one; 0 until the stream's end is written, and -1 once its last block is.</summary>
    private int _eofFlag;

    /// <summary>How many samples the stream has a channel, which its last packet is marked with.</summary>
    private int _eofGranulePosition;

    /// <summary>How many samples of the stream a channel can be played by the block to be written next.</summary>
    private int _granulePosition;

    /// <summary>The size of the block written last: 0 for short, 1 for long.</summary>
    private int _lastWindow;

    /// <summary>The size of the block after the one to be written next: 0 for short, 1 for long.</summary>
    private int _nextWindow;

    /// <summary>How many samples a channel <see cref="_pcm"/> holds, and so where the next are written.</summary>
    private int _pcmCurrent;

    /// <summary>How many samples a channel have been given, those dropped since among them.</summary>
    private int _totalSamplesWritten;

    /// <summary>Whether the space before the stream's first sample has been filled; no packet is given until it has.</summary>
    private bool _preExtrapolated;

    /// <summary>The number the next packet has in the stream.</summary>
    private int _sequence = 3; // compressed audio packets start after the headers with sequence number 3 

    /// <summary>A stream with nothing written to it yet.</summary>
    /// <param name="vorbisInfo">The stream's setup.</param>
    /// <param name="lookups">What was worked out for it.</param>
    /// <param name="pcm">The buffer of each channel's samples, clear.</param>
    /// <param name="window">Which of <see cref="Block.Windows"/> a short block has, and a long one.</param>
    /// <param name="centerWindow">Where in the buffer the middle of the first block is, and so its first sample.</param>
    private ProcessingState(
        VorbisInfo vorbisInfo,
        LookupCollection lookups,
        float[][] pcm,
        int[] window,
        int centerWindow)
    {
        _vorbisInfo = vorbisInfo;
        _lookups = lookups;
        _pcm = pcm;
        _window = window;
        _centerWindow = centerWindow;
        // Input is written from the middle of the first long block, as libvorbis's _vds_shared_init has it
        // (pcm_current = centerW): the space before it is what PreExtrapolate fills. Written from 0, as the port had it,
        // the first half-block of every stream was overwritten by the extrapolation and lost (#4081).
        _pcmCurrent = centerWindow;
    }

    /// <summary>
    ///     Writes the provided data to the pcm buffer
    /// </summary>
    /// <param name="data">The data to write in an array of dimensions: channels * length</param>
    /// <param name="length">The number of elements to write</param>
    /// <param name="read_offset">Where to start reading from.</param>
    public void WriteData(float[][] data, int length, int read_offset = 0)
    {
        if (length <= 0)
            return;

        EnsureBufferSize(length);

        for (var i = 0; i < data.Length; ++i)
            Array.Copy(data[i], read_offset, _pcm[i], _pcmCurrent, length);

        var vi = _vorbisInfo;
        var ci = vi.CodecSetup;
        _pcmCurrent += length;
        _totalSamplesWritten += length;

        // we may want to reverse extrapolate the beginning of a stream too... in case we're beginning on a cliff! 
        // clumsy, but simple.  It only runs once, so simple is good. 
        if (!_preExtrapolated && (_pcmCurrent - _centerWindow > ci.BlockSizes[1]))
            PreExtrapolate();
    }

    /// <summary>
    ///     Marks where the samples end, and writes three long blocks' worth past it, foretold from the last of them so that
    ///     the sound does not break off. Called once, after the last samples and before the last packets are asked for.
    /// </summary>
    public void WriteEndOfStream()
    {
        var ci = _vorbisInfo.CodecSetup;

        const int order = 32;
        var lpc = new float[order];

        // if it wasn't done earlier (very short sample) 
        if (!_preExtrapolated)
            PreExtrapolate();

        // We're encoding the end of the stream.  Just make sure we have [at least] a few full blocks of zeroes at the end. 
        // actually, we don't want zeroes; that could drop a large amplitude off a cliff, creating spread spectrum noise that will
        // suck to encode.  Extrapolate for the sake of cleanliness.
        EnsureBufferSize(ci.BlockSizes[1] * 3);

        _eofFlag = _pcmCurrent;
        _eofGranulePosition = _totalSamplesWritten;
        _pcmCurrent += ci.BlockSizes[1] * 3;

        for (var channel = 0; channel < _pcm.Length; channel++)
            if (_eofFlag > order * 2)
            {
                // extrapolate with LPC to fill in
                // make and run a predictor filter 
                var n = _eofFlag;
                if (n > ci.BlockSizes[1])
                    n = ci.BlockSizes[1];

                PopulateLpcFromPcm(lpc, _pcm[channel], _eofFlag - n, n, order);
                UpdatePcmFromLpcPredict(lpc, _pcm[channel], _eofFlag, order, _pcmCurrent - _eofFlag);
            }
            else
            {
                // not enough data to extrapolate (unlikely to happen due to guarding the overlap, 
                // but bulletproof in case that assumption goes away). zeroes will do.
                Array.Clear(_pcm[channel], _eofFlag, _pcmCurrent - _eofFlag);
            }
    }

    /// <summary>Goes on with a channel past where its samples end, each new sample foretold from those before it.</summary>
    /// <param name="lpcCoeff">What each of the samples before counts for, the nearest first.</param>
    /// <param name="data">The channel's samples, which the new ones are written into.</param>
    /// <param name="offset">Where the first new sample goes.</param>
    /// <param name="m">How many samples before it each is foretold from.</param>
    /// <param name="n">How many new samples there are.</param>
    private static void UpdatePcmFromLpcPredict(
        float[] lpcCoeff,
        float[] data,
        int offset,
        int m,
        int n)
    {
        var work = new float[m + n];

        for (var i = 0; i < m; i++)
            work[i] = data[offset - m + i];

        for (var i = 0; i < n; i++)
        {
            int o = i, p = m;
            float y = 0;

            for (var j = 0; j < m; j++)
                y -= work[o++] * lpcCoeff[--p];

            data[offset + i] = work[o] = y;
        }
    }

    /// <summary>
    ///     Works out, from a run of samples, what each of the samples before one counts for in foretelling it, by linear
    ///     prediction, and damps it a little so that what is foretold dies away.
    /// </summary>
    /// <param name="lpci">What each counts for, the nearest first, written here.</param>
    /// <param name="data">The channel's samples.</param>
    /// <param name="offset">The first sample of the run.</param>
    /// <param name="n">How many samples the run has.</param>
    /// <param name="m">How many samples before one it is foretold from.</param>
    private static void PopulateLpcFromPcm(float[] lpci, float[] data, int offset, int n, int m)
    {
        var aut = new double[m + 1];
        var lpc = new double[m];

        // autocorrelation, p+1 lag coefficients 
        var j = m + 1;
        while (j-- > 0)
        {
            double d = 0; // double needed for accumulator depth 
            for (var i = j; i < n; i++)
                d += (double)data[offset + i]
                     * data[offset + i - j];

            aut[j] = d;
        }

        // Generate lpc coefficients from autocorr values 
        // set our noise floor to about -100dB 
        var error = aut[0] * (1.0 + 1e-10);
        var epsilon = 1e-9 * aut[0] + 1e-10;

        for (var i = 0; i < m; i++)
        {
            var r = -aut[i + 1];

            if (error < epsilon)
            {
                Array.Clear(lpc, i, m - i);
                break;
            }

            // Sum up ampPtr iteration's reflection coefficient; note that in
            // Vorbis we don't save it.  If anyone wants to recycle ampPtr code
            // and needs reflection coefficients, save the results of 'r' from
            // each iteration. 
            for (j = 0; j < i; j++)
                r -= lpc[j] * aut[i - j];

            r /= error;

            // Update LPC coefficients and total error 
            lpc[i] = r;
            for (j = 0; j < i / 2; j++)
            {
                var tmp = lpc[j];
                lpc[j] += r * lpc[i - 1 - j];
                lpc[i - 1 - j] += r * tmp;
            }

            if ((i & 1) != 0)
                lpc[j] += lpc[j] * r;

            error *= 1.0 - r * r;
        }

        // slightly damp the filter 
        {
            var g = .99;
            var damp = g;
            for (j = 0; j < m; j++)
            {
                lpc[j] *= damp;
                damp *= g;
            }
        }

        for (j = 0; j < m; j++)
            lpci[j] = (float)lpc[j];
    }

    /// <summary>
    ///     Fills the half-block before the stream's first sample, foretold backwards from the samples after it, so that the
    ///     sound does not start at a cliff. With 32 samples or fewer it is left clear.
    /// </summary>
    private void PreExtrapolate()
    {
        const int order = 16;

        _preExtrapolated = true;

        if (_pcmCurrent - _centerWindow <= order * 2)
            return;

        var lpc = new float[order];
        var work = new float[_pcmCurrent];

        for (var channel = 0; channel < _pcm.Length; channel++)
        {
            // need to run the extrapolation in reverse! 
            for (var j = 0; j < _pcmCurrent; j++)
                work[j] = _pcm[channel][_pcmCurrent - j - 1];

            // prime as above 
            PopulateLpcFromPcm(lpc, work, 0, _pcmCurrent - _centerWindow, order);

            // run the predictor filter 
            UpdatePcmFromLpcPredict(lpc, work, _pcmCurrent - _centerWindow, order, _centerWindow);

            for (var j = 0; j < _pcmCurrent; j++)
                _pcm[channel][_pcmCurrent - j - 1] = work[j];
        }
    }

    /// <summary>Makes room for more samples in every channel's buffer, twice what is needed where there is too little.</summary>
    /// <param name="needed">How many samples a channel are to be written.</param>
    public void EnsureBufferSize(int needed)
    {
        var pcmStorage = _pcm[0].Length;
        if (_pcmCurrent + needed < pcmStorage)
            return;

        pcmStorage = _pcmCurrent + needed * 2;

        for (var i = 0; i < _pcm.Length; i++)
        {
            var buffer = _pcm[i];
            Array.Resize(ref buffer, pcmStorage);
            _pcm[i] = buffer;
        }
    }

    /// <summary>Encodes the next block, if enough samples have been written for it, and moves on past it.</summary>
    /// <param name="packet">The block's packet; null where none is given.</param>
    /// <returns>Whether a packet is given: none while more samples are needed, nor once the last has been.</returns>
    public bool PacketOut(out OggPacket packet)
    {
        packet = null;

        // Have we started?
        if (!_preExtrapolated)
            return false;

        // Are we done?
        if (_eofFlag == -1)
            return false;

        var codecSetup = _vorbisInfo.CodecSetup;

        // By our invariant, we have lW, W and centerW set.  Search for
        // the next boundary so we can determine nW (the next window size)
        // which lets us compute the shape of the current block's window
        // we do an envelope search even on a single blocksize; we may still
        // be throwing more bits at impulses, and envelope search handles
        // marking impulses too. 
        var testWindow =
            _centerWindow +
            codecSetup.BlockSizes[_currentWindow] / 4 +
            codecSetup.BlockSizes[1] / 2 +
            codecSetup.BlockSizes[0] / 4;

        var bp = _lookups.EnvelopeLookup.Search(_pcm, _pcmCurrent, _centerWindow, testWindow);

        if (bp == -1)
        {
            if (_eofFlag == 0)
                return false; // not enough data currently to search for a full int block

            _nextWindow = 0;
        }
        else
        {
            _nextWindow = codecSetup.BlockSizes[0] == codecSetup.BlockSizes[1] ? 0 : bp;
        }

        var centerNext = _centerWindow
                         + codecSetup.BlockSizes[_currentWindow] / 4
                         + codecSetup.BlockSizes[_nextWindow] / 4;

        // center of next block + next block maximum right side.
        var blockbound = centerNext + codecSetup.BlockSizes[_nextWindow] / 2;

        // Not enough data yet
        if (_pcmCurrent < blockbound)
            return false;

        // copy the vectors; ampPtr uses the local storage in vb 
        // ampPtr tracks 'strongest peak' for later psychoacoustics
        var n = codecSetup.BlockSizes[_currentWindow] / 2;
        _lookups.PsyGlobalLookup.DecayAmpMax(n, _vorbisInfo.SampleRate);

        var pcmEnd = codecSetup.BlockSizes[_currentWindow];
        var block = BlockFor(_currentWindow);
        var pcm = block.Pcm;
        var beginWindow = _centerWindow - codecSetup.BlockSizes[_currentWindow] / 2;

        for (var channel = 0; channel < _pcm.Length; channel++)
            Array.Copy(_pcm[channel], beginWindow, pcm[channel], 0, pcm[channel].Length);

        // handle eof detection: eof==0 means that we've not yet received EOF eof>0  
        // marks the last 'real' sample in pcm[] eof<0  'no more to do'; doesn't get here 
        var eofFlag = false;
        var granulePosition = _granulePosition;
        if (_eofFlag != 0)
        {
            if (_centerWindow >= _eofFlag)
            {
                eofFlag = true;
                granulePosition = _eofGranulePosition;
                _eofFlag = -1;
            }
        }

        var data = PerformAnalysis(block, pcmEnd);
        packet = new OggPacket(data, eofFlag, granulePosition, _sequence++);

        if (!eofFlag)
            AdvanceStorageVectors(centerNext);

        return true;
    }

    /// <summary>
    ///     Moves on to the next block: the samples done with are dropped, all that is counted from the buffer's start is
    ///     counted back as far, and the next block becomes the one to be written.
    /// </summary>
    /// <param name="centerNext">The sample the next block's middle is at, before the samples are dropped.</param>
    private void AdvanceStorageVectors(int centerNext)
    {
        // advance storage vectors and clean up 
        var newCenterNext = _vorbisInfo.CodecSetup.BlockSizes[1] / 2;
        var movementW = centerNext - newCenterNext;

        if (movementW <= 0)
            return;

        _lookups.EnvelopeLookup.Shift(movementW);
        _pcmCurrent -= movementW;

        for (var channel = 0; channel < _pcm.Length; channel++)
            Array.Copy(_pcm[channel], movementW, _pcm[channel], 0, _pcmCurrent);

        _lastWindow = _currentWindow;
        _currentWindow = _nextWindow;
        _centerWindow = newCenterNext;

        if (_eofFlag != 0)
        {
            _eofFlag -= movementW;
            if (_eofFlag <= 0)
                _eofFlag = -1;

            // do not add padding to end of stream! 
            if (_centerWindow >= _eofFlag)
                _granulePosition += movementW - (_centerWindow - _eofFlag);
            else
                _granulePosition += movementW;
        }
        else
        {
            _granulePosition += movementW;
        }
    }

    /// <summary>Whether the sound jumps within the block to be written next, or near enough to be heard in it.</summary>
    private bool MarkEnvelope()
    {
        var ve = _lookups.EnvelopeLookup;
        var ci = _vorbisInfo.CodecSetup;

        var beginW = _centerWindow - ci.BlockSizes[_currentWindow] / 4;
        var endW = _centerWindow + ci.BlockSizes[_currentWindow] / 4;

        if (_currentWindow != 0)
        {
            beginW -= ci.BlockSizes[_lastWindow] / 4;
            endW += ci.BlockSizes[_nextWindow] / 4;
        }
        else
        {
            beginW -= ci.BlockSizes[0] / 4;
            endW += ci.BlockSizes[0] / 4;
        }

        return ve.Mark(beginW, endW);
    }

    /// <summary>The arrays blocks of the size <paramref name="window"/> chooses are analysed in, made the first time.</summary>
    /// <param name="window">0 for a short block, 1 for a long one.</param>
    private BlockArrays BlockFor(int window) =>
        _blocks[window] ??= new BlockArrays(_pcm.Length, _vorbisInfo.CodecSetup.BlockSizes[window]);

    /// <summary>
    ///     The arrays one size of block is analysed in, made once for the stream rather than for every block: a block's
    ///     samples are copied into <see cref="Pcm"/> whole, and the rest are cleared before each block's analysis, as the
    ///     new arrays it was once given started cleared.
    /// </summary>
    private sealed class BlockArrays
    {
        /// <summary>The arrays for one size of block, all clear.</summary>
        /// <param name="channels">How many channels the stream has.</param>
        /// <param name="blockSize">How many samples a block has; it has half as many lines.</param>
        public BlockArrays(int channels, int blockSize)
        {
            Pcm = new float[channels][];
            Work = new int[channels][];
            Gmdct = new float[channels][];
            for (var channel = 0; channel < channels; channel++)
            {
                Pcm[channel] = new float[blockSize];
                Work[channel] = new int[blockSize / 2];
                Gmdct[channel] = new float[blockSize / 2];
            }

            Noise = new float[blockSize / 2];
            Tone = new float[blockSize / 2];
        }

        /// <summary>Each channel's samples of the block, windowed and transformed in place.</summary>
        public float[][] Pcm { get; }

        /// <summary>Each channel's quantized residue.</summary>
        public int[][] Work { get; }

        /// <summary>Each channel's MDCT.</summary>
        public float[][] Gmdct { get; }

        /// <summary>The noise masking curve, shared by the channels in turn.</summary>
        public float[] Noise { get; }

        /// <summary>The tone masking curve, shared by the channels in turn.</summary>
        public float[] Tone { get; }

        /// <summary>Clears every array but <see cref="Pcm"/>, which each block fills whole.</summary>
        public void ClearAnalysis()
        {
            foreach (var channel in Work)
                Array.Clear(channel);
            foreach (var channel in Gmdct)
                Array.Clear(channel);
            Array.Clear(Noise);
            Array.Clear(Tone);
        }
    }

    /// <summary>Begins a stream, with nothing written to it yet.</summary>
    /// <param name="info">The stream's setup.</param>
    public static ProcessingState Create(VorbisInfo info)
    {
        if (info == null)
            throw new ArgumentNullException(nameof(info));

        var codecSetup = info.CodecSetup;

        // initialize the storage vectors. blocksize[1] is small for encode, but the correct size for decode 
        var pcmStorage = codecSetup.BlockSizes[1];

        var pcm = new float[info.Channels][];
        for (var i = 0; i < pcm.Length; i++)
            pcm[i] = new float[pcmStorage];

        // Vorbis I uses only window type 0
        var window = new int[2];
        window[0] = Encoding.Log(codecSetup.BlockSizes[0]) - 7;
        window[1] = Encoding.Log(codecSetup.BlockSizes[1]) - 7;

        var centerWindow = codecSetup.BlockSizes[1] / 2;

        var lookups = LookupCollection.Create(info);

        return new ProcessingState(
            info,
            lookups,
            pcm,
            window,
            centerWindow);
    }

    /// <summary>Analyses and encodes a block whose samples have been copied into its arrays.</summary>
    /// <param name="block">The block's arrays.</param>
    /// <param name="pcmEnd">How many samples the block has.</param>
    /// <returns>The packet's bytes.</returns>
    private byte[] PerformAnalysis(
        BlockArrays block,
        int pcmEnd)
    {
        var pcm = block.Pcm;
        var channels = pcm.Length;

        // The block's working arrays start as the new ones it was once given did: cleared.
        block.ClearAnalysis();
        var gmdct = block.Gmdct;
        var work = block.Work;
        var floorPosts = new int[channels][][];
        var localAmpMax = new float[channels];

        var blockType = 0;
        if (_currentWindow != 0)
        {
            if ((_lastWindow != 0) && (_nextWindow != 0))
                blockType = 1;
        }
        else
        {
            if (!MarkEnvelope())
                blockType = 1;
        }

        var mapping = _vorbisInfo.CodecSetup.MapParams[_currentWindow];
        var psyLookup = _lookups.PsyLookup[blockType + (_currentWindow != 0 ? 2 : 0)];

        var buffer = _packet;

        TransformPcm(pcm, pcmEnd, work, gmdct, localAmpMax);
        ApplyMasks(pcm, pcmEnd, mapping, floorPosts, gmdct, psyLookup, localAmpMax, block.Noise, block.Tone);
        Encode(pcm, pcmEnd, buffer, mapping, work, floorPosts, psyLookup, gmdct);

        return buffer.TakeBytes();
    }

    /// <summary>Writes a block's packet: the sizes of it and its neighbours, each channel's floor, and the residue.</summary>
    /// <param name="pcm">The block's samples by the channel, of which only the number of channels is used.</param>
    /// <param name="pcmEnd">How many samples the block has.</param>
    /// <param name="buffer">What the packet is written into.</param>
    /// <param name="mapping">Which floor and residue each channel goes by, and which channels are coupled.</param>
    /// <param name="work">Each channel's lines, first given the floor and then the residue left over it.</param>
    /// <param name="floorPosts">Each channel's fitted floors, of which the middle one is written; null for a silent one.</param>
    /// <param name="psyLookup">The masking of this kind of block.</param>
    /// <param name="gmdct">Each channel's MDCT.</param>
    private void Encode(
        float[][] pcm,
        int pcmEnd,
        EncodeBuffer buffer,
        Mapping mapping,
        int[][] work,
        int[][][] floorPosts,
        PsyLookup psyLookup,
        float[][] gmdct)
    {
        var codecSetup = _vorbisInfo.CodecSetup;
        var channels = pcm.Length;

        var nonzero = new bool[channels];

        //the next phases are performed once for vbr-only and PACKETBLOB
        //times for bitrate managed modes.

        //1) encode actual mode being used
        //2) encode the floor for each channel, compute coded mask curve/res
        //3) normalize and couple.
        //4) encode residue
        //5) save packet bytes to the packetblob vector

        // iterate over the many masking curve fits we've created 
        var coupleBundle = new int[channels][];
        var zerobundle = new bool[channels];

        const int k = PsyGlobal.PacketBlobs / 2;

        // start out our new packet blob with packet type and mode 
        // Encode the packet type 
        buffer.Write(0, 1);
        // Encode the modenumber 
        // Encode frame mode, pre,post windowsize, then dispatch 
        var modeBits = Encoding.Log(codecSetup.ModeParams.Count - 1);
        buffer.Write((uint)_currentWindow, modeBits);
        if (_currentWindow != 0)
        {
            buffer.Write((uint)_lastWindow, 1);
            buffer.Write((uint)_nextWindow, 1);
        }

        // encode floor, compute masking curve, sep out residue 
        for (var i = 0; i < channels; i++)
        {
            var submap = mapping.ChannelMuxList[i];

            nonzero[i] = _lookups.FloorLookup[mapping.FloorSubMap[submap]].Encode(
                buffer,
                codecSetup.BookParams,
                codecSetup.FullBooks,
                floorPosts[i][k],
                work[i],
                pcmEnd,
                codecSetup.BlockSizes[_currentWindow] / 2);
        }

        // our iteration is now based on masking curve, not prequant and
        // coupling.  Only one prequant/coupling step quantize/couple 
        // incomplete implementation that assumes the tree is all depth
        // one, or no tree at all 
        psyLookup.CoupleQuantizeNormalize(
            k,
            codecSetup.PsyGlobalParam,
            mapping,
            gmdct,
            work,
            nonzero,
            codecSetup.PsyGlobalParam.SlidingLowPass[_currentWindow][k],
            channels);

        // classify and encode by submap 
        for (var i = 0; i < mapping.SubMaps; i++)
        {
            var channelsInBundle = 0;

            var resNumber = mapping.ResidueSubMap[i];

            for (var j = 0; j < channels; j++)
                if (mapping.ChannelMuxList[j] == i)
                {
                    zerobundle[channelsInBundle] = nonzero[j];
                    coupleBundle[channelsInBundle++] = work[j];
                }

            var residue = _lookups.ResidueLookup[resNumber];
            var classifications = residue.Class(
                coupleBundle,
                zerobundle,
                channelsInBundle);

            channelsInBundle = 0;
            for (var j = 0; j < channels; j++)
                if (mapping.ChannelMuxList[j] == i)
                    coupleBundle[channelsInBundle++] = work[j];

            residue.Forward(
                buffer,
                pcmEnd,
                coupleBundle,
                zerobundle,
                channelsInBundle,
                classifications);
        }
    }

    /// <summary>Windows each channel's samples and transforms them, both by the MDCT and by the Fourier transform.</summary>
    /// <param name="inputPcm">Each channel's samples; its first half is left with the Fourier transform's levels, in decibels.</param>
    /// <param name="pcmEnd">How many samples the block has.</param>
    /// <param name="work">Not used.</param>
    /// <param name="gmdct">Each channel's MDCT, written here.</param>
    /// <param name="localAmpMax">The loudest line of each channel, in decibels and never over 0, written here.</param>
    private void TransformPcm(
        float[][] inputPcm,
        int pcmEnd,
        int[][] work,
        float[][] gmdct,
        float[] localAmpMax)
    {
        for (var channel = 0; channel < inputPcm.Length; channel++)
        {
            var scale = 4f / pcmEnd;
            var scaleDecibel = scale.ToDecibel() + DecibelOffset;
            var pcm = inputPcm[channel];

            // window the PCM data 
            ApplyWindow(
                pcm,
                _lastWindow,
                _currentWindow,
                _nextWindow);

            // transform the PCM data - only MDCT right now..
            var transform = _lookups.TransformLookup[_currentWindow];
            transform.Forward(pcm, gmdct[channel]);

            // FFT yields more accurate tonal estimation (not phase sensitive) 
            var ffft = _lookups.FftLookup[_currentWindow];
            ffft.Forward(pcm);

            pcm[0] = scaleDecibel
                     + pcm[0].ToDecibel()
                     + DecibelOffset;

            localAmpMax[channel] = inputPcm[channel][0];

            for (var j = 1; j < pcmEnd - 1; j += 2)
            {
                var temp = pcm[j] * pcm[j]
                           + pcm[j + 1] * pcm[j + 1];

                var index = (j + 1) >> 1;
                temp = pcm[index] = scaleDecibel + .5f
                                    * temp.ToDecibel()
                                    + DecibelOffset;

                if (temp > localAmpMax[channel])
                    localAmpMax[channel] = temp;
            }

            if (localAmpMax[channel] > 0f)
                localAmpMax[channel] = 0f;
        }
    }

    /// <summary>
    ///     Fades a block in and out as its neighbours' sizes ask, in place: over a short neighbour's overlap the fade is as
    ///     short, and what lies outside it is made silent. A short block's neighbours count as short.
    /// </summary>
    /// <param name="pcm">The block's samples.</param>
    /// <param name="lastWindow">The size of the block before: 0 for short, 1 for long.</param>
    /// <param name="window">The size of this block, likewise.</param>
    /// <param name="nextWindow">The size of the block after, likewise.</param>
    private void ApplyWindow(
        float[] pcm,
        int lastWindow,
        int window,
        int nextWindow)
    {
        lastWindow = window != 0 ? lastWindow : 0;
        nextWindow = window != 0 ? nextWindow : 0;

        var windowLastWindow = Block.Windows[_window[lastWindow]];
        var windowNextWindow = Block.Windows[_window[nextWindow]];

        var blockSizes = _vorbisInfo.CodecSetup.BlockSizes;
        var n = blockSizes[window];
        var ln = blockSizes[lastWindow];
        var rn = blockSizes[nextWindow];

        var leftbegin = n / 4 - ln / 4;
        var leftend = leftbegin + ln / 2;

        var rightbegin = n / 2 + n / 4 - rn / 4;
        var rightend = rightbegin + rn / 2;

        int i, p;
        for (i = 0; i < leftbegin; i++)
            pcm[i] = 0f;

        for (p = 0; i < leftend; i++, p++)
            pcm[i] *= windowLastWindow[p];

        for (i = rightbegin, p = rn / 2 - 1; i < rightend; i++, p--)
            pcm[i] *= windowNextWindow[p];

        for (; i < n; i++)
            pcm[i] = 0f;
    }

    /// <summary>Works out what the ear does not hear of each channel, by its noise and its tones, and fits its floor to it.</summary>
    /// <param name="inputPcm">
    ///     Each channel's levels by the Fourier transform in its first half, in decibels, which its mask is written over; its
    ///     second half is given the MDCT's levels.
    /// </param>
    /// <param name="pcmEnd">How many samples the block has.</param>
    /// <param name="mapping">Which floor each channel goes by.</param>
    /// <param name="floorPosts">Each channel's fitted floors, written here: only the middle one, null for a silent channel.</param>
    /// <param name="gmdct">Each channel's MDCT, whose lines are weakened or strengthened a little by how they stand to the mask.</param>
    /// <param name="psyLookup">The masking of this kind of block.</param>
    /// <param name="localAmpMax">The loudest line of each channel, in decibels.</param>
    /// <param name="noise">Room for the noise's mask.</param>
    /// <param name="tone">Room for the tones' mask.</param>
    private void ApplyMasks(
        float[][] inputPcm,
        int pcmEnd,
        Mapping mapping,
        int[][][] floorPosts,
        float[][] gmdct,
        PsyLookup psyLookup,
        float[] localAmpMax,
        float[] noise,
        float[] tone)
    {
        var pcmEndOver2 = pcmEnd / 2;

        // The loudest of every channel is kept for the blocks after this one, as libvorbis's vbi->ampmax is.
        foreach (var ampMax in localAmpMax)
            _lookups.PsyGlobalLookup.RaiseAmpMax(ampMax);

        var globalAmpMax = _lookups.PsyGlobalLookup.AmpMax;

        for (var channel = 0; channel < inputPcm.Length; channel++)
        {
            // the encoder setup assumes that all the modes used by any
            // specific bitrate tweaking use the same floor 
            var submap = mapping.ChannelMuxList[channel];

            var pcm = inputPcm[channel];
            var logmdct = new Span<float>(pcm, pcmEndOver2, pcm.Length - pcmEndOver2);

            floorPosts[channel] = new int[PsyGlobal.PacketBlobs][];

            for (var j = 0; j < pcmEndOver2; j++)
                logmdct[j] = gmdct[channel][j].ToDecibel() + DecibelOffset;

            // first step; noise masking.  Not only does 'noise masking'
            // give us curves from which we can decide how much resolution
            // to give noise parts of the spectrum, it also implicitly hands
            // us a tonality estimate (the larger the value in the
            // 'noise_depth' vector, the more tonal that area is) 
            psyLookup.NoiseMask(logmdct, noise);

            // second step: 'all the other stuff'; all the stuff that isn't
            // computed/fit for bitrate management goes in the second psy
            // vector.  This includes tone masking, peak limiting and ATH 
            psyLookup.ToneMask(
                pcm,
                tone,
                globalAmpMax,
                localAmpMax[channel]);

            // third step; we offset the noise vectors, overlay tone
            //masking.  We then do a floor1-specific line fit.  If we're
            //performing bitrate management, the line fit is performed
            //multiple times for up/down tweakage on demand. 
            psyLookup.OffsetAndMix(
                noise,
                tone,
                1,
                pcm,
                gmdct[channel],
                logmdct);

            var floor = _lookups.FloorLookup[mapping.FloorSubMap[submap]];
            floorPosts[channel][PsyGlobal.PacketBlobs / 2] = floor.Fit(logmdct, pcm);
        }
    }
}
