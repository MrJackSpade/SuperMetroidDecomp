using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <content>
/// A line reaching out: what ends it, what its end meets, and what it would hold that by.
/// </content>
public partial class SamusGrapple
{
    /// <summary>How far past an enemy's own size, each way, the line's end still reaches it, in pixels: the size of the line's end itself.</summary>
    private const int EnemyReach = 8;

    /// <summary>A thing the line holds only by a mod's answer: where the line met it, moving with it, for as long as it is there.</summary>
    /// <param name="place">Gives where the thing is.</param>
    /// <param name="isGone">Asked whether it is dead, or has left the room.</param>
    /// <param name="met">Where the line's end met it.</param>
    private sealed class HeldThing(Func<PixelPosition> place, Func<bool> isGone, PixelPosition met) : ILatchable
    {
        /// <summary>Where the line holds it, from its own place.</summary>
        private readonly PixelOffset _from = met - place();

        /// <summary>Whether there is nothing left to hold.</summary>
        public bool IsGone => isGone();

        /// <inheritdoc/>
        public bool CanBeLatched => !IsGone;

        /// <inheritdoc/>
        public PixelPosition LatchPoint => IsGone ? met : place() + _from;

        /// <inheritdoc/>
        public void Latched(PixelPosition at)
        {
        }

        /// <inheritdoc/>
        public void Unlatched()
        {
        }
    }

