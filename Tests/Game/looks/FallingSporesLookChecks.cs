using Engine.World.Effects;
using Engine.Configuration;
using Engine.Tests;
using Engine.World;
using Game.Effects;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own falling spores, a look of the game's own in the one look system (#5311): what it draws with no mod on, and
/// how a mod's look takes its place by name, or has it made under its own.
/// </summary>
public sealed class FallingSporesLookChecks
{
    /// <summary>A room of falling spores, placed always.</summary>
    private const string Room = "rooms/brinstar/big_pink.room";

    /// <summary>The door of <see cref="Room"/> Samus comes in by, on the side of the save room.</summary>
    private const string Entry = "ToBigPinkSaveRoom";

    /// <summary>
    /// With no mod the spores are shown, between the arrivals' triggers and the backdrop among the room's children, and hidden
    /// when the 3D effects are switched off.
    /// </summary>
    [Check]
    public void WithNoModTheSporesFallWhereTheRoomPlacesThemAndNotWithThe3DEffectsOff()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var spores = room.GetNode<FallingSpores>("Spores");
        Expect.True(spores.IsShown && spores.Visible, "the spores' own look is shown");

        // Where the room's file gives it among its things: after the arrivals' triggers, before the backdrop.
        string order = string.Join(" ", room.GetChildren().Select(child => child.Name.ToString()).Where(name => name is "Arriving6" or "Spores" or "Backdrop"));
        Expect.Equal("Arriving6 Spores Backdrop", order);

        new PlayerChoices(play.Session.Configuration).Effects3D = false;
        Game.Settings.ShownSettings.Apply(play.Session);
        play.Session.DrawLooks();
        Expect.False(spores.IsShown, "with the 3D effects off, the spores' own look is not shown");
    }

    /// <summary>Over 60 updates and frames with nothing changed, Godot never reports the spores shown or hidden, and they stay shown.</summary>
    [Check]
    public void WithNoModAndNothingChangingTheSporesAreNeverShownOrHidden()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var spores = room.GetNode<FallingSpores>("Spores");
        int changes = 0;
        void Changed() => changes++;
        spores.VisibilityChanged += Changed;
        for (int frame = 0; frame < 60; frame++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }

        spores.VisibilityChanged -= Changed;
        Expect.Equal(0, changes);
        Expect.True(spores.IsShown && spores.Visible, "the spores are shown, as on the first frame");
    }

    /// <summary>
    /// A mod's empty <c>load_falling_spores</c> leaves the room without the game's spores; one that calls <c>draw_base()</c> has
    /// them made and shown.
    /// </summary>
    [Check]
    public void AModsLoadFallingSporesTakesTheirPlaceWhichIsNeverMadeAndDrawBaseMakesThem()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_falling_spores = function(self, thing) end }")))
        {
            Room room = play.Enter(Room, Entry);
            play.Session.DrawLooks();
            Expect.True(room.GetNodeOrNull("Spores") is null, "the game's spores are not made");
        }

        using var based = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_falling_spores = function(self, thing) self:draw_base() end }"));
        Room again = based.Enter(Room, Entry);
        based.Session.DrawLooks();
        Expect.True(again.GetNodeOrNull("Spores") is FallingSpores { IsShown: true, Visible: true }, "draw_base has the game's spores made in their place, and they are shown");
    }

    /// <summary>
    /// Stepping and drawing the spores allocates no memory, and neither does asking a room for the area it is drawn over, in the
    /// Ceres shaft too, whose floor is wider than its terrain.
    /// </summary>
    [Check]
    public void AFrameOfTheSporesAndTheAreaTheRoomIsDrawnOverMakeNothing()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Run(1);
        play.Session.DrawLooks();
        var spores = room.GetNode<FallingSpores>("Spores");
        long frame = Made(() =>
        {
            spores.Step(room.Terrain);
            spores.DrawLook(new Engine.Looks.LookFrame(room.Looks!));
        });
        long area = Made(() => _ = room.DrawnArea);

        // The Ceres shaft's floor covers more than its terrain, and is asked what it covers.
        Room shaft = play.Enter("rooms/ceres/ceres_elevator.room", "AtCeresElevator");
        Expect.True(shaft.DrawnArea.Size.X > shaft.Terrain.WidthInPixels, $"the shaft's floor widens its area, {shaft.DrawnArea}");
        long turning = Made(() => _ = shaft.DrawnArea);
        Expect.Equal("0 0 0", $"{frame} {area} {turning}", "bytes a frame of the spores makes, their room's area, and the Ceres shaft's");
    }

    /// <summary>The bytes <paramref name="act"/> allocates each time, once it has been done before.</summary>
    /// <param name="act">What is measured: done a hundred times first, so that what is made once is made, and a hundred times more to count.</param>
    private static long Made(Action act)
    {
        for (int warm = 0; warm < 100; warm++)
            act();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int time = 0; time < 100; time++)
            act();
        return (GC.GetAllocatedBytesForCurrentThread() - before) / 100;
    }
}
