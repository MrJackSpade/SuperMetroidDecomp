using System.Linq;
using OggVorbisEncoder.Setup;
using OggVorbisEncoder.Setup.Templates;

namespace OggVorbisEncoder;

/// <summary>What a stream is, and everything it is encoded by, worked out from its channels, its rate and its quality.</summary>
public class VorbisInfo
{
    /// <summary>The two kinds of block, a short one with the first mapping and a long one with the second.</summary>
    private static readonly Mode[] ModeTemplate = { new Mode(0, 0, 0, 0), new Mode(1, 0, 0, 1) };

    /// <summary>A stream whose setup is already filled in.</summary>
    /// <param name="codecSetup">Everything it is encoded by.</param>
    /// <param name="channels">How many channels it has.</param>
    /// <param name="sampleRate">Its samples a second in each channel.</param>
    /// <param name="bitRateNominal">About how many bits a second it takes; -1 for not known.</param>
    private VorbisInfo(
        CodecSetup codecSetup,
        int channels,
        int sampleRate,
        int bitRateNominal)
    {
        CodecSetup = codecSetup;
        Channels = channels;
        SampleRate = sampleRate;
        BitRateNominal = bitRateNominal;
    }

    /// <summary>How many channels the stream has.</summary>
    public int Channels { get; }

    /// <summary>Its samples a second in each channel.</summary>
    public int SampleRate { get; }

    /// <summary>About how many bits a second all its channels take together, by the template; -1 or less where it does not say.</summary>
    public int BitRateNominal { get; }

    /// <summary>Everything it is encoded by: its books, floors, residues and masking.</summary>
    public CodecSetup CodecSetup { get; }

    /// <summary>Sets up a stream whose quality is kept and whose bit rate is left to be what it must.</summary>
    /// <param name="channels">How many channels it has.</param>
    /// <param name="sampleRate">Its samples a second in each channel.</param>
    /// <param name="baseQuality">Its quality on Vorbis's scale, from -0.1 to 1, 1 or more being taken for a little under it.</param>
    /// <exception cref="System.InvalidOperationException">No template takes such a stream.</exception>
    public static VorbisInfo InitVariableBitRate(int channels, int sampleRate, float baseQuality)
    {
        var encodeSetup = GetEncodeSetup(channels, sampleRate, baseQuality);
        var codecSetup = new CodecSetup(encodeSetup);
        var template = encodeSetup.Template;

        // choose Block sizes from configured sizes as well as paying
        // attention to long_Block_p and short_Block_p.  If the configured
        // short and long Blocks are the same length, we set long_Block_p
        // and unset short_Block_p 
        BlockSizeSetup(
            codecSetup,
            (int)encodeSetup.BaseSetting,
            template.BlockSizeShort,
            template.BlockSizeLong);

        var singleBlock = codecSetup.BlockSizes[0] == codecSetup.BlockSizes[1];

        // floor setup; choose proper floor params.  Allocated on the floor
        // stack in order; if we alloc only long floor, it's 0 
        foreach (var floorMappings in template.FloorMappings)
            FloorSetup(
                codecSetup,
                (int)encodeSetup.BaseSetting,
                template.FloorBooks,
                template.FloorParams,
                floorMappings);

        // setup of [mostly] short Block detection and stereo
        GlobalPsychSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            template.GlobalParams,
            template.GlobalMapping);

        GlobalStereo(
            codecSetup,
            sampleRate,
            template.StereoModes);

        // basic psych setup and noise normalization 
        PsyParamSetup(
            codecSetup,
            (int)encodeSetup.BaseSetting,
            template.PsyNoiseNormalStart[0],
            template.PsyNoiseNormalPartition[0],
            template.PsyNoiseNormalThreshold,
            0);

        PsyParamSetup(
            codecSetup,
            (int)encodeSetup.BaseSetting,
            template.PsyNoiseNormalStart[0],
            template.PsyNoiseNormalPartition[0],
            template.PsyNoiseNormalThreshold,
            1);

