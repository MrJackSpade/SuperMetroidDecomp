using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the bombs Mother Brain spits. It drops to the floor and bounces along it, each bounce lower than the
/// last, turning back at the far wall; after its last bounce it bursts, and fire races away along the floor both
/// ways. Samus's shots pass it by; only the burst of one of her bombs destroys it, which it looks for itself at the
/// start of each of its turns ($86:C564), and then it may leave something behind.
/// </summary>
/// <remarks>
/// Its data names the shot of its "flare", the fire it leaves, the "flame_damage" that fire's flames deal, and the
/// effects of its "dust_effect" and "explosion_effect". Its settings say what it may leave when destroyed.
/// </remarks>
[ModOverridable]
public partial class MotherBrainBomb : ValuedProjectile<MotherBrainBombValues>
{
    private static readonly Pixels FallAcceleration = Pixels.FromNumber(7 / 256.0);

    /// <summary>The speed across it loses each update of its first fall.</summary>
    private static readonly Pixels FallDrag = Pixels.FromNumber(1 / 128.0);

    /// <summary>The speed down each bounce starts with, which is up.</summary>
    private static readonly Pixels BounceRise = Pixels.FromWhole(-2);

    /// <summary>The speed across of every bounce, whichever way it goes.</summary>
    private static readonly Pixels BounceSpeed = Pixels.FromNumber(7 / 16.0);

    /// <summary>How hard each bounce in turn is pulled back down.</summary>
    private static readonly Pixels[] BounceGravities =
    [
        Pixels.FromNumber(1 / 16.0), Pixels.FromNumber(1 / 8.0), Pixels.FromNumber(1 / 4.0), Pixels.FromNumber(7 / 16.0),
        Pixels.FromNumber(11 / 16.0), Pixels.FromNumber(15 / 16.0), Pixels.FromNumber(19 / 16.0), Pixels.FromNumber(23 / 16.0),
    ];

    /// <summary>How fast it moves, across and down, begun at the velocity it was launched with.</summary>
    private PixelVelocity _speed;

    /// <summary>The number in <see cref="BounceGravities"/> of the bounce it is in; -1 in its first fall, and past the last when it bursts.</summary>
    private int _bounce = -1;

    /// <summary>How many flames follow one another each way from its burst.</summary>
    public virtual int Flames { get; set; }

    /// <summary>Goes, destroyed by the burst of one of Samus's bombs, leaving its dust and what it may drop.</summary>
    /// <param name="room">The room it is in, which they are left in.</param>
    protected virtual void GoBombed(Room room)
    {
        // It is gone first, giving back the place it held; then its dust, one of the enemies' shots on the cartridge,
        // takes the highest free place, and is not made with none free; and what it drops comes last.
        End(room);
        if (Values.DustEffect.Length > 0)
            room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.DustEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        if (Settings.Drops is { } drops)
            Pickups.Dropped(room, drops, Position);
    }

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        // It looks for a burst before all else, where its last turn left it. The burst goes on as it was.
        if (room.Projectiles.OfType<BombBurst>().Any(burst => burst.Reaches(Area)))
        {
            GoBombed(room);
            return;
        }

        if (_bounce >= BounceGravities.Length)
        {
            Burst(room);
            return;
        }

        Pixels pull;
        if (_bounce >= 0)
        {
            pull = BounceGravities[_bounce];
        }
        else
        {
            // On its first fall it loses its speed across as it goes.
            Pixels across = _speed.X.Abs() - FallDrag;
            _speed = _speed.WithX(across.IsNegative ? Pixels.Zero : _speed.X.IsNegative ? -across : across);
            pull = FallAcceleration;
        }

        _speed = _speed.WithY(_speed.Y + pull);
        Position += _speed.OverOneUpdate;
        if (Position.X.Whole >= Values.RightWall)
            _speed = _speed.WithX(-_speed.X);
        if (Position.Y.Whole < Values.Floor)
            return;
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(Values.Floor));
        _speed = new PixelVelocity(_speed.X.IsNegative ? -BounceSpeed : BounceSpeed, BounceRise);
        _bounce++;
    }

    /// <summary>Bursts where it is, and sends its fire along the floor.</summary>
    /// <param name="room">The room it is in, which its fire and its explosion are left in.</param>
    protected virtual void Burst(Room room)
    {
        // It is gone before its fire and its explosion are left, which may so take the place it held; the explosion
        // is one of the enemies' shots on the cartridge, and is not made with no place free. Its fire is what it goes
        // on into, playing its first update in this same turn, as the cartridge's place goes on with the fire.
        Leave(room);
        if (Values.Flare.Length > 0)
        {
            var fire = (RidleyFireball)ShotType.Read(room.Content, Values.Flare).Launch(Position, PixelVelocity.Zero, Side, Launcher, Hit.Source);
            (fire.Afterburns, fire.RunsAcross, fire.FlameDamage) = (Flames, true, Values.FlameDamage);
            GoOnInto(room, fire);
        }

        if (Values.ExplosionEffect.Length > 0)
            room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.ExplosionEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        if (Values.ExplosionSound.Length > 0)
            room.Session.Sounds.Request(Values.ExplosionSound, priority: SoundPriority.Low, from: this);
    }
}
