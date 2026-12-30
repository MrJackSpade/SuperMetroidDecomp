using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of Phantoon's flames. Phantoon tells each what to do: ring it at the start of the fight and close in; fall
/// from its mouth, bounce and burn out; spiral or fan out from it; or hang in a row and rain down. Its settings say
/// whether shots put it out and what it may leave.
/// </summary>
/// <remarks>
/// Its data names the timelines it changes to: "falling_timeline", "landing_timeline", "burning_timeline",
/// "resting_timeline" and "rain_impact_timeline". Its settings let it through terrain, which it meets itself.
/// </remarks>
[ModOverridable]
public partial class PhantoonFlame : ValuedProjectile<PhantoonFlameValues>
{
    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<PhantoonFlame> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public PhantoonFlame()
    {
        _doing = new StateMachine<PhantoonFlame>(this, new Nothing());
    }

    /// <summary>The Phantoon it circles; null for one that falls or rains.</summary>
    private Phantoon? _phantoon;

    /// <summary>Where it is on its circle, in 256ths of a turn clockwise from straight up, counted on without end.</summary>
    private int _angle;

    /// <summary>How far round its circle it goes each update as it flies out, in 256ths of a turn; the other way, where less than nothing.</summary>
    private int _turn;

    /// <summary>How far from the circle's middle it is, in pixels.</summary>
    private int _radius;

    /// <summary>How many more updates it holds, lies or hangs before it goes on.</summary>
    private int _wait;

    /// <summary>How many times it has bounced.</summary>
    private int _bounces;

    /// <summary>Sets it in the ring about Phantoon at the start of the fight, at an angle round it.</summary>
    /// <param name="phantoon">The Phantoon whose ring it is of, who says when the ring closes.</param>
    /// <param name="angle">Where on the ring it is, in 256ths of a turn clockwise from straight up.</param>
    public virtual void OrbitAtStart(Phantoon phantoon, int angle)
    {
        (_phantoon, _angle, _radius) = (phantoon, angle, Values.RingRadius);
        _doing.ChangeTo(new RingWaiting());
        PlaceOnRing();
    }

    /// <summary>Sets it spiralling out from Phantoon, starting at an angle round it.</summary>
    /// <param name="phantoon">The Phantoon it spirals about, going with him as he moves.</param>
    /// <param name="angle">The way it sets off, in 256ths of a turn clockwise from straight up.</param>
    public virtual void Spiral(Phantoon phantoon, int angle)
    {
        (_phantoon, _angle, _turn, _radius) = (phantoon, angle, Values.SpiralTurn, 0);
        _doing.ChangeTo(new Spiralling());
    }

    /// <summary>Sets it flying out from Phantoon in its rage, starting at an angle and turning as it goes.</summary>
    /// <param name="phantoon">The Phantoon it flies out from.</param>
    /// <param name="angle">The way it sets off, in 256ths of a turn clockwise from straight up.</param>
    /// <param name="turn">How far round it goes each update, in 256ths of a turn clockwise; the other way, where less than nothing.</param>
    public virtual void Rage(Phantoon phantoon, int angle, int turn)
    {
        (_phantoon, _angle, _turn, _radius) = (phantoon, angle, turn, 0);
        _doing.ChangeTo(new Raging());
    }

    /// <summary>Lets it fall from Phantoon's mouth; it cannot hurt until it has landed.</summary>
    public virtual void Fall()
    {
        _doing.ChangeTo(new Falling());
        PlayTimeline(Values.FallingTimeline);
    }

    /// <summary>Hangs it in the air for some updates, and then lets it fall.</summary>
    /// <param name="hangUpdates">How many updates it hangs.</param>
    public virtual void Rain(int hangUpdates)
    {
        _wait = hangUpdates;
        _doing.ChangeTo(new Hanging());
    }

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => _doing.Current is not Falling && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override bool DeliversHitNow => _doing.Current is not Falling && base.DeliversHitNow;

