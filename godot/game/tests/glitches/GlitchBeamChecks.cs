using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>The glitch beams: Spazer and Plasma switched on together (#2712).</summary>
public sealed class GlitchBeamChecks
{
    /// <summary>
    /// The Murder Beam (#4115; Classic #399, <c>VerifyMurderBeam</c>): every beam switched on, Charge among them, Samus
    /// standing facing left, a charged shot let go. It "will simply remain in the location from where it's fired":
    /// its hit is the cartridge's 200, and it stays where it was launched, unseen, through 16 updates and beyond. A
    /// large Dessgeega (800) put on it, held off its own movement, takes 200, and 200 again once it can be struck
    /// again, and the shot outlasts both, as Classic's ordinary enemy of 1,000 did.
    /// </summary>
    [Check]
    public void TheMurderBeamStaysWhereItIsFiredAndStrikesAgain()
    {
        GlitchRoom room = GlitchRoom.Open("murder_beam", 16, 16, (_, row) => row >= 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), Facing.Left);
        Samus samus = play.Samus;
        foreach (string beam in new[] { Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam })
            samus.Inventory.Grant(beam);
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int update = 0; update < 200 && !samus.Weapons.IsCharged; update++)
            play.Step(GameAction.Attack);
        Expect.True(samus.Weapons.IsCharged, "the beam is charged");
        play.Step();

        Projectile shot = play.Room.Projectiles.Single(projectile => projectile.Launcher == samus);
        Expect.Equal(200, shot.Hit.Damage, "the Murder Beam's hit");
        PixelPosition fired = shot.Position;
        for (int update = 0; update < 16; update++)
        {
            play.Step();
            Expect.False(shot.HasEnded, $"update {update}: the shot is still there");
            Expect.Equal(fired, shot.Position, $"update {update}: the shot stays where it was launched");
        }

        // She stands across the room, out of the Dessgeega's reach: the shot stays where it was fired without her.
        samus.Position = new PixelPosition(Pixels.FromWhole(224), samus.Position.Y);
        Enemy hopper = ResourceLoader.Load<PackedScene>("res://game/enemies/hopper/hopper.tscn").Instantiate<Enemy>();
        hopper.DataFile = "enemies/dessgeega_large.json";
        hopper.Position = fired;
        Expect.True(play.Room.Spawn(hopper), "the Dessgeega placed");
        hopper.HoldOff(100_000);
        var healths = new List<int> { hopper.Health.Current };
        for (int update = 0; update < 200 && healths.Count < 3; update++)
        {
            play.Step();
            if (hopper.Health.Current != healths[^1])
                healths.Add(hopper.Health.Current);
        }

        Expect.Equal("800,600,400", string.Join(",", healths), "the Dessgeega's health, each time the shot strikes it");
        Expect.False(shot.HasEnded, "the shot outlasts both strikes");
    }
}
