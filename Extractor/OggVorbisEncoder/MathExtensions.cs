using System;

namespace OggVorbisEncoder;
/// <summary>Arithmetic the encoder needs that <see cref="Math"/> has not.</summary>
public static class MathExtensions
{
    /// <summary>How far a whole number is from 0; the least there is gives the greatest, one short, and does not throw.</summary>
    /// <param name="value">Any whole number, an amplitude for one.</param>
    public static int SafeAbs(int value)
    {
        // The absolute value of MinValue of int cannot be represented as int
        // So we return a value that's one less than that. This is technically 
        // "incorrect" value, because it's off by one, but for the purposes of representing
        // amplitudes and other values it shouldn't matter
        if (value == int.MinValue)
            return int.MaxValue;

        return Math.Abs(value);
    }
}
