using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// X-Mode: the X-ray scope holding time still about Samus's own control, the cartridge's scope taken up on the update
/// a knockback ends, the knockback's end outranking the scope's pose (#4352; Classic #637,
/// https://wiki.supermetroid.run/X-Mode).
/// </summary>
public sealed class XModeChecks
{
    /// <summary>
    /// Classic's X-Mode fixture (#637, <c>VerifySamusXray</c>, from frame 522 of the supplied
    /// <c>x-mode max upward jump speed store.smv</c>): Samus running left in her own pose through a knockback that keeps
    /// her low, the scope selected, and run pressed on its last update. The scope's beam opens and time stands still,
    /// but her pose and her control stay her own: she is still running, not in the scope's state, and the beam runs
    /// its own course (it warms up and is looked along). While time stands still she stays where she is, whatever she
    /// holds. Run let go, the beam closes and finishes, which stands her up, and time runs again.
    /// </summary>
    [Check]
    public void AScopeTakenUpAsAKnockbackEndsHoldsTimeAboutHerOwnControl()
    {
        GlitchRoom room = GlitchRoom.Open("x_mode", 32, 16, (_, row) => row >= 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 160), Facing.Left);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.SetCapacity(Amounts.Energy, 99);
        samus.Inventory.Fill(Amounts.Energy);
        samus.Select(Equipment.XrayScope);
        // She lands, and runs.
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int update = 0; update < 4; update++)
            play.Step(GameAction.Left);
        Expect.True(samus.State is RunningState, $"she runs before the knockback, in {samus.State.GetType().Name}");

        // The knockback that keeps her in her own pose: a low throw of three updates, the way she runs held.
        samus.BeThrown(new Throw(Facing.Right, 3, low: true, PlayerState.KnockedBackMoves));
        play.Step(GameAction.Left);
        play.Step(GameAction.Left);
        Expect.Equal(1, samus.Thrown?.UpdatesLeft ?? 0, "the throw's last update comes next");
        Expect.True(samus.Xray is { IsOpen: false }, "the scope is not open before run is pressed");
        play.Step(GameAction.Left, Actions.Run);
        Expect.True(samus.Thrown is null, "the knockback is over");
        Expect.True(samus.State is RunningState, $"she keeps her own pose, in {samus.State.GetType().Name}");
        Expect.True(samus.Xray is { IsOpen: true, HoldsTime: true }, "the scope's beam is open, holding time still");
        Expect.True(samus.Stops.HasFlag(Stopped.Enemies), "time stands still");

        // In frozen time she answers her input but does not move, and the beam goes on with its course.
        PixelPosition held = samus.Position;
        bool looked = false;
        for (int update = 0; update < 30; update++)
        {
            play.Step(update % 2 == 0 ? [GameAction.Left, Actions.Run] : [GameAction.Right, Actions.Run]);
            Expect.Equal(held, samus.Position, $"update {update} of frozen time leaves her where she was, in {samus.State.GetType().Name} moved as {samus.MovedAs?.GetType().Name} v {samus.Velocity.X} dash {samus.DashSpeed}");
            Expect.True(samus.State is not XrayState, $"update {update} keeps her out of the scope's state");
            looked |= samus.Xray!.IsLooking;
        }

        Expect.True(looked, "the beam warms up and is looked along");

        // Run let go, the beam closes and finishes, standing her up, and time runs again.
        for (int update = 0; update < 40 && samus.Xray!.IsOpen; update++)
            play.Step();
        Expect.True(samus.Xray is { IsOpen: false, HoldsTime: false }, "the beam has finished");
        Expect.False(samus.Stops.HasFlag(Stopped.Enemies), "time runs again");
        Expect.True(samus.State is StandingState, $"the scope's end stands her up, in {samus.State.GetType().Name}");
    }
}
