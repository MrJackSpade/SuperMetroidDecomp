using Engine.World.Effects;
using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Mods.PixelEffects;

/// <summary>
/// The project's mod Pixel Effects (<c>Mods/pixel_effects</c>, #5267's effects made a mod of looks, #5311): what each of its
/// looks takes the place of, by which function, and what it draws there with which values of its shaders.
/// </summary>
public sealed class PixelEffectsModChecks
{
    /// <summary>A room of water, where the game draws its own water in the liquid's place.</summary>
    private const string WaterRoom = "rooms/brinstar/skree_boost.room";

    /// <summary>The door of <see cref="WaterRoom"/> Samus comes in by, on the side of the Red Tower.</summary>
    private const string WaterEntry = "ToRedTower";

    /// <summary>The look of the liquids, and of the shimmer, by the names they are made under.</summary>
    private const string Liquids = "looks/liquids/look.json", Shimmer = "looks/heat_shimmer/look.json";

    /// <summary>
    /// A frame draws the moving surface as many rounds as updates were played since the last, one or two; with the 3D effects off
    /// it draws none, and a room with no liquid has no such pass.
    /// </summary>
    [Check]
    public void TheMovingSurfaceIsDrawnOnceForEachUpdateOfPlayAndOnlyWhereTheLookIsShown()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Session.DrawLooks();
        LookPass pass = PassOf(room, "surface");
        foreach (int updates in new[] { 1, 2, 1 })
        {
            pass.ForgetPictures();
            for (int update = 0; update < updates; update++)
                play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
            Expect.Equal(updates, pass.PicturesDrawn());
        }

        // With the 3D effects off the look is not shown, and its surface is not drawn.
        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        pass.ForgetPictures();
        play.Session.Step(Engine.Input.GameInput.None);
        play.Session.DrawLooks();
        Expect.Equal(0, pass.PicturesDrawn());

