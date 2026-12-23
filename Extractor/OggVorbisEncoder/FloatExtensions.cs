using System.Runtime.CompilerServices;

namespace OggVorbisEncoder;

/// <summary>Turning a sample's height into decibels.</summary>
public static class FloatExtensions
{
    /// <summary>
    ///     About how many decibels a height is over a height of 1, worked out from the number's own bits: close at a power of
    ///     two, along a straight line between two of them, and about -765 for nought.
    /// </summary>
    /// <param name="x">The height; its sign does not count.</param>
    public static float ToDecibel(this float x)
    {
        var i = Unsafe.As<float, uint>(ref x);
        i &= 0x7fffffff;
        return i * 7.17711438e-7f - 764.6161886f;
    }
}
