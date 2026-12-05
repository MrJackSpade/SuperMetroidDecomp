using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The Spacetime Beam (#4114), as the owner designed it on 2026-12-03: Ice, Spazer and Plasma switched on together;
/// a tap warps Samus to an open place in a room picked at random, any but Ceres's; a charge resets the world and sends
/// her down Ceres's elevator with all she carries, nothing saved.
/// </summary>
public sealed class SpacetimeChecks
{
    /// <summary>
    /// A tap of the beam in a room of the check's own warps her, once the load's black and the arrival have played,
    /// into a room of the game's that is not Ceres's, at a place where her body lies wholly in the room and meets
    /// nothing solid; she carries what she carried.
    /// </summary>
    [Check]
    public void ATapOfTheSpacetimeBeamWarpsHerToAnOpenPlaceOutsideCeres()
    {
        using GlitchPlay play = ArmedPlay(charge: false);
        Samus samus = play.Samus;
        play.Step(GameAction.Attack);
        PlayingMode playing = PlayAgain(play);
        Room room = playing.Room;
        Expect.False(room.Name == "spacetime", "she has left the room she fired in");
        Expect.False(room.Area == Areas.Ceres, $"she is not sent to Ceres, but to {room.Name}");
        Expect.True(samus.Inventory.IsOn(Equipment.Spazer) && samus.Inventory.IsOn(Equipment.PlasmaBeam) && samus.Inventory.IsOn(Equipment.IceBeam), "she carries the beams she had on");
    }

    /// <summary>
    /// The beam fires as the attack is let go, not as it is pressed (#4620): held part of the way to a charge it warps
    /// nothing while held; let go, everything stops for the warp's gathering, a second, she not moved (#4623); and it
    /// warps her once, play going on where she arrives with no second warp.
    /// </summary>
    [Check]
    public void APressAndItsReleaseWarpHerOnce()
    {
        using GlitchPlay play = ArmedPlay(charge: true);
        for (int update = 0; update < 20; update++)
        {
            play.Step(GameAction.Attack);
            Expect.True(play.Session.Mode is PlayingMode stillPlaying && stillPlaying.Room.Name == "spacetime", $"held, the beam warps nothing (update {update})");
        }

        PixelPosition stood = play.Samus.Position;
        play.Step();
        int gathered = 0;
        while (play.Session.Mode is SpacetimeFold)
        {
            Expect.Equal(stood, play.Samus.Position, $"everything stops while the warp gathers (update {gathered})");
            gathered++;
            play.Step();
        }

        Expect.Equal(SpacetimeFold.Updates, gathered, "the warp gathers for a second");
        PlayingMode playing = PlayAgain(play);
        string arrived = playing.Room.SceneFilePath;
        Expect.False(playing.Room.Name == "spacetime", "let go, the beam warps her");
        for (int update = 0; update < 200; update++)
        {
            play.Step();
            Expect.True(play.Session.Mode is PlayingMode && play.Session.Mode == playing, $"she is warped once, not again (update {update}, {play.Session.Mode.GetType().Name})");
        }

        Expect.Equal(arrived, playing.Room.SceneFilePath, "she stays where the one warp put her");
    }

    /// <summary>
    /// A charged shot of the beam resets the world, fired as the charge becomes full with the attack still held
    /// (#4623): once the load's black and the arrival have played she is in the game's first room, Ceres's elevator,
    /// at its first way in, as at the game's beginning; what had happened in the game is forgotten; she keeps her
    /// equipment and her Missiles; nothing is saved; and the release that follows fires nothing.
    /// </summary>
    [Check]
    public void AChargedSpacetimeShotResetsTheWorldWithoutSaving()
    {
        using GlitchPlay play = ArmedPlay(charge: true);
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.Missiles, 35);
        samus.Inventory.Restore(Amounts.Missiles, 23);
        play.Session.Progress.Record("spacetime_check_fact");

        // The glitch game begins in the check's room as its first; the reset goes to the game's own, Ceres's elevator.
        play.Session.Definition.FirstRoom = ProjectDefinition.Loaded.FirstRoom;
        int charging = 0;
        while (play.Session.Mode is PlayingMode stillPlaying && stillPlaying.Room.Name == "spacetime")
        {
            Expect.True(charging < 200, "the charge fires as it becomes full");
            play.Step(GameAction.Attack);
            charging++;
        }

        Expect.Equal(samus.Weapons.Selected!.ChargeUpdates, charging, "the reset fires as the charge becomes full, the attack still held");
        PlayingMode playing = PlayAgain(play);
        Expect.Equal(play.Session.Definition.FirstRoom, playing.Room.SceneFilePath, "she arrives in the game's first room");
        Expect.False(play.Session.Progress.Has("spacetime_check_fact"), "what had happened in the game is forgotten");
        Expect.True(samus.Inventory.Owns(Equipment.ChargeBeam) && samus.Inventory.IsOn(Equipment.PlasmaBeam), "she keeps her equipment");
        Expect.Equal(23, play.Samus.Inventory.Amount(Amounts.Missiles), "she keeps her Missiles");
        Expect.False(play.Session.Saves.Has(play.Session.Slot), "nothing is saved");
        for (int update = 0; update < 100; update++)
        {
            play.Step();
            Expect.True(play.Session.Mode == playing, $"the release after the reset fires nothing (update {update}, {play.Session.Mode.GetType().Name})");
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

    /// <summary>Plays on until play is back in control after the load and its arrival, and hands it back.</summary>
    private static PlayingMode PlayAgain(GlitchPlay play)
    {
        for (int update = 0; update < 400; update++)
        {
            if (play.Session.Mode is PlayingMode playing && update > 0)
                return playing;
            play.Step();
        }

        throw new CheckFailedException($"Play did not come back within 400 updates; the game is in {play.Session.Mode.GetType().Name}.");
    }
}
