using P = SuperMetroid.Core.Enemies.MorphBallEye.MorphBallEyeSegment;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.MorphBallEye;

/// <summary>
/// The Morph Ball eye's eyelid and mount animations (#641), and the pose the open eye looks along as it tracks Samus
/// (#2070). Each frame shows a <see cref="EnemyFrameId"/> and no beat raises a cue for its owner.
/// </summary>
internal static partial class MorphBallEyeAnimations
{
    /// <summary>
    /// Every segment's beats. An opening ends on its half-open lid, held (#2376, #2439): the eye opens on the update the lid
    /// first shows, and its tracking takes over the picture on the next.
    /// </summary>
    internal static AnimationSegments<MorphBallEyeSegment, EnemyFrameId, NoAnimationCue> Segments { get; } = new(
        new Dictionary<MorphBallEyeSegment, AnimationBeat<EnemyFrameId, NoAnimationCue>[]>
    {
        [P.FacingRightDeactivating] = Deactivating(EnemyFrameId.MorphBallEyeFacingRightHalfOpen, EnemyFrameId.MorphBallEyeLookingLeft),
        [P.FacingRightClosed] =
        [
            Hold(EnemyFrameId.MorphBallEyeFacingRightClosed),
        ],
        [P.FacingLeftDeactivating] = Deactivating(EnemyFrameId.MorphBallEyeFacingLeftHalfOpen, EnemyFrameId.MorphBallEyeLookingRight),
        [P.FacingLeftClosed] =
        [
            Hold(EnemyFrameId.MorphBallEyeFacingLeftClosed),
        ],
        [P.FacingRightActivating] = Activating(EnemyFrameId.MorphBallEyeFacingRightClosed, EnemyFrameId.MorphBallEyeFacingRightHalfOpen),
        [P.FacingLeftActivating] = Activating(EnemyFrameId.MorphBallEyeFacingLeftClosed, EnemyFrameId.MorphBallEyeFacingLeftHalfOpen),
        [P.MountFacingRight] =
        [
            Hold(EnemyFrameId.MorphEyeMountRight),
        ],
        [P.MountFacingDown] =
        [
            Hold(EnemyFrameId.MorphEyeMountDown),
        ],
        [P.MountFacingLeft] =
        [
            Hold(EnemyFrameId.MorphEyeMountLeft),
        ],
        [P.MountFacingUp] =
        [
            Hold(EnemyFrameId.MorphEyeMountUp),
        ],
    }, EveryMember.Of<MorphBallEyeSegment>());

    /// <summary>The animation that starts at each segment an owner can start or restart at.</summary>
    internal static Dictionary<MorphBallEyeSegment, Animation<MorphBallEyeSegment>> StartingAt { get; } = new Dictionary<MorphBallEyeSegment, Animation<MorphBallEyeSegment>>
    {
        [P.FacingRightDeactivating] = new([Segments.Whole(P.FacingRightDeactivating), Segments.Whole(P.FacingRightClosed)], AnimationEnd.Holds),
        [P.FacingRightClosed] = new([Segments.Whole(P.FacingRightClosed)], AnimationEnd.Holds),
        [P.FacingLeftDeactivating] = new([Segments.Whole(P.FacingLeftDeactivating), Segments.Whole(P.FacingLeftClosed)], AnimationEnd.Holds),
        [P.FacingLeftClosed] = new([Segments.Whole(P.FacingLeftClosed)], AnimationEnd.Holds),
        [P.FacingRightActivating] = new([Segments.Whole(P.FacingRightActivating)], AnimationEnd.Holds),
        [P.FacingLeftActivating] = new([Segments.Whole(P.FacingLeftActivating)], AnimationEnd.Holds),
        [P.MountFacingRight] = new([Segments.Whole(P.MountFacingRight)], AnimationEnd.Holds),
        [P.MountFacingDown] = new([Segments.Whole(P.MountFacingDown)], AnimationEnd.Holds),
        [P.MountFacingLeft] = new([Segments.Whole(P.MountFacingLeft)], AnimationEnd.Holds),
        [P.MountFacingUp] = new([Segments.Whole(P.MountFacingUp)], AnimationEnd.Holds),
    };

    /// <summary>
    /// The pose the open eye looks along for each sixteenth of the turn its angle to Samus lies in (#2070), the arcs
    /// following one another clockwise from straight up, as the eye's angle counts: fourteen poses, the two nearest
    /// straight up and straight down each looking a little to one side of it, and the eye keeps looking a little to the
    /// right through the arc after up's and a little to the left through the arc before it.
    /// </summary>
    internal static TurnArcs<EnemyFrameId> AimFrames { get; } = new(TrigonometryAngle.Zero,
        EnemyFrameId.MorphBallEyeLookingUpUpRight, EnemyFrameId.MorphBallEyeLookingUpUpRight, EnemyFrameId.MorphBallEyeLookingUpRight,
        EnemyFrameId.MorphBallEyeLookingRightUpRight, EnemyFrameId.MorphBallEyeLookingRight, EnemyFrameId.MorphBallEyeLookingRightDownRight,
        EnemyFrameId.MorphBallEyeLookingDownRight, EnemyFrameId.MorphBallEyeLookingDownDownRight, EnemyFrameId.MorphBallEyeLookingDownDownLeft,
        EnemyFrameId.MorphBallEyeLookingDownLeft, EnemyFrameId.MorphBallEyeLookingLeftDownLeft, EnemyFrameId.MorphBallEyeLookingLeft,
        EnemyFrameId.MorphBallEyeLookingLeftUpLeft, EnemyFrameId.MorphBallEyeLookingUpLeft, EnemyFrameId.MorphBallEyeLookingUpUpLeft,
        EnemyFrameId.MorphBallEyeLookingUpUpLeft);

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">The eye shut, opening or closing, or the mount on one side of it.</param>
    internal static Animation<MorphBallEyeSegment> StartingWith(MorphBallEyeSegment segment) => StartingAt[segment];

    /// <summary>The eye closing over a facing's lid poses, <paramref name="halfOpen"/>, <paramref name="ballEyeLooking"/>.</summary>
    /// <param name="halfOpen">The lid half down, for 8 updates first and for the last 5.</param>
    /// <param name="ballEyeLooking">The eye open and looking the other way, for 48 updates between.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue>[] Deactivating(EnemyFrameId halfOpen, EnemyFrameId ballEyeLooking) =>
    [
        Show(halfOpen, 8),
        Show(ballEyeLooking, 48),
        Show(halfOpen, 5),
    ];

    /// <summary>The eye opening over a facing's lid poses, <paramref name="closed"/>, <paramref name="halfOpen"/>.</summary>
    /// <param name="closed">The lid down, for the first 32 updates.</param>
    /// <param name="halfOpen">The lid half up, held until the eye's tracking picks its picture.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue>[] Activating(EnemyFrameId closed, EnemyFrameId halfOpen) =>
    [
        Show(closed, 32),
        Hold(halfOpen),
    ];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The lid, or the eye looking, at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, NoAnimationCue>.Frame(frame, duration);

    /// <summary>Shows <paramref name="frame"/> for good (#2337): a still picture rests on it until its owner plays another.</summary>
    /// <param name="frame">A lid or a mount; it must be the segment's last beat.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue> Hold(EnemyFrameId frame) => new AnimationBeat<EnemyFrameId, NoAnimationCue>.HeldFrame(frame);
}
