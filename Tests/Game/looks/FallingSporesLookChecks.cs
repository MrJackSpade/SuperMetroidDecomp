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

        play.Session.Configuration.Update<Game.Settings.DisplaySettings>(display => display with { Effects3D = false });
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
    /// In the first frame of the room, before any update, at least 30 petals lie over the display. With the view then moved a
    /// screen up or down and no update played, every petal is where it was and at least 30 still lie over the display.
    /// </summary>
    [Check]
    public void ComeIntoBeforeAnyUpdateOfPlayThePetalsLieOverTheDisplayStillAndOverItAsTheViewIsMovedWithPlayHeld()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Session.DrawLooks();
        var spores = room.GetNode<FallingSpores>("Spores");
        Godot.Vector2[] first = PetalsOf();
        Expect.True(first.Length > 0, "the petals are there in the room's first picture");
        OverTheDisplay();

        // A door's passage moves the view a screen on, play held, before it shows the room.
        play.Session.Camera.MoveTo(play.Session.Camera.View.Left, play.Session.Camera.View.Top + (play.Session.Camera.View.Top < SuperMetroid.RoomScreen ? SuperMetroid.RoomScreen : -SuperMetroid.RoomScreen));
        room.ShowNow();
        play.Session.DrawLooks();
        Expect.True(first.SequenceEqual(PetalsOf()), "with play held the petals, lying in the room, stand still");
        OverTheDisplay();

        // The petals about the display are the ones drawn, by where the display is now.
        void OverTheDisplay()
        {
            Engine.Shared.PixelRect shown = play.Session.Shown.RectOf(play.Session.Camera);
            Expect.Equal(shown, (Engine.Shared.PixelRect)typeof(FallingSpores).GetField("_view", Inside)!.GetValue(spores)!);
            int over = PetalsOf().Count(new Godot.Rect2(shown.Left, shown.Top, shown.Width, shown.Height).HasPoint);
            Expect.True(over >= 30, $"{over} petals lie over the display");
        }

        Godot.Vector2[] PetalsOf() =>
            [.. ((System.Collections.IEnumerable)typeof(FallingSpores).GetField("_petals", Inside)!.GetValue(spores)!).Cast<object>().Select(petal => (Godot.Vector2)petal.GetType().GetField("At")!.GetValue(petal)!)];
    }

    /// <summary>
    /// Two updates move no petal by themselves; the frame drawn after them moves each by two updates' fall and drift at once, or
    /// brings it round to the other side of the room; and a second frame with no update between moves none.
    /// </summary>
    [Check]
    public void TwoUpdatesPlayedBeforeOneFrameIsDrawnMoveThePetalsOnceByTheTimeOfBoth()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(Room, Entry);
        play.Run(1);
        play.Session.DrawLooks();
        var spores = room.GetNode<FallingSpores>("Spores");
        Godot.Vector2[] before = Each<Godot.Vector2>("At");
        float[] falls = Each<float>("Fall"), turned = Each<float>("Updates");
        float across = ((Godot.Vector2)typeof(FallingSpores).GetField("_drift", Inside)!.GetValue(spores)!).X;

        play.Run(2);
        Expect.True(before.SequenceEqual(Each<Godot.Vector2>("At")), "the updates move no petal before the frame is drawn");

        // Each petal is where one pass of both updates takes it, or has come round from the room's bottom to its top.
        play.Session.DrawLooks();
        Godot.Vector2[] after = Each<Godot.Vector2>("At");
        float[] turnedTo = Each<float>("Updates");
        int fell = Enumerable.Range(0, after.Length).Count(at => after[at] == before[at] + new Godot.Vector2(across, falls[at]) * 2 && turnedTo[at] == turned[at] + 2);
        int round = Enumerable.Range(0, after.Length).Count(at => after[at].Y == room.DrawnArea.Position.Y - 8 || Math.Abs(after[at].X - before[at].X) > room.DrawnArea.Size.X);
        Expect.True(fell > 0 && fell + round >= after.Length, $"{fell} petals fell once by both updates and {round} came round, of {after.Length}");
        Godot.GD.Print($"[spores] {fell} of {after.Length} petals fell once by two updates, {round} came round");

        play.Session.DrawLooks();
        Expect.True(after.SequenceEqual(Each<Godot.Vector2>("At")), "the time is spent as the frame is drawn");

        T[] Each<T>(string field) =>
            [.. ((System.Collections.IEnumerable)typeof(FallingSpores).GetField("_petals", Inside)!.GetValue(spores)!).Cast<object>().Select(petal => (T)petal.GetType().GetField(field)!.GetValue(petal)!)];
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

    /// <summary>How the private fields of the spores, their petals, drift and view, are found by reflection.</summary>
    private const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
}
