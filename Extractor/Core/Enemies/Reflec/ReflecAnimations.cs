using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Enemies.Reflec.ReflecSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Reflec;

/// <summary>
/// A Reflec's animations, the lists of $A3:DB4C to $A3:DB96 (#5472): one picture for each way it faces, for good. The
/// cartridge has another list of the same picture for each of its four faces ($A3:DBA0 to $A3:DBBE), for when its health is
/// gone; nothing harms it, so none is ever shown, and they are not here.
/// </summary>
internal static partial class ReflecAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<ReflecSegment, EnemyFrameId, NoAnimationCue> Segments { get; } = new(
        new Dictionary<ReflecSegment, AnimationBeat<EnemyFrameId, NoAnimationCue>[]>
    {
        [P.FacingLeft] = [Show(EnemyFrameId.ReflecFacingLeft)],
        [P.FacingUpLeft] = [Show(EnemyFrameId.ReflecFacingUpLeft)],
        [P.FacingUp] = [Show(EnemyFrameId.ReflecFacingUp)],
        [P.FacingUpRight] = [Show(EnemyFrameId.ReflecFacingUpRight)],
        [P.FacingRight] = [Show(EnemyFrameId.ReflecFacingRight)],
        [P.FacingDownRight] = [Show(EnemyFrameId.ReflecFacingDownRight)],
        [P.FacingDown] = [Show(EnemyFrameId.ReflecFacingDown)],
        [P.FacingDownLeft] = [Show(EnemyFrameId.ReflecFacingDownLeft)],
    }, EveryMember.Of<ReflecSegment>());

    /// <summary>The animation that starts at <paramref name="segment"/>, which is that one picture, held.</summary>
    /// <param name="segment">Any of them.</param>
    internal static Animation<ReflecSegment> StartingWith(ReflecSegment segment) => new([Segments.Whole(segment)], AnimationEnd.Holds);

    /// <summary>Shows <paramref name="frame"/> for the 64 updates the cartridge's lists give each.</summary>
    /// <param name="frame">The picture of the way it faces.</param>
    private static AnimationBeat<EnemyFrameId, NoAnimationCue> Show(EnemyFrameId frame) => new AnimationBeat<EnemyFrameId, NoAnimationCue>.Frame(frame, 64);
}
