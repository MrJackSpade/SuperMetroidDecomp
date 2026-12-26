using System.Reflection;
using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Enemies;
using Game.Data;

namespace Game.Tests.Mods.SmarterEnemies;

/// <summary>
/// What each of the mod's enemies does that the game's own does not, in a bare room: the floor's top at 224, so that Samus's middle is
/// at 203 as she stands on it, and a ceiling's underside at 32. The Squeepts, Dragons and Sovas have their own (<see cref="SmarterEnemiesChecks"/>).
/// </summary>
public sealed class SmarterPatternChecks
{
    /// <summary>The mod.</summary>
    private static readonly ProjectMod Smarter = new("smarter_enemies");

    /// <summary>The look of each kind that has none of its own, as one of the rooms it lives in gives it.</summary>
    private static readonly Dictionary<string, string> Looks = new()
    {
        ["alcoon"] = "crateria_power_bombs",
        ["atomic"] = "attic_when_area_boss_dead",
        ["cacatac"] = "noob_bridge",
        ["puyo"] = "crab_maze",
        ["sciser"] = "crab_maze",
        ["skultera"] = "west_ocean",
        ["waver"] = "gauntlet_entrance",
    };

    /// <summary>Where Samus stands as each play begins, and her middle's height on the floor.</summary>
    private const int Middle = 512, Standing = 203;

    // Each kind the mod changes, in batches played at once; those with rooms of their own to be checked in are left out.
    [Check]
    public void TheCrawlersAndHoppersPlay() => AllPlay("zoomer zeela sciser zero viola armored_zoomer orange_zoomer sidehopper sidehopper_large sidehopper_tourian dessgeega dessgeega_large puyo boyon");

    [Check]
    public void TheFliersPlay() => AllPlay("mellow mella maridia_fly bull atomic waver multiviola rio holtz geruta skultera metroid mochtroid ripper jet_ripper grapple_ripper");

    [Check]
    public void TheAmbushersPlay() => AllPlay("skree metaree choot zeb zebbo geega gamet zoa yapping_maw beetom owtch cacatac kzan covern alcoon");

    [Check]
    public void TheShootersPlay() => AllPlay("walking_pirate_green walking_pirate_grey walking_pirate_magenta walking_pirate_gold walking_pirate_red walking_pirate_silver " +
        "wall_pirate_grey wall_pirate_magenta wall_pirate_gold wall_pirate_silver ninja_pirate_gold ninja_pirate_silver fune namihe rinka");

    [Check]
    public void TheRestPlay() => AllPlay("evir magdollite kago work_robot oum yard ki_hunter_green ki_hunter_red ki_hunter_yellow boulder");

    /// <summary>One kind after another beside Samus, who runs, jumps and shoots about it: none of the mod's code fails.</summary>
    private static void AllPlay(string kinds)
    {
        using GlitchPlay play = Begun(true);
        foreach (string kind in kinds.Split(' '))
        {
            Enemy[] put = [Put(play, kind, Middle + 90, 150), Put(play, kind, Middle - 90, 190)];
            for (int update = 0; update < 420; update++)
            {
                GameAction way = update / 70 % 2 == 0 ? GameAction.Right : GameAction.Left;
                Kept(play, update % 60 < 25 ? [way, GameAction.Jump] : update % 60 < 40 ? [way, Actions.Run] : update % 10 < 5 ? [Actions.UseInHand] : []);
            }

            foreach (Enemy enemy in play.Room.Enemies.ToList())
                enemy.BeTakenOut();
            Place(play, Middle);
            Expect.True(put.Length == 2, kind);
        }
    }

    /// <summary>What reads her place reads where she is going while she runs, and where she is while she stands.</summary>
    [Check]
    public void TheyAimWhereSheIsGoing()
    {
        using GlitchPlay play = Begun(true);
        foreach (string kind in new[] { "mellow", "bull", "rio", "yapping_maw" })
        {
            Held(play, 30, 300);
            Enemy enemy = Put(play, kind, 420, 90);
            Kept(play);
            Expect.Equal(300, Target(enemy).X.Whole, $"{kind}: she stands");
            for (int update = 0; update < 20; update++)
                Kept(play, GameAction.Right, Actions.Run);
            Expect.True(Target(enemy).X.Whole > play.Session.Player.Position.X.Whole + 8, $"{kind}: she runs, at {play.Session.Player.Position.X.Whole}, and it aims at {Target(enemy).X.Whole}");
            enemy.BeTakenOut();
        }
    }

    /// <summary>Two Metroids or Mochtroids aim to either side of her from afar.</summary>
    [Check]
    public void MetroidsComeFromBothSides()
    {
        using GlitchPlay play = Begun(true);
        foreach (string kind in new[] { "metroid", "mochtroid" })
        {
            Enemy one = Put(play, kind, Middle + 100, 80), other = Put(play, kind, Middle + 140, 80);
            Expect.Equal((Middle - 48, Middle + 48), (Target(one).X.Whole, Target(other).X.Whole), kind);
            one.BeTakenOut();
            Expect.Equal(Middle, Target(other).X.Whole, $"{kind}, alone");
            other.BeTakenOut();
        }
    }

    /// <summary>Of two flies near each other, and of two Skrees, one waits while the other dives.</summary>
    [Check]
    public void TheyDiveOneAfterAnother()
    {
        foreach ((string kind, string dives, string dives2) in new[] { ("mellow", "Diving", "Diving"), ("skree", "Diving", "WindingUp") })
        {
            int Together(bool smarter)
            {
                using GlitchPlay play = Begun(smarter);
                Enemy[] two = [Put(play, kind, Middle - 20, 60), Put(play, kind, Middle + 20, 60)];
                int together = 0, dove = 0;
                for (int update = 0; update < 240; update++)
                {
                    Place(play, Middle);
                    Kept(play);
                    int now = two.Count(enemy => !enemy.IsDead && (Doing(enemy) == dives || Doing(enemy) == dives2));
                    together += now == 2 ? 1 : 0;
                    dove += now;
                }

                Expect.True(dove > 0, $"{kind} dives");
                return together;
            }

            Expect.True(Together(false) > 0, $"the game's own {kind} dive together");
            Expect.Equal(0, Together(true), kind);
        }
    }

