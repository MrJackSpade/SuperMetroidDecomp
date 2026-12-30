using Engine.World;

namespace Game.Enemies;

/// <summary>
/// The hand a statue holds its item out by, as the statue that sits until it has crumbled away knows it: by where it
/// is in the room, and by what it asks of the statue as it goes.
/// </summary>
public interface ICrumblingHand : IRoomEntity
{
    /// <summary>The look its statue takes once it has begun to crumble, by name; null while it rests whole.</summary>
    string? LookForItsStatue { get; }
}
