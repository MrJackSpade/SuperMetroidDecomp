using System;

namespace OggVorbisEncoder;

/// <summary>What the encoder's settings do with arrays.</summary>
internal static class ArrayExtensions
{
    /// <summary>
    ///     An array of a fixed length that begins with another's elements, the rest at their default. One already of that
    ///     length is given back itself, not a copy; a longer one throws.
    /// </summary>
    /// <typeparam name="TElement">What the array holds.</typeparam>
    /// <param name="input">The elements it begins with.</param>
    /// <param name="fixedLength">How many elements it is to have.</param>
    public static TElement[] ToFixedLength<TElement>(this TElement[] input, int fixedLength)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        if (input.Length == fixedLength)
            return input;

        if (input.Length > fixedLength)
            throw new IndexOutOfRangeException(
                $"{nameof(input)} of size [{input.Length}] is greater than {nameof(fixedLength)} of [{fixedLength}]");

        var output = new TElement[fixedLength];
        Array.Copy(input, output, input.Length);

        return output;
    }
}
