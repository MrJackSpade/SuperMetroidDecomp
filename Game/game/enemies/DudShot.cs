using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A still shot of an enemy's that her shots cannot destroy, as the cartridge's indestructible dud is: it does not
/// move itself, the enemy that fired it placing it; it touches Samus; and it stops her beams and missiles with the
/// dud's sound and takes nothing from them, in the room's pass of her shots against the enemies' shots. A plasma shot
/// goes on through it, sounding the dud all the same; a bomb and what she strikes with her body never meet it. An enemy
/// whose shot meets Samus and her shots only some of the time says when (<see cref="Meets"/>).
/// </summary>
[ModOverridable]
public partial class DudShot : ValuedProjectile<DudShotValues>
{
    /// <summary>Whether it meets Samus and her shots on this update.</summary>
    protected virtual bool Meets => true;

    /// <inheritdoc/>
    protected override bool DeliversHitNow => Meets;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => Meets && side != Side && !HasEnded;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // It is met only by her beams and missiles: never by a bomb, nor by what she strikes with her body.
        if (!hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]))
            return HitResult.Ignored;
        if (Values.DudSound.Length > 0)
            Room.Session.Sounds.Request(Values.DudSound, channel: "enemies", from: this);
        return hit.Carries(new HitKind(HitKinds.Plasma)) ? HitResult.Ignored : base.TakeHit(hit, part);
    }
}
