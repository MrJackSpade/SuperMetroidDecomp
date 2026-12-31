using SuperMetroid.Core.Animation;
using K = SuperMetroid.Core.Enemies.KiHunters.KiHunterCueKind;
using P = SuperMetroid.Core.Enemies.KiHunters.KiHunterSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.KiHunters;

/// <summary>
/// The Ki-Hunter body's flight, swoop, hop, landing and spit animations and its wings' animations (#641). Each
/// frame shows a <see cref="EnemyFrameId"/> and each cue is a <see cref="KiHunterCue"/> naming what it does.
/// </summary>
internal static partial class KiHunterAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<KiHunterSegment, EnemyFrameId, KiHunterCue> Segments { get; } = new(
        new Dictionary<KiHunterSegment, AnimationBeat<EnemyFrameId, KiHunterCue>[]>
    {
        [P.FlyingLeft] = Hover(EnemyFrameId.KiHunterHoveringFacingLeft, EnemyFrameId.KiHunterHoveringFacingLeftDropped),
        [P.SwoopLeft] = Swoop(EnemyFrameId.KiHunterSwoopingFacingLeftArmsBack, EnemyFrameId.KiHunterSwoopingFacingLeftArmsIn, EnemyFrameId.KiHunterHoveringFacingLeft, EnemyFrameId.KiHunterSwoopingFacingLeftLegsReaching, EnemyFrameId.KiHunterSwoopingFacingLeftLegsStretched),
        [P.FlyingRight] = Hover(EnemyFrameId.KiHunterHoveringFacingRight, EnemyFrameId.KiHunterHoveringFacingRightDropped),
        [P.SwoopRight] = Swoop(EnemyFrameId.KiHunterSwoopingFacingRightArmsBack, EnemyFrameId.KiHunterSwoopingFacingRightArmsIn, EnemyFrameId.KiHunterHoveringFacingRight, EnemyFrameId.KiHunterSwoopingFacingRightLegsReaching, EnemyFrameId.KiHunterSwoopingFacingRightLegsStretched),
        [P.WingsLeft] = Flap(EnemyFrameId.KiHunterWingsFacingLeftRaised, EnemyFrameId.KiHunterWingsFacingLeftMid, EnemyFrameId.KiHunterWingsFacingLeftLevel),
        [P.WingsRight] = Flap(EnemyFrameId.KiHunterWingsFacingRightRaised, EnemyFrameId.KiHunterWingsFacingRightMid, EnemyFrameId.KiHunterWingsFacingRightLevel),
        [P.DetachedWings] =
        [
            Hold(EnemyFrameId.KiHunterDetachedWings),
        ],
        [P.JumpLeft] = Hop(EnemyFrameId.KiHunterCrouchedFacingLeft, EnemyFrameId.KiHunterCrouchingLowFacingLeft, EnemyFrameId.KiHunterSpringingFacingLeft, EnemyFrameId.KiHunterLeapingFacingLeft),
        [P.JumpRight] = Hop(EnemyFrameId.KiHunterCrouchedFacingRight, EnemyFrameId.KiHunterCrouchingLowFacingRight, EnemyFrameId.KiHunterSpringingFacingRight, EnemyFrameId.KiHunterLeapingFacingRight),
        [P.LandLeft] = Landing(EnemyFrameId.KiHunterCrouchedFacingLeft, EnemyFrameId.KiHunterCrouchingLowFacingLeft, EnemyFrameId.KiHunterSpringingFacingLeft),
        [P.LandRight] = Landing(EnemyFrameId.KiHunterCrouchedFacingRight, EnemyFrameId.KiHunterCrouchingLowFacingRight, EnemyFrameId.KiHunterSpringingFacingRight),
        [P.SpitLeft] = Spit(EnemyFrameId.KiHunterCrouchedFacingLeft, EnemyFrameId.KiHunterSpittingFacingLeftAcidGathering, EnemyFrameId.KiHunterSpittingFacingLeftAcidSwollen, EnemyFrameId.KiHunterSpittingFacingLeftAcidSpat, HorizontalDirection.Left, EnemyFrameId.KiHunterSpittingFacingLeftAcidSpent),
        [P.SpitRight] = Spit(EnemyFrameId.KiHunterCrouchedFacingRight, EnemyFrameId.KiHunterSpittingFacingRightAcidGathering, EnemyFrameId.KiHunterSpittingFacingRightAcidSwollen, EnemyFrameId.KiHunterSpittingFacingRightAcidSpat, HorizontalDirection.Right, EnemyFrameId.KiHunterSpittingFacingRightAcidSpent),
    }, EveryMember.Of<KiHunterSegment>());

    /// <summary>
    /// The animation that starts at each segment an owner can start or restart at. A flight ends at its return-to-flying
    /// cue, which always restarts the flight for the body's direction (#2061). A hop, a landing and a spit end on their
    /// last pose held (#2439): the cue before it hands the body to its next behaviour, which shows its own picture.
    /// </summary>
    internal static Dictionary<KiHunterSegment, Animation<KiHunterSegment>> StartingAt { get; } = new Dictionary<KiHunterSegment, Animation<KiHunterSegment>>
    {
        [P.FlyingLeft] = new([Segments.Whole(P.FlyingLeft)], AnimationEnd.Holds),
        [P.SwoopLeft] = new([Segments.Whole(P.SwoopLeft), Segments.Whole(P.FlyingLeft)], AnimationEnd.Holds),
        [P.FlyingRight] = new([Segments.Whole(P.FlyingRight)], AnimationEnd.Holds),
        [P.SwoopRight] = new([Segments.Whole(P.SwoopRight), Segments.Whole(P.FlyingRight)], AnimationEnd.Holds),
        [P.WingsLeft] = Animation<KiHunterSegment>.Looping([Segments.Whole(P.WingsLeft)]),
        [P.WingsRight] = Animation<KiHunterSegment>.Looping([Segments.Whole(P.WingsRight)]),
        [P.DetachedWings] = new([Segments.Whole(P.DetachedWings)], AnimationEnd.Holds),
        [P.JumpLeft] = new([Segments.Whole(P.JumpLeft)], AnimationEnd.Holds),
        [P.JumpRight] = new([Segments.Whole(P.JumpRight)], AnimationEnd.Holds),
        [P.LandLeft] = new([Segments.Whole(P.LandLeft)], AnimationEnd.Holds),
        [P.LandRight] = new([Segments.Whole(P.LandRight)], AnimationEnd.Holds),
        [P.SpitLeft] = new([Segments.Whole(P.SpitLeft)], AnimationEnd.Holds),
        [P.SpitRight] = new([Segments.Whole(P.SpitRight)], AnimationEnd.Holds),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">One thing the body does, or its wings, attached or torn off; a swoop goes on into flight.</param>
    internal static Animation<KiHunterSegment> StartingWith(KiHunterSegment segment) => StartingAt[segment];

    /// <summary>A Ki-Hunter hovering over a facing's poses, <paramref name="hunterHovering"/>, <paramref name="dropped"/>.</summary>
    /// <param name="hunterHovering">The body at its height, shown first and last.</param>
    /// <param name="dropped">The body a little lower, shown between.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue>[] Hover(EnemyFrameId hunterHovering, EnemyFrameId dropped) =>
    [
        Show(hunterHovering, 2),
        Show(dropped, 2),
        Show(hunterHovering, 1),
        Cue(new KiHunterCue.Signal(K.ReturnToFlying)),
    ];

    /// <summary>A Ki-Hunter's swoop over a facing's poses, <paramref name="armsBack"/>, <paramref name="armsIn"/>, <paramref name="hunterHovering"/>, <paramref name="legsReaching"/>, <paramref name="legsStretched"/>.</summary>
    /// <param name="armsBack">Shown first, and again after <paramref name="armsIn"/>.</param>
    /// <param name="armsIn">The arms drawn in, for 6 updates.</param>
    /// <param name="hunterHovering">The flying pose, passed for 2 updates before the legs come out.</param>
    /// <param name="legsReaching">The legs starting forward, for 2 updates.</param>
    /// <param name="legsStretched">The legs out to strike, for the last 32.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue>[] Swoop(EnemyFrameId armsBack, EnemyFrameId armsIn, EnemyFrameId hunterHovering, EnemyFrameId legsReaching, EnemyFrameId legsStretched) =>
    [
        Show(armsBack, 2),
        Show(armsIn, 6),
        Show(armsBack, 2),
        Show(hunterHovering, 2),
        Show(legsReaching, 2),
        Show(legsStretched, 32),
    ];

    /// <summary>A Ki-Hunter's wings flapping over a facing's poses, <paramref name="raised"/>, <paramref name="mid"/>, <paramref name="level"/>.</summary>
    /// <param name="raised">The wings up, for 2 updates.</param>
    /// <param name="mid">The wings halfway, for 2.</param>
    /// <param name="level">The wings out flat, for 1, after which they start again from the top.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue>[] Flap(EnemyFrameId raised, EnemyFrameId mid, EnemyFrameId level) =>
    [
        Show(raised, 2),
        Show(mid, 2),
        Show(level, 1),
    ];

    /// <summary>A wingless Ki-Hunter's hop over a facing's poses, <paramref name="hunterCrouched"/>, <paramref name="hunterCrouchingLow"/>, <paramref name="hunterSpringing"/>, <paramref name="hunterLeaping"/>.</summary>
    /// <param name="hunterCrouched">Shown first, and last before it leaves the ground.</param>
    /// <param name="hunterCrouchingLow">The deeper crouch, on each side of the spring.</param>
    /// <param name="hunterSpringing">The body bobbing up, for 11 updates.</param>
    /// <param name="hunterLeaping">The pose in the air, held once the hop has started.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue>[] Hop(EnemyFrameId hunterCrouched, EnemyFrameId hunterCrouchingLow, EnemyFrameId hunterSpringing, EnemyFrameId hunterLeaping) =>
    [
        Show(hunterCrouched, 8),
        Show(hunterCrouchingLow, 8),
        Show(hunterSpringing, 11),
        Show(hunterCrouchingLow, 2),
        Show(hunterCrouched, 2),
        Cue(new KiHunterCue.Signal(K.StartHop)),
        Hold(hunterLeaping),
    ];

    /// <summary>A wingless Ki-Hunter's landing over a facing's poses, <paramref name="hunterCrouched"/>, <paramref name="hunterCrouchingLow"/>, <paramref name="hunterSpringing"/>.</summary>
    /// <param name="hunterCrouched">Shown as it lands, and held once it has settled.</param>
    /// <param name="hunterCrouchingLow">The deeper crouch, on each side of the spring.</param>
    /// <param name="hunterSpringing">The body bobbing up, for 11 updates.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue>[] Landing(EnemyFrameId hunterCrouched, EnemyFrameId hunterCrouchingLow, EnemyFrameId hunterSpringing) =>
    [
        Show(hunterCrouched, 8),
        Show(hunterCrouchingLow, 8),
        Show(hunterSpringing, 11),
        Show(hunterCrouchingLow, 8),
        Cue(new KiHunterCue.Signal(K.StartWinglessThinking)),
        Hold(hunterCrouched),
    ];

    /// <summary>A Ki-Hunter's acid spit over a facing's poses, <paramref name="hunterCrouched"/>, <paramref name="acidGathering"/>, <paramref name="acidSwollen"/>, <paramref name="acidSpat"/>, <paramref name="facing"/>, <paramref name="acidSpent"/>.</summary>
    /// <param name="hunterCrouched">Shown for 32 updates before the spit, and held after it.</param>
    /// <param name="acidGathering">The acid showing at its mouth, for 6 updates.</param>
    /// <param name="acidSwollen">The acid at its fullest, for 16.</param>
    /// <param name="acidSpat">The acid leaving, for the 2 before the projectile appears.</param>
    /// <param name="facing">The way the acid is spat.</param>
    /// <param name="acidSpent">The mouth empty again, for 24.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue>[] Spit(EnemyFrameId hunterCrouched, EnemyFrameId acidGathering, EnemyFrameId acidSwollen, EnemyFrameId acidSpat, HorizontalDirection facing, EnemyFrameId acidSpent) =>
    [
        Show(hunterCrouched, 32),
        Show(acidGathering, 6),
        Show(acidSwollen, 16),
        Show(acidSpat, 2),
        Cue(new KiHunterCue.Spit(facing)),
        Show(acidSpent, 24),
        Cue(new KiHunterCue.Signal(K.StartWinglessThinking)),
        Hold(hunterCrouched),
    ];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The body or the wings at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, KiHunterCue>.Frame(frame, duration);

    /// <summary>Shows <paramref name="frame"/> for good (#2337): a still picture rests on it until its owner plays another.</summary>
    /// <param name="frame">The picture; it must be the segment's last beat.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue> Hold(EnemyFrameId frame) => new AnimationBeat<EnemyFrameId, KiHunterCue>.HeldFrame(frame);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    /// <param name="cue">What the beat does as it passes: spit, fly on, hop, or leave a wingless hunter to decide again.</param>
    private static AnimationBeat<EnemyFrameId, KiHunterCue> Cue(KiHunterCue cue) => new AnimationBeat<EnemyFrameId, KiHunterCue>.Event(cue);
}
