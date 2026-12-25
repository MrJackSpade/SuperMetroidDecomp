using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Mods.SmarterEnemies;

/// <summary>The project's mod that has enemies watch Samus and go for her, played in the room it began with, Rising Tide.</summary>
public sealed class SmarterEnemiesChecks
{
    /// <summary>The room of the lava left of Bubble Mountain, and the way into it from there.</summary>
    private const string RisingTide = "rooms/norfair/rising_tide.room", FromBubbleMountain = "ToBubbleMountain";

    /// <summary>The mod.</summary>
    private static readonly ProjectMod Smarter = new("smarter_enemies");

    /// <summary>A Squeept stays in the lava while Samus is far off; with her on the pillar beside its pool its leaps touch her, and each comes down in lava.</summary>
    [Check]
    public void ASqueeptWaitsForSamusAndItsLeapsMeetHer()
    {
        using ModPlaying play = Playing();
        Room room = play.Enter(RisingTide, FromBubbleMountain);
        Squeept squeept = room.Enemies.OfType<Squeept>().Last();
        squeept.AlwaysActive = true;
        Stand(play, 1180, 130);
        for (int update = 0; update < 240; update++)
        {
            Kept(play);
            Expect.Equal(240, squeept.Position.Y.Whole, $"it hides, on update {update}");
        }

        int leaps = 0, met = 0;
        bool wasUp = false, touched = false;
        for (int update = 0; update < 1500 && leaps < 6; update++)
        {
            squeept.AlwaysActive = true;
            Stand(play, 392, 123);
            Kept(play);
            bool up = squeept.Position.Y.Whole < 238;
            touched |= Touches(squeept, play.Session.Player);
            if (wasUp && !up)
            {
                leaps++;
                met += touched ? 1 : 0;
                Expect.False(room.Terrain.IsSolidIn(new PixelRect(squeept.Position.X.Whole - 1, 184, 2, 32), SlopeTreatment.Wall), $"it is down in lava, at {squeept.Position.X.Whole}");
                touched = false;
            }

            wasUp = up;
        }

        Expect.Equal((6, 6), (leaps, met));
    }

    /// <summary>A Dragon's fireballs come down on Samus where she stands, on either side of it; hit, it goes under at once, and it comes up clear of the rock.</summary>
    [Check]
    public void ADragonAimsAndDucks()
    {
        using ModPlaying play = Playing();
        Room room = play.Enter(RisingTide, FromBubbleMountain);
        Dragon dragon = room.Enemies.OfType<Dragon>().First();
        foreach (Dragon other in room.Enemies.OfType<Dragon>().Skip(1).ToList())
            other.BeTakenOut();
        dragon.AlwaysActive = true;
        int thrown = 0, landed = 0;
        var seen = new HashSet<Projectile>();
        var near = new Dictionary<Projectile, int>();
        for (int update = 0; update < 2400 && thrown < 9; update++)
        {
            // She is on one side of it, and later on the other.
            Stand(play, thrown < 5 ? 664 : 480, 139);
            Kept(play);
            foreach (Projectile ball in room.Projectiles.Where(shot => shot.Side == HitSide.Enemies))
            {
                PixelPosition her = play.Session.Player.Position;
                int off = Math.Max(Math.Abs(ball.Position.X.Whole - her.X.Whole), Math.Abs(ball.Position.Y.Whole - her.Y.Whole) - 16);
                near[ball] = Math.Min(near.GetValueOrDefault(ball, 999), off);
                if (seen.Add(ball))
                    thrown++;
            }

            if (dragon.Position.Y.Whole < 239)
                Expect.False(room.Terrain.IsSolidIn(new PixelRect(dragon.Position.X.Whole - 8, 168, 16, 48), SlopeTreatment.Wall), $"it is up clear of the rock, at {dragon.Position.X.Whole}");
        }

        landed = near.Values.Count(static off => off <= 12);
        Expect.True(thrown >= 9 && landed >= thrown - 2, $"{landed} of {thrown} come down on her");

        for (int update = 0; update < 600 && dragon.Position.Y.Whole > 200; update++)
            Kept(play);
        int from = dragon.Position.Y.Whole;
        dragon.TakeHit(new Hit(100, HitSide.Player, new HitKind(HitKinds.Missile)), dragon.GetNode<Collider>("Hurtbox"));
        int took = 0;
        for (; took < 90 && dragon.Position.Y.Whole < 240; took++)
            Kept(play);
        Expect.Equal(240, dragon.Position.Y.Whole);
        Expect.True(took <= 70, $"it is under in {took} updates");
    }

