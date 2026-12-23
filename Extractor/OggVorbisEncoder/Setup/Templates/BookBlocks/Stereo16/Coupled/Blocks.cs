using C0 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter0;
using C1 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter1;
using C2 = OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter2;

namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled;

/// <summary>
///     The books the residue of coupled channels at 15 to 26 kilohertz is written by, a block for each of three steps of
///     quality: a row for each of ten classes of partition, and in it the book of each stage, null for a stage left out.
/// </summary>
class Blocks
{
    /// <summary>The books at quality -0.1 to 0.05.</summary>
    public class Block0 : IStaticBookBlock
    {
        /// <summary>The books by the class and the stage. Classes 0 and 2 are not written, and 1 and 3 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C0.Page1_0()},
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C0.Page3_0()},
            new IStaticCodeBook[] {null, null, new C0.Page4_0()},
            new IStaticCodeBook[] {null, null, new C0.Page5_0()},
            new IStaticCodeBook[] {null, null, new C0.Page6_0()},
            new IStaticCodeBook[] {new C0.Page7_0(), new C0.Page7_1()},
            new IStaticCodeBook[] {new C0.Page8_0(), new C0.Page8_1()},
            new IStaticCodeBook[] {new C0.Page9_0(), new C0.Page9_1(), new C0.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.05 to 0.5.</summary>
    public class Block1 : IStaticBookBlock
    {
        /// <summary>The books by the class and the stage. Classes 0 and 2 are not written, and 1 and 3 to 6 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C1.Page1_0()},
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C1.Page3_0()},
            new IStaticCodeBook[] {null, null, new C1.Page4_0()},
            new IStaticCodeBook[] {null, null, new C1.Page5_0()},
            new IStaticCodeBook[] {null, null, new C1.Page6_0()},
            new IStaticCodeBook[] {new C1.Page7_0(), new C1.Page7_1()},
            new IStaticCodeBook[] {new C1.Page8_0(), new C1.Page8_1()},
            new IStaticCodeBook[] {new C1.Page9_0(), new C1.Page9_1(), new C1.Page9_2()}
        };
    }

    /// <summary>The books at quality 0.5 to 1.</summary>
    public class Block2 : IStaticBookBlock
    {
        /// <summary>The books by the class and the stage. Class 0 is not written, and 1 to 4 in the third stage alone.</summary>
        public IStaticCodeBook[][] Books { get; } = {
            new IStaticCodeBook[] {null},
            new IStaticCodeBook[] {null, null, new C2.Page1_0()},
            new IStaticCodeBook[] {null, null, new C2.Page2_0()},
            new IStaticCodeBook[] {null, null, new C2.Page3_0()},
            new IStaticCodeBook[] {null, null, new C2.Page4_0()},
            new IStaticCodeBook[] {new C2.Page5_0(), new C2.Page5_1()},
            new IStaticCodeBook[] {new C2.Page6_0(), new C2.Page6_1()},
            new IStaticCodeBook[] {new C2.Page7_0(), new C2.Page7_1()},
            new IStaticCodeBook[] {new C2.Page8_0(), new C2.Page8_1()},
            new IStaticCodeBook[] {new C2.Page9_0(), new C2.Page9_1(), new C2.Page9_2()}
        };
    }
}
