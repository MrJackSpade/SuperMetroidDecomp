using Engine.Configuration;
using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;
using Engine.Values;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// Super Metroid Redux's physics (#4291) as a physics profile (#4859), the project's mod <c>redux</c> with its option
/// PHYSICS on: its rules
/// and values hold with it laid and not under TAS SYNC; its mediums; and the rules of landing, respinning and jumping
/// off the ground that it switches on.
/// </summary>
public sealed class ReduxPhysicsChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its physics on and its other options off.</summary>
    internal static readonly ProjectMod Profile = new("redux", "physics");

    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// Redux's profile switches on every rule of how she moves and fights, those of her reserves, the pause screen, the
    /// scope, the HUD and Ceres's getaway being other options'; and TAS SYNC, on as play begins or switched on during it, sets the profile
    /// aside, her values read again as it does.
    /// </summary>
    [Check]
    public void TheProfileSwitchesItsRulesOnAndTasSyncSetsItAside()
    {
        Engine.World.Decision[] own =
        [
            PlayerDecisions.LandingHoldsStill, PlayerDecisions.FallKeepsSpeedOffFloor, PlayerDecisions.RollingBuildsDash, PlayerDecisions.LowFormFallsAsJump,
            PlayerDecisions.JumpGathersUnheard, PlayerDecisions.WallJumpSteered, PlayerDecisions.SafetyOutlastsAttack, Decisions.HeavySpikesHurtUnpowered,
            Decisions.SuitIsHersOnceOn, Decisions.FallTakesAngleBeforeBehind, Decisions.AimedTurnIsNotKept, Decisions.SuperMissileTriesAhead,
        ];

        using (var play = ReduxPlays.Play("redux_on", Profile))
        {
            Expect.Equal("", string.Join(" ", own.Where(decision => !play.Samus.Decides(decision)).Select(decision => decision.Name)), "Redux's profile answers every one of its own yes");
            Expect.Equal("", string.Join(" ", Decisions.All.Except(own).Where(play.Samus.Decides).Select(decision => decision.Name)), "and none of the other options'");
            Expect.True(((IModded)play.Samus).Code is not null, "and her code is Redux's");
            new PlayerChoices(play.Session.Configuration).TasSync = true;
            ShownSettings.Apply(play.Session);
            play.Step();
            Expect.Equal(8, play.Samus.Values.WallJumpReach, "TAS SYNC switched on sets the profile's values aside at once");
            Expect.False(play.Samus.Decides(PlayerDecisions.RollingBuildsDash) || ((IModded)play.Samus).Code is not null, "and its rules and its code");
            new PlayerChoices(play.Session.Configuration).TasSync = false;
            ShownSettings.Apply(play.Session);
            play.Step();
            Expect.True(((IModded)play.Samus).Code is not null, "switched off, her code is Redux's again, as she plays");
        }

        using (var play = new GlitchPlay(GlitchRoom.Open("redux_tas", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: [Profile], tasSync: true))
        {
            play.Step();
            Expect.True(((IModded)play.Samus).Code is null, "under TAS SYNC from the start, the profile is set aside");
        }
    }

    /// <summary>Redux's profile gives her mediums the patch's values; the game's own are the cartridge's.</summary>
    [Check]
    public void ReduxsMediumsCarryThePatchsValues()
    {
        using (var play = ReduxPlays.Play("redux_mediums", Profile))
        {
            IReadOnlyList<PlayerMedium> redux = play.Samus.Mediums;
            PlayerMedium air = Of(redux, PlayerMedium.Air), water = Of(redux, "water"), lava = Of(redux, "lava"), acid = Of(redux, "acid");
            Expect.Equal(4, water.PictureHold);
            Expect.Equal(2.25, water.WallJumpSpeed.ToNumber());
            Expect.Equal(2.5, water.BoostedWallJumpSpeed.ToNumber());
            Expect.Equal(1.0625, water.Speeds["bomb_jump"].ToNumber());
            Expect.Equal(1.75, water.MovesFor("running").Top.ToNumber());
            Expect.Equal(0x1000 / 65536.0, water.MovesFor("running").Gain.ToNumber());
            Expect.Equal(3.75, lava.JumpSpeed.ToNumber());
            Expect.Equal(4.5, acid.BoostedJumpSpeed.ToNumber());
            Expect.Equal(2.0625, acid.Speeds["bomb_jump"].ToNumber());
            Expect.Equal(2.25, air.MovesFor("crawling_jumping").Top.ToNumber());
            foreach (PlayerMedium medium in redux)
            {
                Expect.Equal(1.0, medium.Speeds["space_jump_least_fall"].ToNumber());
                Expect.Equal(8.0, medium.Speeds["space_jump_most_fall"].ToNumber());
                Expect.Equal(4.0, medium.MovesFor("bomb_jumping").Top.ToNumber());
            }

            Expect.Equal(10, play.Samus.Values.WallJumpReach);
            Expect.Equal(8, play.Samus.Values.KnockbackUpdates);
            Expect.Equal(0x3A, play.Samus.Values.ShinesparkWindupUpdates);
            Expect.Equal(2, play.Samus.Values.BoostStageStep);
        }

        using (var play = ReduxPlays.Play("redux_cartridge_mediums"))
        {
            Expect.Equal(3, Of(play.Samus.Mediums, "water").PictureHold);
            Expect.Equal(2.75, Of(play.Samus.Mediums, "lava").JumpSpeed.ToNumber());
            Expect.Equal(2.5, Of(play.Samus.Mediums, PlayerMedium.Air).Speeds["space_jump_least_fall"].ToNumber());
            Expect.Equal(1, play.Samus.Values.BoostStageStep);
        }
    }

    /// <summary>
    /// Under Redux a jump off the ground with the speed booster adds exactly half her dash, carried as any sum; on the
    /// cartridge half its whole pixels and all its part of a pixel, with nothing carried. A wall jump's is the cartridge's.
    /// </summary>
    [Check]
    public void AJumpAddsHalfHerDashCarriedUnderRedux()
    {
        (Pixels plain, Pixels boosted, Pixels wall, Pixels boostedWall) cartridge = Launches(profile: false), redux = Launches(profile: true);
        Expect.Equal(Pixels.FromParts(cartridge.plain.Whole + 1, (cartridge.plain.Fraction + 0xC000) % Pixels.FractionsPerPixel), cartridge.boosted);
        Expect.Equal(redux.plain + Pixels.FromParts(1, 0xE000), redux.boosted);
        Expect.Equal(Pixels.FromParts(redux.wall.Whole + 1, (redux.wall.Fraction + 0xC000) % Pixels.FractionsPerPixel), redux.boostedWall);
    }

    /// <summary>
    /// Landing out of a fall aiming level with speed across, under Redux the landing brings that speed to rest as the
    /// cartridge's does ($91:F02A), and she holds still while she settles, Redux leaving the standing handler out ($90:FA00).
    /// </summary>
    [Check]
    public void UnderReduxSheHoldsStillLandingHerSpeedBroughtToRest()
    {
        (Pixels landed, Pixels afterSettling, int movedSettling) = LandFromAFall(redux: true);
        Expect.True(landed.IsZero, $"under Redux the landing brings her speed across to rest: {landed}");
        Expect.True(afterSettling.IsZero, $"and it stays at rest as she settles: {afterSettling}");
        Expect.Equal(0, movedSettling);
        (landed, _, _) = LandFromAFall(redux: false);
        Expect.True(landed.IsZero, $"on the cartridge the landing brings her speed across to rest: {landed}");
    }

    /// <summary>A fresh press of jump in a fall spins her under Redux, and does nothing on the cartridge.</summary>
    [Check]
    public void UnderReduxAFreshJumpInAFallSpinsHer()
    {
        Expect.True(PressJumpInAFall(redux: true) is SpinJumpingState, "under Redux the press spins her");
        Expect.True(PressJumpInAFall(redux: false) is FallingState, "on the cartridge she falls on");
    }

    /// <summary>
    /// Redux's Classic Booster, laid over its physics, gives the Speed Booster back the cartridge's: its stages climbed
    /// one at a time ($90:8592), a shinespark that costs energy ($90:D0CE, $90:D0FD, $90:D129) and a boost that ends
    /// with her momentum as a spin turns her ($91:F66F). A run from standing boosts her on the cartridge's update with
    /// it, and sooner under the physics alone.
    /// </summary>
    [Check]
    public void ClassicBoosterGivesTheCartridgesBoostBackOverThePhysics()
    {
        var classic = new ProjectMod("redux", "physics", "classic_booster");
        int cartridge = UpdatesToBoost(), redux = UpdatesToBoost(Profile), restored = UpdatesToBoost(classic);
        Expect.True(redux < cartridge,
            $"under Redux's physics she boosts sooner: {redux} updates for the cartridge's {cartridge}");
        Expect.Equal(cartridge, restored, "with the Classic Booster she boosts on the cartridge's update");

        using var play = ReduxPlays.Play("redux_classic_booster", classic);
        Expect.Equal(1, play.Samus.Values.BoostStageStep);
        Expect.Equal(-1, ReduxSamusCodeChecks.EnergyLostFlying(play), "a shinespark costs her energy");
    }

    /// <summary>
    /// A spin's turn at full boost ends her momentum and her boost on the cartridge ($91:DE53); Redux leaves the call out
    /// ($91:F66F), so she keeps both. Landing with the way and the dash held she runs on boosting, and landing with
    /// nothing held she stands once she has settled, which ends both as it ends any run's ($90:A3CF).
    /// </summary>
    [Check]
    public void UnderReduxASpinsTurnKeepsHerMomentumAndHerBoostUntilARunWouldEndThem()
    {
        Expect.Equal("turned False False, landed True False", BoostThroughASpinsTurn(redux: false, runsOn: true), "on the cartridge the turn ends both, and the run she lands in begins afresh");
        Expect.Equal("turned True True, landed True True", BoostThroughASpinsTurn(redux: true, runsOn: true), "under Redux she lands running, boosting still");
        Expect.Equal("turned True True, landed False False", BoostThroughASpinsTurn(redux: true, runsOn: false), "under Redux, landing to stand ends both");
    }

    /// <summary>
    /// Boosts her to the right, spins her off the ground, turns the spin and lands her, holding the way and the dash
    /// (<paramref name="runsOn"/>) or nothing: whether she has her momentum and whether she boosts, just after the turn
    /// and once she has landed and settled, before a run begun afresh could boost her.
    /// </summary>
    private static string BoostThroughASpinsTurn(bool redux, bool runsOn)
    {
        using GlitchPlay play = BoostRuns.RunToFullBoost(redux ? Profile : null, $"redux_boost_spin_turn_{redux}_{runsOn}");
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < 6; update++)
            play.Step(GameAction.Right, dash, GameAction.Jump);
        play.Step(GameAction.Left, dash, GameAction.Jump);
        if (samus.State is not SpinJumpingState || samus.Facing != Facing.Left)
            throw new CheckFailedException($"Turned in her jump she is in {samus.State.GetType().Name}, facing {samus.Facing}.");
        string turned = $"turned {samus.HasMomentum} {samus.IsBoosting}";
        GameAction[] held = runsOn ? [GameAction.Left, dash] : [];
        for (int update = 0; !samus.IsOnGround; update++)
        {
            if (update > 4 * Most)
                throw new CheckFailedException("She did not land.");
            play.Step(held);
        }

        // Under Redux a landing holds her still with her speed while she settles, and only standing after it ends her run.
        do
            play.Step(held);
        while (samus.State is StandingState { IsSettling: true });
        play.Step(held);
        return $"{turned}, landed {samus.HasMomentum} {samus.IsBoosting}";
    }

    /// <summary>
    /// How many updates she runs, from standing in a long plain room with the dash held, before she boosts.
    /// </summary>
    /// <param name="profiles">The project's mods she runs under; none for the cartridge's physics.</param>
    private static int UpdatesToBoost(params ProjectMod[] profiles)
    {
        using var play = ReduxPlays.Play(GlitchRoom.Open("redux_boost_run", 160, 16, (_, row) => row == 12),
            PixelPosition.FromWhole(48, 171), profiles);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        for (int update = 1; update <= 4 * Most; update++)
        {
            play.Step(GameAction.Right, new GameAction(samus.Values.DashAction));
            if (samus.IsBoosting)
                return update;
        }

        throw new CheckFailedException($"She did not boost within {4 * Most} updates.");
    }

    /// <summary>A rule-bound spike's rule is the heavy spikes': it holds with the profile that switches it on.</summary>
    [Check]
    public void TheWreckedShipsSpikesHurtUnderReduxAlone()
    {
        using (var play = ReduxPlays.Play("redux_spikes_off"))
        {
            Expect.False(play.Samus.Decides(Decisions.HeavySpikesHurtUnpowered), "off, the unpowered spikes hurt nothing");
        }

        using (var play = ReduxPlays.Play("redux_spikes_on", Profile))
            Expect.True(play.Samus.Decides(Decisions.HeavySpikesHurtUnpowered), "on, they hurt");
    }

    /// <summary>
    /// A wall jump's screw attack, held toward a column of bomb blocks, breaks through them under Redux; on the
    /// cartridge it stops at them, as its bomb block breaks only to a spin jump's screw attack ($84:CE83), which breaks
    /// through them either way.
    /// </summary>
    [Check]
    public void UnderReduxAWallJumpsScrewAttackBreaksBombBlocks()
    {
        Expect.False(BreaksBombBlocks(wallJump: true, redux: false), "on the cartridge a wall jump's screw attack breaks no bomb block");
        Expect.True(BreaksBombBlocks(wallJump: true, redux: true), "under Redux a wall jump's screw attack breaks one");
        Expect.True(BreaksBombBlocks(wallJump: false, redux: false), "on the cartridge a spin jump's screw attack breaks one");
        Expect.True(BreaksBombBlocks(wallJump: false, redux: true), "and under Redux");
    }

    /// <summary>
    /// Whether her screw attack, in a wall jump or a spin jump begun in the air and held toward a column of bomb blocks
    /// beside her, breaks one of them within <see cref="Most"/> updates.
    /// </summary>
    /// <param name="wallJump">Whether it is a wall jump she is put in, not a spin jump.</param>
    /// <param name="redux">Whether Redux's physics is on.</param>
    private static bool BreaksBombBlocks(bool wallJump, bool redux)
    {
        var rows = new string[32];
        for (int row = 0; row < 32; row++)
            rows[row] = string.Concat(Enumerable.Range(0, 32).Select(column => row == 31 ? '#' : column == 14 ? 'B' : '.'));
        var room = new GlitchRoom($"redux_bomb_blocks_{wallJump}_{redux}", rows)
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['B'] = new() { ["kind"] = "block", ["block"] = "blocks/bomb_block_respawning_break1x1.json" },
            },
        };
        using var play = redux ? ReduxPlays.Play(room, PixelPosition.FromWhole(192, 300), Profile) : ReduxPlays.Play(room, PixelPosition.FromWhole(192, 300));
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.ScrewAttack);
        samus.ChangeState(wallJump ? new WallJumpingState() : new SpinJumpingState());
        play.HoldAlready(GameAction.Jump);
        var column = new PixelRect(14 * 16, 0, 16, 31 * 16);
        int blocks = play.Room.Terrain.BlocksIn(column).Count;
        for (int update = 0; update < Most && samus.State is WallJumpingState or SpinJumpingState; update++)
        {
            play.Step(GameAction.Jump, GameAction.Right);
            if (play.Room.Terrain.BlocksIn(column).Count < blocks)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Under Redux an eye door's spit bursts as its eye is destroyed: the patch fixes the cartridge's write to another
    /// shot's place ($86:B704), by its own code for the spit (code/eye_door_spit.luau).
    /// </summary>
    [Check]
    public void UnderReduxAnEyeDoorsSpitBurstsWithItsEye()
    {
        (int flownOn, bool burst) = EyeDoorRuns.KillAnEyeDoorUnderItsSpit(Profile);
        Expect.True(burst, $"the spit bursts as its eye is destroyed, flying on {flownOn} updates");
    }

    /// <summary>
    /// Leaving a screw attack's spin in the air at full boost, the speed booster's glow goes on from the place the screw
    /// attack's left in the colourings they share. On the cartridge, where that is past the boost's four, she shows for
    /// four updates the colours its table reads past its end ($91:DA89); under Redux it goes no further than its last.
    /// Spins of different lengths leave the place at each of the screw attack's six.
    /// </summary>
    [Check]
    public void UnderReduxTheSpeedGlowKeepsToItsColoursOutOfAScrewAttack()
    {
        Expect.Equal("4 4", string.Join(" ", BoostRuns.PastEndUpdates(mod: null)), "on the cartridge each of the two colourings past the end shows for four updates");
        Expect.Equal("", string.Join(" ", BoostRuns.PastEndUpdates(Profile)), "under Redux none shows");
    }

    /// <summary>
    /// Out of a screw attack's spin the speed booster's glow begins at the place after the one the screw attack's showed
    /// last, as the cartridge's does, but at places four and five shows the last of the boost's four colourings.
    /// </summary>
    [Check]
    public void UnderReduxTheSpeedGlowBeginsNoFurtherThanItsLastColouring() =>
        Expect.Equal("1 2 3 3 3 0 1 2", BoostRuns.FirstSpeedColourings(Profile));

    /// <summary>
    /// Under Redux, which keeps her boost as she turns from a wall in a spin, a wall jump at full boost keeps her
    /// colours as they are ($91:D9B2): her boost's glow, still rising as she leaves the wall, does not move on.
    /// </summary>
    [Check]
    public void UnderReduxAWallJumpAtFullBoostKeepsHerColours()
    {
        // She reaches full boost 56 pixels short of the wall, so her glow is still rising as she meets it.
        (GlitchPlay play, _) = BoostRuns.SpinToAWall(Profile, "redux_wall_jump_glow", 1653);
        using (play)
        {
            Samus samus = play.Samus;
            string ready = samus.Colours.Suit;
            var shown = new List<string>();
            for (int update = 0; update < 12; update++)
            {
                play.Step(GameAction.Left, GameAction.Jump);
                Expect.True(samus.State is WallJumpingState && samus.IsBoosting, $"she wall jumps at full boost: {samus.State.GetType().Name}");
                shown.Add(samus.Colours.Suit);
            }

            Expect.True(ready.StartsWith("speed_booster_", StringComparison.Ordinal), $"her boost glows as she turns: {ready}");
            Expect.Equal(string.Join(" ", Enumerable.Repeat(ready, 12)), string.Join(" ", shown), "her colours through the wall jump");
        }
    }

    /// <summary>Her launch speeds with a dash of 3.75 pixels: a jump's and a wall jump's, the speed booster off and on.</summary>
    /// <param name="profile">Whether Redux's physics is on.</param>
    private static (Pixels Plain, Pixels Boosted, Pixels Wall, Pixels BoostedWall) Launches(bool profile)
    {
        using var play = profile ? ReduxPlays.Play("redux_launch", Profile) : ReduxPlays.Play("redux_launch");
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.BeGivenDash(Pixels.FromParts(3, 0xC000));
        samus.Inventory.Switch(Equipment.SpeedBooster, on: false);
        Pixels plain = samus.LaunchSpeed(offWall: false, Player.Jumping), wall = samus.LaunchSpeed(offWall: true, Player.Jumping);
        samus.Inventory.Switch(Equipment.SpeedBooster, on: true);
        return (plain, samus.LaunchSpeed(offWall: false, Player.Jumping), wall, samus.LaunchSpeed(offWall: true, Player.Jumping));
    }

    /// <summary>
    /// Has her fall from high in a plain room, holding the way she faces, until she lands: her speed across as she
    /// lands, the same after an update with nothing held, and how far she moved across in that update.
    /// </summary>
    /// <param name="redux">Whether Redux's physics is on.</param>
    private static (Pixels Landed, Pixels AfterSettling, int MovedSettling) LandFromAFall(bool redux)
    {
        using var play = redux ? ReduxPlays.Play("redux_landing", Profile) : ReduxPlays.Play("redux_landing");
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(48, 96);
        samus.ChangeState(new FallingState());
        for (int update = 1; update <= Most; update++)
        {
            play.Step(GameAction.Right);
            if (samus.State is not StandingState)
                continue;
            Pixels landed = samus.Velocity.X;
            int x = samus.Position.X.Whole;
            play.Step();
            return (landed, samus.Velocity.X, samus.Position.X.Whole - x);
        }

        throw new CheckFailedException($"She did not land within {Most} updates (Redux {redux}).");
    }

    /// <summary>Has her fall from high in a plain room for a few updates, then press jump: the state she is then in.</summary>
    /// <param name="redux">Whether Redux's physics is on.</param>
    private static PlayerState PressJumpInAFall(bool redux)
    {
        using var play = redux ? ReduxPlays.Play("redux_respin", Profile) : ReduxPlays.Play("redux_respin");
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(48, 48);
        samus.ChangeState(new FallingState());
        for (int update = 0; update < 4; update++)
            play.Step();
        play.Step(GameAction.Jump);
        return samus.State;
    }

    /// <summary>The one of several media with a name; none or two with it fail the check.</summary>
    /// <param name="mediums">What her values give for each medium she moves in.</param>
    /// <param name="name">The medium's name, as her data file gives it.</param>
    private static PlayerMedium Of(IEnumerable<PlayerMedium> mediums, string name) => mediums.Single(medium => medium.MediumName == name);
}
