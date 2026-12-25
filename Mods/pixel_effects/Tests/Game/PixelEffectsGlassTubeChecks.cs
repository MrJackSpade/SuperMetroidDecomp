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
/// liquids, <c>looks/liquids</c>, #5311): the crack glowing faintly with the lights on until the tube bursts; the flash from the
/// crack as it bursts, told by the game's cue; the shards held dark with the lights on; the water kept out of the tube's air as
/// it stands and as the water comes in, the passes that work out the water rushing in and what rides it made in the tube's room
/// alone and told the updates and the burst, the water's shader given the tube's air, clouding and pressure wave as the pull
/// request gives them, and what rides the water drawn while it may be left. The look
/// draws a frame each update in the tube's room, as play does, since the pass of its water draws 40 rounds for each update a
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
    /// from 52 across and 63 from 345 down, and the 52 rows over it the water and air are worked out in, as the pull request has it.
    /// </summary>
    private static readonly Vector4 Air = new(52, 293, 200, 408);

    /// <summary>The passes of the water and of what rides it.</summary>
    private static readonly string[] TubePasses = ["flow", "chips", "haze", "froth", "bubbles", "picture"];

    /// <summary>
    /// In the tube's room the look of the liquids has the tube's three pens at their depths and its six passes beside the one of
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
        foreach (string pen in new[] { "glow", "dull" })
            Expect.Equal(RoomDepth.Launched, look.GetNode<LookPen>(pen).ZIndex);
        Expect.Equal(RoomDepth.Liquid, look.GetNode<LookPen>("tube_pieces").ZIndex);
        Expect.Equal("surface flow chips haze froth bubbles picture", string.Join(" ", look.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));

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
        foreach (string name in new[] { "chips", "haze", "picture" })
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

        // From the update after the crack is first drawn its water is drawn 40 rounds an update, two steps of 20, and each pass of
        // what rides it as many as its own, so that what they are drawn in is not all made on the update it bursts.
        ExpectFrameDraws(play, room, flow: 40);
        play.Frames(GlassTubeRuns.Cracking - 2);
        ExpectFrameDraws(play, room, flow: 40);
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
        ExpectFrameDraws(play, room, flow: 40);
        ExpectFrameDraws(play, room, flow: 0);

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
    private static void ExpectFrameDraws(ModPlaying play, Room room, int flow)
    {
        new ShownLook(LookOf(room)).ForgetPictures();
        play.Frames(1);
        Expect.Equal($"{flow} 1 1 1 3 1", string.Join(" ", TubePasses.Select(name => PassOf(room, name).PicturesDrawn())));
    }

    /// <summary>
    /// Twenty updates into the cracking, the glow is drawn once over the crack's own picture, which the game still draws, and
    /// nothing is held dark; forty-eight in, the crack having spread, it is drawn over each of the six shards it flies apart in
    /// (#5501); with the lights off the glow is not shown.
    /// </summary>
    [Check]
    public void WithTheLightsOnTheCrackGlowsFaintlyOverTheGamesOwnUntilTheTubeBursts()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);
        play.Frames(20);
        Effect crack = CrackOf(room);
        SeenPicture shown = crack.ShownSeen ?? throw new CheckFailedException("the crack shows a picture");
        Expect.True(crack.ShowsOwnPicture, "the game draws the crack as ever");
        List<Rect2> glowing = PlacesOf(PenOf(room, "glow"));
        Expect.Equal(1, glowing.Count);
        Expect.Equal(shown.Place, glowing[0]);
        Expect.Equal(0, PenOf(room, "dull").Drawn().Count);

        // The crack has spread, and the tube bursts two updates on.
        play.Frames(28);
        Rect2[] flying = [.. FlyingShardsOf(room).Select(shard => shard.ShownSeen).OfType<SeenPicture>().Select(picture => picture.Place)];
        Expect.Equal(6, flying.Length);
        Expect.Equal(string.Join(" ", flying.Order(new RectOrder())), string.Join(" ", PlacesOf(PenOf(room, "glow")).Order(new RectOrder())));
        Expect.Equal(0, PenOf(room, "dull").Drawn().Count);

        // With the lights off the effects are not drawn in depth, and the look of the liquids, and so its glow, is not shown.
        new PlayerChoices(play.Session.Configuration).Lights = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Frames(1);
        Expect.False(PenOf(room, "glow").IsVisibleInTree(), "the glow is not shown");
    }

    /// <summary>
    /// There is no flash until the update the tube bursts, when a pale blue light stands at the crack at its strongest and the
    /// glow is no longer drawn; it falls by a ninth of that each update and is off nine after.
    /// </summary>
    [Check]
    public void AsTheTubeBurstsAPaleBlueFlashLightsTheRoomFromTheCrackDyingAwayOverNineUpdates()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, _) = GlassTubeRuns.Cracked(play);
        play.Frames(GlassTubeRuns.Cracking - 1);
        LookPen glow = PenOf(room, "glow");
        Expect.True(glow.GetNodeOrNull<PointLight2D>("Light0") is null, "no flash before the burst");

        // The update it bursts on: the crack glows no more, and the flash is at its strongest, at the crack.
        play.Frames(1);
        float given = play.Session.Light.Given;
        PointLight2D flash = glow.GetNode<PointLight2D>("Light0");
        Expect.True(flash.Enabled, "the flash shines");
        Expect.Equal(Crack, flash.Position);
        Expect.Equal(new Color(0.8f, 0.9f, 1f), flash.Color);
        Expect.Equal(2.2f * given, flash.Energy);
        Expect.Equal(0.9f, flash.TextureScale);
        Expect.Equal(0, glow.Drawn().Count);
        for (int since = 1; since < 9; since++)
        {
            play.Frames(1);
            Expect.True(Math.Abs(2.2f * (1 - since / 9f) * given - flash.Energy) < 1e-5f, $"{since} updates after: {flash.Energy}");
        }

        play.Frames(1);
        Expect.False(flash.Enabled, "gone nine updates after");
    }

    /// <summary>
    /// Nothing is held dark on the update of the burst; four updates after, when the shards the crack flies apart in are shown and
    /// not hidden by their flicker, a dark picture lies exactly over each shard and each of those, whose own pictures the game
    /// still draws.
    /// </summary>
    [Check]
    public void WithTheLightsOnEachShardAndThoseTheCrackFliesApartInAreHeldDarkOverTheGamesOwnFromTheUpdateAfterTheBurst()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, GlassTube tube) = GlassTubeRuns.Cracked(play);
        play.Frames(GlassTubeRuns.Cracking);
        Expect.Equal(0, PenOf(room, "dull").Drawn().Count);
        play.Frames(4);
        var wanted = new List<Rect2>();
        foreach (Effect flying in FlyingShardsOf(room))
            wanted.Add((flying.ShownSeen ?? throw new CheckFailedException($"{flying.LookName} shows a picture")).Place);
        Expect.Equal(6, wanted.Count);

        foreach (ActorVisual shard in tube.ShardVisuals)
        {
            if (SeenPicture.Of(shard, room) is { } picture)
                wanted.Add(picture.Place);
            Expect.Equal(Colors.White, shard.Modulate);
        }

        Expect.True(wanted.Count > 6, "the tube's own shards are shown");
        Expect.Equal(string.Join(" ", wanted.Order(new RectOrder())), string.Join(" ", PlacesOf(PenOf(room, "dull")).Order(new RectOrder())));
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
    /// <param name="name">The pen's name in the look: <c>liquid</c>, or the tube's <c>glow</c>, <c>dull</c> or <c>tube_pieces</c>.</param>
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

    /// <summary>Where each thing <paramref name="pen"/> has had drawn with it this frame is drawn.</summary>
    /// <param name="pen">The pen, after the frame has been drawn.</param>
    private static List<Rect2> PlacesOf(LookPen pen) => [.. pen.Drawn().Select(drawn => drawn.To)];

    /// <summary>Rectangles in order of where they lie, top to bottom and left to right, then by size.</summary>
    private sealed class RectOrder : IComparer<Rect2>
    {
        /// <summary>Sorts by the top edge, then the left, then the width, then the height.</summary>
        /// <param name="a">The rectangle that comes first where the answer is below nought.</param>
        /// <param name="b">The rectangle that comes first where it is above; nought is the same rectangle.</param>
        public int Compare(Rect2 a, Rect2 b) =>
            (a.Position.Y, a.Position.X, a.Size.X, a.Size.Y).CompareTo((b.Position.Y, b.Position.X, b.Size.X, b.Size.Y));
    }
}
