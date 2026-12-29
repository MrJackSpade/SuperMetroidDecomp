using Engine.World;

namespace Game.Rooms;

/// <summary>The bubbling of lava (<see cref="LiquidBubbling"/>), its sound chosen as the cartridge chooses it.</summary>
/// <remarks>
/// The first move after the room is set up only starts the count, as it only starts the cartridge's liquid. The
/// cartridge chooses by the number as it stood before lava stirred it on the same move, and the stir has changed its
/// halves round since: the digits it chose by are now the lowest of the high half.
/// </remarks>
public partial class LavaBubbling : LiquidBubbling
{
    /// <summary>The bubbling, of lava until a room says otherwise.</summary>
    public LavaBubbling() => Liquids = [Game.Data.Liquids.Lava];

    /// <summary>Where the digits the cartridge chose by lie once lava has stirred the number: the high half's lowest.</summary>
    protected override int ChoiceAt => 8;
}