        // In a room of no liquid the look is not made, nor its surface.
        Room dry = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Session.DrawLooks();
        Expect.Equal(0, dry.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());
    }

    /// <summary>
    /// The acid's shader is given her body's edges, and is told she burns only on the frame after the room's looks hear that acid
    /// hurt her; heat hurting her does not count. The looks are told directly: she stands out of the acid throughout.
    /// </summary>
    [Check]
    public void AcidIsGivenSamussBodyAndThatItHurtsHerOnTheUpdateItDoesAndNoOther()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter("rooms/crateria/crateria_super.room", "ToClimbLower");
        play.Session.DrawLooks();
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        PixelRect body = play.Session.Player.BodyRect;
        Expect.Equal(new Vector4(body.Left, body.Top, body.Right, body.Bottom), (Vector4)shader.GetShaderParameter("player"));
        Expect.Equal(0f, (float)shader.GetShaderParameter("burning"));

        // The room's heat hurting her is not the acid.
        room.Signal(LookSignals.PlayerBurned, PixelPosition.FromWhole(body.Left, body.Top), new BurnFacts("heat"));
        room.Looks!.AfterUpdate(played: true);
        play.Session.DrawLooks();
        Expect.Equal(0f, (float)shader.GetShaderParameter("burning"));

        // The acid hurting her on the update just played: drawn so for that update, and not on the next, which hurts her not.
        room.Signal(LookSignals.PlayerBurned, PixelPosition.FromWhole(body.Left, body.Top), new BurnFacts("acid"));
        room.Looks!.AfterUpdate(played: true);
        play.Session.DrawLooks();
        Expect.Equal(1f, (float)shader.GetShaderParameter("burning"));
        Expect.False(play.Session.Player.FeetAreInLiquid, "she stands out of the acid, which hurts her on no update");
        play.Run(1);
        play.Session.DrawLooks();
        Expect.Equal(0f, (float)shader.GetShaderParameter("burning"));
    }

    /// <summary>A room with one acid come in by one door, and another once it is lowered, come in by the other.</summary>
    private const string AcidStatue = "rooms/norfair/acid_statue.room";

    /// <summary>
    /// The liquid's shader is given a picture with a pixel for each tile of the room and the tile's size, and each tile is marked
    /// solid exactly where the terrain stops a body.
    /// </summary>
    [Check]
    public void TheLiquidsPenIsHandedWhereTheRoomIsSolidForTheAcidsBubblesToMeetItsRock()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = LiquidRuns.Shown(play, AcidStatue, "ToGoldenTorizo");
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        LookSolid solid = room.Looks!.GetChildren().OfType<LookSolid>().Single();
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        var given = (Texture2D)shader.GetShaderParameter(LookSolid.TextureUniform);
        int size = room.Terrain.TileSize, columns = room.Terrain.WidthInPixels / size, rows = room.Terrain.HeightInPixels / size;
        Expect.Equal(new Vector2(columns, rows), given.GetSize());
        Expect.Equal((float)size, (float)shader.GetShaderParameter(LookSolid.TileUniform));
        Expect.Equal(columns * rows, solid.Tiles.Length);
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                bool solidThere = room.Terrain.IsSolidIn(new PixelRect(column * size, row * size, size, size), Engine.Collision.SlopeTreatment.Wall);
                Expect.True(solid.Tiles[row * columns + column] == (solidThere ? 255 : 0), $"the tile at {column}, {row} is given as solid {solid.Tiles[row * columns + column]}, and it is {solidThere}");
            }
        }
    }

    /// <summary>Over lava the game's lamps are lit with the mod on just as with it off, and the look lights none of its own.</summary>
    [Check]
    public void TheLavasLampsStayTheGamesWithTheModOn()
    {
        string games;
        using (var bare = new ModPlaying(ModPlaying.NewGame, static _ => { }))
            games = LiquidRuns.LampsOf(LiquidRuns.Shown(bare, "rooms/norfair/lava_dive.room", "ToKronicBoost").GetNode<BoilingLiquid>("BoilingLook"));
        Expect.True(games.Length > 0, "the game lights lamps over the lava on the display");
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = LiquidRuns.Shown(play, "rooms/norfair/lava_dive.room", "ToKronicBoost");
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Expect.Equal(games, LiquidRuns.LampsOf(room.GetNode<BoilingLiquid>("BoilingLook")));
        Expect.Equal(0, PenOf(room, "liquid").GetChildren().OfType<PointLight2D>().Count(light => light.Enabled));
    }

    /// <summary>
    /// In the acid statue's room the game lights the acid's lamps and the look none, before the acid is lowered and after.
    /// </summary>
    [Check]
    public void InTheAcidStatuesRoomTheGameLightsTheAcidWithTheModOnBeforeItIsLoweredAndAfter()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            Room room = LiquidRuns.Shown(play, AcidStatue, "ToGoldenTorizo");
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Expect.True(room.GetNode<BoilingLiquid>("BoilingLook").GetChildren().OfType<PointLight2D>().Any(light => light.Enabled), "the game lights the acid's lamps");
            Expect.Equal(0, PenOf(room, "liquid").GetChildren().OfType<PointLight2D>().Count(light => light.Enabled));
        }

        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            play.Enter(WaterRoom, WaterEntry);
            play.Session.Progress.Record(Game.Data.StoryEvents.LowerNorfairAcidLowered);
            Room room = LiquidRuns.Shown(play, AcidStatue, "ToMainHall");
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Expect.True(room.GetNode<BoilingLiquid>("BoilingLook3").GetChildren().OfType<PointLight2D>().Any(light => light.Enabled), "the game lights the lowered acid's lamps");
            Expect.Equal(0, PenOf(room, "liquid").GetChildren().OfType<PointLight2D>().Count(light => light.Enabled));
        }
    }

    /// <summary>With the mod on, switching off either the 3D effects or the lights leaves the water to its own picture alone.</summary>
    [Check]
    public void WithThe3DEffectsOrTheLightingOffTheLiquidDrawsItselfAsTheCartridgesDoes()
    {
        foreach (bool lights in new[] { true, false })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
            Room room = play.Enter(WaterRoom, WaterEntry);
            var chosen = new PlayerChoices(play.Session.Configuration);
            if (lights)
                chosen.Effects3D = false;
            else
                chosen.Lights = false;
            Game.Settings.ShownSettings.Apply(play.Session);
            play.Session.DrawLooks();
            Expect.False(PenOf(room, "liquid").IsVisibleInTree(), $"with the {(lights ? "3D effects" : "lighting")} off, the look is not shown");
            Expect.False(room.GetNode<RealWater>("WaterLook").Visible, "nor the game's water");
            Expect.True(room.GetNode<Liquid>("Liquid").Visible, "and the liquid draws itself");
        }
    }

    /// <summary>
    /// Samus moved from above the surface to below it is told to the moving surface as the columns she covers and how much of her
    /// is under; and on the update the first drops of her splash land, the surface is pushed where they land and as hard.
    /// </summary>
    [Check]
    public void SamusGoingIntoTheWaterPushesItsSurfaceAsideAndTheDropsOfHerSplashSetItMovingWhereAndWhenThePullRequestHasThemLand()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Run(2);
        LookHost looks = room.Looks!;
        double surface = room.GetNode<Liquid>("Liquid").Surface.ToNumber();
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        LookPass pass = PassOf(room, "surface");
        Engine.Actors.Player samus = play.Session.Player;
        int x = samus.Position.X.Whole;
        int tall = samus.BodyRect.Height;
        double reach = samus.BodyRect.Width / 2.0;
        double Feet() => samus.Position.Y.ToNumber() + samus.BodyRect.Height / 2.0;
        play.Session.DrawLooks();

        // Her feet above the surface: watched, and nothing pushed aside.
        samus.Position = PixelPosition.FromWhole(x, (int)surface - 40);
        looks.AfterUpdate(played: true);
        play.Session.DrawLooks();
        Expect.Equal(0f, Told(pass, "displaces"));
        double were = Feet();

        // Below it: the liquid she now lies under is pushed down across the columns she covers, as the pull request's
        // Displace pushes it, the less the deeper her top lies, at water's push, and raised beside her.
        samus.Position = PixelPosition.FromWhole(x, (int)surface + 40);
        FeetGoIn(room);
        looks.AfterUpdate(played: true);
        play.Session.DrawLooks();
        double feet = Feet();
        double under = Math.Clamp(feet - surface, 0, tall), wasUnder = Math.Clamp(were - surface, 0, tall);
        double near = Math.Exp(-Math.Max(feet - tall - surface, 0) / 12);
        Expect.True(near >= 0.005 && wasUnder == 0, $"her top lies {feet - tall - surface} under the surface, near enough to move it");
        float from = (float)Math.Floor(x - reach), to = (float)Math.Ceiling(x + reach);
        Expect.True(Told(pass, "displaces") >= 1, "she is told first among the bodies that pushed it aside");
        Expect.Equal(new Vector4(from, to, from, to), (Vector4)pass.Given("displace0"));
        Near(new Vector4((float)(under * near * 0.15), 0, x, 0), (Vector4)pass.Given("displaced0"), "how much of her is under, by how near and how hard");

        // Her splash going in: where each of its drops and its jet land back, and when, as the pull request works them out from
        // the numbers the shader draws the splash by.
        long began = play.Session.PlayedUpdates - 1;
        var splash = (Vector4)shader.GetShaderParameter("splash0");
        var crossing = (Vector2)shader.GetShaderParameter("crossing0");
        Expect.Equal(40f, splash.W);
        List<(long When, float X, float Hard)> landing = Falls(splash, crossing, began);
        long first = landing.Min(drop => drop.When);
        Expect.True(first > play.Session.PlayedUpdates, $"the first lands on update {first}, after the splash");

        // On the update the first lands, the surface is set moving there, a pixel either side, downward as hard as it is.
        while (play.Session.PlayedUpdates < first)
        {
            play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
        }

        Vector4[] pushes = [.. Enumerable.Range(0, (int)Told(pass, "pushes")).Select(at => (Vector4)pass.Given("push" + at))];
        foreach ((long when, float lands, float hard) in landing.Where(drop => drop.When == first))
            Expect.True(pushes.Any(push => (push - new Vector4(lands, 1, -hard, 0)).Length() < 1e-4f), $"a drop landing at {lands} sets it moving {-hard}, among {string.Join(" ", pushes)}");
    }

    /// <summary>Tells the looks of <paramref name="room"/> that Samus's feet went into its water on the update being played, as the game does where play moves her.</summary>
    /// <param name="room">The room she is in.</param>
    private static void FeetGoIn(Room room) =>
        room.Signal(LookSignals.PlayerEnteredLiquid, room.Player.Position, new LiquidFacts(room.GetNode<Liquid>("Liquid").TypeFile));

    /// <summary>
    /// Where and when what a splash throws up lands back on the surface, and how hard, as the pull request's LiquidStir.Falls works
    /// it out for water from the numbers the shader is given for the splash (<paramref name="r"/>, <paramref name="c"/>), begun on
    /// the update after <paramref name="began"/>.
    /// </summary>
    /// <param name="r">The splash: where it is across the room, when it began in seconds of play, nought, and how high it goes in pixels.</param>
    /// <param name="c">What crossed the surface: how fast it went across, and half its width in pixels.</param>
    /// <param name="began">The last update before the splash, counted from the beginning of play.</param>
    private static List<(long When, float X, float Hard)> Falls(Vector4 r, Vector2 c, long began)
    {
        const float fall = 0.16f, hard = 0.15f / 0.15f;
        float from = began;
        float rise = 3 + r.W * 0.15f;
        var landing = new List<(long When, float X, float Hard)>();
        if (r.W >= 10)
        {
            float jetFor = 6 + r.W * 0.2f;
            landing.Add(((long)MathF.Round(from + rise * 1.4f + jetFor), r.X, 0.6f * hard));
            float top = r.W * 0.45f + 2;
            float down = (0.6f + MathF.Sqrt(0.36f + 2 * fall * top)) / fall;
            landing.Add(((long)MathF.Round(from + rise * 1.4f + jetFor * 0.5f + down), r.X, 0.25f * hard));
        }

        float seed = MathF.Floor(r.Y * 60 + 0.5f) + r.X * 7;
        int drops = (int)Math.Clamp(r.W * 0.6f * 1f, 3, 16);
        for (int i = 0; i < drops; i++)
        {
            float a = Hash(i, seed), b = Hash(seed, i + 31f);
            float side = i % 2 == 0 ? -1 : 1;
            float up = MathF.Sqrt(2 * fall * r.W) * (0.55f + 0.45f * a);
            float across = side * (0.25f + 1.1f * b) * (0.5f + r.W / 40) + c.X * (0.3f + 0.4f * a);
            float flight = 2 * up / fall;
            landing.Add(((long)MathF.Round(from + 2 + i % 4 + flight), r.X + side * c.Y + across * flight, (i < 3 ? 0.35f : 0.18f) * hard));
        }

        return landing;
    }

    /// <summary>The looks' hash, the same number for the same two, as the pull request works it out on the computer.</summary>
    /// <param name="x">The first number, of which the whole part alone counts.</param>
    /// <param name="y">The second, likewise; swapping the two gives another number.</param>
    private static float Hash(float x, float y)
    {
        uint h = (uint)(int)x * 1597334677u ^ (uint)(int)y * 3812015801u;
        h = (h ^ (h >> 16)) * 2246822519u;
        h ^= h >> 13;
        return (h & 16777215u) / 16777215f;
    }

    /// <summary>
    /// Samus moved down through the surface throws a splash 40 high where her feet broke it, moved up through it one of 24 where
    /// her head did, and wading a pixel an update a spray of 4 at her front once she has gone six pixels and not before.
    /// </summary>
    [Check]
    public void SamusSplashesWhereSheBreaksTheSurfaceGoingInAndComingUpAndSpraysEverySixPixelsSheWades()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Run(2);
        LookHost looks = room.Looks!;
        double surface = room.GetNode<Liquid>("Liquid").Surface.ToNumber();
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        Engine.Actors.Player samus = play.Session.Player;
        int x = samus.Position.X.Whole;
        float now = play.Session.PlaySeconds;
        Vector4 Splash(int at)
        {
            play.Session.DrawLooks();
            return (Vector4)shader.GetShaderParameter("splash" + at);
        }
        Vector2 Crossing(int at) => (Vector2)shader.GetShaderParameter("crossing" + at);
        double Feet() => samus.Position.Y.ToNumber() + samus.BodyRect.Height / 2.0;

        // Her feet above the surface, then below it: a splash where they broke it, as high as she went fast (forty at the
        // most), at the share of the update the surface lay along her way.
        play.Session.DrawLooks();
        samus.Position = PixelPosition.FromWhole(x, (int)surface - 40);
        looks.AfterUpdate(played: true);
        double were = Feet();
        Expect.True(were <= surface, $"her feet, at {were}, are above the surface at {surface}");
        samus.Position = PixelPosition.FromWhole(x, (int)surface + 40);
        FeetGoIn(room);
        looks.AfterUpdate(played: true);
        double share = Math.Clamp((surface - were) / (Feet() - were), 0, 1);
        Near(new Vector4(x, (float)(now - (1 - share) / 60), 0, 40), Splash(0), "the splash going in");
        Near(new Vector4(0, samus.BodyRect.Width / 2f, 0, 0), new Vector4(Crossing(0).X, Crossing(0).Y, 0, 0), "its crossing");
        Near(new Vector4(now - (float)(1 - share) / 60 + 1.5f, 0, 0, 0), new Vector4((float)shader.GetShaderParameter("rings_until"), 0, 0, 0), "how long it lasts");

        // Up again, her head breaking the surface: a splash six tenths as high, where her head broke it.
        double headWas = Feet() - samus.BodyRect.Height;
        Expect.True(headWas > surface, $"her head, at {headWas}, is under the surface at {surface}");
        samus.Position = PixelPosition.FromWhole(x + 3, (int)surface - 40);
        looks.AfterUpdate(played: true);
        double head = Feet() - samus.BodyRect.Height;
        share = Math.Clamp((surface - headWas) / (head - headWas), 0, 1);
        Near(new Vector4((float)(x + 3 * share), (float)(now - (1 - share) / 60), 0, 24), Splash(1), "the splash coming up");

        // Wading, her head over the surface and her feet under it, a pixel an update: going in throws its splash, and every six
        // pixels she wades along it a little spray at her front, among her wake's rings.
        int middle = (int)surface - 2, from = x + 3;
        samus.Position = PixelPosition.FromWhole(from, middle);
        Expect.True(Feet() - samus.BodyRect.Height < surface && Feet() > surface, "she wades");
        FeetGoIn(room);
        looks.AfterUpdate(played: true);
        Expect.Equal(40f, Splash(2).W);
        for (int moved = 1; moved <= 6; moved++)
        {
            samus.Position = PixelPosition.FromWhole(from + moved, middle);
            looks.AfterUpdate(played: true);
            if (moved < 6)
                Expect.Equal(Vector4.Zero, Splash(4));
        }

        Near(new Vector4(from + 6 + samus.BodyRect.Width / 2f, now, 0, 4), Splash(4), "the spray of her wading");
        Near(new Vector4(1, 1, 0, 0), new Vector4(Crossing(4).X, Crossing(4).Y, 0, 0), "its crossing");
    }

    /// <summary>
    /// An enemy moved through the surface from 100 pixels above to 100 below throws no splash; from 30 above to 30 below it throws
    /// one where its feet broke it, and is told among the bodies that pushed the surface aside.
    /// </summary>
    [Check]
    public void AnEnemyNearTheSurfaceSplashesWhereItsFeetBreakItAndOneFarFromItIsNotWatched()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Run(2);
        play.Session.DrawLooks();
        double surface = room.GetNode<Liquid>("Liquid").Surface.ToNumber();
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        Engine.Actors.Enemy enemy = room.Enemies.First(each => each.OwnRect is { Width: > 0, Height: > 0 });
        int x = enemy.Position.X.Whole;
        Vector4[] Splashes()
        {
            play.Session.DrawLooks();
            return [.. Enumerable.Range(0, 16).Select(at => (Vector4)shader.GetShaderParameter("splash" + at))];
        }

        // Far from the surface, above it and then below it, it is not watched: no splash.
        enemy.Position = PixelPosition.FromWhole(x, (int)surface - 100);
        play.Run(1);
        enemy.Position = PixelPosition.FromWhole(x, (int)surface + 100);
        play.Run(1);
        Expect.True(Splashes().All(splash => splash.W == 0 || Math.Abs(splash.X - x) > 40), "an enemy far from the surface throws no splash");

        // Near it, above it on one update and below it on the next: a splash where its feet broke it, as high as it went fast
        // (forty at the most), at the share of the update the surface lay along its way, its body's size looked up as it was
        // first watched.
        enemy.Position = PixelPosition.FromWhole(x, (int)surface - 30);
        play.Run(1);
        play.Session.DrawLooks();
        double atWas = enemy.Position.Y.ToNumber(), xWas = enemy.Position.X.ToNumber();
        PixelRect body = enemy.OwnRect!.Value;
        double left = body.Left - xWas, below = body.Top + body.Height - atWas;
        double feetWere = atWas + below;
        Expect.True(feetWere <= surface, $"its feet, at {feetWere}, are above the surface at {surface}");
        enemy.Position = PixelPosition.FromWhole(x, (int)surface + 30);
        play.Run(1);
        float now = play.Session.PlaySeconds;
        double feet = enemy.Position.Y.ToNumber() + below, moved = enemy.Position.X.ToNumber() - xWas;
        double share = Math.Clamp((surface - feetWere) / (feet - feetWere), 0, 1);
        double high = Math.Clamp(6 + Math.Abs(feet - feetWere) * 7, 6, 40);
        var wanted = new Vector4((float)(xWas + left + body.Width / 2.0 + moved * share), (float)(now - (1 - share) / 60), 0, (float)high);
        Expect.True(Splashes().Any(splash => (splash - wanted).Length() < 1e-4f), $"a splash {wanted} is among {string.Join(" ", Splashes())}");

        // And it pushed the liquid aside as she does: the columns its body covers, now and as the surface was last drawn, and how
        // much of it lies under there, by how near its top is and water's push.
        LookPass pass = PassOf(room, "surface");
        double middle = xWas + left + body.Width / 2.0 + moved, middleWas = xWas + left + body.Width / 2.0;
        double under = Math.Clamp(feet - surface, 0, body.Height), near = Math.Exp(-Math.Max(feet - body.Height - surface, 0) / 12);
        var span = new Vector4((float)Math.Floor(middle - body.Width / 2.0), (float)Math.Ceiling(middle + body.Width / 2.0),
            (float)Math.Floor(middleWas - body.Width / 2.0), (float)Math.Ceiling(middleWas + body.Width / 2.0));
        var pushed = new Vector4((float)(under * (near < 0.005 ? 0 : near) * 0.15), 0, (float)middle, 0);
        Expect.True(Enumerable.Range(0, (int)Told(pass, "displaces")).Any(at => (Vector4)pass.Given("displace" + at) == span
            && ((Vector4)pass.Given("displaced" + at) - pushed).Length() < 1e-4f), $"it is told among the bodies that pushed the surface aside, {span} {pushed}");
    }

    /// <summary>
    /// Going under lays a first point of her trail at her middle with how fast she went; swimming two pixels an update she lays
    /// the next at six pixels, the first past five; and the shader is given her body's edges and when the trail will have gone.
    /// </summary>
    [Check]
    public void UnderWaterSamusLaysAPointOfHerWayEveryFivePixelsSheSwimsAndTheShaderIsGivenHerBody()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Run(2);
        LookHost looks = room.Looks!;
        int surface = room.GetNode<Liquid>("Liquid").Surface.Whole;
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        Engine.Actors.Player samus = play.Session.Player;
        int x = samus.Position.X.Whole, deep = surface + 60;
        play.Session.DrawLooks();
        samus.Position = PixelPosition.FromWhole(x, surface - 40);
        looks.AfterUpdate(played: true);

        // Down under the water in one update: a point where her middle is, as fast as she went.
        samus.Position = PixelPosition.FromWhole(x, deep);
        looks.AfterUpdate(played: true);
        play.Session.DrawLooks();
        Expect.Equal(new Vector4(x, deep, play.Session.PlaySeconds, 100), (Vector4)shader.GetShaderParameter("trail0"));

        // Then two pixels an update: none at four pixels, the next point at six.
        for (int moved = 1; moved <= 3; moved++)
        {
            samus.Position = PixelPosition.FromWhole(x + 2 * moved, deep);
            looks.AfterUpdate(played: true);
            play.Session.DrawLooks();
            Expect.Equal(moved < 3 ? Vector4.Zero : new Vector4(x + 6, deep, play.Session.PlaySeconds, 2), (Vector4)shader.GetShaderParameter("trail1"));
        }

        Expect.Equal(play.Session.PlaySeconds + 54f / 60f, (float)shader.GetShaderParameter("trail_until"));
        PixelRect body = samus.BodyRect;
        Expect.Equal(new Vector4(body.Left, body.Top, body.Right, body.Bottom), (Vector4)shader.GetShaderParameter("player"));
    }

    /// <summary>The pass of the look of the liquids named <paramref name="name"/> in <paramref name="room"/>.</summary>
    /// <param name="room">A room of liquid entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="name">The pass's name in the look; <c>surface</c> is the moving surface.</param>
    private static LookPass PassOf(Room room, string name) =>
        ShownLook.In(room, Liquids).Pass(name);

    /// <summary>The number the shaders of <paramref name="pass"/> were last given as <paramref name="name"/>; nought for one never given.</summary>
    /// <param name="pass">The pass whose first picture's shader is read.</param>
    /// <param name="name">The name the shader knows the number by.</param>
    private static float Told(LookPass pass, string name) => pass.Given(name) is { VariantType: not Variant.Type.Nil } given ? given.AsSingle() : 0;

    /// <summary>The pen of the look of the liquids named <paramref name="name"/> in <paramref name="room"/>.</summary>
    /// <param name="room">A room of liquid entered with the mod on.</param>
    /// <param name="name">The pen's name in the look; <c>liquid</c> draws the liquid itself.</param>
    private static LookPen PenOf(Room room, string name) => PenOf(room, Liquids, name);

    /// <summary>The pen named <paramref name="name"/> of the look named <paramref name="look"/> in <paramref name="room"/>.</summary>
    /// <param name="room">A room entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="look">The look's data file, <see cref="Liquids"/> or <see cref="Shimmer"/>.</param>
    /// <param name="name">The pen's name in that look; the check fails where it has none of the name.</param>
    private static LookPen PenOf(Room room, string look, string name) =>
        ShownLook.In(room, look).Pen(name);

    /// <summary>Fails unless <paramref name="seen"/> is <paramref name="wanted"/> to the precision a shader's value is given in.</summary>
    /// <param name="wanted">The four numbers worked out as the pull request does; those not needed are nought on both sides.</param>
    /// <param name="seen">The four the shader was given.</param>
    /// <param name="what">What the numbers are of, which a failure's message begins with.</param>
    private static void Near(Vector4 wanted, Vector4 seen, string what) =>
        Expect.True((wanted - seen).Length() < 1e-5f, $"{what} is {seen}, not {wanted}");
}
