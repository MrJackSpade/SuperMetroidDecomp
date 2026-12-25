using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of an Alcoon's fireballs: it leaves fast and slows, across only, to a steady speed, keeping whatever rise or
/// fall it was breathed with. Its settings do the rest.
/// </summary>
[ModOverridable]
public partial class AlcoonFireball : ValuedProjectile<AlcoonFireballValues>
{
    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (Age == 1)
            return;
        Pixels steady = Pixels.FromNumber(Values.SteadySpeed), slowing = Pixels.FromNumber(Values.Slowing);
        Pixels across = Velocity.X.Abs() - slowing;
        if (across < steady)
            across = steady;
        Velocity = Velocity.WithX(Velocity.X.IsNegative ? -across : across);
    }
}
