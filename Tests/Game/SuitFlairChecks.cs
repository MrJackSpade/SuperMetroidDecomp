using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests;

/// <summary>
/// A suit put on her piece by piece, and its message held until it is on: the message once the light has put the suit on and its
/// wait has run, her picture shown from where she stood, and she held where the cartridge puts her all along; and with play held to
/// the cartridge's (<see cref="Settings.CartridgePlay"/>), the message as she takes the suit, and every update as the cartridge has it.
/// </summary>
public sealed class SuitFlairChecks
{
    /// <summary>Play in the Varia Suit's room, left of its pedestal, held to the cartridge's or not.</summary>
    private static GlitchPlay Play(bool held) => new("rooms/brinstar/varia_suit.room", PixelPosition.FromWhole(92, 132), Facing.Right,
        tasSync: held);

    /// <summary>Whether a message has been asked for or is showing: play has stopped for it.</summary>
    private static bool MessageUp(GlitchPlay play) => play.Session.HasMessageWaiting || play.Session.Mode is not PlayingMode;

    /// <summary>Her picture's offset from where she is.</summary>
    private static Vector2 Shown(GlitchPlay play) => play.Samus.GetNode<Node2D>("Visual").Position;

    /// <summary>Has her shoot the shell the suit lies in, then walk right until the suit is hers.</summary>
    private static void TakeSuit(GlitchPlay play)
    {
        // She lands first, so the shot is level with the shell.
        play.Steps(34);
        play.Step(GameAction.Attack);
        play.Steps(25);
        for (int update = 0; update < 600; update++)
        {
            play.Step(GameAction.Right);
            if (play.Samus.Inventory.Owns(Data.Equipment.VariaSuit))
                return;
        }

        throw new CheckFailedException($"She never took the Varia Suit; she is at {play.Samus.Position}.");
    }

    [Check]
    public void HeldToTheCartridgeTheMessageComesAsSheTakesTheSuitAndTheLightLastsAsTheCartridgesDoes()
    {
        using GlitchPlay play = Play(held: true);
        TakeSuit(play);
        Expect.True(MessageUp(play), "the message is asked for as she takes the suit");

        // The message closes, and the light puts the suit on and lets her go at once, no wait after it.
        int lit = 0;
        for (int update = 0; update < 2000 && (lit == 0 || play.Samus.State is CollectingSuitState); update++)
        {
            play.Step(update % 20 == 0 ? [GameAction.Confirm] : []);
            lit += play.Samus.State is CollectingSuitState && !play.Samus.SuitLight.IsDone ? 1 : 0;
        }

        Expect.True(lit > 0 && play.Samus.State is StandingForwardState && play.Samus.SuitLight.IsDone, $"the light ran {lit} updates and let her go: {play.Samus.State.GetType().Name}");
        Expect.False(MessageUp(play), "no other message comes");
    }

    [Check]
    public void TheSuitIsPutOnFirstAndTheMessageComesItsWaitAfterTheLight()
    {
        using GlitchPlay play = Play(held: false);
        TakeSuit(play);
        PixelPosition put = play.Samus.Position;
        Expect.False(MessageUp(play), "no message as she takes the suit");
        // On the update she is put by the pedestal she is still shown where she stood, not for one frame where she was put.
        Expect.True(Shown(play).X <= -1, $"her picture is left of where she was put, where she stood, at {Shown(play)}");

        int lit = 0;
        while (!play.Samus.SuitLight.IsDone)
        {
            Expect.True(++lit < 2000, "the light goes out");
            play.Step();
            Expect.False(MessageUp(play), $"no message while the light shows, update {lit}");
            Expect.Equal(put, play.Samus.Position);
        }

        int waited = 0;
        while (!MessageUp(play))
        {
            Expect.True(++waited < 600, "the message comes");
            play.Step();
            Expect.Equal(put, play.Samus.Position);
        }

        Expect.Equal(play.Samus.SuitLight.MessageAfter, waited);
        Expect.Equal(Vector2.Zero, Shown(play));
    }

    /// <summary>The sounds the light names are the extractor's, made from the ROM.</summary>
    [Check]
    public void TheSoundsItsLightNamesAreInstalledFromTheRom()
    {
        foreach (string sound in (string[])["suit_light_rise", "suit_light_piece", "suit_light_closes"])
            Expect.True(Engine.Content.ContentLibrary.ForProject().Has($"sounds/{sound}.ogg"), $"the sound {sound} is installed");
    }
}
