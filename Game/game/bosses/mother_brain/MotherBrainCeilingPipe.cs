using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A pipe from above Mother Brain's tank, let go as her seeming death brings the tank down: one of her shots, as the
/// cartridge's is. It falls itself through everything, faster each update, and ends in its smoke at the floor it
/// falls to. Its touch knocks Samus back for no damage, and it goes on.
/// </summary>
[ModOverridable]
public partial class MotherBrainCeilingPipe : ValuedProjectile<MotherBrainCeilingPipeValues>
{
    /// <summary>How fast it falls, in pixels an update.</summary>
    private Pixels _fall;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // It moves itself, faster each update, from rest.
        Velocity = PixelVelocity.Zero;
        _fall = Pixels.Zero;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        _fall += Pixels.FromNumber(Values.Gravity);
        Position += new PixelOffset(Pixels.Zero, _fall);
        if (Position.Y.Whole >= Values.Floor)
            End(room);
    }
}
