using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// The steps Torizo's body animations are written in, and the runs of steps both Torizos' animations share, each written once
/// over the poses of a side, a stance or an arm (#2411).
/// </summary>
internal static partial class TorizoAnimationSteps
{
    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    /// <param name="frame">The body's picture at this beat.</param>
    /// <param name="duration">The updates before the next beat plays.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> Show(EnemyFrameId frame, int duration) =>
        new AnimationBeat<EnemyFrameId, TorizoCue>.Frame(frame, duration);

    /// <summary>Raises <paramref name="cue"/>.</summary>
    /// <param name="cue">What the Torizo does as the beat passes: move, decide, sound, spawn and the like.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> Cue(TorizoCue cue) =>
        new AnimationBeat<EnemyFrameId, TorizoCue>.Event(cue);

    /// <summary>
    /// Marks the moment <paramref name="kind"/> names (#2301, #2411): the owner reacts to it, and plays nothing, as a looping
    /// run's end tells it the Torizo's state may have changed.
    /// </summary>
    /// <param name="kind">The moment, raised to the owner as a signal is.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> Mark(TorizoCueKind kind) =>
        new AnimationBeat<EnemyFrameId, TorizoCue>.Marker(new TorizoCue.Signal(kind));

    /// <summary>Shows artwork look <paramref name="look"/> under the body's poses.</summary>
    /// <param name="look">The variant its pictures are drawn in from this beat on, such as its eyes dark or glowing.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> ShowArtwork(TorizoArtworkLook look) =>
        Cue(new TorizoCue.ShowArtwork(look));

    /// <summary>Waits <paramref name="updates"/> updates on the current frame.</summary>
    /// <param name="updates">How long before the next beat plays.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> Wait(int updates) =>
        new AnimationBeat<EnemyFrameId, TorizoCue>.Pause(updates);

    /// <summary>Stands the Torizo up by a Torizo facing right's <paramref name="move"/>, mirrored for <paramref name="side"/>.</summary>
    /// <param name="side">The way the Torizo faces.</param>
    /// <param name="move">Pixels right and down between the two postures, as they are facing right.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> StandUp(TorizoSide side, Offset16<RoomPixels> move) =>
        Cue(new TorizoCue.Posture(TorizoPostureKind.StandUp, Displacement: side.Forward(move)));

    /// <summary>Sits the Torizo down by a Torizo facing right's <paramref name="move"/>, mirrored for <paramref name="side"/>.</summary>
    /// <param name="side">The way the Torizo faces.</param>
    /// <param name="move">The same move standing up between the two postures takes, given as for facing right; the cue's kind says it sits.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> SitDown(TorizoSide side, Offset16<RoomPixels> move) =>
        Cue(new TorizoCue.Posture(TorizoPostureKind.SitDown, Displacement: side.Forward(move)));

    /// <summary>
    /// A seated Torizo facing left lighting its eyes up as it wakes: its eyes dark, glowing faintly, brightly and fully in
    /// turn, the seat held between them.
    /// </summary>
    internal static AnimationBeat<EnemyFrameId, TorizoCue>[] SeatedEyesLightingUp =>
    [
        Show(TorizoSide.Left.Seated, 48),
        ShowArtwork(TorizoArtworkLook.EyesDark),
        Show(TorizoSide.Left.Seated, 32),
        ShowArtwork(TorizoArtworkLook.EyesGlowingFaintly),
        Show(TorizoSide.Left.Seated, 16),
        ShowArtwork(TorizoArtworkLook.EyesGlowingBrightly),
        Show(TorizoSide.Left.Seated, 8),
        ShowArtwork(TorizoArtworkLook.EyesGlowingFully),
        Show(TorizoSide.Left.Seated, 32),
    ];

