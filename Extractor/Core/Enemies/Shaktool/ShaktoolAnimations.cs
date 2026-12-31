using SuperMetroid.Core.Animation;
using K = SuperMetroid.Core.Enemies.Shaktool.ShaktoolCueKind;
using P = SuperMetroid.Core.Enemies.Shaktool.ShaktoolSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Shaktool;

/// <summary>
/// The Shaktool's saw-hand, arm and head animations (#641), and those of its attack, which the cartridge has and never
/// begins ($AA:D9EA, $AA:D9F2, $AA:DA2E, $AA:DA42 and $AA:DA7A, #5472). Each
/// frame shows a <see cref="EnemyFrameId"/> and each cue is a <see cref="ShaktoolCue"/> naming what it does.
/// </summary>
internal static partial class ShaktoolAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<ShaktoolSegment, EnemyFrameId, ShaktoolCue> Segments { get; } = new(
        new Dictionary<ShaktoolSegment, AnimationBeat<EnemyFrameId, ShaktoolCue>[]>
    {
        [P.SawHandHeadBobPrimaryPiece] =
        [
            Wait(20),
        ],
        [P.SawHandHeadBobFinalPiece] =
        [
            Wait(20),
            Cue(new(K.ResumeMotion)),
        ],
        [P.SawHandPrimaryPiece] =
        [
            Show(EnemyFrameId.ShaktoolSawHandPrimaryPieceTurned0, 10),
            Show(EnemyFrameId.ShaktoolSawHandPrimaryPieceTurned30, 10),
            Show(EnemyFrameId.ShaktoolSawHandPrimaryPieceTurned60, 10),
        ],
        [P.SawHandFinalPiece] =
        [
            Show(EnemyFrameId.ShaktoolSawHandFinalPieceTurned0, 3),
            Show(EnemyFrameId.ShaktoolSawHandFinalPieceTurned30, 3),
            Show(EnemyFrameId.ShaktoolSawHandFinalPieceTurned60, 3),
        ],
        [P.ArmPieceHeadBobBack] =
        [
            Cue(new(K.Lower)),
            Wait(20),
            Cue(new(K.Raise)),
        ],
        [P.ArmPieceHeadBobFront] =
        [
            Wait(4),
            Cue(new(K.Lower)),
            Wait(12),
            Cue(new(K.Raise)),
            Wait(4),
        ],
        [P.ArmPieceNormal] =
        [
            Hold(EnemyFrameId.ShaktoolArm),
        ],
        [P.HeadHeadBob] =
        [
            Wait(8),
            Cue(new(K.Lower)),
            Wait(4),
            Cue(new(K.Raise)),
            Wait(9),
        ],
        [P.HeadAimingLeft] =
        [
            Hold(EnemyFrameId.ShaktoolHeadLeft),
        ],
        [P.HeadAimingDown] =
        [
            Hold(EnemyFrameId.ShaktoolHeadDown),
        ],
        [P.SawHandAttackPrimaryPiece] =
        [
            Wait(576),
        ],
        [P.SawHandAttackFinalPiece] =
        [
            Wait(576),
            Cue(new(K.ResumeMotion)),
        ],
        [P.ArmPieceAttackBack] =
        [
            Wait(192),
            Cue(new(K.Recoil)),
            Wait(128),
            Cue(new(K.Recover)),
            Wait(256),
        ],
        [P.ArmPieceAttackFront] =
        [
            Wait(256),
            Cue(new(K.Recoil)),
            Wait(128),
            Cue(new(K.Recover)),
            Wait(192),
        ],
        [P.HeadAttack] =
        [
            Wait(128),
            Cue(new(K.Recoil)),
            Cue(new(K.FireOrbs)),
            Wait(128),
            Cue(new(K.Recover)),
            Wait(321),
        ],
    }, EveryMember.Of<ShaktoolSegment>());

    /// <summary>
    /// The animation that starts at each segment an owner can start or restart at; the final piece's spin only runs on from
    /// its head bob (#2166).
    /// </summary>
    internal static Dictionary<ShaktoolSegment, Animation<ShaktoolSegment>> StartingAt { get; } = new Dictionary<ShaktoolSegment, Animation<ShaktoolSegment>>
    {
        [P.SawHandHeadBobPrimaryPiece] = Animation<ShaktoolSegment>.LeadingInto([Segments.Whole(P.SawHandHeadBobPrimaryPiece)], [Segments.Whole(P.SawHandPrimaryPiece)]),
        [P.SawHandHeadBobFinalPiece] = Animation<ShaktoolSegment>.LeadingInto([Segments.Whole(P.SawHandHeadBobFinalPiece)], [Segments.Whole(P.SawHandFinalPiece)]),
        [P.SawHandPrimaryPiece] = Animation<ShaktoolSegment>.Looping([Segments.Whole(P.SawHandPrimaryPiece)]),
        [P.ArmPieceHeadBobBack] = new([Segments.Whole(P.ArmPieceHeadBobBack), Segments.Whole(P.ArmPieceNormal)], AnimationEnd.Holds),
        [P.ArmPieceHeadBobFront] = new([Segments.Whole(P.ArmPieceHeadBobFront), Segments.Whole(P.ArmPieceNormal)], AnimationEnd.Holds),
        [P.ArmPieceNormal] = new([Segments.Whole(P.ArmPieceNormal)], AnimationEnd.Holds),
        [P.HeadHeadBob] = new([Segments.Whole(P.HeadHeadBob), Segments.Whole(P.HeadAimingLeft)], AnimationEnd.Holds),
        [P.HeadAimingLeft] = new([Segments.Whole(P.HeadAimingLeft)], AnimationEnd.Holds),
        [P.HeadAimingDown] = new([Segments.Whole(P.HeadAimingDown)], AnimationEnd.Holds),
        [P.SawHandAttackPrimaryPiece] = Animation<ShaktoolSegment>.LeadingInto([Segments.Whole(P.SawHandAttackPrimaryPiece)], [Segments.Whole(P.SawHandPrimaryPiece)]),
        [P.SawHandAttackFinalPiece] = Animation<ShaktoolSegment>.LeadingInto([Segments.Whole(P.SawHandAttackFinalPiece)], [Segments.Whole(P.SawHandFinalPiece)]),
        [P.ArmPieceAttackBack] = new([Segments.Whole(P.ArmPieceAttackBack), Segments.Whole(P.ArmPieceNormal)], AnimationEnd.Holds),
        [P.ArmPieceAttackFront] = new([Segments.Whole(P.ArmPieceAttackFront), Segments.Whole(P.ArmPieceNormal)], AnimationEnd.Holds),
        // The cartridge's list runs on into the head's bob, which the chain, moving again by then, never lets it reach.
        [P.HeadAttack] = new([Segments.Whole(P.HeadAttack), Segments.Whole(P.HeadAimingLeft)], AnimationEnd.Holds),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">What one of its pieces does: a saw hand, an arm piece or the head.</param>
    internal static Animation<ShaktoolSegment> StartingWith(ShaktoolSegment segment) => StartingAt[segment];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The piece's picture at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, ShaktoolCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, ShaktoolCue>.Frame(frame, duration);

    /// <summary>
    /// Shows <paramref name="frame"/> for good (#2068): the arm and the head's first pose and head bob rest on their pose.
    /// </summary>
    /// <param name="frame">The pose; it must be the segment's last beat.</param>
    private static AnimationBeat<EnemyFrameId, ShaktoolCue> Hold(EnemyFrameId frame) => new AnimationBeat<EnemyFrameId, ShaktoolCue>.HeldFrame(frame);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    /// <param name="cue">What the beat does as it passes: raise or lower the piece, or set every piece moving again.</param>
    private static AnimationBeat<EnemyFrameId, ShaktoolCue> Cue(ShaktoolCue cue) => new AnimationBeat<EnemyFrameId, ShaktoolCue>.Event(cue);

    /// <summary>Waits <paramref name="updates"/> updates on the current frame.</summary>
    /// <param name="updates">How long before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, ShaktoolCue> Wait(int updates) => new AnimationBeat<EnemyFrameId, ShaktoolCue>.Pause(updates);
}
