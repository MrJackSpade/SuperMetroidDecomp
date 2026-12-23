using Engine.World.Effects;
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
/// The project's mod Pixel Effects (<c>Mods/pixel_effects</c>, #5267's effects made a mod of looks, #5311): what each of its
/// looks takes the place of, by which function, and what it draws there with which values of its shaders.
/// </summary>
public sealed class PixelEffectsModChecks
{
    /// <summary>A room of water, where the game draws its own water in the liquid's place.</summary>
    private const string WaterRoom = "rooms/brinstar/skree_boost.room";

    /// <summary>The door of <see cref="WaterRoom"/> Samus comes in by, on the side of the Red Tower.</summary>
    private const string WaterEntry = "ToRedTower";

    /// <summary>A hot room, where the game shimmers its own air always.</summary>
    private const string HotRoom = "rooms/norfair/bubble_mountain.room";

    /// <summary>The door of <see cref="HotRoom"/> Samus comes in by, on the side of the Bat Cave.</summary>
    private const string HotEntry = "ToBatCave";

    /// <summary>The look of the liquids, and of the shimmer, by the names they are made under.</summary>
    private const string Liquids = "looks_liquids_look_json", Shimmer = "looks_heat_shimmer_look_json";

    /// <summary>
    /// With the mod on, neither the game's water nor the liquid's picture shows; the look draws one rectangle across the view from
    /// 48 pixels above the surface, its colours worked out from the liquid's average one, and its moving surface is given the
    /// water's values and the pull request's pull.
    /// </summary>
    [Check]
    public void TheWaterIsDrawnInTheGamesPlaceAcrossTheViewFromJustAboveItsSurfaceInItsOwnColours()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Liquid liquid = room.GetNode<Liquid>("Liquid");
        Expect.False(room.GetNode<RealWater>("WaterLook").Visible, "the game's water is not drawn");
        Expect.False(liquid.Visible, "nor the liquid's own picture");

        // Its pen draws just in front of the liquid, the screen copied for it there.
        LookPen pen = PenOf(room, "liquid");
        Expect.Equal(RoomDepth.Liquid, pen.ZIndex);
        Expect.True(pen.GetParent().GetNodeOrNull<BackBufferCopy>("liquidBeneath") is { ZIndex: RoomDepth.Liquid }, "the screen is copied for it at the liquid's depth");

        // One rectangle, across all the display shows, from forty-eight pixels above the surface down, for her splashes.
        PixelRect view = room.LiquidArea;
        int surface = liquid.Surface.Whole;
        Expect.True(surface > room.Terrain.TileSize, $"the surface, at {surface}, lies below the room's top row");
        int top = Math.Max(view.Top, surface - 48);
        Expect.Equal($"{new Rect2(view.Left, top, view.Width, view.Bottom - top)} {Colors.White}", string.Join(" ", Rects(pen)));

        // Its shader is given where the surface lies, that it lies within the room, that what lies in it darkens, and its
        // colours: the colour its picture is drawn in on average, brightened to 0.8 at its brightest, a quarter lightened and
        // a little under half.
        var shader = (ShaderMaterial)pen.Material;
        Expect.Equal((float)surface, (float)shader.GetShaderParameter("surface"));
        Expect.Equal(1f, (float)shader.GetShaderParameter("surfaced"));
        Expect.Equal(1f, (float)shader.GetShaderParameter("darkens"));
        Color average = liquid.AverageColour ?? throw new CheckFailedException("the water's picture has something drawn");
        float brightest = Math.Max(average.R, Math.Max(average.G, average.B));
        var own = new Vector3(average.R, average.G, average.B) / brightest * 0.8f;
        Near(new Vector4(own.X + (1 - own.X) * 0.25f, own.Y + (1 - own.Y) * 0.25f, own.Z + (1 - own.Z) * 0.25f, 1), (Vector4)shader.GetShaderParameter("shallow"), "shallow");
        Near(new Vector4(own.X * 0.45f, own.Y * 0.45f, own.Z * 0.45f, 1), (Vector4)shader.GetShaderParameter("deep"), "deep");
        Expect.Equal(0f, (float)shader.GetShaderParameter("kind"));

