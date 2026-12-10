using Engine.Core;
using Game.Settings;

namespace Game;

/// <summary>Controller vibration for the game's own impacts, when the player leaves it on.</summary>
public static class Haptics
{
    /// <summary>Vibrates every connected controller for a moment: <paramref name="weak"/> and <paramref name="strong"/> are from none to one, and <paramref name="seconds"/> is how long.</summary>
    public static void Pulse(GameSession session, float weak, float strong, float seconds)
    {
        if (session is null || !PlayerSettings.Rumble.In(session.Settings) || seconds <= 0f)
            return;

        foreach (int device in Godot.Input.GetConnectedJoypads())
        {
            Godot.Input.StartJoyVibration(
                device,
                Math.Clamp(weak, 0f, 1f),
                Math.Clamp(strong, 0f, 1f),
                seconds);
        }
    }
}