    /// <summary>In each of the other rooms it lives in a Dragon comes up in other places than it was put, always clear of the rock.</summary>
    [Check]
    public void ADragonComesUpClearOfTheRockWhereverItLives()
    {
        foreach ((string file, string entry) in new[]
        {
            ("rooms/norfair/acid_snakes_tunnel.room", "ToCrocomireSpeedway"), ("rooms/norfair/crocomire_escape.room", "ToCrocomireSpeedway"),
            ("rooms/norfair/main_hall.room", "ToAcidStatue"), ("rooms/norfair/norfair_reserve_tank.room", "ToGreenBubblesMissiles"),
        })
        {
            using ModPlaying play = Playing();
            Room room = play.Enter(file, entry);
            Dragon[] dragons = [.. room.Enemies.OfType<Dragon>()];
            int under = dragons[0].Position.Y.Whole;
            // The game puts one of the Main Hall's behind a pillar, where it stays, having nowhere to swim.
            HashSet<int> put = [.. dragons.Select(static dragon => dragon.Position.X.Whole)];
            foreach (Dragon dragon in dragons)
                dragon.AlwaysActive = true;
            var places = new HashSet<int>();
            for (int update = 0; update < 1300; update++)
            {
                Kept(play);
                foreach (Dragon dragon in dragons.Where(dragon => dragon.Position.Y.Whole == under - 49 && !put.Contains(dragon.Position.X.Whole)))
                {
                    places.Add(dragon.Position.X.Whole);
                    Expect.False(room.Terrain.IsSolidIn(new PixelRect(dragon.Position.X.Whole - 8, dragon.Position.Y.Whole - 28, 16, 40), SlopeTreatment.Wall), $"in {file} it is up clear of the rock, at {dragon.Position.X.Whole}");
                }
            }

            Expect.True(places.Count > 0, $"in {file} they come up in other places than they were put");
        }
    }

    /// <summary>A Holtz and a Geruta swoop in the rooms they live in, their flames, which are made from their data, with them.</summary>
    [Check]
    public void SwoopersFlyWithTheirFlames()
    {
        foreach ((string file, string entry) in new[] { ("rooms/norfair/acid_statue.room", "ToMainHall"), ("rooms/norfair/cathedral.room", "ToCathedralEntrance") })
        {
            using ModPlaying play = Playing();
            Room room = play.Enter(file, entry);
            Swooper swooper = room.Enemies.OfType<Swooper>().First();
            SwooperFlames flames = room.Enemies.OfType<SwooperFlames>().First();
            int from = swooper.Position.Y.Whole, lowest = from;
            bool shown = false;
            for (int update = 0; update < 300; update++)
            {
                (swooper.AlwaysActive, flames.AlwaysActive) = (true, true);
                Stand(play, swooper.Position.X.Whole + 40, from + 100);
                Kept(play);
                lowest = Math.Max(lowest, swooper.Position.Y.Whole);
                shown |= flames.Position.X.Whole == swooper.Position.X.Whole && flames.Position.Y.Whole > swooper.Position.Y.Whole;
            }

            Expect.True(lowest > from + 40 && shown, $"in {file} it swoops from {from} to {lowest}, its flames below it: {shown}");
        }
    }

    /// <summary>A Sova turns to Samus on its floor and goes twice as fast; one on a ceiling lets go as she stands beneath, and crawls on where it lands.</summary>
    [Check]
    public void ASovaHurriesAtSamusAndDropsOnHer()
    {
        foreach (bool smarter in new[] { false, true })
        {
            using var play = new GlitchPlay(GlitchRoom.Open("smarter_sova", 32, 16, (_, row) => row is 4 or >= 14), PixelPosition.FromWhole(256, 203), Facing.Right,
                projectMods: smarter ? [Smarter] : []);
            play.Steps(5);
            Crawler sova = Crawling(play, SurfaceCrawl.Clings.Below, 340, 216);
            play.Steps(20);
            Pixels at = sova.Position.X;
            play.Steps(20);
            int went = (sova.Position.X - at).Whole;
            Expect.Equal(smarter ? -20 : 10, went);

            Crawler above = Crawling(play, SurfaceCrawl.Clings.Above, 256, 88);
            int low = 0;
            for (int update = 0; update < 200; update++)
            {
                play.Step();
                low = Math.Max(low, above.Position.Y.Whole);
            }

            Expect.Equal(smarter, low > 200, $"smarter {smarter}: it drops");
        }
    }

    /// <summary>A Sova on a surface of a room in play, crawling rightward along a floor.</summary>
    private static Crawler Crawling(GlitchPlay play, SurfaceCrawl.Clings on, int x, int y)
    {
        var sova = (Crawler)play.Session.Content.MakeEnemy("enemies/sova.json");
        (sova.StartsOn, sova.PressesUp, sova.Position) = (on, on == SurfaceCrawl.Clings.Above, PixelPosition.FromWhole(x, y));
        sova.AlwaysActive = true;
        play.Room.Spawn(sova);
        return sova;
    }

    /// <summary>The game begun anew with the mod, in play, and Samus with all she can have, so that the heat does her no harm.</summary>
    private static ModPlaying Playing()
    {
        var play = new ModPlaying(ModPlaying.NewGame, Smarter);
        play.Until(static session => session.RoomInPlay is not null);
        play.GiveAllEquipment();
        return play;
    }

    /// <summary>Has Samus be at a place, as if she stood there.</summary>
    private static void Stand(ModPlaying play, int x, int y) => play.Session.Player.Position = PixelPosition.FromWhole(x, y);

    /// <summary>One update, Samus's energy kept full.</summary>
    private static void Kept(ModPlaying play)
    {
        Inventory inventory = play.Session.Player.Inventory;
        inventory.Add(Inventory.Energy, inventory.Capacity(Inventory.Energy));
        play.Step();
    }

    /// <summary>Whether an enemy lies over Samus's body.</summary>
    private static bool Touches(Enemy enemy, Player player) => player.BodyRect.Overlaps(new PixelRect(enemy.Position.X.Whole - 8, enemy.Position.Y.Whole - 12, 16, 24));
}