        // Its moving surface, a column for each pixel across the room, drawn one round an update into a picture for that round
        // and one more, is told where the liquid rests, the water's feel and the pull request's pull, the same at each distance
        // either side.
        LookPass pass = PassOf(room, "surface");
        Expect.Equal(2, pass.GetChildren().OfType<SubViewport>().Count());
        Expect.Equal(4096, pass.GetChild<SubViewport>(0).Size.X);
        Expect.Equal((float)liquid.Level.Whole, Told(pass, "rest"));
        Near(new Vector4(0.2f, 0.004f, 0.08f, 0.003f), new Vector4(Told(pass, "gravity"), Told(pass, "damping"), Told(pass, "viscosity"), Told(pass, "tension")), "the water's feel");
        float[] pull = PullRequestsPull();
        Near(new Vector4(pull[8], pull[9], pull[10], pull[11]), (Vector4)Given(pass, "pull_a"), "the pull at nought to three columns");
        Near(new Vector4(pull[12], pull[13], pull[14], pull[15]), (Vector4)Given(pass, "pull_b"), "the pull at four to seven");
        Near(new Vector4(pull[16], 0, 0, 0), new Vector4(Told(pass, "pull_c"), 0, 0, 0), "the pull at eight");
        Expect.True(pull[0] == pull[16] && pull[7] == pull[9], "the pull is the same either side");
    }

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
            ResetPictures(pass);
            for (int update = 0; update < updates; update++)
                play.Session.Step(Engine.Input.GameInput.None);
            play.Session.DrawLooks();
            Expect.Equal(updates, Drawn(pass));
        }

        // With the 3D effects off the look is not shown, and its surface is not drawn.
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        ResetPictures(pass);
        play.Session.Step(Engine.Input.GameInput.None);
        play.Session.DrawLooks();
        Expect.Equal(0, Drawn(pass));

        // In a room of no liquid the look is not made, nor its surface.
        Room dry = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Session.DrawLooks();
        Expect.Equal(0, dry.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());
    }

    /// <summary>With no mod the game's own water shows, and the room has neither the look of the liquids nor any pass.</summary>
    [Check]
    public void WithTheModOffTheGamesWaterIsDrawnAndNoLookOrMovingSurfaceIsMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Run(2);
        play.Session.DrawLooks();
        Expect.True(room.FindChild(Liquids, recursive: true, owned: false) is null, "no look of the mod's");
        Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());
        Expect.True(room.GetNode<RealWater>("WaterLook").Visible, "the game's water is drawn");
    }

    /// <summary>
    /// Water that rests within the room's top row is drawn over the whole view with no surface, even at a moment when its tide has
    /// taken the surface below that row.
    /// </summary>
    [Check]
    public void WaterRestingWithinTheRoomsTopRowFillsTheRoomWhereverItsTideTakesItsSurface()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        Liquid liquid = room.GetNode<Liquid>("Liquid");
        int row = room.Terrain.TileSize;

        // Resting within the room's top row, going nowhere, its tide reaching a row's height either way: within a whole turn
        // of its tide, at its slowest, the tide takes its surface below that row.
        liquid.MoveSpeed = 0;
        liquid.TideReach = row;
        liquid.PutAt(row - 4);
        int turn = Turns.PerTurn * 256 / (int)Math.Round(Math.Min(liquid.TideTurnAbove, liquid.TideTurnBelow) * 256);
        for (int moved = 0; liquid.Surface.Whole <= row; moved++)
        {
            Expect.True(moved <= turn, "its tide takes its surface below the room's top row");
            liquid.Move();
        }

        Expect.True(liquid.Level.Whole <= row, $"it rests at {liquid.Level.Whole}, within the room's top row");

        // It fills the room to its top: no surface, and drawn across all the display shows from the top.
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        LookPen pen = PenOf(room, "liquid");
        var shader = (ShaderMaterial)pen.Material;
        Expect.Equal(0f, (float)shader.GetShaderParameter("surfaced"));
        PixelRect view = room.LiquidArea;
        Expect.Equal($"{new Rect2(view.Left, view.Top, view.Width, view.Bottom - view.Top)} {Colors.White}", string.Join(" ", Rects(pen)));
    }

    /// <summary>
    /// In a room of lava and one of acid the look draws the liquid in the game's place, told which it is and given its most used
    /// and its brightest colours; with the 3D effects off the liquid's own picture shows and the game's look is still there for
    /// its lamps.
    /// </summary>
    [Check]
    public void LavaAndAcidAreDrawnInTheGamesPlaceFromFortyEightPixelsAboveTheirSurfaceInTheirOwnColours()
    {
        foreach ((string scene, string entry, float kind) in new[] { ("rooms/norfair/lava_dive.room", "ToKronicBoost", 1f), ("rooms/crateria/crateria_super.room", "ToClimbLower", 2f) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
            Room room = play.Enter(scene, entry);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Liquid liquid = room.GetNode<Liquid>("Liquid");
            var hot = room.GetNode<BoilingLiquid>("BoilingLook");
            Expect.False(hot.GetNode<Node2D>("Drawn").Visible, $"the game's hot liquid is not drawn in {scene}");
            Expect.True(hot.Visible, "but it is shown, to light lamps over the surface");
            Expect.False(liquid.Visible, "and the liquid's own picture is not");

            LookPen pen = PenOf(room, "liquid");
            PixelRect view = room.LiquidArea;
            int surface = liquid.Surface.Whole;
            int top = Math.Max(view.Top, surface - 48);
            Expect.Equal($"{new Rect2(view.Left, top, view.Width, view.Bottom - top)} {Colors.White}", string.Join(" ", Rects(pen)));

            // Its shader is told which it is, where its surface lies, and its colours: the one most of its picture is, and its
            // brightest.
            var shader = (ShaderMaterial)pen.Material;
            Expect.Equal(kind, (float)shader.GetShaderParameter("kind"));
            Expect.Equal((float)surface, (float)shader.GetShaderParameter("surface"));
            Expect.Equal(surface > room.Terrain.TileSize ? 1f : 0f, (float)shader.GetShaderParameter("surfaced"));
            Color body = liquid.Colours[0];
            Color brightest = liquid.Colours.MaxBy(colour => colour.Luminance);
            Near(new Vector4(body.R, body.G, body.B, 1), (Vector4)shader.GetShaderParameter("body"), "body");
            Near(new Vector4(brightest.R, brightest.G, brightest.B, 1), (Vector4)shader.GetShaderParameter("hot"), "hot");

            // With the 3D effects off, the liquid draws itself and the game's lamps stay.
            play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
            Game.Settings.ShownSettings.Apply(play.Session);
            play.Session.DrawLooks();
            Expect.False(pen.IsVisibleInTree(), "with the 3D effects off, the look is not shown");
            Expect.True(hot.Visible && !hot.GetNode<Node2D>("Drawn").Visible, "the game's look is shown, its drawing not");
            Expect.True(liquid.Visible, "and the liquid draws itself");
        }
    }

    /// <summary>
    /// In the acid statue's room, the acid that the game has a look of is drawn by the mod; once the acid is lowered, what is left
    /// has none, shows its own picture, and the mod draws nothing.
    /// </summary>
    [Check]
    public void ALiquidTheGameDrawsNoLookOfItsOwnForShowsItsOwnPictureAndOneItDoesIsDrawnByTheLook()
    {
        // Come in by the Golden Torizo's door, the room's acid has the game's own look, and the mod draws it in its place.
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            Room room = play.Enter(AcidStatue, "ToGoldenTorizo");
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Expect.True(room.GetNodeOrNull("Liquid3") is null, "the lowered acid is not in the room");
            Expect.False(room.GetNode<Liquid>("Liquid").Visible, "the acid the game has a look of is drawn by the mod, not by its own picture");
        }

        // Come in from the main hall once the acid is lowered, its acid has no look of the game's own: its own picture shows,
        // and the mod draws nothing.
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            play.Enter(WaterRoom, WaterEntry);
            play.Session.Progress.Record(Game.Data.StoryEvents.LowerNorfairAcidLowered);
            Room room = play.Enter(AcidStatue, "ToMainHall");
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Expect.True(room.GetNodeOrNull("Liquid") is null && room.GetNodeOrNull("Liquid2") is null, "only the lowered acid is in the room");
            Expect.True(room.GetNode<Liquid>("Liquid3").Visible, "the lowered acid shows its own picture");
            Expect.Equal(0, Rects(PenOf(room, "liquid")).Count());
        }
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
        Expect.Equal(new Vector4(body.Left, body.Top, body.Right, body.Bottom), (Vector4)shader.GetShaderParameter("samus"));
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

    /// <summary>A room whose acid has the game's own look come in by one door, and none once lowered, come in by the other.</summary>
    private const string AcidStatue = "rooms/norfair/acid_statue.room";

    /// <summary>
    /// The liquid's shader is given a picture with a pixel for each tile of the room and the tile's size, and each tile is marked
    /// solid exactly where the terrain stops a body.
    /// </summary>
    [Check]
    public void TheLiquidsPenIsHandedWhereTheRoomIsSolidForTheAcidsBubblesToMeetItsRock()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = BoilingLiquidLookChecks.Shown(play, AcidStatue, "ToGoldenTorizo");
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
            games = BoilingLiquidLookChecks.LampsOf(BoilingLiquidLookChecks.Shown(bare, "rooms/norfair/lava_dive.room", "ToKronicBoost").GetNode<BoilingLiquid>("BoilingLook"));
        Expect.True(games.Length > 0, "the game lights lamps over the lava on the display");
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = BoilingLiquidLookChecks.Shown(play, "rooms/norfair/lava_dive.room", "ToKronicBoost");
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Expect.Equal(games, BoilingLiquidLookChecks.LampsOf(room.GetNode<BoilingLiquid>("BoilingLook")));
        Expect.Equal(0, PenOf(room, "liquid").GetChildren().OfType<PointLight2D>().Count(light => light.Enabled));
    }

    /// <summary>
    /// In the acid statue's room the game lights the acid's lamps and the look none; once the acid is lowered neither lights any.
    /// </summary>
    [Check]
    public void InTheAcidStatuesRoomTheGameLightsTheAcidItHasALookOfTheModOnAndNothingOnceItIsLowered()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            Room room = BoilingLiquidLookChecks.Shown(play, AcidStatue, "ToGoldenTorizo");
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Expect.True(room.GetNode<BoilingLiquid>("BoilingLook").GetChildren().OfType<PointLight2D>().Any(light => light.Enabled), "the game lights the acid's lamps");
            Expect.Equal(0, PenOf(room, "liquid").GetChildren().OfType<PointLight2D>().Count(light => light.Enabled));
        }

        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            play.Enter(WaterRoom, WaterEntry);
            play.Session.Progress.Record(Game.Data.StoryEvents.LowerNorfairAcidLowered);
            Room room = BoilingLiquidLookChecks.Shown(play, AcidStatue, "ToMainHall");
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
            Expect.False(room.GetChildren().OfType<BoilingLiquid>().Any(), "the room has no hot liquid of the game's to light lamps");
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
            play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => lights ? display with { Effects3D = false } : display with { Lights = false });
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
        Expect.Equal(new Vector4(from, to, from, to), (Vector4)Given(pass, "displace0"));
        Near(new Vector4((float)(under * near * 0.15), 0, x, 0), (Vector4)Given(pass, "displaced0"), "how much of her is under, by how near and how hard");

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

        Vector4[] pushes = [.. Enumerable.Range(0, (int)Told(pass, "pushes")).Select(at => (Vector4)Given(pass, "push" + at))];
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

    /// <summary>The pull request's WaterSurface pull: how strongly the column at each of the seventeen distances from eight left to eight right pulls.</summary>
    private static float[] PullRequestsPull()
    {
        const int reach = 8, steps = 2000, taps = reach * 2 + 1;
        const double smoothing = 0.1;
        var pull = new double[taps];
        double dk = Math.PI / (steps - 1);
        for (int n = 0; n <= reach; n++)
        {
            double sum = 0;
            for (int i = 0; i < steps; i++)
            {
                double k = i * dk;
                sum += k * Math.Cos(k * n) * Math.Exp(-smoothing * k * k) * dk;
            }

            double windowed = sum / Math.PI * (0.5 + 0.5 * Math.Cos(Math.PI * n / (reach + 1)));
            pull[reach + n] = pull[reach - n] = windowed;
        }

        double mean = pull.Average();
        for (int n = 0; n < taps; n++)
            pull[n] -= mean;
        double needed = 0;
        for (int i = 1; i < 400; i++)
        {
            double k = Math.PI * i / 399;
            double strength = 0;
            for (int n = -reach; n <= reach; n++)
                strength += pull[reach + n] * Math.Cos(k * n);
            needed = Math.Max(needed, -strength / (2 - 2 * Math.Cos(k)));
        }

        needed += 0.002;
        pull[reach] += 2 * needed;
        pull[reach - 1] -= needed;
        pull[reach + 1] -= needed;
        return [.. pull.Select(each => (float)each)];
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
        Expect.True(Enumerable.Range(0, (int)Told(pass, "displaces")).Any(at => (Vector4)Given(pass, "displace" + at) == span
            && ((Vector4)Given(pass, "displaced" + at) - pushed).Length() < 1e-4f), $"it is told among the bodies that pushed the surface aside, {span} {pushed}");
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

        Expect.Equal(play.Session.PlaySeconds + 110f / 60f, (float)shader.GetShaderParameter("trail_until"));
        PixelRect body = samus.BodyRect;
        Expect.Equal(new Vector4(body.Left, body.Top, body.Right, body.Bottom), (Vector4)shader.GetShaderParameter("samus"));
    }

    /// <summary>
    /// Where the look draws the water or the lava, the cartridge's splash, spray and bubbles do not show, and the game's own bubbles
    /// rise in the bubbles' place; over lowered acid, which it does not draw, the spray shows.
    /// </summary>
    [Check]
    public void TheGamesSplashIsHiddenWhereTheLookDrawsTheLiquidAndTheBubblesOfHerBreathAreLeftToTheGame()
    {
        // Water the look draws: the game's splash is not shown; nor are the cartridge's bubbles, the game's own drawn in their place.
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            Room room = play.Enter(WaterRoom, WaterEntry);
            play.Session.DrawLooks();
            Engine.Actors.Effect splash = SpawnEffect(room, "samus/effects/diving_splash.json");
            Engine.Actors.Effect bubbles = SpawnEffect(room, "samus/effects/bubbles.json");
            play.Session.DrawLooks();
            Expect.False(ShowsOwn(splash), "the game's splash of the water is not shown");
            Expect.False(ShowsOwn(bubbles), "nor the game's bubbles of her breath");
            Expect.True(room.GetNodeOrNull("BreathBubbles") is not null, "the game's own bubbles rise in their place");
        }

        // Lava the look draws: the game's spray of it is not shown.
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            Room room = play.Enter("rooms/norfair/lava_dive.room", "ToKronicBoost");
            play.Session.DrawLooks();
            Engine.Actors.Effect spray = SpawnEffect(room, "samus/effects/lava_spray.json");
            play.Session.DrawLooks();
            Expect.False(ShowsOwn(spray), "the game's spray of the lava is not shown");
        }

        // Acid no look of the game's own draws, and the look does not: the game's spray of it is shown.
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
        {
            play.Enter(WaterRoom, WaterEntry);
            play.Session.Progress.Record(Game.Data.StoryEvents.LowerNorfairAcidLowered);
            Room room = play.Enter(AcidStatue, "ToMainHall");
            play.Session.DrawLooks();
            Engine.Actors.Effect spray = SpawnEffect(room, "samus/effects/lava_spray.json");
            play.Session.DrawLooks();
            Expect.True(ShowsOwn(spray), "the game's spray of the acid the look does not draw is shown");
        }
    }

    /// <summary>
    /// With REDUCED MOTION on, the liquid's shader and its moving surface are told to hold still, Samus going in and swimming
    /// leaves no splash, push or trail, and the cartridge's splash and bubbles show.
    /// </summary>
    [Check]
    public void WithReducedMotionTheLiquidIsToldToHoldStillSamusStirsNothingAndTheGamesSplashAndBubblesShow()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(WaterRoom, WaterEntry);
        play.Run(2);
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { ReducedMotion = true });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        var shader = (ShaderMaterial)PenOf(room, "liquid").Material;
        Expect.Equal(1f, (float)shader.GetShaderParameter("steady"));

        // She goes in, and swims: no splash or point of her way, and nothing pushed aside or set moving on the surface, which holds.
        LookHost looks = room.Looks!;
        Engine.Actors.Player samus = play.Session.Player;
        int surface = room.GetNode<Liquid>("Liquid").Surface.Whole, x = samus.Position.X.Whole;
        foreach (PixelPosition at in new[] { PixelPosition.FromWhole(x, surface - 40), PixelPosition.FromWhole(x, surface + 60), PixelPosition.FromWhole(x + 10, surface + 60) })
        {
            samus.Position = at;
            looks.AfterUpdate(played: true);
            play.Session.DrawLooks();
        }

        Expect.Equal(Vector4.Zero, (Vector4)shader.GetShaderParameter("splash0"));
        LookPass pass = PassOf(room, "surface");
        Expect.Equal(1f, Told(pass, "steady"));
        Expect.Equal(0f, Told(pass, "displaces"));
        Expect.Equal(0f, Told(pass, "pushes"));
        Expect.Equal(Vector4.Zero, (Vector4)shader.GetShaderParameter("trail0"));

        // The cartridge's splash and its bubbles show.
        Engine.Actors.Effect splash = SpawnEffect(room, "samus/effects/diving_splash.json");
        Engine.Actors.Effect bubbles = SpawnEffect(room, "samus/effects/bubbles.json");
        play.Session.DrawLooks();
        Expect.True(ShowsOwn(splash) && ShowsOwn(bubbles), "the game's splash and bubbles show");
    }

    /// <summary>An effect of the timeline <paramref name="file"/> made in <paramref name="room"/> at Samus's middle, as the game makes her splash.</summary>
    /// <param name="room">The room she is in, whose session's assets the timeline is read from.</param>
    /// <param name="file">The effect's timeline, by its path among the game's assets.</param>
    private static Engine.Actors.Effect SpawnEffect(Room room, string file)
    {
        var effect = Engine.Actors.Effect.Of(FrameTimeline.Read(room.Session.Content, file), room.Player.Position);
        room.Spawn(effect);
        return effect;
    }

    /// <summary>Whether <paramref name="effect"/> shows its own picture.</summary>
    /// <param name="effect">An effect in the room, after a frame in which the looks could take its place.</param>
    private static bool ShowsOwn(Engine.Actors.Effect effect) =>
        (bool)typeof(Engine.Actors.Effect).GetField("_showsOwn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(effect)!;

    /// <summary>
    /// In a hot room the mod's near and far pens each cover the view, reading what is beneath them, just under the fog and at the
    /// backdrop, and the game's shimmer is not made; with the 3D effects off it is made, its near layer at the same depth.
    /// </summary>
    [Check]
    public void TheShimmerOfAHotRoomIsDrawnInTheGamesPlaceOverTheViewAtTheDepthsOfTheGamesOwnLayers()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(HotRoom, HotEntry);
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        Expect.True(room.GetNodeOrNull("HeatShimmer") is null, "the game's own shimmer is not made");

        // Its near pen bends all the room has drawn, just under the fog, its far pen what lies behind the room, each over the
        // view, reading what lies beneath it there.
        PixelRect shown = room.LiquidArea;
        var view = new Rect2(shown.Left, shown.Top, shown.Width, shown.Height);
        int underFog = LookDepths.Of(LookDepths.UnderFog);
        foreach ((string name, int depth) in new[] { ("near", underFog), ("far", RoomDepth.Backdrop) })
        {
            LookPen pen = PenOf(room, Shimmer, name);
            Expect.True(pen.IsVisibleInTree(), $"its {name} pen is shown");
            Expect.Equal(depth, pen.ZIndex);
            Expect.True(pen.GetParent().GetNodeOrNull<BackBufferCopy>(name + "Beneath") is { } beneath && beneath.ZIndex == depth, $"the screen is copied for its {name} pen");
            Expect.Equal(view, (Rect2?)typeof(LookPen).GetField("_covered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen));
            Expect.Equal(0, Rects(pen).Count());
        }

        // With the 3D effects off, the look is not shown, and the game's own shimmer is made, which sways what lies behind the
        // room as the cartridge does.
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(PenOf(room, Shimmer, "near").IsVisibleInTree() || PenOf(room, Shimmer, "far").IsVisibleInTree(), "the look is not shown");
        Expect.True(room.GetNodeOrNull("HeatShimmer") is HeatShimmer, "the game's own shimmer is made");

        // The near pen draws at the depth the game's own near layer is drawn at, just under the fog.
        Expect.Equal(underFog, room.GetNode<HeatShimmer>("HeatShimmer").GetNode<Node2D>("Near").ZIndex);
        Expect.True(underFog > RoomDepth.Overlay && underFog < RoomDepth.Fog, $"{underFog} lies over what is laid over the room and under the fog");
    }

    /// <summary>The pass of the look of the liquids named <paramref name="name"/> in <paramref name="room"/>.</summary>
    /// <param name="room">A room of liquid entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="name">The pass's name in the look; <c>surface</c> is the moving surface.</param>
    private static LookPass PassOf(Room room, string name) =>
        (room.FindChild(Liquids, recursive: true, owned: false) ?? throw new CheckFailedException($"{Liquids} is a look of the room"))
            .GetNodeOrNull<LookPass>(name) ?? throw new CheckFailedException($"the look has its pass \"{name}\"");

    /// <summary>The value the shaders of <paramref name="pass"/> were last given as <paramref name="name"/>.</summary>
    /// <param name="pass">The pass; its first picture's shader is read, as standing for them all.</param>
    /// <param name="name">The name the shader knows the value by; one never given answers nil.</param>
    private static Variant Given(LookPass pass, string name) =>
        ((ShaderMaterial)pass.GetChild<SubViewport>(0).GetNode<ColorRect>("Cells").Material).GetShaderParameter(name);

    /// <summary>The number the shaders of <paramref name="pass"/> were last given as <paramref name="name"/>; nought for one never given.</summary>
    /// <param name="pass">The pass whose first picture's shader is read.</param>
    /// <param name="name">The name the shader knows the number by.</param>
    private static float Told(LookPass pass, string name) => Given(pass, name) is { VariantType: not Variant.Type.Nil } given ? given.AsSingle() : 0;

    /// <summary>Has every picture of <paramref name="pass"/> found afresh to be drawn, so that those drawn in the next frame can be counted.</summary>
    /// <param name="pass">The pass whose pictures are set not to be drawn until it asks for them again.</param>
    private static void ResetPictures(LookPass pass)
    {
        foreach (SubViewport picture in pass.GetChildren().OfType<SubViewport>())
            picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }

    /// <summary>How many pictures of <paramref name="pass"/> are to be drawn in the next frame.</summary>
    /// <param name="pass">The pass, after <see cref="ResetPictures"/> and a frame of the looks.</param>
    private static int Drawn(LookPass pass) => pass.GetChildren().OfType<SubViewport>().Count(picture => picture.RenderTargetUpdateMode == SubViewport.UpdateMode.Once);

    /// <summary>The pen of the look of the liquids named <paramref name="name"/> in <paramref name="room"/>.</summary>
    /// <param name="room">A room of liquid entered with the mod on.</param>
    /// <param name="name">The pen's name in the look; <c>liquid</c> draws the liquid itself.</param>
    private static LookPen PenOf(Room room, string name) => PenOf(room, Liquids, name);

    /// <summary>The pen named <paramref name="name"/> of the look named <paramref name="look"/> in <paramref name="room"/>.</summary>
    /// <param name="room">A room entered with the mod on; the check fails where the look is not in it.</param>
    /// <param name="look">The name the look is made under, <see cref="Liquids"/> or <see cref="Shimmer"/>.</param>
    /// <param name="name">The pen's name in that look; the check fails where it has none of the name.</param>
    private static LookPen PenOf(Room room, string look, string name) =>
        (room.FindChild(look, recursive: true, owned: false) ?? throw new CheckFailedException($"{look} is a look of the room"))
            .GetNodeOrNull<LookPen>(name) ?? throw new CheckFailedException($"the look has its pen \"{name}\"");

    /// <summary>Each rectangle <paramref name="pen"/> has had drawn with it this frame, with its colour.</summary>
    /// <param name="pen">A pen that draws only rectangles, after the frame has been drawn.</param>
    private static IEnumerable<string> Rects(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return drawn.Cast<object>().Select(each => $"{each.GetType().GetProperty("Rect")!.GetValue(each)} {each.GetType().GetProperty("Colour")!.GetValue(each)}");
    }

    /// <summary>Fails unless <paramref name="seen"/> is <paramref name="wanted"/> to the precision a shader's value is given in.</summary>
    /// <param name="wanted">The four numbers worked out as the pull request does; those not needed are nought on both sides.</param>
    /// <param name="seen">The four the shader was given.</param>
    /// <param name="what">What the numbers are of, which a failure's message begins with.</param>
    private static void Near(Vector4 wanted, Vector4 seen, string what) =>
        Expect.True((wanted - seen).Length() < 1e-5f, $"{what} is {seen}, not {wanted}");
}
