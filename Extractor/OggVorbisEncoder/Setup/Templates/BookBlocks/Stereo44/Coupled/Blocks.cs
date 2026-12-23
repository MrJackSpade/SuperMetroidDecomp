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

namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled;

/// <summary>
///     The books the residue of coupled channels at 26 to 200 kilohertz is written by, a block for each of eleven steps of
///     quality, and three more for a managed bit rate: a row for each class of partition, and in it the book of each stage,
///     null for a stage left out.
/// </summary>
public class Blocks
{
    /// <summary>The books at quality -0.1 to 0.</summary>
    public class BlockNeg1 : IStaticBookBlock
    {
        /// <summary>The books of nine classes, by the stage. Class 0 is not written, and 1 to 5 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new CN1.Page1_0()},
            new IStaticCodeBook[] {null, null, new CN1.Page2_0()},
            new IStaticCodeBook[] {null, null, new CN1.Page3_0()},
            new IStaticCodeBook[] {null, null, new CN1.Page4_0()},
            new IStaticCodeBook[] {null, null, new CN1.Page5_0()},
            new IStaticCodeBook[] {new CN1.Page6_0(), new CN1.Page6_1()},
            new IStaticCodeBook[] {new CN1.Page7_0(), new CN1.Page7_1()},
            new IStaticCodeBook[] {new CN1.Page8_0(), new CN1.Page8_1(), new CN1.Page8_2()}
        };
    }

    /// <summary>The books at quality 0 to 0.1.</summary>
    public class Block0 : IStaticBookBlock
    {
        /// <summary>The books of nine classes, by the stage. Class 0 is not written, and 1 to 5 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C0.Page1_0()},
            new IStaticCodeBook[] {null, null, new C0.Page2_0()},
            new IStaticCodeBook[] {null, null, new C0.Page3_0()},
            new IStaticCodeBook[] {null, null, new C0.Page4_0()},
            new IStaticCodeBook[] {null, null, new C0.Page5_0()},
            new IStaticCodeBook[] {new C0.Page6_0(), new C0.Page6_1()},
            new IStaticCodeBook[] {new C0.Page7_0(), new C0.Page7_1()},
            new IStaticCodeBook[] {new C0.Page8_0(), new C0.Page8_1(), new C0.Page8_2()}
        };
    }

    /// <summary>The books at quality 0.1 to 0.2.</summary>
    public class Block1 : IStaticBookBlock
    {
        /// <summary>The books of nine classes, by the stage. Class 0 is not written, and 1 to 5 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C1.Page1_0()},
            new IStaticCodeBook[] {null, null, new C1.Page2_0()},
            new IStaticCodeBook[] {null, null, new C1.Page3_0()},
            new IStaticCodeBook[] {null, null, new C1.Page4_0()},
            new IStaticCodeBook[] {null, null, new C1.Page5_0()},
            new IStaticCodeBook[] {new C1.Page6_0(), new C1.Page6_1()},
            new IStaticCodeBook[] {new C1.Page7_0(), new C1.Page7_1()},
            new IStaticCodeBook[] {new C1.Page8_0(), new C1.Page8_1(), new C1.Page8_2()}
        };
    }

    /// <summary>The books at quality 0.2 to 0.3.</summary>
    public class Block2 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C2.Page1_0()},
            new IStaticCodeBook[] {null, null, new C2.Page2_0()},
            new IStaticCodeBook[] {null, null, new C2.Page3_0()},
            new IStaticCodeBook[] {null, null, new C2.Page4_0()},
            new IStaticCodeBook[] {null, null, new C2.Page5_0()},
            new IStaticCodeBook[] {null, null, new C2.Page6_0()},
            new IStaticCodeBook[] {new C2.Page7_0(), new C2.Page7_1()},
            new IStaticCodeBook[] {new C2.Page8_0(), new C2.Page8_1()},
            new IStaticCodeBook[] {new C2.Page9_0(), new C2.Page9_1(), new C2.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.3 to 0.4.</summary>
    public class Block3 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C3.Page1_0()},
            new IStaticCodeBook[] {null, null, new C3.Page2_0()},
            new IStaticCodeBook[] {null, null, new C3.Page3_0()},
            new IStaticCodeBook[] {null, null, new C3.Page4_0()},
            new IStaticCodeBook[] {null, null, new C3.Page5_0()},
            new IStaticCodeBook[] {null, null, new C3.Page6_0()},
            new IStaticCodeBook[] {new C3.Page7_0(), new C3.Page7_1()},
            new IStaticCodeBook[] {new C3.Page8_0(), new C3.Page8_1()},
            new IStaticCodeBook[] {new C3.Page9_0(), new C3.Page9_1(), new C3.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.4 to 0.5.</summary>
    public class Block4 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C4.Page1_0()},
            new IStaticCodeBook[] {null, null, new C4.Page2_0()},
            new IStaticCodeBook[] {null, null, new C4.Page3_0()},
            new IStaticCodeBook[] {null, null, new C4.Page4_0()},
            new IStaticCodeBook[] {null, null, new C4.Page5_0()},
            new IStaticCodeBook[] {null, null, new C4.Page6_0()},
            new IStaticCodeBook[] {new C4.Page7_0(), new C4.Page7_1()},
            new IStaticCodeBook[] {new C4.Page8_0(), new C4.Page8_1()},
            new IStaticCodeBook[] {new C4.Page9_0(), new C4.Page9_1(), new C4.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.5 to 0.6.</summary>
    public class Block5 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C5.Page1_0()},
            new IStaticCodeBook[] {null, null, new C5.Page2_0()},
            new IStaticCodeBook[] {null, null, new C5.Page3_0()},
            new IStaticCodeBook[] {null, null, new C5.Page4_0()},
            new IStaticCodeBook[] {null, null, new C5.Page5_0()},
            new IStaticCodeBook[] {null, null, new C5.Page6_0()},
            new IStaticCodeBook[] {new C5.Page7_0(), new C5.Page7_1()},
            new IStaticCodeBook[] {new C5.Page8_0(), new C5.Page8_1()},
            new IStaticCodeBook[] {new C5.Page9_0(), new C5.Page9_1(), new C5.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.6 to 0.7.</summary>
    public class Block6 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 4 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C6.Page1_0()},
            new IStaticCodeBook[] {null, null, new C6.Page2_0()},
            new IStaticCodeBook[] {null, null, new C6.Page3_0()},
            new IStaticCodeBook[] {null, null, new C6.Page4_0()},
            new IStaticCodeBook[] {new C6.Page5_0(), new C6.Page5_1()},
            new IStaticCodeBook[] {new C6.Page6_0(), new C6.Page6_1()},
            new IStaticCodeBook[] {new C6.Page7_0(), new C6.Page7_1()},
            new IStaticCodeBook[] {new C6.Page8_0(), new C6.Page8_1()},
            new IStaticCodeBook[] {new C6.Page9_0(), new C6.Page9_1(), new C6.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.7 to 0.8.</summary>
    public class Block7 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 4 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C7.Page1_0()},
            new IStaticCodeBook[] {null, null, new C7.Page2_0()},
            new IStaticCodeBook[] {null, null, new C7.Page3_0()},
            new IStaticCodeBook[] {null, null, new C7.Page4_0()},
            new IStaticCodeBook[] {new C7.Page5_0(), new C7.Page5_1()},
            new IStaticCodeBook[] {new C7.Page6_0(), new C7.Page6_1()},
            new IStaticCodeBook[] {new C7.Page7_0(), new C7.Page7_1()},
            new IStaticCodeBook[] {new C7.Page8_0(), new C7.Page8_1()},
            new IStaticCodeBook[] {new C7.Page9_0(), new C7.Page9_1(), new C7.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.8 to 0.9.</summary>
    public class Block8 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 4 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C8.Page1_0()},
            new IStaticCodeBook[] {null, null, new C8.Page2_0()},
            new IStaticCodeBook[] {null, null, new C8.Page3_0()},
            new IStaticCodeBook[] {null, null, new C8.Page4_0()},
            new IStaticCodeBook[] {new C8.Page5_0(), new C8.Page5_1()},
            new IStaticCodeBook[] {new C8.Page6_0(), new C8.Page6_1()},
            new IStaticCodeBook[] {new C8.Page7_0(), new C8.Page7_1()},
            new IStaticCodeBook[] {new C8.Page8_0(), new C8.Page8_1()},
            new IStaticCodeBook[] {new C8.Page9_0(), new C8.Page9_1(), new C8.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.9 to 1.</summary>
    public class Block9 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 4 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C9.Page1_0()},
            new IStaticCodeBook[] {null, null, new C9.Page2_0()},
            new IStaticCodeBook[] {null, null, new C9.Page3_0()},
            new IStaticCodeBook[] {null, null, new C9.Page4_0()},
            new IStaticCodeBook[] {new C9.Page5_0(), new C9.Page5_1()},
            new IStaticCodeBook[] {new C9.Page6_0(), new C9.Page6_1()},
            new IStaticCodeBook[] {new C9.Page7_0(), new C9.Page7_1()},
            new IStaticCodeBook[] {new C9.Page8_0(), new C9.Page8_1()},
            new IStaticCodeBook[] {new C9.Page9_0(), new C9.Page9_1(), new C9.Page9_2()}
        };
    }




    /// <summary>The books at quality -0.1 to 0 for a managed bit rate, which this encoder does not do.</summary>
    public class ManagedBlockNeg1 : IStaticBookBlock
    {
        /// <summary>The books by the class and the stage, as in <see cref="BlockNeg1"/>, whose last book of class 8 it shares.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new MCN1.Page1_0()},
            new IStaticCodeBook[] {null, null, new MCN1.Page2_0()},
            new IStaticCodeBook[] {null, null, new MCN1.Page3_0()},
            new IStaticCodeBook[] {null, null, new MCN1.Page4_0()},
            new IStaticCodeBook[] {null, null, new MCN1.Page5_0()},
            new IStaticCodeBook[] {new MCN1.Page6_0(), new MCN1.Page6_1()},
            new IStaticCodeBook[] {new MCN1.Page7_0(), new MCN1.Page7_1()},
            new IStaticCodeBook[] {new MCN1.Page8_0(), new MCN1.Page8_1(), new CN1.Page8_2()}
        };
    }

    /// <summary>The books at quality 0 to 0.1 for a managed bit rate, which this encoder does not do.</summary>
    public class ManagedBlock0 : IStaticBookBlock
    {
        /// <summary>The books by the class and the stage, as in <see cref="Block0"/>, whose last book of class 8 it shares.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new MC0.Page1_0()},
            new IStaticCodeBook[] {null, null, new MC0.Page2_0()},
            new IStaticCodeBook[] {null, null, new MC0.Page3_0()},
            new IStaticCodeBook[] {null, null, new MC0.Page4_0()},
            new IStaticCodeBook[] {null, null, new MC0.Page5_0()},
            new IStaticCodeBook[] {new MC0.Page6_0(), new MC0.Page6_1()},
            new IStaticCodeBook[] {new MC0.Page7_0(), new MC0.Page7_1()},
            new IStaticCodeBook[] {new MC0.Page8_0(), new MC0.Page8_1(), new C0.Page8_2()}
        };
    }

    /// <summary>The books at quality 0.1 to 0.2 for a managed bit rate, which this encoder does not do.</summary>
    public class ManagedBlock1 : IStaticBookBlock
    {
        /// <summary>The books by the class and the stage, as in <see cref="Block1"/>, whose last book of class 8 it shares.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new MC1.Page1_0()},
            new IStaticCodeBook[] {null, null, new MC1.Page2_0()},
            new IStaticCodeBook[] {null, null, new MC1.Page3_0()},
            new IStaticCodeBook[] {null, null, new MC1.Page4_0()},
            new IStaticCodeBook[] {null, null, new MC1.Page5_0()},
            new IStaticCodeBook[] {new MC1.Page6_0(), new MC1.Page6_1()},
            new IStaticCodeBook[] {new MC1.Page7_0(), new MC1.Page7_1()},
            new IStaticCodeBook[] {new MC1.Page8_0(), new MC1.Page8_1(), new C1.Page8_2()}
        };
    }
}
