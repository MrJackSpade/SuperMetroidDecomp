using Engine.Content;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// The shot a weapon fires while a particular set of equipment is switched on, in place of its own: its damage, its
/// kinds, its cooldown and the projectiles it launches, plain and charged.
/// </summary>
/// <remarks>
/// Beyond what the weapon's own example shows, a variant may give "sound" and "charged_sound" where its shots sound
/// their own way, "held_cooldown" where holding repeats it at its own pace, and "charges": false where the weapon
/// does not charge while the variant applies, "fires_on_release": true where a shot is fired as the attack is let go
/// rather than as it is pressed, "fires_when_charged": true where its charged shot is fired as the charge becomes full,
/// with no release, and "charged_damage" where its charged shot's damage is its own rather
/// than its damage times the weapon's. A shot of a variant may give "scene" where its projectile is one of a class of
/// its own (<see cref="WeaponShot.Scene"/>).
/// </remarks>
/// <param name="When">The equipment that must all be switched on for this variant to apply.</param>
/// <param name="Damage">The damage of its hit.</param>
/// <param name="Kinds">The kinds its hit carries.</param>
/// <param name="Cooldown">How many updates must pass after a shot; null for the weapon's own.</param>
/// <param name="Shots">The projectiles a plain shot launches.</param>
/// <param name="ChargedShots">The projectiles a charged shot launches.</param>
/// <param name="HeldCooldown">How many updates must pass after a shot fired by holding the attack; null for the weapon's own.</param>
/// <param name="Sound">The sound of a shot, by name; empty for the weapon's own.</param>
/// <param name="ChargedSound">The sound of a charged shot, by name; empty for the weapon's own.</param>
/// <param name="Charges">Whether the weapon can charge while this variant applies.</param>
/// <param name="ChargedDamage">The damage of its charged hit, where it is its own; null for its damage times the weapon's.</param>
/// <param name="FiresOnRelease">
/// Whether a shot is fired as the attack is let go, charged if the charge is full and plain otherwise, and none as it is
/// pressed.
/// </param>
/// <param name="FiresWhenCharged">
/// Whether its charged shot is fired as the charge becomes full, the attack still held, and nothing more until it is let go.
/// </param>
public sealed record WeaponVariant(
    IReadOnlyList<string> When,
    int Damage,
    IReadOnlyList<HitKind> Kinds,
    int? Cooldown,
    IReadOnlyList<WeaponShot> Shots,
    IReadOnlyList<WeaponShot> ChargedShots,
    int? HeldCooldown = null,
    string Sound = "",
    string ChargedSound = "",
    bool Charges = true,
    int? ChargedDamage = null,
    bool FiresOnRelease = false,
    bool FiresWhenCharged = false)
{
    /// <summary>Reads a variant from a weapon's data file. A shot that gives no projectile uses <paramref name="weaponProjectile"/>.</summary>
    public static WeaponVariant Read(DataNode data, ProjectileSettings weaponProjectile)
    {
        IReadOnlyList<WeaponShot> Shots(string name) => data.List(name).Select(shot => new WeaponShot(
            shot.Has("side") ? shot.Int("side") : 0,
            shot.Has("projectile") ? ProjectileSettings.Read(shot.Get("projectile")) : weaponProjectile,
            shot.Has("scene") ? shot.Text("scene") : "")).ToList();

        IReadOnlyList<WeaponShot> shots = data.Has("shots") ? Shots("shots") : [new WeaponShot(0, weaponProjectile)];
        var variant = new WeaponVariant(
            data.List("when").Select(equipment => equipment.AsText()).ToList(),
            data.Int("damage"),
            data.List("kinds").Select(kind => new HitKind(kind.AsText())).ToList(),
            data.Has("cooldown") ? data.Int("cooldown") : null,
            shots,
            data.Has("charged_shots") ? Shots("charged_shots") : shots,
            data.Has("held_cooldown") ? data.Int("held_cooldown") : null,
            data.Has("sound") ? data.Text("sound") : "",
            data.Has("charged_sound") ? data.Text("charged_sound") : "",
            !data.Has("charges") || data.Flag("charges"),
            data.Has("charged_damage") ? data.Int("charged_damage") : null,
            data.Has("fires_on_release") && data.Flag("fires_on_release"),
            data.Has("fires_when_charged") && data.Flag("fires_when_charged"));
        if (variant.Damage < 0 || variant.ChargedDamage < 0 || variant.Kinds.Count == 0 || variant.Shots.Count == 0 || variant.ChargedShots.Count == 0)
            throw data.Problem("gives a negative damage, a hit that carries no kind, or no projectile to launch");
        return variant;
    }
}
