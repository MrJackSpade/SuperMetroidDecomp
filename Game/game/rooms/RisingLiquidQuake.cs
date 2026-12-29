using Engine.World;

namespace Game.Rooms;

/// <summary>
/// The quake of rising lava and acid (<see cref="LiquidQuake"/>), its rumble heard in the uneven rhythm every lasting
/// quake of the cartridge's has (<see cref="CartridgeRumble"/>).
/// </summary>
/// <remarks>
/// The cartridge lengthens its waits by the number as it stood before the liquid stirred it on the same move, and the
/// stir has changed its halves round since: the digits it goes by are now the lowest of the high half.
/// </remarks>
public partial class RisingLiquidQuake : LiquidQuake
{
    /// <summary>Where the digits the cartridge lengthens a wait by lie once the liquid has stirred the number: the high half's lowest.</summary>
    private const int StirredChanceAt = 8;

    /// <summary>The quake, of lava and of acid until a room says otherwise.</summary>
    public RisingLiquidQuake() => Liquids = [Game.Data.Liquids.Lava, Game.Data.Liquids.Acid];

    /// <inheritdoc/>
    protected override QuakeRumble NewRumble() => CartridgeRumble.New();

    /// <inheritdoc/>
    protected override int ChanceAt => StirredChanceAt;
}
