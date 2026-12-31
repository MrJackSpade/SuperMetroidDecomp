using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Enemies.Bang.BangSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Bang;

/// <summary>
/// The animations of a Bang's core, shell and electricity, the lists of $A3:B75E to $A3:BA3A (#5472). Each frame shows a
/// <see cref="EnemyFrameId"/> and each cue is a <see cref="BangCue"/>. The cartridge has another list of electricity, wider
/// about it ($A3:BA3C), that nothing of its code names; it is not here.
/// </summary>
internal static partial class BangAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<BangSegment, EnemyFrameId, BangCue> Segments { get; } = new(
        new Dictionary<BangSegment, AnimationBeat<EnemyFrameId, BangCue>[]>
    {
        [P.CoreIdling0] =
        [
            Show(EnemyFrameId.BangCoreSize0Bright, 32),
            Show(EnemyFrameId.BangCoreSize0Dim, 13),
            Show(EnemyFrameId.BangCoreSize0Dark, 16),
            Show(EnemyFrameId.BangCoreSize0Dim, 13),
        ],
        [P.CoreGrowing0] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangFlashSize0RimLit, 4),
            Show(EnemyFrameId.BangFlashSize0AllLit, 8),
            Show(EnemyFrameId.BangFlashSize0RimLit, 4),
            Show(EnemyFrameId.BangCoreSize1Bright, 2),
            Show(EnemyFrameId.BangCoreSize1Bright, 4),
            Show(EnemyFrameId.BangCoreSize1Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.CoreIdling1] =
        [
            Show(EnemyFrameId.BangCoreSize1Bright, 16),
            Show(EnemyFrameId.BangCoreSize1Dim, 8),
            Show(EnemyFrameId.BangCoreSize1Dark, 13),
            Show(EnemyFrameId.BangCoreSize1Dim, 8),
        ],
        [P.CoreGrowing1] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangFlashSize1RimLit, 4),
            Show(EnemyFrameId.BangFlashSize1AllLit, 8),
            Show(EnemyFrameId.BangFlashSize1RimLit, 4),
            Show(EnemyFrameId.BangCoreSize2Bright, 2),
            Show(EnemyFrameId.BangCoreSize2Bright, 4),
            Show(EnemyFrameId.BangCoreSize2Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.CoreIdling2] =
        [
            Show(EnemyFrameId.BangCoreSize2Bright, 12),
            Show(EnemyFrameId.BangCoreSize2Dim, 6),
            Show(EnemyFrameId.BangCoreSize2Dark, 4),
            Show(EnemyFrameId.BangCoreSize2Dim, 6),
        ],
        [P.CoreGrowing2] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangCoreSize2Bright, 4),
            Show(EnemyFrameId.BangCoreSize2Bright, 8),
            Show(EnemyFrameId.BangCoreSize2Bright, 4),
            Show(EnemyFrameId.BangCoreSize3Bright, 2),
            Show(EnemyFrameId.BangCoreSize3Bright, 4),
            Show(EnemyFrameId.BangCoreSize3Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.CoreIdling3] =
        [
            Show(EnemyFrameId.BangCoreSize3Bright, 8),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Dark, 2),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Bright, 8),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Dark, 2),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Bright, 8),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Dark, 2),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Bright, 8),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
            Show(EnemyFrameId.BangCoreSize3Dark, 2),
            Show(EnemyFrameId.BangCoreSize3Dim, 3),
        ],
        [P.CoreGrowing3] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangCoreGlowingSpot, 4),
            Show(EnemyFrameId.BangCoreGlowingWhite, 8),
            Show(EnemyFrameId.BangCoreGlowingSpot, 4),
            Show(EnemyFrameId.BangCoreGlowingPale, 2),
            Show(EnemyFrameId.BangCoreGlowingYellow, 4),
            Show(EnemyFrameId.BangCoreGlowingPale, 4),
            Show(EnemyFrameId.BangCoreSize4Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.CoreIdling4] =
        [
            Show(EnemyFrameId.BangCoreSize4Bright, 6),
            Show(EnemyFrameId.BangCoreSize4Dim, 2),
            Show(EnemyFrameId.BangCoreSize4Dark, 1),
            Show(EnemyFrameId.BangCoreSize4Dim, 2),
            Show(EnemyFrameId.BangCoreSize4Bright, 6),
            Show(EnemyFrameId.BangCoreSize4Dark, 1),
            Show(EnemyFrameId.BangCoreSize4Dim, 2),
            Show(EnemyFrameId.BangCoreSize4Bright, 6),
            Show(EnemyFrameId.BangCoreSize4Dim, 2),
            Show(EnemyFrameId.BangCoreSize4Dark, 1),
            Show(EnemyFrameId.BangCoreSize4Dim, 2),
        ],
        [P.CoreGrowing4] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangCoreGlowingYellow, 4),
            Show(EnemyFrameId.BangCoreGlowingPale, 8),
            Show(EnemyFrameId.BangCoreGlowingYellow, 4),
            Show(EnemyFrameId.BangCoreGlowingYellow, 2),
            Show(EnemyFrameId.BangCoreGlowingPale, 4),
            Show(EnemyFrameId.BangCoreGlowingYellow, 4),
            Show(EnemyFrameId.BangCoreGlowingPale, 16),
            Raise(BangCue.Grown),
        ],
        [P.ShellIdling0] =
        [
            Show(EnemyFrameId.BangShellSize0Bright, 32),
            Show(EnemyFrameId.BangShellSize0Dim, 13),
            Show(EnemyFrameId.BangShellSize0Dark, 16),
            Show(EnemyFrameId.BangShellSize0Dim, 13),
        ],
        [P.ShellGrowing0] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.PointAtOrigin, 4),
            Show(EnemyFrameId.PointAtOrigin, 8),
            Show(EnemyFrameId.PointAtOrigin, 4),
            Show(EnemyFrameId.BangShellSize1DrawnIn, 2),
            Show(EnemyFrameId.BangShellSize1Flattened, 4),
            Show(EnemyFrameId.BangShellSize1Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.ShellIdling1] =
        [
            Show(EnemyFrameId.BangShellSize1Bright, 16),
            Show(EnemyFrameId.BangShellSize1Dim, 8),
            Show(EnemyFrameId.BangShellSize1Dark, 13),
            Show(EnemyFrameId.BangShellSize1Dim, 8),
        ],
        [P.ShellGrowing1] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.PointAtOrigin, 4),
            Show(EnemyFrameId.PointAtOrigin, 8),
            Show(EnemyFrameId.PointAtOrigin, 4),
            Show(EnemyFrameId.BangShellSize2DrawnIn, 2),
            Show(EnemyFrameId.BangShellSize2Narrowed, 4),
            Show(EnemyFrameId.BangShellSize2Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.ShellIdling2] =
        [
            Show(EnemyFrameId.BangShellSize2Bright, 12),
            Show(EnemyFrameId.BangShellSize2Dim, 6),
            Show(EnemyFrameId.BangShellSize2Dark, 4),
            Show(EnemyFrameId.BangShellSize2Dim, 6),
        ],
        [P.ShellGrowing2] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangFlashSize2RimLit, 4),
            Show(EnemyFrameId.BangFlashSize2AllLit, 8),
            Show(EnemyFrameId.BangFlashSize2RimLit, 4),
            Show(EnemyFrameId.BangShellSize3DrawnIn, 2),
            Show(EnemyFrameId.BangShellSize3NearlyFull, 4),
            Show(EnemyFrameId.BangShellSize3Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.ShellIdling3] =
        [
            Show(EnemyFrameId.BangShellSize3Bright, 8),
            Show(EnemyFrameId.BangShellSize3Dim, 3),
            Show(EnemyFrameId.BangShellSize3Dark, 2),
            Show(EnemyFrameId.BangShellSize3Dim, 3),
            Show(EnemyFrameId.BangShellSize3FlattenedBright, 8),
            Show(EnemyFrameId.BangShellSize3FlattenedDim, 3),
            Show(EnemyFrameId.BangShellSize3FlattenedDark, 2),
            Show(EnemyFrameId.BangShellSize3FlattenedDim, 3),
            Show(EnemyFrameId.BangShellSize3Bright, 8),
            Show(EnemyFrameId.BangShellSize3Dim, 3),
            Show(EnemyFrameId.BangShellSize3Dark, 2),
            Show(EnemyFrameId.BangShellSize3Dim, 3),
            Show(EnemyFrameId.BangShellSize3NarrowedBright, 8),
            Show(EnemyFrameId.BangShellSize3NarrowedDim, 3),
            Show(EnemyFrameId.BangShellSize3NarrowedDark, 2),
            Show(EnemyFrameId.BangShellSize3NarrowedDim, 3),
        ],
        [P.ShellGrowing3] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangShellSize3Bright, 4),
            Show(EnemyFrameId.BangShellSize3Bright, 8),
            Show(EnemyFrameId.BangShellSize3Bright, 4),
            Show(EnemyFrameId.BangShellSize4DrawnIn, 2),
            Show(EnemyFrameId.BangShellSize4NearlyFull, 4),
            Show(EnemyFrameId.BangShellSize4Bright, 4),
            Show(EnemyFrameId.BangShellSize4Bright, 16),
            Raise(BangCue.Grown),
        ],
        [P.ShellIdling4] =
        [
            Show(EnemyFrameId.BangShellSize4Bright, 6),
            Show(EnemyFrameId.BangShellSize4Dim, 2),
            Show(EnemyFrameId.BangShellSize4Dark, 1),
            Show(EnemyFrameId.BangShellSize4Dim, 2),
            Show(EnemyFrameId.BangShellSize4FlattenedBright, 6),
            Show(EnemyFrameId.BangShellSize4Dark, 1),
            Show(EnemyFrameId.BangShellSize4Dim, 2),
            Show(EnemyFrameId.BangShellSize4NarrowedBright, 6),
            Show(EnemyFrameId.BangShellSize4NarrowedDim, 2),
            Show(EnemyFrameId.BangShellSize4NarrowedDark, 1),
            Show(EnemyFrameId.BangShellSize4NarrowedDim, 2),
        ],
        [P.ShellGrowing4] =
        [
            Raise(BangCue.SoundGrowth),
            Show(EnemyFrameId.BangShellSize4Bright, 4),
            Show(EnemyFrameId.BangShellSize4Bright, 8),
            Show(EnemyFrameId.BangShellSize4Bright, 4),
            Show(EnemyFrameId.BangShellQuartersApartBright, 2),
            Show(EnemyFrameId.BangShellQuartersApartDim, 4),
            Show(EnemyFrameId.BangShellQuartersApartDark, 4),
            Show(EnemyFrameId.PointAtOrigin, 16),
            Raise(BangCue.Grown),
        ],
        [P.NoElectricity] =
        [
            Show(EnemyFrameId.PointAtOrigin, 1),
        ],
        [P.Electricity] =
        [
            Show(EnemyFrameId.BangElectricityUpperLeftFirst, 2),
            Show(EnemyFrameId.BangElectricityUpperLeftSecond, 3),
            Show(EnemyFrameId.BangElectricityUpperLeftThird, 4),
            Show(EnemyFrameId.PointAtOrigin, 2),
            Show(EnemyFrameId.BangElectricityUpperRightFirst, 4),
            Show(EnemyFrameId.BangElectricityUpperRightSecond, 2),
            Show(EnemyFrameId.BangElectricityUpperRightThird, 3),
            Show(EnemyFrameId.BangElectricityAboveAndBelowFirst, 2),
            Show(EnemyFrameId.BangElectricityAboveAndBelowSecond, 4),
            Show(EnemyFrameId.BangElectricityAboveAndBelowThird, 3),
            Show(EnemyFrameId.PointAtOrigin, 10),
            Show(EnemyFrameId.BangElectricityLowerFirst, 3),
            Show(EnemyFrameId.BangElectricityLowerSecond, 2),
            Show(EnemyFrameId.BangElectricityLowerThird, 4),
        ],
    }, EveryMember.Of<BangSegment>());

    /// <summary>The animation that starts at each segment: idling and the electricity repeat, and growing rests on its last frame.</summary>
    internal static Dictionary<BangSegment, Animation<BangSegment>> StartingAt { get; } = new Dictionary<BangSegment, Animation<BangSegment>>
    {
        [P.CoreIdling0] = Animation<BangSegment>.Looping([Segments.Whole(P.CoreIdling0)]),
        [P.CoreGrowing0] = new([Segments.Whole(P.CoreGrowing0)], AnimationEnd.Holds),
        [P.CoreIdling1] = Animation<BangSegment>.Looping([Segments.Whole(P.CoreIdling1)]),
        [P.CoreGrowing1] = new([Segments.Whole(P.CoreGrowing1)], AnimationEnd.Holds),
        [P.CoreIdling2] = Animation<BangSegment>.Looping([Segments.Whole(P.CoreIdling2)]),
        [P.CoreGrowing2] = new([Segments.Whole(P.CoreGrowing2)], AnimationEnd.Holds),
        [P.CoreIdling3] = Animation<BangSegment>.Looping([Segments.Whole(P.CoreIdling3)]),
        [P.CoreGrowing3] = new([Segments.Whole(P.CoreGrowing3)], AnimationEnd.Holds),
        [P.CoreIdling4] = Animation<BangSegment>.Looping([Segments.Whole(P.CoreIdling4)]),
        [P.CoreGrowing4] = new([Segments.Whole(P.CoreGrowing4)], AnimationEnd.Holds),
        [P.ShellIdling0] = Animation<BangSegment>.Looping([Segments.Whole(P.ShellIdling0)]),
        [P.ShellGrowing0] = new([Segments.Whole(P.ShellGrowing0)], AnimationEnd.Holds),
        [P.ShellIdling1] = Animation<BangSegment>.Looping([Segments.Whole(P.ShellIdling1)]),
        [P.ShellGrowing1] = new([Segments.Whole(P.ShellGrowing1)], AnimationEnd.Holds),
        [P.ShellIdling2] = Animation<BangSegment>.Looping([Segments.Whole(P.ShellIdling2)]),
        [P.ShellGrowing2] = new([Segments.Whole(P.ShellGrowing2)], AnimationEnd.Holds),
        [P.ShellIdling3] = Animation<BangSegment>.Looping([Segments.Whole(P.ShellIdling3)]),
        [P.ShellGrowing3] = new([Segments.Whole(P.ShellGrowing3)], AnimationEnd.Holds),
        [P.ShellIdling4] = Animation<BangSegment>.Looping([Segments.Whole(P.ShellIdling4)]),
        [P.ShellGrowing4] = new([Segments.Whole(P.ShellGrowing4)], AnimationEnd.Holds),
        [P.NoElectricity] = new([Segments.Whole(P.NoElectricity)], AnimationEnd.Holds),
        [P.Electricity] = Animation<BangSegment>.Looping([Segments.Whole(P.Electricity)]),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">Any of them.</param>
    internal static Animation<BangSegment> StartingWith(BangSegment segment) => StartingAt[segment];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The part's picture at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, BangCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, BangCue>.Frame(frame, duration);

    /// <summary>Raises <paramref name="cue"/>.</summary>
    /// <param name="cue">That it grows, or that it has grown.</param>
    private static AnimationBeat<EnemyFrameId, BangCue> Raise(BangCue cue) => new AnimationBeat<EnemyFrameId, BangCue>.Event(cue);
}
