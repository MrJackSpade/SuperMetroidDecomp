using Engine.Actors;
using Engine.Collision;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Enemies;
using Rebirth.Scripting;

namespace Game.Tests.Looks;

/// <summary>
/// The cues the game's own code shows its looks (#5311), each where it happens and of the thing it is shown of, as that
/// thing is then.
/// </summary>
public sealed class GameCuesChecks
{
    /// <summary>
    /// A look whose <c>on_cue</c> raises what it is told as an error hears nothing while a Zebetite stands unhit, and once a hit
    /// takes some of its health is told <c>zebetite_chipped</c> at its place, with its body's size and as many colours as it shows.
    /// </summary>
    [Check]
    public void AZebetiteAHitChipsShowsItIsChippedOfItselfAndNothingWhileUnhit()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static mods => ModPlaying.InstallLook(mods, """
            return { on_cue = function(self, cue, x, y, thing)
                error(cue .. " at " .. x .. " " .. y .. " of " .. (if thing and thing.body then thing.body.width .. " " .. thing.body.height .. " in " .. #thing.colours else "nothing"))
            end }
            """));
        Room room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(2);
        Game.Enemies.Zebetite zebetite = room.Enemies.OfType<Game.Enemies.Zebetite>().FirstOrDefault(standing => standing.OwnRect is not null)
            ?? throw new CheckFailedException("a Zebetite stands in Mother Brain's room");
        room.Looks!.AfterUpdate(played: true);

        PixelRect body = zebetite.OwnRect!.Value;
        int colours = Engine.Looks.LookColour.OfShown(zebetite.Visuals).Count;
        int health = zebetite.Health.Current;
        zebetite.TakeHit(new Hit(25, HitSide.Player, new HitKind("spazer"), new HitKind("var_beam")), zebetite.GetNode<Collider>("Hurtbox"));
        Expect.True(zebetite.Health.Current < health, $"the hit took some of its health, from {health} to {zebetite.Health.Current}");
        string told = "";
        try
        {
            room.Looks!.AfterUpdate(played: true);
        }
        catch (ModCodeException shown)
        {
            told = shown.Message;
        }

        Expect.True(told.Contains($"zebetite_chipped at {zebetite.Position.X.ToNumber()} {zebetite.Position.Y.ToNumber()} of {body.Width} {body.Height} in {colours}", StringComparison.Ordinal), told);
    }
    /// <summary>
    /// Over the 400 updates of Kraid's rising, each rock is told of three ways: thrown as it comes up from the floor within 64
    /// pixels of him, flying wherever it is while it flies, with its own body and colours, and shattered where it goes.
    /// </summary>
    [Check]
    public void KraidsRocksAreShownThrownWhereEachComesUpFlyingEachUpdateWhereItIsAndShatteredWhereItGoesAndNothingBefore()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/kraid.room", "ToKraidEyeDoor");
        CuesHeard heard = CuesHeard.In(room);
        Kraid kraid = room.Enemies.OfType<Kraid>().Single();
        kraid.WaitBeforeRising(1);
        var flown = new HashSet<KraidRock>();
        var went = new List<KraidRock>();
        int thrown = 0, shattered = 0;
        for (int update = 0; update < 400; update++)
        {
            var before = room.Projectiles.OfType<KraidRock>().ToHashSet();
            play.Run(1);
            KraidRock[] now = [.. room.Projectiles.OfType<KraidRock>()];
            KraidRock[] come = [.. now.Where(rock => !before.Contains(rock))];
            KraidRock[] gone = [.. before.Where(rock => !now.Contains(rock))];
            went.AddRange(gone);
            LookSignal[] cues = heard.Take("kraid_rock_");

            // Each rock come up is shown thrown, of nothing, where it came up: out of the floor below Kraid.
            LookSignal[] throws = [.. cues.Where(cue => cue.Name == "kraid_rock_thrown")];
            Expect.Equal(come.Length, throws.Length);
            foreach (LookSignal cue in throws)
            {
                Expect.Equal(432.0, cue.Y);
                Expect.True(Math.Abs(cue.X - kraid.Position.X.Whole) <= 64, $"thrown at {cue.X}, near Kraid at {kraid.Position.X.Whole}");
                Expect.True(cue.Facts is null, "thrown of nothing");
            }

            // Each rock that flew this update is shown flying where it is, of itself: its own place and colours.
            LookSignal[] flying = [.. cues.Where(cue => cue.Name == "kraid_rock_flying")];
            foreach (LookSignal cue in flying)
            {
                KraidRock rock = now.Concat(gone).SingleOrDefault(rock => rock.Position.X.ToNumber() == cue.X && rock.Position.Y.ToNumber() == cue.Y)
                    ?? throw new CheckFailedException($"a rock flies at {cue.X} {cue.Y}");
                flown.Add(rock);
                var facts = (ThingFacts)cue.Facts!;
                Expect.Equal(LookRect.Of(rock.Area), facts.Body);
                Expect.True(facts.Colours.Count > 0, "of its colours");
            }

            Expect.True(flying.Length <= now.Length + gone.Length, $"{flying.Length} rocks shown flying of {now.Length + gone.Length}");

            // Each rock gone is shown shattered where it went, and none still flying is.
            LookSignal[] shatters = [.. cues.Where(cue => cue.Name == "kraid_rock_shattered")];
            Expect.Equal(gone.Length, shatters.Length);
            foreach (KraidRock rock in gone)
            {
                Expect.True(shatters.Any(cue => cue.X == rock.Position.X.ToNumber() && cue.Y == rock.Position.Y.ToNumber() && ((ThingFacts)cue.Facts!).Body == LookRect.Of(rock.Area)),
                    $"shattered where it went, at {rock.Position.X.ToNumber()} {rock.Position.Y.ToNumber()}");
            }

            Expect.Equal(throws.Length + flying.Length + shatters.Length, cues.Length);
            (thrown, shattered) = (thrown + throws.Length, shattered + shatters.Length);
        }

        Expect.True(thrown >= 3, $"{thrown} rocks thrown as Kraid rises");
        Expect.True(went.All(flown.Contains), $"each of the {went.Count} rocks gone was shown flying");
        Expect.True(shattered >= 1, $"{shattered} rocks shattered");
    }

    /// <summary>
    /// With a shot counted against Mother Brain's glass each update until it is gone, each shard is told of once, at the place it
    /// is thrown, and the shattering once, at the middle of the tank as it stood.
    /// </summary>
    [Check]
    public void MotherBrainsGlassShowsEachShardThrownWhereItIsThrownAndItsShatteringOnceAtItsMiddleAsItsLastPaneBursts()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(2);
        CuesHeard heard = CuesHeard.In(room);
        MotherBrainGlass glass = room.Enemies.OfType<MotherBrainGlass>().Single();
        int shards = 0, shattered = 0;
        for (int update = 0; update < 600 && Godot.GodotObject.IsInstanceValid(glass) && glass.IsInsideTree(); update++)
        {
            glass.CountHeadShot();
            PixelRect? tank = glass.OwnRect;
            var before = room.Projectiles.OfType<MotherBrainGlassShard>().ToHashSet();
            play.Run(1);
            MotherBrainGlassShard[] come = [.. room.Projectiles.OfType<MotherBrainGlassShard>().Where(shard => !before.Contains(shard))];
            LookSignal[] cues = heard.Take("mother_brain_glass_");

            // A shard is thrown with the glass's turn, after the shots have moved: each is shown thrown where it is, of nothing.
            LookSignal[] throws = [.. cues.Where(cue => cue.Name == "mother_brain_glass_shard_thrown")];
            Expect.Equal(come.Length, throws.Length);
            foreach (MotherBrainGlassShard shard in come)
                Expect.True(throws.Any(cue => cue.X == shard.Position.X.ToNumber() && cue.Y == shard.Position.Y.ToNumber() && cue.Facts is null), $"a shard thrown at {shard.Position.X.ToNumber()} {shard.Position.Y.ToNumber()}");

            // Its last pane bursting shows the tank shattered at its middle, as it stood.
            LookSignal[] shatters = [.. cues.Where(cue => cue.Name == "mother_brain_glass_shattered")];
            foreach (LookSignal cue in shatters)
            {
                PixelRect stood = tank ?? throw new CheckFailedException("the tank stood as its last pane burst");
                Expect.Equal(stood.Left + stood.Width / 2.0, cue.X);
                Expect.Equal(stood.Top + stood.Height / 2.0, cue.Y);
            }

            Expect.Equal(throws.Length + shatters.Length, cues.Length);
            (shards, shattered) = (shards + throws.Length, shattered + shatters.Length);
        }

        Expect.True(shards > 0, "its panes burst into shards");
        Expect.Equal(1, shattered);
    }

    /// <summary>
    /// Crocomire put on its bridge is told of crumbling once for each piece it steps on, and at the end of it of collapsing at seven
    /// places; it is then told of melting at its own place, and of its skeleton falling apart twice, the first at 480, 54.
    /// </summary>
    [Check]
    public void CrocomiresBridgeIsShownCrumblingUnderItCollapsingAlongItAndItMeltingAndItsSkeletonFallingApartEachWhereItIs()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/crocomire.room", "ToCrocomireSpeedway");
        play.Run(2);
        CuesHeard heard = CuesHeard.In(room);
        Crocomire crocomire = room.Enemies.OfType<Crocomire>().Single();
        int approach = crocomire.Values.BridgeApproachX;
        Expect.Equal(0, heard.Take("crocomire_").Length);

        // Stepping onto the bridge, a piece crumbles under it, and only once for each piece.
        crocomire.Position = PixelPosition.FromWhole(approach, crocomire.Position.Y.Whole);
        play.Run(1);
        LookSignal[] cues = heard.Take("crocomire_");
        Expect.Equal(1, cues.Length);
        Expect.Equal(("crocomire_bridge_crumbling", (double)approach, 176.0), (cues[0].Name, cues[0].X, cues[0].Y));
        crocomire.Position = PixelPosition.FromWhole(approach, crocomire.Position.Y.Whole);
        play.Run(1);
        Expect.Equal(0, heard.Take("crocomire_").Length);
        crocomire.Position = PixelPosition.FromWhole(approach + 16, crocomire.Position.Y.Whole);
        play.Run(1);
        cues = heard.Take("crocomire_");
        Expect.Equal(1, cues.Length);
        Expect.Equal(("crocomire_bridge_crumbling", approach + 32.0, 176.0), (cues[0].Name, cues[0].X, cues[0].Y));

        // Out where it gives way, the whole bridge collapses, shown at each of its seven places.
        crocomire.Position = PixelPosition.FromWhole(crocomire.Values.BridgeCollapseX, crocomire.Position.Y.Whole);
        play.Run(1);
        cues = heard.Take("crocomire_");
        Expect.Equal(7, cues.Length);
        for (int puff = 0; puff < 7; puff++)
            Expect.Equal(("crocomire_bridge_collapsing", approach + 16.0 * puff, puff is 0 or 2 ? 176.0 : 192.0), (cues[puff].Name, cues[puff].X, cues[puff].Y));

        // In the acid, it is shown melting where it is, of itself, on each update it shows itself melting.
        int melting = 0, fallingApart = 0;
        for (int update = 0; update < 4000 && fallingApart < 2; update++)
        {
            // Samus goes back to where its skeleton breaks out of the wall.
            if (room.Player.Position.X.Whole >= crocomire.Values.WallApproachX)
                room.Player.Position = PixelPosition.FromWhole(crocomire.Values.WallApproachX - 64, room.Player.Position.Y.Whole);
            play.Run(1);
            foreach (LookSignal cue in heard.Take("crocomire_"))
            {
                Expect.True(cue.Name is "crocomire_melting" or "crocomire_skeleton_falls_apart", $"no {cue.Name} once the bridge is down");
                if (cue.Name == "crocomire_skeleton_falls_apart" && fallingApart == 0)
                    Expect.Equal((480.0, 54.0), (cue.X, cue.Y));
                var facts = (ThingFacts)cue.Facts!;
                Expect.True(facts.Colours.Count > 0, $"{cue.Name} of its colours");
                Expect.True(facts.Body is not null, $"{cue.Name} of its body");
                if (cue.Name == "crocomire_melting")
                {
                    Expect.True(fallingApart == 0, "it melts only before its skeleton falls apart");
                    Expect.Equal((crocomire.Position.X.ToNumber(), crocomire.Position.Y.ToNumber()), (cue.X, cue.Y));
                    melting++;
                }
                else
                {
                    fallingApart++;
                }
            }
        }

        Expect.True(melting > 10, $"shown melting on {melting} updates");
        Expect.Equal(2, fallingApart);
    }

    /// <summary>
    /// No cue of her shinespark is told while she flies; on the update she begins to crash one is, <c>shinespark_crashed</c>, at
    /// the middle of her body.
    /// </summary>
    [Check]
    public void HerShinesparkIsShownCrashedOnceAtHerMiddleOnTheUpdateItCrashesAndNotAsItFlies()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/blue_brinstar_energy_tank.room", "ToConstructionZone");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(30);
        CuesHeard heard = CuesHeard.In(room);
        var samus = (Game.Samus)play.Session.Player;
        samus.ChangeState(new Game.ShinesparkState(false));
        int crashed = 0;
        for (int update = 0; update < 600 && crashed == 0; update++)
        {
            bool wasCrashing = samus.State is Game.ShinesparkState { IsCrashing: true };
            play.Run(1);
            bool crashes = !wasCrashing && samus.State is Game.ShinesparkState { IsCrashing: true };
            LookSignal[] cues = heard.Take("shinespark_");
            Expect.Equal(crashes ? 1 : 0, cues.Length);
            if (!crashes)
                continue;
            PixelRect body = samus.BodyRect;
            Expect.Equal(("shinespark_crashed", body.Left + body.Width / 2.0, body.Top + body.Height / 2.0), (cues[0].Name, cues[0].X, cues[0].Y));
            crashed++;
        }

        Expect.Equal(1, crashed);
    }

    /// <summary>A look of the game's own, joined to a room's looks, that hears every cue shown in it, in the order they are told.</summary>
    private sealed class CuesHeard : IToldLook
    {
        /// <summary>Every cue told since <see cref="Take"/> was last asked, the first told first.</summary>
        private readonly List<LookSignal> _heard = [];

        /// <summary>One joined to <paramref name="room"/>'s looks.</summary>
        /// <param name="room">The room whose cues are to be heard, from now on.</param>
        public static CuesHeard In(Room room)
        {
            var heard = new CuesHeard();
            room.JoinLook(heard);
            return heard;
        }

        /// <summary>That of the game's own looks, which come after every mod's.</summary>
        public int Rank => ILook.GamesOwn;

        /// <summary>Always, though it draws nothing, so that it is never passed over as a hidden look.</summary>
        public bool IsShown => true;

        /// <summary>None: it takes the place of nothing the game draws.</summary>
        /// <param name="name">The function asked for, whichever it is.</param>
        public LookFunction? Gives(string name) => null;

        /// <summary>Always, so that the room tells its looks what happens even with no mod on.</summary>
        public bool Listens => true;

        /// <summary>Keeps a cue the game shows, and lets every other signal go by.</summary>
        /// <param name="signal">What happened in the room, with its name, place and what it happened to.</param>
        public void Tell(LookSignal signal)
        {
            if (signal.IsCue)
                _heard.Add(signal);
        }

        /// <summary>The cues heard since last asked whose names begin <paramref name="start"/>, forgetting every cue heard.</summary>
        /// <param name="start">What a cue's name must begin with, such as <c>kraid_rock_</c>.</param>
        public LookSignal[] Take(string start)
        {
            LookSignal[] taken = [.. _heard.Where(cue => cue.Name.StartsWith(start, StringComparison.Ordinal))];
            _heard.Clear();
            return taken;
        }
    }
}
