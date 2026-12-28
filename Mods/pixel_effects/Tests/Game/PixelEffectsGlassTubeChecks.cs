using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Game.Objects;
using Godot;

namespace Game.Tests.Mods.PixelEffects;

/// <summary>
/// The project's mod Pixel Effects' glass tube (<c>Mods/pixel_effects</c>, #5266's looks of the tube made part of the look of the
/// liquids, <c>looks/liquids</c>, #5311) and its glass (<c>looks/glass</c>): the glass cracking and flying apart in pieces of its own;
/// the flash from the crack as it bursts, told by the game's cue; the water kept out of the tube's air as
/// it stands and as the water comes in, the passes that work out the water rushing in and what rides it made in the tube's room
/// alone and told the updates and the burst, the water's shader given the tube's air, clouding and pressure wave as the pull
/// request gives them, and what rides the water drawn while it may be left. The look
/// draws a frame each update in the tube's room, as play does, since the pass of its water draws 76 rounds for each update a
/// frame plays.
/// </summary>
public sealed class PixelEffectsGlassTubeChecks
{
    /// <summary>The room of Maridia's glass tube, and the way in at its left, by the tube's end.</summary>
    private const string TubeRoom = "rooms/maridia/glass_tunnel.room";

    /// <summary>The door of <see cref="TubeRoom"/> Samus comes in by, at its left.</summary>
    private const string TubeEntry = "ToWestTunnel";

    /// <summary>The look of the liquids, which draws the tube, by the name it is made under.</summary>
    private const string Liquids = "looks/liquids/look.json";

    /// <summary>Where the tube's crack is in the room: the tube stands at 32, 336, and its crack starts 96, 48 from there.</summary>
    private static readonly Vector2 Crack = new(128, 384);

    /// <summary>
    /// Where the tube's air keeps the water out, in the room's pixels (left, top, right, bottom): the tube's inside, 148 pixels
    /// from 52 across and 79 from 345 down, to the bottom of its floor, and the 52 rows over it the water and air are worked out in.
    /// </summary>
    private static readonly Vector4 Air = new(52, 293, 200, 424);

    /// <summary>The passes of the water and of what rides it.</summary>
    private static readonly string[] TubePasses = ["flow", "chips", "haze", "froth", "bubbles", "where", "picture"];

    /// <summary>
    /// In the tube's room the look of the liquids has the tube's two pens at their depths and its seven passes beside the one of
    /// the surface; in Main Street, another room of water, it has the surface's alone and its water is told of no tube.
    /// </summary>
    [Check]
    public void TheTubesPensAndPassesArePartOfTheLookOfTheLiquidsAndItsPassesAreMadeInItsRoomAlone()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(TubeRoom, TubeEntry);
        play.Frames(2);
        Node2D look = LookOf(room);
        Expect.True(look.Visible, "it is shown");
        Expect.Equal(RoomDepth.Launched, look.GetNode<LookPen>("flash").ZIndex);
        Expect.Equal(RoomDepth.Liquid, look.GetNode<LookPen>("tube_pieces").ZIndex);
        Expect.Equal("surface flow chips haze froth bubbles where picture", string.Join(" ", look.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));

