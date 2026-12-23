using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// A power bomb's blast drawn by the project's mod Explosions (<c>Mods/explosions</c>, #5267's power bomb made a look, #5311), in
/// the game's place by <c>draw_power_bomb_blast</c> and <c>load_power_bomb_in_depth</c>: the bomb pending, the room pinched in
/// toward it and bleached, with the values the pull request gives at named steps; with the mod off, the game's own oval and
/// explosion drawn in depth as before, nothing gathered for a look.
/// </summary>
public sealed class ExplosionsPowerBombChecks
{
    /// <summary>The look of the power bomb, by the name it is made under.</summary>
    private const string Look = "looks_power_bomb_look_json";

    /// <summary>
    /// With no mod, a power bomb twenty steps into its blast draws its own oval and the game's explosion in depth, and nothing of
    /// it is kept for a look.
    /// </summary>
    [Check]
    public void WithTheModOffAPowerBombIsTheGamesAndNothingIsKeptForALookOfItsBlast()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        (Room room, PowerBomb bomb) = Lay(play);
        RunTo(play, bomb, step: 20);
        Expect.True(room.FindChild(Look, recursive: true, owned: false) is null, "no look of the mod's");
        Expect.True(bomb.GetChildren().OfType<PowerBombInDepth>().Any(), "the game's explosion drawn in depth is made");
        Expect.True(DrawsOwnBlast(bomb), "the bomb draws its oval as before");
        Expect.Equal(0, DrawnInPlay(room).Count);
        Expect.True(typeof(PowerBomb).GetField("_drawnBlast", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(bomb) is null, "nothing is made of its blast for a look to draw");
    }

