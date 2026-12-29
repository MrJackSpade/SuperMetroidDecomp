using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// What the last holder of one of the cartridge's places for what the enemies launch and leave left there as it went:
/// where it was, in whole pixels, and the speed it had. The next thing to take the place finds it, in the same room or
/// in the next; one that sets no place or speed of its own as it is made starts from them.
/// </summary>
/// <param name="Place">Where the last holder was; the part of a pixel does not last.</param>
/// <param name="Speed">The speed the last holder had.</param>
public readonly record struct SlotLeftover(PixelPosition Place, PixelVelocity Speed)
{
    /// <summary>This, its place in whole pixels.</summary>
    public SlotLeftover AtWholePixels() => this with { Place = PixelPosition.FromWhole(Place.X.Whole, Place.Y.Whole) };
}
