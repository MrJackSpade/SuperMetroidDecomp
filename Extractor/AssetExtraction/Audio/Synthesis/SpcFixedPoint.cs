
using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// The SPC sound driver's 8.8 fixed-point words (#223). Channel volume, pan, pitch (note number and fraction),
/// master volume, tempo and echo volume, and the per-tick slopes that fade them, keep a whole byte high and a
/// fraction byte low. The driver scales one value by another with <c>MUL YA</c> and keeps the product's high byte:
/// a multiplication by a fraction of 256.
/// </summary>
internal static partial class SpcFixedPoint
{
    /// <summary>Fraction bits below the whole byte.</summary>
    private const int FractionBits = 8;

    /// <summary>One whole unit, the fraction's denominator.</summary>
    private const int One = 1 << FractionBits;

    /// <summary>The driver's nine-bit sign: <c>SBC</c> leaves the borrow in bit 8 of a whole-byte difference.</summary>
    private const int NineBitSign = 0x100;

    /// <summary>The whole byte of an 8.8 word: a volume, pan position, note number or tempo.</summary>
    /// <param name="value">The 8.8 word; bits past its sixteen are dropped.</param>
    public static byte Whole(int value) => unchecked((byte)(value >> FractionBits));

    /// <summary>The fraction byte of an 8.8 word.</summary>
    /// <param name="value">The 8.8 word, whose low byte is in 256ths.</param>
    public static byte Fraction(int value) => unchecked((byte)value);

    /// <summary>The 8.8 word with whole part <paramref name="whole"/> and no fraction.</summary>
    /// <param name="whole">The whole part; only its low eight bits are kept.</param>
    public static ushort FromWhole(int whole) => unchecked((ushort)(whole << FractionBits));

    /// <summary>The 8.8 word with whole part <paramref name="whole"/> and fraction <paramref name="fraction"/>.</summary>
    /// <param name="whole">The whole part; only its low eight bits are kept.</param>
    /// <param name="fraction">The fraction in 256ths, 0 through 255.</param>
    public static ushort Compose(int whole, int fraction) => unchecked((ushort)((whole << FractionBits) | fraction));

    /// <summary>Replaces only the whole byte, as the driver's single-byte stores to a word's high half do.</summary>
    /// <param name="value">The 8.8 word, whose fraction is kept.</param>
    /// <param name="whole">Its new whole part.</param>
    public static ushort WithWhole(int value, int whole) => Compose(whole, Fraction(value));

    /// <summary>
    /// <paramref name="value"/> scaled by <paramref name="fraction"/>/256: the whole part of their product, as
    /// <c>MUL YA</c> followed by keeping Y does for byte operands.
    /// </summary>
    /// <param name="value">What is scaled, a byte or a longer word.</param>
    /// <param name="fraction">The share of it kept, in 256ths.</param>
    public static int Scale(int value, int fraction) => value * fraction >> FractionBits;

    /// <summary>
    /// The driver's per-tick 8.8 slope from a signed nine-bit whole-byte distance over <paramref name="ticks"/>:
    /// the magnitude's quotient becomes the whole byte and the remainder's fraction the low byte. A zero tick count
    /// saturates both bytes, as the native divide does.
    /// </summary>
    /// <param name="distance">The target's whole byte less the present one's; its bit 8 is taken as its sign.</param>
    /// <param name="ticks">The ticks the change is spread over, 0 through 255.</param>
    /// <returns>What is added each tick, a negative slope in two's complement.</returns>
    public static ushort DivideSigned(int distance, int ticks)
    {
        bool negative = (distance & NineBitSign) != 0;
        int magnitude = negative ? -distance : distance;
        int quotient = ticks != 0 ? Fraction(unchecked((ushort)magnitude)) / ticks : byte.MaxValue;
        int remainder = ticks != 0 ? Fraction(unchecked((ushort)magnitude)) % ticks : Fraction(unchecked((ushort)magnitude));
        int fraction = ticks != 0 ? Fraction(unchecked((ushort)(remainder * One / ticks))) : byte.MaxValue;
        int slope = quotient * One + fraction;
        return unchecked((ushort)(negative ? -slope : slope));
    }
}
