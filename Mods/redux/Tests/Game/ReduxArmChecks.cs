using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// The Redux mod's REDUX scheme's ARM and X-RAY. ARM, held, has the shot fire the item the next item chose, and the next item goes
/// round Missiles, Super Missiles and the Grapple Beam from the Missiles, passing over what she never collected; the Power Bombs are
/// for the ball alone. Item cancel's button is the X-ray scope's.
/// </summary>
public sealed class ReduxArmChecks
{
    /// <summary>A long flat room.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("redux_arm_floor", 64, 16, (_, row) => row >= 14);

    /// <summary>The REDUX scheme's ARM.</summary>
    private const string Arm = "ready";

    /// <summary>
    /// Play by REDUX with the Redux mod on, with the ball and the bombs, and ten of each of
    /// <paramref name="amounts"/>, and the Grapple Beam where <paramref name="grapple"/>.
    /// </summary>
    private static GlitchPlay Play(string[] amounts, bool grapple)
    {
        var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [new ProjectMod("redux")], tasSync: false);
        new PlayerChoices(play.Session.Configuration).ControlStyle = "redux";
        foreach (string amount in amounts)
        {
            play.Samus.Inventory.SetCapacity(amount, 10);
            play.Samus.Inventory.Fill(amount);
        }

        play.Samus.Inventory.Grant(Equipment.MorphBall);
        play.Samus.Inventory.Grant(Equipment.Bombs);
        if (grapple)
            play.Samus.Inventory.Grant(Equipment.GrappleBeam);
        // Until she stands: she is put a little above the floor.
        Hold(play, 60);
        return play;
    }

    private static readonly string[] AllAmmunition = [Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs];

    private static void Hold(GlitchPlay play, int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            play.StepInputs(held);
    }

    /// <summary>A press of the next item, let go again.</summary>
    private static void Next(GlitchPlay play)
    {
        Hold(play, 1, "item_select");
        Hold(play, 6);
    }

    /// <summary>What ARM, held long enough to have passed over what she has none of, has her armed with.</summary>
    private static string WithArm(GlitchPlay play)
    {
        Hold(play, 8, Arm);
        string armed = play.Samus.Armed();
        Hold(play, 4);
        return armed;
    }

    /// <summary>How many of <paramref name="amount"/> a shot with <paramref name="held"/> held spends.</summary>
    private static int Spent(GlitchPlay play, string amount, params string[] held)
    {
        int before = play.Samus.Inventory.Amount(amount);
        Hold(play, 4, [.. held, "attack"]);
        Hold(play, 40, held);
        Hold(play, 4);
        return before - play.Samus.Inventory.Amount(amount);
    }

    /// <summary>The chosen item is fired with ARM held, and the beam without it.</summary>
    [Check]
    public void WithArmTheShotFiresTheChosenItemAndWithoutItTheBeam()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        foreach (string item in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            Expect.Equal(1, Spent(play, item, Arm), $"with ARM the shot fires one of {item}");
            Expect.Equal(0, Spent(play, item), $"and without it none of {item}");
            Hold(play, 2, "attack");
            Expect.Equal(1, play.Samus.Weapons.LiveOf(Arsenal.Beam).Count, "but the beam");
            Hold(play, 60);
            Next(play);
        }

        Hold(play, 6, Arm, "attack");
        Expect.True(play.Samus.LineIsOut, "the Grapple Beam comes after the Super Missiles, and with ARM the shot is its");
    }

    /// <summary>
    /// The next item goes round three items from the Missiles, never the scope or the Power Bombs; one she has collected stays in the
    /// round however few she has left ($90:C52D), and one that runs out stays chosen, armed by ARM with nothing to fire ($90:BF20).
    /// </summary>
    [Check]
    public void TheNextItemGoesRoundFromTheMissilesAndKeepsWhatSheHasRunOutOf()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Samus samus = play.Samus;
        // The scope has a button of its own, and is never chosen.
        samus.Inventory.Grant(Equipment.XrayScope);
        Expect.Equal(Amounts.Missiles, WithArm(play), "the missiles are chosen from the start");
        foreach (string item in new[] { Amounts.SuperMissiles, Equipment.GrappleBeam, Amounts.Missiles })
        {
            Next(play);
            Expect.Equal(item, WithArm(play), $"the next item goes on to {item}");
        }

        Hold(play, 1, Arm);
        Hold(play, 1, Arm, "item_select");
        Hold(play, 6, Arm);
        Expect.Equal(Amounts.SuperMissiles, samus.Armed(), "and does with ARM held");
        Hold(play, 2);

        Next(play);
        samus.Inventory.Spend(Amounts.Missiles, 10);
        Next(play);
        Expect.Equal("", WithArm(play), "it keeps missiles she has none of, which ARM takes out with nothing to fire");
        Next(play);
        samus.Inventory.Spend(Amounts.SuperMissiles, 9);
        Expect.Equal(1, Spent(play, Amounts.SuperMissiles, Arm), "the last is fired");
        Expect.Equal("", WithArm(play), "and they stay chosen, with nothing to fire");
    }

    /// <summary>With nothing to choose, ARM and the shot fire the beam; the first missiles she has are then chosen by themselves.</summary>
    [Check]
    public void WithNoneOfThemTheShotIsTheBeams()
    {
        using GlitchPlay play = Play([], grapple: false);
        Samus samus = play.Samus;
        Next(play);
        Expect.Equal("", WithArm(play), "nothing is chosen");
        Hold(play, 2, Arm, "attack");
        Expect.Equal(1, samus.Weapons.LiveOf(Arsenal.Beam).Count, "the shot is the beam's");
        Hold(play, 30);
        samus.Inventory.SetCapacity(Amounts.Missiles, 5);
        samus.Inventory.Fill(Amounts.Missiles);
        Expect.Equal(Amounts.Missiles, WithArm(play), "missiles found are chosen");
    }

    /// <summary>In the ball ARM and the shot lay a Power Bomb whatever is chosen, the shot alone a bomb, and nothing is armed after.</summary>
    [Check]
    public void InTheBallArmAndTheShotLayAPowerBomb()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Samus samus = play.Samus;
        foreach (int _ in new[] { 1, 2 })
        {
            Hold(play, 1, "down");
            Hold(play, 20);
        }

        Expect.True(samus.State is CrawlingState, $"she is in the ball, and not in {samus.State.GetType().Name}");
        Hold(play, 2, "attack");
        Expect.Equal(1, samus.Weapons.LiveOf(Arsenal.Bomb).Count, "the shot alone lays a bomb");
        Hold(play, 120);
        Hold(play, 2, Arm);
        Expect.Equal(Amounts.PowerBombs, samus.Armed(), "ARM has the Power Bombs out");
        Hold(play, 2, Arm, "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "with ARM it lays a Power Bomb");
        Hold(play, 10);
        Expect.Equal("", samus.Armed(), "and let go, puts them away");
    }

    /// <summary>Item cancel's button is the X-ray scope's ($88:8737), over what is chosen, and cancels nothing.</summary>
    [Check]
    public void ItemCancelsButtonLooksThroughTheXrayScope()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: false);
        Samus samus = play.Samus;
        Hold(play, 4, "xray");
        Expect.True(samus.State is StandingState, "without the scope the button does nothing");
        Hold(play, 4);
        samus.Inventory.Grant(Equipment.XrayScope);
        Hold(play, 4, Arm, "xray");
        Expect.True(samus.State is XrayState, $"held, she looks through it, in {samus.State.GetType().Name}");
        Hold(play, 60);
        Expect.Equal("", samus.Armed(), "let go, she is armed with the beam alone, though ARM was pressed on the same update");
        Expect.Equal(Amounts.Missiles, WithArm(play), "and the missiles are still chosen");
    }

    /// <summary>
    /// Without ARM nothing is armed, so her arm cannon stays shut, and the shot is the beam's however fast it is pressed: one pressed
    /// before the last has cooled down is kept for the next update, and is fired then as what is armed.
    /// </summary>
    [Check]
    public void WithoutArmNothingIsArmedAndQuickShotsAreTheBeams()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Samus samus = play.Samus;
        foreach (string item in new[] { Amounts.Missiles, Amounts.SuperMissiles, Equipment.GrappleBeam })
        {
            for (int update = 0; update < 90; update++)
            {
                Hold(play, 1, update % 2 == 0 ? ["attack"] : []);
                Expect.Equal("", samus.Armed(), $"with {item} chosen she is armed with the beam alone");
                Expect.False(samus.LineIsOut, "and no grapple is fired");
            }

            Expect.Equal(10, samus.Inventory.Amount(Amounts.Missiles), "no missile is spent");
            Expect.Equal(10, samus.Inventory.Amount(Amounts.SuperMissiles), "nor a Super Missile");
            Hold(play, 2, Arm);
            Expect.Equal(item, samus.Armed(), "ARM has the item out");
            Hold(play, 1);
            Expect.Equal("", samus.Armed(), "and let go, puts it away");
            Hold(play, 60);
            Next(play);
        }
    }

    /// <summary>A full charge lets the special attack loose with the next item, and not by itself: the Power Bombs are not chosen for it.</summary>
    [Check]
    public void AFullChargeIsTheSpecialAttackOnlyWithTheNextItem()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Samus samus = play.Samus;
        play.Give(Equipment.ChargeBeam, Equipment.IceBeam);
        Hold(play, 160, "attack");
        Expect.Equal(10, samus.Inventory.Amount(Amounts.PowerBombs), "a full charge alone lets nothing loose");
        Expect.True(samus.Weapons.ChargedFor > 100, $"she charges: {samus.Weapons.ChargedFor}");
        Hold(play, 1, "attack", "item_select");
        Hold(play, 4, "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "the next item spends a Power Bomb on the special attack");
        Hold(play, 4);
        Expect.Equal(Amounts.SuperMissiles, WithArm(play), "and the press moves the choice on too");
    }

    /// <summary>An item chosen under another style is put away: without ARM the shot is the beam's, as Redux arms her with nothing else.</summary>
    [Check]
    public void AnItemChosenUnderAnotherStyleIsNotFiredWithoutArm()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: false);
        var choices = new PlayerChoices(play.Session.Configuration) { ControlStyle = "classic" };
        Hold(play, 1, "item_select");
        Hold(play, 4);
        Expect.Equal(1, Spent(play, Amounts.Missiles), "CLASSIC has the missiles out");
        choices.ControlStyle = "redux";
        Hold(play, 4);
        Expect.Equal(0, Spent(play, Amounts.Missiles), "REDUX has them out only with ARM");
        Expect.Equal(1, Spent(play, Amounts.Missiles, Arm), "and with it they are fired");
        play.Samus.Arm(Amounts.Missiles);
        Hold(play, 10);
        Expect.Equal(Amounts.Missiles, play.Samus.Armed(), "one chosen on the HUD under REDUX stays, as a touch screen's shot needs");
    }

    /// <summary>What was chosen before an item CUSTOM uses while its button is held is put away with it, as the style is changed meanwhile.</summary>
    [Check]
    public void AnItemHeldUnderAnotherStyleLeavesNothingArmed()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: false);
        var choices = new PlayerChoices(play.Session.Configuration) { ControlStyle = "CUSTOM" };
        play.Samus.Arm(Amounts.Missiles);
        Hold(play, 4, "use_super_missile");
        Expect.Equal(Amounts.SuperMissiles, play.Samus.Armed(), "CUSTOM has the Super Missiles out");
        choices.ControlStyle = "redux";
        Hold(play, 10);
        Expect.Equal("", play.Samus.Armed(), "REDUX has nothing out");
    }

    /// <summary>
    /// ARM pressed as the beam charges changes nothing until the shot is let go: the charge is kept, and is what is fired. So it is
    /// with the Power Bombs tapped on the HUD, which have no shot of their own as she stands.
    /// </summary>
    [Check]
    public void ArmPressedAsTheBeamChargesKeepsTheCharge()
    {
        foreach (string tapped in new[] { "", Amounts.PowerBombs })
        {
            using GlitchPlay play = Play(AllAmmunition, grapple: false);
            play.Give(Equipment.ChargeBeam);
            play.Samus.Arm(tapped);
            Hold(play, 100, "attack");
            int charged = play.Samus.Weapons.ChargedFor;
            Hold(play, 5, "attack", Arm);
            Expect.True(charged > 60 && play.Samus.Weapons.ChargedFor >= charged, $"with '{tapped}' tapped, charged for {charged}, and with ARM for {play.Samus.Weapons.ChargedFor}");
            Hold(play, 20, Arm);
            Expect.Equal(10, play.Samus.Inventory.Amount(Amounts.Missiles), "letting go fires the beam and no missile");
            Hold(play, 40, Arm);
            Expect.Equal(1, Spent(play, Amounts.Missiles, Arm), "the next shot is the missile's");
        }
    }

    /// <summary>With nothing to have out, ARM held leaves the beam charging, and missiles found meanwhile do not lose her the charge, with the Power Bombs tapped on the HUD or not.</summary>
    [Check]
    public void MissilesFoundAsTheBeamChargesKeepTheCharge()
    {
        foreach (string tapped in new[] { "", Amounts.PowerBombs })
        {
            using GlitchPlay play = Play([Amounts.PowerBombs], grapple: false);
            play.Give(Equipment.ChargeBeam);
            play.Samus.Arm(tapped);
            Hold(play, 4, Arm);
            Hold(play, 90, Arm, "attack");
            int charged = play.Samus.Weapons.ChargedFor;
            play.Samus.Inventory.SetCapacity(Amounts.Missiles, 5);
            play.Samus.Inventory.Fill(Amounts.Missiles);
            Hold(play, 10, Arm, "attack");
            Expect.True(charged > 60 && play.Samus.Weapons.ChargedFor >= charged, $"with '{tapped}' tapped, charged for {charged}, and with missiles for {play.Samus.Weapons.ChargedFor}");
        }
    }

    /// <summary>A charge whose shot is let go while the game is paused is fired as play goes on, with ARM held or not.</summary>
    [Check]
    public void AChargeLetGoWhilePausedIsFired()
    {
        foreach (string[] arm in new[] { [], new[] { Arm } })
        {
            using GlitchPlay play = Play(AllAmmunition, grapple: false);
            play.Give(Equipment.ChargeBeam);
            Hold(play, 100, "attack");
            Hold(play, 3, [.. arm, "attack"]);
            Hold(play, 1, [.. arm, "attack", "pause"]);
            for (int update = 0; update < 400 && play.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
                Hold(play, 1, [.. arm, "attack"]);
            Expect.True(play.Samus.Weapons.ChargedFor > 60, "the charge is hers as the game is paused");
            Leave(play, arm);
            bool fired = false;
            for (int update = 0; update < 6; update++)
            {
                Hold(play, 1, arm);
                fired |= play.Room.Projectiles.Any();
            }

            Expect.True(fired, $"the charge is fired with ARM held: {arm.Length > 0}");
            Expect.Equal(10, play.Samus.Inventory.Amount(Amounts.Missiles), "and no missile");
        }
    }

    /// <summary>Leaves the pause screen by its way out, and plays with <paramref name="held"/> held until the game is in play.</summary>
    private static void Leave(GlitchPlay play, params string[] held)
    {
        var pause = (PauseScreen)play.Session.Mode;
        play.PointAt((Godot.Control)pause.FindChild("ExitSide", recursive: true, owned: false), press: true);
        for (int update = 0; update < 400 && play.Session.Mode is not PlayingMode; update++)
            Hold(play, 1, held);
        Expect.True(play.Session.Mode is PlayingMode, "the game is in play again");
    }

    /// <summary>A charge nothing will let go does not keep ARM's item from her: one left by a Charge Beam switched off, or let go of in a spin.</summary>
    [Check]
    public void AChargeLeftStandingDoesNotKeepTheItemIn()
    {
        using (GlitchPlay off = Play(AllAmmunition, grapple: false))
        {
            off.Give(Equipment.ChargeBeam);
            Hold(off, 80, "attack");
            off.Samus.Inventory.Switch(Equipment.ChargeBeam, false);
            Hold(off, 2, "attack");
            Hold(off, 30);
            Hold(off, 4, Arm);
            Hold(off, 4, Arm, "attack");
            Expect.Equal(9, off.Samus.Inventory.Amount(Amounts.Missiles), "with the Charge Beam switched off a missile is fired");
        }

        using (GlitchPlay spins = Play(AllAmmunition, grapple: false))
        {
            spins.Give(Equipment.ChargeBeam);
            Hold(spins, 80, "attack");
            Hold(spins, 6, "attack", "right");
            Hold(spins, 6, "attack", "right", "jump");
            Hold(spins, 4, "right", "jump");
            Expect.True(spins.Samus.State is SpinJumpingState && spins.Samus.ChargedFor > 60, "she spins with the charge standing");
            Hold(spins, 3, "right", "jump", Arm);
            Hold(spins, 4, "right", "jump", Arm, "attack");
            Expect.Equal(9, spins.Samus.Inventory.Amount(Amounts.Missiles), "out of a spin a missile is fired");
        }
    }

    /// <summary>The next item puts away one tapped on the HUD, so that ARM has out the one it chose.</summary>
    [Check]
    public void TheNextItemPutsAwayOneTappedOnTheHud()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: false);
        foreach ((string[] held, string chosen) in new[] { (Array.Empty<string>(), Amounts.SuperMissiles), ([Arm], Amounts.Missiles) })
        {
            play.Samus.Arm(Amounts.PowerBombs);
            Hold(play, 4, held);
            Hold(play, 1, [.. held, "item_select"]);
            Hold(play, 4);
            Expect.Equal("", play.Samus.Armed(), $"the Power Bombs are put away, with ARM held: {held.Length > 0}");
            Expect.Equal(chosen, WithArm(play), "ARM has out the one chosen");
        }

        using GlitchPlay swings = Play(AllAmmunition, grapple: true);
        swings.Samus.Arm(Equipment.GrappleBeam);
        Hold(swings, 4);
        Hold(swings, 4, "attack");
        Hold(swings, 1, "attack", "item_select");
        Hold(swings, 1, "attack");
        Expect.True(swings.Samus.LineIsOut, "the line of a Grapple Beam tapped stays out while the shot is held");
        Hold(swings, 10);
        Expect.Equal("", swings.Samus.Armed(), "and it is put away once the shot is let go");
    }

    /// <summary>With the grapple's line out, the next item and letting go of ARM leave it out for as long as the shot is held ($90:DD3D); the next item is chosen all the same.</summary>
    [Check]
    public void TheLineStaysOutWhileTheShotIsHeld()
    {
        foreach ((string[] held, string chosen) in new[] { (new[] { Arm, "attack", "item_select" }, Amounts.Missiles), (["attack"], Equipment.GrappleBeam) })
        {
            using GlitchPlay play = Play(AllAmmunition, grapple: true);
            Next(play);
            Next(play);
            Hold(play, 4, Arm, "attack");
            Hold(play, 2, held);
            Expect.True(play.Samus.LineIsOut, $"the line is out with {string.Join(", ", held)} held");
            Hold(play, 4);
            Expect.True(!play.Samus.LineIsOut, "and gone once the shot is let go");
            Expect.Equal("", play.Samus.Armed(), "she is armed with the beam alone");
            Expect.Equal(chosen, WithArm(play), "and what was chosen meanwhile is chosen");
        }
    }

    /// <summary>ARM let go with a missile's shot still held, the shot is the beam's at once, and charges it ($90:B80D).</summary>
    [Check]
    public void ArmLetGoWithTheShotHeldChargesTheBeam()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: false);
        play.Give(Equipment.ChargeBeam);
        Hold(play, 4, Arm, "attack");
        Expect.Equal(9, play.Samus.Inventory.Amount(Amounts.Missiles), "a missile is fired");
        Hold(play, 60, "attack");
        Expect.True(play.Samus.Weapons.ChargedFor > 30, $"the beam charges: {play.Samus.Weapons.ChargedFor}");
    }

    /// <summary>Each press of the next item passes over what she has none of at once, with ARM or without, and the missiles it comes to are shown and not armed.</summary>
    [Check]
    public void EveryPressPassesOverWhatSheHasNoneOf()
    {
        using GlitchPlay play = Play([Amounts.Missiles], grapple: true);
        Next(play);
        Expect.Equal(Equipment.GrappleBeam, WithArm(play), "the first press passes over the Super Missiles");
        Next(play);
        Next(play);
        Next(play);
        Expect.Equal(Amounts.Missiles, WithArm(play), "and so does every third, with no ARM between");

        using GlitchPlay shows = Play([Amounts.Missiles, Amounts.SuperMissiles], grapple: false);
        foreach (string item in new[] { Amounts.SuperMissiles, Amounts.Missiles })
        {
            Next(shows);
            Expect.Equal(item, shows.Samus.ShownArmed(), $"the HUD shows {item} chosen");
            Expect.Equal("", shows.Samus.Armed(), "and she is armed with the beam alone");
        }
    }

    /// <summary>ARM let go while the game is paused, or the scope is looked through, leaves every shot after it the beam's, on whichever update it is pressed.</summary>
    [Check]
    public void ArmLetGoMeanwhileLeavesTheShotTheBeams()
    {
        // A shot is pressed on every other update, begun on one and then on the next, so that one falls on each.
        foreach (int odd in new[] { 0, 1 })
        {
            using GlitchPlay paused = Play(AllAmmunition, grapple: false);
            Hold(paused, 4, Arm);
            Hold(paused, 1, Arm, "pause");
            for (int update = 0; update < 400 && paused.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
                Hold(paused, 1, Arm);
            paused.PointAt((Godot.Control)((PauseScreen)paused.Session.Mode).FindChild("ExitSide", recursive: true, owned: false), press: true);
            Tap(paused, 300, odd);
            Expect.True(paused.Session.Mode is PlayingMode, "the game is in play again");
            Expect.Equal(10, paused.Samus.Inventory.Amount(Amounts.Missiles), "after a pause no missile is fired");

            // The Grapple Beam is fired at once, where a missile waits a while after the scope.
            foreach (bool grapple in new[] { false, true })
            {
                using GlitchPlay looks = Play([Amounts.Missiles], grapple);
                looks.Samus.Inventory.Grant(Equipment.XrayScope);
                if (grapple)
                    Next(looks);
                Hold(looks, 4, Arm);
                Expect.Equal(grapple ? Equipment.GrappleBeam : Amounts.Missiles, looks.Samus.Armed(), "ARM has the item out");
                Hold(looks, 30, Arm, "xray");
                Expect.True(looks.Samus.State is XrayState, "she looks through the scope");
                Hold(looks, 4, "xray");
                for (int update = 0; update < 120; update++)
                {
                    Hold(looks, 1, update % 2 == odd ? ["attack"] : []);
                    Expect.False(looks.Samus.LineIsOut, "no grapple is fired after the scope is let go of");
                }

                Expect.True(looks.Samus.State is not XrayState, "the scope is shut");
                Expect.Equal(10, looks.Samus.Inventory.Amount(Amounts.Missiles), "nor a missile");
            }
        }
    }

    /// <summary>ARM let go as she goes through a door, a shot pressed on any update of it or after fires no missile and no grapple.</summary>
    [Check]
    public void ArmLetGoInADoorLeavesTheShotTheBeams()
    {
        foreach ((int odd, bool grapple) in new[] { (0, false), (1, false), (0, true), (1, true) })
        {
            // Out of Norfair's Main Hall by its door on the left, which she is put within once armed.
            using var play = new GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(24, 648), Facing.Right, (0, 512), [new ProjectMod("redux")]);
            var choices = new PlayerChoices(play.Session.Configuration) { ControlStyle = "redux" };
            choices.TasSync = false;
            Samus samus = play.Samus;
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
            if (grapple)
            {
                samus.Inventory.Grant(Equipment.GrappleBeam);
                Next(play);
            }

            Hold(play, 4, Arm);
            Expect.Equal(grapple ? Equipment.GrappleBeam : Amounts.Missiles, samus.Armed(), "ARM has the item out");
            samus.Position = PixelPosition.FromWhole(8, 648);
            samus.ChangeState(new RunningState());
            Hold(play, 1, Arm, "left", "right");
            Expect.True(play.Session.Mode is DoorTransitionMode, "she goes through the door");
            for (int update = 0; update < 400; update++)
            {
                Hold(play, 1, update % 2 == odd ? ["attack"] : []);
                Expect.False(play.Samus.LineIsOut, "no grapple is fired");
            }

            Expect.True(play.Session.Mode is PlayingMode, "play goes on");
            Expect.Equal(10, play.Samus.Inventory.Amount(Amounts.Missiles), "no missile is fired");
        }
    }

    /// <summary>The shot pressed on every other one of <paramref name="updates"/>, the even ones or the <paramref name="odd"/>.</summary>
    private static void Tap(GlitchPlay play, int updates, int odd)
    {
        for (int update = 0; update < updates; update++)
            Hold(play, 1, update % 2 == odd ? ["attack"] : []);
    }

    /// <summary>Before she has the scope its button changes nothing of ARM.</summary>
    [Check]
    public void WithoutTheScopeItsButtonLeavesArmAsItIs()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: false);
        Hold(play, 4, Arm);
        Hold(play, 4, Arm, "xray");
        Hold(play, 4, "xray");
        Expect.Equal("", play.Samus.Armed(), "ARM let go puts the missiles away");
        Expect.Equal(1, Spent(play, Amounts.Missiles, "xray", Arm), "and held has them fired");
    }

    /// <summary>The next item pressed on the pause screen, which has a use for its button, changes nothing of what is chosen.</summary>
    [Check]
    public void TheNextItemPressedWhilePausedChoosesNothing()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Hold(play, 1, "pause");
        play.Until(static session => session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse });
        // Not as many presses as there are items, which would come round to where they began.
        foreach (int _ in new[] { 1, 2 })
        {
            Hold(play, 1, "item_select");
            Hold(play, 10);
        }

        Expect.True(play.Session.Mode is not PlayingMode, "the game is paused");
        Leave(play);
        Hold(play, 20);
        Expect.Equal(Amounts.Missiles, WithArm(play), "the missiles are chosen still");
    }
}
