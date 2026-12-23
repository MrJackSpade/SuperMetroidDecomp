using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>
/// A Bang, which no room of the game places and a mod may (#5472), does in a made-up room what the cartridge's code for it
/// does ($A3:BAB3 to $A3:BF7C), the shot it bursts with among it.
/// </summary>
public sealed class BangChecks
{
    /// <summary>How many of a pixel's 65536ths it goes an update along a straight line for each 256th of a pixel of its speed.</summary>
    private const int Share = 127;

    /// <summary>How many updates its core's first growing plays, the last of them the one its end is heard on.</summary>
    private const int FirstGrowing = 39;

    /// <summary>How many updates its core's last growing plays, the last of them the one its end is heard on.</summary>
    private const int LastGrowing = 43;

    /// <summary>Where Samus stands, on a ledge at the room's top left.</summary>
    private static readonly PixelPosition OnLedge = PixelPosition.FromWhole(40, 75);

    /// <summary>
    /// It waits 16 updates, aims on the next, and then drifts toward where Samus was, its speed growing every 5 updates by
    /// what itself grows by 22 256ths of a pixel, until it is no less than the most it gathers to.
    /// </summary>
    [Check]
    public void ABangDriftsTowardSamusAsTheCartridgeReckons()
    {
        using GlitchPlay play = Begin("bang_drift", PixelPosition.FromWhole(200, 75), chases: true, out Bang bang);
        long across = 200L * Pixels.FractionsPerPixel;
        int speed = 0, gain = 0, left = 5;
        for (int update = 1; update <= 100; update++)
        {
            play.Step();
            Expect.Equal(75, play.Samus.Position.Y.Whole, "she is level with it");
            if (update > 17)
            {
                int step = Share * speed;
                // A step left of whole pixels and no part goes a 65536th further, as the cartridge reverses it.
                across -= step > 0 && step % Pixels.FractionsPerPixel == 0 ? step + 1 : step;
                if (--left == 0)
                {
                    left = 5;
                    if (speed < 1023)
                    {
                        gain += 22;
                        speed += gain;
                    }
                }
            }

            Expect.Equal(new PixelPosition(Pixels.FromParts((int)(across >> 16), (int)(across & 65535)), Pixels.FromWhole(75)), bang.Position, $"update {update}");
        }
    }

    /// <summary>
    /// A shot knocks it the way the shot was going, for the one update the cartridge's fault leaves it, and does no harm. It
    /// grows, its core in the colours of Samus's beams until the update after it has gone on to idle at the next size.
    /// </summary>
    [Check]
    public void AShotKnocksABangAndSetsItGrowing()
    {
        using GlitchPlay play = Begin("bang_knock", PixelPosition.FromWhole(200, 120), chases: true, out Bang bang);
        play.Step();
        Expect.Equal(HitResult.Touched, Shoot(bang), "the shot is spent on it");
        Expect.Equal(bang.Health.Maximum, bang.Health.Current, "its health");
        ActorVisual core = bang.GetNode<ActorVisual>("Visual");
        PixelPosition knocked = PixelPosition.FromWhole(200, 120) + new PixelOffset(Pixels.FromParts(2, Share * 6 * 256 - 2 * Pixels.FractionsPerPixel), Pixels.Zero);
        for (int update = 1; update <= FirstGrowing + 2; update++)
        {
            play.Step();
            if (update <= 16)
                Expect.Equal(knocked, bang.Position, $"update {update}: knocked once, and still");
            Expect.Equal(update <= FirstGrowing ? "core_growing_0" : "core_idling_1", bang.Playing, $"update {update}");
            Expect.Equal(update <= FirstGrowing + 1, core.ShowsColours("samus"), $"update {update}: in her beams' colours");
        }
    }

    /// <summary>One that does not chase stays where it is, shot or not.</summary>
    [Check]
    public void ABangThatDoesNotChaseStaysWhereItIs()
    {
        PixelPosition at = PixelPosition.FromWhole(200, 120);
        using GlitchPlay play = Begin("bang_still", at, chases: false, out Bang bang);
        play.Steps(30);
        Expect.Equal(at, bang.Position, "unshot");
        Shoot(bang);
        play.Steps(30);
        Expect.Equal(at, bang.Position, "shot");
        Expect.Equal("core_growing_0", bang.Playing, "and it grows all the same");
    }

    /// <summary>
    /// Each shot takes it a stage on, growing or not, to its last growing, where a shot changes nothing more. When that has
    /// played it bursts, killed once.
    /// </summary>
    [Check]
    public void ABangShotThroughItsStagesBursts()
    {
        using GlitchPlay play = Begin("bang_burst", PixelPosition.FromWhole(200, 120), chases: false, out Bang bang);
        play.Step();
        for (int stage = 1; stage <= 9; stage++)
        {
            Shoot(bang);
            Expect.Equal($"core_{(stage % 2 == 0 ? "idling" : "growing")}_{stage / 2}", bang.Playing, $"after {stage} shots");
        }

        Expect.Equal(HitResult.Touched, Shoot(bang), "a shot more is spent on it");
        Expect.Equal("core_growing_4", bang.Playing, "and changes nothing");
        int killed = play.Room.EnemiesKilled;
        play.Steps(LastGrowing);
        Expect.True(!bang.IsDead, "it has just done growing");
        play.Step();
        Expect.True(bang.IsDead, "it bursts on its next turn");
        Expect.Equal(killed + 1, play.Room.EnemiesKilled, "it is killed once");
    }

