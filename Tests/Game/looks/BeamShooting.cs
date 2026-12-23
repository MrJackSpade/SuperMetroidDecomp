using Engine.Input;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Looks;

/// <summary>Samus shooting a beam of her own in a long hall, for the checks of the looks of her beams' shots (#5311).</summary>
internal static class BeamShooting
{
    /// <summary>A long hall, shot along from its door.</summary>
    private const string Room = "rooms/crateria/statues_hallway.room";

    /// <summary>The door she comes into it by, and shoots away from.</summary>
    private const string Entry = "ToGreenPiratesShaft";

    /// <summary>The updates she holds her fire for, to charge it, where she charges.</summary>
    private const int Charging = 100;

    /// <summary>The updates a shot is waited for once she fires.</summary>
    private const int Waited = 30;

    /// <summary>
    /// Puts her in the hall with every piece of her equipment and of her beams <paramref name="beams"/> alone on, has her fire
    /// once, charged where <paramref name="charged"/>, and answers the room and the first look of the kind
    /// <typeparamref name="T"/> made in it; none where none was made within <see cref="Waited"/> updates.
    /// </summary>
    /// <typeparam name="T">The class of the look waited for, a node of the room at any depth.</typeparam>
    /// <param name="play">The game, just begun, with the check's mods on.</param>
    /// <param name="charged">Whether the shot is charged before it is let go.</param>
    /// <param name="beams">The beams switched on, by their equipment's names; none for the Power Beam.</param>
    public static (Room Room, T? Look) Fire<T>(ModPlaying play, bool charged, params string[] beams)
        where T : Node
    {
        Room room = Ready(play, charged, beams);
        for (int update = 0; update < Waited; update++)
        {
            Shoot(play, charged, update);
            Expect.True(play.Session.Mode is not Game.Menus.ModFailureMode, "play does not stop at a failure of the look");
            if (room.FindChildren("*", "", recursive: true, owned: false).OfType<T>().FirstOrDefault() is { } look)
                return (room, look);
        }

        return (room, null);
    }

    /// <summary>
    /// Has her fire as <see cref="Fire"/> does, and answers what the failure screen is told of the mod's failure play stops at;
    /// empty where play goes on for <see cref="Waited"/> updates.
    /// </summary>
    /// <param name="play">The game, just begun, with a mod on whose look fails.</param>
    /// <param name="charged">Whether the shot is charged before it is let go.</param>
    /// <param name="beams">The beams switched on, by their equipment's names; none for the Power Beam.</param>
    public static string FailureAsFired(ModPlaying play, bool charged, params string[] beams)
    {
        Ready(play, charged, beams);
        for (int update = 0; update < Waited; update++)
        {
            Shoot(play, charged, update);
            if (play.Session.Mode is Game.Menus.ModFailureMode failed)
                return Told(failed);
        }

        return "";
    }

    /// <summary>What <paramref name="failed"/>, the failure screen, is told of the failure it shows.</summary>
    /// <param name="failed">The screen in control, whose own fields are read.</param>
    /// <returns>The text of every field, with spaces between, to be looked through for the failure's words.</returns>
    public static string Told(Game.Menus.ModFailureMode failed) => string.Join(" ", typeof(Game.Menus.ModFailureMode)
        .GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(field => field.GetValue(failed)?.ToString()));

    /// <summary>Puts her in the hall with <paramref name="beams"/> alone on, her fire held until it is charged where <paramref name="charged"/>.</summary>
    /// <param name="play">The game she is put in the hall of.</param>
    /// <param name="charged">Whether her fire is held for <see cref="Charging"/> updates.</param>
    /// <param name="beams">The beams switched on, by their equipment's names.</param>
    private static Room Ready(ModPlaying play, bool charged, string[] beams)
    {
        Room room = play.Enter(Room, Entry);
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        foreach (string beam in new[] { Game.Data.Equipment.IceBeam, Game.Data.Equipment.WaveBeam, Game.Data.Equipment.Spazer, Game.Data.Equipment.PlasmaBeam })
            play.Session.Player.Inventory.Switch(beam, beams.Contains(beam));
        play.Run(2);
        if (charged)
        {
            for (int update = 0; update < Charging; update++)
                play.Session.Step(new GameInput([GameAction.Attack], update == 0 ? [GameAction.Attack] : []));
        }

        return room;
    }

    /// <summary>Plays the update <paramref name="update"/>, from nought, after she was made ready: fired, or let go of, on the first; a shot that lasts an update alone is looked for on the update it is fired.</summary>
    /// <param name="play">The game stepped, one update.</param>
    /// <param name="charged">Whether her fire was held till now, so that nothing held on the first update lets it go.</param>
    /// <param name="update">The update's number.</param>
    private static void Shoot(ModPlaying play, bool charged, int update) =>
        play.Session.Step(update == 0 && !charged ? new GameInput([GameAction.Attack], [GameAction.Attack]) : GameInput.None);
}
