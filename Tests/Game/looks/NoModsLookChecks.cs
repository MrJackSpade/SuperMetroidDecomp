using Engine.Actors;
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
    /// <summary>
    /// With no mod, a missile's burst is drawn by the game in depth with its picture clear, and by its picture alone with the 3D
    /// effects off.
    /// </summary>
    [Check]
    public void ABlastIsDrawnInDepthOrByItsPictureWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Effect burst = play.PlaceEffect("samus/shots/missile_burst.json", play.AboveSamus());
        play.Session.DrawLooks();
        Expect.Equal(0f, BeamShooting.PictureOf(burst).Modulate.A);
        Expect.Equal(1, BeamShooting.BlastsInDepth(play));

        play.ShowIn3D(false);
        Expect.Equal(Colors.White, BeamShooting.PictureOf(burst).Modulate);
        Expect.Equal(0, BeamShooting.BlastsInDepth(play));
    }

    /// <summary>
    /// With no mod, a sidehopper's death is the game's blast in depth, or its remains' own picture with the 3D effects off, and
    /// the room's looks are told nothing and keep nothing of it.
    /// </summary>
    [Check]
    public void AnEnemysDeathIsTheGamesAndNothingIsGatheredForIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        LookHost looks = room.Looks ?? throw new CheckFailedException("the room has its looks");
        var heard = LookReading.Read<System.Collections.ICollection>(looks, "_heard");
        var drawnInPlay = LookReading.Read<System.Collections.ICollection>(looks, "_drawnInPlay");
        KilledEnemy died = KilledEnemy.By(play, "enemies/sidehopper.json", told: false);
        Expect.Equal(0, heard.Count);
        Expect.Equal(0, drawnInPlay.Count);
        Expect.True(LookReading.Read<object?>(died.Remains, "_seen") is null, "nothing of the remains is made for a look");
        play.Frames(1);
        Expect.Equal(0, drawnInPlay.Count);
        Expect.Equal(1, BeamShooting.BlastsInDepth(play));
        Expect.Equal(0f, died.Visual.Modulate.A);
        play.ShowIn3D(false);
        Expect.Equal(Colors.White, died.Visual.Modulate);
    }

    /// <summary>
    /// With no mod, over the 60 updates in which a killed sidehopper leaves its drop, the room's looks keep no record of whose
    /// remains they are, are told nothing, and nothing of the drop is made for a look.
    /// </summary>
    [Check]
    public void NothingIsKeptOfTheRemainsAnEnemyLeftOrToldOfTheDropTheyLeave()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        LookHost looks = room.Looks ?? throw new CheckFailedException("the room has its looks");
        var heard = LookReading.Read<System.Collections.ICollection>(looks, "_heard");
        System.Reflection.FieldInfo remainsOf = typeof(LookHost).GetField("_remainsOf", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        System.Reflection.FieldInfo seenOf = typeof(Pickup).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        KilledEnemy.By(play, "enemies/sidehopper.json", told: false, dropsMissiles: true);
        for (int update = 0; update < 60; update++)
        {
            Expect.True(remainsOf.GetValue(looks) is null, "no map is kept of which remains came from which enemy");
            Expect.Equal(0, heard.Count);
            foreach (Pickup each in room.GetChildren().OfType<Pickup>())
                Expect.True(seenOf.GetValue(each) is null, "nothing of the drop is made for a look");
            play.Frames(1);
        }

        Expect.Equal(1, room.GetChildren().OfType<Pickup>().Count());
    }

    /// <summary>
    /// With no mod and the 3D effects off, a drop shows its own picture on every update until its time runs out, and the room's
    /// looks are told nothing and nothing of the drop is made for one.
    /// </summary>
    [Check]
    public void ADropIsTheGamesAndNothingIsGatheredForIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        play.ShowIn3D(false);
        play.Session.Player.Inventory.SetCapacity("missiles", 10);
        Pickup drop = play.PlacePickup("pickups/missile.json", play.AboveSamus());
        LookHost looks = room.Looks ?? throw new CheckFailedException("the room has its looks");
        var heard = LookReading.Read<System.Collections.ICollection>(looks, "_heard");
        var drawnInPlay = LookReading.Read<System.Collections.ICollection>(looks, "_drawnInPlay");
        System.Reflection.FieldInfo seenOf = typeof(Pickup).GetField("_seen", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        Expect.Equal(0, drawnInPlay.Count);
        while (GodotObject.IsInstanceValid(drop))
        {
            Expect.Equal(Colors.White, BeamShooting.PictureOf(drop).Modulate);
            Expect.True(seenOf.GetValue(drop) is null, "nothing of the drop is made for a look");
            play.Frames(1);
            Expect.Equal(0, heard.Count);
        }
    }

    /// <summary>
    /// With no mod, a power bomb twenty steps into its blast draws its own oval and the game's explosion in depth, and nothing of
    /// it is kept for a look.
    /// </summary>
    [Check]
    public void APowerBombIsTheGamesAndNothingIsKeptForALookOfItsBlast()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        play.GiveAllEquipment();
        play.Run(2);
        PowerBomb bomb = play.LayPowerBomb();
        play.FramesToBlast(bomb, step: 20);
        Expect.True(bomb.GetChildren().OfType<PowerBombInDepth>().Any(), "the game's explosion drawn in depth is made");
        Expect.True(LookReading.Read<bool>(bomb, "_drawsOwnBlast"), "the bomb draws its oval as before");
        Expect.Equal(0, LookReading.Read<System.Collections.ICollection>(room.Looks!, "_drawnInPlay").Count);
        Expect.True(LookReading.Read<object?>(bomb, "_drawnBlast") is null, "nothing is made of its blast for a look to draw");
    }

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
