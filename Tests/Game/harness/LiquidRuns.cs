using System.Globalization;
using Engine.Actors;
using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Effects;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>
/// The rooms' water, lava and acid gone through by Samus and an enemy, and what is drawn of it: what the shader that draws the
/// liquid is given, whoever's it is, and what a look is told.
/// </summary>
internal static class LiquidRuns
{
    /// <summary>A room of water, and the way Samus comes into it.</summary>
    public const string WaterRoom = "rooms/brinstar/skree_boost.room", WaterEntry = "ToRedTower";

    /// <summary>A room of lava, and the way Samus comes into it.</summary>
    public const string LavaRoom = "rooms/norfair/lava_dive.room", LavaEntry = "ToKronicBoost";

    /// <summary>A room of acid, and the way Samus comes into it.</summary>
    public const string AcidRoom = "rooms/crateria/gauntlet_entrance.room", AcidEntry = "ToLandingSite";

    /// <summary>The three rooms, the water's first.</summary>
    public static readonly (string Room, string Entry)[] Liquids = [(WaterRoom, WaterEntry), (LavaRoom, LavaEntry), (AcidRoom, AcidEntry)];

    /// <summary>Enters <paramref name="scene"/> and draws it, two updates played.</summary>
    public static Room Begin(PlayedGame play, string scene, string entry)
    {
        Room room = play.Enter(scene, entry);
        play.Run(2);
        play.Session.DrawLooks();
        return room;
    }

