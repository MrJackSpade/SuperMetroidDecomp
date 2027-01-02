using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>The special attacks: which beam's she can let loose, what it costs, and its four lights put out.</content>
public partial class Samus
{
    /// <summary>
    /// The special attacks, by the one beam she must carry for each: the data file of the shot of its four lights.
    /// </summary>
    public virtual IReadOnlyDictionary<string, string> SpecialAttackShots => Values.SpecialAttacks ?? (IReadOnlyDictionary<string, string>)ReadOnlyDictionary<string, string>.Empty;

    /// <summary>
    /// The special attacks whose last two lights are shots of their own, by the beam: the data file of that shot.
    /// </summary>
    public virtual IReadOnlyDictionary<string, string> SpecialAttackTrailShots => Values.SpecialAttackTrails;

    /// <summary>
    /// The beam whose special attack she can let loose: she must carry just one of the wave, ice, spazer and plasma
    /// beams. Null when she carries none of them or more than one.
    /// </summary>
    /// <returns>The beam's name; null for none.</returns>
    protected virtual string? SpecialAttackBeam()
    {
        string[] carried = [.. new[] { Abilities.WaveShots, Abilities.IceShots, Abilities.SpazerShots, Abilities.PlasmaShots }.Where(Inventory.Can)];
        return carried.Length == 1 && SpecialAttackShots.ContainsKey(carried[0]) ? carried[0] : null;
    }

    /// <summary>
    /// Spends a power bomb on a special attack, as the cartridge spends it before the attack is tried, and puts the
    /// attack's lights out: the charge is forgotten when they go. With none to spend the attack is had for nothing, as
    /// the cartridge's count stops at nought; with none left the last of them is used, whether or not the lights went.
    /// </summary>
    /// <param name="beam">The one beam she carries, as <see cref="SpecialAttackBeam"/> gives it.</param>
    protected virtual void LetLooseSpecialAttack(string beam)
    {
        Inventory.Spend(Amounts.PowerBombs, 1);
        if (PutOutSpecialAttack(beam))
            ForgetCharge();
        if (Inventory.Amount(Amounts.PowerBombs) == 0)
            foreach (ISamusFollower follower in Followers)
                follower.RanOut(Amounts.PowerBombs);
    }

    /// <summary>
    /// The special attack of <paramref name="beam"/> puts its four lights out about her, each taking the place of its
    /// part among her shots: an attack with a trailing pair lets its last two loose as that shot. It sets her wait to
    /// that of her beams' charged shot and sounds. False, and nothing put out, where its kind is refused while a light
    /// of its own holds the first place (<see cref="SpecialAttack.RefusedBy"/>).
    /// </summary>
    /// <param name="beam">The beam whose attack it is, a key of <see cref="SpecialAttackShots"/>.</param>
    /// <returns>Whether it was put out.</returns>
    public virtual bool PutOutSpecialAttack(string beam)
    {
        ShotType shot = ShotType.Read(Room.Content, SpecialAttackShots[beam]);
        ShotType trailing = SpecialAttackTrailShots.TryGetValue(beam, out string? trail) ? ShotType.Read(Room.Content, trail) : shot;
        var lights = new SpecialAttack[4];
        for (int part = 0; part < lights.Length; part++)
        {
            lights[part] = (part < 2 ? shot : trailing).Launch(Position, PixelVelocity.Zero, HitSide.Player, this, this) as SpecialAttack
                ?? throw new InvalidOperationException($"The special attack of \"{beam}\" has a shot that is not a special attack's.");
        }

        // The lights hold places among her shots alone: one holding the first is the light at the first of them.
        SpecialAttack? first = Room.Projectiles.OfType<SpecialAttack>().FirstOrDefault(light => !Room.IsLeaving(light) && ShotPlaces.PlaceOf(light) == 0);
        if (lights[0].RefusedBy(first))
        {
            foreach (SpecialAttack unused in lights)
                unused.Free();
            return false;
        }

        for (int part = 0; part < lights.Length; part++)
        {
            lights[part].Begin(part, Facing == Facing.Right, lights, Values);

            // The leading pair become the trailing pair's shot as they start to fall, as the cartridge's do.
            if (part < 2 && !ReferenceEquals(trailing, shot))
                lights[part].FallAs(trailing);

            // Each light takes the place of its part among her shots, the first four: a shot there, flying or burst,
            // is gone without a sound.
            ShotPlaces.TakePlace(ShotsPool, part, lights[part], Room);
            Room.Spawn(lights[part]);
        }

        // Her shots are counted as the attack's lights alone, whatever else of hers is out, as the cartridge's attack
        // puts its count of her shots at four: one still out is counted off it as it ends all the same.
        ShotPlaces.CountPlacesAs(ShotsPool, lights.Length);
        if (shot.Sound.Length > 0)
            Room.Sounds.Request(shot.Sound, channel: "weapons");

        // The attack sets her wait to that of her beams' charged shot, whatever it stood at.
        Weapons.SetWait(Weapons.Named(Arsenal.Beam).CooldownFor(Inventory, charged: true));
        return true;
    }
}
