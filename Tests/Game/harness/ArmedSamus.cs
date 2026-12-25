using Engine.Core;
using Game.Schemes;

namespace Game.Tests;

/// <summary>What a check arms the controls with, and reads them armed with, by the Samus it plays: she knows nothing of it herself (<see cref="Armament"/>).</summary>
public static class ArmedSamus
{
    /// <summary>What the controls are armed with, by name; empty for the beam alone.</summary>
    /// <param name="samus">The Samus in play.</param>
    public static string Armed(this Samus samus) => Of(samus).Selected;

    /// <summary>What is shown as armed.</summary>
    /// <param name="samus">The Samus in play.</param>
    public static string ShownArmed(this Samus samus) => Of(samus).Shown;

    /// <summary>Arms the controls with <paramref name="item"/>; empty for the beam alone.</summary>
    /// <param name="samus">The Samus in play.</param>
    /// <param name="item">The item, which she must have.</param>
    public static void Arm(this Samus samus, string item) => Of(samus).Select(item);

    /// <summary>The armed state of the session she is played in.</summary>
    private static Armament Of(Samus samus)
    {
        ArgumentNullException.ThrowIfNull(samus);
        GameSession session = samus.Room.Session;
        return session.Service<SamusSchemes>().Armed(session);
    }
}
