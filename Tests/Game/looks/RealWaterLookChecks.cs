using Engine.World.Effects;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Game.Menus;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own water, a look of the game's own in the one look system (#5311): what it draws with no mod on, and how a
/// mod's look takes its place by name, or has it drawn under its own.
/// </summary>
public sealed class RealWaterLookChecks
{
    /// <summary>A room of Brinstar with water along its floor.</summary>
    private const string Room = "rooms/brinstar/skree_boost.room";

    /// <summary>
    /// With no mod the game's water shows and the liquid's picture does not, the water coming after the liquid and before the
    /// backdrop's wave among the room's children; with the 3D effects off it is the other way about.
    /// </summary>
    [Check]
    public void WithNoModTheWaterDrawsInTheLiquidsPlaceWhereTheRoomPlacesItAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, "ToRedTower");
        play.Session.DrawLooks();
        (RealWater water, Liquid liquid) = WaterOf(room);
        Expect.True(water.Visible, "the water is drawn");
        Expect.False(liquid.Visible, "the liquid's own picture is not");

        // Where the room's file gives it among its things: after the liquid, before the wave of the backdrop.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Liquid" or "WaterLook" or "BackdropWave"));
        Expect.Equal("Liquid WaterLook BackdropWave", order);

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(water.Visible, "with the 3D effects off, the water is not drawn");
        Expect.True(liquid.Visible, "and the liquid draws itself, as the cartridge's does");
    }

    /// <summary>Over 60 updates and frames with nothing changed, Godot never reports the water or the liquid shown or hidden.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheWaterAndTheLiquidAreShownOrHiddenOnceAndNeverAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, "ToRedTower");
        play.Session.DrawLooks();
        (RealWater water, Liquid liquid) = WaterOf(room);
        int changes = 0;
        void Changed() => changes++;
        water.VisibilityChanged += Changed;
        liquid.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        water.VisibilityChanged -= Changed;
        liquid.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(water.Visible && !liquid.Visible, "the water is drawn and the liquid's own picture is not, as on the first frame");
    }

    /// <summary>A mod's empty <c>draw_liquid</c> leaves neither the game's water nor the liquid's own picture shown.</summary>
    [Check]
    public void AModsEmptyDrawLiquidSwitchesTheGamesWaterOffAndTheLiquidsOwnPictureWithIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { draw_liquid = function(self, liquid) end }"));
        Room room = play.Enter(Room, "ToRedTower");
        play.Session.DrawLooks();
        (RealWater water, Liquid liquid) = WaterOf(room);
        Expect.False(water.Visible, "the game's water is not drawn");
        Expect.False(liquid.Visible, "nor the liquid's own picture");
    }

    /// <summary>
    /// A mod's <c>draw_liquid</c> is told the liquid is water, and calling <c>draw_base()</c> has the game's water shown and not the
    /// liquid's own picture.
    /// </summary>
    [Check]
    public void AModsDrawLiquidThatCallsDrawBaseHasTheGamesWaterDrawnUnderIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, """
            return { draw_liquid = function(self, liquid)
                if liquid:kind() ~= "liquids/water.json" then error("the water is " .. liquid:kind()) end
                self:draw_base()
            end }
            """));
        Room room = play.Enter(Room, "ToRedTower");
        play.Session.DrawLooks();
        (RealWater water, Liquid liquid) = WaterOf(room);
        Expect.True(water.Visible, "the game's water is drawn, the next one down");
        Expect.False(liquid.Visible, "and the liquid's own picture, under it, is not, as the game's water draws in its place");
    }

    /// <summary>
    /// A mod's empty <c>load_real_water</c> leaves the room without the game's water, the liquid showing its own picture; one that
    /// calls <c>draw_base()</c> has the game's water made and shown.
    /// </summary>
    [Check]
    public void AModsLoadRealWaterTakesTheWatersPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_real_water = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, "ToRedTower");
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("WaterLook") is null, "the game's water is not made");
            Expect.True(room.GetNode<Liquid>("Liquid").Visible, "and the liquid draws itself, as nothing draws in its place");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_real_water = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, "ToRedTower");
        based.Session.DrawLooks();
        Expect.True(again.GetNodeOrNull("WaterLook") is RealWater { Visible: true }, "draw_base has the game's water made in its place, and it draws");
    }

    /// <summary>The game's water in a room, and the liquid it draws in place of.</summary>
    /// <param name="room">The room of water, in which the game's own look has been made.</param>
    private static (RealWater Water, Liquid Liquid) WaterOf(Room room) => (room.GetNode<RealWater>("WaterLook"), room.GetNode<Liquid>("Liquid"));
}
