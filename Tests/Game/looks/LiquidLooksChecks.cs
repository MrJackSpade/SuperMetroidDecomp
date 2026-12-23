using Engine.World.Effects;
using System.Text.RegularExpressions;
using Engine.Actors;
using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own water, lava and acid as pull request #5233 draws them but for their moving surface (#5234): the water below its surface, the
/// splashes, the bubbles of her breath, lava's and acid's look and the lamps over acid, each the same as the mod Pixel Effects has it with the surface moving
/// (<c>Mods/pixel_effects</c>, <c>looks/liquids</c>, #5478), drawn once with the mod on and off, and none of it read by play.
/// </summary>
public sealed class LiquidLooksChecks
{
    private const string WaterRoom = "rooms/brinstar/skree_boost.room", WaterEntry = "ToRedTower";
    private const string LavaRoom = "rooms/norfair/lava_dive.room", LavaEntry = "ToKronicBoost";
    private const string AcidRoom = "rooms/crateria/gauntlet_entrance.room", AcidEntry = "ToLandingSite";

    private static readonly (string Room, string Entry)[] Liquids = [(WaterRoom, WaterEntry), (LavaRoom, LavaEntry), (AcidRoom, AcidEntry)];

    [Check]
    public void HerSplashesAndTheEnemiesAreThrownWithNoModAsTheModThrowsThemOnEveryUpdate()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            string[] mods, games;
            using (var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
                mods = Splashing(modded, scene, entry, room => RingsOf((ShaderMaterial)ModsPen(room).Material));
            using (var play = new ModPlaying(ModPlaying.NewGame, static _ => { }))
                games = Splashing(play, scene, entry, room => RingsOf(LookOf(room)));
            Expect.True(ThrownIn(mods[^1]).Length >= 2, $"the mod throws splashes in {scene}: {mods[^1]}");
            for (int update = 0; update < mods.Length; update++)
                Expect.Equal(games[update], mods[update], $"the splashes on update {update} in {scene}");
        }
    }

    [Check]
    public void TheSplashesAreThrownOnceHoweverManyUpdatesAFrameShowsAndStandStillWhilePlayDoes()
    {
        string? first = null;
        foreach ((int updates, int frames) in new[] { (1, 1), (2, 1), (1, 3) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            string[] rings = Splashing(play, WaterRoom, WaterEntry, room => RingsOf(LookOf(room)), updates, frames);
            Expect.True(rings[^1].Length > 100, "splashes are thrown");
            string thrown = string.Join("\n", ThrownIn(rings[^1]));
            Expect.Equal(first ?? thrown, thrown, $"{updates} updates to {frames} frames");
            first = thrown;
        }
    }

    [Check]
    public void TheGamesOwnSplashShowsNothingBesideTheWatersAndShowsAgainWithReducedMotionOrThe3DEffectsOff()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = Begin(play, scene, entry);
            Dive(play, room);
            Effect splash = SplashOf(room);
            Expect.False(ShowsOwn(splash), $"the cartridge's splash is not shown in {scene}");
            Expect.True(Thrown(LookOf(room)) > 0, "the liquid's own is thrown");
            Expect.Equal(0f, (float)LookOf(room).GetShaderParameter("steady"));

            Set(play, static display => display with { ReducedMotion = true });
            Expect.True(ShowsOwn(splash), "with REDUCED MOTION the cartridge's is shown");
            Expect.Equal(1f, (float)LookOf(room).GetShaderParameter("steady"));
            Set(play, static display => display with { ReducedMotion = false });
            Expect.False(ShowsOwn(splash), "and not after");
            Set(play, static display => display with { Effects3D = false });
            Expect.True(ShowsOwn(splash) && room.GetNode<Liquid>("Liquid").Visible, "with the 3D effects off the cartridge's splash and liquid are shown");
        }
    }

    [Check]
    public void AModsDrawOfTheGamesSplashHasTheLiquidThrowNoneOfHerFeetAndDrawBaseHasItThrown()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            string name = scene == WaterRoom ? "draw_diving_splash" : "draw_lava_spray";
            foreach (bool based in new[] { false, true })
            {
                using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, $"return {{ {name} = function(self, effect) {(based ? "self:draw_base()" : "")} end }}"));
                Room room = Begin(play, scene, entry);
                Dive(play, room);
                Expect.False(ShowsOwn(SplashOf(room)), "the cartridge's splash is not shown");
                Expect.Equal(based ? 1 : 0, Thrown(LookOf(room)), $"splashes thrown in {scene} where the mod's {name} {(based ? "has the game's drawn" : "is empty")}");
            }
        }
    }

    [Check]
    public void HerBreathsBubblesAreThePullRequestsOnTheGamesOwnBreathWithTheModOnAndOff()
    {
        foreach (bool on in new[] { false, true })
        {
            using var play = on ? new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")) : new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = Begin(play, WaterRoom, WaterEntry);
            int surface = room.GetNode<Liquid>("Liquid").Surface.Whole;
            Effect? breath = null;
            for (int update = 0; update < 1200 && breath is null; update++)
            {
                room.Player.Position = PixelPosition.FromWhole(room.Player.Position.X.Whole, surface + 70);
                play.Run(1);
                play.Session.DrawLooks();
                breath = room.GetChildren().OfType<Effect>().FirstOrDefault(static effect => effect.LookName == "bubbles");
            }

            Expect.True(breath is not null, "the game has her breathe");
            Expect.False(ShowsOwn(breath!), "the cartridge's bubbles are not shown");
            (double x, double y) = breath!.ShownMiddle;
            float at = play.Session.PlaySeconds;
            float way = room.Player.Facing == Rebirth.Shared.Facing.Left ? -1 : 1;
            Expect.Equal(1, room.GetChildren().OfType<BreathBubbles>().Count(), $"one node draws them, the mod on {on}");
            BreathBubbles bubbles = room.GetNode<BreathBubbles>("BreathBubbles");
            Expect.Equal(RoomDepth.Liquid + 1, bubbles.ZIndex);
            Expect.True(bubbles.IsVisibleInTree(), "it is shown");
            int most = 0;
            for (int update = 0; update <= 100; update++)
            {
                string wanted = PullRequestsBreath(new Vector4((float)x, (float)y, at, way), play.Session.PlaySeconds, surface);
                Expect.Equal(wanted, Lit(bubbles), $"the bubbles {update} updates after she breathed");
                most = Math.Max(most, bubbles.Lit.Count);
                // Drawn again with play held, they stand where they stood.
                play.Session.DrawLooks();
                Expect.Equal(wanted, Lit(bubbles), "drawing a frame moves none");
                play.Run(1);
                play.Session.DrawLooks();
            }

            Expect.Equal(7, most, "four bubbles, the first of four pixels");
        }
    }

    [Check]
    public void TheCartridgesBubblesShowWithReducedMotionAndAModsDrawBubblesTakesTheBreathsPlace()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, static _ => { }))
        {
            Room room = Begin(play, WaterRoom, WaterEntry);
            room.Player.Position = PixelPosition.FromWhole(room.Player.Position.X.Whole, room.GetNode<Liquid>("Liquid").Surface.Whole + 60);
            Effect own = Spawn(room, "samus/effects/bubbles.json");
            play.Session.DrawLooks();
            play.Run(10);
            play.Session.DrawLooks();
            Expect.False(ShowsOwn(own), "the cartridge's bubbles are not shown");
            Expect.True(room.GetNode<BreathBubbles>("BreathBubbles").Lit.Count > 0, "a breath rises");
            Set(play, static display => display with { ReducedMotion = true });
            Expect.True(ShowsOwn(own), "with REDUCED MOTION the cartridge's bubbles are shown");
            Expect.Equal(0, room.GetNode<BreathBubbles>("BreathBubbles").Lit.Count);
        }

        foreach (bool based in new[] { false, true })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, $"return {{ draw_bubbles = function(self, effect) {(based ? "self:draw_base()" : "")} end }}"));
            Room room = Begin(play, WaterRoom, WaterEntry);
            Effect taken = Spawn(room, "samus/effects/bubbles.json");
            play.Session.DrawLooks();
            Expect.False(ShowsOwn(taken), "the cartridge's bubbles are not shown");
            Expect.Equal(based, room.GetNodeOrNull("BreathBubbles") is not null, "the game's breath rises only where the mod has it drawn");
        }
    }

    [Check]
    public void HerWayUnderTheWaterIsLaidWithNoModAsTheModLaysItOnEveryUpdateHoweverManyAFrameShows()
    {
        string[] mods, games;
        using (var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
            mods = Swimming(modded, static room => (ShaderMaterial)ModsPen(room).Material);
        using (var play = new ModPlaying(ModPlaying.NewGame, static _ => { }))
            games = Swimming(play, LookOf);
        for (int update = 0; update < mods.Length; update++)
            Expect.Equal(mods[update], games[update], $"her way on update {update}");
        Expect.True(mods[^1].Split('\n').Count(static point => point.StartsWith('(') && !point.StartsWith("(0, 0, 0, 0)", StringComparison.Ordinal)) == 32, $"the whole of it is laid: {mods[^1]}");
        foreach ((int updates, int frames) in new[] { (2, 1), (1, 3) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Expect.Equal(games[^1], Swimming(play, LookOf, updates, frames)[^1], $"{updates} updates to {frames} frames");
        }
    }

    [Check]
    public void WithReducedMotionTheWaterHoldsStillAndSheLeavesNoWayThroughIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = Begin(play, WaterRoom, WaterEntry);
        Set(play, static display => display with { ReducedMotion = true });
        Expect.Equal(1f, (float)LookOf(room).GetShaderParameter("steady"));
        string way = Swim(play, room, LookOf, 1, 1)[^1];
        Expect.True(LookOf(room).GetShaderParameter("trail0").VariantType == Variant.Type.Vector4, "the shader is given her way");
        Expect.True(way.Split('\n')[..32].All(static point => point == "(0, 0, 0, 0)"), way);
    }

    [Check]
    public void LavaAndAcidAreGivenTheSameWithNoModAsTheModGivesThemOnEveryUpdate()
    {
        foreach ((string scene, string entry) in Liquids.Skip(1))
        {
            string[] mods, games;
            using (var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
                mods = Splashing(modded, scene, entry, room => GivenTo((ShaderMaterial)ModsPen(room).Material));
            using (var play = new ModPlaying(ModPlaying.NewGame, static _ => { }))
            {
                games = Splashing(play, scene, entry, room => GivenTo(LookOf(room)));
                Room room = ((Engine.Core.PlayingMode)play.Session.Mode).Room;
                Expect.True(LookOf(room).Shader.GetShaderUniformList().Count > 40, "the game's shader compiles");
                Expect.Equal(scene == LavaRoom, (bool)LookOf(room).GetShaderParameter("lava"));
            }

            for (int update = 0; update < mods.Length; update++)
                Expect.Equal(mods[update], games[update], $"on update {update} in {scene}");
            if (scene == AcidRoom)
                Expect.True(games.Any(static given => given.Contains("burning 1", StringComparison.Ordinal)) && games.Any(static given => given.Contains("burning 0", StringComparison.Ordinal)), "the acid hurts her on some updates and not on others");
        }
    }

    [Check]
    public void ALookOfALiquidIsToldTheSplashesHerWayAndTheBodiesAsTheGamesOwnLookDrawsByThemWhoeverDrawsIt()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            string? first = null;
            foreach (bool on in new[] { false, true })
            {
                using var play = on ? new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")) : new ModPlaying(ModPlaying.NewGame, static _ => { });
                var told = new List<string>();
                LiquidBody? hersBefore = null;
                int fell = 0;
                Splashing(play, scene, entry, room =>
                {
                    // Drawn, by the game's own look or the mod's: its shader has the very splashes and points the look is told.
                    SeenLiquid seen = SeenIn(room);
                    ShaderMaterial draws = on ? (ShaderMaterial)ModsPen(room).Material : LookOf(room);
                    string splashes = string.Join("\n", seen.Splashes.Select(static splash => $"{new Vector4((float)splash.X, (float)splash.At, 0, (float)splash.High)} {new Vector2((float)splash.Along, (float)splash.Reach)}")
                        .Append(((float)seen.SplashesUntil).ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
                    Expect.Equal(splashes, RingsOf(draws), $"the splashes in {scene}, the mod on {on}");
                    Expect.Equal(scene == WaterRoom ? 32 : 0, seen.Way.Count);
                    for (int at = 0; at < seen.Way.Count; at++)
                    {
                        LiquidWayPoint point = seen.Way[at];
                        Expect.Equal(new Vector4((float)point.X, (float)point.Y, (float)point.At, (float)point.Speed), (Vector4)draws.GetShaderParameter("trail" + at), $"point {at} of her way, the mod on {on}");
                    }

                    LiquidSplashing splashing = seen.Splashing ?? throw new CheckFailedException("the look is told how the liquid is thrown up");
                    Expect.Equal((float)splashing.Crown, (float)draws.GetShaderParameter("splash_crown"));
                    Expect.Equal((float)splashing.Drops, (float)draws.GetShaderParameter("splash_drops"));
                    Expect.Equal(splashing.Jets ? 1f : 0f, (float)draws.GetShaderParameter("splash_jet"));
                    Expect.Equal(splashing.Cools ? 1f : 0f, (float)draws.GetShaderParameter("splash_cools"));
                    return "";
                }, played: room =>
                {
                    // Before it is drawn: she comes first, where she is and where she was as the frame before was drawn.
                    SeenLiquid seen = SeenIn(room);
                    double surface = room.GetNode<Liquid>("Liquid").Surface.ToNumber(), feet = room.Player.Position.Y.ToNumber() + room.Player.BodyRect.Height / 2.0, tall = room.Player.BodyRect.Height;
                    if (seen.Bodies.Count == 0)
                    {
                        // Lava and acid are watched from the first frame drawn, before which no body lay anywhere.
                        Expect.Equal(0, told.Count, "she is told from the second update on");
                        told.Add("");
                        return;
                    }

                    LiquidBody hers = seen.Bodies[0];
                    Expect.Equal((room.Player.Position.X.ToNumber(), room.Player.BodyRect.Width / 2.0, Math.Clamp(feet - surface, 0, tall), Math.Max(feet - tall - surface, 0)),
                        (hers.X, hers.Reach, hers.Under, hers.Deep), $"where she lies in the liquid of {scene}");
                    if (hersBefore is { } before)
                        Expect.Equal((before.X, before.Reach, before.Under), (hers.XWas, hers.ReachWas, hers.UnderWas), "where she lay as the frame before was drawn");
                    hersBefore = hers;

                    // What lands does so by a splash thrown, within the time a splash is shown.
                    long now = play.Session.PlayedUpdates;
                    Expect.True(seen.Drops.All(drop => drop.Lands >= now - 4 && drop.Lands <= now + 90 && drop.Weight is > 0 and <= 1), "each drop is yet to land, or has just landed");
                    fell = Math.Max(fell, seen.Drops.Count);
                    told.Add($"{string.Join(" ", seen.Bodies)}\n{string.Join(" ", seen.Splashes)}\n{string.Join(" ", seen.Drops)}\n{string.Join(" ", seen.Way)}");
                });
                Expect.True(fell >= 3, $"a splash in {scene} throws drops that fall back: {fell}");
                string all = string.Join("\n", told);
                Expect.Equal(first ?? all, all, $"what a look is told in {scene} with the mod on and off");
                first ??= all;
            }
        }
    }

    [Check]
    public void TheModsCodeWatchesNothingGoThroughTheLiquidAndTakesWhatItIsTold()
    {
        string code = File.ReadAllText(RepositoryFolder.Of("Mods", "pixel_effects", "Release", "looks", "liquids", "liquids.luau"));
        foreach (string told in new[] { "liquid:splashes()", "liquid:splashes_until()", "liquid:splashing()", "liquid:drops()", "liquid:bodies()", "liquid:way()", "liquid:way_until()" })
            Expect.True(code.Contains(told, StringComparison.Ordinal), $"it takes {told}");

        // It asks where no enemy is and not how she moves, keeps nothing of where a body was, and works out no splash's drops.
        foreach (string own in new[] { ":enemies()", ":position()", ":speed()", "feet_were", "head_was", "waded", "swum", "bit32", "liquid_surface" })
            Expect.False(code.Contains(own, StringComparison.Ordinal), $"it holds no {own}");
    }

    [Check]
    public void TheModsShaderHoldsNoCopyOfTheGamesPartsAndTakesThemInAsTheGamesOwnShadersAreMadeOfThem()
    {
        string own = File.ReadAllText(RepositoryFolder.Of("Mods", "pixel_effects", "Release", "looks", "liquids", "liquid.gdshader"));
        IReadOnlyDictionary<string, string> offered = ProjectDefinition.Loaded.LookPieces;
        Expect.Equal("hot_liquid liquid liquid_splash water_body", string.Join(" ", offered.Keys.Order(StringComparer.Ordinal)));
        Expect.True(own.Contains("#include \"look:water_body\"", StringComparison.Ordinal) && own.Contains("#include \"look:hot_liquid\"", StringComparison.Ordinal), "it takes in the water and lava and acid");

        // What each part declares, its shader declares nowhere itself.
        var declares = new Regex(@"^(?:uniform )?(?:const )?(?:void|float|bool|vec[234]) (\w+)(?=\(| [=:;]|;)", RegexOptions.Multiline);
        string[] games = [.. offered.Values.SelectMany(piece => declares.Matches(piece.ReplaceLineEndings("\n"))).Select(static match => match.Groups[1].Value).Distinct()];
        Expect.True(games.Length > 100 && games.Contains("splash_at") && games.Contains("fumes") && games.Contains("trail31") && games.Contains("water_body"), $"the parts declare {string.Join(" ", games)}");
        Expect.Equal("", string.Join(" ", declares.Matches(own.ReplaceLineEndings("\n")).Select(static match => match.Groups[1].Value).Intersect(games)));

        // Its shader in a room, and the game's own, hold the text of each: the one source.
        using var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        string mods = ((ShaderMaterial)ModsPen(Begin(modded, WaterRoom, WaterEntry)).Material).Shader.Code;
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        string water = LookOf(Begin(play, WaterRoom, WaterEntry)).Shader.Code, hot = LookOf(Begin(play, LavaRoom, LavaEntry)).Shader.Code;
        foreach ((string name, string piece) in offered)
        {
            string text = string.Join("\n", piece.ReplaceLineEndings("\n").Split('\n').Where(static line => !line.StartsWith("#include", StringComparison.Ordinal))).Trim();
            Expect.True(mods.ReplaceLineEndings("\n").Contains(text, StringComparison.Ordinal), $"the mod's shader holds {name}");
            Expect.Equal(name != "hot_liquid", water.ReplaceLineEndings("\n").Contains(text, StringComparison.Ordinal), $"the game's water holds {name}");
            Expect.Equal(name != "water_body", hot.ReplaceLineEndings("\n").Contains(text, StringComparison.Ordinal), $"the game's lava and acid hold {name}");
        }
    }

    [Check]
    public void TheAcidIsLitHalfwayTowardGreenAtHalfStrengthAndTheLavaAsItWasWithTheModOnAndOff()
    {
        foreach (bool on in new[] { false, true })
        {
            foreach ((string scene, string entry) in Liquids.Skip(1))
            {
                using var play = on ? new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")) : new ModPlaying(ModPlaying.NewGame, static _ => { });
                Room room = BoilingLiquidLookChecks.Shown(play, scene, entry);
                Color brightest = room.GetNode<Liquid>("Liquid").Colours.MaxBy(static colour => colour.Luminance);
                bool acid = scene == AcidRoom;
                Color wanted = acid ? brightest.Lerp(new Color(0.62f, 0.78f, 0.16f), 0.5f) : brightest;
                PointLight2D[] lamps = [.. room.GetNode<BoilingLiquid>("BoilingLook").GetChildren().OfType<PointLight2D>().Where(static lamp => lamp.Enabled)];
                Expect.Equal(2, lamps.Length, "the game lights its lamps");
                float time = play.Session.PlaySeconds;
                foreach (PointLight2D lamp in lamps)
                {
                    Expect.True(new Vector3(lamp.Color.R - wanted.R, lamp.Color.G - wanted.G, lamp.Color.B - wanted.B).Length() < 1e-4f, $"a lamp of {scene} is {lamp.Color}, not {wanted}");
                    bool flickers = Enumerable.Range(0, 16).Any(at => Math.Abs(lamp.Energy
                        - (acid ? 0.5f : 0.62f) * (1 + 0.08f * MathF.Sin(time * 3.1f + at * 1.7f) + 0.05f * MathF.Sin(time * 7.3f + at * 0.9f)) * play.Session.Light.Given) < 1e-4f);
                    Expect.True(flickers, $"a lamp of {scene} is as strong as {lamp.Energy}");
                }

                if (on)
                    Expect.Equal(0, ModsPen(room).GetChildren().OfType<PointLight2D>().Count(static light => light.Enabled), "and the mod lights none");
            }
        }
    }

    [Check]
    public void WithTheModOnTheGameDrawsNoLiquidOrSplashBesideTheMods()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
            Room room = Begin(play, scene, entry);
            Dive(play, room);
            Expect.False(ShowsOwn(SplashOf(room)), "the cartridge's splash is not shown");
            Expect.False(room.GetNode<Liquid>("Liquid").Visible, "nor its liquid");
            Expect.False(scene == WaterRoom ? room.GetNode<RealWater>("WaterLook").Visible : room.GetNode<BoilingLiquid>("BoilingLook").GetNode<Node2D>("Drawn").Visible, "nor the game's own of it");
            Expect.Equal(0, Thrown(LookOf(room)), "which throws no splash");
            Expect.True(RingsOf((ShaderMaterial)ModsPen(room).Material).Split('\n').Any(static ring => !ring.StartsWith("(0, 0, 0, 0)", StringComparison.Ordinal)), "the mod throws it");
        }
    }

    [Check]
    public void PlayGoesTheSameWithTheModOnAndOffAndWithTheLiquidsLooksOff()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            string? first = null;
            foreach (int way in new[] { 0, 1, 2 })
            {
                using var play = way == 1 ? new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")) : new ModPlaying(ModPlaying.NewGame, static _ => { });
                Room room = play.Enter(scene, entry);
                if (way == 2)
                    Set(play, static display => display with { Effects3D = false });
                var went = new System.Text.StringBuilder();
                for (int update = 0; update < 400; update++)
                {
                    // She is kept alive: acid would have her dead within the run.
                    room.Player.Inventory.Fill(Inventory.Energy);
                    if (update % 100 == 0)
                        room.Player.Position = PixelPosition.FromWhole(room.Player.Position.X.Whole, room.GetNode<Liquid>("Liquid").Surface.Whole - 40);
                    play.Session.Step(Engine.Input.GameInput.None);
                    play.Session.DrawLooks();
                    went.Append(play.Session.Random.Last).Append(' ').Append(room.Player.Position).Append(' ').Append(room.Player.Inventory.Amount(Inventory.Energy)).Append('\n');
                }

                string played = went.ToString();
                if (first is null)
                    GD.Print($"[liquids] {scene} {Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(played)))[..16]}");
                Expect.Equal(first ?? played, played, $"play in {scene}, {way}");
                first ??= played;
            }
        }
    }

    /// <summary>
    /// Has Samus fall into the liquid of <paramref name="scene"/>, lie under it, come up out of it and wade along it, and an enemy of the room, where there
    /// is one, go through it, <paramref name="updates"/> played to <paramref name="frames"/> drawn, and gives what <paramref name="told"/> tells after each frame; <paramref name="played"/> is
    /// called after each update, before it is drawn.
    /// </summary>
    private static string[] Splashing(ModPlaying play, string scene, string entry, Func<Room, string> told, int updates = 1, int frames = 1, Action<Room>? played = null)
    {
        Room room = Begin(play, scene, entry);
        int surface = room.GetNode<Liquid>("Liquid").Surface.Whole, x = room.Player.Position.X.Whole;
        Enemy? enemy = room.Enemies.FirstOrDefault(static each => each.OwnRect is { Width: > 0, Height: > 0 });
        // She wades toward the middle of the room, away from the way she came in by.
        int way = x < room.Terrain.WidthInPixels / 2 ? 1 : -1;
        int enemyAt = enemy?.Position.X.Whole ?? 0;
        var seen = new List<string>();
        for (int update = 0; update < 120; update++)
        {
            int middle = update < 20 ? surface - 40 + update * 5 : update < 30 ? surface + 60 : update < 52 ? surface + 60 - (update - 30) * 6 : update < 60 ? surface - 66 : surface - 2;
            room.Player.Position = PixelPosition.FromWhole(x + (update < 60 ? 0 : (update - 60) * way), middle);
            if (enemy is not null && GodotObject.IsInstanceValid(enemy))
                enemy.Position = PixelPosition.FromWhole(enemyAt, surface + (update % 40 < 20 ? -30 : 20));
            room.Player.Inventory.Fill(Inventory.Energy);
            play.Run(1);
            played?.Invoke(room);
            if (update % updates < updates - 1)
                continue;
            for (int frame = 0; frame < frames; frame++)
                play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            seen.Add(told(room));
        }

        return [.. seen];
    }

    /// <summary>
    /// Has Samus go through the water of its room well under its surface, two pixels an update and then four, <paramref name="updates"/> played to
    /// <paramref name="frames"/> drawn, and gives her way as the shader <paramref name="look"/> finds was given it after each frame.
    /// </summary>
    private static string[] Swimming(ModPlaying play, Func<Room, ShaderMaterial> look, int updates = 1, int frames = 1) =>
        Swim(play, Begin(play, WaterRoom, WaterEntry), look, updates, frames);

    private static string[] Swim(ModPlaying play, Room room, Func<Room, ShaderMaterial> look, int updates, int frames)
    {
        int deep = room.GetNode<Liquid>("Liquid").Surface.Whole + 60, x = room.Player.Position.X.Whole;
        var seen = new List<string>();
        for (int update = 0; update < 100; update++)
        {
            x += update < 40 ? 2 : 4;
            room.Player.Position = PixelPosition.FromWhole(x, deep + (update % 20 < 10 ? 0 : 3));
            play.Run(1);
            if (update % updates < updates - 1)
                continue;
            for (int frame = 0; frame < frames; frame++)
                play.Session.DrawLooks();
            ShaderMaterial given = look(room);
            seen.Add(string.Join("\n", Enumerable.Range(0, 32).Select(at => $"{(Vector4)given.GetShaderParameter("trail" + at)}").Append($"{(float)given.GetShaderParameter("trail_until"):R}")));
        }

        return [.. seen];
    }

    /// <summary>Enters <paramref name="scene"/> and draws it, two updates played.</summary>
    private static Room Begin(ModPlaying play, string scene, string entry)
    {
        Room room = play.Enter(scene, entry);
        play.Run(2);
        play.Session.DrawLooks();
        return room;
    }

    /// <summary>Has Samus's feet go into the liquid of <paramref name="room"/> on the update played last, and draws it.</summary>
    private static void Dive(ModPlaying play, Room room)
    {
        int surface = room.GetNode<Liquid>("Liquid").Surface.Whole, x = room.Player.Position.X.Whole;
        foreach (int middle in new[] { surface - 40, surface + 10 })
        {
            room.Player.Position = PixelPosition.FromWhole(x, middle);
            play.Run(1);
            play.Session.DrawLooks();
        }
    }

    /// <summary>The game's splash of water, or spray of lava or acid, in <paramref name="room"/>.</summary>
    private static Effect SplashOf(Room room) =>
        room.GetChildren().OfType<Effect>().LastOrDefault(static effect => effect.LookName is "diving_splash" or "lava_spray") ?? throw new CheckFailedException("the game leaves its splash");

    private static Effect Spawn(Room room, string file)
    {
        var effect = Effect.Of(FrameTimeline.Read(room.Session.Content, file), room.Player.Position);
        room.Spawn(effect);
        return effect;
    }

    private static bool ShowsOwn(Effect effect) => effect.ShowsOwnPicture;

    private static void Set(ModPlaying play, Func<Game.Settings.DisplaySettings, Game.Settings.DisplaySettings> change)
    {
        play.Session.Configuration.Update(change);
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
    }

    /// <summary>The shader the game draws the liquid of <paramref name="room"/> with.</summary>
    private static ShaderMaterial LookOf(Room room) => (ShaderMaterial)(room.GetNodeOrNull<RealWater>("WaterLook") is { } water ? water.Material : room.GetNode<BoilingLiquid>("BoilingLook").GetNode<Node2D>("Drawn").Material);

    /// <summary>The liquid of <paramref name="room"/> as a look sees it.</summary>
    private static SeenLiquid SeenIn(Room room) => (SeenLiquid)room.GetNode<Liquid>("Liquid").Seen;

    /// <summary>The pen the mod's look draws the liquid with.</summary>
    private static LookPen ModsPen(Room room) =>
        (room.FindChild("looks_liquids_look_json", recursive: true, owned: false) ?? throw new CheckFailedException("the liquids are a look of the room")).GetNode<LookPen>("liquid");

    /// <summary>How many splashes the game's shader <paramref name="look"/> was given.</summary>
    private static int Thrown(ShaderMaterial look) => Enumerable.Range(0, 16).Count(at => ((Vector4)look.GetShaderParameter("splash" + at)).W > 0);

    /// <summary>The splashes a liquid's shader was given, each with its crossing, one a line, and when the last is over.</summary>
    private static string RingsOf(ShaderMaterial look) => string.Join("\n", Enumerable.Range(0, 16).Select(at => $"{(Vector4)look.GetShaderParameter("splash" + at)} {(Vector2)look.GetShaderParameter("crossing" + at)}")
        .Append(((float)look.GetShaderParameter("rings_until")).ToString("R", System.Globalization.CultureInfo.InvariantCulture)));

    /// <summary>The splashes thrown of those told (<see cref="RingsOf"/>), in order.</summary>
    private static string[] ThrownIn(string rings) => [.. rings.Split('\n').Where(static ring => ring.StartsWith('(') && !ring.StartsWith("(0, 0, 0, 0)", StringComparison.Ordinal)).Order(StringComparer.Ordinal)];

    /// <summary>What a lava's or an acid's shader was given of the liquid, one a line.</summary>
    private static string GivenTo(ShaderMaterial look)
    {
        var given = new List<string>();
        foreach (string name in new[] { "surface", "surfaced", "steady", "splash_crown", "splash_drops", "splash_jet", "splash_cools" })
            given.Add($"{name} {(float)look.GetShaderParameter(name)}");
        foreach (string name in new[] { "body", "hot" })
        {
            Variant colour = look.GetShaderParameter(name);
            Vector4 of = colour.VariantType == Variant.Type.Color ? new Vector4(((Color)colour).R, ((Color)colour).G, ((Color)colour).B, 1) : (Vector4)colour;
            given.Add($"{name} {of}");
        }

        bool acid = look.GetShaderParameter("burning").VariantType != Variant.Type.Nil;
        given.Add($"burning {(acid ? (float)look.GetShaderParameter("burning") : 0)}");
        if (acid)
            given.Add($"samus {(Vector4)look.GetShaderParameter("samus")} solid {((Texture2D)look.GetShaderParameter("look_solid")).GetSize()} {(float)look.GetShaderParameter("look_tile_size")}");
        return string.Join("\n", given);
    }

    /// <summary>The bubbles' pixels, each with how bright it is, in order.</summary>
    private static string Lit(BreathBubbles bubbles) => Listed(bubbles.Lit.Select(static pixel => (pixel.Key, pixel.Value)));

    private static string Listed(IEnumerable<(Vector2I At, float Lit)> pixels) =>
        string.Join(" ", pixels.OrderBy(static pixel => pixel.At.Y).ThenBy(static pixel => pixel.At.X).Select(static pixel => $"{pixel.At}={pixel.Lit}"));

    /// <summary>The bubbles of the breath <paramref name="w"/> as the pull request's shader lights each pixel about it at <paramref name="time"/>.</summary>
    private static string PullRequestsBreath(Vector4 w, float time, float surface)
    {
        var found = new List<(Vector2I, float)>();
        float u = (time - w.Z) * 60;
        for (int y = Mathf.FloorToInt(w.Y) - 120; y <= Mathf.FloorToInt(w.Y) + 4 && u <= 110; y++)
        {
            for (int x = Mathf.FloorToInt(w.X) - 10; x <= Mathf.FloorToInt(w.X) + 10; x++)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                if (Math.Abs(p.X - w.X) > 8 || p.Y > w.Y + 2)
                    continue;
                float lit = 0;
                for (int k = 0; k < 4; k++)
                {
                    float h = Hash(MathF.Floor(w.Z * 60 + 0.5f) + k * 13f, 7);
                    float t = u - k * 5f - h * 3;
                    if (t < 0)
                        continue;
                    float bx = MathF.Floor(w.X + w.W * (1 + k * 0.4f) + MathF.Sin(t * 0.2f + h * 6.28f) * (0.6f + t * 0.015f));
                    float by = MathF.Floor(w.Y + (-(0.35f + 0.2f * h) * t - 0.003f * t * t));
                    if (by < surface + 2)
                        continue;
                    if (k == 0 && p.X >= bx && p.X < bx + 2 && p.Y >= by && p.Y < by + 2)
                        lit = Math.Max(lit, p.X == bx + 0.5f && p.Y == by + 0.5f ? 1 : 0.55f);
                    else if (k > 0 && p.X == bx + 0.5f && p.Y == by + 0.5f)
                        lit = Math.Max(lit, 0.9f);
                }

                if (lit > 0)
                    found.Add((new Vector2I(x, y), lit));
            }
        }

        return Listed(found);
    }

    /// <summary>The looks' whole-number hash, as the pull request works it out on the computer.</summary>
    private static float Hash(float x, float y)
    {
        uint h = (uint)(int)x * 1597334677u ^ (uint)(int)y * 3812015801u;
        h = (h ^ (h >> 16)) * 2246822519u;
        h ^= h >> 13;
        return (h & 16777215u) / 16777215f;
    }
}
