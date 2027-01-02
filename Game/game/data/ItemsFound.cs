namespace Game.Data;

/// <summary>
/// How many of the hundred things to find are held: each tank and expansion, and each piece of equipment and beam that
/// is found rather than given. The ending says it as a share, and a saved game's card does.
/// </summary>
public static class ItemsFound
{
    /// <summary>How much of an ammunition one expansion adds.</summary>
    private const int PerExpansion = 5;

    /// <summary>The equipment and beams that are found: the sixteen upgrades.</summary>
    public static IReadOnlyList<string> Upgrades { get; } =
    [
        Equipment.VariaSuit, Equipment.SpringBall, Equipment.MorphBall, Equipment.ScrewAttack, Equipment.GravitySuit,
        Equipment.HiJumpBoots, Equipment.SpaceJump, Equipment.Bombs, Equipment.SpeedBooster, Equipment.GrappleBeam,
        Equipment.XrayScope, Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam, Equipment.ChargeBeam,
    ];

    /// <summary>How many of them <paramref name="inventory"/> holds.</summary>
    /// <param name="inventory">What the player carries, its tanks and expansions counted by how much of each amount it can hold.</param>
    public static int In(Engine.Actors.Inventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return In(inventory.Capacity, inventory.Owns);
    }

    /// <summary>How many of them are held by what <paramref name="capacity"/> and <paramref name="owns"/> say, as a saved game's.</summary>
    /// <param name="capacity">How much of an amount can be held, by the amount's name.</param>
    /// <param name="owns">Whether a piece of equipment is held, by its name.</param>
    public static int In(Func<string, int> capacity, Func<string, bool> owns)
    {
        ArgumentNullException.ThrowIfNull(capacity);
        int count = capacity(Amounts.Energy) / Tank.Energy + capacity(Amounts.ReserveEnergy) / Tank.Energy
            + capacity(Amounts.Missiles) / PerExpansion + capacity(Amounts.SuperMissiles) / PerExpansion + capacity(Amounts.PowerBombs) / PerExpansion;
        return Math.Clamp(count + Upgrades.Count(owns), 0, 100);
    }
}
