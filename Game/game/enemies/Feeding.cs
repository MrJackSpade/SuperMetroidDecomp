using Engine.Actors;
using Engine.World;

namespace Game.Enemies;

/// <summary>What the enemies that feed on Samus share: when the sound of their feeding is asked for.</summary>
internal static class Feeding
{
    /// <summary>
    /// Whether the feeding sound is asked for on this update: on the last of every <paramref name="every"/> of the
    /// room's enemy turns, as the cartridge goes by its count of frames, and only while she has at least
    /// <paramref name="leastEnergy"/> energy.
    /// </summary>
    public static bool SoundIsDue(Room room, int every, int leastEnergy) =>
        room.Session.EnemyPasses % every == every - 1 && room.Player.Inventory.Amount(Inventory.Energy) >= leastEnergy;
}