    /// <summary>One update of a line still reaching out: what ends it, what it meets, and how far its end moves.</summary>
    /// <param name="samus">Samus, who fired it.</param>
    private void ReachOut(Samus samus)
    {
        // Before its own step the line looks at her. A state it cannot reach out of ends it now; so does another
        // aim than it was fired with, unless it was fired lately enough to be fired afresh that way.
        if (_refireLeft > 0)
            _refireLeft--;
        if (CannotReachOutOf(samus.State))
        {
            Release();
            return;
        }

        if (samus.AimDirection != (_across, _down) || samus.Facing != _firedFacing)
        {
            if (_refireLeft == 0)
            {
                Release();
                return;
            }

            samus.Room.Sounds.Request(Sounds.GrappleRelease, channel: "weapons");
            Begin(samus);
            return;
        }

        if (!samus.Input.IsHeld(Actions.UseGrapple))
        {
            GiveUp();
            return;
        }

        _length += LengthEachUpdate;
        if (_length >= Reach)
        {
            GiveUp();
            return;
        }

        _drawing.Length = _length;

        // What can be latched, or is hurt by the line, is looked for at its end as it stands, before the end moves.
        Room room = samus.Room;
        var hit = new Hit(Damage, HitSide.Player, new HitKind(HitKinds.Grapple)) { Source = samus };
        var around = PixelRect.Around(_tip.X.Whole, _tip.Y.Whole, 2, 2);

        // An enemy is met by its own size and so far more each way, whatever its pose gives of it to be hit, as the
        // cartridge measures the line's end against it: the first so reached in the room's order, one no hit can
        // land on for the moment passed over. What is no enemy is met where the line's end lies.
        var reach = PixelRect.Around(_tip.X.Whole, _tip.Y.Whole, EnemyReach, EnemyReach);
        Enemy? reached = room.Enemies.FirstOrDefault(enemy => !enemy.IsDead && !enemy.IsSafeFromHits && enemy.OwnRect is { } own && own.Overlaps(reach));
        bool asks = room.Decisions.IsAnswered(Decisions.GrappleAttaches);
        ILatchable? latchable = reached is null ? null : HoldOf(samus, reached, asks);
        latchable ??= room.Collision.Overlapping(around, ColliderRole.Hurtbox, except: samus)
            .Concat(room.Collision.Overlapping(around, ColliderRole.Solid, except: samus))
            .Where(collider => collider.CollisionOwner is not Enemy)
            .Select(collider => collider.CollisionOwner)
            .Distinct()
            .Select(owner => owner is RoomObject thing ? HoldOf(samus, thing, asks) : owner as ILatchable is { CanBeLatched: true } made ? made : null)
            .FirstOrDefault(found => found is not null);
        if (latchable is not null)
        {
            Latch(samus, latchable, null);
            return;
        }

        // An enemy the line neither holds nor destroys stops it there: the line is given up before its end moves.
        // One it destroys, and anything that takes no notice of it, lets it go on.
        // The hit lands on the enemy reached, on whatever of it is there to be hit, and on whatever else lies at the
        // line's end that is no enemy.
        // What stands as part of the room, an item's shell or a door's cap, is no part of this: it is met as the end
        // moves into it, below, as the blocks it is on the cartridge. Nor is anything the enemies have launched: the
        // cartridge's line is tried against the enemies and the blocks and nothing else.
        var met = new List<(IHittable Target, Collider Part, HitResult Result)>(room.DeliverHit(
            hit, around, from: samus,
            landsOn: target => target is not (Enemy or Projectile) && !Engine.World.Room.IsStandingThing(target)));
        if (reached?.OwnRect is { } size)
            met.AddRange(room.DeliverHit(hit, size, from: samus, landsOn: target => ReferenceEquals(target, reached)));

        // What shocks the line hurts her through it, safe from her last hurt or not: its damage, which her suit
        // divides; her safety for the line's own count; and a knockback away from the way she faces, whichever side
        // of her it is on. The line is given up.
        if (met.Select(struck => struck.Target).OfType<IShocksGrapple>().FirstOrDefault() is { } shocking)
        {
            StopShort(shocking as Enemy);
            samus.Sap(new Hit(shocking.GrappleShock, HitSide.Enemies, HitKind.Contact));
            samus.BeInvincibleFor(ShockInvincibleUpdates);
            samus.KnockBack(samus.Facing, ShockKnockbackUpdates);
            GiveUp();
            return;
        }

        if (met.Any(struck => struck.Target is Enemy && struck.Result is HitResult.Absorbed or HitResult.Dud or HitResult.Touched or HitResult.TurnedBack))
        {
            StopShort(reached);
            GiveUp();
            return;
        }

        // A solid enemy with nothing of it there for the hit to land on stops the line too: the cartridge's line
        // meets an enemy by its size, whatever it is made of, and none that is solid lets it pass.
        if (reached is not null && !met.Any(struck => ReferenceEquals(struck.Target, reached))
            && EntityNode.CollidersOf(reached).Any(solid => solid.Enabled && solid.Role == ColliderRole.Solid))
        {
            StopShort(reached);
            GiveUp();
            return;
        }

        // The end moves a quarter of the line's speed at a time, the part of a pixel kept from one to the next.
        bool diagonal = _across != 0 && _down != 0;
        Pixels each = Pixels.FromNumber((diagonal ? DiagonalExtendSpeed : ExtendSpeed) / Substeps);
        bool stopped = false;
        for (int substep = 0; substep < Substeps; substep++)
        {
            _reached += new PixelOffset(each * _across, each * _down);
            PixelPosition end = samus.Position + _reached;
            _tip = PixelPosition.FromWhole(end.X.Whole, end.Y.Whole) + _fromHer;
            var point = new PixelRect(_tip.X.Whole, _tip.Y.Whole, 1, 1);
            Block? block = room.Terrain.BlocksIn(point).FirstOrDefault(found => found.Type.Contact is BlockContact.Latch or BlockContact.LatchOnce);
            if (asks)
            {
                // A mod is asked of whatever is there: the terrain, or one of the room's things that stands or lies in the way.
                if (block is not null || room.Terrain.IsSolidIn(point, SlopeTreatment.Wall))
                {
                    string? file = (block ?? room.Terrain.FirstBlockIn(point, static _ => true))?.Type.File;
                    if (!Attaches(samus, new GrappleMet(GrappleMetType.Terrain, _tip.X.Whole, _tip.Y.Whole, file, null, null), plainly: block is not null))
                    {
                        block = null;
                    }
                    else if (block is null)
                    {
                        int square = room.Terrain.TileSize;
                        _tip = PixelPosition.FromWhole(
                            (int)Math.Floor(_tip.X.Whole / (double)square) * square + square / 2, (int)Math.Floor(_tip.Y.Whole / (double)square) * square + square / 2);
                        Latch(samus, null, null, point);
                        return;
                    }
                }
                else if (ThingAt(room, samus, point) is { } inTheWay && HoldOf(samus, inTheWay, asks) is { } held)
                {
                    Latch(samus, held, null);
                    return;
                }
            }

            if (block is not null)
            {
                _tip = PixelPosition.FromWhole(block.Rect.Left + block.Rect.Width / 2, block.Rect.Top + block.Rect.Height / 2);
                Latch(samus, null, block);
                return;
            }

            // A block the line's touch sets off is set off, and stops the line if it was solid as the line met it.
            stopped = room.Terrain.IsSolidIn(point, SlopeTreatment.Wall);
            room.Terrain.TakeHit(hit, point);

            // A thing standing as part of the room is a block to the line too: it is struck in the square the end has
            // moved into, at each of the line's four steps, and it stops the line as a solid block does.
            if (room.HasStandingSolidOver(point, samus))
            {
                int tile = room.Terrain.TileSize;
                var square = new PixelRect(
                    (int)Math.Floor(_tip.X.Whole / (double)tile) * tile, (int)Math.Floor(_tip.Y.Whole / (double)tile) * tile, tile, tile);
                room.DeliverHit(hit, square, from: samus, landsOn: Engine.World.Room.IsStandingThing);
                stopped = true;
            }

            // An item lying in sight is a block to the line on the cartridge, though none to her: one that nothing
            // covers stops the line whose end has moved into it.
            if (room.Objects.OfType<Engine.World.Objects.Item>().Any(item => !room.IsLeaving(item) && !item.IsCovered && item.Area.Overlaps(point)))
                stopped = true;
        }

        // Only the block at the last substep's end gives the line up. An enemy that died of the line's touch gives
        // it up whatever its end then moved into, and has it stand her where she is as it ends.
        bool killed = reached is not null && met.Any(struck => ReferenceEquals(struck.Target, reached) && struck.Result == HitResult.Destroyed);
        if (stopped || killed)
            GiveUp();
        _standsHerAsItEnds = killed;
    }

