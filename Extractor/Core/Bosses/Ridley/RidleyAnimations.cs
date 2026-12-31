using SuperMetroid.Core.Animation;
using F = SuperMetroid.Core.Enemies.Artwork.EnemyFrameId;
using K = SuperMetroid.Core.Bosses.Ridley.RidleyBodyCueKind;
using P = SuperMetroid.Core.Bosses.Ridley.RidleyBodySegment;

namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>Ridley's typed body animations (#641, #1600), shared by Ceres and Lower Norfair.</summary>
internal static partial class RidleyAnimations
{
    /// <summary>How long the standing pose lasts before the animation rests.</summary>
    private const int StandingDuration = 12;
    /// <summary>The lunge's full leg extension.</summary>
    private const int LungeExtendedDuration = 80;
    /// <summary>The opening roar's open-mouth hold.</summary>
    private const int OpeningRoarDuration = 96;
    /// <summary>The death roar's open-mouth hold.</summary>
    private const int DeathRoarDuration = 16;
    /// <summary>The pause between the two fireball bursts.</summary>
    private const int BurstPauseDuration = 32;
    /// <summary>The open-mouth hold after a fireball burst.</summary>
    private const int BurstTailDuration = 48;
    /// <summary>The open-mouth hold after each fireball of a burst but its last.</summary>
    private const int FireballShotDuration = 5;
    /// <summary>Each lift-off pose after the jump.</summary>
    private const int LiftoffPoseDuration = 17;

    /// <summary>Every body segment's beats; each rests after its last, but the fireballing segments, which run on into their ends.</summary>
    internal static AnimationSegments<RidleyBodySegment, F, RidleyBodyCue> Segments { get; } = new(
        new Dictionary<RidleyBodySegment, AnimationBeat<F, RidleyBodyCue>[]>
    {
        [P.StandingFacingLeft] = [Show(F.RidleyBodyLeft, StandingDuration)],
        [P.StandingFacingRight] = [Show(F.RidleyBodyRight, StandingDuration)],
        [P.CeresLungeFacingLeft] = [.. Lunge(Side.Left, LungeExtendedDuration), .. Settle(Side.Left)],
        [P.CeresLungeFacingRight] = [.. Lunge(Side.Right, LungeExtendedDuration), .. Settle(Side.Right)],
        [P.RetrieveBabyMetroidFacingLeft] = [.. Lunge(Side.Left, 1)],
        [P.RetrieveBabyMetroidFacingRight] = [.. Lunge(Side.Right, 1)],
        [P.OpeningRoarFacingLeft] = OpeningRoarBeats(Side.Left),
        [P.OpeningRoarFacingRight] = OpeningRoarBeats(Side.Right),
        [P.DeathRoarFacingLeft] = DeathRoarBeats(Side.Left),
        [P.DeathRoarFacingRight] = DeathRoarBeats(Side.Right),
        [P.TurnFromLeftToRight] = Turn(F.RidleyBodyLeft, HorizontalDirection.Right, F.RidleyBodyRight),
        [P.TurnFromRightToLeft] = Turn(F.RidleyBodyRight, HorizontalDirection.Left, F.RidleyBodyLeft),
        [P.FireballingFacingLeft] = FireballingBeats(Side.Left, [Cue(K.AimFireball)]),
        [P.FireballingEndFacingLeft] = [Cue(K.StopRoaring), Show(F.RidleyBodyLeft, 1)],
        [P.FireballingFacingRight] = FireballingBeats(Side.Right, []),
        [P.FireballingEndFacingRight] = [Cue(K.StopRoaring), Show(F.RidleyBodyRight, 1)],
        [P.TransitionToFlyingFacingLeft] = TransitionToFlyingBeats(Side.Left, new(1, -12), new(-4, -8)),
        [P.TransitionToFlyingFacingRight] = TransitionToFlyingBeats(Side.Right, new(-1, -12), new(4, -8)),
    }, EveryMember.Of<RidleyBodySegment>());

