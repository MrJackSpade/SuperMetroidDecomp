using Engine.Shared;

namespace Game.Enemies;

/// <summary>How a Metroid and a Mochtroid alike are pulled toward their aim.</summary>
internal static class MetroidPull
{
    /// <summary>
    /// The pull across a distance: a 1024th of the distance, counted in 256ths of a pixel and rounded down, as the
    /// cartridge's arithmetic rounds it.
    /// </summary>
    /// <param name="distance">How far past its aim it is along one axis, in whole pixels, right or down; what is given back is taken from its speed.</param>
    /// <returns>The pull, in pixels an update.</returns>
    public static Pixels Over(int distance) => Pixels.FromWhole(distance >> 2).Share(1, 256);

    /// <summary>A speed held within the fastest either way.</summary>
    /// <param name="speed">The speed along one axis, in pixels an update.</param>
    /// <param name="fastest">The fastest it may be, more than nothing.</param>
    /// <returns>The speed, no faster than that either way.</returns>
    public static Pixels Limited(Pixels speed, Pixels fastest) => speed >= fastest ? fastest : speed < -fastest ? -fastest : speed;
}
