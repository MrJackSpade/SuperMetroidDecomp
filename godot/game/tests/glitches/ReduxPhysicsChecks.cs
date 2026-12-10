using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's physics (#4291): the option and TAS SYNC decide whether they hold; Redux's values and mediums;
/// and the rules of landing, respinning and jumping off the ground that it changes.
/// </summary>
public sealed class ReduxPhysicsChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>Redux's physics hold only with the option on, and never under TAS SYNC.</summary>
    [Check]
    public void TheyHoldOnlyWithTheOptionOnAndNotUnderTasSync()
    {
        using var play = Play("redux_option");
        Samus samus = play.Samus;
        Expect.False(samus.IsOnReduxPhysics, "off by default");
        Expect.True(samus.WallJumpGoesOnUnsteered && samus.AttackEndsSafety && !samus.KeepsSpeedOffFloor, "off, she moves as on the cartridge");
        PlayerSettings.ReduxPhysics.Set(play.Session.Options.Settings, true);
        Expect.True(samus.IsOnReduxPhysics, "on with the option");
        Expect.True(!samus.WallJumpGoesOnUnsteered && !samus.AttackEndsSafety && samus.KeepsSpeedOffFloor, "on, she moves as Redux has her");
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        Expect.False(samus.IsOnReduxPhysics, "set aside under TAS SYNC");
    }

    /// <summary>Redux's mediums carry the patch's values, and her own, the cartridge's, are left as they were.</summary>
    [Check]
    public void ReduxsMediumsCarryThePatchsValues()
    {
        using var play = Play("redux_mediums");
        Samus samus = play.Samus;
        PlayerMedium Of(IEnumerable<PlayerMedium> mediums, string name) => mediums.Single(medium => medium.MediumName == name);
        var redux = ReduxPhysics.MediumsFrom(samus.Mediums);
        PlayerMedium air = Of(redux, PlayerMedium.Air), water = Of(redux, "water"), lava = Of(redux, "lava"), acid = Of(redux, "acid");

        Expect.Equal(4, water.PictureHold);
        Expect.Equal(2.25, water.WallJumpSpeed);
        Expect.Equal(2.5, water.BoostedWallJumpSpeed);
        Expect.Equal(1.0625, water.Speeds["bomb_jump"]);
        Expect.Equal(1.75, water.MovesFor("running").TopSpeed);
        Expect.Equal(0x1000 / 65536.0, water.MovesFor("running").Acceleration);
        Expect.Equal(3.75, lava.JumpSpeed);
        Expect.Equal(4.5, acid.BoostedJumpSpeed);
        Expect.Equal(2.0625, acid.Speeds["bomb_jump"]);
        Expect.Equal(2.25, air.MovesFor("crawling_jumping").TopSpeed);
        foreach (PlayerMedium medium in redux)
        {
            Expect.Equal(1.0, medium.Speeds["space_jump_least_fall"]);
            Expect.Equal(8.0, medium.Speeds["space_jump_most_fall"]);
            Expect.Equal(4.0, medium.MovesFor("bomb_jumping").TopSpeed);
        }

        Expect.Equal(3, Of(samus.Mediums, "water").PictureHold);
        Expect.Equal(2.75, Of(samus.Mediums, "lava").JumpSpeed);
        Expect.Equal(2.5, Of(samus.Mediums, PlayerMedium.Air).Speeds["space_jump_least_fall"]);
    }

    /// <summary>
    /// Redux's arithmetic: a backflip's lift by its count, the spring ball's roll by her dash, and sand's pull by
    /// what it is and how she moves.
    /// </summary>
    [Check]
    public void ReduxsLiftRollAndSandAreThePatchs()
    {
        Expect.Equal("0 5 5 5 5 3 3 0 0", string.Join(" ", new[] { 0, 1, 2, 3, 4, 5, 0x24, 0x25, 0x40 }.Select(ReduxPhysics.BackflipLift)));
        Expect.Equal(116, Enumerable.Range(1, 0x40).Sum(ReduxPhysics.BackflipLift));
        Expect.Equal("3 2 1 1 7 4", string.Join(" ",
            new[] { (0, false), (1, false), (2, false), (5, false), (0, true), (3, true) }.Select(each => ReduxPhysics.RollPictureLength(each.Item1, each.Item2))));

        Pixels pull = Pixels.FromNumber(1.125), limit = Pixels.FromNumber(2.5);
        Expect.Equal((Pixels.Zero, Pixels.FromWhole(6)), ReduxPhysics.SandPull(ReduxPhysics.QuicksandSurfaceBlock, moving: true, eased: false, Pixels.FromWhole(2), limit));
        Expect.Equal((Pixels.FromParts(0, 256), Pixels.FromWhole(6)), ReduxPhysics.SandPull(ReduxPhysics.QuicksandSurfaceBlock, moving: true, eased: true, Pixels.FromWhole(2), limit));
        Expect.Equal((pull, Pixels.FromWhole(6)), ReduxPhysics.SandPull(ReduxPhysics.QuicksandSurfaceBlock, moving: false, eased: false, pull, limit));
        Expect.Equal((Pixels.Zero, limit), ReduxPhysics.SandPull(ReduxPhysics.FastSandfallBlock, moving: true, eased: false, Pixels.FromNumber(1.75), limit));
        Expect.Equal((pull, limit), ReduxPhysics.SandPull("blocks/air_slow_sandfall.json", moving: true, eased: false, pull, limit));
    }

    /// <summary>
    /// Under Redux a jump off the ground with the speed booster adds exactly half her dash, carried as any sum; on the
    /// cartridge half its whole pixels and all its part of a pixel, with nothing carried.
    /// </summary>
    [Check]
    public void AJumpAddsHalfHerDashCarriedUnderRedux()
    {
        using var play = Play("redux_launch");
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.BeGivenDash(Pixels.FromParts(3, 0xC000));
        samus.Inventory.Switch(Equipment.SpeedBooster, on: false);
        Pixels plain = samus.LaunchSpeed(offWall: false, Player.Jumping);
        samus.Inventory.Switch(Equipment.SpeedBooster, on: true);
        Pixels cartridge = samus.LaunchSpeed(offWall: false, Player.Jumping);
        Expect.Equal(Pixels.FromParts(plain.Whole + 1, (plain.Fraction + 0xC000) % Pixels.FractionsPerPixel), cartridge);
        PlayerSettings.ReduxPhysics.Set(play.Session.Options.Settings, true);
        Expect.Equal(plain + Pixels.FromParts(1, 0xE000), samus.LaunchSpeed(offWall: false, Player.Jumping));
        samus.Inventory.Switch(Equipment.SpeedBooster, on: false);
        Pixels wall = samus.LaunchSpeed(offWall: true, Player.Jumping);
        samus.Inventory.Switch(Equipment.SpeedBooster, on: true);
        Expect.Equal(Pixels.FromParts(wall.Whole + 1, (wall.Fraction + 0xC000) % Pixels.FractionsPerPixel), samus.LaunchSpeed(offWall: true, Player.Jumping));
    }

    /// <summary>
    /// Landing out of a fall aiming level with speed across, under Redux she keeps that speed and holds still while she
    /// settles; on the cartridge the landing brings it to rest.
    /// </summary>
    [Check]
    public void UnderReduxSheHoldsStillLandingWithHerSpeed()
    {
        (Pixels landed, Pixels afterSettling, int movedSettling) = LandFromAFall(redux: true);
        Expect.True(!landed.IsZero, $"under Redux her speed across is kept as she lands: {landed}");
        Expect.Equal(landed, afterSettling);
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

    /// <summary>A rule-bound spike's rule is Redux's: it holds while Redux's physics do.</summary>
    [Check]
    public void TheWreckedShipsSpikesHurtUnderReduxAlone()
    {
        using var play = Play("redux_spikes");
        Expect.False(play.Samus.HoldsRule(ReduxPhysics.Rule), "off, the unpowered spikes hurt nothing");
        PlayerSettings.ReduxPhysics.Set(play.Session.Options.Settings, true);
        Expect.True(play.Samus.HoldsRule(ReduxPhysics.Rule), "on, they hurt");
        Expect.Throws<InvalidOperationException>(() => play.Samus.HoldsRule("no_such_rule"));
    }

    /// <summary>
    /// Has her fall from high in a plain room, holding the way she faces, until she lands: her speed across as she
    /// lands, the same after an update with nothing held, and how far she moved across in that update.
    /// </summary>
    private static (Pixels Landed, Pixels AfterSettling, int MovedSettling) LandFromAFall(bool redux)
    {
        using var play = Play("redux_landing");
        PlayerSettings.ReduxPhysics.Set(play.Session.Options.Settings, redux);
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
    private static PlayerState PressJumpInAFall(bool redux)
    {
        using var play = Play("redux_respin");
        PlayerSettings.ReduxPhysics.Set(play.Session.Options.Settings, redux);
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(48, 48);
        samus.ChangeState(new FallingState());
        for (int update = 0; update < 4; update++)
            play.Step();
        play.Step(GameAction.Jump);
        return samus.State;
    }

    /// <summary>Play in a plain room, with TAS SYNC off, which the checks' play has on as the harnesses that play recordings do.</summary>
    internal static GlitchPlay Play(string name) => Play(GlitchRoom.Open(name, 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171));

    /// <summary>Play in <paramref name="room"/>, Samus standing at <paramref name="at"/>, with TAS SYNC off.</summary>
    internal static GlitchPlay Play(GlitchRoom room, PixelPosition at)
    {
        var play = new GlitchPlay(room, at, Facing.Right);
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, false);
        return play;
    }
}
