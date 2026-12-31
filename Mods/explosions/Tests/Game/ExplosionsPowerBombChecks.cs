using Engine.Looks;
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
}
