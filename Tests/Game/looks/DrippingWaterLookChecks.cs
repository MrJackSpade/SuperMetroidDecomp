using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own dripping water, a look of the game's own in the one look system (#5311): what it draws with no mod on, and
/// how a mod's look takes its place by name, or has it made under its own.
/// </summary>
public sealed class DrippingWaterLookChecks
{
    /// <summary>The one room that drips.</summary>
    private const string Room = "rooms/brinstar/warehouse_entrance.room";

    /// <summary>The door she comes into it by.</summary>
    private const string Entry = "ToEastTunnel";

    /// <summary>With no mod on, the game's drips are shown, in the place among the room's things its file gives them, and with the 3D effects off the cartridge's drip blocks are drawn instead.</summary>
    [Check]
    public void WithNoModTheWaterDripsWhereTheRoomPlacesItAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var drips = room.GetNode<DrippingWater>("DrippingWater");
        Expect.True(drips.IsShown && drips.Visible, "the water drips");

        // Where the room's file gives it among its things: after the arrivals' triggers, before the backdrop.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Arriving2" or "DrippingWater" or "Backdrop"));
        Expect.Equal("Arriving2 DrippingWater Backdrop", order);

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(drips.IsShown, "with the 3D effects off, no water drips");
        Expect.True(drips.Visible, "and the cartridge's drip blocks are drawn in its place");
    }

    /// <summary>Over sixty frames in which nothing of the settings or the room changes, the drips' node is not once hidden or shown anew, and is shown still.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheDrippingWaterIsNeverShownOrHidden()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var drips = room.GetNode<DrippingWater>("DrippingWater");
        int changes = 0;
        void Changed() => changes++;
        drips.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        drips.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(drips.IsShown && drips.Visible, "the water drips, as on the first frame");
    }

    /// <summary>
    /// Each update moves the water and no frame drawn does; and over 600 updates, in which a drop falls and splashes, the water comes to
    /// the same whether a frame shows one update or two, or each is shown twice.
    /// </summary>
    [Check]
    public void TheWaterMovesOnceForEachUpdateHoweverManyAFrameShowsSwellingFallingAndSplashing()
    {
        string? first = null;
        foreach ((int updates, int frames) in new[] { (1, 1), (2, 1), (1, 2) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            var water = room.GetNode<DrippingWater>("DrippingWater");
            bool fell = false, splashed = false;
            int threw = 0;
            for (int played = 0; played < 600; played += updates)
            {
                string before = Stands();
                play.Run(updates);
                string after = Stands();
                Expect.False(before == after, "an update moves the water");
                for (int frame = 0; frame < frames; frame++)
                    play.Session.DrawLooks();
                Expect.Equal(after, Stands(), "drawing a frame moves none of it");
                fell |= Of("_drips").Any(static drip => drip.GetType().GetField("Falling")!.GetValue(drip) is not null);
                splashed |= Of("_splats").Length > 0;
                threw = Math.Max(threw, BitsOf().Length);
            }

            // Three to five droplets thrown to the sides and one up, a splash.
            Expect.True(fell && splashed && threw >= 4, $"a drop fell ({fell}) and splashed ({splashed}), throwing droplets ({threw})");
            Expect.Equal(first ?? Stands(), Stands(), $"{updates} updates to {frames} frames, the water has moved as far");
            first = Stands();

            object[] Of(string field) => [.. ((System.Collections.IEnumerable)typeof(DrippingWater).GetField(field, Inside)!.GetValue(water)!).Cast<object>()];
            object[] BitsOf() => [.. ((System.Collections.IEnumerable)typeof(PixelBits).GetField("_bits", Inside)!.GetValue(water.GetNode<PixelBits>("Droplets"))!).Cast<object>()];
            string Stands() => string.Join('\n', Of("_drips").Concat(Of("_splats")).Concat(BitsOf()).Select(static thing => string.Join(' ', thing.GetType().GetFields().Select(field => field.GetValue(thing)))));
        }
    }

    /// <summary>The water and its splashes' droplets each have the light mask of the things every light falls on and their own depth, and neither shows with the 3D effects off.</summary>
    [Check]
    public void TheWaterIsLitByEveryLightAndDrawnInFrontOfTheRoomsThingsAndItsDropletsInFrontOfAll()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var water = room.GetNode<DrippingWater>("DrippingWater");
        var drawn = water.GetNode<Godot.Node2D>("Water");
        var droplets = water.GetNode<PixelBits>("Droplets");
        Expect.Equal(BehindFront.Lit, drawn.LightMask);
        Expect.Equal(BehindFront.Lit, droplets.LightMask);
        Expect.True(drawn.ZIndex > RoomDepth.Things && drawn.ZIndex < RoomDepth.JustBehindPlayer, "the water lies in front of the room's things and behind the player");
        Expect.True(droplets.ZIndex > RoomDepth.InFrontOfThings && droplets.ZIndex < RoomDepth.Frontmost, "the droplets in front of what stands in front of the player");
        Expect.True(drawn.Visible && droplets.Visible, "both are shown");

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(drawn.Visible || droplets.Visible, "and neither with the 3D effects off");
    }

    /// <summary>What a mod's <c>load_dripping_water</c> is handed gives the places the game would drip from.</summary>
    [Check]
    public void AModsLoadDrippingWaterIsHandedWhereTheDripsHang()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_dripping_water = function(self, water) if #water:drips() == 0 then error('no drips') end end }"));
        Room room = play.Enter(Room, Entry);
        object seen = room.OnlyLooks.Single(static place => place.LookName == "dripping_water").Seen ?? throw new CheckFailedException("the look was handed what it sees of the dripping water");
        var hang = ((IEnumerable<DripPlace>)typeof(SeenDrips).GetProperty("Drips", Inside)!.GetValue(seen)!).Select(static drip => new Godot.Vector2((float)drip.X, (float)drip.Y));
        Expect.Equal(string.Join(" ", DrippingWater.DrippingFrom(room.Content.Data<Rebirth.Values.DripsData>("rooms/brinstar/warehouse_entrance_in_red_brinstar_kraid.drips.json"))), string.Join(" ", hang));
    }

    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    /// <summary>Where a mod's look gives <c>load_dripping_water</c> the room has no dripping water of the game's, and where that calls <c>draw_base()</c> it has it, shown.</summary>
    [Check]
    public void AModsLoadDrippingWaterTakesItsPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_dripping_water = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("DrippingWater") is null, "the game's dripping water is not made");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_dripping_water = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Session.DrawLooks();
        Expect.True(again.GetNodeOrNull("DrippingWater") is DrippingWater { IsShown: true, Visible: true }, "draw_base has the game's dripping water made in its place, and it drips");
    }
}
