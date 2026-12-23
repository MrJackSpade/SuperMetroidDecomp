using Engine.Actors;
using Engine.Configuration;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Game.Objects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The project's mod Pixel Effects' glass tube (<c>Mods/pixel_effects</c>, #5266's looks of the tube made part of the look of the
/// liquids, <c>looks/liquids</c>, #5311): the crack glowing faintly with the lights on until the tube bursts; the flash from the
/// crack as it bursts, told by the game's cue; the shards held dark with the lights on; the water kept out of the tube's air as
/// it stands and as the water comes in, the passes that work out the water rushing in and what rides it made in the tube's room
/// alone and told the updates and the burst, the water's shader given the tube's air, clouding and pressure wave as the pull
/// request gives them, and what rides the water drawn while it may be left; and with the mod off, nothing of it. The look
/// draws a frame each update in the tube's room, as play does, since the pass of its water draws 136 rounds for each update a
/// frame plays.
/// </summary>
public sealed class PixelEffectsGlassTubeChecks
{
    /// <summary>The room of Maridia's glass tube, and the way in at its left, by the tube's end.</summary>
    private const string TubeRoom = "rooms/maridia/glass_tunnel.room";

    /// <summary>The door of <see cref="TubeRoom"/> Samus comes in by, at its left.</summary>
    private const string TubeEntry = "ToWestTunnel";

    /// <summary>The look of the liquids, which draws the tube, by the name it is made under.</summary>
    private const string Liquids = "looks_liquids_look_json";

    /// <summary>Where the tube's crack is in the room: the tube stands at 32, 336, and its crack starts 96, 48 from there.</summary>
    private static readonly Vector2 Crack = new(128, 384);

    /// <summary>
    /// Where the tube's air keeps the water out, in the room's pixels (left, top, right, bottom): the tube's inside, 148 pixels
    /// from 52 across and 63 from 345 down, and the 52 rows over it the water and air are worked out in, as the pull request has it.
    /// </summary>
    private static readonly Vector4 Air = new(52, 293, 200, 408);

    /// <summary>How long the tube cracks before it bursts, in updates, as the game has it.</summary>
    private const int Cracking = 50;

    /// <summary>The passes of the water and of what rides it.</summary>
    private static readonly string[] TubePasses = ["flow", "chips", "haze", "froth", "bubbles"];

    /// <summary>
    /// In the tube's room the look of the liquids has the tube's three pens at their depths and its five passes beside the one of
    /// the surface; in Main Street, another room of water, it has the surface's alone and its water is told of no tube.
    /// </summary>
    [Check]
    public void TheTubesPensAndPassesArePartOfTheLookOfTheLiquidsAndItsPassesAreMadeInItsRoomAlone()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(TubeRoom, TubeEntry);
        Step(play, 2);
        Node2D look = LookOf(room);
        Expect.True(look.Visible, "it is shown");
        foreach (string pen in new[] { "glow", "dull" })
            Expect.Equal(RoomDepth.Launched, look.GetNode<LookPen>(pen).ZIndex);
        Expect.Equal(RoomDepth.Liquid, look.GetNode<LookPen>("tube_pieces").ZIndex);
        Expect.Equal("surface flow chips haze froth bubbles", string.Join(" ", look.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));

        // In another room of water the look is made with its surface alone, and its water is given nothing of the tube.
        Room other = play.Enter("rooms/maridia/main_street.room", "ToGlassTunnel");
        Step(play, 2);
        Node2D there = LookOf(other);
        Expect.Equal("surface", string.Join(" ", there.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));
        var shader = (ShaderMaterial)there.GetNode<LookPen>("liquid").Material;
        Expect.Equal(Vector4.Zero, (Vector4)shader.GetShaderParameter("tube_air"));
        Expect.Equal(0, Drawn(there.GetNode<LookPen>("tube_pieces")).Count);
    }

    /// <summary>
    /// While the tube stands the water's shader is told to keep out of its air, with no clouding or wave; no pass is told of a
    /// burst; the three that need the burst's first picture share one; and an update draws the flow 136 times, the chips once and
    /// the bubbles three times.
    /// </summary>
    [Check]
    public void AsTheTubeStandsTheWaterIsKeptOutOfItsInsideAndItsWaterIsWorkedOut136RoundsAnUpdate()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        Room room = play.Enter(TubeRoom, TubeEntry);
        Step(play, 2);
        ShaderMaterial water = Water(room);
        Expect.Equal(Air, (Vector4)water.GetShaderParameter("tube_air"));
        Expect.Equal(1f, (float)water.GetShaderParameter("tube_standing"));
        Expect.Equal(0f, (float)water.GetShaderParameter("tube_murk"));
        Expect.Equal(Vector4.Zero, (Vector4)water.GetShaderParameter("tube_shock"));
        // Each pass is told the update, and not told of a burst: its shader's own, none, holds.
        foreach (string name in TubePasses)
        {
            LookPass pass = PassOf(room, name);
            Expect.Equal(Variant.Type.Nil, Given(pass, "burst_at").VariantType);
            Expect.Equal((float)play.Session.PlayedUpdates, Value(pass, "updates_to"));
        }

        // What the burst starts with, made once by the look's code from the pull request's chance, is handed to the passes that
        // start from it, the same picture to each.
        var start = (Texture2D)Given(PassOf(room, "flow"), "start");
        Expect.Equal(new Vector2(148, 27), start.GetSize());
        Expect.True(ReferenceEquals(start, Given(PassOf(room, "chips"), "start").Obj) && ReferenceEquals(start, Given(PassOf(room, "haze"), "start").Obj), "one picture to each");

        // Each update its water is drawn 136 rounds, the pull request's two steps of 68, and each pass of what rides it as many as
        // its own.
        ResetPictures(room);
        Step(play, 1);
        Expect.Equal(136, Rounds(PassOf(room, "flow")));
        Expect.Equal(1, Rounds(PassOf(room, "chips")));
        Expect.Equal(3, Rounds(PassOf(room, "bubbles")));
        Expect.Equal(0, Drawn(PenOf(room, "tube_pieces")).Count);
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
        (Room room, _) = Cracked(play);
        Step(play, Cracking);
        long burst = play.Session.PlayedUpdates;
        ShaderMaterial water = Water(room);
        foreach (string name in TubePasses)
            Expect.Equal((float)burst, Value(PassOf(room, name), "burst_at"));
        Expect.Equal(Crack, (Vector2)Given(PassOf(room, "chips"), "crack"));
        Expect.Equal(Crack, (Vector2)Given(PassOf(room, "haze"), "crack"));

        // On the update it bursts the water stands as it did, unclouded, and the pressure wave runs out from the crack.
        Expect.Equal(Air, (Vector4)water.GetShaderParameter("tube_air"));
        Expect.Equal(1f, (float)water.GetShaderParameter("tube_standing"));
        Expect.Equal(0f, (float)water.GetShaderParameter("tube_murk"));
        Expect.Equal(new Vector4(Crack.X, Crack.Y, (float)play.Session.PlaySeconds, 1), (Vector4)water.GetShaderParameter("tube_shock"));

        // What rides the water is drawn over all the display shows, told the updates since.
        LookPen pieces = PenOf(room, "tube_pieces");
        Rect2 view = View(play);
        Expect.Equal(new Vector4(view.Position.X, view.Position.Y, view.Size.X, view.Size.Y), (Vector4)((ShaderMaterial)pieces.Material).GetShaderParameter("over"));
        Expect.Equal(1, Drawn(pieces).Count);
        Expect.Equal(0f, (float)((ShaderMaterial)pieces.Material).GetShaderParameter("since"));

        // From the update after, the water is as the pass works it out, clouded fully until twenty updates after and clearing
        // by the ninety-sixth, when the water has come and the tube's air is let go.
        foreach ((int since, float murk) in new[] { (1, 1f), (20, 1f), (50, 1 - 30 / 76f), (95, 1 - 75 / 76f) })
        {
            Step(play, (int)(burst + since - play.Session.PlayedUpdates));
            Expect.Equal(Air, (Vector4)water.GetShaderParameter("tube_air"));
            Expect.Equal(0f, (float)water.GetShaderParameter("tube_standing"));
            Expect.True(Math.Abs(murk - (float)water.GetShaderParameter("tube_murk")) < 1e-6f, $"{since} updates after: {water.GetShaderParameter("tube_murk")}");
            Expect.Equal((float)since, (float)((ShaderMaterial)pieces.Material).GetShaderParameter("since"));
        }

        Step(play, 1);
        Expect.Equal(Vector4.Zero, (Vector4)water.GetShaderParameter("tube_air"));

        // What rides it is drawn until four hundred updates after, when the last bubble the water left is gone.
        Step(play, (int)(burst + 400 - play.Session.PlayedUpdates));
        Expect.Equal(1, Drawn(pieces).Count);
        Step(play, 1);
        Expect.Equal(0, Drawn(pieces).Count);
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
        (Room room, _) = Cracked(play);
        Step(play, 20);
        Effect crack = CrackOf(room);
        SeenPicture shown = crack.ShownSeen ?? throw new CheckFailedException("the crack shows a picture");
        Expect.True(crack.ShowsOwnPicture, "the game draws the crack as ever");
        List<Rect2> glowing = Drawn(PenOf(room, "glow"));
        Expect.Equal(1, glowing.Count);
        Expect.Equal(shown.Place, glowing[0]);
        Expect.Equal(0, Drawn(PenOf(room, "dull")).Count);

        // The crack has spread, and the tube bursts two updates on.
        Step(play, 28);
        Rect2[] flying = [.. FlyingShardsOf(room).Select(shard => shard.ShownSeen).OfType<SeenPicture>().Select(picture => picture.Place)];
        Expect.Equal(6, flying.Length);
        Expect.Equal(string.Join(" ", flying.Order(new RectOrder())), string.Join(" ", Drawn(PenOf(room, "glow")).Order(new RectOrder())));
        Expect.Equal(0, Drawn(PenOf(room, "dull")).Count);

        // With the lights off the effects are not drawn in depth, and the look of the liquids, and so its glow, is not shown.
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Lights = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        Step(play, 1);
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
        (Room room, _) = Cracked(play);
        Step(play, Cracking - 1);
        LookPen glow = PenOf(room, "glow");
        Expect.True(glow.GetNodeOrNull<PointLight2D>("Light0") is null, "no flash before the burst");

        // The update it bursts on: the crack glows no more, and the flash is at its strongest, at the crack.
        Step(play, 1);
        float given = play.Session.Light.Given;
        PointLight2D flash = glow.GetNode<PointLight2D>("Light0");
        Expect.True(flash.Enabled, "the flash shines");
        Expect.Equal(Crack, flash.Position);
        Expect.Equal(new Color(0.8f, 0.9f, 1f), flash.Color);
        Expect.Equal(2.2f * given, flash.Energy);
        Expect.Equal(0.9f, flash.TextureScale);
        Expect.Equal(0, Drawn(glow).Count);
        for (int since = 1; since < 9; since++)
        {
            Step(play, 1);
            Expect.True(Math.Abs(2.2f * (1 - since / 9f) * given - flash.Energy) < 1e-5f, $"{since} updates after: {flash.Energy}");
        }

        Step(play, 1);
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
        (Room room, GlassTube tube) = Cracked(play);
        Step(play, Cracking);
        Expect.Equal(0, Drawn(PenOf(room, "dull")).Count);
        Step(play, 4);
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
        Expect.Equal(string.Join(" ", wanted.Order(new RectOrder())), string.Join(" ", Drawn(PenOf(room, "dull")).Order(new RectOrder())));
    }

    /// <summary>
    /// With no mod the tube bursts into shards shown by their own pictures, and the room has no look of a mod's, no pen and no pass.
    /// The one look told what happens is the game's own of the water, which hears of Samus's feet crossing its surface: with the
    /// lights off, and so that look not shown, none is told.
    /// </summary>
    [Check]
    public void WithTheModOffTheTubeBurstsAsBeforeAndNothingIsMadeOrToldForALook()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (Room room, GlassTube tube) = Cracked(play);
        Step(play, Cracking + 3);
        Expect.True(tube.ShardVisuals.Any(), "it burst");
        Expect.True(tube.ShardVisuals.All(shard => shard.Modulate == Colors.White), "its shards show as ever");
        Expect.True(room.FindChild(Liquids, recursive: true, owned: false) is null, "no look of the mod's");
        Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPen>().Count());
        Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());

        // The game's own water is the one look of the room that is told anything, and is told only while it is shown.
        Expect.True(room.OwnLooks.OfType<IToldLook>().Single() is Engine.World.Effects.RealWater, "the game's own look of the water is told what happens");
        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Lights = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        Expect.False(room.TellsLooks, "no other look is told what happens");
    }

    /// <summary>Plays <paramref name="updates"/> updates with nothing held, a frame of the looks drawn after each, as play draws them.</summary>
    /// <param name="play">The game being played; the check fails where a look stops it.</param>
    /// <param name="updates">How many updates to play; nought or fewer plays none.</param>
    private static void Step(ModPlaying play, int updates)
    {
        for (int update = 0; update < updates; update++)
        {
            play.Session.Step(GameInput.None);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play goes on with its looks");
        }
    }

    /// <summary>
    /// Puts Samus in the tube's room by its left end, lays a power bomb against the tube, and has her move once its blast is done,
    /// which starts the tube cracking, a frame drawn each update: answers the room and the tube, the update after she moved.
    /// </summary>
    /// <param name="play">A game just begun, with the mod on or off.</param>
    private static (Room Room, GlassTube Tube) Cracked(ModPlaying play)
    {
        Room room = play.Enter(TubeRoom, TubeEntry);
        Step(play, 2);
        GlassTube tube = room.GetChildren().OfType<GlassTube>().Single();
        var samus = (Samus)play.Session.Player;
        Captures.LayPowerBomb(samus, samus.Position);
        Step(play, 1);
        for (int update = 0; room.GetChildren().OfType<PowerBomb>().Any(); update++)
        {
            Expect.True(update < 2000, "the power bomb is gone");
            Step(play, 1);
        }

        Step(play, 2);
        play.Session.Step(new GameInput([GameAction.Right], [GameAction.Right]));
        play.Session.DrawLooks();
        Expect.True(room.GetChildren().OfType<Effect>().Any(effect => effect.LookName == "crack"), "the tube cracks");
        return (room, tube);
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
        (Node2D)(room.FindChild(Liquids, recursive: true, owned: false) ?? throw new CheckFailedException("the liquids are a look of the room"));

    /// <summary>The pen of the look of the liquids named <paramref name="name"/>.</summary>
    /// <param name="room">A room of water entered with the mod on.</param>
    /// <param name="name">The pen's name in the look: <c>liquid</c>, or the tube's <c>glow</c>, <c>dull</c> or <c>tube_pieces</c>.</param>
    private static LookPen PenOf(Room room, string name) => LookOf(room).GetNode<LookPen>(name);

    /// <summary>The shader the look of the liquids draws the water with.</summary>
    /// <param name="room">A room of water entered with the mod on.</param>
    private static ShaderMaterial Water(Room room) => (ShaderMaterial)PenOf(room, "liquid").Material;

    /// <summary>The pass of the look of the liquids named <paramref name="name"/>.</summary>
    /// <param name="room">The tube's room, entered with the mod on.</param>
    /// <param name="name">The pass's name in the look, one of <see cref="TubePasses"/>.</param>
    private static LookPass PassOf(Room room, string name) => LookOf(room).GetNode<LookPass>(name);

    /// <summary>The value the shaders of <paramref name="pass"/> were last given as <paramref name="name"/>.</summary>
    /// <param name="pass">The pass; its first picture's shader is read, as standing for them all.</param>
    /// <param name="name">The name the shader knows the value by; one never given answers nil.</param>
    private static Variant Given(LookPass pass, string name) =>
        ((ShaderMaterial)pass.GetChild<SubViewport>(0).GetNode<ColorRect>("Cells").Material).GetShaderParameter(name);

    /// <summary>A single number a pass's shaders were last given, such as the update it is drawn up to.</summary>
    /// <param name="pass">The pass whose shader is read.</param>
    /// <param name="name">The name the shader knows the number by.</param>
    private static float Value(LookPass pass, string name) => (float)Given(pass, name);

    /// <summary>Has every picture of a pass found afresh to be drawn, so that those drawn in the next frame can be counted.</summary>
    /// <param name="room">The room whose passes' pictures, anywhere below it, are set not to be drawn until asked for again.</param>
    private static void ResetPictures(Room room)
    {
        foreach (SubViewport picture in room.FindChildren("Picture*", "SubViewport", recursive: true, owned: false).Cast<SubViewport>())
            picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }

    /// <summary>How many of the pictures of <paramref name="pass"/> are drawn in the frame.</summary>
    /// <param name="pass">The pass, after <see cref="ResetPictures"/> and one update.</param>
    private static int Rounds(LookPass pass) => pass.GetChildren().OfType<SubViewport>().Count(picture => picture.RenderTargetUpdateMode == SubViewport.UpdateMode.Once);

    /// <summary>Where each picture <paramref name="pen"/> has had drawn with it this frame is drawn.</summary>
    /// <param name="pen">A pen that draws only pictures, after the frame has been drawn.</param>
    private static List<Rect2> Drawn(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return [.. drawn.Cast<object>().Select(each => (Rect2)each.GetType().GetProperty("To")!.GetValue(each)!)];
    }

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
