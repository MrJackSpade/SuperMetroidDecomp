using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Mods.Explosions;

/// <summary>
/// A power bomb's blast drawn by the project's mod Explosions (<c>Mods/explosions</c>, #5267's power bomb made a look, #5311), in
/// the game's place by <c>draw_power_bomb_blast</c> and <c>load_power_bomb_in_depth</c>: the bomb pending, the room pinched in
/// toward it and bleached, with the values the pull request gives at named steps.
/// </summary>
public sealed class ExplosionsPowerBombChecks
{
    /// <summary>The look of the power bomb, by the name it is made under.</summary>
    private const string Look = "looks/power_bomb/look.json";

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
        LookPen bleach = play.Look(Look).Pen("blast");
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
            play.FramesToBlast(bomb, u);
            Expect.False(DrawsOwnBlast(bomb), $"at step {u} the bomb's oval is not drawn");
            Near(bubble, (float)bleach.Given("bubble"), $"the bubble at step {u}");
            Near(held, (float)bleach.Given("held"), $"the pinch held at step {u}");
            Near(reach, (float)bleach.Given("white_reach"), $"the white-out's reach at step {u}");
            Near(core, (float)bleach.Given("core"), $"the white-hot heart at step {u}");
            Near(flash, (float)bleach.Given("flash"), $"the flash at step {u}");
            Near(back, (float)bleach.Given("back"), $"the colours come back at step {u}");
            Near(waveAt, (float)bleach.Given("wave_at"), $"the ripple at step {u}");
            Near(wavePush, (float)bleach.Given("wave_push"), $"the ripple's push at step {u}");
            Expect.Equal(new Vector2((float)x, (float)y), (Vector2)((ShaderMaterial)bleach.Material).GetShaderParameter("middle"));
            PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
            Rect2 covered = bleach.Drawn()[0].To;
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
        LookPen bleach = play.Look(Look).Pen("blast"), shards = play.Look(Look).Pen("shards");
        Expect.Equal(overRoom, bleach.ZIndex);
        Expect.Equal(overRoom, shards.ZIndex);
        Expect.True(bleach.GetParent().GetNodeOrNull<BackBufferCopy>("blastBeneath") is { } beneath && beneath.ZIndex == overRoom,
            "the room, its fog and covers among it, is copied for the bleach to read at its depth");
        Expect.Equal(RoomDepth.Overlay, play.Look(Look).Pen("pinch").ZIndex);

        play.FramesToBlast(bomb, 80);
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
        LookPen pinch = play.Look(Look).Pen("pinch");
        RunToFuse(play, bomb, 30);
        Expect.Equal(0, pinch.Drawn().Count);
        Expect.Equal(1, pinch.LightsAsked());

        RunToFuse(play, bomb, 10);
        Expect.Equal(1, pinch.Drawn().Count);
        Near(0.25f, (float)pinch.Given("strength"), "pulled a quarter in with ten updates of the fuse left");
        Near(120f, (float)pinch.Given("pinch_reach"), "out to 120 pixels");
        Expect.Equal(1, pinch.LightsAsked());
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
        play.FramesToBlast(bomb, 40);
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        (int row, int column) = room.Terrain.AllTiles().First(tile => room.Terrain.PictureShownAt(tile.Row, tile.Column).Length > 0
            && tile.Column * 16 >= view.Left && tile.Row * 16 >= view.Top && tile.Column * 16 + 16 <= view.Right && tile.Row * 16 + 16 <= view.Bottom);
        string picture = room.Terrain.PictureShownAt(row, column);
        var block = new LookRect(column * 16, row * 16, 16, 16);
        room.Looks!.Tell(new LookSignal(LookSignals.BlockBroke, column * 16 + 8, row * 16 + 8, new BreakFacts([], block, picture, ["power_bomb"]), IsCue: false));
        room.Looks.Tell(new LookSignal(LookSignals.BlockBroke, column * 16 + 8, row * 16 + 8, new BreakFacts([], block, picture, ["bomb"]), IsCue: false));
        room.Looks.AfterUpdate(played: false);
        play.Session.DrawLooks();
        IReadOnlyList<DrawnByPen> pieces = play.Look(Look).Pen("shards").Drawn();
        Expect.Equal(4, pieces.Count);
        Texture2D tile = play.Session.Content.LoadTexture(picture);
        Expect.True(pieces.All(piece => piece.Picture == tile), "each piece is of the tile's picture as it stood");
        Expect.Equal("0,0 8,0 0,8 8,8", string.Join(" ", pieces.Select(piece => $"{piece.From.Position.X},{piece.From.Position.Y}")));
        Expect.True(pieces.All(piece => piece.From.Size == new Vector2(8, 8) && piece.To.Size == new Vector2(8, 8)), "each piece a quarter of the tile");

