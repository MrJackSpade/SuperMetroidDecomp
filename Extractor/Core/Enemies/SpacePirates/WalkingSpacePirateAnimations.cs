using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Enemies.SpacePirates.WalkingSpacePirateSegment;
using SuperMetroid.Core.Enemies.Artwork;
using Beats = SuperMetroid.Core.Animation.AnimationBeats<SuperMetroid.Core.Enemies.Artwork.EnemyFrameId, SuperMetroid.Core.Enemies.SpacePirates.WalkingSpacePirateCue>;

namespace SuperMetroid.Core.Enemies.SpacePirates;

/// <summary>
/// The walking Space Pirates' walk, look, flinch and laser animations (#641). Each
/// frame shows a <see cref="EnemyFrameId"/> and each cue is a <see cref="WalkingSpacePirateCue"/> with the values it acts on.
/// </summary>
internal static partial class WalkingSpacePirateAnimations
{
    /// <summary>The updates each of the walking pirate's striding poses shows for.</summary>
    private const int StridePoseUpdates = 10;

    /// <summary>The walking pirate's segments facing left.</summary>
    private static FacedSegments LeftSegments { get; } = new(P.FlinchFacingLeft, P.WalkingLeft, P.WalkingLeftStride, P.FireLasersLeft, P.LookingFacingLeft);

    /// <summary>The walking pirate's segments facing right.</summary>
    private static FacedSegments RightSegments { get; } = new(P.FlinchFacingRight, P.WalkingRight, P.WalkingRightStride, P.FireLasersRight, P.LookingFacingRight);

    /// <summary>Every segment's beats, each written once over a side (#2557).</summary>
    internal static AnimationSegments<WalkingSpacePirateSegment, EnemyFrameId, WalkingSpacePirateCue> Segments { get; } = new(
        FacedBeats(WalkingSpacePirateSide.Left, LeftSegments).Concat(FacedBeats(WalkingSpacePirateSide.Right, RightSegments)).ToDictionary(), EveryMember.Of<WalkingSpacePirateSegment>());

    /// <summary>
    /// The animation that starts at each segment an owner can start or restart at: a flinch walks on the way the pirate faces,
    /// and its lasers and its look turn it to walk the other way.
    /// </summary>
    internal static Dictionary<WalkingSpacePirateSegment, Animation<WalkingSpacePirateSegment>> StartingAt { get; } =
        FacedStarts(LeftSegments, RightSegments).Concat(FacedStarts(RightSegments, LeftSegments)).ToDictionary();

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">Flinching, walking, firing or looking, facing one way; a stride only follows a walk.</param>
    internal static Animation<WalkingSpacePirateSegment> StartingWith(WalkingSpacePirateSegment segment) => StartingAt[segment];

    /// <summary>The segments a walking pirate plays facing one way.</summary>
    /// <param name="Flinch">Its answer to being hurt, for 16 updates.</param>
    /// <param name="Walking">The entry to its walk, a cue alone.</param>
    /// <param name="WalkingStride">The stride that repeats after it.</param>
    /// <param name="FireLasers">Three lasers fired, each lower than the last.</param>
    /// <param name="Looking">Its look to both sides before it turns round.</param>
    private sealed partial record FacedSegments(P Flinch, P Walking, P WalkingStride, P FireLasers, P Looking);

