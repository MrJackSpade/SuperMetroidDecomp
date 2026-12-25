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
/// round Missiles, Super Missiles, Power Bombs and the Grapple Beam from the Missiles a new game chooses, passing over what
/// she has none of (Control Freak's selection at $90:C4B5, its choice at $0A04, set at $8B:AF44). Item cancel's button is the X-ray scope's.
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

    /// <summary>A press of the next item, let go again until what she has none of has been passed over.</summary>
    private static void Next(GlitchPlay play)
    {
        Hold(play, 1, "item_select");
        Hold(play, 6);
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

    /// <summary>The chosen item is fired with ARM held, and the beam without it, though the HUD shows the item all along.</summary>
    [Check]
    public void WithArmTheShotFiresTheChosenItemAndWithoutItTheBeam()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        foreach (string item in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            Expect.Equal(item, play.Samus.ShownArmed(), "the HUD shows the item chosen");
            Expect.Equal(1, Spent(play, item, Arm), $"with ARM the shot fires one of {item}");
            Expect.Equal(0, Spent(play, item), $"and without it none of {item}");
            Hold(play, 2, "attack");
            Expect.Equal(1, play.Samus.Weapons.LiveOf(Arsenal.Beam).Count, "but the beam");
            Hold(play, 60);
            Next(play);
        }

        Next(play);
        Expect.Equal(Equipment.GrappleBeam, play.Samus.ShownArmed(), "the Grapple Beam comes after the Power Bombs");
        Hold(play, 6, Arm, "attack");
        Expect.True(play.Samus.LineIsOut, "with ARM the shot is the Grapple Beam's");
    }

    /// <summary>The next item goes round four items from the Missiles, never the scope, and passes over what she has none of; one that runs out gives way to the next.</summary>
    [Check]
    public void TheNextItemGoesRoundFromTheMissilesAndPassesOverWhatSheHasNoneOf()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Samus samus = play.Samus;
        // The scope has a button of its own, and is never chosen ($90:C4B5 goes round four items).
        samus.Inventory.Grant(Equipment.XrayScope);
        Expect.Equal(Amounts.Missiles, samus.ShownArmed(), "the missiles are chosen from the start");
        foreach (string item in new[] { Amounts.SuperMissiles, Amounts.PowerBombs, Equipment.GrappleBeam, Amounts.Missiles })
        {
            Next(play);
            Expect.Equal(item, samus.ShownArmed(), $"the next item goes on to {item}");
        }

        Hold(play, 1, Arm);
        Hold(play, 1, Arm, "item_select");
        Hold(play, 6, Arm);
        Expect.Equal(Amounts.SuperMissiles, samus.ShownArmed(), "and does with ARM held");
        Hold(play, 2);

        samus.Inventory.Spend(Amounts.PowerBombs, 10);
        Next(play);
        Expect.Equal(Equipment.GrappleBeam, samus.ShownArmed(), "with no Power Bombs it passes over them");
        samus.Inventory.Spend(Amounts.Missiles, 10);
        Next(play);
        Expect.Equal(Amounts.SuperMissiles, samus.ShownArmed(), "and over missiles she has none of");
        samus.Inventory.Spend(Amounts.SuperMissiles, 9);
        Expect.Equal(1, Spent(play, Amounts.SuperMissiles, Arm), "the last is fired");
        Expect.Equal(Equipment.GrappleBeam, samus.ShownArmed(), "and the next takes its place");
    }

    /// <summary>With nothing to choose, ARM and the shot fire the beam; the first missiles she has are then chosen by themselves.</summary>
    [Check]
    public void WithNoneOfThemTheShotIsTheBeams()
    {
        using GlitchPlay play = Play([], grapple: false);
        Samus samus = play.Samus;
        Next(play);
        Expect.Equal("", samus.ShownArmed(), "nothing is chosen");
        Hold(play, 2, Arm, "attack");
        Expect.Equal(1, samus.Weapons.LiveOf(Arsenal.Beam).Count, "the shot is the beam's");
        Hold(play, 30);
        samus.Inventory.SetCapacity(Amounts.Missiles, 5);
        samus.Inventory.Fill(Amounts.Missiles);
        Hold(play, 8);
        Expect.Equal(Amounts.Missiles, samus.ShownArmed(), "missiles found are chosen");
    }

    /// <summary>In the ball ARM and the shot lay a Power Bomb whatever is chosen, the shot alone a bomb, and the choice is as it was.</summary>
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
        Hold(play, 2, Arm, "attack");
        Expect.Equal(9, samus.Inventory.Amount(Amounts.PowerBombs), "with ARM it lays a Power Bomb");
        Hold(play, 10);
        Expect.Equal(Amounts.Missiles, samus.ShownArmed(), "and the missiles are chosen still");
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
        Expect.Equal(Amounts.Missiles, samus.ShownArmed(), "let go, the missiles are still chosen");
    }

    /// <summary>
    /// The next item with a full charge only goes on round ($90:C4B5 never looks at the charge): it lets nothing loose, spends no
    /// Power Bomb and keeps the charge, and the item is chosen once the shot is let go.
    /// </summary>
    [Check]
    public void TheNextItemWithAFullChargeOnlyGoesOnRound()
    {
        using GlitchPlay play = Charged();
        Samus samus = play.Samus;
        Hold(play, 1, "attack", "item_select");
        Hold(play, 4, "attack");
        Expect.True(samus.Weapons.ChargedFor > 100, $"the charge is kept: {samus.Weapons.ChargedFor}");
        Expect.Equal(10, samus.Inventory.Amount(Amounts.PowerBombs), "no Power Bomb is spent");
        Hold(play, 1);
        Expect.Equal(1, samus.Weapons.LiveOf(Arsenal.Beam).Count, "let go, the charged shot is fired");
        Hold(play, 8);
        Expect.Equal(Amounts.SuperMissiles, samus.ShownArmed(), "and the Super Missiles are chosen");
    }

    /// <summary>
    /// With the Power Bombs chosen a full charge lets the special attack loose with ARM held, as it does on the cartridge with them
    /// selected, and not without it: she may charge and fire her beam with them chosen.
    /// </summary>
    [Check]
    public void WithThePowerBombsChosenAFullChargeIsTheSpecialAttackOnlyWithArm()
    {
        foreach (bool arms in new[] { false, true })
        {
            using GlitchPlay play = Charged(chosen: 2);
            Samus samus = play.Samus;
            Expect.Equal(10, samus.Inventory.Amount(Amounts.PowerBombs), "a full charge alone lets nothing loose");
            Expect.True(samus.Weapons.ChargedFor > 100, $"she charges: {samus.Weapons.ChargedFor}");
            Hold(play, 4, arms ? [Arm, "attack"] : ["attack"]);
            Expect.Equal(arms ? 9 : 10, samus.Inventory.Amount(Amounts.PowerBombs), $"ARM held: {arms}");
            Hold(play, 8);
            if (!arms)
                Expect.Equal(Amounts.PowerBombs, samus.ShownArmed(), "the shot let go, they are chosen still");
        }
    }

    /// <summary>The next item pressed on the pause screen, which has a use for its button, changes nothing of what is chosen.</summary>
    [Check]
    public void TheNextItemPressedWhilePausedChoosesNothing()
    {
        using GlitchPlay play = Play(AllAmmunition, grapple: true);
        Hold(play, 1, "pause");
        play.Until(static session => session.Mode is not PlayingMode);
        Hold(play, 60);
        foreach (int _ in new[] { 1, 2, 3 })
        {
            Hold(play, 1, "item_select");
            Hold(play, 10);
        }

        Expect.True(play.Session.Mode is not PlayingMode, "the game is paused");
        for (int update = 0; update < 600 && play.Session.Mode is not PlayingMode; update++)
            Hold(play, 1, update % 60 == 0 ? ["pause"] : []);
        Hold(play, 20);
        Expect.Equal(Amounts.Missiles, play.Samus.ShownArmed(), "the missiles are chosen still");
    }

    /// <summary>Play in which her Ice Beam has been charged full, after <paramref name="chosen"/> presses of the next item.</summary>
    private static GlitchPlay Charged(int chosen = 0)
    {
        GlitchPlay play = Play(AllAmmunition, grapple: true);
        play.Samus.Inventory.Grant(Equipment.ChargeBeam);
        play.Samus.Inventory.Grant(Equipment.IceBeam);
        for (int press = 0; press < chosen; press++)
            Next(play);
        Hold(play, 160, "attack");
        return play;
    }
}
