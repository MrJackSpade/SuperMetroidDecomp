using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// G-Mode, as the cartridge reaches it: the X-ray scope taken up on the update a refill from the reserves begins,
/// with the run action let go before the refill ends, leaves the scope's beam stranded open once it finishes with
/// time running, and the room suspended (#4105). Classic's model of it is <c>SamusXrayState</c>'s Reserve Mode.
/// </summary>
public sealed class GModeChecks
{
    private const string KronicBoost = "res://game/rooms/norfair/kronic_boost.tscn";

    /// <summary>What a refill from the reserves gives her: five updates of it.</summary>
    private const int Reserves = 5;

    /// <summary>
    /// The scope taken up with her energy gone is covered by the refill; let go of meanwhile, the beam goes on its
    /// course under the refill and after it, and finishing with time running it stays open: she is her own, the
    /// enemies run, and the room's objects, animations, colours and what the enemies launch stay suspended.
    /// </summary>
    [Check]
    public void TheScopeLetGoThroughARefillIsStrandedOpenAndTheRoomStaysSuspended()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut();
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        // The run is let go at once: the refill runs its course, then she is at rest with the beam still open.
        StepUntil(play, () => samus.State is not RefillingFromReservesState, []);
        Expect.True(samus.State is StandingState or CrouchingState);
        Expect.True(xray.IsOpen);
        StepUntil(play, () => xray.IsStranded, []);
        Expect.True(xray.IsOpen);
        Expect.Equal(SamusXray.SuspendedGroups, samus.Stops & SamusXray.SuspendedGroups);
        Expect.False(samus.Stops.HasFlag(Stopped.Enemies));
        Expect.True(samus.State.InControl);

        // Taking the scope up again only finishes the stranded beam: the room is no longer suspended. (Held on, the
        // run would take the scope up afresh on the next update.)
        play.Step([Actions.Run]);
        Expect.False(xray.IsOpen);
        Expect.Equal(Stopped.Nothing, samus.Stops & SamusXray.SuspendedGroups);
        Expect.False(samus.State is XrayState);
    }

    /// <summary>
    /// The run still held as the refill ends, the scope's taking up again on that update finishes its beam at once:
    /// there is no G-Mode, as the cartridge's second setup finds the beam in Reserve Mode and ends it.
    /// </summary>
    [Check]
    public void TheRunStillHeldAsTheRefillEndsFinishesTheBeam()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut();
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        StepUntil(play, () => samus.State is not RefillingFromReservesState, [Actions.Run]);
        Expect.False(xray.IsOpen);
        Expect.Equal(Stopped.Nothing, samus.Stops & SamusXray.SuspendedGroups);
    }

    /// <summary>
    /// A door takes a stranded beam away and leaves what it suspended suspended, as the cartridge's turns direct
    /// G-Mode into indirect; the scope looked through and put away again ends it.
    /// </summary>
    [Check]
    public void ADoorLeavesTheRoomSuspendedWithoutTheBeamUntilTheScopeIsPutAway()
    {
        using GlitchPlay play = ScopeTakenUpAsEnergyRunsOut();
        Samus samus = play.Samus;
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");
        StepUntil(play, () => xray.IsStranded, []);

        play.Restart(samus.Position, samus.Facing);
        Expect.False(xray.IsOpen);
        Expect.Equal(SamusXray.SuspendedGroups, samus.Stops & SamusXray.SuspendedGroups);

        // Looked through and let go, the scope is put away, and the room with it is its own again. A new room finds
        // her with the beam alone selected, as the old option of icon cancel has it: she chooses the scope again.
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        play.Step([Actions.Run]);
        Expect.True(samus.State is XrayState);
        StepUntil(play, () => samus.State is not XrayState, []);
        Expect.Equal(Stopped.Nothing, samus.Stops & SamusXray.SuspendedGroups);
    }

    /// <summary>
    /// Samus standing in Kronic Boost, with the scope chosen, her reserve tanks holding <see cref="Reserves"/>, and
    /// her energy run out on the update she takes the scope up: the refill covers the scope as that update ends.
    /// </summary>
    private static GlitchPlay ScopeTakenUpAsEnergyRunsOut()
    {
        var play = new GlitchPlay(KronicBoost, PixelPosition.FromWhole(140, 360), Facing.Left);
        play.Restart(PixelPosition.FromWhole(140, play.RestingY(140, firstRow: 20)), Facing.Left);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.Grant(Equipment.ReserveTank);
        samus.Inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        samus.Inventory.Add(Amounts.ReserveEnergy, Reserves);
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        Expect.True(samus.State is StandingState);

        samus.Inventory.Spend(Amounts.Energy, samus.Inventory.Amount(Amounts.Energy));
        play.Step([Actions.Run]);
        Expect.True(samus.State is RefillingFromReservesState);
        Expect.True(samus.Covered is XrayState);
        return play;
    }

    /// <summary>Plays updates with <paramref name="held"/> held until <paramref name="done"/> holds, failing past a hundred.</summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held)
    {
        for (int update = 0; update < 100; update++)
        {
            if (done())
                return;
            play.Step(held);
        }

        throw new CheckFailedException("What was waited for did not come within a hundred updates.");
    }
}
