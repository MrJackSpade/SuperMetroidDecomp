using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Engine.World.Effects;
using Game.Effects;
using Game.Objects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// What a mod's look may draw in the game's place, where no mod has one: the game draws its own, and nothing is gathered, told
/// or made for a look that is not there.
/// </summary>
public sealed class NoModsLookChecks
{
    /// <summary>With no mod the game's own water shows, and the room has no pass.</summary>
    [Check]
    public void TheGamesWaterIsDrawnAndNoPassIsMadeForIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Run(2);
        play.Session.DrawLooks();
        Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());
        Expect.True(room.GetNode<RealWater>("WaterLook").Visible, "the game's water is drawn");
    }

    /// <summary>With no mod, neither the room of falling sand nor the one of quicksand has any bit, pen, pass or map made for a look.</summary>
    [Check]
    public void NothingIsMadeForTheGamesSand()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        foreach ((string scene, string entry) in new[] { ("rooms/maridia/east_sand_hall.room", "ToOasis"), ("rooms/maridia/botwoon_quicksand.room", "ToBelowBotwoonEnergyTankLeft") })
        {
            Room room = play.Enter(scene, entry);
            play.Run(30);
            play.Session.DrawLooks();
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookBits>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPen>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookTiles>().Count());
            Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<BackBufferCopy>().Count(copy => copy.ZIndex == RoomDepth.TilesInFront - 1));
        }
    }

    /// <summary>
    /// With no mod the tube bursts into shards shown by their own pictures, and the room has no pen and no pass.
    /// The one look told what happens is the game's own of the water, which hears of Samus's feet crossing its surface: with the
    /// lights off, and so that look not shown, none is told.
    /// </summary>
    [Check]
    public void TheGlassTubeBurstsInItsOwnShardsAndNothingIsMadeOrToldForALook()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        (Room room, GlassTube tube) = GlassTubeRuns.Cracked(play);
        play.Frames(GlassTubeRuns.Cracking + 3);
        Expect.True(tube.ShardVisuals.Any(), "it burst");
        Expect.True(tube.ShardVisuals.All(shard => shard.Modulate == Colors.White), "its shards show as ever");
        Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPen>().Count());
        Expect.Equal(0, room.FindChildren("*", "", recursive: true, owned: false).OfType<LookPass>().Count());

        // The game's own water is the one look of the room that is told anything, and is told only while it is shown.
        Expect.True(room.OwnLooks.OfType<IToldLook>().Single() is Engine.World.Effects.RealWater, "the game's own look of the water is told what happens");
        play.Set(display => display.Lights = false);
        Expect.False(room.TellsLooks, "no other look is told what happens");
    }
}
