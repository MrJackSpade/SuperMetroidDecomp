using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One segment of Botwoon's body: one of his shots, as the cartridge's is, holding one of the room's places for what
/// enemies launch. It does not move itself: Botwoon puts it where his trail has it, each update he moves, and shows it
/// himself. Out of his wall it touches Samus, and it stops her beams and missiles with the dud's sound and takes
/// nothing from them, in the room's pass of her shots against the enemies' shots; a plasma shot goes on through it,
/// sounding the dud all the same. Inside the wall it meets neither, as it does not while it starts there.
/// </summary>
public partial class BotwoonSegment : Projectile, IHasValues
{
    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The sound of a shot it stops, by name.</summary>
    [Export, DataValue("dud_sound")]
    public string DudSound { get; set; } = "";

    /// <summary>Whether it is out of his wall, where it meets Samus and her shots.</summary>
    private bool _outOfWall;

    /// <inheritdoc/>
    public void ReadValues(DataNode data)
    {
    }

    /// <inheritdoc/>
    public override void _ValidateProperty(Godot.Collections.Dictionary property) => DataValues.Validate(this, property);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room) => DataValues.Fill(this, room.Content);

    /// <summary>Puts it at <paramref name="at"/>, in his wall or out of it.</summary>
    public void Place(PixelPosition at, bool outOfWall) => (Position, _outOfWall) = (at, outOfWall);

    /// <inheritdoc/>
    protected override bool DeliversHitNow => _outOfWall;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => _outOfWall && side != Side && !HasEnded;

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
