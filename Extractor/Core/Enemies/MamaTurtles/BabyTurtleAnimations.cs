using SuperMetroid.Core.Animation;
using K = SuperMetroid.Core.Enemies.MamaTurtles.BabyTurtleCueKind;
using P = SuperMetroid.Core.Enemies.MamaTurtles.BabyTurtleSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.MamaTurtles;

/// <summary>
/// The baby turtles' crawl, hiding, shell and spin animations (#641, #2342). Each frame shows a <see cref="EnemyFrameId"/> and each cue is a <see cref="BabyTurtleCue"/> naming
/// what it does.
/// </summary>
internal static partial class BabyTurtleAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<BabyTurtleSegment, EnemyFrameId, BabyTurtleCue> Segments { get; } = new(
        new Dictionary<BabyTurtleSegment, AnimationBeat<EnemyFrameId, BabyTurtleCue>[]>
    {
        [P.CrawlingLeft] = Crawl(EnemyFrameId.TurtleBabyCrawlingLeftLegsTucked, EnemyFrameId.TurtleBabyCrawlingLeftLegsReaching, EnemyFrameId.TurtleBabyCrawlingLeftLegsPlanted, EnemyFrameId.TurtleBabyCrawlingLeftLegsPushing),
        [P.CrawlingLeftLegsTrailing] = CrawlLegsTrailing(EnemyFrameId.TurtleBabyCrawlingLeftLegsTucked, EnemyFrameId.TurtleBabyCrawlingLeftLegsReaching, EnemyFrameId.TurtleBabyCrawlingLeftLegsTrailing, EnemyFrameId.TurtleBabyCrawlingLeftLegsLifting, EnemyFrameId.TurtleBabyCrawlingLeftLegsReturning),
        [P.Spinning] =
        [
            Show(EnemyFrameId.TurtleBabyShellTurned0, 1),
            Cue(new BabyTurtleCue(K.PlaySpinningSound)),
            Show(EnemyFrameId.TurtleBabyShellTurned0, 4),
            Show(EnemyFrameId.TurtleBabyShellTurned90, 5),
            Show(EnemyFrameId.TurtleBabyShellTurned180, 5),
            Show(EnemyFrameId.TurtleBabyShellTurned270, 5),
            Cue(new BabyTurtleCue(K.SetSpinningStoppable)),
        ],
        [P.HidingLeft] = Hiding(EnemyFrameId.TurtleBabyCrawlingLeftLegsReturning, EnemyFrameId.TurtleBabyCrawlingLeftLegsTrailing, EnemyFrameId.TurtleBabyShellTurned0),
        [P.LeaveShell] =
        [
            Show(EnemyFrameId.TurtleBabyCrawlingLeftLegsTrailing, 5),
            Show(EnemyFrameId.TurtleBabyCrawlingLeftLegsReturning, 47),
            Cue(new BabyTurtleCue(K.LeftShell)),
            Show(EnemyFrameId.TurtleBabyCrawlingLeftLegsReturning, 47),
        ],
        [P.CrawlingRight] = Crawl(EnemyFrameId.TurtleBabyCrawlingRightLegsTucked, EnemyFrameId.TurtleBabyCrawlingRightLegsReaching, EnemyFrameId.TurtleBabyCrawlingRightLegsPlanted, EnemyFrameId.TurtleBabyCrawlingRightLegsPushing),
        [P.CrawlingRightLegsTrailing] = CrawlLegsTrailing(EnemyFrameId.TurtleBabyCrawlingRightLegsTucked, EnemyFrameId.TurtleBabyCrawlingRightLegsReaching, EnemyFrameId.TurtleBabyCrawlingRightLegsTrailing, EnemyFrameId.TurtleBabyCrawlingRightLegsLifting, EnemyFrameId.TurtleBabyCrawlingRightLegsReturning),
        [P.HidingRight] = Hiding(EnemyFrameId.TurtleBabyCrawlingRightLegsReturning, EnemyFrameId.TurtleBabyCrawlingRightLegsTrailing, EnemyFrameId.TurtleBabyShellTurned180),
    }, EveryMember.Of<BabyTurtleSegment>());

    /// <summary>The strides a crawl takes with its legs planting and pushing before its strides with them trailing (#2439).</summary>
    private const int PushingStrides = 2;

    /// <summary>
    /// The animation that starts at each segment an owner can start or restart at. A crawl strides
    /// <see cref="PushingStrides"/> times with its legs planting and pushing, then with them trailing, and ends at the check
    /// that crawls on or turns the baby round.
    /// </summary>
    internal static Dictionary<BabyTurtleSegment, Animation<BabyTurtleSegment>> StartingAt { get; } = new Dictionary<BabyTurtleSegment, Animation<BabyTurtleSegment>>
    {
        [P.CrawlingLeft] = new([Segments.Repeated(P.CrawlingLeft, PushingStrides), Segments.Whole(P.CrawlingLeftLegsTrailing)], AnimationEnd.Holds),
        [P.Spinning] = Animation<BabyTurtleSegment>.Looping([Segments.Whole(P.Spinning)]),
        [P.HidingLeft] = new([Segments.Whole(P.HidingLeft)], AnimationEnd.Holds),
        [P.LeaveShell] = new([Segments.Whole(P.LeaveShell)], AnimationEnd.Holds),
        [P.CrawlingRight] = new([Segments.Repeated(P.CrawlingRight, PushingStrides), Segments.Whole(P.CrawlingRightLegsTrailing)], AnimationEnd.Holds),
        [P.HidingRight] = new([Segments.Whole(P.HidingRight)], AnimationEnd.Holds),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    /// <param name="segment">Crawling or hiding facing one way, spinning, or coming out; the trailing strides only follow a crawl's.</param>
    internal static Animation<BabyTurtleSegment> StartingWith(BabyTurtleSegment segment) => StartingAt[segment];

    /// <summary>A baby turtle's crawl over a facing's leg poses, <paramref name="legsTucked"/>, <paramref name="legsReaching"/>, <paramref name="legsPlanted"/>, <paramref name="legsPushing"/>.</summary>
    /// <param name="legsTucked">Shown after the stride's first step.</param>
    /// <param name="legsReaching">Shown before its second.</param>
    /// <param name="legsPlanted">Shown after its second step.</param>
    /// <param name="legsPushing">Shown last, for 10 updates as each is.</param>
    private static AnimationBeat<EnemyFrameId, BabyTurtleCue>[] Crawl(EnemyFrameId legsTucked, EnemyFrameId legsReaching, EnemyFrameId legsPlanted, EnemyFrameId legsPushing) =>
    [
        Cue(new BabyTurtleCue(K.Crawl)),
        Show(legsTucked, 10),
        Show(legsReaching, 10),
        Cue(new BabyTurtleCue(K.Crawl)),
        Show(legsPlanted, 10),
        Show(legsPushing, 10),
    ];

    /// <summary>A baby turtle's crawl with its legs trailing, over a facing's leg poses, <paramref name="legsTucked"/>, <paramref name="legsReaching"/>, <paramref name="legsTrailing"/>, <paramref name="legsLifting"/>, <paramref name="legsReturning"/>.</summary>
    /// <param name="legsTucked">Shown after the first and the third of the four steps.</param>
    /// <param name="legsReaching">Shown before the second step only.</param>
    /// <param name="legsTrailing">Shown after the second and the fourth step.</param>
    /// <param name="legsLifting">Shown after each trailing pose; the last ends the crawl.</param>
    /// <param name="legsReturning">Shown before the fourth step, where the first half shows the legs reaching.</param>
    private static AnimationBeat<EnemyFrameId, BabyTurtleCue>[] CrawlLegsTrailing(EnemyFrameId legsTucked, EnemyFrameId legsReaching, EnemyFrameId legsTrailing, EnemyFrameId legsLifting, EnemyFrameId legsReturning) =>
    [
        Cue(new BabyTurtleCue(K.Crawl)),
        Show(legsTucked, 10),
        Show(legsReaching, 10),
        Cue(new BabyTurtleCue(K.Crawl)),
        Show(legsTrailing, 10),
        Show(legsLifting, 10),
        Cue(new BabyTurtleCue(K.Crawl)),
        Show(legsTucked, 10),
        Show(legsReturning, 10),
        Cue(new BabyTurtleCue(K.Crawl)),
        Show(legsTrailing, 10),
        Show(legsLifting, 10),
        Cue(new BabyTurtleCue(K.LoopOrTurnAround)),
    ];

    /// <summary>A baby turtle hiding in its shell over a facing's poses, <paramref name="legsReturning"/>, <paramref name="legsTrailing"/>, <paramref name="turtleBabyShell"/>.</summary>
    /// <param name="legsReturning">The legs starting in, for 5 updates.</param>
    /// <param name="legsTrailing">The legs nearly in, for 5.</param>
    /// <param name="turtleBabyShell">The shell alone, for 64 before the baby is told to come out, and held until it does.</param>
    private static AnimationBeat<EnemyFrameId, BabyTurtleCue>[] Hiding(EnemyFrameId legsReturning, EnemyFrameId legsTrailing, EnemyFrameId turtleBabyShell) =>
    [
        Show(legsReturning, 5),
        Show(legsTrailing, 5),
        Show(turtleBabyShell, 64),
        Cue(new BabyTurtleCue(K.LeaveShell)),
        Hold(turtleBabyShell),
    ];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The baby's legs or its shell at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    private static AnimationBeat<EnemyFrameId, BabyTurtleCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, BabyTurtleCue>.Frame(frame, duration);

    /// <summary>Shows <paramref name="frame"/> for good: the animation rests on it until its owner plays another (#1607).</summary>
    /// <param name="frame">The picture; it must be the segment's last beat.</param>
    private static AnimationBeat<EnemyFrameId, BabyTurtleCue> Hold(EnemyFrameId frame) => new AnimationBeat<EnemyFrameId, BabyTurtleCue>.HeldFrame(frame);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    /// <param name="cue">What the beat does as it passes: step, turn round or crawl on, leave the shell, or govern its spin.</param>
    private static AnimationBeat<EnemyFrameId, BabyTurtleCue> Cue(BabyTurtleCue cue) => new AnimationBeat<EnemyFrameId, BabyTurtleCue>.Event(cue);
}