        // Gone as the room's colours come back.
        play.FramesToBlast(bomb, 74);
        Expect.Equal(0, play.Look(Look).Pen("shards").Drawn().Count);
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
            Node look = ShownLook.In(room, Look).Node;
            Expect.Equal("pinch blast shards", string.Join(" ", look.GetChildren().OfType<LookPen>().Select(pen => pen.Name.ToString())));
            Expect.Equal(0, look.GetChildren().OfType<LookPass>().Count());
        }

        using (var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb")))
        {
            (Room room, _) = Lay(play);
            Node look = ShownLook.In(room, Look).Node;
            Expect.Equal("pinch blast shards", string.Join(" ", look.GetChildren().OfType<LookPen>().Select(pen => pen.Name.ToString())));
            Expect.Equal("gas fire", string.Join(" ", look.GetChildren().OfType<LookPass>().Select(pass => pass.Name.ToString())));
        }
    }

    /// <summary>
    /// With the option on, the room is pinched and the bomb gathers itself over the fuse's end with the pull request's values;
    /// at the blast's first step the gas is given its first two steps and the bits are thrown; and the gas is drawn six rounds on
    /// each of the next four updates, the fire then as hot as the pull request has it.
    /// </summary>
    [Check]
    public void WithFirePowerBombTheRoomIsPinchedTheBombGathersAndItsFireIsWorkedOutByItsGasSixRoundsAnUpdateWithThePullRequestsValues()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb"));
        (Room room, PowerBomb bomb) = Lay(play);
        Expect.False(bomb.GetChildren().OfType<PowerBombInDepth>().Any(), "the game's explosion drawn in depth is not made");
        LookPen pinch = play.Look(Look).Pen("pinch"), fire = play.Look(Look).Pen("blast");
        LookPass gas = play.Look(Look).Pass("gas");
        (double x, double y) = (bomb.Position.X.ToNumber(), bomb.Position.Y.ToNumber());

        // No fire burns: its passes rest, never drawn, their pictures made as the room was entered: one for each round and one more.
        Expect.Equal(0, gas.PicturesDrawn() + play.Look(Look).Pass("fire").PicturesDrawn());
        Expect.Equal(7, gas.GetChildCount());

        // Pinched over the fuse's last 56 updates, until it gathers itself over its last 16.
        RunToFuse(play, bomb, 30);
        Expect.Equal(1, pinch.Drawn().Count);
        Near(2.5f * Tightening(30), (float)pinch.Given("strength"), "the pinch with 30 updates of the fuse left");
        Near(130f, (float)pinch.Given("pinch_reach"), "out to 130 pixels");
        Near(0.4f, (float)pinch.Given("pinch_hollow"), "eased in over its inner share");
        Near(0.9f, (float)pinch.Given("glow"), "its violet heart");
        Near(0f, (float)pinch.Given("gathering"), "the pinch, not the gathering");
        RunToFuse(play, bomb, 10);
        Expect.Equal(1, pinch.Drawn().Count);
        Near(1f, (float)pinch.Given("gathering"), "the gathering, not the pinch");
        Near(0.5f, (float)pinch.Given("k"), "half gathered with 10 updates of the fuse left");
        Near(2.5f * Tightening(10), (float)pinch.Given("warp"), "the room pinched as it gathers");
        Near(2 + 7 * MathF.Pow(0.2f / 0.7f, 1.6f), ((Vector2)((ShaderMaterial)pinch.Material).GetShaderParameter("radii")).X, "its ball of energy");

        // Its fire: the gas told to take its first step on the update after the blast's first, and its second on the fourth.
        play.FramesToBlast(bomb, 0);
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        Rect2 covered = fire.Drawn()[0].To;
        Expect.Equal(new Rect2(view.Left - 32, view.Top - 32, view.Width + 64, view.Height + 64), covered);
        Near(1f, (float)gas.Given("active"), "the gas burns");
        Expect.Equal(new Vector4(0, 1, 18, 0), (Vector4)gas.Given("step_a"));
        Vector4 second = (Vector4)gas.Given("step_b");
        Expect.Equal(new Vector3(1, 4, 18), new Vector3(second.X, second.Y, second.W));
        Near(18 + 18 * (1 - MathF.Exp(-1 / 1.5f)), second.Z, "the second step's front");
        Expect.Equal(40, play.Bits("chunk").Count);
        Expect.Equal(50, play.Bits("drift").Count);

        // Each update the gas is drawn six rounds; by the fourth it has shown two steps, and the fire is as hot as the pull
        // request's after them.
        for (int step = 1; step <= 4; step++)
        {
            play.Look(Look).ForgetPictures();
            play.FramesToBlast(bomb, step);
            Expect.Equal(6, gas.GetChildren().OfType<SubViewport>().Count(picture => picture.RenderTargetUpdateMode == SubViewport.UpdateMode.Once));
        }

        Vector4 next = (Vector4)gas.Given("step_a");
        Expect.Equal(new Vector2(2, 6), new Vector2(next.X, next.Y));
        Expect.Equal(7, gas.GetChildCount());
        Near(0.32935268f, (float)fire.Given("heat"), "the heat after the second step");
        Near(1f, (float)fire.Given("fade"), "not yet fading");
        Expect.Equal(1, fire.LightsAsked());

        // Burnt out, its passes rest again.
        for (int update = 0; update < 600 && fire.Drawn().Count > 0; update++)
            play.Frames(1);
        Expect.Equal(0, fire.Drawn().Count);
        play.Frames(1);
        play.Look(Look).ForgetPictures();
        play.Frames(1);
        Expect.Equal(0, gas.PicturesDrawn() + play.Look(Look).Pass("fire").PicturesDrawn());
    }

    /// <summary>
    /// A room whose first frame catches up on eight updates makes no picture of the fire's passes beyond those made as it was
    /// entered, and draws none; and a fire that falls behind, eight updates a frame, takes its gas's steps in turn, each two
    /// updates or more after the one before, as its rounds need.
    /// </summary>
    [Check]
    public void AFrameThatCatchesUpMakesNoPicturesWhileNoFireBurnsAndItsGasTakesNoTwoStepsLessThanTwoUpdatesApart()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb"));
        play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        play.GiveAllEquipment();
        play.Run(8);
        play.DrawFrame();
        LookPass gas = play.Look(Look).Pass("gas");
        Expect.Equal(7, gas.GetChildCount());
        Expect.Equal(0, gas.PicturesDrawn());

        PowerBomb bomb = play.LayPowerBomb();
        play.FramesToBlast(bomb, 0);
        Expect.Equal(new Vector2(0, 1), Two((Vector4)gas.Given("step_a")));
        for (int frame = 1; frame <= 6; frame++)
        {
            play.Run(8);
            play.DrawFrame();
            Vector4 first = (Vector4)gas.Given("step_a"), second = (Vector4)gas.Given("step_b");
            float seen = (float)gas.Given("age_seen"), taken = (float)gas.Given("taken");
            Expect.Equal(frame * 2f - 1, first.X);
            Expect.Equal(first.X + 1, second.X);
            Expect.True(first.Y >= taken + 2 && second.Y >= first.Y + 2, $"steps shown on {first.Y} and {second.Y}, after {taken}");
            Expect.True(first.Y > seen - 7 && second.Y <= seen + 1, $"both are taken in the frame's eight updates, up to the one after {seen}");
        }

        static Vector2 Two(Vector4 step) => new(step.X, step.Y);
    }

    /// <summary>
    /// A bomb lying by one side of a wide view has the room darkened as it gathers, and its smoke drawn, over all the view: both
    /// pens cover it, and the gas is stretched to reach its far side, farther off than the gas's own 256 pixels.
    /// </summary>
    [Check]
    public void ABombAtOneSideOfAWideViewDarkensAndFillsAllOfTheViewWithItsSmoke()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb"));
        play.Session.Shown.Resize(new Vector2I(426, 240));
        (_, PowerBomb bomb) = Lay(play);
        float x = (float)bomb.Position.X.ToNumber(), y = (float)bomb.Position.Y.ToNumber();
        RunToFuse(play, bomb, 10);
        CoversTheView(play.Look(Look).Pen("pinch"), "the darkening");

        play.FramesToBlast(bomb, 0);
        LookPen fire = play.Look(Look).Pen("blast");
        CoversTheView(fire, "the fire");
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        float across = Math.Max(x - view.Left, view.Right - x), down = Math.Max(y - view.Top, view.Bottom - y);
        Expect.True(across > 256, $"the view's far side is {across} pixels off, past the gas's own reach");
        var far = (Vector2)((ShaderMaterial)fire.Material).GetShaderParameter("far");
        Near(across, far.X, "how far across the gas is stretched");
        Near(Math.Max(224, down), far.Y, "how far down the gas is stretched");

        void CoversTheView(LookPen pen, string what)
        {
            PixelRect seen = play.Session.Shown.RectOf(play.Session.Camera);
            Rect2 covered = pen.Drawn()[0].To;
            Expect.True(covered.Encloses(new Rect2(seen.Left, seen.Top, seen.Width, seen.Height)), $"{what} covers {covered}, not all of the view {seen}");
        }
    }

    /// <summary>
    /// A frame so slow that it passes over all of the bomb's gathering shows its blast with the fire's passes only then woken, not
    /// drawn: it takes none of the gas's steps, and the next frame draws the gas and takes the first.
    /// </summary>
    [Check]
    public void AFrameThatPassesOverTheBombsGatheringLosesNoneOfItsFiresSteps()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("explosions", "fire_power_bomb"));
        (_, PowerBomb bomb) = Lay(play);
        LookPass gas = play.Look(Look).Pass("gas");
        RunToFuse(play, bomb, 20);
        for (int update = 0; bomb.BlastShown < 1; update++)
        {
            Expect.True(update < 100, "the blast shows");
            play.Run(1);
        }

        play.DrawFrame();
        Expect.Equal(0, gas.PicturesDrawn());

        play.Frames(1);
        Expect.True(gas.PicturesDrawn() > 0, "the gas is drawn from the next frame");
        Expect.Equal(0f, ((Vector4)gas.Given("step_a")).X);
        Expect.Equal(-100f, (float)gas.Given("taken"));
    }

    /// <summary>How tight the fire's pinch is, of its most, with <paramref name="fuseLeft"/> of the fuse left, as the pull request works it out.</summary>
    /// <param name="fuseLeft">How many updates of the fuse are left: nothing at 56 or more, the most at 4 or fewer.</param>
    private static float Tightening(int fuseLeft)
    {
        float x = Math.Clamp(1 - (float)(fuseLeft - 4) / (56 - 4), 0, 1);
        return 0.6f * x + 0.4f * MathF.Pow(x, 4);
    }

    /// <summary>Fails where <paramref name="actual"/> is not <paramref name="expected"/>, as near as a shader's value is given.</summary>
    /// <param name="expected">The number the pull request gives.</param>
    /// <param name="actual">The number found, which may be off by less than a thousandth.</param>
    /// <param name="what">What the number is of, which a failure's message begins with.</param>
    private static void Near(float expected, float actual, string what) =>
        Expect.True(Math.Abs(expected - actual) < 1e-3f, $"{what}: {actual}, not {expected}");

    /// <summary>Enters the long hall and has her lay a power bomb where she stands; answers the room and the bomb.</summary>
    /// <param name="play">A game just begun, with the mod on or off; her equipment is granted here.</param>
    private static (Room Room, PowerBomb Bomb) Lay(ModPlaying play)
    {
        Room room = play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        play.GiveAllEquipment();
        play.Run(2);
        PowerBomb bomb = play.LayPowerBomb();
        play.DrawFrame();
        return (room, bomb);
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
            play.Frames(1);
        }
    }

    /// <summary>Whether the bomb draws its blast's own oval, not left to a look drawn in its place.</summary>
    /// <param name="bomb">The bomb laid, whose own record of it is read.</param>
    private static bool DrawsOwnBlast(PowerBomb bomb) =>
        LookReading.Read<bool>(bomb, "_drawsOwnBlast");
}
