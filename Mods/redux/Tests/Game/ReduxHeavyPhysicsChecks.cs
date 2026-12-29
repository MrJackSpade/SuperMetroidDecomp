using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// Super Metroid Redux's Heavy Physics (#4820) as a physics profile (#4859), the project's mod <c>redux</c> with its option
/// HEAVY PHYSICS on:
/// its mediums, alone and laid over Redux's physics; the limit of her fall; and her bombs' fuse.
/// </summary>
public sealed class ReduxHeavyPhysicsChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its Heavy Physics on and its other options off.</summary>
    private static readonly ProjectMod Profile = new("redux", "heavy_physics");

    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>Heavy Physics' profile gives her mediums the patch's values; the game's own are the cartridge's.</summary>
    [Check]
    public void HeavyMediumsCarryThePatchsValues()
    {
        using (var play = ReduxPlays.Play("redux_heavy_mediums", Profile))
        {
            IReadOnlyList<PlayerMedium> heavy = play.Samus.Mediums;
            PlayerMedium air = Of(heavy, PlayerMedium.Air);
            Expect.Equal(0x3400 / 65536.0, air.Gravity.ToNumber());
            Expect.Equal(6.875, air.JumpSpeed.ToNumber());
            Expect.Equal(9.0, air.BoostedJumpSpeed.ToNumber());
            Expect.Equal(7.625, air.WallJumpSpeed.ToNumber());
            Expect.Equal(8.5, air.BoostedWallJumpSpeed.ToNumber());
            Expect.Equal(3.75, air.Speeds["bomb_jump"].ToNumber());
            Expect.Equal("2.25 2.375 2 2 3.25 3.375", string.Join(" ",
                new[] { "jumping", "spin_jumping", "falling", "crawling_in_air", "crawling_jumping", "wall_jumping" }.Select(state => air.MovesFor(state).Top.ToNumber())));
            Expect.Equal(2, Of(heavy, "water").PictureHold);
            Expect.Equal(2.75, Of(heavy, "lava").JumpSpeed.ToNumber());
            foreach (PlayerMedium medium in heavy)
                Expect.Equal(7.0, medium.FallSpeedLimit.ToNumber());
        }

        using (var play = ReduxPlays.Play("redux_heavy_cartridge"))
        {
            PlayerMedium own = Of(play.Samus.Mediums, PlayerMedium.Air);
            Expect.Equal(4.875, own.JumpSpeed.ToNumber());
            Expect.Equal(5.0, own.FallSpeedLimit.ToNumber());
            Expect.Equal(1.25, own.MovesFor("jumping").Top.ToNumber());
        }
    }

    /// <summary>
    /// Laid over Redux's physics, Heavy Physics' values hold where both give one, as the patch is laid over Redux, and the
    /// physics' hold where Heavy Physics gives none; and the medium she moves in is that.
    /// </summary>
    [Check]
    public void OverThePhysicsHeavyValuesHoldWhereBothGiveOne()
    {
        using var play = ReduxPlays.Play("redux_heavy_over_physics", new ProjectMod("redux", "heavy_physics", "physics"));
        IReadOnlyList<PlayerMedium> both = play.Samus.Mediums;
        PlayerMedium air = Of(both, PlayerMedium.Air);
        Expect.Equal(3.25, air.MovesFor("crawling_jumping").Top.ToNumber());
        Expect.Equal(1.0, air.Speeds["space_jump_least_fall"].ToNumber());
        Expect.Equal(2, Of(both, "water").PictureHold);
        Expect.Equal(3.75, Of(both, "lava").JumpSpeed.ToNumber());
        Expect.True(play.Samus.Decides(PlayerDecisions.RollingBuildsDash), "the physics' rules hold under Heavy Physics");

        play.Step();
        Expect.Equal(0x3400 / 65536.0, play.Samus.Medium.Gravity.ToNumber());
        Expect.Equal(1.0, play.Samus.Medium.Speeds["space_jump_least_fall"].ToNumber());
        Expect.Equal(3.25, play.Samus.Medium.MovesFor("crawling_jumping").Top.ToNumber());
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

    /// <summary>The project's mods a play with Heavy Physics or without has.</summary>
    /// <param name="heavy">Whether HEAVY PHYSICS is on; without it no mod is laid.</param>
    private static ProjectMod[] Profiles(bool heavy) => heavy ? [Profile] : [];

    /// <summary>Has her fall from high in a tall plain room until she lands: the most whole pixels of speed down she reached.</summary>
    /// <param name="heavy">Whether HEAVY PHYSICS is on.</param>
    private static int FastestFall(bool heavy)
    {
        using var play = ReduxPlays.Play(GlitchRoom.Open("redux_heavy_fall", 16, 40, (_, row) => row == 38), PixelPosition.FromWhole(128, 587), Profiles(heavy));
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
    /// <param name="heavy">Whether HEAVY PHYSICS is on.</param>
    /// <returns>Each fuse in updates.</returns>
    private static (int Bomb, int PowerBomb) FusesLaid(bool heavy)
    {
        using var play = ReduxPlays.Play("redux_heavy_fuses", Profiles(heavy));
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
    /// <param name="heavy">Whether HEAVY PHYSICS is on.</param>
    private static int UpdatesToBombJump(bool heavy)
    {
        using var play = ReduxPlays.Play("redux_heavy_bomb_jump", Profiles(heavy));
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

    /// <summary>The one of several media with a name; none or two with it fail the check.</summary>
    /// <param name="mediums">What her values give for each medium she moves in.</param>
    /// <param name="name">The medium's name, as her data file gives it.</param>
    private static PlayerMedium Of(IEnumerable<PlayerMedium> mediums, string name) => mediums.Single(medium => medium.MediumName == name);
}
