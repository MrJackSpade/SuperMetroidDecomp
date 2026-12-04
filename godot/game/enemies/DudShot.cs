using Engine.Actors;
using Engine.Collision;
using Engine.Content;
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
public partial class DudShot : Projectile, IHasValues
{
    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The sound of a shot it stops, by name.</summary>
    [Export, DataValue("dud_sound")]
    public string DudSound { get; set; } = "";

    /// <inheritdoc/>
    public void ReadValues(DataNode data)
    {
    }

    /// <inheritdoc/>
    public override void _ValidateProperty(Godot.Collections.Dictionary property) => DataValues.Validate(this, property);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room) => DataValues.Fill(this, room.Content);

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
        if (DudSound.Length > 0)
            Room.Session.Sounds.Request(DudSound, channel: "enemies");
        return hit.Carries(new HitKind(HitKinds.Plasma)) ? HitResult.Ignored : base.TakeHit(hit, part);
    }
}
