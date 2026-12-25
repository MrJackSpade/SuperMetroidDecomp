using Engine.Actors;
using Engine.Input;
using Engine.Tests;
using Engine.World;
using Game.Objects;

namespace Game.Tests;

/// <summary>Maridia's glass tube broken, for what is drawn of it.</summary>
internal static class GlassTubeRuns
{
    /// <summary>How long the tube cracks before it bursts, in updates.</summary>
    public const int Cracking = 50;

    /// <summary>
    /// Puts Samus in the tube's room by its left end, lays a power bomb against the tube, and has her move once its blast is done,
    /// which starts the tube cracking, a frame drawn each update: answers the room and the tube, the update after she moved.
    /// </summary>
    /// <param name="play">A game just begun, with the mod on or off.</param>
    public static (Room Room, GlassTube Tube) Cracked(PlayedGame play)
    {
        Room room = play.Enter("rooms/maridia/glass_tunnel.room", "ToWestTunnel");
        play.Frames(2);
        GlassTube tube = room.GetChildren().OfType<GlassTube>().Single();
        play.LayPowerBomb();
        play.Frames(1);
        for (int update = 0; room.GetChildren().OfType<PowerBomb>().Any(); update++)
        {
            Expect.True(update < 2000, "the power bomb is gone");
            play.Frames(1);
        }

        play.Frames(2);
        play.Frames(1, GameAction.Right);
        Expect.True(room.GetChildren().OfType<Effect>().Any(effect => effect.LookName == "crack"), "the tube cracks");
        return (room, tube);
    }
}