    /// <summary>A Skree and a Metaree dive at her from as far to the side as 35 degrees reaches, which the game's own do not, and not from further.</summary>
    [Check]
    public void ADiverSlantsAtHer()
    {
        foreach (string kind in new[] { "skree", "metaree" })
        {
            (bool Dove, int Nearest, int Across) Dives(bool smarter, int away)
            {
                using GlitchPlay play = Begun(smarter);
                Enemy diver = Put(play, kind, Middle + away, 60);
                int nearest = 999, across = 0;
                bool dove = false;
                for (int update = 0; update < 120 && !diver.IsDead; update++)
                {
                    Kept(play);
                    dove |= Doing(diver) == "Diving";
                    int x = diver.Position.X.Whole, y = diver.Position.Y.Whole;
                    across = Math.Max(across, Middle + away - x);
                    nearest = Math.Min(nearest, Math.Max(Math.Abs(x - Middle), Math.Abs(y - Standing) - 16));
                }

                return (dove, nearest, across);
            }

            Expect.False(Dives(false, 90).Dove, $"the game's own {kind} hangs");
            (bool dove, int nearest, int across) = Dives(true, 90);
            Expect.True(dove && nearest <= 12 && across >= 78, $"{kind}: dove {dove}, came within {nearest}, {across} across");
            Expect.False(Dives(true, 115).Dove, $"{kind}: she is out of its reach");
        }
    }

    /// <summary>A Sidehopper takes a small hop to one near and a big one to one far; one on a ceiling waits for her to come within a hop or two.</summary>
    [Check]
    public void AHopperPicksItsHop()
    {
        using GlitchPlay play = Begun(true);
        foreach ((int away, bool big) in new[] { (80, false), (170, true), (80, false), (170, true) })
        {
            Enemy hopper = Put(play, "sidehopper", Middle + away, 210);
            for (int update = 0; update < 90 && Doing(hopper) != "Hopping"; update++)
                Kept(play);
            Expect.Equal(("Hopping", big), (Doing(hopper), Read<bool>(hopper, "_big")), $"{away} off");
            hopper.BeTakenOut();
        }

        Enemy above = Put(play, "sidehopper", Middle + 230, 46, enemy => ((Hopper)enemy).OnCeiling = true);
        for (int update = 0; update < 120; update++)
        {
            Kept(play);
            Expect.Equal("ChoosingHop", Doing(above), "she is far off");
        }

        Place(play, Middle + 90);
        for (int update = 0; update < 60 && Doing(above) != "Hopping"; update++)
            Kept(play);
        Expect.Equal("Hopping", Doing(above), "she is 140 to the side");
    }

    /// <summary>A Puyo takes the hop that comes down nearest her.</summary>
    [Check]
    public void APuyoPicksItsHop()
    {
        using GlitchPlay play = Begun(true);
        foreach ((int away, string hop) in new[] { (30, "small"), (70, "long"), (44, "big") })
        {
            Enemy puyo = Put(play, "puyo", Middle + away, 220);
            for (int update = 0; update < 60 && Doing(puyo) == "Grounded"; update++)
            {
                Place(play, Middle);
                Kept(play);
            }

            Expect.Equal((hop, Facing.Left), (Read<string>(puyo, "_hop"), puyo.Facing), $"{away} off");
            puyo.BeTakenOut();
        }
    }

    /// <summary>A Boyon rests while she stands beside it, though within its reach, and bounces with her over it.</summary>
    [Check]
    public void ABoyonWaitsForHerToCross()
    {
        foreach (bool smarter in new[] { false, true })
        {
            using GlitchPlay play = Begun(smarter);
            Enemy boyon = Put(play, "boyon", Middle + 40, 214);
            Held(play, 60, Middle);
            Expect.Equal(!smarter, Doing(boyon) is "Rising" or "Falling" or "Landed", $"smarter {smarter}, beside");
            Held(play, 6, Middle + 36);
            Expect.True(Doing(boyon) is "Rising" or "Falling" or "Landed", $"smarter {smarter}, over");
        }
    }

    /// <summary>An Atomic with power goes round to the side of her it was not on, and touches her on its way back.</summary>
    [Check]
    public void AnAtomicGoesRoundAndRushes()
    {
        using GlitchPlay play = Begun(true);
        Enemy atomic = Put(play, "atomic", Middle + 100, 180);
        int from = 0, nearest = 999;
        for (int update = 0; update < 420; update++)
        {
            Place(play, Middle);
            Kept(play);
            int across = atomic.Position.X.Whole - Middle, down = atomic.Position.Y.Whole - Standing;
            from = Math.Min(from, across);
            if (from < -60)
                nearest = Math.Min(nearest, Math.Abs(across) + Math.Abs(down));
        }

        Expect.True(from < -60 && nearest < 12, $"it goes round to {from} and comes as near as {nearest}");
    }