    /// <summary>
    /// A Torizo facing <paramref name="side"/>'s way standing up from its seat: each pose from the seat up to its stepping
    /// stance shows for its updates, and then the posture's move stands it into the next.
    /// </summary>
    /// <param name="side">The facing whose pictures show, and which the moves are mirrored for.</param>
    /// <param name="seated">Updates of the seated picture, the first.</param>
    /// <param name="rising">Updates of the picture rising from the seat.</param>
    /// <param name="crouched">Updates of the crouched picture.</param>
    /// <param name="halfRisen">Updates of the half-risen picture.</param>
    /// <param name="nearlyUpright">Updates of the nearly upright picture.</param>
    /// <param name="stepping">Updates of the upright, stepping picture, the last.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue>[] StandingUp(TorizoSide side, int seated, int rising, int crouched, int halfRisen,
        int nearlyUpright, int stepping) =>
    [
        Show(side.Seated, seated), StandUp(side, TorizoPostureDefinitions.SeatedToRising),
        Show(side.RisingFromSeat, rising), StandUp(side, TorizoPostureDefinitions.RisingToCrouched),
        Show(side.Crouched, crouched), StandUp(side, TorizoPostureDefinitions.CrouchedToHalfRisen),
        Show(side.HalfRisen, halfRisen), StandUp(side, TorizoPostureDefinitions.HalfRisenToNearlyUpright),
        Show(side.NearlyUpright, nearlyUpright), StandUp(side, TorizoPostureDefinitions.NearlyUprightToStepping),
        Show(side.UprightStepping, stepping), StandUp(side, TorizoPostureDefinitions.SteppingToWideStance),
    ];

    /// <summary>
    /// A Torizo facing <paramref name="side"/>'s way sitting down to its seat from its wide stance: each pose shows for its
    /// updates, and then the posture's move sits it into the next lower, the last three as <see cref="SittingDownFromHalfRisen"/>.
    /// </summary>
    /// <param name="side">The facing whose pictures show, and which the moves are mirrored for.</param>
    /// <param name="wideStance">Updates of the wide stance's picture, the first.</param>
    /// <param name="stepping">Updates of the upright, stepping picture.</param>
    /// <param name="nearlyUpright">Updates of the nearly upright picture.</param>
    /// <param name="halfRisen">Updates of the half-risen picture.</param>
    /// <param name="crouched">Updates of the crouched picture.</param>
    /// <param name="rising">Updates of the picture just above the seat, the last.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue>[] SittingDown(TorizoSide side, int wideStance, int stepping, int nearlyUpright,
        int halfRisen, int crouched, int rising) =>
    [
        Show(side.UprightWideStance, wideStance), SitDown(side, TorizoPostureDefinitions.SteppingToWideStance),
        Show(side.UprightStepping, stepping), SitDown(side, TorizoPostureDefinitions.NearlyUprightToStepping),
        Show(side.NearlyUpright, nearlyUpright), SitDown(side, TorizoPostureDefinitions.HalfRisenToNearlyUpright),
        .. SittingDownFromHalfRisen(side, halfRisen, crouched, rising),
    ];

    /// <summary>
    /// A Torizo facing <paramref name="side"/>'s way sitting down to its seat from half risen: its half-risen, crouched and
    /// rising poses each show for their updates, and then the posture's move sits it into the next lower.
    /// </summary>
    /// <param name="side">The facing whose pictures show, and which the moves are mirrored for.</param>
    /// <param name="halfRisen">Updates of the half-risen picture, the first.</param>
    /// <param name="crouched">Updates of the crouched picture.</param>
    /// <param name="rising">Updates of the picture just above the seat, the last.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue>[] SittingDownFromHalfRisen(TorizoSide side, int halfRisen, int crouched, int rising) =>
    [
        Show(side.HalfRisen, halfRisen), SitDown(side, TorizoPostureDefinitions.CrouchedToHalfRisen),
        Show(side.Crouched, crouched), SitDown(side, TorizoPostureDefinitions.RisingToCrouched),
        Show(side.RisingFromSeat, rising), SitDown(side, TorizoPostureDefinitions.SeatedToRising),
    ];

    /// <summary>Moves a Torizo walking as <paramref name="walker"/> <paramref name="pace"/> pixels forward the way <paramref name="side"/> faces.</summary>
    /// <param name="walker">Which Torizo walks: faceless or whole Bomb Torizo, or Golden Torizo.</param>
    /// <param name="side">The way it walks.</param>
    /// <param name="pace">The pixels gained after one picture of the stride.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue> Walk(TorizoWalker walker, TorizoSide side, int pace) =>
        Cue(new TorizoCue.Walk(walker, Velocity: side.Forward(pace)));

    /// <summary>Ends an attack chosen on landing: the Torizo starts walking and walks on in <paramref name="walk"/>.</summary>
    /// <param name="walk">The walk whose first step the attack's stance leads into.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue>[] WalkingOn(TorizoAnimation walk) =>
    [
        Cue(new TorizoCue.Signal(TorizoCueKind.StartWalking)),
        Cue(new TorizoCue.WalkOn(Walking: walk)),
    ];

    /// <summary>
    /// One arm's sonic boom (#2411): from the lowered head the arm lifts through its poses, each shown
    /// <paramref name="poseUpdates"/> updates, overhead, snaps back down, each pose <paramref name="snapUpdates"/> updates,
    /// throwing the boom <paramref name="spawn"/> spawns as it passes level, and rests lowered <paramref name="loweredUpdates"/>
    /// updates.
    /// </summary>
    /// <param name="headLowered">The stance's picture with the head lowered, shown first.</param>
    /// <param name="arm">The throwing arm's five pictures, from down to overhead.</param>
    /// <param name="poseUpdates">Updates of each picture on the way up.</param>
    /// <param name="snapUpdates">Updates of each picture on the way down.</param>
    /// <param name="loweredUpdates">Updates of the lowered arm at the end.</param>
    /// <param name="spawn">The cue that spawns the boom, Bomb or Golden Torizo's.</param>
    internal static AnimationBeat<EnemyFrameId, TorizoCue>[] SonicBoomThrow(
        EnemyFrameId headLowered, TorizoArmPoses arm, int poseUpdates, int snapUpdates, int loweredUpdates, TorizoCueKind spawn) =>
    [
        Show(headLowered, poseUpdates),
        Show(arm.Down, poseUpdates),
        Show(arm.Lifting, poseUpdates),
        Show(arm.Level, poseUpdates),
        Show(arm.Raised, poseUpdates),
        Show(arm.Overhead, poseUpdates),
        Show(arm.Raised, snapUpdates),
        Show(arm.Level, snapUpdates),
        Cue(new TorizoCue.Signal(spawn)),
        Show(arm.Lifting, snapUpdates),
        Show(arm.Down, loweredUpdates),
    ];
}
