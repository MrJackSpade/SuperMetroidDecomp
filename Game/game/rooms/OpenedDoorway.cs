using Engine.World;

namespace Game.Rooms;

/// <summary>
/// A doorway the cartridge has walled up, standing open from the room's setting up on, in a world that leads Samus through
/// it: Mother Brain's way out before her death has opened it, and the first escape room's way back to her. Map Rando
/// opens both (its <c>mb_left_entrance.asm</c> and <c>patch.rs</c>).
/// </summary>
/// <remarks>Its patch is the one that opens the doorway (<see cref="SetupPatch.Patch"/>).</remarks>
public partial class OpenedDoorway : SetupPatch
{
}
