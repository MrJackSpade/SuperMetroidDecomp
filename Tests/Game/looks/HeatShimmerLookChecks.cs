using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own shimmer of hot air, a look of the game's own in the one look system (#5311): what it draws with no mod on,
/// and how a mod's look takes its place by name, or has it made under its own.
/// </summary>
public sealed class HeatShimmerLookChecks
{
    /// <summary>A hot room, placed with the shimmer always.</summary>
    private const string Room = "rooms/norfair/bubble_mountain.room";

    /// <summary>The door of <see cref="Room"/> Samus comes in by, on the side of the Bat Cave.</summary>
    private const string Entry = "ToBatCave";

    /// <summary>
    /// With no mod the shimmer is shown, its copy of the picture before its near and far parts, between the liquid and the
    /// backdrop among the room's children, and hidden when the 3D effects are switched off.
    /// </summary>
    [Check]
    public void WithNoModTheShimmerIsShownWhereTheRoomPlacesItAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var shimmer = room.GetNode<HeatShimmer>("HeatShimmer");
        Expect.True(shimmer.Visible, "the shimmer is shown");
        Expect.Equal("ReadAgain Near Far", string.Join(" ", shimmer.GetChildren().Select(child => child.Name.ToString())));

        // Where the room's file gives it among its things: after the liquid, before the backdrop.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Liquid" or "HeatShimmer" or "Backdrop"));
        Expect.Equal("Liquid HeatShimmer Backdrop", order);

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(shimmer.Visible, "with the 3D effects off, the shimmer is not shown");
    }

    /// <summary>Over 60 updates and frames with nothing changed, Godot never reports the shimmer shown or hidden, and it stays shown.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheShimmerIsShownOnceAndNeverAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var shimmer = room.GetNode<HeatShimmer>("HeatShimmer");
        int changes = 0;
        void Changed() => changes++;
        shimmer.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        shimmer.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(shimmer.Visible, "the shimmer is shown, as on the first frame");
    }

    /// <summary>
    /// A mod's empty <c>load_heat_shimmer</c> leaves the room without the game's shimmer; one that calls <c>draw_base()</c> has it
    /// made and shown.
    /// </summary>
    [Check]
    public void AModsLoadHeatShimmerTakesTheShimmersPlaceWhichIsNeverMadeAndDrawBaseMakesIt()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_heat_shimmer = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("HeatShimmer") is null, "the game's shimmer is not made");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_heat_shimmer = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Session.DrawLooks();
        Expect.True(again.GetNodeOrNull("HeatShimmer") is HeatShimmer { Visible: true }, "draw_base has the game's shimmer made in its place, and it is shown");
    }
}
