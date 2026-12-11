using Engine.Actors;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's cooldowns (#4819), the REDUX page's WEAPON COOLDOWN: Redux's waits after her beams' and missiles'
/// shots, and the weapon's own where Redux writes none.
/// </summary>
public sealed class ReduxCooldownChecks
{
    /// <summary>
    /// Redux's waits by her beams switched on: ten without spazer or plasma, eleven with spazer, twelve with plasma,
    /// pressed or held; spazer and plasma together, the Hyper Beam and a charged shot keep their own.
    /// </summary>
    [Check]
    public void ReduxsBeamWaitsGoByHerBeams()
    {
        using var play = ReduxPhysicsChecks.Play("redux_beam_waits");
        Samus samus = play.Samus;
        Inventory inventory = samus.Inventory;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam);
        string Waits() => $"{ReduxCooldown.WaitAfter(beam, inventory, charged: false)}/{ReduxCooldown.HeldWaitAfter(beam, inventory)}";

        Expect.Equal("10/10", Waits());
        foreach (string equipment in new[] { Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam, Equipment.HyperBeam })
        {
            inventory.Grant(equipment);
            inventory.Switch(equipment, on: false);
        }

        inventory.Switch(Equipment.WaveBeam, on: true);
        inventory.Switch(Equipment.IceBeam, on: true);
        Expect.Equal("10/10", Waits());
        inventory.Switch(Equipment.Spazer, on: true);
        Expect.Equal("11/11", Waits());
        inventory.Switch(Equipment.Spazer, on: false);
        inventory.Switch(Equipment.PlasmaBeam, on: true);
        Expect.Equal("12/12", Waits());
        Expect.Equal(beam.CooldownFor(inventory, charged: true), ReduxCooldown.WaitAfter(beam, inventory, charged: true));

        inventory.Switch(Equipment.Spazer, on: true);
        Expect.Equal($"{beam.CooldownFor(inventory, charged: false)}/{beam.HeldCooldownFor(inventory)}", Waits());
        inventory.Switch(Equipment.Spazer, on: false);
        inventory.Switch(Equipment.HyperBeam, on: true);
        Expect.Equal($"{beam.CooldownFor(inventory, charged: false)}/{beam.HeldCooldownFor(inventory)}", Waits());
    }

    /// <summary>Redux's missiles wait eight updates and its Super Missiles ten; the bombs keep their own.</summary>
    [Check]
    public void ReduxsMissileWaitsAreThePatchs()
    {
        using var play = ReduxPhysicsChecks.Play("redux_missile_waits");
        Samus samus = play.Samus;
        Expect.Equal(8, ReduxCooldown.WaitAfter(samus.Weapons.Named(Arsenal.Missile), samus.Inventory, charged: false));
        Expect.Equal(10, ReduxCooldown.WaitAfter(samus.Weapons.Named(Arsenal.SuperMissile), samus.Inventory, charged: false));
        WeaponStats bomb = samus.Weapons.Named(Arsenal.Bomb);
        Expect.Equal(bomb.CooldownFor(samus.Inventory, charged: false), ReduxCooldown.WaitAfter(bomb, samus.Inventory, charged: false));
    }

    /// <summary>Her waits are Redux's only with WEAPON COOLDOWN on and TAS SYNC off, and the cartridge's otherwise.</summary>
    [Check]
    public void HerWaitsAreReduxsWithTheOptionOn()
    {
        using var play = ReduxPhysicsChecks.Play("redux_waits_option");
        Samus samus = play.Samus;
        WeaponStats beam = samus.Weapons.Named(Arsenal.Beam), missile = samus.Weapons.Named(Arsenal.Missile);
        Expect.Equal("15 25 10", $"{samus.CooldownAfter(beam, charged: false)} {samus.HeldCooldownAfter(beam)} {samus.CooldownAfter(missile, charged: false)}");
        PlayerSettings.ReduxCooldown.Set(play.Session.Options.Settings, true);
        Expect.Equal("10 10 8", $"{samus.CooldownAfter(beam, charged: false)} {samus.HeldCooldownAfter(beam)} {samus.CooldownAfter(missile, charged: false)}");
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, true);
        Expect.Equal("15 25 10", $"{samus.CooldownAfter(beam, charged: false)} {samus.HeldCooldownAfter(beam)} {samus.CooldownAfter(missile, charged: false)}");
    }
}
