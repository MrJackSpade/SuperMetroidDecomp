using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Game.Compatibility;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>
/// A Stoke, which no room of the game places and a mod may (#5472), does in a made-up room what the cartridge's code for it
/// does ($A2:89AD to $A2:8AC7, its fireball $86:DB0C to $86:DBF2), with the fault it has where it turns and attacks at once.
/// </summary>
public sealed class StokeChecks
{
    /// <summary>How far it walks each update in these checks, half a pixel: a speed the cartridge's table of speeds has.</summary>
    private const double Speed = 0.5;

    /// <summary>
    /// How many updates an attack holds it still for after the one it is begun on: its two pictures are shown for 16
    /// each, the first from that update, and it walks again on the update after its walk's cue.
    /// </summary>
    private const int AttackHolds = 32;

    /// <summary>How many updates after the one its attack is begun on the fireball leaves it.</summary>
    private const int SpitsAfter = 16;

    /// <summary>Where Samus stands, on a ledge at the room's top left, out of its way and its fireballs'.</summary>
    private static readonly PixelPosition OnLedge = PixelPosition.FromWhole(40, 75);

    /// <summary>
    /// Walking on a floor it goes its speed each update, and against a wall it stays where it is and has turned round by the
    /// end of that same update.
    /// </summary>
    [Check]
    public void AStokeWalksAndTurnsAtAWall()
    {
        // Its half width of 8 puts it against the wall's right side, at 144, when its middle is at 152.
        using GlitchPlay play = Begin("stoke_wall", (column, row) => row == 14 || (column == 8 && row == 13),
            PixelPosition.FromWhole(160, 216), Facing.Left, chances: 0, out Stoke stoke);
        Expect.Equal("walking_left", stoke.Playing);
        var against = PixelPosition.FromWhole(152, 216);
        int turns = 0;
        for (int update = 0; update < 40; update++)
        {
            (PixelPosition before, Facing faced) = (stoke.Position, stoke.Facing);
            play.Step();
            if (before == against && faced == Facing.Left)
            {
                turns++;
                Expect.Equal(against, stoke.Position, $"update {update}: the wall holds it");
                Expect.Equal(Facing.Right, stoke.Facing, $"update {update}: it has turned");
                Expect.Equal("walking_right", stoke.Playing, $"update {update}");
            }
            else
            {
                Expect.Equal(before + Stride(faced), stoke.Position, $"update {update}: it walks");
                Expect.Equal(faced, stoke.Facing, $"update {update}: it keeps its way");
            }
        }

        Expect.Equal(1, turns, "it met the wall once");
    }

    /// <summary>
    /// Where the floor ends it goes on until no block lies under any of it, and turns there, the step that took it off
    /// kept: it neither falls nor is put back.
    /// </summary>
    [Check]
    public void AStokeTurnsWhereTheFloorEnds()
    {
        // The platform's last pixel is 207, so its left side, 8 pixels left of its middle, is past it at 216.
        using GlitchPlay play = Begin("stoke_ledge", OnPlatform, PixelPosition.FromWhole(205, 152), Facing.Right, chances: 0, out Stoke stoke);
        int turns = 0;
        for (int update = 0; update < 40; update++)
        {
            (PixelPosition before, Facing faced) = (stoke.Position, stoke.Facing);
            play.Step();
            Expect.Equal(before + Stride(faced), stoke.Position, $"update {update}: it walks, and falls nowhere");
            bool past = stoke.Position.X.Whole >= 216;
            if (past)
                turns++;
            Expect.Equal(past ? faced.Opposite() : faced, stoke.Facing, $"update {update}: its way at {stoke.Position}");
        }

        Expect.Equal(1, turns, "it came to the edge once");
    }

    /// <summary>
    /// With the chance its data gives it, it draws one number on every update it walks and none while it attacks, after
    /// the one every update opens with; and it attacks on the updates where that number's low half and the count of its
    /// updates come, within 256, to less than 2, the way it was going as the update began.
    /// </summary>
    [Check]
    public void AStokeAttacksByTheCartridgesChance()
    {
        using GlitchPlay play = Begin("stoke_chance", (column, row) => row == 14 || (row == 13 && column is 8 or 14),
            PixelPosition.FromWhole(184, 216), Facing.Left, chances: null, out Stoke stoke);
        // Samus's bubbles, which she lets out in a room with no water too, draw numbers of their own: she is to let out none.
        // The first update, which might still be one of hers, is played with no attack begun.
        play.Samus.Values.BreathBubbleEvery = int.MaxValue;
        int given = stoke.Values.AttackChances;
        Expect.Equal(2, given, "the numbers that set off an attack, as its data has them");
        stoke.Values.AttackChances = 0;
        play.Step();
        stoke.Values.AttackChances = given;
        play.Session.Random.Restart(CartridgeRandom.PowerOn);
        var numbers = new CartridgeRandom();
        int held = 0, attacks = 0;
        for (int update = 0; update < 1500; update++)
        {
            (PixelPosition before, Facing faced, int lived) = (stoke.Position, stoke.Facing, stoke.Updates);
            numbers.Restart(play.Session.Random.Last.Number);
            uint number = numbers.Next();
            if (held == 0)
                number = numbers.Next();
            play.Step();
            Expect.Equal(number, play.Session.Random.Last.Number, $"update {update}: the numbers drawn, held for {held} more");
            if (held > 0)
            {
                held--;
                Expect.Equal(before, stoke.Position, $"update {update}: it stands still as it attacks");
                continue;
            }

            if ((((int)(number & 255) + lived) & 255) >= 2)
                continue;
            attacks++;
            held = AttackHolds;
            Expect.Equal(faced == Facing.Left ? "attacking_left" : "attacking_right", stoke.Playing, $"update {update}: it attacks the way it was going");
        }

        Expect.True(attacks > 0, "it attacked");
    }

