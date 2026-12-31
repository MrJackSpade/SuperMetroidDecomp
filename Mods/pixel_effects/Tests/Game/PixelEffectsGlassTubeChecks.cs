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
}