    /// <summary>A Waver passes at about her height; a Skultera level with her swims twice as fast, and turns to her; a Ripper she has passed turns back.</summary>
    [Check]
    public void FliersMindWhereSheIs()
    {
        foreach (int from in new[] { 60, 120, 180 })
        {
            using GlitchPlay play = Begun(true);
            Enemy waver = Put(play, "waver", Middle + 170, from, enemy => enemy.StartsFacing = Facing.Left);
            int nearest = 999;
            for (int update = 0; update < 130; update++)
            {
                Kept(play);
                if (Math.Abs(waver.Position.X.Whole - Middle) < 16)
                    nearest = Math.Min(nearest, Math.Abs(waver.Position.Y.Whole - Standing));
            }

            Expect.True(nearest <= 28, $"a Waver from {from} passes her {nearest} off her height");
        }

        int SkulteraGoes(bool smarter, Facing way)
        {
            using GlitchPlay play = Begun(smarter, flooded: true);
            Enemy skultera = Put(play, "skultera", Middle + 120, 195, enemy => enemy.StartsFacing = way);
            for (int update = 0; update < 40; update++)
                Kept(play);
            return (skultera.Position.X - PixelPosition.FromWhole(Middle + 120, 0).X).Whole;
        }

        Expect.True(SkulteraGoes(true, Facing.Left) < SkulteraGoes(false, Facing.Left) - 25, "the Skultera hurries");
        Expect.True(SkulteraGoes(false, Facing.Right) > 30 && SkulteraGoes(true, Facing.Right) < 10, "the Skultera turns");

        foreach (bool smarter in new[] { false, true })
        {
            using GlitchPlay play = Begun(smarter);
            Enemy ripper = Put(play, "ripper", Middle + 50, 190, enemy => enemy.StartsFacing = Facing.Right);
            Kept(play);
            Kept(play);
            Expect.Equal((smarter ? Facing.Left : Facing.Right, 190), (ripper.Facing, ripper.Position.Y.Whole));
        }
    }

    /// <summary>
    /// A Skultera that swims well above her, as those of the West Ocean do over its floor, swims down at her and reaches her, whichever way
    /// it faced, and goes back to its own depth once she is gone; the game's own swims by over her.
    /// </summary>
    [Check]
    public void ASkulteraSwimsDownAtHer()
    {
        foreach (Facing way in new[] { Facing.Left, Facing.Right })
        {
            foreach (bool smarter in new[] { false, true })
            {
                using GlitchPlay play = Begun(smarter, flooded: true);
                Enemy skultera = Put(play, "skultera", Middle + 110, Standing - 72, enemy => enemy.StartsFacing = way);
                int nearest = 999;
                for (int update = 0; update < 260; update++)
                {
                    Kept(play);
                    nearest = Math.Min(nearest, Math.Max(Math.Abs(skultera.Position.X.Whole - Middle), Math.Abs(skultera.Position.Y.Whole - Standing)));
                }

                Expect.True(smarter ? nearest <= 16 : nearest > 40, $"smarter {smarter}, facing {way}: it comes within {nearest} of her");
                if (!smarter)
                    continue;
                Held(play, 200, 60);
                Expect.True(Math.Abs(skultera.Position.Y.Whole - (Standing - 72)) <= 20, $"it is back at its depth: {skultera.Position.Y.Whole}");
            }
        }
    }

    /// <summary>A Multiviola leaves the floor for her, on whichever side of it she is.</summary>
    [Check]
    public void AMultiviolaBouncesTowardHer()
    {
        foreach (int side in new[] { -1, 1 })
        {
            using GlitchPlay play = Begun(true);
            // Down, and across the way she is not.
            Enemy viola = Put(play, "multiviola", Middle - side * 60, 120, enemy => (((Multiviola)enemy).Heading, ((Multiviola)enemy).Speed) = (side > 0 ? 40 : 88, 3));
            int before = Read<int>(viola, "_heading");
            for (int update = 0; update < 90 && Read<int>(viola, "_heading") == before; update++)
                Kept(play);
            int from = viola.Position.X.Whole;
            Expect.True(Read<int>(viola, "_heading") != before, "it meets the floor");
            for (int update = 0; update < 10; update++)
                Kept(play);
            Expect.True((viola.Position.X.Whole - from) * Math.Sign(Middle - from) > 0, $"it goes from {from} to {viola.Position.X.Whole}, with her at {Middle}");
        }
    }

    /// <summary>A Rio's swoop and a Holtz's pass through her as she runs, where the game's own come down behind her.</summary>
    [Check]
    public void SwoopsLeadHer()
    {
        foreach (string kind in new[] { "rio", "holtz", "geruta" })
        {
            int Nearest(bool smarter)
            {
                using GlitchPlay play = Begun(smarter);
                Place(play, 180);
                Enemy swooper = Put(play, kind, 420, 60);
                int nearest = 999;
                for (int update = 0; update < 150; update++)
                {
                    Kept(play, GameAction.Right);
                    PixelPosition her = play.Session.Player.Position;
                    if (Math.Abs(swooper.Position.Y.Whole - her.Y.Whole) < 24)
                        nearest = Math.Min(nearest, Math.Abs(swooper.Position.X.Whole - her.X.Whole));
                }

                return nearest;
            }

            Expect.True(Nearest(true) <= 24, $"{kind} meets her within {Nearest(true)}, the game's own within {Nearest(false)}");
        }
    }

    /// <summary>A Rio swoops at her from 220 pixels to the side and comes down on her, where the game's own hangs on.</summary>
    [Check]
    public void ARioSwoopsFromFurtherAway()
    {
        int Nearest(bool smarter)
        {
            using GlitchPlay play = Begun(smarter);
            Place(play, 180);
            Enemy rio = Put(play, "rio", 400, 60);
            int nearest = 999;
            for (int update = 0; update < 120; update++)
            {
                Kept(play);
                PixelPosition her = play.Session.Player.Position;
                if (Math.Abs(rio.Position.Y.Whole - her.Y.Whole) < 24)
                    nearest = Math.Min(nearest, Math.Abs(rio.Position.X.Whole - her.X.Whole));
            }

            return nearest;
        }

        Expect.Equal(999, Nearest(false));
        Expect.True(Nearest(true) <= 24, $"it comes within {Nearest(true)} of her");
    }

