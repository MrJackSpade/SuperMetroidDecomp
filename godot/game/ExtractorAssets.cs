using Engine.Content;

namespace Game;

/// <summary>
/// This game's assets made by the asset extractor from the player's own ROM: what the player is asked for, and how the
/// extractor's counts are shown as the setup screen's bar. The Android game carries the extractor and has it make them
/// (<see cref="RomAssets"/>); a computer's game has the extractor's program, shipped beside it, make them
/// (<see cref="ExtractorProgramAssets"/>).
/// </summary>
public abstract class ExtractorAssets : AssetsMaker
{
    /// <inheritdoc/>
    public override string Asks => "Choose your Super Metroid ROM.";

    /// <inheritdoc/>
    public override IReadOnlyList<string> Filters => ["*.smc", "*.sfc"];

    /// <summary>
    /// Tells the setup screen the extractor's progress as one length and a line of counts. The extractor reports one
    /// at a time: what it is doing, how many pieces of the ROM's reading are done of how many it knows of, how many
    /// parts of the writing have started of how many there are, and how many files are written.
    /// </summary>
    protected sealed class Bar(IProgress<MakingProgress> steps)
    {
        /// <summary>
        /// The share of the making's time that reading the ROM takes, the writing of the assets taking the rest: the
        /// bar's two lengths. Measured on a Retroid Pocket 6 on 2026-11-25, where the reading took 104 seconds of 150.
        /// </summary>
        private const float ReadingShare = 0.7f;

        /// <summary>
        /// The furthest the reading has come, which the bar never goes back from: the reading learns of more work as
        /// its loops start, and its share of what it knows of can fall when it does.
        /// </summary>
        private float _read;

        /// <summary>Shows one of the extractor's reports.</summary>
        public void Report(string doing, int read, int toRead, int part, int parts, int files)
        {
            if (part > 0)
            {
                // A part of the writing is counted done as the next starts.
                float written = (part - 1) / (float)parts;
                steps.Report(new MakingProgress(doing, ReadingShare + (1 - ReadingShare) * written, $"{files:N0} files written"));
                return;
            }

            if (toRead > 0)
                _read = Math.Max(_read, read / (float)toRead);
            steps.Report(new MakingProgress(doing, ReadingShare * _read, $"{read:N0} of {toRead:N0} pieces read"));
        }
    }
}
