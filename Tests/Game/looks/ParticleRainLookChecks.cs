using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own rain, a look of the game's own in the one look system (#5311): what it draws with no mod on, and how a mod's
/// look takes its place by name, or has it made under its own.
/// </summary>
public sealed class ParticleRainLookChecks
{
    /// <summary>The landing site, where rain always falls at the beginning of the game.</summary>
    private const string Room = "rooms/crateria/landing_site.room";

    /// <summary>Where in <see cref="Room"/> Samus begins: at her gunship, out in the open.</summary>
    private const string Entry = "AtGunship";

    /// <summary>
    /// With no mod the rain and the far rain behind the room are shown, the rain after the arrival's trigger among the room's
    /// children; with the 3D effects off both are hidden, while the rain goes on as the cartridge's pictures.
    /// </summary>
    [Check]
    public void WithNoModTheRainAndTheFarRainFallWhereTheRoomPlacesItAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Run(1);
        play.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(room);
        Expect.True(rain.IsShown && rain.IsActive, "the rain falls, as it always does at the beginning");
        Expect.True(distant.Visible, "and the far rain behind the room with it");

        // Where the room's file gives it among its things: after the trigger of the arrival.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Arriving" or "Rain"));
        Expect.Equal("Arriving Rain", order);

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(rain.IsShown, "with the 3D effects off, the rain's look is not shown");
        Expect.False(distant.Visible, "nor the far rain");
        Expect.True(rain.IsActive, "but the cartridge's rain pictures fall, as the cartridge rains at the beginning");
    }

    /// <summary>Over 60 updates and frames with nothing changed, Godot never reports either rain shown or hidden, and both stay shown.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheFarRainIsShownOnceAndNeverAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Run(1);
        play.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(room);
        int changes = 0;
        void Changed() => changes++;
        rain.VisibilityChanged += Changed;
        distant.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        rain.VisibilityChanged -= Changed;
        distant.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(rain.Visible && distant.Visible, "the rain and the far rain are shown, as on the first frame");
    }

    /// <summary>
    /// A mod's empty <c>load_particle_rain</c> leaves the room without the game's rain; one that calls <c>draw_base()</c> has it
    /// made and shown, the far rain with it.
    /// </summary>
    [Check]
    public void AModsLoadParticleRainTakesTheRainsPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_particle_rain = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("Rain") is null, "the game's rain is not made");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_particle_rain = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Run(1);
        based.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(again);
        Expect.True(rain.IsShown && distant.Visible, "draw_base has the game's rain made in its place, and it falls");
    }

    /// <summary>With the example mod on, whose mist gives <c>load_particle_rain</c>, the game's rain is not made. The mist itself is not looked for.</summary>
    [Check]
    public void TheExampleModsMistStillTakesTheRainsPlace()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("example"));
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        Expect.True(room.GetNodeOrNull("Rain") is null, "the game's rain is not made, as the example's mist gives load_particle_rain");
    }

    /// <summary>
    /// In the room's first frame, before any update, at least five drops lie over each quarter of the display and most of the far
    /// rain over it; a second frame moves none; and the same holds once the view has gone a screen to the left with no update played.
    /// </summary>
    [Check]
    public void ComeIntoBeforeAnyUpdateOfPlayTheRainLiesOverTheDisplayAndStaysOverItStillAsTheViewIsMovedWithPlayHeld()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        (ParticleRain rain, Node2D distant) = RainOf(room);
        Vector2[] first = DropsOf(rain);
        OverTheDisplay(first, "in the room's first picture");

        // Drawn again with nothing moved, it is as it was.
        play.Session.DrawLooks();
        Expect.True(first.SequenceEqual(DropsOf(rain)), "with play held the drops stand still");

        // A door's passage moves the view a screen on, play held, before it shows the room.
        Camera camera = play.Session.Camera;
        for (int moved = 0; moved < SuperMetroid.RoomScreen; moved += 4)
        {
            camera.MoveTo(camera.View.Left - 4, camera.View.Top);
            room.ShowNow();
            play.Session.DrawLooks();
        }

        OverTheDisplay(DropsOf(rain), "a screen on");
        Expect.True(distant.Visible, "the far rain with it");

        // In each quarter of the display across, as many drops as fall over open ground.
        void OverTheDisplay(Vector2[] drops, string when)
        {
            Engine.Shared.PixelRect shown = play.Session.Shown.RectOf(play.Session.Camera);
            for (int quarter = 0; quarter < 4; quarter++)
            {
                var part = new Rect2(shown.Left + quarter * shown.Width / 4f, shown.Top, shown.Width / 4f, shown.Height);
                int over = drops.Count(part.HasPoint);
                Expect.True(over >= 5, $"{when}, {over} drops lie over the display's quarter {quarter}");
            }

            var far = (Vector2[])typeof(DistantRain).GetField("_at", Inside)!.GetValue(distant)!;
            int farOver = far.Count(new Rect2(0, 0, shown.Width, shown.Height).HasPoint);
            Expect.True(farOver > far.Length * 3 / 4, $"{when}, {farOver} of the far rain's {far.Length} drops lie over the display");
        }
    }

    /// <summary>In the first frame after she comes in from the parlor, no drop lies in the roofed cave inside that door.</summary>
    [Check]
    public void ComeIntoByADoorUnderARoofBeforeAnyUpdateOfPlayNoRainHangsBeneathIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, "ToParlor");
        play.Session.DrawLooks();
        (ParticleRain rain, _) = RainOf(room);

        // The cave the door from the parlor opens into, from its floor by the door up to its roof, all the display across.
        Engine.Shared.PixelRect shown = play.Session.Shown.RectOf(play.Session.Camera);
        var cave = new Rect2(0, 1120, shown.Right, 64);
        Expect.True(shown.Top < 1120 && shown.Bottom > 1184, $"the display, {shown}, shows the cave");
        Expect.Equal(0, DropsOf(rain).Count(cave.HasPoint));
    }

    /// <summary>
    /// Each update moves the drops and no frame drawn does; and after 120 updates the near and the far drops and the splashes lie in
    /// the same places whether a frame shows one update or two, or each is shown twice.
    /// </summary>
    [Check]
    public void TheRainMovesOnceForEachUpdateHoweverManyAFrameShowsAndNotAsAFrameIsDrawn()
    {
        // A display that shows a frame an update, one that shows a frame every second update, and one that shows each twice.
        Vector2[]? drops = null, far = null, bits = null;
        foreach ((int updates, int frames) in new[] { (1, 1), (2, 1), (1, 2) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter(Room, Entry);
            (ParticleRain rain, Node2D distant) = RainOf(room);
            for (int played = 0; played < 120; played += updates)
            {
                Vector2[] before = DropsOf(rain);
                for (int frame = 0; frame < frames; frame++)
                    play.Session.DrawLooks();
                Expect.True(played == 0 || before.SequenceEqual(DropsOf(rain)), "drawing a frame moves no drop");
                play.Run(updates);
                Expect.False(before.SequenceEqual(DropsOf(rain)), "an update moves them");
            }

            Expect.True(drops is null || drops.SequenceEqual(DropsOf(rain)), $"{updates} updates to {frames} frames, the drops have fallen as far");
            Expect.True(far is null || far.SequenceEqual(FarOf(distant)), "and the far rain");
            Expect.True(bits is null || bits.SequenceEqual(BitsOf(rain)), "and the splashes, thrown the same");
            (drops, far, bits) = (DropsOf(rain), [.. FarOf(distant)], BitsOf(rain));
        }

        Expect.True(bits!.Length > 0, "drops splashed");
    }

    [Check]
    public void TheRainDrawsFromNoChanceOfTheGames()
    {
        var drawn = new List<string>();
        foreach (bool shown in new[] { true, false })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            new PlayerChoices(play.Session.Configuration).Effects3D = shown;
            Game.Settings.ShownSettings.Apply(play.Session);
            Awake(play);
            Weather(play, true);
            var each = new System.Text.StringBuilder();
            for (int update = 0; update < 300; update++)
            {
                play.Run(1);
                play.Session.DrawLooks();
                each.Append(play.Session.Random.Last).Append(' ').Append(play.Session.Player.Position).Append('\n');
            }

            drawn.Add(each.ToString());
        }

        Expect.Equal(drawn[1], drawn[0], "the game's random number, update by update, with the rain shown and not");
    }

    /// <summary>
    /// After 120 updates of rain each of the three sheets has drops, no more than its most, each as long as the sheet's streaks and
    /// as wide as the wind slants them, in the sheet's colour, and some have splashed; after 120 dry ones there are neither.
    /// </summary>
    [Check]
    public void TheRainIsDrawnAsStreaksOnWholePixelsWhileItFallsAndSplashesAndIsNotWhileItIsDry()
    {
        foreach (bool rains in new[] { true, false })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = Awake(play);
            Weather(play, rains);
            (ParticleRain rain, _) = RainOf(room);
            bool splashed = false;
            for (int update = 0; update < 120; update++)
            {
                play.Run(1);
                play.Session.DrawLooks();
                splashed |= BitsOf(rain).Length > 0;
                Expect.True(PartOf<PixelBits>(rain, "Droplets").Visible, "the droplets are shown whether or not it still falls");
            }

            Expect.Equal(rains, splashed);

            // Each sheet: so many drops at most, each one rectangle about its tip, as long as its streaks are and as wide as the wind
            // slants them either side of the tip; its colour the sheet's, toward near white as the lightning flashes.
            foreach ((string name, int most, float length, int depth, int light, Color colour) in new[]
            {
                ("Near", 600, 12f, RoomDepth.Overlay, BehindFront.Lit, new Color(0.8f, 0.86f, 1f, 0.75f)), ("Far", 450, 7f, RoomDepth.Overlay, BehindFront.Lit, new Color(0.7f, 0.76f, 0.92f, 0.4f)),
                ("Distant", 700, 5f, RoomDepth.Backdrop + 1, Backdrop.FarLightMask, new Color(0.7f, 0.76f, 0.92f, 0.65f)),
            })
            {
                var sheet = PartOf<RainSheet>(rain, name);
                Expect.Equal(rains, sheet.Visible);
                Expect.Equal(depth, sheet.ZIndex);
                Expect.Equal(light, sheet.LightMask);
                if (!rains)
                    continue;
                var look = (ShaderMaterial)sheet.Material;
                float reach = (float)look.GetShaderParameter("reach"), slant = (float)look.GetShaderParameter("slant");
                Expect.Equal(length, (float)look.GetShaderParameter("whole"));
                Expect.Equal(MathF.Ceiling(MathF.Abs(slant)) + 1, reach);
                var corners = (Vector2[])typeof(RainSheet).GetField("_corners", Inside)!.GetValue(sheet)!;
                Expect.Equal(most * 4, corners.Length);
                int drawn = 0;
                for (int drop = 0; drop < most; drop++)
                {
                    Vector2 from = corners[drop * 4], to = corners[drop * 4 + 2];
                    if (from == to)
                        continue;
                    drawn++;
                    Expect.Equal(new Vector2(2 * reach + 1, length), to - from);
                    Expect.Equal(from.Floor(), from);
                }

                Expect.True(drawn > most / 4, $"{name}: {drawn} drops drawn");
                var given = (Vector4)look.GetShaderParameter("colour");
                float flash = (given.W - colour.A) / (0.95f - colour.A);
                Color expected = colour.Lerp(new Color(0.94f, 0.96f, 1f, 0.95f), flash);
                Expect.True(flash is >= -1e-4f and <= 1.0001f && Math.Abs(given.X - expected.R) < 1e-4 && Math.Abs(given.Y - expected.G) < 1e-4 && Math.Abs(given.Z - expected.B) < 1e-4,
                    $"{name}'s colour is its sheet's, toward near white with the flash: {given}");
            }
        }
    }

    /// <summary>
    /// In 900 updates a bolt strikes at the game's beginning and with Zebes awake and raining, from the display's top and only as the
    /// lightning flashes; none does with Zebes awake and dry.
    /// </summary>
    [Check]
    public void ABoltStrikesAsTheFlashRisesWhileTheRainFallsAndNoneWhereNoRainFalls()
    {
        // At the beginning the rain falls whatever the weather; with Zebes awake as the weather has it.
        foreach ((bool awake, bool weather, bool rains) in new[] { (false, false, true), (true, true, true), (true, false, false) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = awake ? Awake(play) : play.Enter(Room, Entry);
            Weather(play, weather);
            (ParticleRain rain, Node2D distant) = RainOf(room);
            var bolt = PartOf<LightningBolt>(rain, "Bolt");
            Expect.Equal(RoomDepth.Backdrop + 1, bolt.ZIndex);
            Expect.True(bolt.GetIndex(includeInternal: true) < distant.GetIndex(includeInternal: true), "the bolt lies behind the far rain");
            int struck = 0;
            bool lay = false;
            for (int update = 0; update < 900; update++)
            {
                play.Run(1);
                play.Session.DrawLooks();
                bool lies = !(bool)typeof(LightningBolt).GetField("_dark", Inside)!.GetValue(bolt)! && bolt.Visible;
                float flash = (float)typeof(ParticleRain).GetField("_flash", Inside)!.GetValue(rain)!;
                Expect.True(!lies || (rains && flash > 0.1f), "it lies only while rain falls and the lightning flashes");
                if (lies && !lay)
                {
                    struck++;
                    Expect.True(flash >= 0.5f, $"it strikes as the flash has risen: {flash}");
                    // The trunk comes down from the display's top a pixel a row, to more than half way down it.
                    var pixels = (List<Vector2I>)typeof(LightningBolt).GetField("_pixels", Inside)!.GetValue(bolt)!;
                    int trunk = (int)typeof(LightningBolt).GetField("_trunk", Inside)!.GetValue(bolt)!;
                    Expect.Equal(string.Join(" ", Enumerable.Range(1, trunk)), string.Join(" ", pixels.Take(trunk).Select(static pixel => pixel.Y)));
                    int height = play.Session.Shown.RectOf(play.Session.Camera).Height;
                    Expect.True(trunk >= height * 0.54f && trunk <= height * 0.8f && pixels.Count > trunk, $"a trunk of {trunk} pixels down a display of {height}, and {pixels.Count - trunk} of its forks");
                }

                lay = lies;
            }

            Expect.True(rains == struck > 0, $"{struck} bolts struck");
        }
    }

    /// <summary>
    /// On each of 300 updates of rain what lies behind the wall's tiles has half its dark or more lifted, the far sheet told the same
    /// share; dry, nothing is lifted. Either way the game's backdrops and layers keep their own colours.
    /// </summary>
    [Check]
    public void WhileItRainsTheStormSkyLiftsTheDarkOffAllBehindTheWallTilesAndTheSkyIsAsItWas()
    {
        foreach (bool rains in new[] { true, false })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = Awake(play);
            Weather(play, rains);
            (ParticleRain rain, Node2D distant) = RainOf(room);
            var lift = PartOf<SkyLift>(rain, "Lift");
            var read = lift.GetNode<BackBufferCopy>("ReadScreen");
            var area = lift.GetNode<Node2D>("Area");
            Expect.True(read.ZIndex > RoomDepth.MidGround && read.ZIndex < RoomDepth.Tiles && area.ZIndex == read.ZIndex && read.GetIndex() < area.GetIndex(),
                "what lies behind the wall tiles is copied, and drawn again just after");
            float most = 0;
            for (int update = 0; update < 300; update++)
            {
                play.Run(1);
                play.Session.DrawLooks();
                Expect.Equal(rains, lift.Visible, "nothing is copied while it is dry");
                if (!rains)
                    continue;
                float lifted = (float)((ShaderMaterial)area.Material).GetShaderParameter("far_lit");
                Expect.True(lifted is >= 0.5f and <= 1f, $"the sky lifts half the dark or more: {lifted}");
                Expect.Equal(lifted, (float)((ShaderMaterial)distant.Material).GetShaderParameter("far_lit"));
                Expect.Equal(play.Session.Light.Shining, (Color)((ShaderMaterial)area.Material).GetShaderParameter("light_shining"));
                most = Math.Max(most, lifted);
            }

            Expect.True(!rains || most == 1, $"all of it as the lightning flashes: {most}");
            foreach (Backdrop backdrop in room.GetChildren().OfType<Backdrop>())
                Expect.Equal(Colors.White, backdrop.SelfModulate);
            foreach (TerrainLayer layer in room.FindChildren("*", "", recursive: true, owned: false).OfType<TerrainLayer>())
                Expect.Equal(Colors.White, layer.Modulate);
        }
    }

    [Check]
    public void WithSoftFlashesTheRainWhitensByAFifthAnUpdateAtMost()
    {
        foreach (bool soft in new[] { true, false })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            new PlayerChoices(play.Session.Configuration).SoftFlashes = soft;
            Game.Settings.ShownSettings.Apply(play.Session);
            Room room = Awake(play);
            Weather(play, true);
            (ParticleRain rain, _) = RainOf(room);
            float was = 0, most = 0, brightest = 0;
            for (int update = 0; update < 600; update++)
            {
                play.Run(1);
                float flash = (float)typeof(ParticleRain).GetField("_flash", Inside)!.GetValue(rain)!;
                (most, brightest, was) = (Math.Max(most, Math.Abs(flash - was)), Math.Max(brightest, flash), flash);
            }

            Expect.True(brightest > 0.5f && (soft ? most <= 0.2001f : most > 0.2f), $"SOFT FLASHES {soft}: it changed by {most} an update at most, to {brightest}");
        }
    }

    /// <summary>
    /// What a mod's <c>load_particle_rain</c> is handed says whether the rain falls, as the weather changes.
    /// </summary>
    [Check]
    public void AModsLoadParticleRainIsHandedWhetherItFallsAsTheGamesRainWould()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_particle_rain = function(self, rain) if type(rain:falls()) ~= 'boolean' then error('no answer') end end }"));
        Room room = Awake(play);
        object seen = room.OnlyLooks.Single(static place => place.LookName == "particle_rain").Seen ?? throw new CheckFailedException("the look was handed what it sees of the rain");
        Expect.True(seen is SeenRain, $"it sees the game's rain: {seen.GetType().Name}");
        foreach (bool rains in new[] { true, false, true })
        {
            Weather(play, rains);
            Expect.Equal(rains, (bool)typeof(SeenRain).GetProperty("Falls", Inside)!.GetValue(seen)!);
        }
    }

    [Check]
    public void WithNoModNothingALookWouldSeeOfTheRainIsMade()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = Awake(play);
        play.Run(30);
        play.Session.DrawLooks();
        Engine.World.Room.OnlyLookPlace place = room.OnlyLooks.Single(static each => each.LookName == "particle_rain");
        Expect.True(place.Made is ParticleRain, "the game's rain is made");
        Expect.True(typeof(Engine.World.Room.OnlyLookPlace).GetField("_seen", Inside)!.GetValue(place) is null, "and nothing a look would see of it");
    }

    /// <summary>
    /// Over 600 updates the brightness a look is told of the room's lightning is that of the step it shows, from 0 for the dimmest
    /// step to 1 for the brightest; for an effect the room has not it is told nothing.
    /// </summary>
    [Check]
    public void ALookIsToldHowBrightTheRoomsLightningShowsAmongItsSteps()
    {
        const string Flash = "crateria_lightning";
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = Awake(play);
        ColourEffect effect = room.GetChildren().OfType<ColourEffect>().Single(static each => each.EffectName == Flash);
        // Each step's colours' brightness taken together, from the dimmest step's to the brightest's.
        float[] bright = [.. room.Content.Data<Engine.Values.ColourStepsData>(effect.StepsFile).Steps.Select(static step =>
            step.Colours.Values.SelectMany(static colours => colours.Values).Select(static to => Engine.Ui.ColourChange.ReadColour(to[..6]).Luminance).DefaultIfEmpty(0).Average())];
        float least = bright.Min(), most = bright.Max();
        var seen = new Engine.Looks.SeenRoom(room);
        System.Reflection.MethodInfo brightness = typeof(Engine.Looks.SeenRoom).GetMethod("ColourEffectBrightness", Inside)!;
        System.Reflection.FieldInfo steps = typeof(ColourEffect).GetField("_colours", Inside)!;
        var shown = new HashSet<int>();
        for (int update = 0; update < 600; update++)
        {
            play.Run(1);
            int at = ((Engine.Ui.ColourSteps)steps.GetValue(effect)!).At;
            double? told = (double?)brightness.Invoke(seen, [Flash]);
            Expect.True(told is { } value && Math.Abs(value - (bright[at] - least) / (most - least)) < 1e-5, $"step {at} shows {told}");
            shown.Add(at);
        }

        Expect.True(shown.Count > 2, "the lightning stepped");
        Expect.True(brightness.Invoke(seen, ["no_such_effect"]) is null, "nil for a colour effect the room has not");
    }

    /// <summary>What the gunship says is its hull's terrain is all of it and nothing else: solid along each side, and open all round it.</summary>
    [Check]
    public void TheGunshipsGroundIsItsHullsTerrainAndNothingElses()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        Engine.Shared.PixelRect hull = room.GetNode<Game.Objects.Gunship>("Gunship").GroundAtRest;
        int tile = room.Terrain.TileSize;
        foreach ((string side, Engine.Shared.PixelRect within, int x, int y) in new[]
        {
            ("top", new Engine.Shared.PixelRect(hull.Left, hull.Top, hull.Width, tile), 0, -tile),
            ("bottom", new Engine.Shared.PixelRect(hull.Left, hull.Bottom - tile, hull.Width, tile), 0, tile),
            ("left", new Engine.Shared.PixelRect(hull.Left, hull.Top, tile, hull.Height), -tile, 0),
            ("right", new Engine.Shared.PixelRect(hull.Right - tile, hull.Top, tile, hull.Height), tile, 0),
        })
        {
            Expect.True(room.Terrain.IsSolidIn(within, Engine.Collision.SlopeTreatment.Wall), $"the hull reaches the {side} of {hull}");
            Expect.False(room.Terrain.IsSolidIn(within.MovedBy(x, y), Engine.Collision.SlopeTreatment.Wall), $"nothing is solid just past the {side}");
        }
    }

    /// <summary>
    /// As the gunship comes down to land, no drop splashes on the terrain laid for its hull where it will rest, and drops do
    /// splash on the hull where the ship is; landed, they splash on that terrain.
    /// </summary>
    [Check]
    public void AsTheGunshipLandsTheRainSplashesOnItWhereItIsAndNotWhereItWillRest()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Game.Data.Gunship.LandingEntryPoint);
        (ParticleRain rain, _) = RainOf(room);
        var ship = room.GetNode<Game.Objects.Gunship>("Gunship");
        Engine.Shared.PixelRect rests = ship.GroundAtRest;
        Expect.True(ship.FromRest.Down < -rests.Height, "it begins high over where it rests");

        // A splash's droplets are thrown from the pixel over where the drop came down: those new this update tell where.
        int onShip = 0, updates = 0;
        for (; ship.FromRest.Down != 0 && updates < 2000; updates++)
        {
            play.Run(1);
            int down = ship.FromRest.Down;
            // Clear of its place at rest, nothing is at that place to splash on.
            if (down > -rests.Height - 40)
                continue;
            foreach (Vector2 bit in NewBitsOf(rain))
            {
                Expect.False(In(rests, bit), $"a drop splashed at {bit} where the ship will rest, the ship {-down} pixels above it");
                if (In(rests.MovedBy(0, down), bit))
                    onShip++;
            }

            NoneHangsOverTheShip();
        }

        Expect.True(updates < 2000, "it landed");
        Expect.True(onShip > 0, "drops splashed on it as it came down");

        int landed = 0;
        // Long enough that it bobs up and down several times over.
        for (int update = 0; update < 256; update++)
        {
            play.Run(1);
            landed += NewBitsOf(rain).Count(bit => In(rests, bit));
            NoneHangsOverTheShip();
        }

        Expect.True(landed > 0, "drops splash on it landed");

        // A droplet rises some four pixels at most over the hull, whichever way the ship moves.
        void NoneHangsOverTheShip()
        {
            int down = ship.FromRest.Down;
            Vector2[] over = [.. BitsOf(rain).Where(bit => bit.X >= rests.Left && bit.X < rests.Right && bit.Y < rests.Top + down - 5)];
            Expect.True(over.Length == 0, $"no droplet hangs over the ship, {down} from its rest: {string.Join(' ', over)}");
        }

        // Thrown a pixel over the ground, and up to a pixel or two on by the end of its first update.
        static bool In(Engine.Shared.PixelRect rect, Vector2 at) =>
            new Rect2(rect.Left, rect.Top - 3, rect.Width, rect.Height + 3).HasPoint(at);
    }

    /// <summary>Where each droplet of <paramref name="rain"/> thrown in the last update is.</summary>
    private static Vector2[] NewBitsOf(ParticleRain rain) =>
        [.. ((System.Collections.IEnumerable)typeof(PixelBits).GetField("_bits", Inside)!.GetValue(PartOf<PixelBits>(rain, "Droplets"))!).Cast<object>()
            .Where(bit => (int)bit.GetType().GetField("Age")!.GetValue(bit)! == 1).Select(bit => (Vector2)bit.GetType().GetField("At")!.GetValue(bit)!)];

    /// <summary>How the private fields of the rain and what it is made of are found by reflection.</summary>
    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    /// <summary>Where in the room each of the drops of <paramref name="rain"/> is.</summary>
    /// <param name="rain">The near rain, whose drops' places are copied, so a later update does not change them.</param>
    private static Vector2[] DropsOf(ParticleRain rain) =>
        [.. ((System.Array)typeof(ParticleRain).GetField("_drops", Inside)!.GetValue(rain)!).Cast<object>().Select(drop => (Vector2)drop.GetType().GetField("At")!.GetValue(drop)!)];

    /// <summary>Where in the room each droplet of the splashes of <paramref name="rain"/> is.</summary>
    private static Vector2[] BitsOf(ParticleRain rain) =>
        [.. ((System.Collections.IEnumerable)typeof(PixelBits).GetField("_bits", Inside)!.GetValue(PartOf<PixelBits>(rain, "Droplets"))!).Cast<object>().Select(bit => (Vector2)bit.GetType().GetField("At")!.GetValue(bit)!)];

    /// <summary>The part of <paramref name="rain"/> named <paramref name="name"/>.</summary>
    private static T PartOf<T>(ParticleRain rain, string name)
        where T : Node2D => rain.GetChildren(includeInternal: true).OfType<T>().Single(part => part.Name == name);

    /// <summary>Where on the display each of the drops of the far rain is, as it keeps them.</summary>
    /// <param name="distant">The far rain, whose own array is answered: a later update changes it.</param>
    private static Vector2[] FarOf(Node2D distant) => (Vector2[])typeof(DistantRain).GetField("_at", Inside)!.GetValue(distant)!;

    /// <summary>The game's rain in a room, and the far rain it carries, which is drawn behind the room.</summary>
    /// <param name="room">A room the game's own rain has been made in.</param>
    private static (ParticleRain Rain, Node2D Distant) RainOf(Room room)
    {
        var rain = room.GetNode<ParticleRain>("Rain");
        return (rain, rain.GetChildren(includeInternal: true).OfType<DistantRain>().Single());
    }

    /// <summary>
    /// The Landing Site entered with Zebes awake, where its lightning flashes and its rain falls as the session's weather has it:
    /// the new game begun first, whose progress is its own, and the room entered again once Zebes is awake in it.
    /// </summary>
    /// <param name="play">A game just begun, with a mod on or none.</param>
    private static Room Awake(ModPlaying play)
    {
        play.Enter(Room, Entry);
        play.Session.Progress.Record(Game.Data.StoryEvents.ZebesAwake);
        return play.Enter(Room, Entry);
    }

    /// <summary>Has the session's weather rain or be dry, as it otherwise decides at random by the clock.</summary>
    /// <param name="play">The game being played, whose weather is held as it is set until this is called again.</param>
    /// <param name="rains">Whether it is to rain; false for dry.</param>
    private static void Weather(ModPlaying play, bool rains)
    {
        typeof(Engine.World.Weather).GetField("_spells", Inside)!.SetValue(play.Session.Weather, long.MaxValue);
        typeof(Engine.World.Weather).GetField("_raining", Inside)!.SetValue(play.Session.Weather, rains);
    }
}