    /// <summary>A Choot lets her stand beside it and springs under her jump; it ends where it began.</summary>
    [Check]
    public void AChootSpringsUnderAJump()
    {
        using GlitchPlay play = Begun(true);
        Enemy choot = Put(play, "choot", Middle + 40, 160);
        Held(play, 60, Middle);
        Expect.Equal("Resting", Doing(choot));
        for (int update = 0; update < 20; update++)
            Kept(play, GameAction.Jump);
        Expect.True(Doing(choot) is "Springing" or "Floating", Doing(choot));
        for (int update = 0; update < 400 && Doing(choot) != "Resting"; update++)
            Kept(play);
        Expect.Equal((Middle + 40, 160), (choot.Position.X.Whole, choot.Position.Y.Whole));
    }

    /// <summary>A Zeb, a Geega and the Gamets fly past her, turn, and come at her again, at her height; the game's own fly off.</summary>
    [Check]
    public void PipeBugsTurnAndFollowHer()
    {
        foreach ((string kind, int away, int y) in new[] { ("zeb", 50, 216), ("geega", 110, 180), ("gamet", 30, 216) })
        {
            (int Passes, int Turns) Flies(bool smarter)
            {
                using GlitchPlay play = Begun(smarter);
                Enemy bug = Put(play, kind, Middle + away, y, enemy => enemy.StartsFacing = Facing.Left);
                int passes = 0, turns = 0;
                bool near = false;
                Facing? went = null;
                for (int update = 0; update < 700; update++)
                {
                    Kept(play);
                    if ((bug is PipeBug pipe ? pipe.Now.ToString() : Doing(bug)) is not ("Flying" or "FlyingOn" or "Dipping" or "Climbing"))
                    {
                        (went, near) = (null, false);
                        continue;
                    }

                    turns += went is { } before && before != bug.Facing ? 1 : 0;
                    went = bug.Facing;
                    bool now = Math.Abs(bug.Position.X.Whole - Middle) < 10 && Math.Abs(bug.Position.Y.Whole - Standing) < 24;
                    passes += now && !near ? 1 : 0;
                    near = now;
                }

                return (passes, turns);
            }

            Expect.Equal(0, Flies(false).Turns, $"the game's own {kind} never turns");
            (int passes, int turned) = Flies(true);
            Expect.True(turned >= 2 && passes >= 3, $"{kind} turns {turned} times and comes at her {passes} times");
        }
    }

    /// <summary>A Zeb that is after her goes up as she does.</summary>
    [Check]
    public void APipeBugFollowsHerUp()
    {
        using GlitchPlay play = Begun(true);
        Enemy zeb = Put(play, "zeb", Middle + 50, 216);
        for (int update = 0; update < 200 && ((PipeBug)zeb).Now.ToString() != "Flying"; update++)
            Kept(play);
        for (int update = 0; update < 260; update++)
        {
            play.Session.Player.Position = PixelPosition.FromWhole(Middle, 110);
            play.Session.Player.Velocity = PixelVelocity.Zero;
            Kept(play);
        }

        Expect.True(Math.Abs(zeb.Position.Y.Whole - 110) < 24, $"it is at {zeb.Position.Y.Whole}, with her at 110");
    }

    /// <summary>A crawler on a wall lets go with her beneath it, and one that is not over her does not.</summary>
    [Check]
    public void ACrawlerFallsFromAWall()
    {
        foreach ((bool smarter, int her) in new[] { (false, 992), (true, 992), (true, 900) })
        {
            using GlitchPlay play = Begun(smarter);
            // The room's right wall begins at 1008.
            Enemy zoomer = Put(play, "zoomer", 1000, 100, enemy => (((Crawler)enemy).StartsOn, ((Crawler)enemy).PressesUp) = (Engine.Actors.Movement.SurfaceCrawl.Clings.Right, true));
            bool fell = false;
            int before = zoomer.Position.Y.Whole;
            for (int update = 0; update < 80; update++)
            {
                Place(play, her);
                Kept(play);
                fell |= zoomer.Position.Y.Whole - before >= 3;
                before = zoomer.Position.Y.Whole;
            }

            Expect.Equal(smarter && her == 992, fell, $"smarter {smarter}, with her at {her}: it is at {zoomer.Position}");
        }
    }

    /// <summary>A Beetom keeps still while she looks at it, and comes at her while she looks away.</summary>
    [Check]
    public void ABeetomCreepsUp()
    {
        using GlitchPlay play = Begun(true);
        Enemy beetom = Put(play, "beetom", Middle + 140, 216);
        Look(play, Facing.Right);
        for (int update = 0; update < 40; update++)
            Kept(play);
        int at = beetom.Position.X.Whole;
        for (int update = 0; update < 100; update++)
            Kept(play);
        Expect.Equal(at, beetom.Position.X.Whole, "she looks at it");
        Look(play, Facing.Left);
        at = beetom.Position.X.Whole;
        for (int update = 0; update < 60; update++)
            Kept(play);
        Expect.True(beetom.Position.X.Whole < at - 25, $"she looks away, and it goes from {at} to {beetom.Position.X.Whole}");
    }

    /// <summary>An Owtch goes under for a shot of hers and not of itself, and comes up at the end of its sand nearest her.</summary>
    [Check]
    public void AnOwtchDucksHerShots()
    {
        using GlitchPlay play = Begun(true);
        Enemy owtch = Put(play, "owtch", Middle + 90, 205);
        for (int update = 0; update < 300; update++)
        {
            Kept(play);
            Expect.True(Doing(owtch) is "MovingLeft" or "MovingRight" or "TurningAtLeftEnd", $"it is {Doing(owtch)} with no shot near");
        }

        Look(play, Facing.Right);
        bool under = false;
        int up = 0;
        for (int update = 0; update < 260 && up == 0; update++)
        {
            Kept(play, update < 40 && update % 8 < 4 ? [Actions.UseInHand] : []);
            under |= Doing(owtch) == "Underground";
            if (under && Doing(owtch) is "MovingLeft" or "MovingRight" && under)
                up = owtch.Position.X.Whole;
        }

        Expect.True(under && up <= Middle + 90 - 28, $"under {under}, up at {up}");
    }