    /// <summary>
    /// As it bursts it fires one shot of hers at Samus, level where she is level with it, with the damage of the nine hits
    /// that made it grow; the shot holds a place among her shots, lands on her and is gone.
    /// </summary>
    [Check]
    public void ABangBurstsWithAShotOfAllItTook()
    {
        using GlitchPlay play = Begin("bang_shot", PixelPosition.FromWhole(200, 75), chases: false, out Bang bang);
        play.Step();
        for (int stage = 1; stage <= 10; stage++)
            bang.TakeHit(new Hit(5, HitSide.Player, new HitKind(HitKinds.Beam)) { Direction = PixelOffset.FromWhole(1, 0) }, bang.GetNode<Collider>("Hurtbox"));
        play.Steps(LastGrowing);
        Expect.True(!Shots(play).Any(), "no shot before it bursts");
        string pool = play.Samus.Weapons.Named(Arsenal.Beam).Pool;
        int held = play.Samus.Weapons.PlacesCounted(pool);
        play.Step();
        Expect.True(bang.IsDead, "it has burst");
        Projectile shot = Shots(play).Single();
        Expect.Equal(45, shot.Hit.Damage, "the damage of the nine hits that made it grow");
        Expect.True(shot.Velocity.X.IsNegative && shot.Velocity.Y.IsZero, $"it flies level toward her: {shot.Velocity}");
        Expect.Equal(play.Samus, shot.Launcher, "it is hers");
        Expect.Equal(held + 1, play.Samus.Weapons.PlacesCounted(pool), "it holds a place among her shots");
        int energy = play.Samus.Inventory.Amount(Amounts.Energy);
        for (int update = 0; play.Samus.Inventory.Amount(Amounts.Energy) == energy; update++)
        {
            if (update == 120)
                throw new CheckFailedException("Its shot has not reached her.");
            play.Step();
        }

        Expect.Equal(play.Samus.EnergyLostTo(shot.Hit), energy - play.Samus.Inventory.Amount(Amounts.Energy), "what its shot takes from her");
        play.Steps(2);
        Expect.True(!Shots(play).Any(), "the shot is gone");
    }

    /// <summary>Samus's shots in the room that have not ended.</summary>
    /// <param name="play">The play the room is of.</param>
    private static IEnumerable<Projectile> Shots(GlitchPlay play) =>
        play.Room.Projectiles.Where(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile));

    /// <summary>Its shell shows its core's stage on the same update, and its electricity on the one after, as the cartridge's order of turns has them.</summary>
    [Check]
    public void ABangsElectricityComesAnUpdateAfterItsShell()
    {
        using GlitchPlay play = Begin("bang_parts", PixelPosition.FromWhole(200, 120), chases: false, out Bang bang);
        play.Step();
        ActorVisual shell = bang.GetNode<ActorVisual>("Shell"), electricity = bang.GetNode<ActorVisual>("Electricity");
        Expect.True(shell.Picture.Contains("bang_shell_size0_bright", StringComparison.Ordinal), $"its shell at first: {shell.Picture}");
        for (int shot = 0; shot < 7; shot++)
            Shoot(bang);
        play.Step();
        Expect.True(shell.Picture.Contains("bang_shell_size3_bright", StringComparison.Ordinal), $"its shell: {shell.Picture}");
        Expect.Equal("", electricity.Picture, "no electricity yet");
        play.Step();
        Expect.True(electricity.Picture.Contains("bang_electricity_upper_left_first", StringComparison.Ordinal), $"its electricity: {electricity.Picture}");
    }

    /// <summary>A shot of Samus's own beam grows it once and is gone.</summary>
    [Check]
    public void SamussBeamIsSpentOnABang()
    {
        using GlitchPlay play = Begin("bang_beam", PixelPosition.FromWhole(160, 200), chases: false, out Bang bang, samus: PixelPosition.FromWhole(60, 203));
        play.Steps(2);
        play.Step(GameAction.Attack);
        for (int update = 0; bang.Playing == "core_idling_0"; update++)
        {
            if (update == 60)
                throw new CheckFailedException("Her shot has not reached it.");
            play.Step();
        }

        Expect.Equal("core_growing_0", bang.Playing, "one shot, one stage");
        play.Steps(2);
        Expect.Equal("core_growing_0", bang.Playing, "and no more");
        Expect.True(!play.Room.Projectiles.Any(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile)), "the shot is gone");
    }

    /// <summary>Lands a shot of Samus's going right on the Bang, between updates, and gives what it answers.</summary>
    /// <param name="bang">The Bang.</param>
    private static HitResult Shoot(Bang bang) => bang.TakeHit(
        new Hit(20, HitSide.Player, new HitKind(HitKinds.Beam)) { Direction = PixelOffset.FromWhole(1, 0) }, bang.GetNode<Collider>("Hurtbox"));

    /// <summary>Begins play in a made-up room of 32 blocks by 16 with one Bang in it, not yet at its first turn, and a ledge at its top left for Samus.</summary>
    /// <param name="name">The room's name.</param>
    /// <param name="at">Where the Bang starts, its middle.</param>
    /// <param name="chases">Whether it goes after her.</param>
    /// <param name="bang">The Bang.</param>
    /// <param name="samus">Where Samus stands; on the ledge with null.</param>
    private static GlitchPlay Begin(string name, PixelPosition at, bool chases, out Bang bang, PixelPosition? samus = null)
    {
        Bang? made = null;
        GlitchRoom room = GlitchRoom.Open(name, 32, 16, (column, row) => row == 14 || (row == 6 && column < 5)) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/bang/bang.tscn").Instantiate<Bang>();
                (made.Position, made.Chases) = (at, chases);
                return [made];
            },
        };
        var play = new GlitchPlay(room, samus ?? OnLedge, Facing.Right);
        bang = made ?? throw new CheckFailedException("The Bang was not made.");
        return play;
    }
}