    /// <summary>
    /// The cartridge's fault: beginning an attack on the update it turns round at a wall, it attacks the way it was going,
    /// and the turn is lost. It spits at the wall, walks into it again, and only then turns. Its fireball starts 2 pixels
    /// below its middle and flies a pixel an update, level, through the wall, until it is out of view.
    /// </summary>
    [Check]
    public void AStokeThatAttacksAsItTurnsAtAWallSpitsAtItAndTurnsLater()
    {
        var against = PixelPosition.FromWhole(152, 216);
        using GlitchPlay play = Begin("stoke_wall_fault", (column, row) => row == 14 || (column == 8 && row == 13),
            against, Facing.Left, chances: 256, out Stoke stoke);
        play.Step();
        Expect.Equal(1, stoke.Updates, "it has had its first turn");
        Expect.Equal(against, stoke.Position, "the wall holds it");
        Expect.Equal("attacking_left", stoke.Playing, "the attack takes the place of its turn");
        Expect.Equal(Facing.Left, stoke.Facing, "it has not turned");

        // It attacks no more, so that what follows is the one attack.
        stoke.Values.AttackChances = 0;
        Projectile? fireball = null;
        for (int update = 1; update <= AttackHolds; update++)
        {
            play.Step();
            Expect.Equal(against, stoke.Position, $"{update} after: it stands still");
            Expect.Equal(Facing.Left, stoke.Facing, $"{update} after: it faces the wall");
            fireball = Fireballs(play).SingleOrDefault();
            Expect.Equal(update >= SpitsAfter, fireball is not null, $"{update} after: whether it has spat");
        }

        play.Step();
        Expect.Equal(against, stoke.Position, "it walks into the wall again");
        Expect.Equal(Facing.Right, stoke.Facing, "and now it turns");
        Expect.Equal("walking_right", stoke.Playing);

        Projectile flying = fireball ?? throw new CheckFailedException("It spat no fireball.");
        bool wasInWall = false;
        for (int update = 0; Fireballs(play).Contains(flying); update++)
        {
            if (update == 300)
                throw new CheckFailedException($"The fireball is still in the room at {flying.Position}.");
            PixelPosition before = flying.Position;
            Expect.Equal(218, before.Y.Whole, "it flies level, 2 pixels below the Stoke's middle");
            wasInWall |= before.X.Whole is >= 128 and < 144;
            play.Step();
            Expect.Equal(before + PixelOffset.FromWhole(-1, 0), flying.Position, "it flies a pixel an update, left");
        }

        Expect.True(wasInWall, "it passed through the wall");
    }

