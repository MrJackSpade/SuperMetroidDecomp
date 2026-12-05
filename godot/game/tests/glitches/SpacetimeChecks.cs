using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The Spacetime Beam (#4114), as the owner designed it on 2026-12-03: Ice, Spazer and Plasma switched on together;
/// pressed, everything stops for a second at least; let go, it warps Samus to an open place in a room picked at random,
/// any but Ceres's; held three seconds with the Charge Beam on, it resets the world and sends her down Ceres's elevator
/// with all she carries, nothing saved.
/// </summary>
public sealed class SpacetimeChecks
{
    /// <summary>
    /// A tap of the beam in a room of the check's own stops everything for the gathering's whole second, from the
    /// press, though the beam is let go at once (#4623), then warps her, once the load's black and the arrival have
    /// played, into a room of the game's that is not Ceres's, at a place where her body lies wholly in the room and
    /// meets nothing solid; she carries what she carried.
    /// </summary>
    [Check]
    public void ATapOfTheSpacetimeBeamWarpsHerToAnOpenPlaceOutsideCeres()
    {
        using GlitchPlay play = ArmedPlay(charge: true);
        Samus samus = play.Samus;
        play.Step(GameAction.Attack);
        int stopped = 1;
        while (play.Session.Mode is SpacetimeFold)
        {
            play.Step();
            stopped++;
        }

        Expect.Equal(SpacetimeFold.GatherUpdates, stopped, "a tap's gathering plays out its whole second");
        PlayingMode playing = PlayAgain(play);
        Room room = playing.Room;
        Expect.False(room.Name == "spacetime", "she has left the room she fired in");
        Expect.False(room.Area == Areas.Ceres, $"she is not sent to Ceres, but to {room.Name}");
        Expect.True(samus.Inventory.IsOn(Equipment.Spazer) && samus.Inventory.IsOn(Equipment.PlasmaBeam) && samus.Inventory.IsOn(Equipment.IceBeam), "she carries the beams she had on");
    }

    /// <summary>
    /// From the press everything stops while the beam is held (#4623), she not moved, for as long as it is held, with no
    /// reset where she has no Charge Beam; let go, it warps her once, play going on where she arrives with no second warp.
    /// </summary>
    [Check]
    public void APressHoldsEverythingUntilItsReleaseWarpsHerOnce()
    {
        using GlitchPlay play = ArmedPlay(charge: false);

        // The warp's room is drawn at random: she must not die in it while the check watches for a second warp.
        Game.Assists.TesterAssists.Of(play.Session).Settings.Invincible = true;
        PixelPosition stood = play.Samus.Position;
        play.Step(GameAction.Attack);
        for (int update = 0; update < 200; update++)
        {
            Expect.True(play.Session.Mode is SpacetimeFold, $"held, everything stays stopped (update {update}, {play.Session.Mode.GetType().Name})");
            Expect.Equal(stood, play.Samus.Position, $"she is not moved while the beam is held (update {update})");
            play.Step(GameAction.Attack);
        }

        PlayingMode playing = PlayAgain(play);
        string arrived = playing.Room.SceneFilePath;
        Expect.False(playing.Room.Name == "spacetime", "let go, the beam warps her");
        Expect.False(playing.Room.Area == Areas.Ceres, "with no Charge Beam, the hold resets nothing");
        for (int update = 0; update < 200; update++)
        {
            play.Step();
            Expect.True(play.Session.Mode is PlayingMode && play.Session.Mode == playing, $"she is warped once, not again (update {update}, {play.Session.Mode.GetType().Name})");
        }

        Expect.Equal(arrived, playing.Room.SceneFilePath, "she stays where the one warp put her");
    }

    /// <summary>
    /// With the Charge Beam on, let go before the charge's three seconds are up, the beam warps her and resets nothing.
    /// </summary>
    [Check]
    public void AChargeLetGoBeforeItsEndWarpsHer()
    {
        using GlitchPlay play = ArmedPlay(charge: true);
        play.Session.Definition.FirstRoom = ProjectDefinition.Loaded.FirstRoom;
        for (int update = 0; update < SpacetimeFold.ChargeUpdates - 10; update++)
            play.Step(GameAction.Attack);
        Expect.True(play.Session.Mode is SpacetimeFold, $"held short of three seconds, it still charges ({play.Session.Mode.GetType().Name})");
        PlayingMode playing = PlayAgain(play);
        Expect.False(playing.Room.Name == "spacetime", "let go, the beam warps her");
        Expect.False(playing.Room.SceneFilePath == play.Session.Definition.FirstRoom, "let go short of the charge's end, the world is not reset");
    }

    /// <summary>
    /// Held three seconds with the Charge Beam on, the beam resets the world, the attack still held (#4623):
    /// once the load's black and the arrival have played she is in the game's first room, Ceres's elevator, at its
    /// first way in, as at the game's beginning; what had happened in the game is forgotten; she keeps her equipment and
    /// her Missiles; nothing is saved; and the attack held through it all, and let go after, fires nothing more.
    /// </summary>
    [Check]
    public void AHeldChargeResetsTheWorldWithoutSaving()
    {
        using GlitchPlay play = ArmedPlay(charge: true);
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.Missiles, 35);
        samus.Inventory.Restore(Amounts.Missiles, 23);
        play.Session.Progress.Record("spacetime_check_fact");

        // The glitch game begins in the check's room as its first; the reset goes to the game's own, Ceres's elevator.
        play.Session.Definition.FirstRoom = ProjectDefinition.Loaded.FirstRoom;
        int held = 0;
        while (play.Session.Mode is SpacetimeFold || (play.Session.Mode is PlayingMode stillPlaying && stillPlaying.Room.Name == "spacetime"))
        {
            Expect.True(held < 400, "the reset comes as the hold reaches three seconds");
            play.Step(GameAction.Attack);
            held++;
        }

        Expect.Equal(SpacetimeFold.ChargeUpdates, held, "the reset comes as the hold reaches three seconds, the attack still held");
        PlayingMode playing = PlayAgain(play, GameAction.Attack);
        Expect.Equal(play.Session.Definition.FirstRoom, playing.Room.SceneFilePath, "she arrives in the game's first room");
        Expect.False(play.Session.Progress.Has("spacetime_check_fact"), "what had happened in the game is forgotten");
        Expect.True(samus.Inventory.Owns(Equipment.ChargeBeam) && samus.Inventory.IsOn(Equipment.PlasmaBeam), "she keeps her equipment");
        Expect.Equal(23, play.Samus.Inventory.Amount(Amounts.Missiles), "she keeps her Missiles");
        Expect.False(play.Session.Saves.Has(play.Session.Slot), "nothing is saved");
        for (int update = 0; update < 200; update++)
        {
            if (update < 100)
                play.Step(GameAction.Attack);
            else
                play.Step();
            Expect.True(play.Session.Mode == playing, $"the attack held through the reset, and let go, fires nothing (update {update}, {play.Session.Mode.GetType().Name})");
        }
    }

    /// <summary>
    /// Samus standing in a room of the check's own with Ice, Spazer and Plasma on together, and the Charge Beam with
    /// them where <paramref name="charge"/> says.
    /// </summary>
    private static GlitchPlay ArmedPlay(bool charge)
    {
        GlitchRoom room = GlitchRoom.Open("spacetime", 16, 16, (_, row) => row >= 12);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 160), Facing.Right);
        Samus samus = play.Samus;
        foreach (string beam in new[] { Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam })
            samus.Inventory.Grant(beam);
        if (charge)
            samus.Inventory.Grant(Equipment.ChargeBeam);
        for (int update = 0; update < 20; update++)
            play.Step();
        return play;
    }

    /// <summary>
    /// Plays on, <paramref name="held"/> held, until play is back in control after the load and its arrival, and hands
    /// it back.
    /// </summary>
    private static PlayingMode PlayAgain(GlitchPlay play, params GameAction[] held)
    {
        for (int update = 0; update < 400; update++)
        {
            if (play.Session.Mode is PlayingMode playing && update > 0)
                return playing;
            play.Step(held);
        }

        throw new CheckFailedException($"Play did not come back within 400 updates; the game is in {play.Session.Mode.GetType().Name}.");
    }
}
