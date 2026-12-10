using Engine.Actors;
using Engine.Core;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// Super Metroid Redux's cooldowns (#4819), the REDUX page's WEAPON COOLDOWN: how long her beams and missiles wait between
/// shots under the Redux patch's default build (ShadowOne333/Super-Metroid-Redux, <c>code/misc.asm</c>), each with the
/// address the patch writes it at. Off by default, and set aside under TAS SYNC (<see cref="CartridgePlay"/>).
/// </summary>
/// <remarks>
/// The cartridge reads a beam's waits from tables by its beams switched on, a bit each: wave 1, ice 2, spazer 4,
/// plasma 8. Redux writes the twelve the cartridge's beams can be; spazer and plasma together, and the Hyper Beam,
/// are not among them, and keep their own.
/// </remarks>
public static class ReduxCooldown
{
    /// <summary>Whether Redux's cooldowns hold in <paramref name="session"/>: the option is on and TAS SYNC is not.</summary>
    public static bool Holds(GameSession session) => CartridgePlay.Allows(session, PlayerSettings.ReduxCooldown);

    /// <summary>
    /// The wait after a beam's shot fired by a press, and after one fired by holding, by the beams switched on: ten
    /// updates for the beams without spazer or plasma, eleven with spazer, twelve with plasma, in place of fifteen
    /// (twelve for plasma and ice) and twenty-five ($90:C254, $90:C283).
    /// </summary>
    private static readonly int[] BeamWaits = [0x0A, 0x0A, 0x0A, 0x0A, 0x0B, 0x0B, 0x0B, 0x0B, 0x0C, 0x0C, 0x0C, 0x0C];

    /// <summary>The wait after a Missile: eight updates in place of ten ($90:C27B).</summary>
    public const int MissileWait = 0x08;

    /// <summary>The wait after a Super Missile: ten updates in place of twenty ($90:C27C).</summary>
    public const int SuperMissileWait = 0x0A;

    /// <summary>
    /// The wait after a shot of <paramref name="weapon"/> fired by a player carrying <paramref name="inventory"/>, by a
    /// press: Redux's for an uncharged beam it writes and for the missiles, and the weapon's own for the rest, a charged
    /// shot and the bombs among them.
    /// </summary>
    public static int WaitAfter(WeaponStats weapon, Inventory inventory, bool charged) => weapon.Name switch
    {
        _ when charged => weapon.CooldownFor(inventory, charged),
        Arsenal.Missile => MissileWait,
        Arsenal.SuperMissile => SuperMissileWait,
        Arsenal.Beam when WrittenBeams(inventory, out int beams) => BeamWaits[beams],
        _ => weapon.CooldownFor(inventory, charged),
    };

    /// <summary>
    /// The wait after a shot of <paramref name="weapon"/> fired by holding: Redux's for a beam it writes, and the
    /// weapon's own for the rest.
    /// </summary>
    public static int HeldWaitAfter(WeaponStats weapon, Inventory inventory) =>
        weapon.Name == Arsenal.Beam && WrittenBeams(inventory, out int beams) ? BeamWaits[beams] : weapon.HeldCooldownFor(inventory);

    /// <summary>
    /// Whether the beams switched on in <paramref name="inventory"/> are among those Redux writes, and their place in
    /// its tables, <paramref name="beams"/>.
    /// </summary>
    private static bool WrittenBeams(Inventory inventory, out int beams)
    {
        beams = (inventory.IsOn(Equipment.WaveBeam) ? 1 : 0) | (inventory.IsOn(Equipment.IceBeam) ? 2 : 0)
            | (inventory.IsOn(Equipment.Spazer) ? 4 : 0) | (inventory.IsOn(Equipment.PlasmaBeam) ? 8 : 0);
        return !inventory.IsOn(Equipment.HyperBeam) && beams < BeamWaits.Length;
    }
}
