using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// A picture plane's values compared and searched as the bits that hold them, which the processor does many at a time.
/// Every plane's value (a pixel, a recolour region, a blend) is a plain value whose equality is its bits being the same,
/// and whose empty value is all bits clear; compared one by one through its own equality, a run of them is many times
/// slower, and the planes are compared many millions of times.
/// </summary>
internal static partial class PlaneBits
{
    /// <summary>Whether <paramref name="run"/> holds any value other than the empty one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool AnyHeld<T>(ReadOnlySpan<T> run) where T : unmanaged =>
        MemoryMarshal.AsBytes(run).ContainsAnyExcept((byte)0);
}
