using Engine.Actors;

namespace Game;

/// <summary>
/// A state whose movement goes on once a suit is on: a suit collected in it is laid over it
/// (<see cref="CollectingSuitState"/>), as the cartridge's suit changes her pose and leaves what moves her in place.
/// </summary>
public interface IGoesOnBeneathASuit
{
    /// <summary>Whether it has a movement now that goes on.</summary>
    bool GoesOnBeneathASuit { get; }

    /// <summary>
    /// Goes on as the suit's light lets her go, in the front view. Returns the state she is let go in; null where she is
    /// given back to this one.
    /// </summary>
    PlayerState? GoOnFromSuit(Samus samus);
}
