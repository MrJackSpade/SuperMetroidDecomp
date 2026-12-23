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
            var own = new PixelVelocity(start * across, start * down);
            Expect.Equal(at, sent.Position, $"{what}: where it is sent from");
            Expect.Equal(own, sent.Velocity, $"{what}: its speed as it is sent on");

            // It sets off on the next update, with what it then takes of her movement on this one.
            PixelVelocity speed = samus.ShotVelocity(missile, own, across, down);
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
    /// A bomb's burst a Reflec sends to the right as Samus runs that way sets off on the next update, with its share of
    /// her movement on the update it was sent on and not on the one before ($90:B2F6): sent on the very update that
    /// share changes, it is at the exact places the new share gives.
    /// </summary>
    [Check]
    public void ABurstAReflecSendsOnTakesHerMovementOnTheUpdateAfter()
    {
        // The first play finds how many updates on the burst is sent on, and how many updates of her run it is before
        // what a shot takes of it changes; in the second she sets off so that the two fall together.
        int sentAfter = 0, changesAfter = 0;
        foreach (bool found in new[] { false, true })
        {
            PixelPosition at = PixelPosition.FromWhole(200, 120);
            using GlitchPlay play = Begin($"reflec_burst_run_{found}", at, Reflec.Ways.UpLeft, out Reflec reflec, samus: PixelPosition.FromWhole(60, 203));
            play.Steps(2);
            Samus samus = play.Samus;
            WeaponStats bomb = samus.Weapons.Named(Arsenal.Bomb), missile = samus.Weapons.Named(Arsenal.Missile);
            var own = new PixelVelocity(Pixels.FromNumber(1.9375), Pixels.Zero);
            samus.Weapons.Launch(samus, bomb, at, PixelVelocity.Zero, bomb.Projectile);
            int idle = found ? sentAfter - changesAfter : 0;
            PixelVelocity before = own, speed = own;
            for (int update = 1; !reflec.IsSafeFromHits; update++)
            {
                if (update > 70)
                    throw new CheckFailedException("The bomb's burst has not met it.");
                before = speed;
                if (update > idle)
                    play.Step(GameAction.Right);
                else
                    play.Step();
                speed = samus.ShotVelocity(missile, own, 1, 0);
                sentAfter = update;
                if (!found && changesAfter == 0 && speed != own)
                    changesAfter = update;
            }

            if (!found)
            {
                Expect.True(changesAfter > 0, "a shot takes something of her run");
                continue;
            }

            Expect.Equal(own, before, "what a shot would take on the update before is nothing");
            Expect.True(speed != own, "and on the update it is sent on something");
            Projectile sent = Shots(play).Single();
            Pixels gain = missile.Projectile.Acceleration;
            PixelPosition place = at;
            for (int update = 1; update <= 4; update++)
            {
                play.Step(GameAction.Right);
                place += speed.OverOneUpdate;
                Expect.Equal(place, sent.Position, $"where it is, {update} updates on");
                speed = speed.WithX(speed.X + gain);
            }
        }
    }

    /// <summary>
    /// A light of the wave beam's special attack and an echo of a shinespark that a Reflec sends to the right, as a shot of
    /// her beam, as Samus runs that way, take nothing of her movement, which the cartridge has cleared before its enemies
    /// act ($90:EB05), and set off from a whole pixel ($90:B1F3): the exact places of the first updates after.
    /// </summary>
    [Check]
    public void ALightAndAnEchoAReflecTurnsTakeNothingOfHerMovement()
    {
        foreach (bool echo in new[] { false, true })
        {
            string what = echo ? "an echo" : "a light";
            // A light starts 128 pixels right of her and as many above, and swings toward her; an echo flies level from her.
            PixelPosition at = echo ? PixelPosition.FromWhole(240, 203) : PixelPosition.FromWhole(140, 123);
            using GlitchPlay play = Begin($"reflec_turned_{(echo ? "echo" : "light")}", at, Reflec.Ways.UpLeft, out Reflec reflec, samus: PixelPosition.FromWhole(60, 203));
            play.Steps(2);
            Samus samus = play.Samus;
            if (echo)
                LetEchoFlyRight(samus);
            else
                Expect.True(samus.PutOutSpecialAttack(Abilities.WaveShots), "the wave lights put out");

            WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
            PixelVelocity own = new(beam.SpeedFor(samus.Inventory, diagonal: false), Pixels.Zero), asFired = own;
            for (int update = 0; !reflec.IsSafeFromHits; update++)
            {
                if (update == 60)
                    throw new CheckFailedException($"{what} has not met it.");
                asFired = samus.ShotVelocity(beam, own, 1, 0);
                play.Step(GameAction.Right);
            }

            Expect.True(asFired.X > own.X, $"{what}: a shot fired on that update would take something of her run");
            Projectile shot = Shots(play).Single(one => one is not (SpecialAttack or ShinesparkEcho));
            Expect.Equal(own, shot.Velocity, $"{what}: the speed it is sent on at");
            PixelPosition place = shot.Position;
            Expect.Equal(PixelPosition.FromWhole(place.X.Whole, place.Y.Whole), place, $"{what}: it is sent on from a whole pixel");
            PixelVelocity speed = own;
            for (int update = 1; update <= 4; update++)
            {
                play.Step(GameAction.Right);
                place += speed.OverOneUpdate;
                Expect.Equal(place, shot.Position, $"{what}: where it is, {update} updates on");
                speed = speed.WithX(speed.X + shot.Settings.Acceleration);
            }
        }
    }

    /// <summary>
    /// A shot of her beam that a Reflec sends up as Samus runs toward it takes nothing of her movement and sets
    /// off from a whole pixel, as a light and an echo do ($90:EB05, $90:B1F3).
    /// </summary>
    [Check]
    public void ABeamShotAReflecTurnsTakesNothingOfHerMovement()
    {
        using GlitchPlay play = Begin("reflec_turned_beam", PixelPosition.FromWhole(240, 203), Reflec.Ways.UpLeft, out Reflec reflec, samus: PixelPosition.FromWhole(60, 203));
        play.Steps(2);
        Samus samus = play.Samus;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
        PixelVelocity own = new(beam.SpeedFor(samus.Inventory, diagonal: false), Pixels.Zero), asFired = own;
        for (int update = 0; update < 20; update++)
            play.Step(GameAction.Right);
        play.Step(GameAction.Right, GameAction.Attack);
        for (int update = 0; !reflec.IsSafeFromHits; update++)
        {
            if (update == 60)
                throw new CheckFailedException("Her shot has not met it.");
            asFired = samus.ShotVelocity(beam, own, 1, 0);
            play.Step(GameAction.Right);
        }

        Expect.True(asFired.X > own.X, "a shot fired on that update would take something of her run");
        Projectile shot = Shots(play).Single();
        Expect.Equal(new PixelVelocity(Pixels.Zero, Pixels.Zero - own.X), shot.Velocity, "the speed it is sent up at");
        Expect.Equal(PixelPosition.FromWhole(shot.Position.X.Whole, shot.Position.Y.Whole), shot.Position, "it is sent on from a whole pixel");
    }

    /// <summary>
    /// A burst a Reflec has sent on is a bomb still, which no shot of the enemies' is tried against ($A0:99B0): one that
    /// shots destroy, lying where the burst is sent from, lies there on.
    /// </summary>
    [Check]
    public void ABurstAReflecSendsOnShootsDownNoShotOfTheEnemies()
    {
        foreach (Reflec.Ways faces in new[] { Reflec.Ways.UpLeft, Reflec.Ways.Up })
        {
            PixelPosition at = PixelPosition.FromWhole(200, 104);
            using GlitchPlay play = Begin($"reflec_burst_shot_{faces}", at, faces, out Reflec reflec);
            play.Step();
            WeaponStats bomb = play.Samus.Weapons.Named(Arsenal.Bomb);
            play.Samus.Weapons.Launch(play.Samus, bomb, at, PixelVelocity.Zero, bomb.Projectile);
            for (int update = 0; !reflec.IsSafeFromHits; update++)
            {
                if (update == 70)
                    throw new CheckFailedException($"facing {faces}: the bomb's burst has not met it.");
                play.Step();
            }

            Projectile sent = Shots(play).Single();
            Projectile lying = ShotChecks.EnemysShot(at, PixelVelocity.Zero);
            Expect.True(play.Room.Spawn(lying), "the room has a place for the enemies' shot");

            // On each of these updates the two are in the same square of 32 pixels, where the player's shots and theirs meet.
            for (int update = 1; update <= 3; update++)
            {
                play.Step();
                Expect.Equal(sent, Shots(play).Single(), $"facing {faces}: the burst flies, {update} updates on");
                Expect.True(!lying.HasEnded, $"facing {faces}: the enemies' shot is there, {update} updates on");
            }
        }
    }

    /// <summary>
    /// A missile and a super missile a Reflec turns set off on the next update at 1.9375 pixels along each axis they fly on,
    /// with what they take of her movement, from a whole pixel, and gain on each update after what one she fires gains
    /// ($90:BE00, $90:B2F6): sent back, up, down and aslant.
    /// </summary>
    [Check]
    public void AMissileAReflecTurnsSetsOffAsTheCartridgesDoes()
    {
        foreach ((string name, double straight, double slanted) in new[]
                 {
                     (Arsenal.Missile, 0x50 / 256.0, 0x46 / 256.0), (Arsenal.SuperMissile, 1.0, 0xB6 / 256.0),
                 })
        {
            foreach ((Reflec.Ways faces, (int Across, int Down) flight, (int Across, int Down) sent) in new[]
                     {
                         (Reflec.Ways.Left, (1, 0), (-1, 0)), (Reflec.Ways.Left, (-1, 0), (1, 0)), (Reflec.Ways.UpLeft, (1, 0), (0, -1)),
                         (Reflec.Ways.UpRight, (1, 0), (0, 1)), (Reflec.Ways.Up, (1, 1), (1, -1)), (Reflec.Ways.Left, (1, 1), (-1, 1)),
                     })
            {
                string what = $"a {name} flying {flight} at one facing {faces}";
                PixelPosition at = PixelPosition.FromWhole(200, 120);
                using GlitchPlay play = Begin($"reflec_{name}_{faces}_{flight.Across}_{flight.Down}", at, faces, out Reflec reflec);
                play.Step();
                Samus samus = play.Samus;
                WeaponStats weapon = samus.Weapons.Named(name);
                Pixels fired = Pixels.FromNumber(1.5);
                Projectile shot = samus.Weapons.Launch(
                    samus, weapon, at, new PixelVelocity(fired * flight.Across, fired * flight.Down), weapon.Projectile);
                for (int update = 0; !reflec.IsSafeFromHits; update++)
                {
                    if (update == 10)
                        throw new CheckFailedException($"{what}: it has not met it.");
                    play.Step();
                }

                Pixels start = Pixels.FromNumber(1.9375), gain = Pixels.FromNumber(sent.Across != 0 && sent.Down != 0 ? slanted : straight);
                PixelVelocity speed = samus.ShotVelocity(weapon, new PixelVelocity(start * sent.Across, start * sent.Down), sent.Across, sent.Down);
                PixelPosition before = PixelPosition.FromWhole(shot.Position.X.Whole, shot.Position.Y.Whole);
                for (int update = 1; update <= 4; update++)
                {
                    play.Step();
                    Expect.True(!shot.HasEnded, $"{what}: it flies, {update} updates on");
                    Expect.Equal(before + speed.OverOneUpdate, shot.Position, $"{what}: where it is, {update} updates on");
                    before = shot.Position;
                    speed = new PixelVelocity(speed.X + gain * sent.Across, speed.Y + gain * sent.Down);
                }
            }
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
    /// A shot of her beam let loose with more damage than her beam's own, as a Bang lets one loose, does her beam's own once
    /// a Reflec has turned it: the cartridge reads a turned shot's damage from its weapon's table again ($90:BE00).
    /// </summary>
    [Check]
    public void AShotAReflecTurnsDoesItsWeaponsOwnDamage()
    {
        using GlitchPlay play = Begin("reflec_damage", PixelPosition.FromWhole(160, 200), Reflec.Ways.Left, out Reflec reflec, samus: PixelPosition.FromWhole(60, 203));
        play.Steps(2);
        Player samus = play.Samus;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
        int own = beam.HitFor(samus.Inventory, charged: false).Damage;
        Projectile shot = samus.Weapons.LaunchFrom(samus, beam, samus.Inventory.Can, charged: false, PixelPosition.FromWhole(100, 200), 1, 0, own + 300);
        Expect.Equal(own + 300, shot.Hit.Damage, "what it is let loose with");
        for (int update = 0; !reflec.IsSafeFromHits; update++)
        {
            if (update == 60)
                throw new CheckFailedException("The shot has not reached it.");
            play.Step();
        }

        Expect.True(shot.Velocity.X.IsNegative, $"it comes back: {shot.Velocity}");
        Expect.Equal(own, shot.Hit.Damage, "what it does once turned");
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

    /// <summary>Lets one echo of a shinespark go from Samus, flying level to the right, in the last place of her shots as a crash's second echo is.</summary>
    /// <param name="samus">Samus.</param>
    private static void LetEchoFlyRight(Samus samus)
    {
        var echo = (ShinesparkEcho)ShotType.Read(samus.Room.Content, samus.Values.ShinesparkEchoShot)
            .Launch(samus.Position, PixelVelocity.Zero, HitSide.Player, samus, samus);
        echo.Circle(samus, 64, 0);
        samus.Room.Spawn(echo);
        string pool = samus.Values.ShinesparkEchoPool;
        samus.ShotPlaces.TakePlace(pool, samus.Weapons.PlacesIn(pool) - 1, echo, samus.Room);
        echo.Fly(64, null);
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
