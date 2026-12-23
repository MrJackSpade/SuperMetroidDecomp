using OggVorbisEncoder.Lookups;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder;

/// <summary>Everything worked out once for a stream from its setup, which its blocks are then analysed and written by.</summary>
public class LookupCollection
{
    /// <summary>The lookups already made, which only <see cref="Create"/> brings together.</summary>
    /// <param name="envelopeLookup">What finds where the sound jumps.</param>
    /// <param name="transformLookup">The MDCT of a short block and of a long one.</param>
    /// <param name="psyGlobalLookup">The loudest of the stream, as it dies away.</param>
    /// <param name="psyLookup">The masking of each kind of block.</param>
    /// <param name="fftLookup">The Fourier transform of a short block and of a long one.</param>
    /// <param name="floorLookup">The floors, by their number in the setup.</param>
    /// <param name="residueLookup">The residues, by their number in the setup.</param>
    private LookupCollection(
        EnvelopeLookup envelopeLookup,
        MdctLookup[] transformLookup,
        PsyGlobalLookup psyGlobalLookup,
        PsyLookup[] psyLookup,
        DrftLookup[] fftLookup,
        FloorLookup[] floorLookup,
        ResidueLookup[] residueLookup)
    {
        EnvelopeLookup = envelopeLookup;
        TransformLookup = transformLookup;
        PsyGlobalLookup = psyGlobalLookup;
        PsyLookup = psyLookup;
        FftLookup = fftLookup;
        FloorLookup = floorLookup;
        ResidueLookup = residueLookup;
    }

    /// <summary>Finds where the sound jumps, by which short blocks are chosen.</summary>
    public EnvelopeLookup EnvelopeLookup { get; }

    /// <summary>The MDCT, whose lines are what is encoded: a short block's, then a long one's.</summary>
    public MdctLookup[] TransformLookup { get; }

    /// <summary>The loudest the stream has been, as it dies away from block to block.</summary>
    public PsyGlobalLookup PsyGlobalLookup { get; }

    /// <summary>
    ///     What the ear does not hear of each kind of block: a short one at a jump of the sound and one that is not, then a
    ///     long one beside a short one and one between long ones. The last two are not there where both sizes are one.
    /// </summary>
    public PsyLookup[] PsyLookup { get; }

    /// <summary>The Fourier transform, which the tones are told by: a short block's, then a long one's.</summary>
    public DrftLookup[] FftLookup { get; }

    /// <summary>The floors, which fit and write the masking curve's outline, by their number in the setup.</summary>
    public FloorLookup[] FloorLookup { get; }

    /// <summary>The residues, which write what is left over the floor, by their number in the setup.</summary>
    public ResidueLookup[] ResidueLookup { get; }

    /// <summary>Makes a stream's lookups, and its codebooks' codewords where the setup has none yet.</summary>
    /// <param name="info">The stream's setup.</param>
    public static LookupCollection Create(VorbisInfo info)
    {
        var codecSetup = info.CodecSetup;

        var psyGlobal = new PsyGlobalLookup(codecSetup.PsyGlobalParam);
        var envelope = new EnvelopeLookup(codecSetup.PsyGlobalParam, info);

        // MDCT is tranform 0
        var transform = new MdctLookup[2];
        transform[0] = new MdctLookup(codecSetup.BlockSizes[0]);
        transform[1] = new MdctLookup(codecSetup.BlockSizes[1]);

        // analysis always needs an fft
        var fftLookup = new DrftLookup[2];
        fftLookup[0] = new DrftLookup(codecSetup.BlockSizes[0]);
        fftLookup[1] = new DrftLookup(codecSetup.BlockSizes[1]);

        // finish the codebooks 
        if (codecSetup.FullBooks == null)
        {
            codecSetup.FullBooks = new CodeBook[codecSetup.BookParams.Count];
            for (var i = 0; i < codecSetup.BookParams.Count; i++)
                codecSetup.FullBooks[i] = CodeBook.InitEncode(codecSetup.BookParams[i]);
        }

        var psyLookup = new PsyLookup[codecSetup.PsyParams.Count];
        for (var i = 0; i < psyLookup.Length; i++)
            psyLookup[i] = new PsyLookup(
                codecSetup.PsyParams[i],
                codecSetup.PsyGlobalParam,
                codecSetup.BlockSizes[codecSetup.PsyParams[i].BlockFlag] / 2,
                info.SampleRate);

        // initialize all the backend lookups 
        var floor = new FloorLookup[codecSetup.FloorParams.Count];
        for (var i = 0; i < floor.Length; i++)
            floor[i] = new FloorLookup(codecSetup.FloorParams[i]);

        var residue = new ResidueLookup[codecSetup.ResidueParams.Count];
        for (var i = 0; i < residue.Length; i++)
            residue[i] = new ResidueLookup(codecSetup.ResidueParams[i], codecSetup.FullBooks);

        return new LookupCollection(
            envelope,
            transform,
            psyGlobal,
            psyLookup,
            fftLookup,
            floor,
            residue);
    }
}
