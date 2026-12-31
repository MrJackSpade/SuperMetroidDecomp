using SuperMetroid.Core.Animation;
using K = SuperMetroid.Core.Enemies.Stoke.StokeCueKind;
using P = SuperMetroid.Core.Enemies.Stoke.StokeSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Stoke;

/// <summary>
/// Stoke's walking and spitting animations, the lists of $A2:8932 to $A2:897C (#5472). Each frame shows a
/// <see cref="EnemyFrameId"/> and each cue is a <see cref="StokeCue"/>.
/// </summary>
internal static partial class StokeAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<StokeSegment, EnemyFrameId, StokeCue> Segments { get; } = new(
        new Dictionary<StokeSegment, AnimationBeat<EnemyFrameId, StokeCue>[]>
    {
        [P.WalkingLeft] =
        [
            Cue(new(K.Walk, HorizontalDirection.Left)),
        ],
        [P.SteppingLeft] =
        [
            Show(EnemyFrameId.StokeWalkingLeftLegsSpread, 8),
            Show(EnemyFrameId.StokeWalkingLeftLegsStraight, 16),
            Show(EnemyFrameId.StokeWalkingLeftLegsPassing, 8),
            Show(EnemyFrameId.StokeWalkingLeftLegReaching, 8),
        ],
        [P.AttackingLeft] =
        [
            Show(EnemyFrameId.StokeWalkingLeftLegsPassing, 16),
            Cue(new(K.SpitFireball, HorizontalDirection.Left)),
            Show(EnemyFrameId.StokeSpittingLeft, 16),
        ],
        [P.WalkingRight] =
        [
            Cue(new(K.Walk, HorizontalDirection.Right)),
        ],
        [P.SteppingRight] =
        [
            Show(EnemyFrameId.StokeWalkingRightLegsSpread, 8),
            Show(EnemyFrameId.StokeWalkingRightLegsStraight, 16),
            Show(EnemyFrameId.StokeWalkingRightLegsPassing, 8),
            Show(EnemyFrameId.StokeWalkingRightLegReaching, 8),
        ],
        [P.AttackingRight] =
        [
            Show(EnemyFrameId.StokeWalkingRightLegsPassing, 16),
            Cue(new(K.SpitFireball, HorizontalDirection.Right)),
            Show(EnemyFrameId.StokeSpittingRight, 16),
        ],
    }, EveryMember.Of<StokeSegment>());

    /// <summary>
    /// The animation that starts at each segment an owner can start or restart at: a walk's entry cue once, then its poses
    /// looping; an attack, and then the walk the same way from its entry cue.
    /// </summary>
    internal static Dictionary<StokeSegment, Animation<StokeSegment>> StartingAt { get; } = new Dictionary<StokeSegment, Animation<StokeSegment>>
    {
        [P.WalkingLeft] = Animation<StokeSegment>.LeadingInto([Segments.Whole(P.WalkingLeft)], [Segments.Whole(P.SteppingLeft)]),
        [P.AttackingLeft] = Animation<StokeSegment>.LeadingInto([Segments.Whole(P.AttackingLeft), Segments.Whole(P.WalkingLeft)], [Segments.Whole(P.SteppingLeft)]),
        [P.WalkingRight] = Animation<StokeSegment>.LeadingInto([Segments.Whole(P.WalkingRight)], [Segments.Whole(P.SteppingRight)]),
        [P.AttackingRight] = Animation<StokeSegment>.LeadingInto([Segments.Whole(P.AttackingRight), Segments.Whole(P.WalkingRight)], [Segments.Whole(P.SteppingRight)]),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">Walking or attacking either way; the loops of poses only follow them.</param>
    internal static Animation<StokeSegment> StartingWith(StokeSegment segment) => StartingAt[segment];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">Its pose at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, StokeCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, StokeCue>.Frame(frame, duration);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    /// <param name="cue">The way it is to walk from here on, or the way it spits.</param>
    private static AnimationBeat<EnemyFrameId, StokeCue> Cue(StokeCue cue) => new AnimationBeat<EnemyFrameId, StokeCue>.Event(cue);
}
