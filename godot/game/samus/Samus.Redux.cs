using Engine.Actors;
using Game.Settings;

namespace Game;

/// <summary>
/// Super Metroid Redux's cooldowns (#4819), the REDUX page's WEAPON COOLDOWN: how long her beams and missiles wait
/// between shots. It holds only while its option does (<see cref="ReduxCooldown.Holds"/>); otherwise she waits as on
/// the cartridge. Redux's physics are a physics profile, a mod (#4859, <see cref="Rules"/>).
/// </summary>
public partial class Samus
{
    /// <summary>Whether Redux's cooldowns hold for her now.</summary>
    public bool IsOnReduxCooldown => ReduxCooldown.Holds(Room.Session);

    /// <summary>The wait after a shot: under Redux's cooldowns, Redux's (<see cref="ReduxCooldown.WaitAfter"/>).</summary>
    protected internal override int CooldownAfter(WeaponStats weapon, bool charged) =>
        IsOnReduxCooldown ? ReduxCooldown.WaitAfter(weapon, Inventory, charged) : base.CooldownAfter(weapon, charged);

    /// <summary>The wait after a shot fired by holding: under Redux's cooldowns, Redux's (<see cref="ReduxCooldown.HeldWaitAfter"/>).</summary>
    protected internal override int HeldCooldownAfter(WeaponStats weapon) =>
        IsOnReduxCooldown ? ReduxCooldown.HeldWaitAfter(weapon, Inventory) : base.HeldCooldownAfter(weapon);
}
