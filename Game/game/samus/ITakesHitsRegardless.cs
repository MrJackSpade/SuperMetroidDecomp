using Engine.World;
using Engine.Shared;

namespace Game;

/// <summary>What a blow that asks nothing lands on: it hurts whether or not a hit a moment ago has made them safe, as an edge no one is let past does.</summary>
public interface ITakesHitsRegardless
{
    /// <summary>Takes <paramref name="hit"/>, safe from hits or not.</summary>
    /// <param name="hit">The blow, by its kinds and its damage.</param>
    /// <returns>What came of it.</returns>
    HitResult TakeHitRegardless(Hit hit);
}