    /// <summary>
    /// The same fault where the floor ends: it spits out over the edge and walks a step further, where a step back finds no
    /// floor either, so it turns on every update; until an attack begun toward the floor walks it back over it.
    /// </summary>
    [Check]
    public void AStokeThatAttacksAsItTurnsAtAnEdgeIsCaughtPastIt()
    {
        using GlitchPlay play = Begin("stoke_edge_fault", OnPlatform,
            new PixelPosition(Pixels.FromNumber(215.75), Pixels.FromWhole(152)), Facing.Right, chances: 256, out Stoke stoke);
        play.Step();
        var first = new PixelPosition(Pixels.FromNumber(216.25), Pixels.FromWhole(152));
        Expect.Equal(first, stoke.Position, "its step takes it past the edge");
        Expect.Equal("attacking_right", stoke.Playing, "the attack takes the place of its turn");
        stoke.Values.AttackChances = 0;
        play.Steps(AttackHolds);
        Expect.Equal(first, stoke.Position, "it stands still past the edge as it attacks");
        Expect.Equal(first.X.Fraction, Fireballs(play).Single().Position.X.Fraction, "its fireball keeps the part of a pixel it stood at");

        for (int update = 0; update < 20; update++)
        {
            Facing faced = update % 2 == 0 ? Facing.Right : Facing.Left;
            Expect.Equal(faced, stoke.Facing, $"update {update}: its way");
            play.Step();
            Expect.Equal(update % 2 == 0 ? first + Stride(Facing.Right) : first, stoke.Position, $"update {update}: a step out, and a step back");
        }

        // It is to step out again. That step, and then the step back, on which it attacks: toward the floor.
        play.Step();
        stoke.Values.AttackChances = 256;
        play.Step();
        Expect.Equal(first, stoke.Position, "the step back");
        Expect.Equal("attacking_left", stoke.Playing, "it attacks toward the floor");
        stoke.Values.AttackChances = 0;
        play.Steps(AttackHolds + 1);
        Expect.Equal(first + Stride(Facing.Left), stoke.Position, "it walks back over the floor");
        play.Step();
        Expect.Equal(Facing.Left, stoke.Facing, "and goes on");
        Expect.Equal(first + Stride(Facing.Left) + Stride(Facing.Left), stoke.Position);
    }

    /// <summary>Its fireball takes 5 of Samus's energy where it reaches her, and is spent.</summary>
    [Check]
    public void AStokesFireballHurtsSamus()
    {
        using GlitchPlay play = Begin("stoke_hurts", (_, row) => row == 14, PixelPosition.FromWhole(180, 216), Facing.Left,
            chances: 256, out Stoke stoke, samus: PixelPosition.FromWhole(60, 203));
        play.Step();
        stoke.Values.AttackChances = 0;
        play.Steps(SpitsAfter);
        Projectile fireball = Fireballs(play).Single();
        int energy = play.Samus.Inventory.Amount(Amounts.Energy);
        for (int update = 0; Fireballs(play).Contains(fireball); update++)
        {
            if (update == 200)
                throw new CheckFailedException($"The fireball is still in the room at {fireball.Position}, she at {play.Samus.Position}.");
            Expect.Equal(energy, play.Samus.Inventory.Amount(Amounts.Energy), $"update {update}: her energy, the fireball at {fireball.Position}");
            play.Step();
        }

        Expect.Equal(energy - 5, play.Samus.Inventory.Amount(Amounts.Energy), "what the fireball took");
    }

    /// <summary>Whether a block of the rooms with a platform is solid: the floor, or the platform from 144 to 207 with its top at 160.</summary>
    /// <param name="column">The block's column, from 0 at the left.</param>
    /// <param name="row">The block's row, from 0 at the top.</param>
    private static bool OnPlatform(int column, int row) => row == 14 || (row == 10 && column is >= 9 and <= 12);

    /// <summary>One update's walk the way it faces.</summary>
    /// <param name="way">The way it walks.</param>
    private static PixelOffset Stride(Facing way) => new(way.Toward(Pixels.FromNumber(Speed)), Pixels.Zero);

    /// <summary>The fireballs in the room that have not ended.</summary>
    /// <param name="play">The play the room is of.</param>
    private static IEnumerable<Projectile> Fireballs(GlitchPlay play) =>
        play.Room.Projectiles.Where(projectile => projectile.Side == HitSide.Enemies && !play.Room.IsLeaving(projectile));

    /// <summary>
    /// Begins play in a made-up room of 32 blocks by 16 with one Stoke in it, not yet at its first turn, and a ledge at its
    /// top left for Samus.
    /// </summary>
    /// <param name="name">The room's name.</param>
    /// <param name="solid">Whether a block is solid, by its column and row; the ledge is, whatever this says.</param>
    /// <param name="at">Where the Stoke starts, its middle.</param>
    /// <param name="facing">The way it starts.</param>
    /// <param name="chances">Out of 256, the numbers that set off an attack, in place of its data's; its data's with null.</param>
    /// <param name="stoke">The Stoke.</param>
    /// <param name="samus">Where Samus stands; on the ledge with null.</param>
    private static GlitchPlay Begin(string name, Func<int, int, bool> solid, PixelPosition at, Facing facing, int? chances, out Stoke stoke,
        PixelPosition? samus = null)
    {
        Stoke? made = null;
        GlitchRoom room = GlitchRoom.Open(name, 32, 16, (column, row) => (row == 6 && column < 5) || solid(column, row)) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/stoke/stoke.tscn").Instantiate<Stoke>();
                (made.Position, made.StartsFacing, made.Speed) = (at, facing, Speed);
                return [made];
            },
        };
        var play = new GlitchPlay(room, samus ?? OnLedge, Facing.Right);
        stoke = made ?? throw new CheckFailedException("The Stoke was not made.");
        if (chances is { } given)
            stoke.Values.AttackChances = given;
        return play;
    }
}
