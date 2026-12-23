using C0 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Uncoupled.Chapter0;
using C1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Uncoupled.Chapter1;

namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Uncoupled;

/// <summary>
///     The books the residue of channels each by itself at up to 15 kilohertz is written by, a block for each of two steps of
///     quality: a row for each class of partition, and in it the book of each stage, null for a stage left out.
/// </summary>
class Blocks
{
    /// <summary>The books at quality -0.1 to 0.</summary>
    public class Block0 : IStaticBookBlock
    {
        /// <summary>The books of eight classes, by the stage. Class 0 is not written, and 1 to 5 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C0.Page1_0()},
            new IStaticCodeBook[] {null, null, new C0.Page2_0()},
            new IStaticCodeBook[] {null, null, new C0.Page3_0()},
            new IStaticCodeBook[] {null, null, new C0.Page4_0()},
            new IStaticCodeBook[] {null, null, new C0.Page5_0()},
            new IStaticCodeBook[] {new C0.Page6_0(), new C0.Page6_1()},
            new IStaticCodeBook[] {new C0.Page7_0(), new C0.Page7_1(), new C0.Page7_2()}
        };
    }

    /// <summary>The books at quality 0 to 1.</summary>
    public class Block1 : IStaticBookBlock
    {
        /// <summary>The books of ten classes, by the stage. Class 0 is not written, and 1 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C1.Page1_0()},
            new IStaticCodeBook[] {null, null, new C1.Page2_0()},
            new IStaticCodeBook[] {null, null, new C1.Page3_0()},
            new IStaticCodeBook[] {null, null, new C1.Page4_0()},
            new IStaticCodeBook[] {null, null, new C1.Page5_0()},
            new IStaticCodeBook[] {null, null, new C1.Page6_0()},
            new IStaticCodeBook[] {new C1.Page7_0(), new C1.Page7_1()},
            new IStaticCodeBook[] {new C1.Page8_0(), new C1.Page8_1()},
            new IStaticCodeBook[] {new C1.Page9_0(), new C1.Page9_1(), new C1.Page9_2()}
        };
    }
}
