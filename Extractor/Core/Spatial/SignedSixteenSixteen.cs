namespace SuperMetroid.Core.Spatial;

/// <summary>A signed 16.16 fixed-point displacement with explicit whole and fractional halves.</summary>
public readonly partial record struct SignedSixteenSixteen : IComparable<SignedSixteenSixteen>, System.Numerics.IUnaryNegationOperators<SignedSixteenSixteen, SignedSixteenSixteen>
{
    /// <summary>Wraps an existing signed 32-bit displacement without altering its whole and fraction bits.</summary>
    /// <param name="rawValue">The displacement in 65536ths of a pixel.</param>
    private SignedSixteenSixteen(int rawValue) => RawValue = rawValue;

    /// <summary>The displacement in 65536ths of a pixel: its whole pixels above sixteen fractional bits, signed.</summary>
    public int RawValue { get; }

    /// <summary>
    /// Combines the signed whole pixels, -32768 through 32767, and the unsigned fractional word, 0 through 65535.
    /// </summary>
    /// <param name="wholePixels">The high word: the signed whole pixels, rounded down.</param>
    /// <param name="fraction">The low word: the 65536ths of a pixel added to them, always toward positive.</param>
    public static SignedSixteenSixteen FromParts(int wholePixels, int fraction) =>
        new(unchecked((Ensure.BetweenInclusive(short.MinValue, short.MaxValue, wholePixels) << 16) |
            Ensure.BetweenInclusive(0, ushort.MaxValue, fraction)));

    /// <summary>A displacement of <paramref name="wholePixels"/> whole pixels, -32768 through 32767, with no fraction.</summary>
    /// <param name="wholePixels">The signed distance; one outside the range throws.</param>
    public static SignedSixteenSixteen FromWholePixels(int wholePixels) => FromParts(wholePixels, 0);

    /// <summary>A displacement of <paramref name="sixteenths"/> sixteenths of a pixel.</summary>
    /// <param name="sixteenths">The signed distance, 16 for one pixel; one too large for the type throws.</param>
    public static SignedSixteenSixteen FromSixteenthsOfPixel(int sixteenths) => new(checked(sixteenths * 4096));

    /// <summary>
    /// A displacement of <paramref name="numerator"/> <paramref name="denominator"/>ths of a pixel (#2491), the denominator a
    /// power of two from 1 through 65536 so the fraction is kept exactly: the precision the game's finest speeds are
    /// authored in, such as a 512th or a 2048th of a pixel.
    /// </summary>
    /// <param name="numerator">How many of the pixel's parts, negative for a move left or up.</param>
    /// <param name="denominator">How many equal parts the pixel is cut into.</param>
    /// <exception cref="ArgumentOutOfRangeException">The denominator is no power of two from 1 through 65536.</exception>
    /// <exception cref="OverflowException">The displacement lies outside the type's range.</exception>
    public static SignedSixteenSixteen FromPixelFraction(int numerator, int denominator) =>
        new(PowerOfTwoFraction.InFinestUnits(numerator, denominator, FractionsPerPixel));

    /// <summary>The fractions of a pixel the displacement counts: 65536 to the pixel.</summary>
    private const int FractionsPerPixel = 65536;

    /// <summary>The displacement in pixels, its fraction kept exactly: the amount an extracted file states (#2555).</summary>
    public decimal Pixels => RawValue / (decimal)FractionsPerPixel;

    /// <summary>
    /// The displacement of <paramref name="pixels"/> pixels (#2555), as an extracted file states it: an amount the type
    /// keeps exactly, a whole number of its finest fractions of a pixel, within its range.
    /// </summary>
    /// <param name="pixels">The signed distance, a whole number of 65536ths of a pixel.</param>
    /// <exception cref="ArgumentOutOfRangeException">The type cannot keep the amount exactly.</exception>
    public static SignedSixteenSixteen FromPixels(decimal pixels)
    {
        decimal fractions = pixels * FractionsPerPixel;
        if (fractions != decimal.Truncate(fractions) || fractions < int.MinValue || fractions > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(pixels), pixels, "The displacement cannot keep this amount of pixels exactly.");
        return new((int)fractions);
    }

    /// <summary>The zero displacement.</summary>
    public static SignedSixteenSixteen Zero => default;

    /// <summary>The whole pixels read as unsigned, 0 through 65535: a displacement of -1 whole pixels reads as 65535.</summary>
    public ushort UnsignedWholePixels => unchecked((ushort)(RawValue >> 16));

    /// <summary>The signed whole-pixel word.</summary>
    public int WholePixels => unchecked((short)(RawValue >> 16));

    /// <summary>The unsigned fractional word.</summary>
    public ushort Fraction => unchecked((ushort)RawValue);

    /// <summary>Replaces only the fraction and keeps the whole pixels, as the game does when it sets a position's fraction alone.</summary>
    /// <param name="fraction">The new low word, in 65536ths of a pixel, 0 through 65535.</param>
    public SignedSixteenSixteen WithFraction(int fraction) => FromParts(WholePixels, fraction);

    /// <summary>Adds two displacements, carrying the fraction and wrapping at 32 bits.</summary>
    /// <param name="left">One displacement.</param>
    /// <param name="right">The displacement made after it.</param>
    public static SignedSixteenSixteen operator +(SignedSixteenSixteen left, SignedSixteenSixteen right) =>
        new(unchecked(left.RawValue + right.RawValue));

    /// <summary>Subtracts two displacements, borrowing from the whole word and wrapping at 32 bits.</summary>
    /// <param name="left">The displacement taken from.</param>
    /// <param name="right">The displacement taken away, which may be the larger.</param>
    public static SignedSixteenSixteen operator -(SignedSixteenSixteen left, SignedSixteenSixteen right) =>
        new(unchecked(left.RawValue - right.RawValue));

    /// <summary>
    /// The displacement scaled by a whole factor, carrying the fraction and wrapping at 32 bits as the repeated
    /// doublings or additions the game scales a displacement with do.
    /// </summary>
    /// <param name="value">The displacement of one time over.</param>
    /// <param name="factor">How many times over; a negative one reverses it too.</param>
    public static SignedSixteenSixteen operator *(SignedSixteenSixteen value, int factor) =>
        new(unchecked(value.RawValue * factor));

    /// <summary>The displacement reversed: whole and fraction negated together, wrapping at 32 bits.</summary>
    /// <param name="value">The displacement to reverse; the most negative one stays as it is.</param>
    public static SignedSixteenSixteen operator -(SignedSixteenSixteen value) => new(unchecked(-value.RawValue));

    /// <summary>Whether the displacement points backward along its axis: its whole pixels are negative.</summary>
    public bool IsNegative => RawValue < 0;

    /// <summary>Orders displacements by their signed value.</summary>
    /// <param name="other">The displacement compared with; any leftward or upward one comes before zero.</param>
    public int CompareTo(SignedSixteenSixteen other) => RawValue.CompareTo(other.RawValue);
}
