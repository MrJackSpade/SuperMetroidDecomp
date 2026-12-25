using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The colours she shows at full boost and in a screw attack's spin, as the cartridge loads them: the glows of the two
/// share one place in their colourings ($91:D9B2), and her suit's own come back between them.
/// </summary>
public sealed class SpeedGlowChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// Leaving a screw attack's spin in the air at full boost, the speed booster's glow goes on from the place after the
    /// one the screw attack's glow showed last, which wraps from the last of its six to its first ($91:D9B2): spins of
    /// eight lengths, ending on each of its six, have the boost's glow begin with the colouring of that place, its
    /// table read past its end on the cartridge at places four and five ($91:DA89).
    /// </summary>
    [Check]
    public void OutOfAScrewAttackTheSpeedGlowReadsOnFromWhereTheScrewAttacksLeftOff()
    {
        Expect.Equal("1 2 3 past_end_0 past_end_1 0 1 2", BoostRuns.FirstSpeedColourings(mod: null));
    }

    /// <summary>
    /// Each of the two colourings the boost's glow reads past its table's end ($91:DA89) shows for four updates, as those
    /// of the table do.
    /// </summary>
    [Check]
    public void AColouringPastTheSpeedGlowsEndShowsForFourUpdates()
    {
        Expect.Equal("4 4", string.Join(" ", BoostRuns.PastEndUpdates(mod: null)), "each of the two past the end shows for four updates");
    }

    /// <summary>
    /// At full charge and full boost the charge's pulse shows on the updates the boost's glow keeps her colours as
    /// they are, the boost's colouring on the update it moves on: the cartridge loads the pulse before the boost's glow,
    /// which loads nothing in between ($91:D9B2).
    /// </summary>
    [Check]
    public void AtFullChargeTheBoostsGlowLetsThePulseShowInBetween()
    {
        using GlitchPlay play = BoostRuns.RunToFullBoost(mod: null, "speed_glow_charge_pulse", Equipment.ChargeBeam, GameAction.Attack);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        var shown = new List<string>();
        for (int update = 0; update < 16 && samus.IsBoosting; update++)
        {
            play.Step(GameAction.Right, dash, GameAction.Attack);
            shown.Add(samus.Colours.Suit);
        }

        Expect.Equal(16, shown.Count, "she boosts for sixteen updates");
        string Kind(string colouring) => colouring.StartsWith("speed_booster_", StringComparison.Ordinal) ? "boost"
            : colouring.StartsWith("charge_", StringComparison.Ordinal) ? "pulse" : colouring;
        Expect.Equal(string.Join(" ", Enumerable.Repeat("pulse pulse pulse boost", 4)), string.Join(" ", shown.Select(Kind)),
            "the boost's colouring every fourth update, the pulse's in between");
    }

    /// <summary>
    /// Play resumed with the speed booster switched off starts the place the screw attack's glow and the boost's share
    /// over ($91:E633): her spin's glow begins again from its first colouring.
    /// </summary>
    [Check]
    public void SwitchingTheSpeedBoosterOffStartsTheScrewAttacksGlowOver()
    {
        using GlitchPlay play = new(GlitchRoom.Open("screw_glow_booster_off", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: false);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.Inventory.Grant(Equipment.ScrewAttack);
        for (int update = 0; update < 4; update++)
            play.Step(GameAction.Right);
        var screw = new List<string>();
        for (int update = 0; update < Most && screw.Count < 4; update++)
        {
            play.Step(GameAction.Right, GameAction.Jump);
            if (samus.Colours.Suit.StartsWith("screw_attack_", StringComparison.Ordinal))
                screw.Add(samus.Colours.Suit);
        }

        Expect.Equal(4, screw.Distinct().Count(), $"her spin glows through four colourings: {string.Join(" ", screw)}");
        samus.Inventory.Switch(Equipment.SpeedBooster, on: false);
        samus.ReconcileAfterPause();
        play.Step(GameAction.Right, GameAction.Jump);
        Expect.True(samus.State is SpinJumpingState, "she is still spinning");
        Expect.Equal(screw[0], samus.Colours.Suit, "her spin's glow starts over");
    }

    /// <summary>
    /// Leaving a screw attack's spin at full boost puts her suit's colours back as her pose changes ($91:F433): until
    /// the boost's glow moves on she shows them, not the screw attack's last.
    /// </summary>
    [Check]
    public void LeavingAScrewAttacksSpinPutsHerSuitBack()
    {
        var between = new List<string>();
        for (int held = 5; held <= 12; held++)
            between.AddRange(BoostRuns.ColouringsOutOfAScrewAttack(mod: null, held).TakeWhile(colouring => !colouring.StartsWith("speed_booster_", StringComparison.Ordinal)));
        Expect.True(between.Count > 0, "some spin leaves updates before the boost's glow moves on");
        Expect.Equal("suit_power_0", string.Join(" ", between.Distinct()), "she shows her suit's colours until it does");
    }

    /// <summary>
    /// Play resuming after a pause, and the item cancel dropping her charge, put her suit's colours on her at once
    /// ($91:E633, $90:C545): on the updates the boost's glow keeps her colours, she then shows her suit's.
    /// </summary>
    [Check]
    public void PlayResumingAndAnItemCancelPutHerSuitBack()
    {
        foreach (bool pause in new[] { true, false })
        {
            using GlitchPlay play = BoostRuns.RunToFullBoost(mod: null, $"suit_back_{pause}");
            Samus samus = play.Samus;
            var dash = new GameAction(samus.Values.DashAction);
            string before = samus.Colours.Suit;
            for (int update = 0; update < 16 && (samus.Colours.Suit == before || !samus.Colours.Suit.StartsWith("speed_booster_", StringComparison.Ordinal)); update++)
                play.Step(GameAction.Right, dash);
            Expect.True(samus.Colours.Suit.StartsWith("speed_booster_", StringComparison.Ordinal), $"the boost's glow moves on: {samus.Colours.Suit}");
            if (pause)
            {
                samus.ReconcileAfterPause();
                play.Step(GameAction.Right, dash);
            }
            else
            {
                play.Step(GameAction.Right, dash, Actions.ItemCancel);
            }

            Expect.True(samus.IsBoosting, "she is still boosting");
            Expect.Equal("suit_power_0", samus.Colours.Suit, pause ? "after the pause" : "after the item cancel");
        }
    }

    /// <summary>
    /// The update a charged shot's flash ends at full boost, she shows her suit's colours: the cartridge loads them and
    /// skips the boost's glow that update ($91:D743).
    /// </summary>
    [Check]
    public void TheUpdateAShotsFlashEndsShowsHerSuit()
    {
        using GlitchPlay play = BoostRuns.RunToFullBoost(mod: null, "shot_flash_end", Equipment.ChargeBeam, GameAction.Attack);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 8; update++)
            play.Step(GameAction.Right, dash, GameAction.Attack);
        var shown = new List<string>();
        for (int update = 0; update < 24 && samus.IsBoosting; update++)
        {
            play.Step(GameAction.Right, dash);
            shown.Add(samus.Colours.Suit);
        }

        static bool Flash(string colouring) => !colouring.StartsWith("speed_booster_", StringComparison.Ordinal)
            && !colouring.StartsWith("charge_", StringComparison.Ordinal) && !colouring.StartsWith("suit_", StringComparison.Ordinal);
        int last = shown.FindLastIndex(Flash);
        Expect.True(last >= 0 && last + 1 < shown.Count, $"the shot's flash shows and ends: {string.Join(" ", shown)}");
        Expect.Equal("suit_power_0", shown[last + 1], $"the update after its last: {string.Join(" ", shown)}");
    }

    /// <summary>
    /// A screw attack's spin from shallow water glows while her feet are under the surface and her top above it: the
    /// cartridge keeps her colours only with her top under it ($91:D9B5).
    /// </summary>
    [Check]
    public void AScrewAttackGlowsWithHerTopAboveTheWater()
    {
        GlitchRoom room = GlitchRoom.Open("screw_shallow_water", 16, 16, (_, row) => row == 12) with { Liquid = ("liquids/water.json", 160) };
        using GlitchPlay play = new(room, PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: false);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.ScrewAttack);
        for (int update = 0; update < 4; update++)
            play.Step(GameAction.Right);
        int glowing = 0;
        var seen = new List<string>();
        for (int update = 0; update < 40; update++)
        {
            play.Step(GameAction.Right, GameAction.Jump);
            seen.Add($"{samus.State.GetType().Name}:{samus.Position.Y.Whole}:{samus.FeetAreInLiquid}:{samus.Colours.Suit}");
            if (samus.FeetAreInLiquid && samus.Colours.Suit.StartsWith("screw_attack_", StringComparison.Ordinal))
                glowing++;
        }

        Expect.True(glowing > 0, $"her screw attack glows with her feet in the water: {string.Join(" ", seen)}");
    }

    /// <summary>
    /// A screw attack's spin showing itself ready for a wall loads her suit's colours over a full charge's pulse
    /// ($91:D9B2 after $91:D743): the cartridge's spin handler loads them after the pulse's.
    /// </summary>
    [Check]
    public void ASpinReadyForAWallShowsHerSuitOverAFullCharge()
    {
        (GlitchPlay play, List<string> seen) = BoostRuns.SpinToAWall(mod: null, "ready_spin_over_pulse", 48, Equipment.ScrewAttack, Equipment.ChargeBeam, GameAction.Attack);
        using (play)
        {
            Expect.True(seen.Any(colouring => colouring.StartsWith("charge_", StringComparison.Ordinal)), $"her full charge's pulse shows: {string.Join(" ", seen)}");
            Expect.Equal("suit_power_0", play.Samus.Colours.Suit, $"the spin ready for the wall: {string.Join(" ", seen.TakeLast(8))}");
        }
    }

    /// <summary>
    /// Turning in a screw attack's spin from a run ends her run's momentum, which starts the place the screw attack's
    /// glow shares with the boost's over ($91:F624, $91:DE53): her spin's glow goes on from its first colouring.
    /// </summary>
    [Check]
    public void TurningInAScrewAttacksSpinFromARunStartsItsGlowOver()
    {
        GlitchRoom room = GlitchRoom.Open("screw_spin_turn", 400, 16, (_, row) => row == 12);
        using GlitchPlay play = new(room, PixelPosition.FromWhole(48, 171), Facing.Right, tasSync: false);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.Inventory.Grant(Equipment.ScrewAttack);
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 24; update++)
            play.Step(GameAction.Right, dash);
        var screw = new List<string>();
        for (int update = 0; update < Most && screw.Count < 3; update++)
        {
            play.Step(GameAction.Right, dash, GameAction.Jump);
            if (samus.Colours.Suit.StartsWith("screw_attack_", StringComparison.Ordinal))
                screw.Add(samus.Colours.Suit);
        }

        Expect.Equal(3, screw.Distinct().Count(), $"her spin glows through three colourings: {string.Join(" ", screw)}");
        Expect.False(samus.IsBoosting, "she has not reached full boost");
        var after = new List<string>();
        for (int update = 0; update < 8 && !after.Any(colouring => colouring.StartsWith("screw_attack_", StringComparison.Ordinal)); update++)
        {
            play.Step(GameAction.Left, dash, GameAction.Jump);
            after.Add(samus.Colours.Suit);
        }

        Expect.True(samus.State is SpinJumpingState && samus.Facing == Facing.Left, $"she turns in her spin, in {samus.State.GetType().Name}");
        Expect.Equal(screw[0], after[^1], $"her spin's glow after the turn: {string.Join(" ", after)}");
    }

    /// <summary>
    /// Taking up the X-ray scope at full boost, she keeps the boost's colours: the cartridge's handler for the scope
    /// loads none of her suit's while it lasts ($91:DCB4).
    /// </summary>
    [Check]
    public void TakingUpTheScopeAtFullBoostKeepsHerColours()
    {
        using GlitchPlay play = BoostRuns.RunToFullBoost(mod: null, "scope_at_full_boost", Equipment.XrayScope);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 16; update++)
            play.Step(GameAction.Right, dash);
        play.Step(GameAction.Right);
        samus.Arm(Equipment.XrayScope);
        play.Step(GameAction.Right);
        string boosted = samus.Colours.Suit;
        Expect.True(boosted.StartsWith("speed_booster_", StringComparison.Ordinal), $"her boost glows: {boosted}");
        var shown = new List<string>();
        for (int update = 0; update < 8; update++)
        {
            play.Step(GameAction.Right, dash);
            Expect.True(samus.State is XrayState, $"she takes up the scope, in {samus.State.GetType().Name}");
            shown.Add(samus.Colours.Suit);
        }

        Expect.Equal(string.Join(" ", Enumerable.Repeat(boosted, 8)), string.Join(" ", shown), "her colours in the scope");
    }
}