        // In another room of water the look is made with its surface alone, and its water is given nothing of the tube.
        Room other = play.Enter("rooms/maridia/main_street.room", "ToGlassTunnel");
        play.Frames(2);
        Node2D there = LookOf(other);
        Expect.Equal("surface", string.Join(" ", there.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));
        var shader = (ShaderMaterial)there.GetNode<LookPen>("liquid").Material;
        Expect.Equal(Vector4.Zero, (Vector4)shader.GetShaderParameter("tube_air"));
        Expect.Equal(0, there.GetNode<LookPen>("tube_pieces").Drawn().Count);
    }

    /// <summary>
    /// The shader that works out the tube's water, drawn 76 times an update, holds no array: an Adreno graphics card draws one
    /// that does so slowly that play stood still for over a second at a time as the tube burst.
    /// </summary>
    [Check]
    public void TheWatersShaderHoldsNoArray()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(TubeRoom, TubeEntry);
        play.Frames(2);
        string code = LookReading.Read<Shader>(PassOf(room, "flow"), "_shader").Code;
        Expect.True(code.Contains("vec4 settled(", StringComparison.Ordinal), "it settles the water's pressure");
        Expect.Equal("", System.Text.RegularExpressions.Regex.Match(code, @"\b(?:float|int|[iu]?vec[234])(?:\s+\w+)?\s*\[").Value);
    }

    /// <summary>
    /// In a room entered with the tube broken already the water is told of no air to keep out of, though a frame is drawn before
    /// the room's first update, while the broken tube is still to be taken out of it, as one is through a door.
    /// </summary>
    [Check]
    public void WhereTheTubeWasBrokenBeforeTheWaterFillsItsInside()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        play.Until(static session => session.Mode is PlayingMode);
        play.Session.Progress.Record(Game.Data.StoryEvents.MaridiaTubeBroken);
        Room room = play.Enter(TubeRoom, TubeEntry);
        play.Session.DrawLooks();
        Expect.Equal(Vector4.Zero, (Vector4)Water(room).GetShaderParameter("tube_air"));
        play.Frames(2);
        Expect.Equal(0, room.GetChildren().OfType<GlassTube>().Count());
        Expect.Equal(Vector4.Zero, (Vector4)Water(room).GetShaderParameter("tube_air"));
    }

    /// <summary>
    /// While the tube stands the water's shader is told to keep out of its air, with no clouding or wave; no pass is told of a
    /// burst; the four that need the burst's first picture share one; and none is drawn, nor has a picture made to be drawn in.
    /// </summary>
    [Check]
    public void AsTheTubeStandsTheWaterIsKeptOutOfItsInsideAndNothingOfItsBurstIsWorkedOut()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(TubeRoom, TubeEntry);
        play.Frames(2);
        ShaderMaterial water = Water(room);
        Expect.Equal(Air, (Vector4)water.GetShaderParameter("tube_air"));
        Expect.Equal(1f, (float)water.GetShaderParameter("tube_standing"));
        Expect.Equal(0f, (float)water.GetShaderParameter("tube_murk"));
        Expect.Equal(Vector4.Zero, (Vector4)water.GetShaderParameter("tube_shock"));
        // Each pass is told the update, and not told of a burst: its shader's own, none, holds.
        foreach (string name in TubePasses)
        {
            LookPass pass = PassOf(room, name);
            Expect.Equal(Variant.Type.Nil, ToldTo(pass, "burst_at").VariantType);
            Expect.Equal((float)play.Session.PlayedUpdates, (float)ToldTo(pass, "updates_to"));
            Expect.Equal(0, pass.GetChildCount());
        }

        // What the burst starts with, made once by the look's code from the pull request's chance, is not made as the room is
        // entered, but thirty updates after the tube is first drawn, and handed to the passes that start from it, the same
        // picture to each.
        play.Frames(28);
        Expect.Equal(Variant.Type.Nil, ToldTo(PassOf(room, "flow"), "start").VariantType);
        play.Frames(1);
        var start = (Texture2D)ToldTo(PassOf(room, "flow"), "start");
        Expect.Equal(new Vector2(148, 27), start.GetSize());
        foreach (string name in new[] { "chips", "haze", "where", "picture" })
            Expect.True(ReferenceEquals(start, ToldTo(PassOf(room, name), "start").Obj), $"{name} starts from the same picture");

        Expect.Equal(0, PenOf(room, "tube_pieces").Drawn().Count);
    }

    /// <summary>
    /// On the update the tube bursts each pass is told which update it was, and the water is given a pressure wave from the crack.
    /// The water is then clouded whole until 20 updates after, clears until the 96th, when the tube's air is let go, and what
    /// rides it is drawn until the 400th.
    /// </summary>
    [Check]
    public void AsTheTubeBurstsThePassesAreToldAndTheWaterIsGivenThePullRequestsCloudingAndPressureWaveUntilTheWaterHasCome()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);

        // While the crack spreads each pass is drawn for four updates, one after another from four after it starts, so that what they are
        // drawn in is not all made at once nor on the update it bursts; then none is, for the rest of the crack, until it bursts.
        ExpectFrameDraws(play, room, "0 0 0 0 0 0 0");
        foreach (string only in new[] { "76 0 0 0 0 0 0", "0 1 0 0 0 0 0", "0 0 1 0 0 0 0", "0 0 0 1 0 0 0", "0 0 0 0 3 0 0", "0 0 0 0 0 1 0", "0 0 0 0 0 0 1", "0 0 0 0 0 0 0" })
        {
            play.Frames(3);
            ExpectFrameDraws(play, room, only);
        }

        play.Frames(GlassTubeRuns.Cracking - 2 - 8 * 4 - 1);
        ExpectFrameDraws(play, room, "0 0 0 0 0 0 0");
        ExpectFrameDraws(play, room, flow: 76);
        long burst = play.Session.PlayedUpdates;
        ShaderMaterial water = Water(room);
        foreach (string name in TubePasses)
            Expect.Equal((float)burst, (float)ToldTo(PassOf(room, name), "burst_at"));
        Expect.Equal(Crack, (Vector2)ToldTo(PassOf(room, "chips"), "crack"));
        Expect.Equal(Crack, (Vector2)ToldTo(PassOf(room, "haze"), "crack"));

        // On the update it bursts the water stands as it did, unclouded, and the pressure wave runs out from the crack.
        Expect.Equal(Air, (Vector4)water.GetShaderParameter("tube_air"));
        Expect.Equal(1f, (float)water.GetShaderParameter("tube_standing"));
        Expect.Equal(0f, (float)water.GetShaderParameter("tube_murk"));
        Expect.Equal(new Vector4(Crack.X, Crack.Y, (float)play.Session.PlaySeconds, 1), (Vector4)water.GetShaderParameter("tube_shock"));

        // What rides the water is drawn over all the display shows, told the updates since.
        LookPen pieces = PenOf(room, "tube_pieces");
        Rect2 view = View(play);
        Expect.Equal(new Vector4(view.Position.X, view.Position.Y, view.Size.X, view.Size.Y), (Vector4)((ShaderMaterial)pieces.Material).GetShaderParameter("over"));
        Expect.Equal(1, pieces.Drawn().Count);

        // From the update after, the water is as the pass works it out, clouded fully until twenty updates after and clearing
        // by the ninety-sixth, when the water has come and the tube's air is let go.
        foreach ((int since, float murk) in new[] { (1, 1f), (20, 1f), (50, 1 - 30 / 76f), (95, 1 - 75 / 76f) })
        {
            play.Frames((int)(burst + since - play.Session.PlayedUpdates));
            Expect.Equal(Air, (Vector4)water.GetShaderParameter("tube_air"));
            Expect.Equal(0f, (float)water.GetShaderParameter("tube_standing"));
            Expect.True(Math.Abs(murk - (float)water.GetShaderParameter("tube_murk")) < 1e-6f, $"{since} updates after: {water.GetShaderParameter("tube_murk")}");
            Expect.Equal((float)(burst + since), (float)ToldTo(PassOf(room, "picture"), "updates_to"));
        }

        play.Frames(1);
        Expect.Equal(Vector4.Zero, (Vector4)water.GetShaderParameter("tube_air"));

        // The flow is worked out for as long as a frame may still play an update of it, eight more, and then rests.
        play.Frames(7);
        ExpectFrameDraws(play, room, flow: 76);
        ExpectFrameDraws(play, room, flow: 0);

        // Each of the others rests once the last it carries is gone: the froth 136 updates after, the powder 167 and the chips 355.
        foreach ((int last, string drawn, string rested) in new[]
        {
            (136, "0 1 1 1 3 1 1", "0 1 1 0 3 1 1"), (167, "0 1 1 0 3 1 1", "0 1 0 0 3 1 1"), (355, "0 1 0 0 3 1 1", "0 0 0 0 3 1 1")
        })
        {
            play.Frames((int)(burst + last - 1 - play.Session.PlayedUpdates));
            ExpectFrameDraws(play, room, drawn);
            ExpectFrameDraws(play, room, rested);
        }

        // What rides it is drawn until four hundred updates after, when the last bubble the water left is gone, and the passes rest.
        play.Frames((int)(burst + 400 - play.Session.PlayedUpdates));
        Expect.Equal(1, pieces.Drawn().Count);
        new ShownLook(LookOf(room)).ForgetPictures();
        play.Frames(1);
        Expect.Equal(0, pieces.Drawn().Count);
        foreach (string name in TubePasses)
            Expect.Equal(0, PassOf(room, name).PicturesDrawn());

        // From then on nothing more is told to any of them.
        play.Frames(1);
        foreach (string name in TubePasses)
            Expect.Equal((float)(burst + 401), (float)ToldTo(PassOf(room, name), "updates_to"));
    }

    /// <summary>Plays one update and checks that it drew each of the tube's passes as many rounds as its data gives it.</summary>
    /// <param name="play">The game being played.</param>
    /// <param name="room">The tube's room, its tube cracked.</param>
    /// <param name="flow">How many rounds of its water: none once the water has come.</param>
    private static void ExpectFrameDraws(ModPlaying play, Room room, int flow) => ExpectFrameDraws(play, room, $"{flow} 1 1 1 3 1 1");

    /// <summary>Plays one update and checks how many rounds of each of the tube's passes it drew.</summary>
    /// <param name="play">The game being played.</param>
    /// <param name="room">The tube's room, its tube cracked.</param>
    /// <param name="rounds">How many of each, in the order of <see cref="TubePasses"/>.</param>
    private static void ExpectFrameDraws(ModPlaying play, Room room, string rounds)
    {
        new ShownLook(LookOf(room)).ForgetPictures();
        play.Frames(1);
        Expect.Equal(rounds, string.Join(" ", TubePasses.Select(name => PassOf(room, name).PicturesDrawn())));
    }

    /// <summary>
    /// The game's crack, the shards it flies apart in and the tube's own are left undrawn, for the look of the glass to draw its own:
    /// the crack over the pane while it runs, and from the burst the pane's pieces, each flying from the crack and sinking, until the
    /// last of them is gone, 250 updates after.
    /// </summary>
    [Check]
    public void TheTubesGlassCracksAndFliesApartInPiecesOfItsOwnInPlaceOfTheGames()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);
        ShownLook glass = ShownLook.In(room, "looks/glass/look.json");
        var pane = new Rect2(53, 347, 150, 69);
        play.Frames(20);
        Expect.False(CrackOf(room).ShowsOwnPicture, "the game's crack is not drawn");
        Expect.Equal(pane, glass.Pen("front").Drawn().Single().To);
        Expect.Equal(pane, glass.Pen("cracks").Drawn().Single().To);
        Expect.Equal(pane, glass.Pen("shine").Drawn().Single().To);
        Expect.Equal(pane, glass.Pen("gleam").Drawn().Single().To);
        Expect.Equal(0, glass.Pen("pieces").Drawn().Count + glass.Pen("pieces_behind").Drawn().Count);

        play.Frames(GlassTubeRuns.Cracking - 20 + 4);
        Expect.True(FlyingShardsOf(room).All(shard => !shard.ShowsOwnPicture), "nor the shards it flies apart in");
        int inFront = glass.Pen("pieces").Drawn().Count, behind = glass.Pen("pieces_behind").Drawn().Count;
        Expect.True(inFront + behind > 50, "the pane flies apart in pieces");
        Expect.True(inFront > 5 && behind > 20, $"slivers fly in front of her, {inFront}, and the rest behind, {behind}");
        Expect.True(glass.Pen("pieces_behind").ZIndex < glass.Pen("pieces").ZIndex, "behind her");
        Expect.Equal(0, glass.Pen("pieces").GetChildCount() + glass.Pen("pieces_behind").GetChildCount(), "each pen draws all its pieces at once, none by a part of its own");
        Expect.Equal(0, glass.Pen("front").Drawn().Count);
        Expect.Equal(0, glass.Pen("cracks").Drawn().Count);
        Expect.Equal(0, glass.Pen("shine").Drawn().Count);
        Expect.Equal(0, glass.Pen("gleam").Drawn().Count);

        play.Frames(250);
        Expect.Equal(0, glass.Pen("pieces").Drawn().Count + glass.Pen("pieces_behind").Drawn().Count);
    }

    /// <summary>The pieces glint as they turn over, but not with SOFT FLASHES nor with REDUCED MOTION.</summary>
    [Check]
    public void TheTubesPiecesDoNotGlintWithSoftFlashesNorWithReducedMotion()
    {
        foreach ((bool soft, bool reduced) in new[] { (false, false), (true, false), (false, true) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
            new PlayerChoices(play.Session.Configuration).SoftFlashes = soft;
            new PlayerChoices(play.Session.Configuration).ReducedMotion = reduced;
            (Room room, _) = GlassTubeRuns.Cracked(play);
            play.Frames(GlassTubeRuns.Cracking + 4);
            ShownLook glass = ShownLook.In(room, "looks/glass/look.json");
            foreach (string pen in new[] { "pieces", "pieces_behind" })
                Expect.Equal(soft || reduced, (float)((ShaderMaterial)glass.Pen(pen).Material).GetShaderParameter("steady") > 0.5f, $"{pen}, soft {soft}, reduced {reduced}");
        }
    }

    /// <summary>A tube that burst while the look was not shown, so that it never heard it burst, holds no air once the look is shown again.</summary>
    [Check]
    public void ATubeThatBurstWhileTheLookWasNotShownHoldsNoAirOnceItIsShownAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);
        play.Frames(20);
        Expect.Equal(Air, (Vector4)Water(room).GetShaderParameter("tube_air"));
        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        play.Frames(GlassTubeRuns.Cracking + 10);
        new PlayerChoices(play.Session.Configuration).Effects3D = true;
        play.Frames(2);
        Expect.Equal(Vector4.Zero, (Vector4)Water(room).GetShaderParameter("tube_air"));
    }

    /// <summary>
    /// There is no flash until the update the tube bursts, when a pale blue light stands at the crack at its strongest;
    /// it falls by a ninth of that each update and is off nine after.
    /// </summary>
    [Check]
    public void AsTheTubeBurstsAPaleBlueFlashLightsTheRoomFromTheCrackDyingAwayOverNineUpdates()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);
        play.Frames(GlassTubeRuns.Cracking - 1);
        LookPen pen = PenOf(room, "flash");
        Expect.False(pen.GetNode<PointLight2D>("Light0").Enabled, "no flash before the burst");

        // The update it bursts on: the flash is at its strongest, at the crack.
        play.Frames(1);
        float given = play.Session.Light.Given;
        PointLight2D flash = pen.GetNode<PointLight2D>("Light0");
        Expect.True(flash.Enabled, "the flash shines");
        Expect.Equal(Crack, flash.Position);
        Expect.Equal(new Color(0.8f, 0.9f, 1f), flash.Color);
        Expect.Equal(2.2f * given, flash.Energy);
        Expect.Equal(0.9f, flash.TextureScale);
        for (int since = 1; since < 9; since++)
        {
            play.Frames(1);
            Expect.True(Math.Abs(2.2f * (1 - since / 9f) * given - flash.Energy) < 1e-5f, $"{since} updates after: {flash.Energy}");
        }

        play.Frames(1);
        Expect.False(flash.Enabled, "gone nine updates after");
    }

    /// <summary>
    /// What the burst draws first is drawn before it, as the tube cracks, for its shaders are made as they are first drawn: the flash too
    /// weak to see, and in its light, on updates of their own, what rides the water and the glass's pieces with none of them left.
    /// </summary>
    [Check]
    public void AsTheTubeCracksWhatTheBurstDrawsFirstIsDrawnUnseenEachOnUpdatesOfItsOwn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);
        ShownLook glass = ShownLook.In(room, "looks/glass/look.json");
        int flashed = 0, rode = 0, flew = 0;
        for (int update = 1; update < GlassTubeRuns.Cracking; update++)
        {
            play.Frames(1);
            bool lit = PenOf(room, "flash").GetNodeOrNull<PointLight2D>("Light0") is { Enabled: true };
            bool rides = PenOf(room, "tube_pieces").Drawn().Count > 0;
            bool flies = glass.Pen("pieces").Drawn().Count > 0 && glass.Pen("pieces_behind").Drawn().Count > 0;
            Expect.True(lit || !(rides || flies), $"{update} updates on: in the light of the flash");
            Expect.False(rides && flies, $"{update} updates on: one at a time");
            if (lit)
                Expect.True(PenOf(room, "flash").GetNode<PointLight2D>("Light0").Energy <= 0.001f, "too weak to see");
            if (flies)
            {
                foreach (string name in new[] { "pieces", "pieces_behind" })
                    Expect.Equal(0f, (float)((ShaderMaterial)glass.Pen(name).Material).GetShaderParameter("left"));
            }

            (flashed, rode, flew) = (flashed + (lit ? 1 : 0), rode + (rides ? 1 : 0), flew + (flies ? 1 : 0));
        }

        Expect.Equal("12 4 4", $"{flashed} {rode} {flew}");
    }

    /// <summary>The part of the room the display shows.</summary>
    /// <param name="play">The game being played, whose camera is asked; the answer is in the room's pixels.</param>
    private static Rect2 View(ModPlaying play)
    {
        Engine.Shared.PixelRect shown = play.Session.Shown.RectOf(play.Session.Camera);
        return new Rect2(shown.Left, shown.Top, shown.Width, shown.Height);
    }

    /// <summary>The crack the tube left.</summary>
    /// <param name="room">The tube's room; the check fails where no crack is in it.</param>
    private static Effect CrackOf(Room room) =>
        room.GetChildren().OfType<Effect>().SingleOrDefault(effect => effect.LookName == "crack") ?? throw new CheckFailedException("the tube's crack is in the room");

    /// <summary>The six shards the crack flies apart in, there from when it starts, shown or not.</summary>
    /// <param name="room">The tube's room.</param>
    private static IEnumerable<Effect> FlyingShardsOf(Room room) =>
        room.GetChildren().OfType<Effect>().Where(effect => effect.LookName.StartsWith("flying_shard_", StringComparison.Ordinal));

    /// <summary>The look of the liquids in <paramref name="room"/>.</summary>
    /// <param name="room">A room of water entered with the mod on; the check fails where the look is not in it.</param>
    private static Node2D LookOf(Room room) =>
        (Node2D)ShownLook.In(room, Liquids).Node;

    /// <summary>The pen of the look of the liquids named <paramref name="name"/>.</summary>
    /// <param name="room">A room of water entered with the mod on.</param>
    /// <param name="name">The pen's name in the look: <c>liquid</c>, or the tube's <c>flash</c> or <c>tube_pieces</c>.</param>
    private static LookPen PenOf(Room room, string name) => new ShownLook(LookOf(room)).Pen(name);

    /// <summary>The shader the look of the liquids draws the water with.</summary>
    /// <param name="room">A room of water entered with the mod on.</param>
    private static ShaderMaterial Water(Room room) => (ShaderMaterial)PenOf(room, "liquid").Material;

    /// <summary>The pass of the look of the liquids named <paramref name="name"/>.</summary>
    /// <param name="room">The tube's room, entered with the mod on.</param>
    /// <param name="name">The pass's name in the look, one of <see cref="TubePasses"/>.</param>
    private static LookPass PassOf(Room room, string name) => new ShownLook(LookOf(room)).Pass(name);

    /// <summary>The value the look's code last gave <paramref name="pass"/>, at rest or not; nil for one never given. A pass at rest from the first has no picture whose shader could be read.</summary>
    /// <param name="pass">The pass.</param>
    /// <param name="name">The name its shader knows the value by.</param>
    private static Variant ToldTo(LookPass pass, string name) =>
        LookReading.Read<IReadOnlyDictionary<string, Variant>>(pass, "_given").TryGetValue(name, out Variant told) ? told : default;
}
