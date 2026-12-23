using Engine.World;

namespace Game.Rooms;

/// <summary>
/// The rhythm every lasting quake of the cartridge rumbles in (<see cref="QuakeRumble"/>): rising lava and acid have
/// it, and the statues' hall as its way down opens.
/// </summary>
/// <remarks>
/// Each wait is lengthened by nought to three updates, by two digits of the last number chance gave, and by one more
/// besides: the cartridge adds that one for a save file whose history holds anything, a completed game or a start
/// that found no saved game; and every save file that play can make holds one or the other from its first start on.
/// Whoever steps the rumble says where the two digits lie: the number's lowest, or the lowest of its high half for a
/// quake stepped once lava or acid has stirred the number on the same move, which changes its halves round.
/// </remarks>
internal static class CartridgeRumble
{
    /// <summary>The waits between rumbles, in updates, taken in turn and round again.</summary>
    private static readonly int[] Waits = [1, 3, 2, 1, 1, 2, 2, 1];

    /// <summary>A rumble in the cartridge's rhythm, from its start.</summary>
    public static QuakeRumble New() => new(Waits, extraWait: 1, chanceDigits: 2);
}
