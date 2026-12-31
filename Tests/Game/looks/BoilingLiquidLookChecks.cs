using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own hot liquid, a look of the game's own in the one look system (#5311): what it draws with no mod on, and how
/// a mod's look takes its place by name, or has it drawn under its own.
/// </summary>
public sealed class BoilingLiquidLookChecks
{
    /// <summary>A room of acid, placed with its hot liquid's look always.</summary>
    private const string Room = "rooms/crateria/crateria_super.room";

    /// <summary>The door she comes into it by.</summary>
    private const string Entry = "ToClimbLower";

    /// <summary>
    /// With no mod on, the game's hot liquid is drawn and the liquid's own picture is not, in the place among the room's
    /// things its file gives it; with the 3D effects off it is the other way about, and the hot liquid's lamps stay.
    /// </summary>
    [Check]
    public void WithNoModTheHotLiquidDrawsInTheLiquidsPlaceWhereTheRoomPlacesItAndOnlyItsLampsStayWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        (BoilingLiquid hot, Node2D drawn, Liquid liquid) = HotOf(room);
        Expect.True(hot.Visible && drawn.Visible, "the hot liquid is drawn");
        Expect.False(liquid.Visible, "the liquid's own picture is not");

        // Where the room's file gives it among its things: after the liquid, before the backdrop.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Liquid" or "BoilingLook" or "Backdrop"));
        Expect.Equal("Liquid BoilingLook Backdrop", order);

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(drawn.Visible, "with the 3D effects off, the hot liquid is not drawn");
        Expect.True(hot.Visible, "but its lamps stay");
        Expect.True(liquid.Visible, "and the liquid draws itself, as the cartridge's does");
    }

    /// <summary>Over sixty frames in which nothing changes, neither the hot liquid, what it draws nor the liquid is hidden or shown anew.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheHotLiquidAndTheLiquidAreShownOrHiddenOnceAndNeverAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        (BoilingLiquid hot, Node2D drawn, Liquid liquid) = HotOf(room);
        CanvasItem[] watched = [hot, drawn, liquid];
        int changes = 0;
        void Changed() => changes++;
        foreach (CanvasItem item in watched)
            item.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        foreach (CanvasItem item in watched)
            item.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(hot.Visible && drawn.Visible && !liquid.Visible, "the hot liquid is drawn and the liquid's own picture is not, as on the first frame");
    }

    /// <summary>Where a mod's look gives <c>draw_liquid</c> and draws nothing in it, neither the hot liquid nor the liquid's own picture is seen.</summary>
    [Check]
    public void AModsEmptyDrawLiquidSwitchesTheGamesHotLiquidOffAndTheLiquidsOwnPictureWithIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { draw_liquid = function(self, liquid) end }"));
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        (_, Node2D drawn, Liquid liquid) = HotOf(room);
        Expect.False(drawn.Visible, "the game's hot liquid is not drawn");
        Expect.False(liquid.Visible, "nor the liquid's own picture");
    }

    /// <summary>Where that function calls <c>draw_base()</c> the hot liquid is drawn as with no mod, and it is handed the liquid, whose kind it can ask.</summary>
    [Check]
    public void AModsDrawLiquidThatCallsDrawBaseHasTheGamesHotLiquidDrawnUnderIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { draw_liquid = function(self, liquid)
                if liquid:kind() ~= "liquids/acid_water.json" then error("the liquid is " .. liquid:kind()) end
                self:draw_base()
            end }
            """));
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        (_, Node2D drawn, Liquid liquid) = HotOf(room);
        Expect.True(drawn.Visible, "the game's hot liquid is drawn, the next one down");
        Expect.False(liquid.Visible, "and the liquid's own picture, under it, is not, as the game's hot liquid draws in its place");
    }

    /// <summary>Where a mod's look gives <c>load_boiling_liquid</c> the room has no hot liquid of the game's and the liquid draws itself; where that calls <c>draw_base()</c> the hot liquid is made and draws in its place.</summary>
    [Check]
    public void AModsLoadBoilingLiquidTakesTheHotLiquidsPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_boiling_liquid = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("BoilingLook") is null, "the game's hot liquid is not made");
            Expect.True(room.GetNode<Liquid>("Liquid").Visible, "and the liquid draws itself, as nothing draws in its place");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_boiling_liquid = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Session.DrawLooks();
        (BoilingLiquid hot, Node2D drawn, Liquid liquid) = HotOf(again);
        Expect.True(hot.Visible && drawn.Visible, "draw_base has the game's hot liquid made in its place, and it draws");
        Expect.False(liquid.Visible, "in the liquid's place");
    }

    /// <summary>A room of lava, placed with its hot liquid's look always, come in where its lamps shine on the display.</summary>
    private const string LavaRoom = "rooms/norfair/lava_dive.room";

    /// <summary>The door <see cref="LavaRoom"/> is come into by.</summary>
    private const string LavaEntry = "ToKronicBoost";

    /// <summary>A room of acid, placed with its hot liquid's look always, come in where its lamps shine on the display.</summary>
    private const string AcidRoom = "rooms/crateria/gauntlet_entrance.room";

    /// <summary>The door <see cref="AcidRoom"/> is come into by.</summary>
    private const string AcidEntry = "ToLandingSite";

    /// <summary>A room whose acid the game has a look of come in by one door, and none once lowered, come in by the other.</summary>
    private const string AcidStatue = "rooms/norfair/acid_statue.room";

    /// <summary>With no mod on, the lamps of the acid's room and of the lava's have the places, colours, strengths and shadows written down below.</summary>
    [Check]
    public void WithNoModTheHotLiquidsLampsAreLitLavasInItsOwnColourAndAcidsTurnedHalfwayTowardGreen()
    {
        foreach ((string scene, string entry, string lit) in new[] { (AcidRoom, AcidEntry, AcidLamps), (LavaRoom, LavaEntry, LavaLamps) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = LiquidRuns.Shown(play, scene, entry);
            Expect.Equal(lit.ReplaceLineEndings("\n"), LiquidRuns.LampsOf(room.GetNode<BoilingLiquid>("BoilingLook")));
        }
    }

    /// <summary>The acid's lamps of <see cref="AcidRoom"/> come in by <see cref="AcidEntry"/> (<see cref="Shown"/>), turned halfway toward a sickly green, at half strength.</summary>
    private const string AcidLamps = """
        Lamp0 True 907,163 0.68058825,0.6154902,0.08,1 0.41317448 True Pcf5 77 69 40 1.7 True
        Lamp1 True 1072,163 0.68058825,0.6154902,0.08,1 0.37558576 True Pcf5 77 69 40 1.7 True
        """;

    /// <summary>The lava's lamps of <see cref="LavaRoom"/> come in by <see cref="LavaEntry"/> (<see cref="Shown"/>), as the game lit them before a look could take their place.</summary>
    private const string LavaLamps = """
        Lamp0 True 840,203 1,0.54901963,0.09411765,1 0.4957191 False Pcf5 77 69 40 1.7 True
        Lamp1 True 896,203 1,0.54901963,0.09411765,1 0.51091784 True Pcf5 77 69 40 1.7 True
        """;

    /// <summary>Where a mod's look gives <c>load_liquid_lamps</c> and does nothing in it, it is handed the liquid and no lamp is made, and the hot liquid is drawn all the same.</summary>
    [Check]
    public void AModsEmptyLoadLiquidLampsHasTheGamesLampsNeverMadeHandedTheLiquidWhileTheHotLiquidIsStillDrawn()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_liquid_lamps = function(self, liquid)
                if liquid:kind() ~= "liquids/acid.json" then error("the liquid is " .. liquid:kind()) end
            end }
            """));
        Room room = LiquidRuns.Shown(play, AcidRoom, AcidEntry);
        Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play goes on with its looks");
        (BoilingLiquid hot, Node2D drawn, Liquid liquid) = HotOf(room);
        Expect.Equal("", LiquidRuns.LampsOf(hot));
        Expect.True(hot.Visible && drawn.Visible && !liquid.Visible, "the game's hot liquid is drawn in the liquid's place still");
    }

    /// <summary>Where that function calls <c>draw_base()</c>, both rooms' lamps are just those made with no mod.</summary>
    [Check]
    public void AModsLoadLiquidLampsThatCallsDrawBaseHasTheGamesLampsMadeAsWithNoMod()
    {
        foreach ((string scene, string entry, string lit) in new[] { (AcidRoom, AcidEntry, AcidLamps), (LavaRoom, LavaEntry, LavaLamps) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_liquid_lamps = function(self, liquid) self:draw_base() end }"));
            Room room = LiquidRuns.Shown(play, scene, entry);
            Expect.Equal(lit.ReplaceLineEndings("\n"), LiquidRuns.LampsOf(room.GetNode<BoilingLiquid>("BoilingLook")));
        }
    }

    /// <summary>A look shown only with the 3D effects on, which lights no lamps, has the game's two shine while the effects are off and none while they are on, each time they are switched, and is asked anew each time it is shown.</summary>
    [Check]
    public void WhereTheLookThatTookTheLampsStopsBeingShownTheGamesAreMadeAndLetGoOfAgainAsItIsShownAgain()
    {
        // A look shown with the 3D effects on that takes the lamps' place twice, lighting none, and has the game's made the
        // third time it is asked.
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            local asked = 0
            return { load_liquid_lamps = function(self, liquid)
                asked += 1
                if asked == 3 then self:draw_base() end
            end }
            """, """{ "of": "rooms", "display": { "effects_3d": true }, "pens": {}, "code": "looks/probe/look.luau" }"""));
        Room room = LiquidRuns.Shown(play, AcidRoom, AcidEntry);
        var hot = room.GetNode<BoilingLiquid>("BoilingLook");
        Expect.Equal(0, LampsLit(hot));
        ShowIn3D(play, false);
        Expect.Equal(2, LampsLit(hot));
        ShowIn3D(play, true);
        Expect.Equal(0, LampsLit(hot));
        ShowIn3D(play, false);
        Expect.Equal(2, LampsLit(hot));
        ShowIn3D(play, true);
        Expect.Equal(2, LampsLit(hot));
        Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "play goes on with its looks");
    }

    /// <summary>Switches the 3D effects on or off, as the options menu does, and draws a frame.</summary>
    /// <param name="play">The game whose setting it is.</param>
    /// <param name="on">Whether the 3D effects are to be on.</param>
    private static void ShowIn3D(ModPlaying play, bool on)
    {
        new PlayerChoices(play.Session.Configuration).Effects3D = on;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
    }

    /// <summary>How many of the lamps <paramref name="hot"/> has made shine.</summary>
    /// <param name="hot">The room's hot liquid, whose lamps are directly under it.</param>
    private static int LampsLit(BoilingLiquid hot) => hot.GetChildren().OfType<PointLight2D>().Count(lamp => lamp.Enabled);

    /// <summary>In the Acid Statue Room with its acid lowered, the hot liquid of the acid that was raised is not there, and a mod's <c>load_liquid_lamps</c> is called for the lowered acid alone.</summary>
    [Check]
    public void WhereTheHotLiquidsLiquidIsGoneNoLookIsAskedForItsLamps()
    {
        // Come in from the main hall once the acid is lowered: the acid that is raised is not there, nor the hot
        // liquid it lays, so that the only lamps for a look to take the place of are the lowered acid's.
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { load_liquid_lamps = function(self, liquid) if liquid:name() ~= "Liquid3" then error("asked for the lamps of " .. liquid:name()) end end }
            """));
        play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Session.Progress.Record(Game.Data.StoryEvents.LowerNorfairAcidLowered);
        Room room = LiquidRuns.Shown(play, AcidStatue, "ToMainHall");
        Expect.True(play.Session.Mode is not Game.Menus.IModFailureScreen, "no look is asked for the lamps of the acid that is gone");
        Expect.Equal("BoilingLook3", string.Join(" ", room.GetChildren().OfType<BoilingLiquid>().Select(hot => hot.Name.ToString())));
        Expect.Equal(0, LampsLit(room.GetNode<BoilingLiquid>("BoilingLook3")), "the look is asked for the lowered acid's lamps and takes their place");
    }

    /// <summary>A room's hot liquid, the node that draws it, and the liquid it draws in the place of.</summary>
    /// <param name="room">A room with one of each.</param>
    private static (BoilingLiquid Hot, Node2D Drawn, Liquid Liquid) HotOf(Room room)
    {
        var hot = room.GetNode<BoilingLiquid>("BoilingLook");
        return (hot, hot.GetNode<Node2D>("Drawn"), room.GetNode<Liquid>("Liquid"));
    }
}
