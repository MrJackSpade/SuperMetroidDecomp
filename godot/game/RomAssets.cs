#if GODOT_ANDROID
using Engine.Content;
using Made = global::SuperMetroid.AssetExtraction.Engine.RebirthAssets;
using MadeProgress = global::SuperMetroid.AssetExtraction.Engine.RebirthAssetsProgress;

namespace Game;

/// <summary>
/// Makes this game's assets from the player's own ROM, on the device. A handheld has no computer beside it to make
/// them on, so the Android game carries the asset extractor and has it make them. This is the one place the game
/// touches the extractor, and it is built into the Android game alone.
/// </summary>
public sealed class RomAssets : ExtractorAssets
{
    /// <inheritdoc/>
    public override string Version => Made.Version;

    /// <inheritdoc/>
    public override void Make(string source, string folder, IProgress<MakingProgress> steps) => Made.Make(source, folder, new Told(new Bar(steps)));

    /// <summary>Hands the extractor's reports to the bar.</summary>
    private sealed class Told(Bar bar) : IProgress<MadeProgress>
    {
        /// <inheritdoc/>
        public void Report(MadeProgress value) => bar.Report(value.Doing, value.Read, value.ToRead, value.Part, value.Parts, value.Files);
    }
}
#endif