    /// <summary>What the line would hold <paramref name="enemy"/> by: itself where it can be latched, or where its end met it by a mod's answer; null where it is not to be held.</summary>
    /// <param name="samus">Samus, whose line it is.</param>
    /// <param name="enemy">The enemy the line's end met.</param>
    /// <param name="asks">Whether a mod answers.</param>
    private ILatchable? HoldOf(Samus samus, Enemy enemy, bool asks)
    {
        var made = enemy as ILatchable is { CanBeLatched: true } can ? can : null;
        if (!asks)
            return made;
        if (!Attaches(samus, new GrappleMet(GrappleMetType.Enemy, _tip.X.Whole, _tip.Y.Whole, FileOf(enemy.DataFile), enemy, null), plainly: made is not null))
            return null;
        Room room = samus.Room;
        return made ?? new HeldThing(() => enemy.Position, () => !IsInstanceValid(enemy) || enemy.IsDead || room.IsLeaving(enemy) || !room.Enemies.Contains(enemy), _tip);
    }

    /// <summary>What the line would hold <paramref name="thing"/>, one of the room's, by, as an enemy's (<see cref="HoldOf(Samus, Enemy, bool)"/>).</summary>
    /// <param name="samus">Samus, whose line it is.</param>
    /// <param name="thing">The thing the line's end met.</param>
    /// <param name="asks">Whether a mod answers.</param>
    private ILatchable? HoldOf(Samus samus, RoomObject thing, bool asks)
    {
        var made = thing as ILatchable is { CanBeLatched: true } can ? can : null;
        if (!asks)
            return made;
        if (!Attaches(samus, new GrappleMet(GrappleMetType.Object, _tip.X.Whole, _tip.Y.Whole, FileOf(thing.DataFile), null, thing), plainly: made is not null))
            return null;
        Room room = samus.Room;
        return made ?? new HeldThing(() => thing.Position, () => !IsInstanceValid(thing) || room.IsLeaving(thing) || !room.Objects.Contains(thing), _tip);
    }

    /// <summary>A data file's path, or null for none.</summary>
    private static string? FileOf(string path) => path.Length > 0 ? path : null;

    /// <summary>Whether the line takes hold of <paramref name="met"/>, as the mods answer it (<see cref="Decisions.GrappleAttaches"/>).</summary>
    /// <param name="samus">Samus, whose line it is.</param>
    /// <param name="met">What the line's end met.</param>
    /// <param name="plainly">Whether it would with no mod on.</param>
    private static bool Attaches(Samus samus, GrappleMet met, bool plainly) =>
        samus.Room.Decisions.To(Decisions.GrappleAttaches, samus.Room, plainly, code => Engine.Mods.ModRecords.ToGameGrappleMet(met, code));

    /// <summary>The first of the room's things that stops the line at <paramref name="point"/>: one that stands there, or an item lying in sight; null where none does.</summary>
    /// <param name="room">The room.</param>
    /// <param name="samus">Samus, whose own colliders are none of them.</param>
    /// <param name="point">Where the line's end is.</param>
    private static RoomObject? ThingAt(Room room, Samus samus, PixelRect point) =>
        room.Collision.Overlapping(point, ColliderRole.Solid, except: samus).Select(solid => solid.CollisionOwner).OfType<RoomObject>().FirstOrDefault()
        ?? room.Objects.OfType<Engine.World.Objects.Item>().FirstOrDefault(item => !room.IsLeaving(item) && !item.IsCovered && item.Area.Overlaps(point));

    /// <summary>
    /// Whether <paramref name="state"/> is one a line cannot reach out of: the cartridge's kinds of movement that
    /// give the line up (<c>$9B:B861</c>'s table), as far as her states name them.
    /// </summary>
    /// <param name="state">What she is doing as the line takes its step.</param>
    private static bool CannotReachOutOf(PlayerState state) => state is SpinJumpingState or WallJumpingState or CrawlingState
        or TurningState or AirTurningState or ChangingPostureState or KnockedBackState or DamageBoostState or ShinesparkState;
}
