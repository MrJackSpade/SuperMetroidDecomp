using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A shot from one of the cannons in Draygon's walls. It gathers at the muzzle until the cue "fire" of its timeline,
/// and then flies the way it was aimed when it appeared, until it has left the chamber. Its first move is the one after
/// the cue, which comes once the update's move is made.
/// </summary>
[ModOverridable]
public partial class DraygonCannonShot : ValuedProjectile<DraygonCannonShotValues>, Effects.IShownInDepthLater
{
    /// <summary>The speed it flies at once it is let loose.</summary>
    private PixelVelocity _aimed;

    /// <summary>Whether its timeline has let it loose: it flies from its next move.</summary>
    private bool _flying;

    /// <summary>Whether its timeline has let it loose, or it still gathers at its cannon's muzzle.</summary>
    public virtual bool IsLetLoose => _flying;

    /// <summary>Whether it is shown in depth yet: once it is let loose.</summary>
    public virtual bool IsShownInDepth => IsLetLoose;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // It moves itself, so that it is gone as soon as it has moved out of the chamber.
        _aimed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "fire")
            _flying = true;
        else
            base.OnCue(room, cue);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
            return;

        Position += _aimed.OverOneUpdate;
        int x = Position.X.Whole, y = Position.Y.Whole;
        // A place before the room's corner counts as beyond its far side, as the old game's unsigned test has it.
        if (x < 0 || y < 0 || x >= Values.ChamberSize || y >= Values.ChamberSize)
            Leave(room);
    }
}
