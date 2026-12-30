using Engine.Ui;

namespace Game;

/// <summary>
/// The blocks the pause screen opens out of and closes into: the picture breaks into blocks as large as the screen is
/// dark, or as the options laid over it are covered as they fade out for play. Whether the screen moves so at all is the
/// pause screen's to say, and so is the slide of a page turned.
/// </summary>
/// <param name="motion">What moves the screen as a whole, which draws the blocks.</param>
/// <param name="darkness">How dark the screen beneath is, which the blocks are as large as, and which they keep from going black.</param>
/// <param name="stripBottom">Where the strip across the top of play ends, which is kept out of the blocks; asked only where it is kept out.</param>
/// <param name="look">How large the blocks are and how dark the screen goes, as the pause screen's data has it.</param>
internal sealed class PauseMosaic(ScreenMotion motion, ScreenDarkness darkness, Func<float> stripBottom, PauseMosaicData look)
{
    /// <summary>How many of the game's pixels the blocks the screen opens out of are at their largest, as it is darkest.</summary>
    private int LargestBlock => look.LargestBlock;

    /// <summary>How much of the screen the darkness takes away at its darkest where it opens out of blocks: it never goes black.</summary>
    private float BlocksDarkness => (float)look.BlocksDarkness;

    /// <summary>How covered the options laid over the pause screen are as they fade out for play: none to all (1).</summary>
    private float _optionsCovered;

    /// <summary>Whether the pause is being left from the options, which show no strip: it opens out of the blocks with the rest.</summary>
    private bool _leftFromOptions;

    /// <summary>The options laid over the pause screen are so covered as they fade out for play, or are not covered at all.</summary>
    /// <param name="covered">How covered: none to all (1).</param>
    internal void CoverOptions(float covered) => _optionsCovered = covered;

    /// <summary>The pause is left from the options, which are covered no longer: from here the strip across the top breaks into blocks with the rest.</summary>
    internal void LeaveFromOptions() => (_optionsCovered, _leftFromOptions) = (0, true);

    /// <summary>
    /// Shows the screen as the blocks it opens out of and closes into have it: as large as the screen is dark, or as the
    /// options laid over it are covered as they fade out for play; none where it fades, through black.
    /// </summary>
    /// <param name="blocks">Whether the screen moves, breaking into blocks, or fades.</param>
    internal void Show(bool blocks)
    {
        float top = blocks && !_leftFromOptions && _optionsCovered == 0 ? stripBottom() : 0;
        darkness.Strength = blocks ? BlocksDarkness : 1;
        darkness.SparedTop = top;
        float covered = Math.Max((float)darkness.Dark / darkness.Levels, _optionsCovered);
        motion.Mosaic(blocks ? 1 + (int)MathF.Round(covered * (LargestBlock - 1)) : 1, top);
    }

    /// <summary>The screen's darkness takes all away at its darkest again once the pause is done with.</summary>
    internal void Done() => (darkness.Strength, darkness.SparedTop) = (1, 0);
}
