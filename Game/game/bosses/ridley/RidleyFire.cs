using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A piece of Ridley's fire: a fireball (<see cref="RidleyFireball"/>), the flare it leaves where it strikes
/// (<see cref="RidleyFlare"/>), or a flame racing along the surface (<see cref="RidleyFlame"/>). What the three share
/// is here: each moves itself, is brought to rest and taken away by its timeline, and carries what its flames do.
/// </summary>
/// <remarks>
/// Their data names the shots they leave, "flare_across", "flare_down" and "flame", and a flame's "final_timeline".
/// The cue "stop" brings any of them to rest, "fly" sets it off again, and "end" takes it away. A flame does the harm
/// of the fireball it came of; a flare does its own shot's.
/// </remarks>
[ModOverridable]
public abstract partial class RidleyFire : ValuedProjectile<RidleyFireballValues>
{
    /// <summary>Its speed, which it moves by itself.</summary>
    protected virtual PixelVelocity Speed { get; private set; }

    /// <summary>Whether its timeline has brought it to rest.</summary>
    protected virtual bool IsStopped { get; private set; }

    /// <summary>
    /// The damage its flames deal, which is the fire of its area's: a fireball of Ridley's gives them its own, and a
    /// bomb of Mother Brain's gives it as it bursts.
    /// </summary>
    public virtual int FlameDamage { get; protected set; }

    /// <summary>How many more flames follow from it, one after another.</summary>
    public virtual int Afterburns { get; protected set; }

    /// <summary>Whether a flare's flames run across rather than up and down.</summary>
    public virtual bool RunsAcross { get; private set; }

    /// <summary>Says how many afterburns it leaves where it lands, as what breathes it does.</summary>
    /// <param name="afterburns">How many afterburns.</param>
    public virtual void LeaveAfterburns(int afterburns) => Afterburns = afterburns;

    /// <summary>Has it run across the floor it lands on, as what throws it does.</summary>
    /// <param name="afterburns">How many afterburns it leaves.</param>
    /// <param name="flameDamage">What its flames do.</param>
    public virtual void RunAcross(int afterburns, int flameDamage) => (Afterburns, RunsAcross, FlameDamage) = (afterburns, true, flameDamage);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // It moves itself, and meets terrain its own way.
        Speed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        switch (cue)
        {
            case "stop":
                IsStopped = true;
                break;
            case "fly":
                IsStopped = false;
                break;
            case "end":
                Leave(room);
                break;
            default:
                throw new InvalidOperationException($"Ridley's fire does not know the cue \"{cue}\".");
        }
    }

    /// <summary>Leaves a flame where it is, doing the harm of its fire's flames.</summary>
    /// <param name="room">The room it is left in.</param>
    /// <param name="shotFile">The data file of the flame's kind of shot.</param>
    /// <param name="speed">How far and which way it leaps as it appears.</param>
    /// <param name="afterburns">How many more flames follow from it.</param>
    /// <param name="runsAcross">Whether it runs across, or up and down.</param>
    protected virtual void LeaveFire(Room room, string shotFile, PixelVelocity speed, int afterburns, bool runsAcross) =>
        room.Spawn(Fire(room, shotFile, speed, afterburns, runsAcross, FlameDamage));

    /// <summary>Makes another piece of fire where it is, not yet in the room.</summary>
    /// <param name="room">The room it is to be in, whose library reads its kind of shot.</param>
    /// <param name="shotFile">The data file of its kind of shot: a flare's or a flame's.</param>
    /// <param name="speed">The velocity it is launched with.</param>
    /// <param name="afterburns">How many more flames follow from it.</param>
    /// <param name="runsAcross">Whether its flames run across, or up and down.</param>
    /// <param name="damage">The harm it does; null for its kind of shot's own.</param>
    /// <returns>The fire, launched and not yet in the room.</returns>
    protected virtual RidleyFire Fire(Room room, string shotFile, PixelVelocity speed, int afterburns, bool runsAcross, int? damage)
    {
        ShotType shot = ShotType.Read(room.Content, shotFile);
        var fire = (RidleyFire)shot.LaunchDoing(damage ?? shot.Damage, Position, speed, Side, Launcher, Hit.Source);
        (fire.Afterburns, fire.RunsAcross, fire.FlameDamage) = (afterburns, runsAcross, FlameDamage);
        return fire;
    }
}