    /// <summary>The standing pose, which his owner starts as he is placed.</summary>
    internal static RidleyFacedAnimation Standing { get; } = new(P.StandingFacingLeft, P.StandingFacingRight);
    /// <summary>Ceres Ridley's lunge.</summary>
    internal static RidleyFacedAnimation CeresLunge { get; } = new(P.CeresLungeFacingLeft, P.CeresLungeFacingRight);
    /// <summary>Ceres Ridley reaching for the Baby Metroid.</summary>
    internal static RidleyFacedAnimation RetrieveBabyMetroid { get; } = new(P.RetrieveBabyMetroidFacingLeft, P.RetrieveBabyMetroidFacingRight);
    /// <summary>The opening roar.</summary>
    internal static RidleyFacedAnimation OpeningRoar { get; } = new(P.OpeningRoarFacingLeft, P.OpeningRoarFacingRight);
    /// <summary>The death roar.</summary>
    internal static RidleyFacedAnimation DeathRoar { get; } = new(P.DeathRoarFacingLeft, P.DeathRoarFacingRight);
    /// <summary>Two fireball bursts, each running on into its end.</summary>
    internal static RidleyFacedAnimation Fireballing { get; } = new(P.FireballingFacingLeft, P.FireballingFacingRight);
    /// <summary>The fireballing tail that closes the mouth, where Ceres Ridley cuts his fireballing short.</summary>
    internal static RidleyFacedAnimation FireballingEnd { get; } = new(P.FireballingEndFacingLeft, P.FireballingEndFacingRight);
    /// <summary>Taking off.</summary>
    internal static RidleyFacedAnimation TransitionToFlying { get; } = new(P.TransitionToFlyingFacingLeft, P.TransitionToFlyingFacingRight);

    /// <summary>
    /// The animation that starts at each segment: its segment played once, then a rest on its last frame; a fireballing segment
    /// runs on into its end, authored next, which rests.
    /// </summary>
    internal static Dictionary<RidleyBodySegment, Animation<RidleyBodySegment>> StartingAt { get; } = Segments.StartsEnding(new Dictionary<RidleyBodySegment, Animation<RidleyBodySegment>>
    {
        [P.FireballingFacingLeft] = new([Segments.Whole(P.FireballingFacingLeft), Segments.Whole(P.FireballingEndFacingLeft)], AnimationEnd.Holds),
        [P.FireballingFacingRight] = new([Segments.Whole(P.FireballingFacingRight), Segments.Whole(P.FireballingEndFacingRight)], AnimationEnd.Holds),
    }, AnimationEnd.Holds,
        P.StandingFacingLeft, P.StandingFacingRight, P.CeresLungeFacingLeft, P.CeresLungeFacingRight,
        P.RetrieveBabyMetroidFacingLeft, P.RetrieveBabyMetroidFacingRight, P.OpeningRoarFacingLeft,
        P.OpeningRoarFacingRight, P.DeathRoarFacingLeft, P.DeathRoarFacingRight, P.TurnFromLeftToRight,
        P.TurnFromRightToLeft, P.FireballingEndFacingLeft, P.FireballingEndFacingRight, P.TransitionToFlyingFacingLeft,
        P.TransitionToFlyingFacingRight);

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">What his body starts doing, facing one way.</param>
    internal static Animation<RidleyBodySegment> StartingWith(RidleyBodySegment segment) => StartingAt[segment];

    /// <summary>The poses of one facing.</summary>
    /// <param name="Standing">Mouth shut and legs drawn in.</param>
    /// <param name="MouthHalfOpen">The mouth on its way open or shut.</param>
    /// <param name="MouthOpen">The mouth wide, as he roars and spits.</param>
    /// <param name="LegsHalfExtended">The legs on their way out or in.</param>
    /// <param name="LegsExtended">The legs at full stretch, as he lunges or springs.</param>
    private readonly partial record struct Side(F Standing, F MouthHalfOpen, F MouthOpen, F LegsHalfExtended, F LegsExtended)
    {
        /// <summary>The left-facing poses.</summary>
        internal static Side Left { get; } = new(F.RidleyBodyLeft, F.RidleyBodyLeftMouthHalfOpen, F.RidleyBodyLeftMouthOpen, F.RidleyBodyLeftLegsHalfExtended, F.RidleyBodyLeftLegsExtended);
        /// <summary>The right-facing poses.</summary>
        internal static Side Right { get; } = new(F.RidleyBodyRight, F.RidleyBodyRightMouthHalfOpen, F.RidleyBodyRightMouthOpen, F.RidleyBodyRightLegsHalfExtended, F.RidleyBodyRightLegsExtended);
    }

