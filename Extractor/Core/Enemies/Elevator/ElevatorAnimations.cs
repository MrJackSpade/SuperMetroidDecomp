using P = SuperMetroid.Core.Enemies.Elevator.ElevatorSegment;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Elevator;

/// <summary>
/// The elevator's two-frame animation loop as a typed animation (#641). Each
/// frame shows a <see cref="EnemyFrameId"/> and no beat raises a cue for its owner.
/// </summary>
internal static partial class ElevatorAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<ElevatorSegment, EnemyFrameId, NoAnimationCue> Segments { get; } = new(
        new Dictionary<ElevatorSegment, AnimationBeat<EnemyFrameId, NoAnimationCue>[]>
    {
        [P.Idle] =
        [
            Show(EnemyFrameId.ElevatorPadUnlit, 2),
            Show(EnemyFrameId.ElevatorPadLit, 2),
        ],
    }, EveryMember.Of<ElevatorSegment>());

    /// <summary>The animation that starts at each segment an owner can start or restart at.</summary>
    internal static Dictionary<ElevatorSegment, Animation<ElevatorSegment>> StartingAt { get; } = new Dictionary<ElevatorSegment, Animation<ElevatorSegment>>
    {
        [P.Idle] = Animation<ElevatorSegment>.Looping([Segments.Whole(P.Idle)]),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">Only <c>Idle</c>: the platform looks the same riding and waiting.</param>
    internal static Animation<ElevatorSegment> StartingWith(ElevatorSegment segment) => StartingAt[segment];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The platform at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, NoAnimationCue>.Frame(frame, duration);
}
