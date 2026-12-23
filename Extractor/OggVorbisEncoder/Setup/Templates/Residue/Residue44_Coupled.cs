using Blocks = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Blocks;

using CN1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ChapterNeg1;
using C0 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter0;
using C1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter1;
using C2 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter2;
using C3 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter3;
using C4 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter4;
using C5 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter5;
using C6 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter6;
using C7 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter7;
using C8 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter8;
using C9 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter9;

using MCN1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;
using MC0 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter0;
using MC1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter1;

namespace OggVorbisEncoder.Setup.Templates.Residue;

/// <summary>The residues of two coupled channels, at 26 to 200 kilohertz: for a short block and a long one, at each step of quality.</summary>
internal static partial class Residue44
{
    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality -0.1 to 0.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBookNegOneShort = new CN1.ChapterNeg1Short();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBookNegOneShortManaged = new MCN1.ManagedChapterNeg1Short();

    /// <summary>The book the classes of coupled channels' partitions are written by in a long block, at quality -0.1 to 0.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBookNegOneLong = new CN1.ChapterNeg1Long();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBookNegOneLongManaged = new MCN1.ManagedChapterNeg1Long();

    /// <summary>The books the partitions of coupled channels are written by at quality -0.1 to 0, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_BlockNeg1 = new Blocks.BlockNeg1();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticBookBlock C_BlockNeg1Managed = new Blocks.ManagedBlockNeg1();