    /// <summary>Extends the legs, holding the full extension <paramref name="extendedDuration"/> updates.</summary>
    /// <param name="side">The facing whose standing and leg poses show.</param>
    /// <param name="extendedDuration">Updates before the next beat, or before he rests on the pose when none follows.</param>
    private static IEnumerable<AnimationBeat<F, RidleyBodyCue>> Lunge(Side side, int extendedDuration)
    {
        yield return Feet(RidleyClawHeight.Standing);
        yield return Show(side.Standing, 4);
        yield return Feet(RidleyClawHeight.LegsHalfExtended);
        yield return Show(side.LegsHalfExtended, 6);
        yield return Feet(RidleyClawHeight.LegsExtended);
        yield return Show(side.LegsExtended, extendedDuration);
    }

    /// <summary>Draws the legs back in after a lunge, through half-extended to standing.</summary>
    /// <param name="side">The facing whose half-extended and standing poses show.</param>
    private static IEnumerable<AnimationBeat<F, RidleyBodyCue>> Settle(Side side)
    {
        yield return Feet(RidleyClawHeight.LegsHalfExtended);
        yield return Show(side.LegsHalfExtended, 6);
        yield return Feet(RidleyClawHeight.Standing);
        yield return Show(side.Standing, 4);
    }

    /// <summary>The opening roar of one facing.</summary>
    /// <param name="side">The facing whose standing and mouth poses show, open and shut again.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] OpeningRoarBeats(Side side) =>
    [
        Show(side.Standing, 6),
        Cue(K.Roar),
        Show(side.MouthHalfOpen, 8),
        Show(side.MouthOpen, OpeningRoarDuration),
        Show(side.MouthHalfOpen, 8),
        Cue(K.StopRoaring),
        Show(side.Standing, 1),
    ];

    /// <summary>The death roar of one facing; it rests on the open mouth.</summary>
    /// <param name="side">The facing whose standing and mouth poses show.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] DeathRoarBeats(Side side) =>
    [
        Show(side.Standing, 6),
        Cue(K.Roar),
        Show(side.MouthHalfOpen, 8),
        Show(side.MouthOpen, DeathRoarDuration),
        Cue(K.StopRoaring),
    ];

    /// <summary>Turns from <paramref name="from"/> through the forward pose to <paramref name="to"/>.</summary>
    /// <param name="from">The standing pose he turns out of.</param>
    /// <param name="flip">The way he counts as facing from the ninth update of the forward pose on.</param>
    /// <param name="to">The standing pose he turns into.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] Turn(F from, HorizontalDirection flip, F to) =>
    [
        Cue(K.FaceForward),
        Show(from, 1),
        Show(F.RidleyBodyForward, 8),
        Cue(new RidleyBodyCue.Flip(flip)),
        Show(F.RidleyBodyForward, 1),
        Show(to, 1),
    ];

    /// <summary>
    /// Two fireball bursts of one facing, either of which the encounter that owns the body may cut short
    /// (<see cref="RidleyBodyCueKind.MayCutFireballingShort"/>); the left-facing burst aims once more before its second roar,
    /// and the animation runs on into its end.
    /// </summary>
    /// <param name="side">The facing whose standing and mouth poses show.</param>
    /// <param name="beforeSecondBurst">Beats between the pause and the second roar: one more aim facing left, none facing right.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] FireballingBeats(Side side, AnimationBeat<F, RidleyBodyCue>[] beforeSecondBurst) =>
    [
        Cue(K.MayCutFireballingShort),
        Show(side.Standing, 8),
        .. Burst(side),
        Cue(K.MayCutFireballingShort),
        Show(side.Standing, BurstPauseDuration),
        .. beforeSecondBurst,
        .. Burst(side),
    ];