        if (!singleBlock)
        {
            PsyParamSetup(
                codecSetup,
                (int)encodeSetup.BaseSetting,
                template.PsyNoiseNormalStart[1],
                template.PsyNoiseNormalPartition[1],
                template.PsyNoiseNormalThreshold,
                2);

            PsyParamSetup(
                codecSetup,
                (int)encodeSetup.BaseSetting,
                template.PsyNoiseNormalStart[1],
                template.PsyNoiseNormalPartition[1],
                template.PsyNoiseNormalThreshold,
                3);
        }

        // tone masking setup 
        ToneMaskSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            0,
            template.PsyToneMasterAtt,
            template.PsyTone0Decibel,
            template.PsyToneAdjImpulse);

        ToneMaskSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            1,
            template.PsyToneMasterAtt,
            template.PsyTone0Decibel,
            template.PsyToneAdjOther);

        if (!singleBlock)
        {
            ToneMaskSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                2,
                template.PsyToneMasterAtt,
                template.PsyTone0Decibel,
                template.PsyToneAdjOther);

            ToneMaskSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                3,
                template.PsyToneMasterAtt,
                template.PsyTone0Decibel,
                template.PsyToneAdjLong);
        }

        // noise compand setup 
        CompandSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            0,
            template.PsyNoiseCompand,
            template.PsyNoiseCompandShortMapping);

        CompandSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            1,
            template.PsyNoiseCompand,
            template.PsyNoiseCompandShortMapping);

        if (!singleBlock)
        {
            CompandSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                2,
                template.PsyNoiseCompand,
                template.PsyNoiseCompandLongMapping);

            CompandSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                3,
                template.PsyNoiseCompand,
                template.PsyNoiseCompandLongMapping);
        }

        // peak guarding setup  
        PeakSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            0,
            template.PsyToneDecibelSuppress);

        PeakSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            1,
            template.PsyToneDecibelSuppress);

        if (!singleBlock)
        {
            PeakSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                2,
                template.PsyToneDecibelSuppress);

            PeakSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                3,
                template.PsyToneDecibelSuppress);
        }

        // noise bias setup 
        NoiseBiasSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            0,
            template.PsyNoiseDecibelSuppress,
            template.PsyNoiseBiasImpulse,
            template.PsyNoiseGuards);

        NoiseBiasSetup(
            codecSetup,
            encodeSetup.BaseSetting,
            1,
            template.PsyNoiseDecibelSuppress,
            template.PsyNoiseBiasPadding,
            template.PsyNoiseGuards);

        if (!singleBlock)
        {
            NoiseBiasSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                2,
                template.PsyNoiseDecibelSuppress,
                template.PsyNoiseBiasTrans,
                template.PsyNoiseGuards);

            NoiseBiasSetup(
                codecSetup,
                encodeSetup.BaseSetting,
                3,
                template.PsyNoiseDecibelSuppress,
                template.PsyNoiseBiasLong,
                template.PsyNoiseGuards);
        }

        AthSetup(codecSetup, 0);
        AthSetup(codecSetup, 1);

        if (!singleBlock)
        {
            AthSetup(codecSetup, 2);
            AthSetup(codecSetup, 3);
        }

        MapAndResSetup(
            codecSetup,
            sampleRate,
            channels,
            template.Maps);

        var bitRateNominal = GetApproxBitRate(encodeSetup, channels);

        return new VorbisInfo(
            codecSetup,
            channels,
            sampleRate,
            bitRateNominal);
    }

    /// <summary>Adds the masking of one kind of block, with how its lost noise is made up for; the rest is laid over it after.</summary>
    /// <param name="codecSetup">The setup, whose list of maskings is added to.</param>
    /// <param name="encodeSetupBaseSetting">The template's step of quality.</param>
    /// <param name="noiseNormalStart">The line from which up noise is made up for, at each step.</param>
    /// <param name="noiseNormalPartition">How many lines at a time it is made up for, at each step.</param>
    /// <param name="noiseNormalThreshold">How much must have been lost for a line to be raised, at each step.</param>
    /// <param name="block">The kind of block, which is its place in the list: 0 and 1 are short, 2 and 3 long.</param>
    private static void PsyParamSetup(
        CodecSetup codecSetup,
        int encodeSetupBaseSetting,
        int[] noiseNormalStart,
        int[] noiseNormalPartition,
        double[] noiseNormalThreshold,
        int block)
    {
        var psyParam = Psy.PsyInfoTemplate.Clone();
        codecSetup.PsyParams.Add(psyParam);
        psyParam.BlockFlag = block >> 1;

        psyParam.Normalize = true;
        psyParam.NormalStart = noiseNormalStart[encodeSetupBaseSetting];
        psyParam.NormalPartition = noiseNormalPartition[encodeSetupBaseSetting];
        psyParam.NormalThreshold = noiseNormalThreshold[encodeSetupBaseSetting];
    }

    /// <summary>Adds the floor of one size of block, and its books, by whose places in the stream's list its copy names them.</summary>
    /// <param name="codecSetup">The setup, whose books and floors are added to.</param>
    /// <param name="encodeSetupBaseSetting">The template's step of quality.</param>
    /// <param name="templateFloorBooks">The books of each of the floors.</param>
    /// <param name="templateFloorParams">Every floor there is to choose from, which are copied and not changed.</param>
    /// <param name="templateFloorMappings">Which of them this size of block has at each step.</param>
    private static void FloorSetup(
        CodecSetup codecSetup,
        int encodeSetupBaseSetting,
        IStaticCodeBook[][] templateFloorBooks,
        Floor[] templateFloorParams,
        int[] templateFloorMappings)
    {
        var sourceIndex = templateFloorMappings[encodeSetupBaseSetting];
        var clonedFloor = templateFloorParams[sourceIndex].Clone();

        // books 
        int maxClass = -1, maxBook = -1;

        foreach (var partitionClass in clonedFloor.PartitionClass)
            if (partitionClass > maxClass)
                maxClass = partitionClass;

        for (var i = 0; i <= maxClass; i++)
        {
            if (clonedFloor.ClassBook[i] > maxBook)
                maxBook = clonedFloor.ClassBook[i];

            clonedFloor.ClassBook[i] += codecSetup.BookParams.Count;

            for (var k = 0; k < 1 << clonedFloor.ClassSubs[i]; k++)
            {
                if (clonedFloor.ClassSubBook[i][k] > maxBook)
                    maxBook = clonedFloor.ClassSubBook[i][k];

                if (clonedFloor.ClassSubBook[i][k] >= 0)
                    clonedFloor.ClassSubBook[i][k] += codecSetup.BookParams.Count;
            }
        }

        for (var i = 0; i <= maxBook; i++)
        {
            var bookParam = templateFloorBooks[sourceIndex][i];
            codecSetup.BookParams.Add(bookParam);
        }

        codecSetup.FloorParams.Add(clonedFloor);
    }

    /// <summary>Adds the mode, the mapping and the residues of each size of block.</summary>
    /// <param name="codecSetup">The setup, its sizes of block and its floors already in it.</param>
    /// <param name="sampleRate">The stream's samples a second in each channel.</param>
    /// <param name="channels">How many channels it has.</param>
    /// <param name="templateMaps">Each step of quality's mappings, short and then long, with their residues.</param>
    private static void MapAndResSetup(
        CodecSetup codecSetup,
        int sampleRate,
        int channels,
        IMappingTemplate[] templateMaps)
    {
        var encodeSetupBaseSetting = (int)codecSetup.EncodeSetup.BaseSetting;
        var map = templateMaps[encodeSetupBaseSetting].Mapping;
        var res = templateMaps[encodeSetupBaseSetting].ResidueTemplate;

        var modes = 2;
        if (codecSetup.BlockSizes[0] == codecSetup.BlockSizes[1])
            modes = 1;

        for (var i = 0; i < modes; i++)
        {
            codecSetup.ModeParams.Add(ModeTemplate[i]);
            codecSetup.MapParams.Add(map[i].Clone());

            for (var j = 0; j < map[i].SubMaps; j++)
                ResidueSetup(
                    codecSetup,
                    sampleRate,
                    channels,
                    map[i].ResidueSubMap[j],
                    i,
                    res[map[i].ResidueSubMap[j]]);
        }
    }

    /// <summary>Adds one residue with its books, and sets how far up it and its size of block's floor go.</summary>
    /// <param name="codecSetup">The setup, the mapping that names the residue already in it.</param>
    /// <param name="sampleRate">The stream's samples a second in each channel.</param>
    /// <param name="channels">How many channels it has.</param>
    /// <param name="number">The number the mapping names the residue by.</param>
    /// <param name="block">The size of block: 0 for short, 1 for long.</param>
    /// <param name="residueTemplate">What the residue is made from.</param>
    private static void ResidueSetup(
        CodecSetup codecSetup,
        int sampleRate,
        int channels,
        int number,
        int block,
        IResidueTemplate residueTemplate)
    {
        var residue = residueTemplate.Residue.Clone(
            residueTemplate.ResidueType,
            residueTemplate.Grouping);

        codecSetup.ResidueParams.Add(residue);

        // fill in all the books
        FillBooks(codecSetup, residue, residueTemplate.BookAux, residueTemplate.BooksBase);

        // lowpass setup/pointlimit 
        var freq = codecSetup.EncodeSetup.LowPassKilohertz * 1000;
        var f = codecSetup.FloorParams[block]; // by convention
        var nyq = sampleRate / 2.0;
        var blocksize = codecSetup.BlockSizes[block] >> 1;

        // lowpass needs to be set in the floor and the residue. 
        if (freq > nyq)
            freq = nyq;

        // in the floor, the granularity can be very fine; it doesn't alter
        // the encoding structure, only the samples used to fit the floor approximation 
        f.N = (int)(freq / nyq * blocksize);

        // this res may by limited by the maximum pointlimit of the mode,
        // not the lowpass. the floor is always lowpass limited.
        switch (residueTemplate.LimitType)
        {
            case ResidueLimitType.PointStereo:
                freq = codecSetup.PsyGlobalParam.CouplingPerKilohertz[PsyGlobal.PacketBlobs / 2] * 1000;

                if (freq > nyq)
                    freq = nyq;

                break;

            case ResidueLimitType.LowFrequencyEffects:
                freq = 250;
                break;
        }

        // in the residue, we're constrained, physically, by partition
        // boundaries.  We still lowpass 'wherever', but we have to round up
        // here to next boundary, or the vorbis spec will round it *down* to
        // previous boundary in encode/decode
        if (residue.ResidueType == ResidueType.Two)
        {
            // Residue 2 bundles together multiple channels; used by stereo
            // and surround.  Count the channels in use 
            // Multiple maps/submaps can point to the same residue.  In the case
            // of residue 2, they all better have the same number of channels/samples. 
            var ch = 0;
            for (var i = 0; (i < codecSetup.MapParams.Count) && (ch == 0); i++)
            {
                var mapping = codecSetup.MapParams[i];
                for (var j = 0; (j < mapping.SubMaps) && (ch == 0); j++)
                    if (mapping.ResidueSubMap[j] == number) // we found a submap referencing this residue backend 
                        for (var k = 0; k < channels; k++)
                            if (mapping.ChannelMuxList[k] == j) // this channel belongs to the submap 
                                ch++;
            }

            // round up only if we're well past
            residue.End = (int)(freq / nyq * blocksize * ch / residue.Grouping + .9) * residue.Grouping;

            // the blocksize and grouping may disagree at the end
            if (residue.End > blocksize * ch)
                residue.End = blocksize * ch / residue.Grouping * residue.Grouping;
        }
        else
        {
            // round up only if we're well past
            residue.End = (int)(freq / nyq * blocksize / residue.Grouping + .9) * residue.Grouping;

            // the blocksize and grouping may disagree at the end 
            if (residue.End > blocksize)
                residue.End = blocksize / residue.Grouping * residue.Grouping;
        }

        if (residue.End == 0)
            residue.End = residue.Grouping; // LFE channel 
    }

    /// <summary>Tells a residue which stages each of its classes has a book in, and where those books are in the stream's list.</summary>
    /// <param name="codecSetup">The setup, whose books are added to.</param>
    /// <param name="r">The residue, which is changed in place.</param>
    /// <param name="bookAux">The book the partitions' classes are written by.</param>
    /// <param name="bookBlock">The books of each class, stage by stage; a missing one or null for a stage without.</param>
    private static void FillBooks(
        CodecSetup codecSetup,
        ResidueEntry r,
        IStaticCodeBook bookAux,
        IStaticBookBlock bookBlock)
    {
        for (var i = 0; i < r.Partitions; i++)
            for (var k = 0; k < 4; k++)
                if ((i < bookBlock.Books.Length)
                    && (k < bookBlock.Books[i].Length)
                    && (bookBlock.Books[i][k] != null))
                    r.SecondStages[i] |= 1 << k;

        r.GroupBook = GetOrAddBook(codecSetup, bookAux);

        var booklist = 0;
        for (var i = 0; i < r.Partitions; i++)
            for (var k = 0; k < 4; k++)
                if ((i < bookBlock.Books.Length)
                    && (k < bookBlock.Books[i].Length))
                {
                    var sourceBook = bookBlock.Books[i][k];
                    if (sourceBook != null)
                    {
                        var bookid = GetOrAddBook(codecSetup, sourceBook);
                        r.BookList[booklist++] = bookid;
                    }
                }
    }

    /// <summary>A book's place in the stream's list, where it is added if it is not there yet.</summary>
    /// <param name="codecSetup">The setup that has the list.</param>
    /// <param name="codeBook">The book; the very same one is looked for, not one of the same values.</param>
    private static int GetOrAddBook(CodecSetup codecSetup, IStaticCodeBook codeBook)
    {
        int i;
        for (i = 0; i < codecSetup.BookParams.Count; i++)
            if (codecSetup.BookParams[i] == codeBook)
                return i;

        codecSetup.BookParams.Add(codeBook);
        return codecSetup.BookParams.Count - 1;
    }

    /// <summary>Sets what all kinds of block share, its thresholds of a jump mixed from the two settings about the quality.</summary>
    /// <param name="codecSetup">The setup it is put in.</param>
    /// <param name="encodeSetupTriggerSetting">The template's step of quality, and how far on to the next.</param>
    /// <param name="templateGlobalParams">The settings there are.</param>
    /// <param name="templateGlobalMapping">Which of them each step goes by, a fraction lying between two.</param>
    private static void GlobalPsychSetup(
        CodecSetup codecSetup,
        double encodeSetupTriggerSetting,
        PsyGlobal[] templateGlobalParams,
        double[] templateGlobalMapping)
    {
        var setting = (int)encodeSetupTriggerSetting;
        var ds = encodeSetupTriggerSetting - setting;

        var sourceIndex = (int)templateGlobalMapping[setting];
        var globalParam = codecSetup.PsyGlobalParam = templateGlobalParams[sourceIndex].Clone();

        ds = templateGlobalMapping[setting]
             * (1 - ds) + templateGlobalMapping[setting + 1]
             * ds;

        setting = (int)ds;
        ds -= setting;
        if ((ds <= 0) && (setting > 0))
        {
            setting--;
            ds = 1;
        }

        // interpolate the trigger threshholds 
        for (var i = 0; i < 4; i++)
        {
            globalParam.PreEchoThreshold[i] = (float)
            (templateGlobalParams[setting].PreEchoThreshold[i] * (1 - ds)
             + templateGlobalParams[setting + 1].PreEchoThreshold[i] * ds);

            globalParam.PostEchoThreshold[i] = (float)
            (templateGlobalParams[setting].PostEchoThreshold[i] * (1 - ds)
             + templateGlobalParams[setting + 1].PostEchoThreshold[i] * ds);
        }

        globalParam.AmpMaxAttPerSec = (float)codecSetup.EncodeSetup.AmplitudeTrackDbPerSec;
    }

    /// <summary>Sets how two channels are coupled, the frequencies of it turned into lines of each size of block.</summary>
    /// <param name="codecSetup">The setup, its sizes of block and its shared settings already in it.</param>
    /// <param name="sampleRate">The stream's samples a second in each channel.</param>
    /// <param name="templateStereoModes">How they are coupled at each step of quality; null for a template that couples none.</param>
    private static void GlobalStereo(
        CodecSetup codecSetup,
        int sampleRate,
        AdjStereo[] templateStereoModes)
    {
        var setting = (int)codecSetup.EncodeSetup.BaseSetting;
        var ds = codecSetup.EncodeSetup.BaseSetting - setting;
        var psyGlobal = codecSetup.PsyGlobalParam;
        var packetBlobs = PsyGlobal.PacketBlobs;

        if (templateStereoModes != null)
        {
            psyGlobal.CouplingPrePointAmp = templateStereoModes[setting].Pre.ToArray();
            psyGlobal.CouplingPostPointAmp = templateStereoModes[setting].Post.ToArray();

            var kHz = templateStereoModes[setting].Kilohertz[packetBlobs / 2] * (1 - ds)
                      + templateStereoModes[setting + 1].Kilohertz[packetBlobs / 2] * ds;

            for (var i = 0; i < packetBlobs; i++)
            {
                psyGlobal.CouplingPointLimit[0][i] =
                    (int)(kHz * 1000 / sampleRate * codecSetup.BlockSizes[0]);
                psyGlobal.CouplingPointLimit[1][i] =
                    (int)(kHz * 1000 / sampleRate * codecSetup.BlockSizes[1]);
                psyGlobal.CouplingPerKilohertz[i] = (int)kHz;
            }

            kHz = templateStereoModes[setting].LowPassKilohertz[packetBlobs / 2] * (1 - ds)
                  + templateStereoModes[setting + 1].LowPassKilohertz[packetBlobs / 2] * ds;

            for (var i = 0; i < packetBlobs; i++)
            {
                psyGlobal.SlidingLowPass[0][i] = (int)(kHz * 1000 / sampleRate * codecSetup.BlockSizes[0]);
                psyGlobal.SlidingLowPass[1][i] = (int)(kHz * 1000 / sampleRate * codecSetup.BlockSizes[1]);
            }
        }
        else
        {
            for (var i = 0; i < packetBlobs; i++)
            {
                psyGlobal.SlidingLowPass[0][i] = codecSetup.BlockSizes[0];
                psyGlobal.SlidingLowPass[1][i] = codecSetup.BlockSizes[1];
            }
        }
    }

    /// <summary>Sets how many samples a short block and a long one have.</summary>
    /// <param name="codecSetup">The setup they are put in.</param>
    /// <param name="index">The template's step of quality.</param>
    /// <param name="templateBlockSizeShort">A short block's samples at each step.</param>
    /// <param name="templateBlockSizeLong">A long block's samples at each step.</param>
    private static void BlockSizeSetup(
        CodecSetup codecSetup,
        int index,
        int[] templateBlockSizeShort,
        int[] templateBlockSizeLong)
    {
        var blockshort = templateBlockSizeShort[index];
        var blocklong = templateBlockSizeLong[index];
        codecSetup.BlockSizes[0] = blockshort;
        codecSetup.BlockSizes[1] = blocklong;
    }

    /// <summary>Sets how much tones mask in one kind of block, mixed from the two steps of quality about the stream's.</summary>
    /// <param name="codecSetup">The setup, that kind of block's masking already in it.</param>
    /// <param name="toneMaskSetting">The template's step of quality, and how far on to the next.</param>
    /// <param name="block">The kind of block, 0 to 3.</param>
    /// <param name="templatePsyToneMasterAtt">How much tones mask, at each step.</param>
    /// <param name="templatePsyTone0Decibel">The level the block's loudest is taken to be played at, at each step.</param>
    /// <param name="templatePsyToneAdjLong">How each band's curves are changed at each step, in this kind of block, long or not.</param>
    private static void ToneMaskSetup(
        CodecSetup codecSetup,
        double toneMaskSetting,
        int block,
        Att3[] templatePsyToneMasterAtt,
        int[] templatePsyTone0Decibel,
        AdjBlock[] templatePsyToneAdjLong)
    {
        var setting = (int)toneMaskSetting;
        var ds = toneMaskSetting - setting;

        var psyParam = codecSetup.PsyParams[block];

        // 0 and 2 are only used by bitmanagement, but there's no harm to always filling the values in here
        psyParam.ToneMasterAtt[0] = (float)(templatePsyToneMasterAtt[setting].Att[0] * (1 - ds)
                                             + templatePsyToneMasterAtt[setting + 1].Att[0] * ds);

        psyParam.ToneMasterAtt[1] = (float)(templatePsyToneMasterAtt[setting].Att[1] * (1 - ds)
                                             + templatePsyToneMasterAtt[setting + 1].Att[1] * ds);

        psyParam.ToneMasterAtt[2] = (float)(templatePsyToneMasterAtt[setting].Att[2] * (1 - ds)
                                             + templatePsyToneMasterAtt[setting + 1].Att[2] * ds);

        psyParam.ToneCenterBoost = (float)(templatePsyToneMasterAtt[setting].Boost * (1 - ds)
                                            + templatePsyToneMasterAtt[setting + 1].Boost * ds);

        psyParam.ToneDecay = (float)(templatePsyToneMasterAtt[setting].Decay * (1 - ds)
                                      + templatePsyToneMasterAtt[setting + 1].Decay * ds);

        psyParam.MaxCurveDecibel = (float)(templatePsyTone0Decibel[setting] * (1 - ds)
                                            + templatePsyTone0Decibel[setting + 1] * ds);

        for (var i = 0; i < PsyInfo.Bands; i++)
            psyParam.ToneAtt[i] = (float)(templatePsyToneAdjLong[setting].Block[i] * (1 - ds)
                                           + templatePsyToneAdjLong[setting + 1].Block[i] * ds);
    }

    /// <summary>Sets how noise masks by its spread in one kind of block, mixed from the two tables about the quality.</summary>
    /// <param name="codecSetup">The setup, that kind of block's masking already in it.</param>
    /// <param name="noiseCompandSetting">The template's step of quality, and how far on to the next.</param>
    /// <param name="block">The kind of block, 0 to 3.</param>
    /// <param name="templatePsyNoiseCompand">The tables there are.</param>
    /// <param name="templatePsyNoiseCompandShortMapping">Which of them each step goes by, in this kind of block, short or not.</param>
    private static void CompandSetup(
        CodecSetup codecSetup,
        double noiseCompandSetting,
        int block,
        CompandBlock[] templatePsyNoiseCompand,
        double[] templatePsyNoiseCompandShortMapping)
    {
        var setting = (int)noiseCompandSetting;
        var ds = noiseCompandSetting - setting;
        var p = codecSetup.PsyParams[block];

        ds = templatePsyNoiseCompandShortMapping[setting] * (1 - ds)
             + templatePsyNoiseCompandShortMapping[setting + 1] * ds;

        setting = (int)ds;
        ds -= setting;
        if ((ds <= 0) && (setting > 0))
        {
            setting--;
            ds = 1;
        }

        // interpolate the compander settings 
        for (var i = 0; i < p.NoiseCompand.Length; i++)
            p.NoiseCompand[i] = (float)(templatePsyNoiseCompand[setting].Data[i] * (1 - ds)
                                         + templatePsyNoiseCompand[setting + 1].Data[i] * ds);
    }

    /// <summary>Sets the most a tone's mask may reach in one kind of block.</summary>
    /// <param name="codecSetup">The setup, that kind of block's masking already in it.</param>
    /// <param name="tonePeakLimitSetting">The template's step of quality, and how far on to the next.</param>
    /// <param name="block">The kind of block, 0 to 3.</param>
    /// <param name="templatePsyToneDecibelSuppress">The limit at each step, in decibels.</param>
    private static void PeakSetup(
        CodecSetup codecSetup,
        double tonePeakLimitSetting,
        int block,
        int[] templatePsyToneDecibelSuppress)
    {
        var setting = (int)tonePeakLimitSetting;
        var ds = tonePeakLimitSetting - setting;
        var p = codecSetup.PsyParams[block];

        p.ToneAbsLimit = (float)(templatePsyToneDecibelSuppress[setting] * (1 - ds)
                                  + templatePsyToneDecibelSuppress[setting + 1] * ds);
    }

    /// <summary>
    ///     Sets how the noise's mask is changed by the band in one kind of block, how far it may reach, and how many lines it
    ///     is measured over. No band's change is let lie less than 6 decibels over the lowest band's as it was given.
    /// </summary>
    /// <param name="codecSetup">The setup, that kind of block's masking already in it.</param>
    /// <param name="noiseBiasSetting">The template's step of quality, and how far on to the next.</param>
    /// <param name="block">The kind of block, 0 to 3.</param>
    /// <param name="templatePsyNoiseDecibelSuppress">The most the mask may reach at each step, in decibels.</param>
    /// <param name="templatePsyNoiseBiasLong">The changes at each step, in this kind of block, long or not.</param>
    /// <param name="templatePsyNoiseGuards">How many lines the noise is measured over, by the kind of block.</param>
    private static void NoiseBiasSetup(
        CodecSetup codecSetup,
        double noiseBiasSetting,
        int block,
        int[] templatePsyNoiseDecibelSuppress,
        Noise3[] templatePsyNoiseBiasLong,
        NoiseGuard[] templatePsyNoiseGuards)
    {
        var setting = (int)noiseBiasSetting;
        var ds = noiseBiasSetting - setting;
        var psyParam = codecSetup.PsyParams[block];

        psyParam.NoiseMaxSuppress = (float)(templatePsyNoiseDecibelSuppress[setting] * (1 - ds)
                                             + templatePsyNoiseDecibelSuppress[setting + 1] * ds);

        psyParam.NoiseWindowLowMin = templatePsyNoiseGuards[block].Low;
        psyParam.NoiseWindowHighMin = templatePsyNoiseGuards[block].High;
        psyParam.NoiseWindowFixed = templatePsyNoiseGuards[block].Fixed;

        for (var j = 0; j < psyParam.NoiseOffset.Length; j++)
            for (var i = 0; i < psyParam.NoiseOffset[j].Length; i++)
                psyParam.NoiseOffset[j][i] = (float)(templatePsyNoiseBiasLong[setting].Data[j][i] * (1 - ds)
                                                      + templatePsyNoiseBiasLong[setting + 1].Data[j][i] * ds);

        // impulse blocks may take a user specified bias to boost the nominal/high noise encoding depth
        foreach (var noiseOffset in psyParam.NoiseOffset)
        {
            var min = noiseOffset[0] + 6;
            for (var i = 0; i < noiseOffset.Length; i++)
                if (noiseOffset[i] < min)
                    noiseOffset[i] = min;
        }
    }

    /// <summary>Sets where the threshold of hearing lies in one kind of block.</summary>
    /// <param name="codecSetup">The setup, that kind of block's masking already in it.</param>
    /// <param name="block">The kind of block, 0 to 3.</param>
    private static void AthSetup(CodecSetup codecSetup, int block)
    {
        var psyParam = codecSetup.PsyParams[block];

        psyParam.AthAdjAtt = (float)codecSetup.EncodeSetup.AthFloatingDecibel;
        psyParam.AthMaxAtt = (float)codecSetup.EncodeSetup.AthAbsoluteDecibel;
    }

    /// <summary>The template and its step for a stream, its quality raised a hair so that a step's own quality lies in that step.</summary>
    /// <param name="channels">How many channels it has.</param>
    /// <param name="sampleRate">Its samples a second in each channel.</param>
    /// <param name="quality">Its quality; 1 or more is taken for 0.9999.</param>
    private static EncodeSetup GetEncodeSetup(
        int channels,
        int sampleRate,
        float quality)
    {
        quality += .0000001f;
        if (quality >= 1)
            quality = .9999f;

        return EncodeSetup.GetBestMatch(
            channels,
            sampleRate,
            quality);
    }

    /// <summary>About how many bits a second a stream takes, by its template's table; -1 for a template without one.</summary>
    /// <param name="encodeSetup">The template and its step of quality.</param>
    /// <param name="channels">How many channels the table's rate for one is taken for.</param>
    private static int GetApproxBitRate(EncodeSetup encodeSetup, int channels)
    {
        var template = encodeSetup.Template;

        var setting = (int)encodeSetup.BaseSetting;
        var ds = encodeSetup.BaseSetting - setting;

        if (template.SampleRateMapping == null)
            return -1;

        return (int)((template.SampleRateMapping[setting] * (1 - ds)
            + template.SampleRateMapping[setting + 1] * ds) * channels);
    }
}
