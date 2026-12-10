using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Heavy Physics (#4820), the REDUX page's WEIGHT: the option and TAS SYNC decide whether it
/// holds; its mediums, alone and over Redux's physics; the limit of her fall; and her bombs' fuse.
/// </summary>
public sealed class ReduxWeightChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>Each of the REDUX page's options holds alone, with its own option on, and none under TAS SYNC.</summary>
    [Check]
    public void EachReduxOptionHoldsByItself()
    {
        using var play = ReduxPhysicsChecks.Play("redux_each_option");
        Samus samus = play.Samus;
        Dictionary<string, string> home = play.Session.Options.Settings;
        Expect.False(samus.IsOnReduxPhysics || samus.IsOnReduxWeight || samus.IsOnReduxCooldown, "all off by default");
        PlayerSettings.ReduxWeight.Set(home, true);
        Expect.True(samus.IsOnReduxWeight && !samus.IsOnReduxPhysics && !samus.IsOnReduxCooldown, "WEIGHT alone");
        PlayerSettings.ReduxWeight.Set(home, false);
        PlayerSettings.ReduxCooldown.Set(home, true);
        Expect.True(samus.IsOnReduxCooldown && !samus.IsOnReduxPhysics && !samus.IsOnReduxWeight, "WEAPON COOLDOWN alone");
        PlayerSettings.ReduxWeight.Set(home, true);
        PlayerSettings.ReduxPhysics.Set(home, true);
        Expect.True(samus.IsOnReduxPhysics && samus.IsOnReduxWeight && samus.IsOnReduxCooldown, "all three");
        PlayerSettings.TasSync.Set(home, true);
        Expect.False(samus.IsOnReduxPhysics || samus.IsOnReduxWeight || samus.IsOnReduxCooldown, "all set aside under TAS SYNC");
    }

    /// <summary>Heavy Physics' mediums carry the patch's values, and her own, the cartridge's, are left as they were.</summary>
    [Check]
    public void HeavyMediumsCarryThePatchsValues()
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_mediums");
        Samus samus = play.Samus;
        var heavy = ReduxWeight.MediumsFrom(samus.Mediums);
        PlayerMedium air = Of(heavy, PlayerMedium.Air);

        Expect.Equal(0x3400 / 65536.0, air.Gravity);
        Expect.Equal(6.875, air.JumpSpeed);
        Expect.Equal(9.0, air.BoostedJumpSpeed);
        Expect.Equal(7.625, air.WallJumpSpeed);
        Expect.Equal(8.5, air.BoostedWallJumpSpeed);
        Expect.Equal(3.75, air.Speeds["bomb_jump"]);
        Expect.Equal("2.25 2.375 2 2 3.25 3.375", string.Join(" ",
            new[] { "jumping", "spin_jumping", "falling", "crawling_in_air", "crawling_jumping", "wall_jumping" }.Select(state => air.MovesFor(state).TopSpeed)));
        Expect.Equal(2, Of(heavy, "water").PictureHold);
        Expect.Equal(2.75, Of(heavy, "lava").JumpSpeed);
        foreach (PlayerMedium medium in heavy)
            Expect.Equal(7.0, medium.FallSpeedLimit);

        PlayerMedium own = Of(samus.Mediums, PlayerMedium.Air);
        Expect.Equal(4.875, own.JumpSpeed);
        Expect.Equal(5.0, own.FallSpeedLimit);
        Expect.Equal(1.25, own.MovesFor("jumping").TopSpeed);
    }

    /// <summary>
    /// With Redux's physics too, Heavy Physics' values are written over the physics', which keep what Heavy Physics
    /// does not write; and the medium she moves in is that.
    /// </summary>
    [Check]
    public void WithThePhysicsHeavyValuesAreWrittenOverTheirs()
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_over_physics");
        Samus samus = play.Samus;
        var both = ReduxWeight.MediumsFrom(ReduxPhysics.MediumsFrom(samus.Mediums));
        PlayerMedium air = Of(both, PlayerMedium.Air);
        Expect.Equal(3.25, air.MovesFor("crawling_jumping").TopSpeed);
        Expect.Equal(1.0, air.Speeds["space_jump_least_fall"]);
        Expect.Equal(2, Of(both, "water").PictureHold);
        Expect.Equal(3.75, Of(both, "lava").JumpSpeed);

        PlayerSettings.ReduxPhysics.Set(play.Session.Options.Settings, true);
        PlayerSettings.ReduxWeight.Set(play.Session.Options.Settings, true);
        play.Step();
        Expect.Equal(0x3400 / 65536.0, samus.Medium.Gravity);
        Expect.Equal(1.0, samus.Medium.Speeds["space_jump_least_fall"]);
        Expect.Equal(3.25, samus.Medium.MovesFor("crawling_jumping").TopSpeed);
    }

    /// <summary>Under Heavy Physics her fall stops gaining speed at seven whole pixels an update; on the cartridge at five.</summary>
    [Check]
    public void HerFallStopsGainingAtSevenUnderHeavyPhysics()
    {
        Expect.Equal(7, FastestFall(heavy: true));
        Expect.Equal(5, FastestFall(heavy: false));
    }

    /// <summary>Under Heavy Physics a bomb and a power bomb she lays have a fuse of fifty updates; on the cartridge sixty.</summary>
    [Check]
    public void HerBombsFusesAreFiftyUnderHeavyPhysics()
    {
        Expect.Equal((50, 50), FusesLaid(heavy: true));
        Expect.Equal((60, 60), FusesLaid(heavy: false));
    }

    /// <summary>
    /// A bomb laid under her throws her with the same fuse left as on the cartridge, so under Heavy Physics, its fuse ten
    /// updates shorter, ten updates sooner.
    /// </summary>
    [Check]
    public void UnderHeavyPhysicsHerBombThrowsHerTenUpdatesSooner()
    {
        Expect.Equal(UpdatesToBombJump(heavy: false) - 10, UpdatesToBombJump(heavy: true));
    }

    /// <summary>Has her fall from high in a tall plain room until she lands: the most whole pixels of speed down she reached.</summary>
    private static int FastestFall(bool heavy)
    {
        using var play = ReduxPhysicsChecks.Play(GlitchRoom.Open("redux_heavy_fall", 16, 40, (_, row) => row == 38), PixelPosition.FromWhole(128, 587));
        PlayerSettings.ReduxWeight.Set(play.Session.Options.Settings, heavy);
        Samus samus = play.Samus;
        samus.Position = PixelPosition.FromWhole(128, 48);
        samus.ChangeState(new FallingState());
        int fastest = 0;
        for (int update = 1; update <= Most; update++)
        {
            play.Step();
            if (samus.State is StandingState)
                return fastest;
            fastest = Math.Max(fastest, samus.Velocity.Y.Whole);
        }

        throw new CheckFailedException($"She did not land within {Most} updates (Heavy Physics {heavy}).");
    }

    /// <summary>Lays a bomb and then a power bomb through her weapons, curled up: the fuse each was laid with.</summary>
    private static (int Bomb, int PowerBomb) FusesLaid(bool heavy)
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_fuses");
        PlayerSettings.ReduxWeight.Set(play.Session.Options.Settings, heavy);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.Bombs);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        samus.ChangeState(new CrawlingState());
        Expect.True(samus.Weapons.Fire(samus, samus.Weapons.Named(Arsenal.Bomb), charged: false), "the bomb is laid");
        Bomb bomb = play.Room.Projectiles.OfType<Bomb>().Single();
        int bombFuse = bomb.UpdatesLeft;
        samus.Weapons.SetWait(0);
        Expect.True(samus.Weapons.Fire(samus, samus.Weapons.Named(Arsenal.PowerBomb), charged: false), "the power bomb is laid");
        return (bombFuse, play.Room.Projectiles.OfType<PowerBomb>().Single().FuseUpdates);
    }

    /// <summary>Curls her up, lays a bomb under her by the attack, and counts the updates until it throws her.</summary>
    private static int UpdatesToBombJump(bool heavy)
    {
        using var play = ReduxPhysicsChecks.Play("redux_heavy_bomb_jump");
        PlayerSettings.ReduxWeight.Set(play.Session.Options.Settings, heavy);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.Bombs);
        samus.ChangeState(new CrawlingState());
        for (int update = 0; update < 8; update++)
            play.Step();
        play.Step([GameAction.Attack]);
        Expect.True(play.Room.Projectiles.OfType<Bomb>().Any(), "the bomb is laid");
        for (int update = 1; update <= Most; update++)
        {
            play.Step();
            if (samus.State is BombJumpingState)
                return update;
        }

        throw new CheckFailedException($"Her bomb did not throw her within {Most} updates (Heavy Physics {heavy}).");
    }

    private static PlayerMedium Of(IEnumerable<PlayerMedium> mediums, string name) => mediums.Single(medium => medium.MediumName == name);
}