    /// <summary>
    /// Falling, bouncing and raining it moves itself against the room, as the cartridge's flame is moved and tried
    /// against the blocks in one: stopped, it rests on what stopped it.
    /// </summary>
    protected override bool MovesItself => _doing.Current is Falling or Bouncing or Raining;

    /// <summary>
    /// Shot down, it does nothing more of its own: it dies down where it was shot, whatever it was doing, as the
    /// cartridge takes a flame's routine away with the shot that puts it out.
    /// </summary>
    /// <param name="hit">The hit, answered as any shot's is.</param>
    /// <param name="part">Its collider the hit met.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        HitResult result = base.TakeHit(hit, part);
        if (result == HitResult.Destroyed)
            _doing.ChangeTo(new Nothing());
        return result;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "end")
            Leave(room);
        else
            base.OnCue(room, cue);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        _doing.Step();
    }

    /// <summary>It has been told nothing yet, or was shot down and dies where it is.</summary>
    private sealed class Nothing : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            return this;
        }
    }

    /// <summary>It hangs in the opening ring until Phantoon closes it.</summary>
    private sealed class RingWaiting : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            if (flame._phantoon is { StartingFlamesClose: true })
            {
                flame._doing.ChangeTo(new RingClosing());
                flame._wait = flame.Values.RingHoldUpdates;
            }

            return flame._doing.Current;
        }
    }

    /// <summary>It turns with the opening ring, which draws in once its hold is over.</summary>
    private sealed class RingClosing : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            // Once its hold is over the ring draws in a pixel every other update, and at nothing the flame is gone.
            if (flame._wait > 0)
                flame._wait--;
            if (flame._wait == 0 && room.Clock.Updates % 2 == 1 && --flame._radius <= 0)
            {
                flame.Leave(room);
                return flame._doing.Current;
            }

            flame._angle += flame.Values.RingTurn;
            flame.PlaceOnRing();
            return flame._doing.Current;
        }
    }

    /// <summary>It falls from Phantoon's mouth, harmless.</summary>
    private sealed class Falling : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            Pixels gravity = Pixels.FromNumber(flame.Values.Gravity);
            flame.Velocity = flame.Velocity.WithY(flame.Velocity.Y + gravity);
            if (!flame.MoveAgainstTerrain(room, flame.Velocity.Y, across: false))
                return flame._doing.Current;
            flame._doing.ChangeTo(new Landed());
            flame._wait = flame.Values.LandingPause;
            flame.Velocity = PixelVelocity.Zero;
            flame.Position += PixelOffset.FromWhole(0, flame.Values.LandingDrop);
            flame.PlayTimeline(flame.Values.LandingTimeline);
            return flame._doing.Current;
        }
    }

    /// <summary>It lies where it fell for a moment.</summary>
    private sealed class Landed : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            if (--flame._wait > 0)
                return flame._doing.Current;
            flame._doing.ChangeTo(new Bouncing());
            flame.PlayTimeline(flame.Values.BurningTimeline);
            flame.Position -= PixelOffset.FromWhole(0, flame.Values.LandingDrop);
            Pixels drift = Pixels.FromNumber(flame.Values.DriftSpeed);
            flame.Velocity = new PixelVelocity(room.Clock.Updates % 2 == 1 ? -drift : drift, Pixels.FromWhole(-flame.Values.LeapSpeed));
            return flame._doing.Current;
        }
    }

    /// <summary>It bounces along, lower each time.</summary>
    private sealed class Bouncing : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            Pixels gravity = Pixels.FromNumber(flame.Values.Gravity);
            flame.Velocity = flame.Velocity.WithY(flame.Velocity.Y + gravity);
            if (flame.MoveAgainstTerrain(room, flame.Velocity.Y, across: false))
            {
                // Whatever stops it up or down is a bounce, and it goes no way across on that update. Each
                // bounce is lower than the last, and after the third it burns out where it lies.
                if (++flame._bounces < flame.Values.Bounces)
                    flame.Velocity = flame.Velocity.WithY(Pixels.FromWhole(-(flame.Values.LeapSpeed - flame._bounces)));
                else
                    flame.Rest();
            }
            else if (flame.MoveAgainstTerrain(room, flame.Velocity.X, across: true))
            {
                flame.Rest();
            }

            return flame._doing.Current;
        }
    }

    /// <summary>It flies out from Phantoon in its rage.</summary>
    private sealed class Raging : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            flame._radius += flame._doing.Current is Raging ? flame.Values.RageSpeed : flame.Values.SpiralSpeed;
            flame._angle += flame._turn;
            flame.PlaceOnRing();
            if (flame.Position.X.Whole is < 0 or >= 256 || flame.Position.Y.Whole is < 0 or >= 256)
                flame.Leave(room);
            return flame._doing.Current;
        }
    }

    /// <summary>It spirals out from Phantoon, more slowly.</summary>
    private sealed class Spiralling : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            flame._radius += flame._doing.Current is Raging ? flame.Values.RageSpeed : flame.Values.SpiralSpeed;
            flame._angle += flame._turn;
            flame.PlaceOnRing();
            if (flame.Position.X.Whole is < 0 or >= 256 || flame.Position.Y.Whole is < 0 or >= 256)
                flame.Leave(room);
            return flame._doing.Current;
        }
    }

    /// <summary>It hangs in the row of a rain, waiting its turn to fall.</summary>
    private sealed class Hanging : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            if (--flame._wait > 0)
                return flame._doing.Current;

            // Its hang over, it is heard and takes the first step of its fall on this same update.
            flame._doing.ChangeTo(new Raining());
            room.Sounds.Request(flame.Values.RainSound, channel: "enemies", from: flame);
            return new Raining().Step(flame);
        }
    }

    /// <summary>It falls in a rain.</summary>
    private sealed class Raining : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            Room room = flame.Room;
            Pixels gravity = Pixels.FromNumber(flame.Values.Gravity);
            flame.Velocity = flame.Velocity.WithY(flame.Velocity.Y + gravity);
            if (!flame.MoveAgainstTerrain(room, flame.Velocity.Y, across: false))
                return flame._doing.Current;
            flame._doing.ChangeTo(new Still());
            flame.Velocity = PixelVelocity.Zero;
            flame.Position += PixelOffset.FromWhole(0, flame.Values.LandingDrop);
            flame.PlayTimeline(flame.Values.RainImpactTimeline);
            room.Sounds.Request(flame.Values.RainSound, channel: "enemies", from: flame);
            return flame._doing.Current;
        }
    }

    /// <summary>It has come to rest and burns out.</summary>
    private sealed class Still : State<PhantoonFlame>
    {
        /// <inheritdoc/>
        public override State<PhantoonFlame> Step(PhantoonFlame flame)
        {
            return this;
        }
    }

    /// <summary>Leaves it burning out where it lies.</summary>
    protected virtual void Rest()
    {
        _doing.ChangeTo(new Still());
        Velocity = PixelVelocity.Zero;
        PlayTimeline(Values.RestingTimeline);
    }

    /// <summary>
    /// Puts it on its circle about Phantoon: straight up at nothing, turning clockwise. As on the cartridge, each way is
    /// the radius counted within 256 times the sine in 256ths, cut off toward nothing.
    /// </summary>
    protected virtual void PlaceOnRing()
    {
        if (_phantoon is not { } phantoon || !IsInstanceValid(phantoon))
            return;
        Position = phantoon.FlameCentre + PixelOffset.FromWhole(ReachAlong(_angle), ReachAlong(_angle + 3 * Turns.PerTurn / 4));
    }

    /// <summary>How far along an angle's sine its radius reaches, in whole pixels.</summary>
    /// <param name="angle">The angle, in 256ths of a turn.</param>
    /// <returns>How far, in whole pixels.</returns>
    protected virtual int ReachAlong(int angle) => CartridgeAngles.SignedSine(angle) * (_radius % 256) / 256;
}
