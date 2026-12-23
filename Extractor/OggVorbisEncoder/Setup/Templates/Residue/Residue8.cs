using S8 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8;

namespace OggVorbisEncoder.Setup.Templates.Residue;

/// <summary>
///     The residues of the setups at up to 15 kilohertz, in two steps of quality: C_ for two coupled channels, U_ for channels
///     each by itself. Each step has one residue, as all blocks are of one size.
/// </summary>
internal static class Residue8
{
    /// <summary>The book the classes of coupled channels' partitions are written by at quality -0.1 to 0.</summary>
    private static readonly IStaticCodeBook C_HuffmanBook0Single = new S8.Coupled.Chapter0.Chapter0Single();

    /// <summary>The books the partitions of coupled channels are written by at quality -0.1 to 0.</summary>
    private static readonly IStaticBookBlock C_Block0 = new S8.Coupled.Blocks.Block0();

    /// <summary>The residue of coupled channels at quality -0.1 to 0.</summary>
    internal static readonly IResidueTemplate[] C_Residue0 = {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook0Single,
            C_HuffmanBook0Single,
            C_Block0,
            C_Block0),
    };

    /// <summary>The book the classes of coupled channels' partitions are written by at quality 0 to 1.</summary>
    private static readonly IStaticCodeBook C_HuffmanBook1Single = new S8.Coupled.Chapter1.Chapter1Single();

    /// <summary>The books the partitions of coupled channels are written by at quality 0 to 1.</summary>
    private static readonly IStaticBookBlock C_Block1 = new S8.Coupled.Blocks.Block1();

    /// <summary>The residue of coupled channels at quality 0 to 1.</summary>
    internal static readonly IResidueTemplate[] C_Residue1 = {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook1Single,
            C_HuffmanBook1Single,
            C_Block1,
            C_Block1),
    };

    /// <summary>The mapping and the residue of two coupled channels, for each step of quality.</summary>
    internal static readonly IMappingTemplate[] MapRes_Coupled =
    {
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue0),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue1)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by at quality -0.1 to 0, for eight classes.</summary>
    private static readonly IStaticCodeBook U_HuffmanBook0Single = new S8.Uncoupled.Chapter0.Chapter0Single();

    /// <summary>The books the partitions of a lone channel are written by at quality -0.1 to 0, for eight classes.</summary>
    private static readonly IStaticBookBlock U_Block0 = new S8.Uncoupled.Blocks.Block0();

    /// <summary>The residue of channels each by itself at quality -0.1 to 0.</summary>
    internal static readonly IResidueTemplate[] U_Residue0 = {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook0Single,
            U_HuffmanBook0Single,
            U_Block0,
            U_Block0)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by at quality 0 to 1.</summary>
    private static readonly IStaticCodeBook U_HuffmanBook1Single = new S8.Uncoupled.Chapter1.Chapter1Single();

    /// <summary>The books the partitions of a lone channel are written by at quality 0 to 1.</summary>
    private static readonly IStaticBookBlock U_Block1 = new S8.Uncoupled.Blocks.Block1();

    /// <summary>The residue of channels each by itself at quality 0 to 1.</summary>
    internal static readonly IResidueTemplate[] U_Residue1 = {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook1Single,
            U_HuffmanBook1Single,
            U_Block1,
            U_Block1)
    };

    /// <summary>The mapping and the residue of channels each by itself, for each step of quality.</summary>
    internal static readonly IMappingTemplate[] MapRes_Uncoupled =
    {
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue0 ),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue1 )
    };
}
