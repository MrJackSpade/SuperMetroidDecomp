using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;

namespace Game.Enemies;

/// <summary>
/// One of the three orbs of Shaktool's attack (#5472). The first flies the way it was fired until it meets the room's blocks
/// or Samus, and is gone. The other two, which hurt nobody, wait where they were fired until their timeline's cue "set_off",
/// fly after it, and are gone once it is.
/// </summary>
/// <remarks>
/// On the cartridge the two look for the first by the place it held, and fly on after whatever has taken that place in the
/// one moment between its hurting Samus and their next turn. Here they know the first itself.
/// </remarks>
[ModOverridable]
public partial class ShaktoolOrb : Projectile
{
    /// <summary>The speed it flies at, by which it moves itself.</summary>
    private PixelVelocity _speed;

    /// <summary>Whether it flies.</summary>
    private bool _flying;

    /// <summary>The orb it flies after; null for the first.</summary>
    private ShaktoolOrb? _lead;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // It moves itself, and meets terrain its own way.
        (_speed, _flying) = (Velocity, true);
        Velocity = PixelVelocity.Zero;
    }

    /// <summary>Makes it one that waits, and then flies after <paramref name="lead"/> for as long as that is there.</summary>
    /// <param name="lead">The first orb.</param>
    public virtual void Follow(ShaktoolOrb lead) => (_lead, _flying) = (lead, false);

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "set_off")
            _flying = true;
        else
            base.OnCue(room, cue);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
            return;
        if (_lead is { HasEnded: true })
        {
            Leave(room);
            return;
        }

        // Only the first goes as it meets a block; one that follows is held by it until the first is gone.
        bool stopped = MoveAcrossMeetingTerrain(room, _speed.X);
        if (_lead is null && stopped)
        {
            Leave(room);
            return;
        }

        stopped = MoveDownMeetingTerrain(room, _speed.Y);
        if (_lead is null && stopped)
            Leave(room);
    }
}
