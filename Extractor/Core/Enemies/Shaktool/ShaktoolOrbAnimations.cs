using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Enemies.Shaktool.ShaktoolOrbSegment;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.Core.Enemies.Shaktool;

/// <summary>
/// The animations of the three orbs of Shaktool's attack, the lists of $86:BD68, $86:BD78 and $86:BD8C (#5472). Each frame
/// shows a <see cref="EnemyProjectileFrameId"/>.
/// </summary>
internal static partial class ShaktoolOrbAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static UnpausedAnimationSegments<ShaktoolOrbSegment, EnemyProjectileFrameId, ShaktoolOrbCue> Segments { get; } = new(
        new Dictionary<ShaktoolOrbSegment, AnimationBeat<EnemyProjectileFrameId, ShaktoolOrbCue>.Unpaused[]>
    {
        [P.Lead] =
        [
            Show(EnemyProjectileFrameId.ShaktoolOrbSmall, 4),
            Show(EnemyProjectileFrameId.ShaktoolOrbMedium, 4),
        ],
        [P.LeadFull] = [Show(EnemyProjectileFrameId.ShaktoolOrbLarge, 119)],
        [P.Middle] =
        [
            Show(EnemyProjectileFrameId.ShaktoolOrbSmall, 6),
            SetOff,
            Show(EnemyProjectileFrameId.ShaktoolOrbSmall, 4),
        ],
        [P.MiddleFull] = [Show(EnemyProjectileFrameId.ShaktoolOrbMedium, 119)],
        [P.Last] =
        [
            Show(EnemyProjectileFrameId.ShaktoolOrbSmall, 10),
            SetOff,
        ],
        [P.LastFull] = [Show(EnemyProjectileFrameId.ShaktoolOrbSmall, 119)],
    }, EveryMember.Of<ShaktoolOrbSegment>());

    /// <summary>The animation that starts at each segment an orb is fired in.</summary>
    internal static IReadOnlyDictionary<ShaktoolOrbSegment, Animation<ShaktoolOrbSegment>> StartingAt { get; } = new Dictionary<ShaktoolOrbSegment, Animation<ShaktoolOrbSegment>>
    {
        [P.Lead] = Animation<ShaktoolOrbSegment>.LeadingInto([Segments.Whole(P.Lead)], [Segments.Whole(P.LeadFull)]),
        [P.Middle] = Animation<ShaktoolOrbSegment>.LeadingInto([Segments.Whole(P.Middle)], [Segments.Whole(P.MiddleFull)]),
        [P.Last] = Animation<ShaktoolOrbSegment>.LeadingInto([Segments.Whole(P.Last)], [Segments.Whole(P.LastFull)]),
    };

    /// <summary>The orb's setting off.</summary>
    private static AnimationBeat<EnemyProjectileFrameId, ShaktoolOrbCue>.Unpaused SetOff =>
        new AnimationBeat<EnemyProjectileFrameId, ShaktoolOrbCue>.Event(ShaktoolOrbCue.SetOff);

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The orb at one of its sizes.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyProjectileFrameId, ShaktoolOrbCue>.Unpaused Show(EnemyProjectileFrameId frame, int duration) =>
        new AnimationBeat<EnemyProjectileFrameId, ShaktoolOrbCue>.Frame(frame, duration);
}
