using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What can be hit of it, and how it takes a hit and a touch.
/// </content>
public partial class Torizo
{
    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => !_dying && base.IsHitBy(side);

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        bool bomb = hit.Carries(new HitKind(HitKinds.Bomb));
        bool shot = !bomb && IsProjectileHit(hit);
        if (TakesAnotherWay(hit, bomb, shot) is { } taken)
            return taken;
        return base.TakeHit(hit, part);
    }

    /// <summary>What a hit it does not take as any enemy does comes to, as its kind takes shots and bombs.</summary>
    /// <param name="hit">The hit.</param>
    /// <param name="bomb">Whether it is a bomb's.</param>
    /// <param name="shot">Whether it is a shot's: a beam's, a missile's or a super missile's.</param>
    /// <returns>What the hit comes to; null for one it takes as any enemy does.</returns>
    protected abstract HitResult? TakesAnotherWay(Hit hit, bool bomb, bool shot);

    /// <summary>Whether a hit is a shot's: a beam's, a missile's or a super missile's.</summary>
    /// <param name="hit">The hit, told by its kinds.</param>
    /// <returns>True for a shot's hit.</returns>
    protected virtual bool IsProjectileHit(Hit hit) => hit.CarriesAny(
    [
        new HitKind(HitKinds.Beam), new HitKind(HitKinds.Charged), new HitKind(HitKinds.Ice), new HitKind(HitKinds.Wave),
        new HitKind(HitKinds.Spazer), new HitKind(HitKinds.Plasma), new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile),
    ]);

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        BeginDeath();
        return false;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!_dying)
            base.Touch(part);
    }

    /// <summary>
    /// Gives it the part of it that can be touched and shot, which changes with its pose; none for a pose that has
    /// none. Its sitting and standing-up poses take shots another way from the rest.
    /// </summary>
    /// <param name="box">The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none.</param>
    /// <param name="sitting">Whether the pose is one of its sitting or standing-up ones.</param>
    protected virtual void SetBox(PixelRect? box, bool sitting)
    {
        IsSitting = sitting;
        foreach (Collider part in EntityNode.CollidersOf(this).Where(collider => collider.Role is ColliderRole.Hitbox or ColliderRole.Hurtbox))
        {
            part.Enabled = box is not null;
            if (box is { } rect)
                part.Rect = part.Role == ColliderRole.Hitbox ? rect.MovedBy(1, 1) : rect;
        }
    }
}