    /// <summary>A Cacatac throws with her on a spike's line and not otherwise; a Fune spits with her in its line and not otherwise.</summary>
    [Check]
    public void TheyHoldWhatWouldMiss()
    {
        using GlitchPlay play = Begun(true);
        Enemy cacatac = Put(play, "cacatac", Middle + 240, 214);
        Enemy fune = Put(play, "fune", Middle + 100, 110, enemy => (((Fune)enemy).CooldownUpdates, enemy.StartsFacing) = (32, Facing.Left));
        Held(play, 400, Middle);
        Expect.Equal(0, play.Room.Projectiles.Count(static shot => shot.Side == HitSide.Enemies), "she is on no line");
        fune.Position = PixelPosition.FromWhole(Middle + 100, Standing);
        Held(play, 60, Middle);
        Expect.True(play.Room.Projectiles.Any(shot => ReferenceEquals(shot.Launcher, fune)), "the Fune spits");
        fune.BeTakenOut();
        bool throws = false;
        for (int update = 0; update < 120; update++)
        {
            Held(play, 1, Middle + 160);
            throws |= play.Room.Projectiles.Any(shot => ReferenceEquals(shot.Launcher, cacatac));
        }

        Expect.True(throws, "the Cacatac throws");
    }

    /// <summary>A Kzan waits while she stands off and drops with her beneath; a Boulder waits while she stands off and drops ahead of her as she comes.</summary>
    [Check]
    public void TheyDropAsSheComes()
    {
        using GlitchPlay play = Begun(true);
        Enemy kzan = Put(play, "kzan", Middle + 100, 90, enemy => (((Kzan)enemy).FallSpeed, ((Kzan)enemy).FallWait, ((Kzan)enemy).FallDistance) = (4, 16, 80));
        Held(play, 200, Middle);
        Expect.Equal(90, kzan.Position.Y.Whole, "she stands off");
        Held(play, 20, Middle + 95);
        Expect.True(kzan.Position.Y.Whole > 120, "she is beneath");
        kzan.BeTakenOut();

        Place(play, 200);
        Enemy boulder = Put(play, "boulder", 420, 208, enemy =>
        {
            var falls = (Boulder)enemy;
            (falls.TriggerHeight, falls.TriggerReach, falls.DropHeight, falls.BreaksOnLanding, falls.Rolls) = (200, 80, 114, true, Facing.Left);
        });
        Held(play, 60, 200);
        Expect.Equal("Waiting", Doing(boulder));
        int lands = 0;
        for (int update = 0; update < 200 && lands == 0; update++)
        {
            Kept(play, GameAction.Right);
            if (Doing(boulder) is "Rebounding" or "Falling")
                lands = play.Session.Player.Position.X.Whole;
        }

        Expect.True(lands is > 340 and < 425, $"it lands at 420 with her at {lands}");
    }

    /// <summary>A Covern appears behind her, and drifts at her.</summary>
    [Check]
    public void ACovernAppearsBehindHer()
    {
        using GlitchPlay play = Begun(true);
        Enemy covern = Put(play, "covern", 100, 60);
        Look(play, Facing.Right);
        for (int update = 0; update < 700 && Doing(covern) != "Bobbing"; update++)
            Kept(play);
        Expect.Equal(Middle - 56, covern.Position.X.Whole);
        for (int update = 0; update < 30; update++)
            Kept(play);
        Expect.True(covern.Position.X.Whole >= Middle - 36, $"it drifts to {covern.Position.X.Whole}");
    }

    /// <summary>An Alcoon keeps hidden while she faces it, and leaps out once she looks away; an Oum lunges only at her back.</summary>
    [Check]
    public void TheyComeAtHerBack()
    {
        using GlitchPlay play = Begun(true);
        Enemy alcoon = Put(play, "alcoon", Middle + 60, 250);
        Look(play, Facing.Right);
        for (int update = 0; update < 100; update++)
            Kept(play);
        Expect.Equal("Hidden", Doing(alcoon));
        Look(play, Facing.Left);
        for (int update = 0; update < 5; update++)
            Kept(play);
        Expect.Equal("LeapingOut", Doing(alcoon));
        alcoon.BeTakenOut();

        foreach (Facing way in new[] { Facing.Right, Facing.Left })
        {
            Look(play, way);
            Enemy oum = Put(play, "oum", Middle + 60, 196);
            bool lunged = false;
            for (int update = 0; update < 600; update++)
            {
                Place(play, oum.Position.X.Whole - 22);
                play.Session.Player.Facing = way;
                Kept(play);
                lunged |= Doing(oum) == "Attacking";
            }

            Expect.Equal(way == Facing.Left, lunged, $"she faces {way}");
            oum.BeTakenOut();
        }
    }

    /// <summary>A Yard comes on faster while she looks away.</summary>
    [Check]
    public void AYardCreepsUp()
    {
        int Goes(bool smarter)
        {
            using GlitchPlay play = Begun(smarter);
            Look(play, Facing.Left);
            Enemy yard = Put(play, "yard", Middle + 150, 214, enemy => ((Yard)enemy).Clockwise = true);
            for (int update = 0; update < 160; update++)
                Kept(play);
            return yard.Position.X.Whole - (Middle + 150);
        }

        Expect.True(Goes(false) > 20 && Goes(true) < -40, "it turns to her");
    }

