using Engine.Actors;
using Game.Data;

namespace Game.Assists;

/// <summary>
/// The hyper beam switched on and off at will, a tester's tool on the debug page. As the glitch beams are
/// (<see cref="GlitchBeams"/>), it is a hold on her switches: nothing of what she owns or has switched changes, so nothing of it
/// is in a save, and switched off her beams are as they were. It takes the place of a glitch beam that is on, and one of them
/// its. In her last fight, where the hyper beam is given her, switching it off holds it off.
/// </summary>
public static class HyperBeamAssist
{
    /// <summary>Her beams as the hyper beam's gift leaves them (<see cref="DrainedState.GiveHyperBeam"/>).</summary>
    private static readonly Dictionary<string, bool> Held = new(StringComparer.Ordinal)
    {
        [Equipment.HyperBeam] = true, [Equipment.ChargeBeam] = true, [Equipment.WaveBeam] = true, [Equipment.PlasmaBeam] = true,
        [Equipment.IceBeam] = false, [Equipment.Spazer] = false,
    };

    /// <summary>Whether her beam is the hyper beam now, by this or by the game's own gift.</summary>
    /// <param name="inventory">What Samus carries.</param>
    public static bool IsOn(Inventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return inventory.IsOn(Equipment.HyperBeam);
    }

    /// <summary>Switches it on, or off.</summary>
    /// <param name="inventory">What Samus carries, whose switches are held.</param>
    /// <param name="on">Whether to switch it on.</param>
    public static void Switch(Inventory inventory, bool on)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        inventory.HoldSwitches(on ? Held : new Dictionary<string, bool>());
        if (!on && IsOn(inventory))
            inventory.HoldSwitches(new Dictionary<string, bool> { [Equipment.HyperBeam] = false });
    }
}
