using Blocks = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Blocks;

using CN1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.ChapterNeg1;
using C0 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter0;
using C1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter1;
using C2 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter2;
using C3 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter3;
using C4 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter4;
using C5 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter5;
using C6 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter6;
using C7 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter7;
using C8 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter8;
using C9 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter9;

namespace OggVorbisEncoder.Setup.Templates.Residue;

/// <summary>The residues of channels each by itself, at 26 to 200 kilohertz: for a short block and a long one, at each step of quality.</summary>
internal static partial class Residue44
{
    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality -0.1 to 0.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBookNegOneShort = new CN1.ChapterNeg1Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBookNegOneLong = new CN1.ChapterNeg1Long();

    /// <summary>The books the partitions of a lone channel are written by at quality -0.1 to 0, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_BlockNeg1 = new Blocks.BlockNeg1();

    /// <summary>
    ///     The residues of channels each by itself at quality -0.1 to 0, a short block's and then a long one's, both in
    ///     partitions of 32 lines.
    /// </summary>
    internal static readonly IResidueTemplate[] U_ResidueNegative1 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBookNegOneShort,
            U_HuffmanBookNegOneShort,
            U_BlockNeg1,
            U_BlockNeg1),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBookNegOneLong,
            U_HuffmanBookNegOneLong,
            U_BlockNeg1,
            U_BlockNeg1)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0 to 0.1.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook0Short = new C0.Chapter0Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook0Long = new C0.Chapter0Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0 to 0.1, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block0 = new Blocks.Block0();

    /// <summary>
    ///     The residues of channels each by itself at quality 0 to 0.1: a short block's, in partitions of 16 lines, and then a
    ///     long one's, in partitions of 32, as at every quality from here up.
    /// </summary>
    internal static readonly IResidueTemplate[] U_Residue0 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook0Short,
            U_HuffmanBook0Short,
            U_Block0,
            U_Block0),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook0Long,
            U_HuffmanBook0Long,
            U_Block0,
            U_Block0)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.1 to 0.2.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook1Short = new C1.Chapter1Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook1Long = new C1.Chapter1Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.1 to 0.2, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block1 = new Blocks.Block1();

    /// <summary>The residues of channels each by itself at quality 0.1 to 0.2, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue1 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook1Short,
            U_HuffmanBook1Short,
            U_Block1,
            U_Block1),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook1Long,
            U_HuffmanBook1Long,
            U_Block1,
            U_Block1)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.2 to 0.3, for eight classes.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook2Short = new C2.Chapter2Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook2Long = new C2.Chapter2Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.2 to 0.3, in either size of block, for eight classes.</summary>
    internal static readonly IStaticBookBlock U_Block2 = new Blocks.Block2();

    /// <summary>The residues of channels each by itself at quality 0.2 to 0.3, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue2 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook2Short,
            U_HuffmanBook2Short,
            U_Block2,
            U_Block2),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook2Long,
            U_HuffmanBook2Long,
            U_Block2,
            U_Block2)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.3 to 0.4, for eight classes.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook3Short = new C3.Chapter3Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook3Long = new C3.Chapter3Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.3 to 0.4, in either size of block, for eight classes.</summary>
    internal static readonly IStaticBookBlock U_Block3 = new Blocks.Block3();

    /// <summary>The residues of channels each by itself at quality 0.3 to 0.4, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue3 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            16,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook3Short,
            U_HuffmanBook3Short,
            U_Block3,
            U_Block3),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook3Long,
            U_HuffmanBook3Long,
            U_Block3,
            U_Block3)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.4 to 0.5, for eight classes.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook4Short = new C4.Chapter4Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook4Long = new C4.Chapter4Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.4 to 0.5, in either size of block, for eight classes.</summary>
    internal static readonly IStaticBookBlock U_Block4 = new Blocks.Block4();

    /// <summary>The residues of channels each by itself at quality 0.4 to 0.5, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue4 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            16,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook4Short,
            U_HuffmanBook4Short,
            U_Block4,
            U_Block4),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            32,
            Shared.Residue44Low_Uncoupled,
            U_HuffmanBook4Long,
            U_HuffmanBook4Long,
            U_Block4,
            U_Block4)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.5 to 0.6.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook5Short = new C5.Chapter5Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook5Long = new C5.Chapter5Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.5 to 0.6, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block5 = new Blocks.Block5();

    /// <summary>The residues of channels each by itself at quality 0.5 to 0.6, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue5 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            16,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook5Short,
            U_HuffmanBook5Short,
            U_Block5,
            U_Block5),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            32,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook5Long,
            U_HuffmanBook5Long,
            U_Block5,
            U_Block5)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.6 to 0.7.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook6Short = new C6.Chapter6Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook6Long = new C6.Chapter6Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.6 to 0.7, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block6 = new Blocks.Block6();

    /// <summary>The residues of channels each by itself at quality 0.6 to 0.7, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue6 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            16,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook6Short,
            U_HuffmanBook6Short,
            U_Block6,
            U_Block6),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass,
            32,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook6Long,
            U_HuffmanBook6Long,
            U_Block6,
            U_Block6)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.7 to 0.8.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook7Short = new C7.Chapter7Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook7Long = new C7.Chapter7Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.7 to 0.8, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block7 = new Blocks.Block7();

    /// <summary>The residues of channels each by itself at quality 0.7 to 0.8, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue7 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook7Short,
            U_HuffmanBook7Short,
            U_Block7,
            U_Block7),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Uncoupled,
            U_HuffmanBook7Long,
            U_HuffmanBook7Long,
            U_Block7,
            U_Block7)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.8 to 0.9.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook8Short = new C8.Chapter8Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook8Long = new C8.Chapter8Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.8 to 0.9, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block8 = new Blocks.Block8();

    /// <summary>The residues of channels each by itself at quality 0.8 to 0.9, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue8 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44High_Uncoupled,
            U_HuffmanBook8Short,
            U_HuffmanBook8Short,
            U_Block8,
            U_Block8),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Uncoupled,
            U_HuffmanBook8Long,
            U_HuffmanBook8Long,
            U_Block8,
            U_Block8)
    };

    /// <summary>The book the classes of a lone channel's partitions are written by in a short block, at quality 0.9 to 1.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook9Short = new C9.Chapter9Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook U_HuffmanBook9Long = new C9.Chapter9Long();

    /// <summary>The books the partitions of a lone channel are written by at quality 0.9 to 1, in either size of block.</summary>
    internal static readonly IStaticBookBlock U_Block9 = new Blocks.Block9();

    /// <summary>The residues of channels each by itself at quality 0.9 to 1, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] U_Residue9 =
    {
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44High_Uncoupled,
            U_HuffmanBook9Short,
            U_HuffmanBook9Short,
            U_Block9,
            U_Block9),
        new ResidueTemplate(
            ResidueType.One,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Uncoupled,
            U_HuffmanBook9Long,
            U_HuffmanBook9Long,
            U_Block9,
            U_Block9)
    };

    /// <summary>The mapping and the residues of channels each by itself, for each of the eleven steps of quality.</summary>
    public static readonly IMappingTemplate[] MapRes_Uncoupled =
    {
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_ResidueNegative1),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue0),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue1),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue2),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue3),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue4),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue5),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue6),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue7),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue8),
        new MappingTemplate(Shared.MapNominal_Uncoupled, U_Residue9)
    };
}