    /// <summary>
    /// One roar and its fireballs (#2331): the first with its afterburn, each shot with the mouth open for its shot's
    /// hold, the last for the burst's tail, before the mouth half closes.
    /// </summary>
    /// <param name="side">The facing whose mouth poses show.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] Burst(Side side) =>
    [
        Cue(K.Roar),
        Show(side.MouthHalfOpen, 8),
        Show(side.MouthOpen, 2),
        .. Shot(side, K.SpawnFireballWithAfterburn, FireballShotDuration),
        .. Shot(side, K.SpawnFireballWithoutAfterburn, FireballShotDuration),
        .. Shot(side, K.SpawnFireballWithoutAfterburn, FireballShotDuration),
        .. Shot(side, K.SpawnFireballWithoutAfterburn, BurstTailDuration),
        Show(side.MouthHalfOpen, 8),
    ];

    /// <summary>One fireball shot (#2331): an aim, the fireball <paramref name="spawn"/> spawns, and the open mouth held <paramref name="duration"/> updates.</summary>
    /// <param name="side">The facing whose open mouth shows.</param>
    /// <param name="spawn">Whether the fireball leaves an afterburn or not.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] Shot(Side side, RidleyBodyCueKind spawn, int duration) =>
    [
        Cue(K.AimFireball),
        Cue(spawn),
        Show(side.MouthOpen, duration),
    ];

    /// <summary>The crouch, two hops and lift-off of one facing; the encounter that owns the body handles the lift-off (#2230).</summary>
    /// <param name="side">The facing whose standing and leg poses show.</param>
    /// <param name="firstHop">Pixels right and down his body jumps as the legs half extend.</param>
    /// <param name="secondHop">Pixels right and down it jumps again as they extend fully.</param>
    private static AnimationBeat<F, RidleyBodyCue>[] TransitionToFlyingBeats(
        Side side, Offset16<RoomPixels> firstHop, Offset16<RoomPixels> secondHop) =>
    [
        Show(side.Standing, 3),
        Cue(new RidleyBodyCue.Move(Displacement: firstHop)),
        Show(side.LegsHalfExtended, 4),
        Cue(new RidleyBodyCue.Move(Displacement: secondHop)),
        Show(side.LegsExtended, 5),
        Cue(K.LiftOff),
        Show(side.LegsHalfExtended, LiftoffPoseDuration),
        Show(side.Standing, LiftoffPoseDuration),
    ];

    /// <summary>Selects claw height <paramref name="height"/>.</summary>
    /// <param name="height">How far below him his claws hang from now on, to match the pose that follows.</param>
    private static AnimationBeat<F, RidleyBodyCue> Feet(RidleyClawHeight height) =>
        Cue(new RidleyBodyCue.SetClawHeight(height));

    /// <summary>Publishes a cue of <paramref name="kind"/> that carries no values.</summary>
    /// <param name="kind">What he does as the beat passes: roar, aim, spit, lift off and the like.</param>
    private static AnimationBeat<F, RidleyBodyCue> Cue(RidleyBodyCueKind kind) => Cue(new RidleyBodyCue.Signal(kind));

    /// <summary>Raises <paramref name="cue"/>.</summary>
    /// <param name="cue">What he does as the beat passes, with its move, facing or claw height.</param>
    private static AnimationBeat<F, RidleyBodyCue> Cue(RidleyBodyCue cue) =>
        new AnimationBeat<F, RidleyBodyCue>.Event(cue);

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">His body's picture at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<F, RidleyBodyCue> Show(F frame, int duration) =>
        new AnimationBeat<F, RidleyBodyCue>.Frame(frame, duration);
}
