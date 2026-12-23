using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>
/// A mouth creature, which no room of the game places and a mod may (#5472), chases and bites in a made-up room as it was
/// made up to: the cartridge has its pictures and no code for it.
/// </summary>
public sealed class MouthCreatureChecks
{
    /// <summary>How many of a pixel's 65536ths it goes an update along a straight line for each 256th of a pixel of its speed.</summary>
    private const int Share = 127;

    /// <summary>How many updates it waits, aiming on the last of them.</summary>
    private const int Waits = 16;

    /// <summary>How many updates it draws back for once it has bitten her, the one it bites on the first of them.</summary>
    private const int DrawsBack = 24;

    /// <summary>Where Samus stands, on a ledge at the room's top left.</summary>
    private static readonly PixelPosition OnLedge = PixelPosition.FromWhole(40, 75);

    /// <summary>
    /// It waits 16 updates and then drifts toward Samus, facing her way, its speed growing every 5 updates by what itself
    /// grows by 22 256ths of a pixel, until it is no less than the most it gathers to.
    /// </summary>
    [Check]
    public void AMouthCreatureDriftsTowardSamus()
    {
        using GlitchPlay play = Begin("mouth_drift", PixelPosition.FromWhole(200, 75), out MouthCreature mouth);
        long across = 200L * Pixels.FractionsPerPixel;
        int speed = 0, gain = 0, left = 5;
        for (int update = 1; update <= 80; update++)
        {
            play.Step();
            Expect.Equal(75, play.Samus.Position.Y.Whole, "she is level with it");
            if (update > Waits)
            {
                int step = Share * speed;
                // A step left of whole pixels and no part goes a 65536th further, as the cartridge's drift reverses it.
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

            Expect.Equal(new PixelPosition(Pixels.FromParts((int)(across >> 16), (int)(across & 65535)), Pixels.FromWhole(75)), mouth.Position, $"update {update}");
        }

        Expect.Equal(Facing.Left, mouth.Facing, "it faces the way it goes");
        Expect.True(mouth.GetNode<ActorVisual>("Visual").ShownMirrored, "and is shown so");
    }

    /// <summary>Its mouth is shut far from her, part open nearer and wide open close by.</summary>
    [Check]
    public void AMouthCreaturesMouthOpensAsItNearsSamus()
    {
        foreach ((int away, string shown) in new[] { (96, "shut"), (95, "part_open"), (48, "part_open"), (47, "wide_open") })
        {
            using GlitchPlay play = Begin($"mouth_open_{away}", PixelPosition.FromWhole(OnLedge.X.Whole + away, 75), out MouthCreature mouth);
            Expect.Equal("shut", mouth.Playing, $"{away} pixels away, before its first turn");
            play.Step();
            Expect.Equal(shown, mouth.Playing, $"{away} pixels away");
        }
    }

    /// <summary>Touching her with its mouth wide it bites her, draws back straight away from her for 24 updates, and rests before it comes on again.</summary>
    [Check]
    public void AMouthCreatureBitesSamusAndDrawsBack()
    {
        using GlitchPlay play = Begin("mouth_bite", PixelPosition.FromWhole(80, 75), out MouthCreature mouth);
        int energy = play.Samus.Inventory.Amount(Amounts.Energy);
        Pixels before = mouth.Position.X;
        for (int update = 0; play.Samus.Inventory.Amount(Amounts.Energy) == energy; update++)
        {
            if (update == 120)
                throw new CheckFailedException("It has not bitten her.");
            before = mouth.Position.X;
            play.Step();
        }

        int lost = play.Samus.EnergyLostTo(new Hit(40, HitSide.Enemies, HitKind.Contact));
        Expect.Equal(energy - lost, play.Samus.Inventory.Amount(Amounts.Energy), "what its bite takes from her");
        Expect.Equal("wide_open", mouth.Playing, "its mouth as it bites");
        for (int update = 1; ; update++)
        {
            Expect.Equal(before + Pixels.FromParts(Share * 3 * 256 / Pixels.FractionsPerPixel, Share * 3 * 256 % Pixels.FractionsPerPixel), mouth.Position.X, $"update {update} of its drawing back");
            Expect.Equal(Pixels.FromWhole(75), mouth.Position.Y, $"update {update}: straight away from her");
            if (update == DrawsBack)
                break;
            before = mouth.Position.X;
            play.Step();
        }

        PixelPosition rests = mouth.Position;
        for (int update = 1; update <= Waits; update++)
        {
            play.Step();
            Expect.Equal(rests, mouth.Position, $"update {update} of its rest");
        }
    }

    /// <summary>A shot takes its damage from its 200 health, as from an ordinary enemy's, and one that takes the last of it destroys it.</summary>
    [Check]
    public void ShotsHurtAMouthCreature()
    {
        using GlitchPlay play = Begin("mouth_shot", PixelPosition.FromWhole(200, 120), out MouthCreature mouth);
        play.Step();
        Expect.Equal(200, mouth.Health.Current, "its health");
        Expect.Equal(HitResult.Hurt, Shoot(mouth, 20), "a shot");
        Expect.Equal(180, mouth.Health.Current, "its health after it");
        int killed = play.Room.EnemiesKilled;
        Expect.Equal(HitResult.Destroyed, Shoot(mouth, 180), "a shot of all it has left");
        Expect.True(mouth.IsDead, "it is dead");
        Expect.Equal(killed + 1, play.Room.EnemiesKilled, "and killed once");
    }

    /// <summary>Lands a shot of Samus's going right on it, between updates, and gives what it answers.</summary>
    /// <param name="mouth">The mouth creature.</param>
    /// <param name="damage">The shot's damage.</param>
    private static HitResult Shoot(MouthCreature mouth, int damage) => mouth.TakeHit(
        new Hit(damage, HitSide.Player, new HitKind(HitKinds.Beam)) { Direction = PixelOffset.FromWhole(1, 0) }, mouth.GetNode<Collider>("Hurtbox"));

    /// <summary>Begins play in a made-up room of 32 blocks by 16 with one mouth creature in it, not yet at its first turn, and Samus on a ledge at its top left.</summary>
    /// <param name="name">The room's name.</param>
    /// <param name="at">Where the mouth creature starts, its middle.</param>
    /// <param name="mouth">The mouth creature.</param>
    private static GlitchPlay Begin(string name, PixelPosition at, out MouthCreature mouth)
    {
        MouthCreature? made = null;
        GlitchRoom room = GlitchRoom.Open(name, 32, 16, (column, row) => row == 14 || (row == 6 && column < 5)) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/mouth_creature/mouth_creature.tscn").Instantiate<MouthCreature>();
                made.Position = at;
                return [made];
            },
        };
        var play = new GlitchPlay(room, OnLedge, Facing.Right);
        mouth = made ?? throw new CheckFailedException("The mouth creature was not made.");
        return play;
    }
}