    /// <summary>
    /// Has Samus fall into the liquid of <paramref name="scene"/>, lie under it, come up out of it and wade along it, and an
    /// enemy of the room, where there is one, go through it, <paramref name="updates"/> played to <paramref name="frames"/>
    /// drawn, and gives what <paramref name="told"/> tells after each frame; <paramref name="played"/> is called after each
    /// update, before it is drawn.
    /// </summary>
    /// <param name="play">A game just begun.</param>
    /// <param name="scene">The room, one of <see cref="Liquids"/>.</param>
    /// <param name="entry">The way she comes into it.</param>
    /// <param name="told">What is told of the room after each frame.</param>
    /// <param name="updates">How many updates are played to each time a frame is drawn.</param>
    /// <param name="frames">How many frames are drawn each time.</param>
    /// <param name="played">What is done after each update; null for nothing.</param>
    public static string[] Splashing(PlayedGame play, string scene, string entry, Func<Room, string> told, int updates = 1, int frames = 1, Action<Room>? played = null)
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
            seen.Add(told(room));
        }

        return [.. seen];
    }

    /// <summary>
    /// Has Samus go through the water of its room well under its surface, two pixels an update and then four,
    /// <paramref name="updates"/> played to <paramref name="frames"/> drawn, and gives her way as the shader
    /// <paramref name="look"/> finds was given it after each frame.
    /// </summary>
    public static string[] Swimming(PlayedGame play, Func<Room, ShaderMaterial> look, int updates = 1, int frames = 1) =>
        Swim(play, Begin(play, WaterRoom, WaterEntry), look, updates, frames);

    /// <summary>Has Samus go through the water as <see cref="Swimming"/> does, in <paramref name="room"/>, already entered.</summary>
    public static string[] Swim(PlayedGame play, Room room, Func<Room, ShaderMaterial> look, int updates, int frames)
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

    /// <summary>Has Samus's feet go into the liquid of <paramref name="room"/> on the update played last, and draws it.</summary>
    public static void Dive(PlayedGame play, Room room)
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
    public static Effect SplashOf(Room room) =>
        room.GetChildren().OfType<Effect>().LastOrDefault(static effect => effect.LookName is "diving_splash" or "lava_spray") ?? throw new CheckFailedException("the game leaves its splash");

    /// <summary>
    /// Puts Samus in <paramref name="scene"/>, come in by <paramref name="entry"/>, shown on a display of the standard screen,
    /// whatever a check before left the window, and draws a frame, plays three updates and draws another.
    /// </summary>
    /// <param name="play">The game, begun with the check's mods on.</param>
    /// <param name="scene">The room's scene.</param>
    /// <param name="entry">The name of the way in.</param>
    public static Room Shown(PlayedGame play, string scene, string entry)
    {
        Room room = play.Enter(scene, entry);
        play.Session.Shown.Resize(Engine.Core.GameSession.StandardScreen);
        play.Session.DrawLooks();
        play.Run(3);
        play.Session.DrawLooks();
        return room;
    }

    /// <summary>
    /// Plays 400 updates in <paramref name="room"/>, Samus dropped into the liquid every hundred and kept alive, a frame drawn
    /// after each, and gives how play went: chance, where she is and her energy, an update a line.
    /// </summary>
    /// <param name="play">The game being played.</param>
    /// <param name="room">The room it is in, with a liquid.</param>
    public static string Went(PlayedGame play, Room room)
    {
        var went = new System.Text.StringBuilder();
        for (int update = 0; update < 400; update++)
        {
            // She is kept alive: acid would have her dead within the run.
            room.Player.Inventory.Fill(Inventory.Energy);
            if (update % 100 == 0)
                room.Player.Position = PixelPosition.FromWhole(room.Player.Position.X.Whole, room.GetNode<Liquid>("Liquid").Surface.Whole - 40);
            play.Frames(1);
            went.Append(play.Session.Random.Last).Append(' ').Append(room.Player.Position).Append(' ').Append(room.Player.Inventory.Amount(Inventory.Energy)).Append('\n');
        }

        return went.ToString();
    }

    /// <summary>
    /// Goes through the liquid as <see cref="Splashing"/> does and gives what a look is told of it on each update; the check fails
    /// where that is not what the shader drawing it was given, or not how Samus lies in it.
    /// </summary>
    /// <param name="play">A game just begun.</param>
    /// <param name="scene">The room, one of <see cref="Liquids"/>.</param>
    /// <param name="entry">The way she comes into it.</param>
    /// <param name="drawnBy">The shader that draws the liquid of a room, the game's (<see cref="LookOf"/>) or a mod's.</param>
    public static string Told(PlayedGame play, string scene, string entry, Func<Room, ShaderMaterial> drawnBy)
    {
        var told = new List<string>();
        LiquidBody? hersBefore = null;
        int fell = 0;
        Splashing(play, scene, entry, room =>
        {
            // Drawn, by the game's own look or a mod's: its shader has the very splashes and points the look is told.
            SeenLiquid seen = SeenIn(room);
            ShaderMaterial draws = drawnBy(room);
            string splashes = string.Join("\n", seen.Splashes.Select(static splash => $"{new Vector4((float)splash.X, (float)splash.At, 0, (float)splash.High)} {new Vector2((float)splash.Along, (float)splash.Reach)}")
                .Append(((float)seen.SplashesUntil).ToString("R", CultureInfo.InvariantCulture)));
            Expect.Equal(splashes, RingsOf(draws), $"the splashes in {scene}");
            Expect.Equal(scene == WaterRoom ? 32 : 0, seen.Way.Count);
            for (int at = 0; at < seen.Way.Count; at++)
            {
                LiquidWayPoint point = seen.Way[at];
                Expect.Equal(new Vector4((float)point.X, (float)point.Y, (float)point.At, (float)point.Speed), (Vector4)draws.GetShaderParameter("trail" + at), $"point {at} of her way");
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
        return string.Join("\n", told);
    }

    /// <summary>
    /// Has Samus breathe under the water, and fails the check where her breath's bubbles are not, on each update of their rise,
    /// those pull request #5233 draws.
    /// </summary>
    /// <param name="play">A game just begun.</param>
    public static void BreathesAsThePullRequestHasIt(PlayedGame play)
    {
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
        Expect.False(breath!.ShowsOwnPicture, "the cartridge's bubbles are not shown");
        (double x, double y) = breath!.ShownMiddle;
        float at = play.Session.PlaySeconds;
        float way = room.Player.Facing == Engine.Shared.Facing.Left ? -1 : 1;
        Expect.Equal(1, room.GetChildren().OfType<BreathBubbles>().Count(), "one node draws them");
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

    /// <summary>
    /// Enters <paramref name="scene"/>, of lava or acid, and fails the check where the game's lamps over it are not its two: the
    /// acid's halfway toward green at half strength, the lava's in its own colour.
    /// </summary>
    /// <param name="play">A game just begun.</param>
    /// <param name="scene">The room.</param>
    /// <param name="entry">The way Samus comes into it.</param>
    /// <returns>The room, entered.</returns>
    public static Room LitByItsLamps(PlayedGame play, string scene, string entry)
    {
        Room room = Shown(play, scene, entry);
        Color brightest = room.GetNode<Liquid>("Liquid").Colours.MaxBy(static colour => colour.Luminance);
        bool acid = scene == AcidRoom;
        Color wanted = acid ? brightest.Lerp(new Color(0.62f, 0.78f, 0.16f), 0.5f) : brightest;
        PointLight2D[] lamps = [.. room.GetNode<BoilingLiquid>("BoilingLook").GetChildren().OfType<PointLight2D>().Where(static lamp => lamp.Enabled)];
        Expect.Equal(2, lamps.Length, "the game lights its lamps");
        float time = play.Session.PlaySeconds;
        foreach (PointLight2D lamp in lamps)
        {
            Expect.True(new Vector3(lamp.Color.R - wanted.R, lamp.Color.G - wanted.G, lamp.Color.B - wanted.B).Length() < 1e-4f, $"a lamp of {scene} is {lamp.Color}, not {wanted}");
            // Each flickers by where it stands along the liquid.
            float at = (lamp.Position.X + ((Node2D)lamp.GetParent()).Position.X) / 128;
            bool flickers = Math.Abs(lamp.Energy
                - (acid ? 0.5f : 0.62f) * (1 + 0.08f * MathF.Sin(time * 3.1f + at * 1.7f) + 0.05f * MathF.Sin(time * 7.3f + at * 0.9f)) * play.Session.Light.Given) < 1e-4f;
            Expect.True(flickers, $"a lamp of {scene} is as strong as {lamp.Energy}");
        }
        return room;
    }

    /// <summary>Each lamp <paramref name="hot"/> has made, with all that is written to it, one a line.</summary>
    /// <param name="hot">The room's hot liquid, whose lamps are directly under it.</param>
    public static string LampsOf(BoilingLiquid hot) => string.Join("\n", hot.GetChildren().OfType<PointLight2D>().Select(lamp =>
        string.Create(CultureInfo.InvariantCulture,
            $"{lamp.Name} {lamp.Enabled} {lamp.Position.X:R},{lamp.Position.Y:R} {lamp.Color.R:R},{lamp.Color.G:R},{lamp.Color.B:R},{lamp.Color.A:R} {lamp.Energy:R} {lamp.ShadowEnabled} {lamp.ShadowFilter} {lamp.ShadowItemCullMask} {lamp.RangeItemCullMask} {lamp.Height:R} {lamp.TextureScale:R} {lamp.Texture == LightPictures.Round}")));

    /// <summary>The shader the game draws the liquid of <paramref name="room"/> with.</summary>
    public static ShaderMaterial LookOf(Room room) => (ShaderMaterial)(room.GetNodeOrNull<RealWater>("WaterLook") is { } water ? water.Material : room.GetNode<BoilingLiquid>("BoilingLook").GetNode<Node2D>("Drawn").Material);

    /// <summary>The liquid of <paramref name="room"/> as a look sees it.</summary>
    public static SeenLiquid SeenIn(Room room) => (SeenLiquid)room.GetNode<Liquid>("Liquid").Seen;

    /// <summary>How many splashes the game's shader <paramref name="look"/> was given.</summary>
    public static int Thrown(ShaderMaterial look) => Enumerable.Range(0, 16).Count(at => ((Vector4)look.GetShaderParameter("splash" + at)).W > 0);

    /// <summary>The splashes a liquid's shader was given, each with its crossing, one a line, and when the last is over.</summary>
    public static string RingsOf(ShaderMaterial look) => string.Join("\n", Enumerable.Range(0, 16).Select(at => $"{(Vector4)look.GetShaderParameter("splash" + at)} {(Vector2)look.GetShaderParameter("crossing" + at)}")
        .Append(((float)look.GetShaderParameter("rings_until")).ToString("R", CultureInfo.InvariantCulture)));

    /// <summary>The splashes thrown of those told (<see cref="RingsOf"/>), in order.</summary>
    public static string[] ThrownIn(string rings) => [.. rings.Split('\n').Where(static ring => ring.StartsWith('(') && !ring.StartsWith("(0, 0, 0, 0)", StringComparison.Ordinal)).Order(StringComparer.Ordinal)];

    /// <summary>What a lava's or an acid's shader was given of the liquid, one a line.</summary>
    public static string GivenTo(ShaderMaterial look)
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

    /// <summary>What a part of a liquid's shader says itself, without the lines that take in other parts.</summary>
    /// <param name="piece">The part's text.</param>
    public static string OwnTextOf(string piece) =>
        string.Join("\n", piece.ReplaceLineEndings("\n").Split('\n').Where(static line => !line.StartsWith("#include", StringComparison.Ordinal))).Trim();
}
