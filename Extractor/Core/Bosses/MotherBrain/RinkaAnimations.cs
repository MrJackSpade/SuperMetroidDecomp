using SuperMetroid.Core.Animation;
using K = SuperMetroid.Core.Bosses.MotherBrain.RinkaCueKind;
using P = SuperMetroid.Core.Bosses.MotherBrain.RinkaSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The ordinary and Mother Brain Rinkas' hide, fire and spin animations (#641). Each
/// frame shows a <see cref="EnemyFrameId"/> and each cue is a <see cref="RinkaCue"/> naming what it does.
/// </summary>
internal static partial class RinkaAnimations
{
    /// <summary>How long a Rinka waits hidden, white hot, before it fires.</summary>
    private const int HiddenWait = 64;

    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<RinkaSegment, EnemyFrameId, RinkaCue> Segments { get; } = new(
        new Dictionary<RinkaSegment, AnimationBeat<EnemyFrameId, RinkaCue>[]>
    {
        [P.Ordinary] =
        [
            Cue(new(K.Hide)),
            Show(EnemyFrameId.RinkaWhiteHot, HiddenWait),
            Cue(new(K.Fire)),
        ],
        [P.Spin] =
        [
            Show(EnemyFrameId.RinkaWhiteHot, 16),
            Show(EnemyFrameId.RinkaYellow, 8),
            Show(EnemyFrameId.RinkaOrange, 7),
            Show(EnemyFrameId.RinkaRed, 6),
            Show(EnemyFrameId.RinkaDarkRed, 5),
            Show(EnemyFrameId.RinkaRed, 6),
            Show(EnemyFrameId.RinkaOrange, 7),
            Show(EnemyFrameId.RinkaYellow, 8),
        ],
        [P.KeptRunningOffScreen] =
        [
            Cue(new(K.HideAndProcessOffScreen)),
            Show(EnemyFrameId.RinkaWhiteHot, HiddenWait),
            Cue(new(K.Fire)),
        ],
    }, EveryMember.Of<RinkaSegment>());

    /// <summary>
    /// The animation that starts at each segment an owner can start or restart at: each Rinka hides, fires and then spins
    /// for good (#2250).
    /// </summary>
    internal static Dictionary<RinkaSegment, Animation<RinkaSegment>> StartingAt { get; } = new Dictionary<RinkaSegment, Animation<RinkaSegment>>
    {
        [P.Ordinary] = Animation<RinkaSegment>.LeadingInto([Segments.Whole(P.Ordinary)], [Segments.Whole(P.Spin)]),
        [P.KeptRunningOffScreen] = Animation<RinkaSegment>.LeadingInto([Segments.Whole(P.KeptRunningOffScreen)], [Segments.Whole(P.Spin)]),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">An ordinary Rinka's start, or that of one kept running off screen; the spin starts none.</param>
    internal static Animation<RinkaSegment> StartingWith(RinkaSegment segment) => StartingAt[segment];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The ring's picture at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, RinkaCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, RinkaCue>.Frame(frame, duration);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    /// <param name="cue">What the Rinka does as the beat passes, such as firing itself at Samus.</param>
    private static AnimationBeat<EnemyFrameId, RinkaCue> Cue(RinkaCue cue) => new AnimationBeat<EnemyFrameId, RinkaCue>.Event(cue);
}
