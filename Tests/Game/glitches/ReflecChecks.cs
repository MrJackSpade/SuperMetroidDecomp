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
/// A Reflec, which no room of the game places and a mod may (#5472), does in a made-up room what the cartridge's code for it
/// does ($A3:DB0C to $A3:DD2D), a shot it has turned hurts Samus as the cartridge has it ($A0:9785), and a bomb's burst goes on
/// as the cartridge sends it ($90:BE00).
/// </summary>
public sealed class ReflecChecks
{
    /// <summary>The ways a shot may fly, in the order the cartridge's table has them.</summary>
    private static readonly (int Across, int Down)[] Flights = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];

    /// <summary>
    /// The cartridge's table ($A3:DCAE): for each of its four mirrors, the place among <see cref="Flights"/> each way a shot may
    /// fly is sent on by, or -1 for a shot that is not turned. Its two ways up and its two down are one here.
    /// </summary>
    private static readonly int[][] Table =
    [
        [-1, 7, 6, 5, -1, 3, 2, 1],
        [2, -1, 0, 7, 6, -1, 4, 3],
        [4, 3, -1, 1, 0, 7, -1, 5],
        [6, 5, 4, -1, 2, 1, 0, -1],
    ];

    /// <summary>
    /// Facing each of its eight ways it sends a beam, a missile and a super missile flying each of the eight ways on as the
    /// cartridge's table does, and spends the ones that fly along its face as duds. None harms it, and none lands on it for ten
    /// updates after.
    /// </summary>
    [Check]
    public void AReflecTurnsShotsAsTheCartridgesTableHasIt()
    {
        foreach (Reflec.Ways faces in Enum.GetValues<Reflec.Ways>())
        {
            using GlitchPlay play = Begin($"reflec_table_{faces}", PixelPosition.FromWhole(200, 120), faces, out Reflec reflec);
            play.Step();
            foreach (string kind in new[] { HitKinds.Beam, HitKinds.Missile, HitKinds.SuperMissile })
            {
                for (int flight = 0; flight < Flights.Length; flight++)
                {
                    string what = $"facing {faces}, a {kind} flying {Flights[flight]}";
                    int turned = Table[(int)faces % 4][flight];
                    Hit hit = ShotOf(kind, Flights[flight]);
                    Expect.Equal(turned < 0 ? HitResult.Dud : HitResult.TurnedBack, Land(reflec, hit), what);
                    if (turned >= 0)
                        Expect.Equal(Flights[turned], reflec.TurnedWay(hit), what);
                    for (int update = 0; update < 10; update++)
                    {
                        Expect.True(reflec.IsSafeFromHits, $"{what}: safe {update} updates after");
                        play.Step();
                    }

                    Expect.True(!reflec.IsSafeFromHits, $"{what}: and no longer");
                }
            }

            Expect.Equal(reflec.Health.Maximum, reflec.Health.Current, $"facing {faces}: its health");
        }
    }

    /// <summary>A bomb's burst is a dud on one that faces left, right, up and right or down and left.</summary>
    [Check]
    public void ABombIsADudOnAReflecThatSendsItNeitherRightNorDown()
    {
        foreach (Reflec.Ways faces in new[] { Reflec.Ways.Left, Reflec.Ways.Right, Reflec.Ways.UpRight, Reflec.Ways.DownLeft })
        {
            using GlitchPlay play = Begin($"reflec_bomb_{faces}", PixelPosition.FromWhole(200, 120), faces, out Reflec reflec);
            play.Step();
            Expect.Equal(HitResult.Dud, Land(reflec, ShotOf(HitKinds.Bomb, (0, 0))), $"facing {faces}");
        }
    }

    /// <summary>
    /// The burst of a bomb laid on one that faces up and left or down and right is sent to the right as a beam's explosion,
    /// and on one that faces up or down it is sent down as a missile's: from where it burst, at the speed the cartridge
    /// starts it at, gaining a missile's, for eighteen updates, in the bomb's own place and with the bomb's own hit. It is
    /// never turned on Samus.
    /// </summary>
    [Check]
    public void ABombsBurstIsSentRightOrDownByAReflec()
    {
        foreach ((Reflec.Ways faces, int across, int down) in new[]
                 {
                     (Reflec.Ways.UpLeft, 1, 0), (Reflec.Ways.DownRight, 1, 0), (Reflec.Ways.Up, 0, 1), (Reflec.Ways.Down, 0, 1),
                 })
        {
            string what = $"facing {faces}";
            PixelPosition at = PixelPosition.FromWhole(200, 120);
            using GlitchPlay play = Begin($"reflec_burst_{faces}", at, faces, out Reflec reflec);
            play.Step();
            Samus samus = play.Samus;
            WeaponStats bomb = samus.Weapons.Named(Arsenal.Bomb), missile = samus.Weapons.Named(Arsenal.Missile);
            samus.Weapons.Launch(samus, bomb, at, PixelVelocity.Zero, bomb.Projectile);
            for (int update = 0; !reflec.IsSafeFromHits; update++)
            {
                if (update == 70)
                    throw new CheckFailedException($"{what}: the bomb's burst has not met it.");
                play.Step();
            }

            Projectile sent = Shots(play).Single();
            Pixels start = Pixels.FromNumber(1.9375);
            PixelVelocity speed = samus.ShotVelocity(missile, new PixelVelocity(start * across, start * down), across, down);
            Expect.Equal(at, sent.Position, $"{what}: where it is sent from");
            Expect.Equal(speed, sent.Velocity, $"{what}: its speed");
            Expect.Equal(
                across != 0 ? "samus/shots/power/burst.json" : "samus/shots/missile_burst.json", sent.Settings.Timeline, $"{what}: what it shows");
            Expect.Equal(bomb.Damage, sent.Hit.Damage, $"{what}: its damage");
            Expect.True(sent.Hit.Carries(new HitKind(HitKinds.Bomb)), $"{what}: it hits as a bomb");
            Expect.True(!sent.MeetsLauncherAt(play.Session.Clock.Updates + 1), $"{what}: it is not turned on her");
            Pixels gain = missile.Projectile.Acceleration;
            for (int update = 1; update <= 18; update++)
            {
                PixelPosition before = sent.Position;
                play.Step();
                Expect.Equal(sent, Shots(play).Single(), $"{what}: it flies, {update} updates on");
                Expect.Equal(before + speed.OverOneUpdate, sent.Position, $"{what}: where it is, {update} updates on");
                Expect.Equal(1, samus.Weapons.PlacesHeld(bomb.Pool), $"{what}: the bomb's place is held, {update} updates on");
                speed = new PixelVelocity(speed.X + gain * across, speed.Y + gain * down);
            }

            play.Step();
            Expect.True(!Shots(play).Any(), $"{what}: it is gone");
            Expect.Equal(0, samus.Weapons.PlacesHeld(bomb.Pool), $"{what}: and its place is free");
        }
    }

    /// <summary>
    /// A shot of Samus's beam fired level at one that faces up and to the left goes straight up from where it met it, still
    /// hers; at one that faces up it flies along the face, and is gone.
    /// </summary>
    [Check]
    public void SamussBeamGoesOnTheWayAReflecSendsIt()
    {
        foreach ((Reflec.Ways faces, bool turned) in new[] { (Reflec.Ways.UpLeft, true), (Reflec.Ways.Up, false) })
        {
            using GlitchPlay play = Begin($"reflec_beam_{faces}", PixelPosition.FromWhole(160, 200), faces, out Reflec reflec, samus: PixelPosition.FromWhole(60, 203));
            play.Steps(2);
            play.Step(GameAction.Attack);
            for (int update = 0; !reflec.IsSafeFromHits; update++)
            {
                if (update == 60)
                    throw new CheckFailedException("Her shot has not reached it.");
                play.Step();
            }

            if (!turned)
            {
                play.Steps(2);
                Expect.True(!Shots(play).Any(), "the shot is gone");
                continue;
            }

            Projectile shot = Shots(play).Single();
            Expect.True(shot.Velocity.X.IsZero && shot.Velocity.Y.IsNegative, $"it goes up: {shot.Velocity}");
            PixelPosition before = shot.Position;
            play.Step();
            Expect.Equal(shot, Shots(play).Single(), "it is the same shot, still flying");
            Expect.Equal(before.X, shot.Position.X, "straight");
            Expect.True(shot.Position.Y < before.Y, "and up");
        }
    }

    /// <summary>
    /// A shot of Samus's beam fired level at one that faces her comes back and lands on her: she loses what the shot does,
    /// and the shot is gone.
    /// </summary>
    [Check]
    public void AShotAReflecSendsBackHurtsSamus()
    {
        using GlitchPlay play = Begin("reflec_back", PixelPosition.FromWhole(160, 200), Reflec.Ways.Left, out Reflec reflec, samus: PixelPosition.FromWhole(60, 203));
        play.Steps(2);
        play.Step(GameAction.Attack);
        for (int update = 0; !reflec.IsSafeFromHits; update++)
        {
            if (update == 60)
                throw new CheckFailedException("Her shot has not reached it.");
            play.Step();
        }

        Projectile shot = Shots(play).Single();
        Expect.True(shot.Velocity.X.IsNegative && shot.Velocity.Y.IsZero, $"it comes back level: {shot.Velocity}");
        int damage = shot.Hit.Damage, energy = play.Samus.Inventory.Amount(Amounts.Energy);
        for (int update = 0; play.Samus.Inventory.Amount(Amounts.Energy) == energy; update++)
        {
            if (update == 60)
                throw new CheckFailedException("The shot sent back has not reached her.");
            play.Step();
        }

        Expect.Equal(play.Samus.EnergyLostTo(shot.Hit), energy - play.Samus.Inventory.Amount(Amounts.Energy), $"what a shot of {damage} takes from her");
        play.Steps(2);
        Expect.True(!Shots(play).Any(), "the shot is gone");
    }

    /// <summary>
    /// Its glow goes through eight steps of sixteen updates, over and over, by the count that starts over between rooms: the
    /// first is its own colours, and the rest change them.
    /// </summary>
    [Check]
    public void AReflecGlowsByTheRoomsCount()
    {
        using GlitchPlay play = Begin("reflec_glow", PixelPosition.FromWhole(200, 120), Reflec.Ways.Left, out Reflec reflec);
        ActorVisual visual = reflec.GetNode<ActorVisual>("Visual");
        for (int update = 0; update < 300; update++)
        {
            int count = play.Session.Clock.ShortUpdates;
            play.Step();
            Expect.Equal(count / 16 % 8 != 0, visual.ShowsColours("reflec_glow"), $"at {count}");
        }
    }

    /// <summary>A shot of Samus's, going one way.</summary>
    /// <param name="kind">The kind of shot.</param>
    /// <param name="flight">The way it flies, across and down.</param>
    private static Hit ShotOf(string kind, (int Across, int Down) flight) =>
        new(20, HitSide.Player, new HitKind(kind)) { Direction = PixelOffset.FromWhole(flight.Across, flight.Down), At = PixelPosition.FromWhole(200, 120) };

    /// <summary>Lands a hit on the Reflec, between updates, and gives what it answers.</summary>
    /// <param name="reflec">The Reflec.</param>
    /// <param name="hit">The hit.</param>
    private static HitResult Land(Reflec reflec, Hit hit) => reflec.TakeHit(hit, reflec.GetNode<Collider>("Hurtbox"));

    /// <summary>Samus's shots in the room that have not ended.</summary>
    /// <param name="play">The play the room is of.</param>
    private static IEnumerable<Projectile> Shots(GlitchPlay play) =>
        play.Room.Projectiles.Where(projectile => projectile.Side == HitSide.Player && !play.Room.IsLeaving(projectile));

    /// <summary>Begins play in a made-up room of 32 blocks by 16 with one Reflec in it, not yet at its first turn, and a ledge at its top left for Samus.</summary>
    /// <param name="name">The room's name.</param>
    /// <param name="at">Where the Reflec is, its middle.</param>
    /// <param name="faces">The way it faces.</param>
    /// <param name="reflec">The Reflec.</param>
    /// <param name="samus">Where Samus stands; on the ledge with null.</param>
    private static GlitchPlay Begin(string name, PixelPosition at, Reflec.Ways faces, out Reflec reflec, PixelPosition? samus = null)
    {
        Reflec? made = null;
        GlitchRoom room = GlitchRoom.Open(name, 32, 16, (column, row) => row == 14 || (row == 6 && column < 5)) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/reflec/reflec.tscn").Instantiate<Reflec>();
                (made.Position, made.Faces) = (at, faces);
                return [made];
            },
        };
        var play = new GlitchPlay(room, samus ?? PixelPosition.FromWhole(40, 75), Facing.Right);
        reflec = made ?? throw new CheckFailedException("The Reflec was not made.");
        return play;
    }
}