    /// <summary>
    ///     The residues of coupled channels at quality -0.1 to 0, a short block's and then a long one's, both in partitions of
    ///     32 lines.
    /// </summary>
    internal static readonly IResidueTemplate[] C_ResidueNegative1 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Coupled,
            C_HuffmanBookNegOneShort,
            C_HuffmanBookNegOneShortManaged,
            C_BlockNeg1,
            C_BlockNeg1Managed),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Coupled,
            C_HuffmanBookNegOneLong,
            C_HuffmanBookNegOneLongManaged,
            C_BlockNeg1,
            C_BlockNeg1Managed)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0 to 0.1.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook0Short = new C0.Chapter0Short();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook0ShortManaged = new MC0.ManagedChapter0Short();

    /// <summary>The book the classes of coupled channels' partitions are written by in a long block, at quality 0 to 0.1.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook0Long = new C0.Chapter0Long();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook0LongManaged = new MC0.ManagedChapter0Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0 to 0.1, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block0 = new Blocks.Block0();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticBookBlock C_Block0Managed = new Blocks.ManagedBlock0();

    /// <summary>
    ///     The residues of coupled channels at quality 0 to 0.1: a short block's, in partitions of 16 lines, and then a long
    ///     one's, in partitions of 32, as at every quality from here up.
    /// </summary>
    internal static readonly IResidueTemplate[] C_Residue0 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Low_Coupled,
            C_HuffmanBook0Short,
            C_HuffmanBook0ShortManaged,
            C_Block0,
            C_Block0Managed),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Coupled,
            C_HuffmanBook0Long,
            C_HuffmanBook0LongManaged,
            C_Block0,
            C_Block0Managed)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.1 to 0.2.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook1Short = new C1.Chapter1Short();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook1ShortManaged = new MC1.ManagedChapter1Short();

    /// <summary>The book the classes of coupled channels' partitions are written by in a long block, at quality 0.1 to 0.2.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook1Long = new C1.Chapter1Long();

    /// <summary>The same for a managed bit rate, which this encoder does not have.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook1LongManaged = new MC1.ManagedChapter1Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.1 to 0.2, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block1 = new Blocks.Block1();

    /// <summary>The same for a managed bit rate, which this encoder does not have. From quality 0.2 up there are no such books.</summary>
    internal static readonly IStaticBookBlock C_Block1Managed = new Blocks.ManagedBlock1();

    /// <summary>The residues of coupled channels at quality 0.1 to 0.2, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue1 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Low_Coupled,
            C_HuffmanBook1Short,
            C_HuffmanBook1ShortManaged,
            C_Block1,
            C_Block1Managed),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Low_Coupled,
            C_HuffmanBook1Long,
            C_HuffmanBook1LongManaged,
            C_Block1,
            C_Block1Managed)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.2 to 0.3.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook2Short = new C2.Chapter2Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook2Long = new C2.Chapter2Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.2 to 0.3, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block2 = new Blocks.Block2();


    /// <summary>The residues of coupled channels at quality 0.2 to 0.3, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue2 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook2Short,
            C_HuffmanBook2Short,
            C_Block2,
            C_Block2),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook2Long,
            C_HuffmanBook2Long,
            C_Block2,
            C_Block2)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.3 to 0.4.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook3Short = new C3.Chapter3Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook3Long = new C3.Chapter3Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.3 to 0.4, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block3 = new Blocks.Block3();

    /// <summary>The residues of coupled channels at quality 0.3 to 0.4, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue3 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook3Short,
            C_HuffmanBook3Short,
            C_Block3,
            C_Block3),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook3Long,
            C_HuffmanBook3Long,
            C_Block3,
            C_Block3)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.4 to 0.5.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook4Short = new C4.Chapter4Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook4Long = new C4.Chapter4Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.4 to 0.5, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block4 = new Blocks.Block4();

    /// <summary>The residues of coupled channels at quality 0.4 to 0.5, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue4 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook4Short,
            C_HuffmanBook4Short,
            C_Block4,
            C_Block4),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook4Long,
            C_HuffmanBook4Long,
            C_Block4,
            C_Block4)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.5 to 0.6.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook5Short = new C5.Chapter5Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook5Long = new C5.Chapter5Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.5 to 0.6, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block5 = new Blocks.Block5();

    /// <summary>The residues of coupled channels at quality 0.5 to 0.6, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue5 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook5Short,
            C_HuffmanBook5Short,
            C_Block5,
            C_Block5),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44Medium_Coupled,
            C_HuffmanBook5Long,
            C_HuffmanBook5Long,
            C_Block5,
            C_Block5)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.6 to 0.7.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook6Short = new C6.Chapter6Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook6Long = new C6.Chapter6Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.6 to 0.7, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block6 = new Blocks.Block6();

    /// <summary>The residues of coupled channels at quality 0.6 to 0.7, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue6 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44High_Coupled,
            C_HuffmanBook6Short,
            C_HuffmanBook6Short,
            C_Block6,
            C_Block6),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Coupled,
            C_HuffmanBook6Long,
            C_HuffmanBook6Long,
            C_Block6,
            C_Block6)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.7 to 0.8.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook7Short = new C7.Chapter7Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook7Long = new C7.Chapter7Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.7 to 0.8, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block7 = new Blocks.Block7();

    /// <summary>The residues of coupled channels at quality 0.7 to 0.8, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue7 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44High_Coupled,
            C_HuffmanBook7Short,
            C_HuffmanBook7Short,
            C_Block7,
            C_Block7),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Coupled,
            C_HuffmanBook7Long,
            C_HuffmanBook7Long,
            C_Block7,
            C_Block7)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.8 to 0.9.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook8Short = new C8.Chapter8Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook8Long = new C8.Chapter8Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.8 to 0.9, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block8 = new Blocks.Block8();

    /// <summary>The residues of coupled channels at quality 0.8 to 0.9, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue8 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44High_Coupled,
            C_HuffmanBook8Short,
            C_HuffmanBook8Short,
            C_Block8,
            C_Block8),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Coupled,
            C_HuffmanBook8Long,
            C_HuffmanBook8Long,
            C_Block8,
            C_Block8)
    };

    /// <summary>The book the classes of coupled channels' partitions are written by in a short block, at quality 0.9 to 1.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook9Short = new C9.Chapter9Short();

    /// <summary>The same in a long block.</summary>
    internal static readonly IStaticCodeBook C_HuffmanBook9Long = new C9.Chapter9Long();

    /// <summary>The books the partitions of coupled channels are written by at quality 0.9 to 1, in either size of block.</summary>
    internal static readonly IStaticBookBlock C_Block9 = new Blocks.Block9();

    /// <summary>The residues of coupled channels at quality 0.9 to 1, a short block's and then a long one's.</summary>
    internal static readonly IResidueTemplate[] C_Residue9 =
    {
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 16,
            Shared.Residue44High_Coupled,
            C_HuffmanBook9Short,
            C_HuffmanBook9Short,
            C_Block9,
            C_Block9),
        new ResidueTemplate(
            ResidueType.Two,
            ResidueLimitType.LowPass, 32,
            Shared.Residue44High_Coupled,
            C_HuffmanBook9Long,
            C_HuffmanBook9Long,
            C_Block9,
            C_Block9)
    };

    /// <summary>The mapping and the residues of two coupled channels, for each of the eleven steps of quality.</summary>
    public static readonly IMappingTemplate[] MapRes_Coupled =
    {
        new MappingTemplate(Shared.MapNominal_Coupled, C_ResidueNegative1),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue0),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue1),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue2),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue3),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue4),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue5),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue6),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue7),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue8),
        new MappingTemplate(Shared.MapNominal_Coupled, C_Residue9)
    };
}
