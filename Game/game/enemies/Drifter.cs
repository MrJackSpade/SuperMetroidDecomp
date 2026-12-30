using Engine.Actors;
using Engine.Mods;
using Engine.Shared;

namespace Game.Enemies;

/// <summary>
/// An enemy that drifts after Samus as the cartridge's floating ones do (<see cref="CartridgeDrift"/>): it takes a line
/// toward her and goes along it past everything in the room, its speed changing every so many updates by a gain that
/// itself changes. What the drifters share is here: <see cref="Bull"/>, <see cref="Bang"/> and
/// <see cref="MouthCreature"/> each say when it aims, how it gathers speed and how it stops.
/// </summary>
[ModOverridable]
public abstract partial class Drifter : Enemy
{
    /// <summary>The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.</summary>
    protected virtual int Angle { get; set; }

    /// <summary>Its speed, in pixels an update, of which it drifts at nearly half.</summary>
    protected virtual Pixels Speed { get; set; }

    /// <summary>What its speed next grows by, or lessens by as it slows.</summary>
    protected virtual Pixels Gain { get; set; }

    /// <summary>The updates until its speed next changes.</summary>
    protected virtual Countdown Interval { get; set; }

    /// <summary>Counts down the interval between changes of speed, and says when one is due.</summary>
    /// <param name="interval">How many updates the next interval lasts, once this one is over.</param>
    /// <returns>True on the update a change is due.</returns>
    protected virtual bool Tick(int interval)
    {
        Countdown left = Interval;
        bool due = CartridgeDrift.Tick(ref left, interval);
        Interval = left;
        return due;
    }

    /// <summary>The angle from it to Samus, 0 straight right and a quarter turn straight down.</summary>
    /// <returns>The angle, in 256ths of a turn.</returns>
    protected virtual int AngleToSamus() => CartridgeDrift.AngleToward(Position, Target);

    /// <summary>Drifts one update along its line.</summary>
    protected virtual void Drift() => Position += CartridgeDrift.Step(Angle, Speed);
}