    /// <summary>The beats of <paramref name="segments"/>, the pirate facing as <paramref name="side"/> does.</summary>
    /// <param name="side">The pictures of the way it faces, and the way its walk and its lasers go.</param>
    /// <param name="segments">The names the beats are listed under.</param>
    private static Dictionary<P, AnimationBeat<EnemyFrameId, WalkingSpacePirateCue>[]> FacedBeats(WalkingSpacePirateSide side, FacedSegments segments) => new()
    {
        [segments.Flinch] =
        [
            Cue(new WalkingSpacePirateCue.Begin(WalkingSpacePirateAction.StandingStill)),
            Show(side.Flinch, 16),
        ],
        [segments.Walking] =
        [
            Cue(new WalkingSpacePirateCue.BeginHeading(WalkingSpacePirateAction.Walking, side.Facing)),
        ],
        [segments.WalkingStride] = Beats.Steady(StridePoseUpdates, side.Striding),
        [segments.FireLasers] =
        [
            Cue(new WalkingSpacePirateCue.Begin(WalkingSpacePirateAction.StandingStill)),
            Show(side.Standing, 24),
            Show(side.ClawsLifting, 8),
            Show(side.ClawsForward, 8),
            Show(side.ClawsRaised, 8),
            Cue(new WalkingSpacePirateCue.FireLaser(side.Facing, LaserHeight: 8)),
            Show(side.ClawsRaisedLeaning, 8),
            Cue(new WalkingSpacePirateCue.FireLaser(side.Facing, LaserHeight: 2)),
            Show(side.Firing, 24),
            Cue(new WalkingSpacePirateCue.FireLaser(side.Facing, LaserHeight: -8)),
            Show(side.ClawsRaisedLeaning, 8),
            Show(side.ClawsRaised, 8),
            Show(side.ClawsForward, 8),
            Show(side.ClawsLifting, 8),
            Cue(new WalkingSpacePirateCue.Signal()),
        ],
        [segments.Looking] =
        [
            Cue(new WalkingSpacePirateCue.Begin(WalkingSpacePirateAction.StandingStill)),
            Show(side.LookingAtViewer, 32),
            Show(side.Standing, 10),
            Show(side.LookingAway, 32),
            Show(side.Standing, 10),
            Show(side.LookingAtViewer, 32),
            Show(EnemyFrameId.WalkingPirateFacingViewer, 8),
        ],
    };

    /// <summary>
    /// The animations a pirate facing one way starts at its <paramref name="segments"/>: it walks on its own way after a
    /// flinch, and the <paramref name="opposite"/> way after its lasers or its look.
    /// </summary>
    /// <param name="segments">The facing's own, which the animations start at.</param>
    /// <param name="opposite">The other facing's, of which only the walk is used.</param>
    private static Dictionary<P, Animation<P>> FacedStarts(FacedSegments segments, FacedSegments opposite) => new()
    {
        [segments.Flinch] = Walk([segments.Flinch], segments.Walking, segments.WalkingStride),
        [segments.Walking] = Walk([], segments.Walking, segments.WalkingStride),
        [segments.FireLasers] = Walk([segments.FireLasers, segments.Looking], opposite.Walking, opposite.WalkingStride),
        [segments.Looking] = Walk([segments.Looking], opposite.Walking, opposite.WalkingStride),
    };

    /// <summary>
    /// Plays each of <paramref name="before"/> whole, then a walk (#2276, #2414): its heading cue <paramref name="heading"/> once
    /// and its stride <paramref name="stride"/> for good.
    /// </summary>
    /// <param name="before">What it does first, in order; empty to walk at once.</param>
    /// <param name="heading">The segment whose cue sets it walking its way.</param>
    /// <param name="stride">The segment that repeats.</param>
    private static Animation<P> Walk(IReadOnlyList<P> before, P heading, P stride) =>
        Animation<P>.LeadingInto([.. before.Select(Segments.Whole), Segments.Whole(heading)], [Segments.Whole(stride)]);

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The pirate's pose at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, WalkingSpacePirateCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, WalkingSpacePirateCue>.Frame(frame, duration);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    /// <param name="cue">What the beat does as it passes: begin standing or walking, fire a laser, or signal the firing done.</param>
    private static AnimationBeat<EnemyFrameId, WalkingSpacePirateCue> Cue(WalkingSpacePirateCue cue) => new AnimationBeat<EnemyFrameId, WalkingSpacePirateCue>.Event(cue);
}