    /// <summary>A walking pirate near her backs off, and its lasers pass through her; one on a wall waits for her to leave the ground.</summary>
    [Check]
    public void PiratesKeepOffAndTakeHerHeight()
    {
        using GlitchPlay play = Begun(true);
        Enemy walks = Put(play, "walking_pirate_green", Middle + 60, 200, enemy => (((WalkingPirate)enemy).PatrolReach, enemy.StartsFacing) = (160, Facing.Left));
        int furthest = 0;
        for (int update = 0; update < 500; update++)
        {
            Place(play, Middle);
            Kept(play);
            furthest = Math.Max(furthest, walks.Position.X.Whole - Middle);
        }

        Expect.True(furthest >= 70, $"it backs off to {furthest}");
        walks.BeTakenOut();

        foreach (bool jumps in new[] { false, true })
        {
            Place(play, Middle);
            Enemy climbs = Put(play, "wall_pirate_silver", Middle + 100, 180, enemy => (((WallPirate)enemy).Wall, ((WallPirate)enemy).JumpSpan) = (Facing.Right, 132));
            int went = 0;
            for (; went < 200 && Doing(climbs) == "Climbing"; went++)
            {
                climbs.Position = climbs.Position with { Y = Pixels.FromWhole(180) };
                Kept(play, jumps && went >= 20 ? [GameAction.Jump] : []);
            }

            Expect.True(jumps ? went is > 15 and < 40 : went >= 70, $"jumping {jumps}: it goes after {went}");
            climbs.BeTakenOut();
        }
    }

    /// <summary>
    /// A walking pirate's lasers leave its claws, as the game's own do, no more than eight pixels above or below its middle, whether she is
    /// level with it, above it or below it, slant to pass through her, and are drawn along the way they go.
    /// </summary>
    [Check]
    public void APiratesLasersLeaveItsClawsAndSlantToHer()
    {
        foreach (int lower in new[] { -30, 0, 30 })
        {
            using GlitchPlay play = Begun(true);
            Enemy pirate = Put(play, "walking_pirate_green", Middle + 130, 130, enemy => enemy.StartsFacing = Facing.Left);
            var seen = new HashSet<ulong>();
            int nearest = 999;
            for (int update = 0; update < 260; update++)
            {
                // Both are held where they are, in the air.
                pirate.Position = PixelPosition.FromWhole(Middle + 130, 130);
                play.Session.Player.Position = PixelPosition.FromWhole(Middle, 130 + lower);
                play.Session.Player.Velocity = PixelVelocity.Zero;
                Kept(play);
                foreach (Projectile laser in play.Room.Projectiles.Where(shot => ReferenceEquals(shot.Launcher, pirate)))
                {
                    if (seen.Add(laser.GetInstanceId()))
                        Expect.True(Math.Abs(laser.Position.Y.Whole - 130) <= 11, $"with her {lower} lower one leaves at {laser.Position.Y.Whole - 130}");
                    double along = Math.Atan2(Wide(laser.Velocity.Y), -Wide(laser.Velocity.X)) * 180 / Math.PI;
                    Expect.True(Math.Abs(-along - laser.Lean) <= 0.51, $"with her {lower} lower one goes {along} degrees down and is drawn turned {laser.Lean}");
                    if (Math.Abs(laser.Position.X.Whole - Middle) < 6)
                        nearest = Math.Min(nearest, Math.Abs(laser.Position.Y.Whole - (130 + lower)));
                }
            }

            Expect.True(seen.Count > 0 && nearest <= 14, $"with her {lower} lower, of {seen.Count} the nearest passes {nearest} off");
        }
    }

    /// <summary>A ninja pirate kicks her for staying near, out of the reach of the game's own kick.</summary>
    [Check]
    public void ANinjaPirateKicksHerForStaying()
    {
        foreach (bool smarter in new[] { false, true })
        {
            using GlitchPlay play = Begun(smarter);
            Enemy ninja = Put(play, "ninja_pirate_gold", Middle, 195, enemy => (((NinjaPirate)enemy).StartsAtLeftPost, ((NinjaPirate)enemy).PostDistance) = (true, 192));
            bool kicked = false;
            for (int update = 0; update < 200; update++)
            {
                Place(play, ninja.Position.X.Whole - 52);
                Kept(play);
                kicked |= ninja.Playing.StartsWith("kick", StringComparison.Ordinal);
            }

            Expect.Equal(smarter, kicked, $"smarter {smarter}");
        }
    }

    /// <summary>A Rinka goes at her; a Work Robot fires only what goes at her.</summary>
    [Check]
    public void ShotsGoWhereSheIs()
    {
        using (GlitchPlay play = Begun(true))
        {
            Place(play, 300);
            Enemy rinka = Put(play, "rinka", 420, 80);
            for (int update = 0; update < 200 && Doing(rinka) != "Flying"; update++)
                Held(play, 1, 300);
            Expect.True(rinka.Velocity.X.IsNegative && Math.Abs(Speed(rinka.Velocity) - 1.125) < 0.05, $"it flies at {Speed(rinka.Velocity)}");
            rinka.BeTakenOut();
        }

        using GlitchPlay robots = Begun(true);
        Enemy robot = Put(robots, "work_robot", Middle + 130, 192);
        int fired = 0;
        for (int update = 0; update < 900; update++)
        {
            Held(robots, 1, Middle);
            foreach (Projectile laser in robots.Room.Projectiles.Where(shot => ReferenceEquals(shot.Launcher, robot)))
            {
                fired++;
                Expect.True(laser.Velocity.X.IsNegative == Middle < robot.Position.X.Whole && Wide(laser.Velocity.Y) >= 0, $"a laser goes {laser.Velocity.X} {laser.Velocity.Y}");
            }
        }

        Expect.True(fired > 0, "it fires");
    }