    /// <summary>
    /// With the mod on, neither the bomb's oval nor the game's explosion in depth is drawn, and at five steps of the blast from
    /// 0 to 80 the bleach's shader is given the pull request's bubble, white-out, flash and ripple, centred on the bomb and
    /// covering twice the view and 32 pixels each way.
    /// </summary>
    [Check]
    public void WithTheModOnTheBombsOvalAndTheGamesExplosionInDepthAreNotDrawnAndTheRoomIsBleachedAtThePullRequestsSteps()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        (Room room, PowerBomb bomb) = Lay(play);
        Expect.False(bomb.GetChildren().OfType<PowerBombInDepth>().Any(), "the game's explosion drawn in depth is not made");
        LookPen bleach = PenOf(room, "blast");
        (double x, double y) = (bomb.Position.X.ToNumber(), bomb.Position.Y.ToNumber());
        foreach ((int u, float bubble, float held, float reach, float core, float flash, float back, float waveAt, float wavePush) in new[]
        {
            (0, 6f, 1f, 0f, 4.5f, 1f, 0f, -1f, 10.8f),
            (10, 6f + 74f * (1 - MathF.Exp(-10 / 16f)), 1f, 0f, 6f, 0f, 0f, -1f, 6f * (1 - (10 - 32) / 40f)),
            (32, 0f, 0f, 70f, 0f, 0.4f, 0f, 80f, 6f),
            (40, 0f, 0f, 420f, 0f, 0f, 0f, 152f, 4.8f),
            (80, 0f, 0f, 420f, 0f, 0f, 0.3f, -1f, 6f * (1 - 48 / 40f)),
        })
        {
            RunTo(play, bomb, u);
            Expect.False(DrawsOwnBlast(bomb), $"at step {u} the bomb's oval is not drawn");
            Near(bubble, Value(bleach, "bubble"), $"the bubble at step {u}");
            Near(held, Value(bleach, "held"), $"the pinch held at step {u}");
            Near(reach, Value(bleach, "white_reach"), $"the white-out's reach at step {u}");
            Near(core, Value(bleach, "core"), $"the white-hot heart at step {u}");
            Near(flash, Value(bleach, "flash"), $"the flash at step {u}");
            Near(back, Value(bleach, "back"), $"the colours come back at step {u}");
            Near(waveAt, Value(bleach, "wave_at"), $"the ripple at step {u}");
            Near(wavePush, Value(bleach, "wave_push"), $"the ripple's push at step {u}");
            Expect.Equal(new Vector2((float)x, (float)y), (Vector2)((ShaderMaterial)bleach.Material).GetShaderParameter("middle"));
            PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
            Rect2 covered = Rects(bleach)[0];
            Near((float)x - (view.Width + 32), covered.Position.X, "the bleach's left");
            Near((float)y - (view.Height + 32), covered.Position.Y, "the bleach's top");
            Near((view.Width + 32) * 2, covered.Size.X, "the bleach's width");
            Near((view.Height + 32) * 2, covered.Size.Y, "the bleach's height");
        }
    }

    /// <summary>
    /// The bleach, the shards of broken tiles, the motes and the copy of the room the bleach reads all lie at the depth over the
    /// room, which is above its fog and the covers of hidden areas and below the X-Ray Scope's darkening.
    /// </summary>
    [Check]
    public void TheBleachItsPiecesAndItsMotesAreDrawnOverTheWholeRoomItsFogAndCoversAmongItAndUnderTheScopesDarkening()
    {
        int overRoom = LookDepths.Of(LookDepths.OverRoom);
        Expect.True(overRoom > RoomDepth.Fog && overRoom > RoomDepth.HiddenUnderRock && overRoom < RoomDepth.OverRoom,
            $"{overRoom} lies over the fog ({RoomDepth.Fog}) and the covers of hidden areas ({RoomDepth.HiddenUnderRock}), under the scope's darkening ({RoomDepth.OverRoom})");

        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        (Room room, PowerBomb bomb) = Lay(play);
        LookPen bleach = PenOf(room, "blast"), shards = PenOf(room, "shards");
        Expect.Equal(overRoom, bleach.ZIndex);
        Expect.Equal(overRoom, shards.ZIndex);
        Expect.True(bleach.GetParent().GetNodeOrNull<BackBufferCopy>("blastBeneath") is { } beneath && beneath.ZIndex == overRoom,
            "the room, its fog and covers among it, is copied for the bleach to read at its depth");
        Expect.Equal(RoomDepth.Overlay, PenOf(room, "pinch").ZIndex);

        RunTo(play, bomb, 80);
        Expect.True(room.FindChild("Bits_mote", recursive: true, owned: false) is LookBits { ZIndex: var motes } && motes == overRoom, "the motes rise over the whole room");
    }

    /// <summary>
    /// With 30 updates of its fuse left the bomb has its light and no pinch; with 10 left it has both, the pinch at a quarter of
    /// its strength and reaching 120 pixels.
    /// </summary>
    [Check]
    public void BeforeItGoesOffTheBombPendsLitAndThePinchPullsTheRoomInOverItsFusesLastTwentyUpdates()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        (Room room, PowerBomb bomb) = Lay(play);
        LookPen pinch = PenOf(room, "pinch");
        RunToFuse(play, bomb, 30);
        Expect.Equal(0, Rects(pinch).Count);
        Expect.Equal(1, LightsAskedOf(pinch));

        RunToFuse(play, bomb, 10);
        Expect.Equal(1, Rects(pinch).Count);
        Near(0.25f, Value(pinch, "strength"), "pulled a quarter in with ten updates of the fuse left");
        Near(120f, Value(pinch, "pinch_reach"), "out to 120 pixels");
        Expect.Equal(1, LightsAskedOf(pinch));
    }

    /// <summary>
    /// Told at step 40 that a tile in the view was broken by a power bomb and again by a bomb, the look draws only the first, as
    /// four quarters of its picture; by step 74 they are gone. The looks are told directly: no tile is broken in play.
    /// </summary>
    [Check]
    public void ATileThePowerBombsBlastBreaksWhileTheRoomIsBleachedFliesApartInFourPiecesOfItsPictureAndOneBrokenByAnythingElseDoesNot()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions"));
        (Room room, PowerBomb bomb) = Lay(play);
        RunTo(play, bomb, 40);
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        (int row, int column) = room.Terrain.AllTiles().First(tile => room.Terrain.PictureShownAt(tile.Row, tile.Column).Length > 0
            && tile.Column * 16 >= view.Left && tile.Row * 16 >= view.Top && tile.Column * 16 + 16 <= view.Right && tile.Row * 16 + 16 <= view.Bottom);
        string picture = room.Terrain.PictureShownAt(row, column);
        var block = new LookRect(column * 16, row * 16, 16, 16);
        room.Looks!.Tell(new LookSignal(LookSignals.BlockBroke, column * 16 + 8, row * 16 + 8, new BreakFacts([], block, picture, ["power_bomb"]), IsCue: false));
        room.Looks.Tell(new LookSignal(LookSignals.BlockBroke, column * 16 + 8, row * 16 + 8, new BreakFacts([], block, picture, ["bomb"]), IsCue: false));
        room.Looks.AfterUpdate(played: false);
        play.Session.DrawLooks();
        List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> pieces = Drawn(PenOf(room, "shards"));
        Expect.Equal(4, pieces.Count);
        Texture2D tile = play.Session.Content.LoadTexture(picture);
        Expect.True(pieces.All(piece => piece.Picture == tile), "each piece is of the tile's picture as it stood");
        Expect.Equal("0,0 8,0 0,8 8,8", string.Join(" ", pieces.Select(piece => $"{piece.From.Position.X},{piece.From.Position.Y}")));
        Expect.True(pieces.All(piece => piece.From.Size == new Vector2(8, 8) && piece.To.Size == new Vector2(8, 8)), "each piece a quarter of the tile");

        // Gone as the room's colours come back.
        RunTo(play, bomb, 74);
        Expect.Equal(0, Drawn(PenOf(room, "shards")).Count);
    }

    /// <summary>
    /// The look of the power bomb has the same three pens with the option on and off, and with it on also the two passes, the
    /// gas and the fire, that work the fire out.
    /// </summary>
    [Check]
    public void TheOptionFirePowerBombLaysTheFireOverTheBleach()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions")))
        {
            (Room room, _) = Lay(play);
            Node look = room.FindChild(Look, recursive: true, owned: false)!;
            Expect.Equal("pinch blast shards", string.Join(" ", look.GetChildren().OfType<LookPen>().Select(pen => pen.Name.ToString())));
            Expect.Equal(0, look.GetChildren().OfType<LookPass>().Count());
        }

        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb")))
        {
            (Room room, _) = Lay(play);
            Node look = room.FindChild(Look, recursive: true, owned: false)!;
            Expect.Equal("pinch blast shards", string.Join(" ", look.GetChildren().OfType<LookPen>().Select(pen => pen.Name.ToString())));
            Expect.Equal("gas fire", string.Join(" ", look.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));
        }
    }

    /// <summary>
    /// With the option on, the room is pinched and the bomb gathers itself over the fuse's end with the pull request's values;
    /// at the blast's first step the gas is given its first two steps and the bits are thrown; and the gas is drawn 19 rounds on
    /// each of the next four updates, the fire then as hot as the pull request has it.
    /// </summary>
    [Check]
    public void WithFirePowerBombTheRoomIsPinchedTheBombGathersAndItsFireIsWorkedOutByItsGas19RoundsAnUpdateWithThePullRequestsValues()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb"));
        (Room room, PowerBomb bomb) = Lay(play);
        Expect.False(bomb.GetChildren().OfType<PowerBombInDepth>().Any(), "the game's explosion drawn in depth is not made");
        LookPen pinch = PenOf(room, "pinch"), fire = PenOf(room, "blast");
        LookPass gas = PassOf(room, "gas");
        (double x, double y) = (bomb.Position.X.ToNumber(), bomb.Position.Y.ToNumber());

        // Pinched over the fuse's last 56 updates, until it gathers itself over its last 16.
        RunToFuse(play, bomb, 30);
        Expect.Equal(1, Rects(pinch).Count);
        Near(2.5f * Tightening(30), Value(pinch, "strength"), "the pinch with 30 updates of the fuse left");
        Near(130f, Value(pinch, "pinch_reach"), "out to 130 pixels");
        Near(0.4f, Value(pinch, "pinch_hollow"), "eased in over its inner share");
        Near(0.9f, Value(pinch, "glow"), "its violet heart");
        Near(0f, Value(pinch, "gathering"), "the pinch, not the gathering");
        RunToFuse(play, bomb, 10);
        Expect.Equal(1, Rects(pinch).Count);
        Near(1f, Value(pinch, "gathering"), "the gathering, not the pinch");
        Near(0.5f, Value(pinch, "k"), "half gathered with 10 updates of the fuse left");
        Near(2.5f * Tightening(10), Value(pinch, "warp"), "the room pinched as it gathers");
        Near(2 + 7 * MathF.Pow(0.2f / 0.7f, 1.6f), ((Vector2)((ShaderMaterial)pinch.Material).GetShaderParameter("radii")).X, "its ball of energy");

        // Its fire: the gas told to take its first step on the update after the blast's first, and its second on the fourth.
        RunTo(play, bomb, 0);
        Rect2 covered = Rects(fire)[0];
        Near((float)x - 256, covered.Position.X, "the fire's left");
        Near((float)y - 224, covered.Position.Y, "the fire's top");
        Expect.Equal(new Vector2(512, 448), covered.Size);
        Near(1f, Value(gas, "active"), "the gas burns");
        Expect.Equal(new Vector4(0, 1, 18, 0), Told(gas, "step_a"));
        Vector4 second = Told(gas, "step_b");
        Expect.Equal(new Vector3(1, 4, 18), new Vector3(second.X, second.Y, second.W));
        Near(18 + 18 * (1 - MathF.Exp(-1 / 1.5f)), second.Z, "the second step's front");
        Expect.Equal(40, BitsOf(room, "chunk"));
        Expect.Equal(50, BitsOf(room, "drift"));

        // Each update the gas is drawn 19 rounds; by the fourth it has shown two steps, and the fire is as hot as the pull
        // request's after them.
        for (int step = 1; step <= 4; step++)
        {
            ResetPictures(room);
            RunTo(play, bomb, step);
            Expect.Equal(19, gas.GetChildren().OfType<SubViewport>().Count(picture => picture.RenderTargetUpdateMode == SubViewport.UpdateMode.Once));
        }

        Vector4 next = Told(gas, "step_a");
        Expect.Equal(new Vector2(2, 6), new Vector2(next.X, next.Y));
        Near(0.32935268f, Value(fire, "heat"), "the heat after the second step");
        Near(1f, Value(fire, "fade"), "not yet fading");
        Expect.Equal(1, LightsAskedOf(fire));
    }

    /// <summary>Enters the long hall and has her lay a power bomb where she stands; answers the room and the bomb.</summary>
    /// <param name="play">A game just begun, with the mod on or off; her equipment is granted here.</param>
    private static (Room Room, PowerBomb Bomb) Lay(ModPlaying play)
    {
        Room room = play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        play.Run(2);
        var samus = (Samus)play.Session.Player;
        PowerBomb bomb = Game.Tests.Glitches.Captures.LayPowerBomb(samus, samus.Position);
        play.Session.DrawLooks();
        return (room, bomb);
    }

    /// <summary>Plays, a frame drawn each update, until the bomb's blast shows <paramref name="step"/>.</summary>
    /// <param name="play">The game being played.</param>
    /// <param name="bomb">The bomb laid, its blast not yet past the step.</param>
    /// <param name="step">The step of the blast to stop at, from nought as it goes off; the check fails if it is not reached in 300 updates.</param>
    private static void RunTo(ModPlaying play, PowerBomb bomb, int step)
    {
        for (int update = 0; bomb.BlastShown != step; update++)
        {
            Expect.True(update < 300, $"the blast comes to its step {step}");
            Step(play);
        }
    }

    /// <summary>Plays, a frame drawn each update, until the bomb has <paramref name="left"/> updates of its fuse left.</summary>
    /// <param name="play">The game being played.</param>
    /// <param name="bomb">The bomb laid, with more of its fuse left than asked for.</param>
    /// <param name="left">How many updates of the fuse are to be left; the check fails if that is not reached in 300 updates.</param>
    private static void RunToFuse(ModPlaying play, PowerBomb bomb, int left)
    {
        for (int update = 0; bomb.FuseLeft != left; update++)
        {
            Expect.True(update < 300, $"the fuse comes to {left} left");
            Step(play);
        }
    }

    /// <summary>Plays one update with no input and draws a frame, failing the check where a look has stopped play.</summary>
    /// <param name="play">The game being played.</param>
    private static void Step(ModPlaying play)
    {
        play.Session.Step(Engine.Input.GameInput.None);
        play.Session.DrawLooks();
        Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play does not stop at a failure of the look");
    }

    /// <summary>How tight the fire's pinch is, of its most, with <paramref name="fuseLeft"/> of the fuse left, as the pull request works it out.</summary>
    /// <param name="fuseLeft">How many updates of the fuse are left: nothing at 56 or more, the most at 4 or fewer.</param>
    private static float Tightening(int fuseLeft)
    {
        float x = Math.Clamp(1 - (float)(fuseLeft - 4) / (56 - 4), 0, 1);
        return 0.6f * x + 0.4f * MathF.Pow(x, 4);
    }

    /// <summary>Has every picture of a pass found afresh to be drawn, so that those drawn in the next frame can be counted.</summary>
    /// <param name="room">The room whose passes' pictures, anywhere below it, are set not to be drawn until asked for again.</param>
    private static void ResetPictures(Room room)
    {
        foreach (SubViewport picture in room.FindChildren("Picture*", "SubViewport", recursive: true, owned: false).Cast<SubViewport>())
            picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }

    /// <summary>The pass of the look of the power bomb named <paramref name="name"/>.</summary>
    /// <param name="room">A room entered with the mod on; the check fails where it has no look of the power bomb.</param>
    /// <param name="name">The pass's name in the look, <c>gas</c> or <c>fire</c>.</param>
    private static LookPass PassOf(Room room, string name) =>
        (room.FindChild(Look, recursive: true, owned: false) ?? throw new CheckFailedException("the mod's look of the power bomb is shown")).GetNode<LookPass>(name);

    /// <summary>The value the shaders of <paramref name="pass"/> were last given as <paramref name="name"/>.</summary>
    /// <param name="pass">The pass; its first picture's shader is read, as standing for them all.</param>
    /// <param name="name">The name the shader knows the value by.</param>
    private static Variant Given(LookPass pass, string name) =>
        ((ShaderMaterial)pass.GetChild<SubViewport>(0).GetNode<ColorRect>("Cells").Material).GetShaderParameter(name);

    /// <summary>A single number a pass's shaders were last given.</summary>
    /// <param name="pass">The pass whose shader is read.</param>
    /// <param name="name">The name the shader knows the number by.</param>
    private static float Value(LookPass pass, string name) => (float)Given(pass, name);

    /// <summary>Four numbers a pass's shaders were last given as one value, as each step of the gas is.</summary>
    /// <param name="pass">The pass whose shader is read.</param>
    /// <param name="name">The name the shader knows the value by.</param>
    private static Vector4 Told(LookPass pass, string name) => (Vector4)Given(pass, name);

    /// <summary>How many bits of the kind <paramref name="kind"/> the look has thrown in <paramref name="room"/>.</summary>
    /// <param name="room">The room whose looks throw them.</param>
    /// <param name="kind">The bits' name in the look, such as <c>chunk</c>; one never thrown counts nought.</param>
    private static int BitsOf(Room room, string kind) =>
        room.FindChild("Bits_" + kind, recursive: true, owned: false) is LookBits bits
            ? ((System.Collections.ICollection)typeof(LookBits).GetField("_bits", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(bits)!).Count
            : 0;

    /// <summary>Fails where <paramref name="actual"/> is not <paramref name="expected"/>, as near as a shader's value is given.</summary>
    /// <param name="expected">The number the pull request gives.</param>
    /// <param name="actual">The number found, which may be off by less than a thousandth.</param>
    /// <param name="what">What the number is of, which a failure's message begins with.</param>
    private static void Near(float expected, float actual, string what) =>
        Expect.True(Math.Abs(expected - actual) < 1e-3f, $"{what}: {actual}, not {expected}");

    /// <summary>Whether the bomb draws its blast's own oval, not left to a look drawn in its place.</summary>
    /// <param name="bomb">The bomb laid, whose own record of it is read.</param>
    private static bool DrawsOwnBlast(PowerBomb bomb) =>
        (bool)typeof(PowerBomb).GetField("_drawsOwnBlast", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(bomb)!;

    /// <summary>The things made in play the room's looks keep to draw in their place.</summary>
    /// <param name="room">The room whose host of looks is read; it must have one.</param>
    private static System.Collections.ICollection DrawnInPlay(Room room) =>
        (System.Collections.ICollection)typeof(LookHost).GetField("_drawnInPlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(room.Looks)!;

    /// <summary>The pen of the look of the power bomb named <paramref name="name"/>.</summary>
    /// <param name="room">A room entered with the mod on; the check fails where it has no look of the power bomb.</param>
    /// <param name="name">The pen's name in the look: <c>pinch</c>, <c>blast</c> or <c>shards</c>.</param>
    private static LookPen PenOf(Room room, string name) =>
        (room.FindChild(Look, recursive: true, owned: false) ?? throw new CheckFailedException("the mod's look of the power bomb is shown")).GetNode<LookPen>(name);

    /// <summary>The value its shader was last given as <paramref name="name"/>.</summary>
    /// <param name="pen">A pen that draws with a shader.</param>
    /// <param name="name">The name the shader knows the number by.</param>
    private static float Value(LookPen pen, string name) => (float)((ShaderMaterial)pen.Material).GetShaderParameter(name);

    /// <summary>How many lights <paramref name="pen"/> was asked for in the frame drawn last.</summary>
    /// <param name="pen">The pen; one that has never been asked for a light counts nought.</param>
    private static int LightsAskedOf(LookPen pen)
    {
        object? lights = typeof(LookPen).GetField("_lights", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen);
        return lights is null ? 0 : (int)typeof(LookLights).GetField("_asked", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(lights)!;
    }

    /// <summary>The rectangles <paramref name="pen"/> has had drawn with it this frame, in order.</summary>
    /// <param name="pen">The pen, of this look or another's; pictures it has drawn are left out.</param>
    internal static List<Rect2> Rects(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return [.. drawn.Cast<object>().Where(each => each.GetType().GetProperty("Rect") is not null).Select(each => (Rect2)each.GetType().GetProperty("Rect")!.GetValue(each)!)];
    }

    /// <summary>The pictures <paramref name="pen"/> has had drawn with it this frame: each picture, where it is drawn, the part of it drawn and its tint.</summary>
    /// <param name="pen">The pen; plain rectangles it has drawn are left out.</param>
    private static List<(Texture2D Picture, Rect2 To, Rect2 From, Color Tint)> Drawn(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return [.. drawn.Cast<object>().Where(each => each.GetType().GetProperty("Picture") is not null).Select(each => ((Texture2D)each.GetType().GetProperty("Picture")!.GetValue(each)!,
            (Rect2)each.GetType().GetProperty("To")!.GetValue(each)!, (Rect2)each.GetType().GetProperty("From")!.GetValue(each)!, (Color)each.GetType().GetProperty("Tint")!.GetValue(each)!))];
    }
}
