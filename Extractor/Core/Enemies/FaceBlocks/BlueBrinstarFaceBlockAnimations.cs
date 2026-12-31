using P = SuperMetroid.Core.Enemies.FaceBlocks.BlueBrinstarFaceBlockSegment;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.FaceBlocks;

/// <summary>
/// The Blue Brinstar face block's neutral and turning animations (#641). Each
/// frame shows a <see cref="EnemyFrameId"/> and no beat raises a cue for its owner.
/// </summary>
internal static partial class BlueBrinstarFaceBlockAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<BlueBrinstarFaceBlockSegment, EnemyFrameId, NoAnimationCue> Segments { get; } = new(
        new Dictionary<BlueBrinstarFaceBlockSegment, AnimationBeat<EnemyFrameId, NoAnimationCue>[]>
    {
        [P.SamusLeft] =
        [
            Show(EnemyFrameId.FaceBlockNeutral, 48),
            Show(EnemyFrameId.BlueBrinstarFaceBlockGlancingLeft, 16),
            Show(EnemyFrameId.BlueBrinstarFaceBlockLookingLeft, 16),
        ],
        [P.SamusRight] =
        [
            Show(EnemyFrameId.FaceBlockNeutral, 48),
            Show(EnemyFrameId.BlueBrinstarFaceBlockGlancingRight, 16),
            Show(EnemyFrameId.BlueBrinstarFaceBlockLookingRight, 16),
        ],
        [P.LookingAhead] = [Hold(EnemyFrameId.FaceBlockNeutral)],
    }, EveryMember.Of<BlueBrinstarFaceBlockSegment>());

    /// <summary>The animation that starts at each segment an owner can start or restart at.</summary>
    internal static Dictionary<BlueBrinstarFaceBlockSegment, Animation<BlueBrinstarFaceBlockSegment>> StartingAt { get; } = new Dictionary<BlueBrinstarFaceBlockSegment, Animation<BlueBrinstarFaceBlockSegment>>
    {
        [P.SamusLeft] = new([Segments.Whole(P.SamusLeft)], AnimationEnd.Holds),
        [P.SamusRight] = new([Segments.Whole(P.SamusRight)], AnimationEnd.Holds),
        [P.LookingAhead] = new([Segments.Whole(P.LookingAhead)], AnimationEnd.Holds),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">Turning to Samus on its left or right, or looking straight ahead.</param>
    internal static Animation<BlueBrinstarFaceBlockSegment> StartingWith(BlueBrinstarFaceBlockSegment segment) => StartingAt[segment];

    /// <summary>A still picture (#2275): <paramref name="frame"/>, held from the update it shows.</summary>
    /// <param name="frame">The face as it stays; it must be the segment's last beat.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue> Hold(EnemyFrameId frame) => new AnimationBeat<EnemyFrameId, NoAnimationCue>.HeldFrame(frame);

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">How far the face has turned at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, NoAnimationCue>.Frame(frame, duration);
}
