using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Schemes;
using Game.Settings;

namespace Game.Tests.Mods.Gba;

/// <summary>
/// The project's GBA mod (#4694, #4695): one button to aim by and one to have the missiles ready, as Metroid Fusion and Zero
/// Mission have them, each played by the scheme's own inputs.
/// </summary>
public sealed class GbaChecks
{
    /// <summary>A long flat room with a wall at its right end.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("gba_floor", 64, 16, (column, row) => row >= 14 || column >= 40);

    /// <summary>Play by the GBA mod, standing at <paramref name="x"/> with ten of each ammunition and the ball.</summary>
    /// <param name="x">Her place across the room, in pixels; the floor ends in a wall at 640.</param>
    private static GlitchPlay Play(int x = 256)
    {
        var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(x, 176), Facing.Right, projectMods: [new ProjectMod("gba")], tasSync: false);
        new PlayerChoices(play.Session.Configuration).ControlStyle = "gba";
        play.Fill(10, Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs);
        play.Give(Equipment.MorphBall, Equipment.Bombs);

        // Until she stands: she is put a little above the floor.
        play.RunInputs(60);
        return play;
    }

    /// <summary>Curls her into the ball, as two presses of down do.</summary>
    /// <param name="play">The play, in which she stands; she must be in the ball after it.</param>
    private static void Curl(GlitchPlay play)
    {
        foreach (int _ in new[] { 1, 2 })
        {
            play.RunInputs(1, "down");
            play.RunInputs(20);
        }

        Expect.True(play.Samus.State is CrawlingState, $"she is in the ball, and not in {play.Samus.State.GetType().Name}");
    }

    /// <summary>
    /// ARM held has the missiles in her hand and let go puts them away, though the HUD shows them all along; ITEM SELECT
    /// changes to the Super Missiles and back, ARM has out whichever kind is left, and with neither left nothing.
    /// </summary>
    [Check]
    public void ArmHasTheMissilesOutWithNothingChosen()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Expect.Equal("", samus.Armed(), "nothing is in her hand");
        Expect.Equal(Amounts.Missiles, samus.ShownArmed(), "the HUD shows what ARM would have out");
        play.RunInputs(2, "ready");
        Expect.Equal(Amounts.Missiles, samus.Armed(), "ARM has the missiles out");
        play.RunInputs(4, "ready", "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.Missiles), "and the shot fires one");
        play.RunInputs(1);
        Expect.Equal("", samus.Armed(), "let go, they are away");
        play.RunInputs(1, "item_select");
        Expect.Equal(Amounts.SuperMissiles, samus.ShownArmed(), "ITEM SELECT changes to the Super Missiles");
        Expect.Equal("", samus.Armed(), "and has them out no more than the others");
        play.RunInputs(1, "ready");
        play.RunInputs(1, "ready", "item_select");
        Expect.Equal(Amounts.Missiles, samus.Armed(), "with ARM held it changes what is out");
        play.RunInputs(1, "ready");
        samus.Inventory.Spend(Amounts.Missiles, 9);
        play.RunInputs(1, "ready");
        Expect.Equal(Amounts.SuperMissiles, samus.Armed(), "with none of one kind left ARM has the other out");
        samus.Inventory.Spend(Amounts.SuperMissiles, 10);
        play.RunInputs(2, "ready");
        Expect.Equal("", samus.Armed(), "and with none of either, nothing");
        Expect.Equal("", samus.ShownArmed(), "nor does the HUD show any");
    }

    /// <summary>The shot's button is a shot to what reads the player while she is not played: a door, a cinematic's skip and the Spacetime Beam's reset.</summary>
    [Check]
    public void TheShotIsAShotBeforeItIsSettled()
    {
        using GlitchPlay play = Play();
        Armament armed = play.Session.Service<SamusSchemes>().Armed(play.Session);
        GameInput asked = play.Session.Schemes.IntentsOf(InputSample.None with { Down = new HashSet<string> { "attack" }, Pressed = new HashSet<string> { "attack" } });
        Expect.True(armed.HoldsShot(asked) && armed.PressesShot(asked), "it is a shot");

        play.Give(Equipment.ChargeBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam);
        play.RunInputs(SpacetimeFold.GatherUpdates + 30, "attack");
        Expect.True(play.Session.Mode is SpacetimeFold { Charged: > 0 }, $"the Spacetime Beam's shot held is not let go, at {play.Session.Mode.GetType().Name}");
    }

    /// <summary>In the ball the shot lays a bomb, with ARM held it lays a Power Bomb, and ARM let go puts the Power Bombs away.</summary>
    [Check]
    public void ArmHasThePowerBombsOutInTheBall()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        Curl(play);
        play.RunInputs(2, "attack");
        Expect.Equal(1, samus.Weapons.LiveOf(Arsenal.Bomb).Count, "the shot alone lays a bomb");
        play.RunInputs(120);
        Curl(play);
        play.RunInputs(2, "ready");
        Expect.Equal(Amounts.PowerBombs, samus.Armed(), "ARM has the Power Bombs out");
        play.RunInputs(2, "ready", "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "and the shot lays one");
        play.RunInputs(1);
        Expect.Equal("", samus.Armed(), "let go, they are away");
    }

    /// <summary>
    /// AIM held aims diagonally up at first, and down or up pressed with it changes the diagonal, which it keeps, before
    /// either crouches her or stands her up; so too as she runs and in the air; and once let go it begins at up again.
    /// </summary>
    [Check]
    public void AimKeepsTheDiagonalLastAskedFor()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        play.RunInputs(2, "aim");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "AIM aims up first");
        play.RunInputs(10, "aim", "down");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "down has it aim down");
        Expect.True(samus.State is StandingState, $"and does not crouch her, as she is in {samus.State.GetType().Name}");
        play.RunInputs(10, "aim");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "which stays with down let go");
        play.RunInputs(10, "aim", "down");
        Expect.True(samus.State is CrouchingState, $"down again crouches her, as she is in {samus.State.GetType().Name}");
        play.RunInputs(2, "aim");
        Expect.Equal(Aim.DiagonalDown, samus.Aim, "aiming down yet");
        play.RunInputs(10, "aim", "up");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "up has her aim up");
        Expect.True(samus.State is CrouchingState, $"and does not stand her up, as she is in {samus.State.GetType().Name}");
        play.RunInputs(2, "aim");
        play.RunInputs(10, "aim", "up");
        Expect.True(samus.State is StandingState, $"up again stands her up, as she is in {samus.State.GetType().Name}");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "aiming up diagonally, and not straight up");
        play.RunInputs(2);
        Expect.Equal(Aim.Forward, samus.Aim, "let go, she aims ahead");
        play.RunInputs(2, "aim", "down");
        play.RunInputs(2);
        play.RunInputs(2, "aim");
        Expect.Equal(Aim.DiagonalUp, samus.Aim, "and AIM begins at up again");

        play.RunInputs(30, "aim", "right");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalUp, $"she runs aiming: {samus.State.GetType().Name}, {samus.Aim}");
        play.RunInputs(10, "aim", "right", "down");
        Expect.True(samus.State is RunningState && samus.Aim == Aim.DiagonalDown, $"and changes it as she runs: {samus.State.GetType().Name}, {samus.Aim}");

        play.RunInputs(10);
        play.RunInputs(10, "jump", "aim");
        play.RunInputs(2, "jump", "aim", "down");
        Expect.True(samus.State is JumpingState && samus.Aim == Aim.DiagonalDown, $"in the air down changes it too, and aims her no other way: {samus.State.GetType().Name}, {samus.Aim}");
    }

    /// <summary>She goes farther in the same time with nothing held but right than with WALK held too, down as she runs aims down, and with MOONWALK on she still turns about as she shoots.</summary>
    [Check]
    public void SheRunsUnaskedAndWalksWhileWalkIsHeld()
    {
        int Reached(bool autoRun, params string[] held)
        {
            using GlitchPlay play = Play();
            new PlayerChoices(play.Session.Configuration).AutoRun = autoRun;
            play.RunInputs(60, ["right", .. held]);
            return play.Samus.Position.X.Whole;
        }

        int ran = Reached(autoRun: false), walked = Reached(autoRun: false, "run");
        Expect.True(ran > walked + 20, $"she ran to {ran}, and walked to {walked}");
        Expect.Equal(walked, Reached(autoRun: true, "run"), "with AUTO RUN on WALK walks her yet");

        using GlitchPlay play = Play();
        new PlayerChoices(play.Session.Configuration).Moonwalk = true;
        play.RunInputs(30, "right");
        play.RunInputs(10, "right", "down");
        Expect.True(play.Samus.State is RunningState && play.Samus.Aim == Aim.DiagonalDown, $"down pressed as she runs aims: {play.Samus.State.GetType().Name}, {play.Samus.Aim}");
        play.RunInputs(10);
        play.RunInputs(4, "attack");
        play.RunInputs(20, "attack", "left");
        Expect.True(play.Samus.Facing == Facing.Left && play.Samus.State is RunningState, $"she turns and never moonwalks, MOONWALK on: {play.Samus.Facing}, {play.Samus.State.GetType().Name}");
    }

    /// <summary>As she boosts, down held leaves her running, and the way then let go stores the shine, with AIM held or not; without a boost the same does not crouch her.</summary>
    [Check]
    public void ABoostIsStoredAsTheWayIsLetGoWithDownHeld()
    {
        foreach (string[] with in new string[][] { [], ["aim"] })
        {
            using GlitchPlay play = Play(32);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.SpeedBooster);
            for (int update = 0; update < 200 && !samus.IsBoosting; update++)
                play.RunInputs(1, "right");
            Expect.True(samus.IsBoosting, $"she boosts with no run held, and stands at {samus.Position.X.Whole}");
            play.RunInputs(3, ["right", "down", .. with]);
            Expect.True(samus.State is RunningState && samus.IsBoosting, $"down with the way held leaves her running, and not in {samus.State.GetType().Name}");
            play.RunInputs(3, ["down", .. with]);
            Expect.True(samus.HasStoredShine, $"the way let go with down held stores the shine, with {string.Join('+', with)}");
        }

        using GlitchPlay plain = Play();
        plain.RunInputs(20, "right");
        plain.RunInputs(3, "right", "down");
        plain.RunInputs(3, "down");
        Expect.True(plain.Samus.State is not CrouchingState, "with no boost it does not crouch her");
    }

    /// <summary>X-RAY held has her looking through the scope and GRAPPLE fires the beam, with nothing chosen before or after.</summary>
    [Check]
    public void TheXrayScopeAndTheGrappleBeamHaveButtonsOfTheirOwn()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.Grant(Equipment.GrappleBeam);
        play.RunInputs(10, "xray");
        Expect.True(samus.State is XrayState, $"X-RAY held looks through the scope, and is not in {samus.State.GetType().Name}");
        play.RunInputs(60);
        play.RunInputs(4, "grapple");
        Expect.True(samus.LineIsOut, "GRAPPLE fires the grapple beam");
        play.RunInputs(30);
        Expect.Equal("", samus.Armed(), "let go, nothing is in her hand");
    }

    /// <summary>A shot out of a spin jump leaves ahead, diagonally up with AIM or up and right, diagonally down with down and right, and straight up with up alone; AIM by itself leaves her spinning.</summary>
    [Check]
    public void ASpinGoesOnWithAimHeldAndAShotOutOfItLeavesAsAimed()
    {
        foreach ((string[] held, int across, int down) in new (string[], int, int)[]
        {
            (["right"], 1, 0), (["right", "aim"], 1, -1), (["right", "up"], 1, -1), (["right", "down"], 1, 1), (["up"], 0, -1),
        })
        {
            using GlitchPlay play = Play(128);
            Samus samus = play.Samus;
            string label = string.Join('+', held);
            play.RunInputs(20, "right");
            play.RunInputs(12, "right", "jump");
            Expect.True(samus.State is SpinJumpingState, $"{label}: she spins, and is not in {samus.State.GetType().Name}");
            if (held.Contains("aim"))
            {
                play.RunInputs(6, "right", "aim");
                Expect.True(samus.State is SpinJumpingState, $"{label}: AIM leaves her spinning, jump let go or not, and not in {samus.State.GetType().Name}");
            }

            for (int update = 0; update < 4 && samus.Weapons.LiveOf(Arsenal.Beam).Count == 0; update++)
                play.RunInputs(1, ["jump", "attack", .. held]);
            Projectile shot = samus.Weapons.LiveOf(Arsenal.Beam).Single();
            Expect.Equal((across, down), (Math.Sign(shot.Velocity.X.ToNumber()), Math.Sign(shot.Velocity.Y.ToNumber())), $"{label}: the way the shot leaves");
        }
    }

    /// <summary>In the ball with energy 49 and enough ammunition, a Power Bomb laid with ARM, AIM, down and the shot, all held on, comes to a crystal flash.</summary>
    [Check]
    public void TheFourButtonsOfACrystalFlashStartOne()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.Energy, 99);
        samus.Inventory.Restore(Amounts.Energy, 49);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 11);
        samus.Inventory.Fill(Amounts.PowerBombs);
        Curl(play);
        samus.Inventory.Spend(Amounts.Energy, samus.Inventory.Amount(Amounts.Energy) - 49);
        play.RunInputs(2, "ready", "aim", "down");
        for (int update = 0; update < 600 && samus.State is not CrystalFlashState; update++)
            play.RunInputs(1, "ready", "aim", "down", "attack");
        Expect.True(samus.State is CrystalFlashState, $"AIM, ARM, DOWN and SHOT held start a crystal flash, and not {samus.State.GetType().Name}");
    }

    /// <summary>
    /// ITEM SELECT with a charge not yet full changes the missiles and keeps the charge; with a full one it lets the Ice
    /// Beam's four lights loose for one Power Bomb, and leaves the missiles as they were and nothing in her hand.
    /// </summary>
    [Check]
    public void ItemSelectWithAFullChargeLetsLooseTheBeamsAttack()
    {
        using GlitchPlay play = Play();
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.ChargeBeam);
        samus.Inventory.Grant(Equipment.IceBeam);
        play.RunInputs(60, "attack");
        play.RunInputs(1, "attack", "item_select");
        Expect.Equal(10, samus.Inventory.Amount(Amounts.PowerBombs), "a charge not full lets nothing loose");
        Expect.Equal(Amounts.SuperMissiles, samus.ShownArmed(), "and the missiles change");
        Expect.True(samus.Weapons.ChargedFor > 60, $"with the charge kept: {samus.Weapons.ChargedFor}");
        play.RunInputs(100, "attack");
        play.RunInputs(1, "attack", "item_select");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "a full one spends a Power Bomb");
        Expect.Equal(4, play.Room.Projectiles.OfType<SpecialAttack>().Count(), "and the attack's four lights are out");
        play.RunInputs(1, "attack");
        Expect.Equal("", samus.Armed(), "with nothing left in her hand");
        Expect.Equal(Amounts.SuperMissiles, samus.ShownArmed(), "and the missiles as they were");
    }

    /// <summary>Buttons kept from the scheme's first version, for angling, cancelling an item and arming, give AIM, ARM, X-RAY and GRAPPLE now, and the jump keeps its own.</summary>
    [Check]
    public void APlayerOfTheFirstVersionHasTheNewInputsOnTheirButtons()
    {
        using GlitchPlay play = Play();
        GameSession session = play.Session;
        session.Options.SchemeBindings["gba"] = new()
        {
            ["jump"] = ["key:W"], ["angle_up"] = ["key:D", "pad:10"], ["angle_down"] = ["key:F", "pad:9"], ["item_cancel"] = ["key:S", "face:2"], ["arm"] = ["key:E", "axis:5+"],
        };
        InputMapping mapping = session.Schemes.Mapping;
        string Of(string input) => string.Join(' ', mapping.ButtonsOf(session.Schemes.Play, input));
        Expect.Equal("key:W", Of("jump"), "the jump is where the player had it");
        Expect.Equal("key:F pad:9", Of("aim"), "AIM");
        Expect.Equal("key:D pad:10", Of("ready"), "ARM");
        Expect.Equal("key:S face:2", Of("xray"), "the X-ray scope");
        Expect.Equal("key:E axis:5+", Of("grapple"), "the grapple beam");
    }

    /// <summary>MORPH is on no button until the player gives it one, and a press then rolls her up, and out again.</summary>
    [Check]
    public void MorphIsOnNoButtonUntilThePlayerGivesItOne()
    {
        using GlitchPlay play = Play();
        Expect.Equal("", string.Join(' ', play.Session.Schemes.Mapping.ButtonsOf(play.Session.Schemes.Play, "morph")), "MORPH is on no button");
        play.RunInputs(1, "morph");
        play.RunInputs(20);
        Expect.True(play.Samus.State is CrawlingState, $"a press rolls her up, and not into {play.Samus.State.GetType().Name}");
        play.RunInputs(1, "morph");
        play.RunInputs(20);
        Expect.True(play.Samus.State is CrouchingState, $"and another rolls her out, and not into {play.Samus.State.GetType().Name}");
    }

    /// <summary>TOGGLE RUN is on no button until the player gives it one; a press has her walk with nothing held, whatever AUTO RUN says, and another has her run again.</summary>
    [Check]
    public void ToggleRunHasHerWalkUntilItIsPressedAgain()
    {
        int Reached(int presses, bool autoRun = false, params string[] held)
        {
            using GlitchPlay play = Play();
            new PlayerChoices(play.Session.Configuration).AutoRun = autoRun;
            Expect.Equal("", string.Join(' ', play.Session.Schemes.Mapping.ButtonsOf(play.Session.Schemes.Play, "toggle_run")), "TOGGLE RUN is on no button");
            for (int press = 0; press < 2; press++)
            {
                play.RunInputs(1, press < presses ? ["toggle_run"] : []);
                play.RunInputs(1);
            }

            play.RunInputs(60, ["right", .. held]);
            return play.Samus.Position.X.Whole;
        }

        int ran = Reached(0), walked = Reached(0, held: "run");
        Expect.True(ran > walked + 20, $"she ran to {ran}, and walked to {walked}");
        Expect.Equal(walked, Reached(1), "toggled, she walks");
        Expect.Equal(ran, Reached(2), "toggled again, she runs");
        Expect.Equal(walked, Reached(1, autoRun: true), "with AUTO RUN on too");
        Expect.Equal(walked, Reached(1, held: "run"), "and WALK held walks her yet");
    }

    /// <summary>
    /// GBA is offered after CLASSIC and MODERN for a controller and not for touch, and its inputs and the items' messages have
    /// words.
    /// </summary>
    [Check]
    public void GbaIsOfferedAndItsWordsAreThere()
    {
        using GlitchPlay play = Play();
        GameSession session = play.Session;
        Expect.Equal("CLASSIC MODERN CUSTOM gba", string.Join(' ', session.Service<SamusSchemes>().For(session, SchemeFor.Physical).Select(scheme => scheme.Name)), "the STYLE row steps through them");
        Expect.Equal("CLASSIC MODERN", string.Join(' ', session.Service<SamusSchemes>().For(session, SchemeFor.Touch).Select(scheme => scheme.Name)), "a touch screen's does not offer it");
        foreach (SchemeInput input in session.Schemes.Play.Inputs)
            Expect.True(session.Text.Has(input.Words), $"{input.Name} has no words");
        foreach (string item in new[] { "missile_tank", "super_missile_tank", "power_bomb_tank", "xray_scope", "grapple_beam" })
            Expect.True(session.Text.Has($"{item}_controls_gba"), $"the message of the {item} says nothing of GBA");
    }

    /// <summary>An item's message stays up with nothing pressed, though GBA has her run unasked (#5230).</summary>
    [Check]
    public void AnItemsMessageStaysUpWithNothingPressed() => ItemMessageRuns.StaysUpUntilAPress("gba");
}
