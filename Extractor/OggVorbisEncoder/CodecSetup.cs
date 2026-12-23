using System.Collections.Generic;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder;

/// <summary>
///     Everything a stream is encoded by, filled in by <see cref="VorbisInfo"/>. Its lists but the masking's go into the
///     third header packet, and what refers to an item of one names it by its place there.
/// </summary>
public class CodecSetup
{
    /// <summary>A setup with nothing in its lists yet.</summary>
    /// <param name="encodeSetup">The template and the quality the lists are to be filled from.</param>
    public CodecSetup(EncodeSetup encodeSetup)
    {
        EncodeSetup = encodeSetup;
    }

    /// <summary>The template and the quality the stream is set up from.</summary>
    public EncodeSetup EncodeSetup { get; }

    /// <summary>How many samples a block has, a short one and then a long one; the same twice where all are of one size.</summary>
    public int[] BlockSizes { get; } = new int[2];

    /// <summary>The books of <see cref="BookParams"/> made ready to encode with, in the same order.</summary>
    public CodeBook[] FullBooks { get; set; }

    /// <summary>The books of the floors and the residues, as the templates give them.</summary>
    public IList<IStaticCodeBook> BookParams { get; } = new List<IStaticCodeBook>();

    /// <summary>The kinds of block, short and then long; one alone where all are of one size.</summary>
    public IList<Mode> ModeParams { get; } = new List<Mode>();

    /// <summary>Which floor and residue each channel has and which are coupled, one for each mode.</summary>
    public IList<Mapping> MapParams { get; } = new List<Mapping>();

    /// <summary>The floors, one for each size of block.</summary>
    public IList<Floor> FloorParams { get; } = new List<Floor>();

    /// <summary>The residues, one for each submap of each mapping.</summary>
    public IList<ResidueEntry> ResidueParams { get; } = new List<ResidueEntry>();

    /// <summary>
    ///     The masking of each kind of block: a short one where the sound jumps, any other short one, a long one beside a
    ///     short one, and a long one between long ones; the first two alone where all are of one size.
    /// </summary>
    public IList<PsyInfo> PsyParams { get; } = new List<PsyInfo>();

    /// <summary>What every kind of block shares of the masking and the coupling.</summary>
    public PsyGlobal PsyGlobalParam { get; set; }
}
