using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// The Redux mod's REDUX scheme: Control Freak's aim lock, its pose table at $B8:A000, played by the
/// mod's own code (<c>controls/redux.luau</c>). The aim button is the scheme's "aim", on L as the GBA style
/// has it. One check for each of the table's ways, and one that the other schemes keep their own.
/// </summary>
public sealed class ReduxAimLockChecks
{
    /// <summary>A long flat room.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("redux_aim_floor", 64, 16, (_, row) => row >= 14);

    /// <summary>Play by <paramref name="scheme"/> with the Redux mod on, and its <paramref name="options"/>, standing at <paramref name="x"/>, with the ball.</summary>
    private static GlitchPlay Play(string scheme = "redux", int x = 256, string[]? options = null)
    {
        var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(x, 176), Facing.Right, projectMods: [new ProjectMod("redux", options ?? [])], tasSync: false);
        new PlayerChoices(play.Session.Configuration).ControlStyle = scheme;
        play.Samus.Inventory.Grant(Equipment.MorphBall);
        // Until she stands: she is put a little above the floor.
        Hold(play, 60);
        return play;
    }

    private static void Hold(GlitchPlay play, int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            play.StepInputs(held);
    }

    /// <summary>A tap of <paramref name="way"/> with the aim held, and then the aim alone while she settles.</summary>
    private static void Tap(GlitchPlay play, string way)
    {
        Hold(play, 1, Lock, way);
        Hold(play, 12, Lock);
    }

    /// <summary>The REDUX scheme's aim button.</summary>
    private const string Lock = "aim";

    private static string Pose(Samus samus) => $"{samus.State.GetType().Name}, {samus.Aim}";

    /// <summary>Row 1: the aim alone aims diagonally up, and keeps an angle she has: straight up, or diagonally down.</summary>
    [Check]
    public void TheAimAloneAimsDiagonallyUpAndKeepsHerAngle()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 4, Lock);
        Expect.True(samus.State is StandingState && samus.Aim == Aim.DiagonalUp, $"the aim alone aims diagonally up: {Pose(samus)}");
        Hold(play, 4);
        Hold(play, 4, Lock, "up");
        Hold(play, 12, Lock);
        Expect.True(samus.State is StandingState && samus.Aim == Aim.Up, $"aiming up, up let go, she keeps it: {Pose(samus)}");
        Hold(play, 4);
        Hold(play, 4, Lock, "down");
        Hold(play, 12, Lock);
        Expect.True(samus.State is StandingState && samus.Aim == Aim.DiagonalDown, $"aiming diagonally down, down let go, she keeps it: {Pose(samus)}");
    }

    /// <summary>Row 2: taps of down step her from straight up to a crouch aiming diagonally down, and taps of up step her back.</summary>
    [Check]
    public void TapsStepTheAngleDownAndBackUp()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 12, Lock, "up");
        Hold(play, 4, Lock);
        Expect.Equal(Aim.Up, samus.Aim, "she aims straight up");
        (string Way, Type State, Aim Aim)[] steps =
        [
            ("down", typeof(StandingState), Aim.DiagonalUp),
            ("down", typeof(StandingState), Aim.DiagonalDown),
            ("down", typeof(CrouchingState), Aim.DiagonalDown),
            ("up", typeof(CrouchingState), Aim.DiagonalUp),
            ("up", typeof(CrouchingState), Aim.Up),
            ("up", typeof(StandingState), Aim.Up),
        ];
        foreach ((string way, Type state, Aim aim) in steps)
        {
            Tap(play, way);
            Expect.True(samus.State.GetType() == state && samus.Aim == aim, $"a tap of {way} steps her to {state.Name}, {aim}, and not {Pose(samus)}");
        }
    }

    /// <summary>
    /// Row 3: the aim and down held aim her diagonally down on her feet, and do not crouch her. Pressed on the same update
    /// from no angle, Redux's table ($B8:A000) crouches her; this keeps her standing, as Metroid Dread's aim lock does.
    /// </summary>
    [Check]
    public void TheAimAndDownAimDiagonallyDownStanding()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 20, Lock, "down");
        Expect.True(samus.State is StandingState && samus.Aim == Aim.DiagonalDown, $"she stands aiming diagonally down: {Pose(samus)}");
    }

    /// <summary>Row 4: a way held with the aim walks her with the angle kept, and the way behind her turns her with it.</summary>
    [Check]
    public void AWayWalksHerAndTurnsHerWithTheAngleKept()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 4, Lock);
        Hold(play, 30, Lock, "right");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalUp, $"she walks aiming diagonally up: {Pose(samus)}");
        Hold(play, 8, Lock);
        Tap(play, "down");
        Hold(play, 30, Lock, "right");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalDown, $"and diagonally down, once it is stepped there: {Pose(samus)}");
        Hold(play, 8, Lock);
        Hold(play, 20, Lock, "left");
        Expect.True(samus.Facing == Facing.Left && samus.Aim == Aim.DiagonalDown, $"the way behind her turns her, never moonwalking, the angle kept: {samus.Facing}, {Pose(samus)}");
        Hold(play, 8, Lock);
        Hold(play, 12, Lock, "up");
        Hold(play, 4, Lock);
        Hold(play, 30, Lock, "left");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalUp, $"aiming straight up she walks aiming diagonally up: {Pose(samus)}");
    }

    /// <summary>
    /// Walking aiming diagonally down, a tap of down crouches her, as Redux's list of that run takes it first ($B8:A628); with
    /// Redux's moves, aiming as she was, as that list's crouch does ($F5).
    /// </summary>
    [Check]
    public void ATapOfDownWalkingAimedDownCrouchesHer()
    {
        foreach (string[] options in new string[][] { [], ["physics"] })
        {
            using GlitchPlay play = Play(options: options);
            Samus samus = play.Samus;
            Hold(play, 4, Lock);
            Tap(play, "down");
            Hold(play, 30, Lock, "right");
            Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalDown, $"she walks aiming diagonally down, options {string.Join(",", options)}: {Pose(samus)}");
            Hold(play, 1, Lock, "right", "down");
            Expect.True(samus.State is ChangingPostureState, $"a tap of down crouches her, options {string.Join(",", options)}: {Pose(samus)}");
            if (options.Length > 0)
                Expect.Equal(Aim.DiagonalDown, samus.Aim, "with Redux's moves, aiming diagonally down");
        }
    }

    /// <summary>Row 4: aiming straight up, the way behind her turns her still aiming straight up, as $8B has it, and she then walks aiming diagonally up.</summary>
    [Check]
    public void ATurnAimingStraightUpKeepsItStraightUp()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 12, Lock, "up");
        Hold(play, 4, Lock);
        Expect.True(samus.State is StandingState && samus.Facing == Facing.Right && samus.Aim == Aim.Up, $"she stands facing right aiming straight up: {Pose(samus)}");
        int turning = 0;
        for (int update = 0; update < 30 && (samus.Facing == Facing.Right || samus.State is TurningState); update++)
        {
            Hold(play, 1, Lock, "left");
            if (samus.State is TurningState)
            {
                turning++;
                Expect.Equal(Aim.Up, samus.Aim, $"turning, she aims straight up: {Pose(samus)}");
            }
        }

        Expect.True(turning > 0 && samus.Facing == Facing.Left, $"she turned, for {turning} updates, to face {samus.Facing}");
        Hold(play, 30, Lock, "left");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalUp, $"and walks on aiming diagonally up: {Pose(samus)}");
    }

    /// <summary>Row 5: crouched aiming straight up, the way she faces stands her up still aiming straight up, as $85 to $03 has it, and she then walks aiming diagonally up.</summary>
    [Check]
    public void CrouchedAimingUpTheWaySheFacesStandsHerUpAimingUp()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 1, "down");
        Hold(play, 12);
        Hold(play, 6, Lock);
        Hold(play, 1, Lock, "up");
        Hold(play, 12, Lock);
        Expect.True(samus.State is CrouchingState && samus.Aim == Aim.Up, $"she crouches aiming straight up: {Pose(samus)}");
        for (int update = 0; update < 30 && samus.State is CrouchingState; update++)
            Hold(play, 1, Lock, "right");
        Expect.True(samus.State is ChangingPostureState or StandingState && samus.Aim == Aim.Up, $"the way she faces stands her up aiming straight up: {Pose(samus)}");
        Hold(play, 30, Lock, "right");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalUp, $"and she walks on aiming diagonally up: {Pose(samus)}");
    }

    /// <summary>Row 5: crouched, the aim aims diagonally up, with down diagonally down, and with up straight up, still crouched.</summary>
    [Check]
    public void CrouchedTheAimAimsAndUpKeepsHerCrouched()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 1, "down");
        Hold(play, 12);
        Expect.True(samus.State is CrouchingState, $"she crouches: {Pose(samus)}");
        Hold(play, 6, Lock);
        Expect.True(samus.State is CrouchingState && samus.Aim == Aim.DiagonalUp, $"the aim aims diagonally up: {Pose(samus)}");
        Hold(play, 6);
        Hold(play, 6, Lock, "down");
        Expect.True(samus.State is CrouchingState && samus.Aim == Aim.DiagonalDown, $"with down diagonally down, not curling her up: {Pose(samus)}");
        Hold(play, 6);
        Hold(play, 6, Lock);
        Hold(play, 1, Lock, "up");
        Hold(play, 12, Lock);
        Expect.True(samus.State is CrouchingState && samus.Aim == Aim.Up, $"and up with it aims straight up, still crouched: {Pose(samus)}");
    }

    /// <summary>Row 6: in the air the aim aims diagonally up, with down diagonally down; a jump keeps the angle; a spin is straightened by up or down.</summary>
    [Check]
    public void InTheAirTheAimAimsAndAJumpKeepsTheAngle()
    {
        foreach ((string label, string[] first, Aim kept) in new (string, string[], Aim)[]
        {
            ("up", ["up"], Aim.Up),
            ("diagonally up", [], Aim.DiagonalUp),
            ("diagonally down", ["down"], Aim.DiagonalDown),
        })
        {
            using GlitchPlay play = Play();
            Samus samus = play.Samus;
            Hold(play, 12, [Lock, .. first]);
            Hold(play, 4, Lock);
            Hold(play, 10, Lock, "jump");
            Expect.True(samus.State is JumpingState && samus.Aim == kept, $"aiming {label}, a jump with the aim held keeps it: {Pose(samus)}");
        }

        using (GlitchPlay play = Play())
        {
            Samus samus = play.Samus;
            Hold(play, 10, "jump");
            Hold(play, 4, Lock, "jump");
            Expect.True(samus.State is JumpingState && samus.Aim == Aim.DiagonalUp, $"in a jump the aim aims diagonally up: {Pose(samus)}");
            Hold(play, 4, Lock, "jump", "down");
            Expect.True(samus.State is JumpingState && samus.Aim == Aim.DiagonalDown, $"and with down diagonally down: {Pose(samus)}");
        }

        foreach ((string way, Aim aim) in new[] { ("up", Aim.Up), ("down", Aim.DiagonalDown) })
        {
            using GlitchPlay play = Play();
            Samus samus = play.Samus;
            Hold(play, 20, "right");
            Hold(play, 6, "right", "jump");
            Expect.True(samus.State is SpinJumpingState, $"she spins: {Pose(samus)}");
            Hold(play, 4, Lock, way, "jump");
            Expect.True(samus.State is JumpingState && samus.Aim == aim, $"the aim and {way} straighten the spin out aiming {aim}: {Pose(samus)}");
        }

        using (GlitchPlay play = Play())
        {
            Samus samus = play.Samus;
            Hold(play, 20, "right");
            Hold(play, 6, "right", "jump");
            Hold(play, 4, Lock, "right", "jump");
            Expect.True(samus.State is SpinJumpingState, $"the aim alone lets the spin go on: {Pose(samus)}");
        }
    }

    /// <summary>With no quick morph to ask for, or no ball to roll into, down and the X-ray button leave the angle AIM keeps as down alone does: stepped once.</summary>
    [Check]
    public void TheXrayButtonHeldWithDownKeepsTheAngleInTheAir()
    {
        foreach ((ProjectMod mod, bool ball) in new[] { (new ProjectMod("redux"), true), (new ProjectMod("redux", "classic_moves", "physics"), true), (ReduxPhysicsChecks.Profile, false) })
        {
            using GlitchPlay play = ReduxPlays.Play(Floor(), PixelPosition.FromWhole(256, 176), mod);
            new PlayerChoices(play.Session.Configuration).ControlStyle = "redux";
            if (ball)
                play.Give(Equipment.MorphBall);
            Hold(play, 60);
            Hold(play, 12, "jump");
            Hold(play, 3, "jump", Lock);
            Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, "in the air the aim is diagonally up");
            Hold(play, 6, "jump", Lock, "down", "xray");
            Expect.True(play.Samus.State is JumpingState && play.Samus.Aim == Aim.DiagonalDown, $"with {mod}, the ball hers {ball}, down steps it diagonally down: {Pose(play.Samus)}");
        }
    }

    /// <summary>Aiming straight down in the air, the aim turns it diagonally down, as Redux's lists of those poses do ($B8:AB96, $B8:ABF2).</summary>
    [Check]
    public void AimingStraightDownInTheAirTheAimTurnsItDiagonallyDown()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 8, "jump");
        Hold(play, 4, "jump", "down");
        Expect.True(samus.Aim == Aim.Down && !samus.IsOnGround, $"in the air she aims straight down: {Pose(samus)}");
        Hold(play, 2, Lock, "jump");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "the aim turns it diagonally down");
    }

    /// <summary>A tap of down with the aim held, aiming straight down in the air, rolls her up, as it does with no aim held: those lists take a fresh down first.</summary>
    [Check]
    public void AimingStraightDownInTheAirATapOfDownRollsHerUp()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 8, "jump");
        Hold(play, 4, "jump", "down");
        Hold(play, 1, "jump");
        Expect.True(samus.Aim == Aim.Down && !samus.IsOnGround, $"in the air she aims straight down: {Pose(samus)}");
        Hold(play, 1, Lock, "jump", "down");
        Hold(play, 4, Lock);
        Expect.Equal(Player.Crawling, samus.Form, $"a tap of down rolls her up: {Pose(samus)}");
    }

    /// <summary>AIM held in a shinespark's windup launches her diagonally the way she faces, by Redux's windup and by the cartridge's.</summary>
    [Check]
    public void TheAimLaunchesAShinesparkDiagonally()
    {
        foreach (string[] options in new string[][] { ["physics"], [] })
        {
            foreach (bool aims in new[] { true, false })
            {
                using GlitchPlay play = ReduxPlays.Play(Floor(), PixelPosition.FromWhole(256, 176), new ProjectMod("redux", options));
                new PlayerChoices(play.Session.Configuration).ControlStyle = "redux";
                play.RunInputs(60);
                play.Samus.StoreShine();
                play.RunInputs(6, "jump");
                Expect.True(play.Samus.State is ShinesparkState { IsWindingUp: true }, "she winds up");
                play.RunInputs(3, aims ? ["jump", "aim"] : ["jump"]);
                string look = (play.Samus.State as IPlayerLook)?.Look ?? "";
                Expect.Equal(aims ? "shinespark_diagonal" : "shinespark_windup", look, $"AIM held {aims}, options {string.Join(",", options)}");
            }
        }
    }

    /// <summary>Row 7: rolled up, the aim aims nothing: up and down with it are the ball's as ever.</summary>
    [Check]
    public void InTheBallTheAimAimsNothing()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        foreach (int _ in new[] { 1, 2 })
        {
            Hold(play, 1, "down");
            Hold(play, 20);
        }

        Expect.True(samus.State is CrawlingState, $"she is in the ball: {Pose(samus)}");
        Hold(play, 1, Lock, "down");
        Hold(play, 12, Lock);
        Expect.True(samus.State is CrawlingState, $"the aim and down leave her in the ball: {Pose(samus)}");
        Hold(play, 1, Lock, "up");
        Hold(play, 20, Lock);
        Expect.True(samus.State is CrouchingState, $"and the aim and up roll her out, as up alone does: {Pose(samus)}");
    }

    /// <summary>Getting hit breaks the lock: the knockback is no angle, and after it the aim held aims diagonally up again.</summary>
    [Check]
    public void AHitBreaksTheLock()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Hold(play, 12, Lock, "up");
        Hold(play, 4, Lock);
        Expect.Equal(Aim.Up, samus.Aim, "she aims straight up");
        samus.KnockBack(Facing.Left, 7);
        Hold(play, 1, Lock);
        Expect.True(samus.State is KnockedBackState, $"she is knocked back: {Pose(samus)}");
        Hold(play, 60, Lock);
        Expect.True(samus.State is StandingState && samus.Aim == Aim.DiagonalUp, $"landed with the aim held, she aims diagonally up: {Pose(samus)}");
    }

    /// <summary>
    /// The other schemes are as they were: with the cartridge's angle-up button held a tap of down crouches her under CLASSIC
    /// and MODERN.
    /// </summary>
    [Check]
    public void TheOtherSchemesKeepTheirOwnAngles()
    {
        foreach (string scheme in new[] { "CLASSIC", "MODERN" })
        {
            using GlitchPlay play = Play(scheme);
            Hold(play, 6, "angle_up");
            Expect.Equal(Aim.DiagonalUp, play.Samus.Aim, $"{scheme}: the angle-up button aims diagonally up");
            Hold(play, 1, "angle_up", "down");
            Hold(play, 12, "angle_up");
            Expect.True(play.Samus.State is CrouchingState, $"{scheme}: a tap of down with it crouches her: {Pose(play.Samus)}");
        }
    }
}
