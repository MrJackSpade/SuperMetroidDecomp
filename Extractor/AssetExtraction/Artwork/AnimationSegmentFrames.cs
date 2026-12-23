using SuperMetroid.Core;
using SuperMetroid.Core.Animation;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// The frames a typed animation can show (#1600): the extractor composes a sheet of every frame a spawned object's
/// animation reaches, which are the frames of every phase it plays.
/// </summary>
internal static partial class AnimationSegmentFrames
{
    /// <summary>The frames of one family's animations, paused or not.</summary>
    /// <typeparam name="TSegment">What names one of the family's runs of beats.</typeparam>
    /// <typeparam name="TFrame">What names a frame the animations show.</typeparam>
    /// <typeparam name="TEvent">The events the animations' owner reacts to, which are passed over here.</typeparam>
    /// <typeparam name="TBeat">The family's beats; one that shows no frame adds none.</typeparam>
    /// <typeparam name="TShown">What a play of the animations comes to, which is not read here.</typeparam>
    /// <param name="segments">The family's segments, which hold the beats its animations name.</param>
    extension<TSegment, TFrame, TEvent, TBeat, TShown>(AnimationSegmentPlay<TSegment, TFrame, TEvent, TBeat, TShown> segments)
        where TSegment : struct
        where TFrame : struct
        where TEvent : notnull
        where TBeat : class, IAnimationBeat<TFrame, TEvent>
        where TShown : class
    {
        /// <summary>
        /// Every frame <paramref name="animation"/> can show, each once: the frames, held ones included, of each phase's run
        /// of beats.
        /// </summary>
        /// <param name="animation">The animation, whose phases each play a run of one segment's beats.</param>
        internal IEnumerable<TFrame> FramesOf(Animation<TSegment> animation) =>
            Ensure.NotNull(animation).Phases
                .SelectMany(phase => segments.Beats(phase.Segment).Skip(phase.FirstBeat).Take(phase.BeatCount))
                .Select(beat => beat.ShownFrame)
                .OfType<TFrame>()
                .Distinct();
    }
}
