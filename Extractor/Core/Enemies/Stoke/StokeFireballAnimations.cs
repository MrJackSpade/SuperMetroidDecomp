using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Enemies.Stoke.StokeFireballSegment;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.Core.Enemies.Stoke;

/// <summary>
/// The animation of a Stoke's fireball, the list of $86:DB0C (#5472). Each frame shows a <see cref="EnemyProjectileFrameId"/>.
/// </summary>
internal static partial class StokeFireballAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static UnpausedAnimationSegments<StokeFireballSegment, EnemyProjectileFrameId, EnemyProjectileCommonCue> Segments { get; } = new(
        new Dictionary<StokeFireballSegment, AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Unpaused[]>
    {
        [P.Flying] =
        [
            Show(EnemyProjectileFrameId.StokeFireballRaysStraight, 16),
            Show(EnemyProjectileFrameId.StokeFireballRaysSlanted, 16),
        ],
    }, EveryMember.Of<StokeFireballSegment>());

    /// <summary>The animation that starts at each segment an owner can start or restart at.</summary>
    internal static IReadOnlyDictionary<StokeFireballSegment, Animation<StokeFireballSegment>> StartingAt { get; } = new Dictionary<StokeFireballSegment, Animation<StokeFireballSegment>>
    {
        [P.Flying] = Animation<StokeFireballSegment>.Looping([Segments.Whole(P.Flying)]),
    };

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The fireball with its rays one way or the other.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Unpaused Show(EnemyProjectileFrameId frame, int duration) => new AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Frame(frame, duration);
}