    /// <summary>What an Alcoon, a Magdollite and an Evir throw passes through her: hers is the height it has as it reaches her.</summary>
    [Check]
    public void WhatIsThrownPassesThroughHer()
    {
        using GlitchPlay play = Begun(true);
        foreach ((string kind, int away, int y, Facing looks) in new[] { ("alcoon", 70, 250, Facing.Left), ("magdollite", 90, 216, Facing.Right), ("evir", 100, 90, Facing.Right) })
        {
            Look(play, looks);
            // She stands of herself: put at her place each update she would be falling to it.
            Place(play, Middle);
            for (int update = 0; update < 30; update++)
                Kept(play);
            Enemy thrower = Put(play, kind, Middle + away, y);
            int nearest = 999, thrown = 0;
            var seen = new HashSet<ulong>();
            for (int update = 0; update < 500; update++)
            {
                Kept(play);
                IEnumerable<(ulong Id, PixelPosition At)> flying = kind == "evir"
                    ? play.Room.Enemies.OfType<EvirSpit>().Where(static spit => spit.IsFlying).Select(static spit => (spit.GetInstanceId(), spit.Position))
                    : play.Room.Projectiles.Where(shot => ReferenceEquals(shot.Launcher, thrower)).Select(static shot => (shot.GetInstanceId(), shot.Position));
                foreach ((ulong id, PixelPosition at) in flying.ToList())
                {
                    thrown += seen.Add(id) ? 1 : 0;
                    if (Math.Abs(at.X.Whole - Middle) < 8)
                        nearest = Math.Min(nearest, Math.Abs(at.Y.Whole - Standing));
                }
            }

            Expect.True(thrown > 0 && nearest <= 12, $"{kind}: of {thrown} thrown the nearest passes {nearest} off");
            foreach (Enemy enemy in play.Room.Enemies.ToList())
                enemy.BeTakenOut();
        }
    }

    /// <summary>A Zoa rises to where a jump is taking her; a ninja pirate throws a claw low at one in the air between its posts, where the game's own throws none.</summary>
    [Check]
    public void TheyMindAJump()
    {
        using GlitchPlay play = Begun(true);
        Enemy zoa = Put(play, "zoa", Middle + 90, 216);
        Kept(play);
        Expect.True(Math.Abs(Target(zoa).Y.Whole - play.Session.Player.Position.Y.Whole) <= 1, "she stands");
        for (int update = 0; update < 8; update++)
            Kept(play, GameAction.Jump);
        Expect.True(Target(zoa).Y.Whole < play.Session.Player.Position.Y.Whole - 8, "she rises");
        zoa.BeTakenOut();

        foreach (bool smarter in new[] { false, true })
        {
            using GlitchPlay post = Begun(smarter);
            Enemy ninja = Put(post, "ninja_pirate_gold", Middle - 60, 195, enemy => (((NinjaPirate)enemy).StartsAtLeftPost, ((NinjaPirate)enemy).PostDistance) = (true, 256));
            int floor = Read<int>(ninja, "_floorY"), thrown = 0;
            var seen = new HashSet<ulong>();
            for (int update = 0; update < 400; update++)
            {
                Kept(post, update % 50 < 20 ? [GameAction.Jump] : []);
                foreach (Projectile claw in post.Room.Projectiles.Where(shot => ReferenceEquals(shot.Launcher, ninja) && seen.Add(shot.GetInstanceId())))
                {
                    thrown++;
                    Expect.True(claw.Position.Y.Whole >= floor, $"a claw leaves at {claw.Position.Y.Whole}, its floor at {floor}");
                }
            }

            Expect.Equal(smarter, thrown > 0, $"smarter {smarter}: {thrown} claws");
        }
    }

    /// <summary>A Yapping Maw catches her where the game's own does not reach, and is out at her in half as long.</summary>
    [Check]
    public void AYappingMawReachesFurtherAndFaster()
    {
        (int Took, bool Held) Strikes(bool smarter, int away)
        {
            using GlitchPlay play = Begun(smarter);
            play.Session.Player.BeInvincibleFor(0);
            Place(play, Middle);
            for (int update = 0; update < 30; update++)
                play.Step();
            Enemy maw = Put(play, "yapping_maw", Middle + away, 216, enemy => ((YappingMaw)enemy).ActivationDistance = 64);
            int began = -1, took = 0;
            bool held = false;
            for (int update = 0; update < 260; update++)
            {
                maw.AlwaysActive = true;
                play.Step();
                began = began < 0 && Doing(maw) == "Striking" ? update : began;
                took = took == 0 && began >= 0 && Read<bool>(maw, "_drawingBack") ? update - began : took;
                held |= Math.Abs(play.Session.Player.Position.X.Whole - Middle) > 8;
            }

            return (took, held);
        }

        (int Took, bool Held) own = Strikes(false, 50), smart = Strikes(true, 50);
        Expect.True(own.Took > 0 && smart.Took > 0 && smart.Took <= own.Took / 2 + 2, $"it is out in {smart.Took} updates, the game's own in {own.Took}");
        Expect.Equal((false, true), (Strikes(false, 84).Held, Strikes(true, 84).Held), "84 pixels off");
    }

    /// <summary>
    /// A Kago's bugs come down on her at least three times as often as the game's own, and play goes on as they hit her, are shot and
    /// are gone, which stopped it (#5745).
    /// </summary>
    [Check]
    public void AKagosBugsPounceAndMayBeGone()
    {
        (int Near, int Gone) Bugs(bool smarter)
        {
            using GlitchPlay play = Begun(smarter);
            Enemy kago = Put(play, "kago", Middle + 130, 208, enemy => ((Kago)enemy).HitCount = 1000);
            int near = 0;
            var seen = new HashSet<ulong>();
            var on = new HashSet<ulong>();
            for (int update = 0; update < 900; update++)
            {
                if (update % 100 == 0)
                    kago.TakeHit(new Hit(0, HitSide.Player, new HitKind(HitKinds.Beam)), kago.GetNode<Collider>("Hurtbox"));
                Held(play, 1, Middle);
                KagoBug[] bugs = [.. play.Room.Projectiles.OfType<KagoBug>()];
                foreach (KagoBug bug in bugs)
                {
                    seen.Add(bug.GetInstanceId());
                    bool there = Math.Abs(bug.Position.X.Whole - Middle) < 14 && Math.Abs(bug.Position.Y.Whole - Standing) < 26;
                    near += there && on.Add(bug.GetInstanceId()) ? 1 : 0;
                    if (!there)
                        on.Remove(bug.GetInstanceId());
                }

                // One is shot now and then.
                if (update % 170 == 169 && bugs.FirstOrDefault() is { } first)
                    first.TakeHit(new Hit(100, HitSide.Player, new HitKind(HitKinds.Beam)), first.GetChildren().OfType<Collider>().First());
            }

            return (near, seen.Count - play.Room.Projectiles.OfType<KagoBug>().Count());
        }

        (int Near, int Gone) own = Bugs(false), smart = Bugs(true);
        Expect.True(smart.Near >= 3 && smart.Near >= own.Near * 3, $"they come at her {smart.Near} times, the game's own {own.Near}");
        Expect.True(smart.Gone > 0, "some are gone");
    }

