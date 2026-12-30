using Engine.Core;
using Game.Data;

namespace Game.Saves;

/// <summary>The save a completed game leaves (#4619).</summary>
public static class CompletedGame
{
    /// <summary>
    /// Makes the game's save as though she had saved in her gunship and the game were completed: its last save, from
    /// before Mother Brain was beaten, so she can be fought again from it, resumed in the gunship, everything she
    /// carries refilled as the gunship refills it, that it was saved there remembered as a save there remembers it, and
    /// the game's completion recorded.
    /// </summary>
    /// <param name="session">The session whose game is completed.</param>
    public static void SaveAtShip(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        SaveData saved = session.Saves.Read(session.Slot);
        saved.Room = Gunship.Room;
        saved.EntryPoint = Gunship.EntryPoint;
        foreach ((string amount, int most) in saved.Capacities)
            saved.Amounts[amount] = most;
        saved.Facts = [.. saved.Facts.Union([SaveData.SavedAtFact(Gunship.EntryPoint), StoryEvents.GameCompleted]).Order(StringComparer.Ordinal)];
        session.Saves.Write(session.Slot, saved);
    }
}
