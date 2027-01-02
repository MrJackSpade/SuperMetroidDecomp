using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What can be hit of him, and his answer to a shot.
/// </content>
public partial class Phantoon
{
    /// <summary>
    /// He can be reached only from when he begins to track Samus, or has come into view over his rain, until his eye
    /// shuts or he is killed: a swoop between keeps him there. Otherwise nothing can hit him, and the time a hit left
    /// him unhittable for stands still.
    /// </summary>
    /// <param name="side">The side the hit comes from.</param>
    public override bool IsHitBy(HitSide side) =>
        _phase.Current is (EyeTracks or BecomeSolidAndSwoop or Swooping or TrackDuringRain) && base.IsHitBy(side);

    /// <summary>The one pixel at its middle.</summary>
    protected virtual Collider Centre => GetNode<Collider>("Centre");

    /// <inheritdoc/>
    public override Engine.World.HitResult TakeHit(Hit hit, Collider part)
    {
        if (part != Centre)
            return base.TakeHit(hit, part);

        // A shot that meets the pixel at its middle is spent, leaving nothing, and nothing of it is hit; a super
        // missile shakes the room there as on any enemy. The Plasma Beam goes on through it unspent, and bombs and
        // their blasts never reach any of it.
        bool fliesOn = hit.Carries(new HitKind(HitKinds.Plasma)) || hit.Carries(new HitKind(HitKinds.Bomb))
            || hit.Carries(new HitKind(HitKinds.PowerBomb));
        return fliesOn ? Engine.World.HitResult.Ignored : Engine.World.HitResult.Dud;
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = base.ReactionTo(hit, part);
        // Bombs and their blasts never reach it.
        bool bomb = hit.Carries(new HitKind(HitKinds.Bomb)) || hit.Carries(new HitKind(HitKinds.PowerBomb));
        return bomb ? reaction with { DamageTimes = 0 } : reaction;
    }

    /// <summary>
    /// His hurt flash is the whole of him shown white, parts and all, for two updates of every four, and not his
    /// body brightened: the cartridge writes one set of colours for all of him.
    /// </summary>
    protected override bool ShowsHurtFlash => false;

    /// <summary>A hurt holds his behaviour off; how he is shown goes on.</summary>
    protected override void WhileHurt() => ShowWhole();

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => AnswerShot(hit, DamageOf(base.ReactionTo(hit, part), hit));

    /// <summary>
    /// A shot that harms him not at all, as a shinespark's echo does, is answered as one that hurts is while he is
    /// hurt already, with no damage: the cartridge's answer to a shot runs whenever he is hurt as the shot meets him.
    /// </summary>
    /// <param name="hit">The hit that did no harm; one of no place, as a power bomb's, is not answered.</param>
    /// <param name="part">The part of him it met, which makes no difference.</param>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (IsHurt && hit.At is not null)
            AnswerShot(hit, 0);
    }

    /// <summary>Whether he has flown into a rage at a super missile since he came into his room.</summary>
    public virtual bool HasFlownIntoRage { get; protected set; }

    /// <summary>His answer to a shot that meets him hurt, with the damage it did.</summary>
    /// <param name="hit">The shot's hit, whose kinds tell the super missile that enrages him.</param>
    /// <param name="damage">The harm it did him; none for one that did not hurt.</param>
    protected virtual void AnswerShot(Hit hit, int damage)
    {
        Sound(Values.ShotCry);
        bool window = _phase.Current is EyeTracks or TrackDuringRain;
        bool swooping = _phase.Current is Swooping;
        if (!window && !swooping)
            return;
        if (damage >= Values.RoundDamage && hit.Carries(new HitKind(HitKinds.SuperMissile)))
        {
            CloseAfterDamage();
            HasFlownIntoRage = true;
            _phase.ChangeTo(new FadeOutBeforeRage());
            return;
        }

        _roundDamage += damage;
        if (_roundDamage >= Values.RoundDamage)
        {
            if (swooping)
                _wait = 1;
            else
            {
                CloseAfterDamage();
                _phase.ChangeTo(new FadeOutWhileSwooping());
            }

            return;
        }

        if (!window)
            return;
        Random.Draw();
        if (!_swoopAfterWindow)
        {
            _swoopAfterWindow = true;
            _wait = Math.Min(_wait, Values.HurtWindowUpdates);
        }
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        Sound(Values.ShotCry);
        _dying = true;
        _phase.ChangeTo(_phase.Current is Swooping or FadeOutWhileSwooping ? new FatalSwoop() : new DyingFades());
        _pathBackward = false;
        ResumeFade();
        SetHurtAreas(eye: false, body: false, touch: false);
        return false;
    }

    /// <summary>
    /// Only its touch touches Samus: with its touch off, what of it is there to be shot touches no one, as the cartridge's
    /// Phantoon is not met at all while it fades in beneath its rain, intangible until the fade ends ($A7:D767).
    /// </summary>
    /// <returns>Its part of touch that overlaps her; none while its touch is off.</returns>
    protected override Collider? PartTouchingPlayer() => Touching(ColliderRole.Hitbox, Room.Player.BodyRect).Part;

    /// <summary>Says which of it shots can land on, and whether its touch hurts.</summary>
    /// <param name="eye">Whether its eye is there to be met.</param>
    /// <param name="body">Whether its body and tentacles are.</param>
    /// <param name="touch">Whether what is there hurts Samus as she touches it.</param>
    protected virtual void SetHurtAreas(bool eye, bool body, bool touch)
    {
        foreach (Collider collider in Engine.World.EntityNode.CollidersOf(this))
        {
            if (collider == Centre)
                continue;

            // Each part of it is there to be shot when that part is, and hurts by touch only when its touch does.
            bool there = collider.Name.ToString().StartsWith("Eye", StringComparison.Ordinal) ? eye : body;
            collider.Enabled = there && !_dying && (collider.Role != ColliderRole.Hitbox || touch);
        }
    }
}