    /// <summary>A Ki-Hunter swoops ahead of her as she runs.</summary>
    [Check]
    public void AKiHunterLeadsItsSwoop()
    {
        using GlitchPlay play = Begun(true);
        Place(play, 300);
        Enemy hunter = Put(play, "ki_hunter_green", 440, 100);
        for (int update = 0; update < 200 && Doing(hunter) != "Swooping"; update++)
            Kept(play, GameAction.Right);
        int her = play.Session.Player.Position.X.Whole, aims = Read<int>(hunter, "_swoopTargetX");
        Expect.True(Doing(hunter) == "Swooping" && aims > her + 20, $"it is {Doing(hunter)} at {aims}, with her at {her}");
    }

    /// <summary>Play begun in the bare room, with all she can have.</summary>
    private static GlitchPlay Begun(bool smarter, bool flooded = false)
    {
        var play = new GlitchPlay(GlitchRoom.Open($"smarter_{smarter}_{flooded}", 64, 18, static (column, row) => row is 0 or 1 or >= 14 || column is 0 or 63) with { Liquid = flooded ? ("liquids/water.json", 40) : null },
            PixelPosition.FromWhole(Middle, Standing), Facing.Right, projectMods: smarter ? [Smarter] : []);
        play.Steps(5);
        return play;
    }

    /// <summary>An enemy put in the room in play.</summary>
    private static Enemy Put(GlitchPlay play, string kind, int x, int y, Action<Enemy>? set = null)
    {
        Enemy enemy = play.Session.Content.MakeEnemy($"enemies/{kind}.json");
        enemy.Position = PixelPosition.FromWhole(x, y);
        enemy.AlwaysActive = true;
        if (Looks.TryGetValue(kind, out string? look))
            enemy.Look = look;
        if (enemy is Choot choot)
            choot.FallingPath = "normal";
        set?.Invoke(enemy);
        play.Room.Spawn(enemy);
        // One put near the floor stands on it.
        if (y is > 190 and < 224 && enemy.Position.Y.Whole == y && enemy.GetNodeOrNull<Collider>("Body") is { } body)
            enemy.Position += PixelOffset.FromWhole(0, 224 - body.RoomRect.Bottom);
        return enemy;
    }

    /// <summary>One update, Samus's energy kept full and nothing able to hurt her.</summary>
    private static void Kept(GlitchPlay play, params GameAction[] held)
    {
        Inventory inventory = play.Session.Player.Inventory;
        inventory.Add(Inventory.Energy, inventory.Capacity(Inventory.Energy));
        play.Session.Player.BeInvincibleFor(10);
        // Each acts wherever the view is.
        foreach (Enemy enemy in play.Room.Enemies)
            enemy.AlwaysActive = true;
        play.Step(held);
    }

    /// <summary>Updates with her kept standing at a place.</summary>
    private static void Held(GlitchPlay play, int updates, int x)
    {
        for (int update = 0; update < updates; update++)
        {
            Place(play, x);
            Kept(play);
        }
    }

    /// <summary>Has her stand at a place across the floor.</summary>
    private static void Place(GlitchPlay play, int x) => play.Session.Player.Position = PixelPosition.FromWhole(x, Standing);

    /// <summary>Has her turn, and stand where she stood.</summary>
    private static void Look(GlitchPlay play, Facing way)
    {
        int x = play.Session.Player.Position.X.Whole;
        for (int update = 0; update < 12; update++)
            Kept(play, way == Facing.Left ? GameAction.Left : GameAction.Right);
        play.Steps(8);
        Place(play, x);
        Expect.Equal(way, play.Session.Player.Facing);
    }

    /// <summary>What an enemy is doing, by its stage's name.</summary>
    private static string Doing(object thing) => Member<FieldInfo>(thing, "_doing", static (type, name, flags) => type.GetField(name, flags)).GetValue(thing)!.ToString()!;

    /// <summary>A field of an enemy's.</summary>
    private static T Read<T>(object thing, string field) => (T)Member<FieldInfo>(thing, field, static (type, name, flags) => type.GetField(name, flags)).GetValue(thing)!;

    /// <summary>Where an enemy takes Samus to be.</summary>
    private static PixelPosition Target(Enemy enemy) => (PixelPosition)Member<PropertyInfo>(enemy, "Target", static (type, name, flags) => type.GetProperty(name, flags)).GetValue(enemy)!;

    /// <summary>A member of a thing's class or of one it derives from.</summary>
    private static T Member<T>(object thing, string name, Func<Type, string, BindingFlags, T?> find)
        where T : MemberInfo
    {
        for (Type? type = thing.GetType(); type is not null; type = type.BaseType)
        {
            if (find(type, name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) is { } found)
                return found;
        }

        throw new CheckFailedException($"{thing.GetType().Name} has no {name}.");
    }

    /// <summary>A distance as a number of pixels.</summary>
    private static double Wide(Pixels distance) => distance.Whole + distance.Fraction / 65536.0;

    /// <summary>How fast a velocity is.</summary>
    private static double Speed(PixelVelocity velocity) => Math.Sqrt(Wide(velocity.X) * Wide(velocity.X) + Wide(velocity.Y) * Wide(velocity.Y));
}
