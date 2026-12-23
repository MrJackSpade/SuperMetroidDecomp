using S16 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16;

namespace OggVorbisEncoder.Setup.Templates.Residue;

/// <summary>
///     The residues of the setups at 15 to 26 kilohertz, in three steps of quality: C_ for two coupled channels, U_ for
///     channels each by itself.
/// </summary>
internal static class Residue16
{
    /// <summary>The book the classes of coupled channels' partitions are written by at quality -0.1 to 0.05, where all blocks are of one size.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook0Single = new S16.Coupled.Chapter0.Chapter0Single();

    /// <summary>The books the partitions of coupled channels are written by at quality -0.1 to 0.05.</summary>
    internal static readonly IStaticBookBlock C_Block0 = new S16.Coupled.Blocks.Block0();

    /// <summary>The residue of coupled channels at quality -0.1 to 0.05: one, as all blocks are of one size.</summary>
    internal static readonly IResidueTemplate[] C_Residue1 = {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook0Single,
            C_HuffmanBook0Single,
            C_Block0,
            C_Block0),
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.05 to 0.5.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook1Short = new S16.Coupled.Chapter1.Chapter1Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook1Long = new S16.Coupled.Chapter1.Chapter1Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.05 to 0.5, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block1 = new S16.Coupled.Blocks.Block1();

    /// <summary>The residues of coupled channels at quality 0.05 to 0.5, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue2 = {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook1Short,
            C_HuffmanBook1Short,
            C_Block1,
            C_Block1),

        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook1Long,
            C_HuffmanBook1Long,
            C_Block1,
            C_Block1)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.5 to 1.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook2Short = new S16.Coupled.Chapter2.Chapter2Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook2Long = new S16.Coupled.Chapter2.Chapter2Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.5 to 1, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block2 = new S16.Coupled.Blocks.Block2();

    /// <summary>The residues of coupled channels at quality 0.5 to 1, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue3 = {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Coupled,
            C_HuffmanBook2Short,
            C_HuffmanBook2Short,
            C_Block2,
            C_Block2),

        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Coupled,
            C_HuffmanBook2Long,
            C_HuffmanBook2Long,
            C_Block2,
            C_Block2)
    };

    /// <summary>The mapping and the residues of two coupled channels, for each step of quality.</summary>
    internal static readonly IMappingTemplate[] MapRes_Stereo =
    {
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue1),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue2),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue3),
    };

    /// <summary>The book the classes of a lone channel's partitions are written by at quality -0.1 to 0.05, where all blocks are of one size.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook0Single = new S16.Uncoupled.Chapter0.Chapter0Single();

    /// <summary>The books the partitions of a lone channel are written by at quality -0.1 to 0.05.</summary>
    internal static readonly IStaticBookBlock U_Block0 = new S16.Uncoupled.Blocks.Block0();

    /// <summary>The residue of channels each by itself at quality -0.1 to 0.05: one, as all blocks are of one size.</summary>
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

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.05 to 0.5.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook1Short = new S16.Uncoupled.Chapter1.Chapter1Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook1Long = new S16.Uncoupled.Chapter1.Chapter1Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.05 to 0.5, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block1 = new S16.Uncoupled.Blocks.Block1();

    /// <summary>The residues of channels each by itself at quality 0.05 to 0.5, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue1 = {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook1Short,
            U_HuffmanBook1Short,
            U_Block1,
            U_Block1),


        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook1Long,
            U_HuffmanBook1Long,
            U_Block1,
            U_Block1)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.5 to 1.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook2Short = new S16.Uncoupled.Chapter2.Chapter2Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook2Long = new S16.Uncoupled.Chapter2.Chapter2Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.5 to 1, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block2 = new S16.Uncoupled.Blocks.Block2();

    /// <summary>The residues of channels each by itself at quality 0.5 to 1, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue2 = {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Uncoupled,
            U_HuffmanBook2Short,
            U_HuffmanBook2Short,
            U_Block2,
            U_Block2),

        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Uncoupled,
            U_HuffmanBook2Long,
            U_HuffmanBook2Long,
            U_Block2,
            U_Block2)
    };

    /// <summary>The mapping and the residues of channels each by itself, for each step of quality.</summary>
    internal static readonly IMappingTemplate[] MapRes_Uncoupled =
    {
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue0 ),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue1 ),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue2 )
    };
}
