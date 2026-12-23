namespace SuperMetroid.Core.Spatial;

/// <summary>
/// An angle counted in steps of a 256th of a turn that wraps at a full turn, in the trigonometric convention: zero
/// points right and <c>64</c> up (negative Y). This is the angle the game's sine and cosine take
/// (<c>Trigonometry</c>); <see cref="RotationAngle"/> is the form with a fraction, whose whole steps are this value.
/// </summary>
public readonly partial record struct TrigonometryAngle : IComparable<TrigonometryAngle>
{
    /// <summary>Orders angles by how far they lie through the turn from zero.</summary>
    /// <param name="other">The angle compared with; the wrap at a full turn is not looked across.</param>
    public int CompareTo(TrigonometryAngle other) => RawValue.CompareTo(other.RawValue);

    /// <summary>The angle of <paramref name="rawValue"/> steps, 0 through 255.</summary>
    /// <param name="rawValue">The angle in steps of a 256th of a turn, 0 through 255.</param>
    public TrigonometryAngle(int rawValue) => RawValue = checked((byte)rawValue);

    /// <summary>The angle in steps of a 256th of a turn, 0 through 255.</summary>
    public byte RawValue { get; init; }

    /// <summary>
    /// The angle a computation in steps lands on: a turn past a full turn, or below zero, continues around the
    /// circle, as the game's angle arithmetic wraps.
    /// </summary>
    /// <param name="units">The computed angle in steps, which may lie outside one turn.</param>
    public static TrigonometryAngle Wrapped(int units) => new(unchecked((byte)units));

    /// <summary>No turn: right.</summary>
    public static TrigonometryAngle Zero { get; } = new(0);

    /// <summary>One quarter turn: up.</summary>
    public static TrigonometryAngle QuarterTurn { get; } = new(0x40);

    /// <summary>One half turn: left.</summary>
    public static TrigonometryAngle HalfTurn { get; } = new(0x80);

    /// <summary>Turns the angle by <paramref name="delta"/> signed steps, continuing around the turn.</summary>
    /// <param name="delta">How far to turn, 256 for the whole way round; negative turns back.</param>
    public TrigonometryAngle TurnedBySteps(int delta) => Wrapped(RawValue + delta);

    /// <summary>The angle turned on by <paramref name="turn"/>, wrapping around the full turn.</summary>
    /// <param name="turn">How far to turn, as an angle from zero.</param>
    public TrigonometryAngle TurnedBy(TrigonometryAngle turn) => Wrapped(RawValue + turn.RawValue);

    /// <summary>
    /// The turn from <paramref name="origin"/> to this angle the shorter way round, in steps, -128 through 127: negative
    /// when this angle lies behind the origin, as an edge compares itself with a limit it may not cross.
    /// </summary>
    /// <param name="origin">The angle the turn is measured from; one exactly opposite gives -128.</param>
    public int StepsFrom(TrigonometryAngle origin) => unchecked((sbyte)(RawValue - origin.RawValue));

    /// <summary>
    /// Which of <paramref name="directions"/> equally spaced directions, numbered from zero at <see cref="Zero"/>, lies
    /// nearest this angle: an angle halfway between two takes the later one, and an angle within half a spacing before
    /// a full turn takes the first.
    /// </summary>
    /// <param name="directions">The number of directions the turn holds, 1 through 256.</param>
    public int NearestDirection(int directions)
    {
        Ensure.BetweenInclusive(1, StepsPerTurn, directions);
        return (RawValue * directions + StepsPerTurn / 2) / StepsPerTurn % directions;
    }

    /// <summary>The steps in one full turn.</summary>
    private const int StepsPerTurn = 256;

    /// <summary>The angle turned on by <paramref name="turn"/>, wrapping around the full turn.</summary>
    /// <param name="angle">The angle turned.</param>
    /// <param name="turn">How far it is turned on, as an angle from zero.</param>
    public static TrigonometryAngle operator +(TrigonometryAngle angle, TrigonometryAngle turn) => angle.TurnedBy(turn);

    /// <summary>
    /// The angle turned back by <paramref name="turn"/>, wrapping below zero: the sine a quarter turn back is the negative
    /// cosine the up-zero headings read their vertical speed from.
    /// </summary>
    /// <param name="angle">The angle turned.</param>
    /// <param name="turn">How far it is turned back, as an angle from zero.</param>
    public static TrigonometryAngle operator -(TrigonometryAngle angle, TrigonometryAngle turn) =>
        Wrapped(angle.RawValue - turn.RawValue);

    /// <summary>Whether <paramref name="left"/> lies earlier in the turn from zero than <paramref name="right"/>.</summary>
    /// <param name="left">The angle asked about.</param>
    /// <param name="right">The angle it is compared with; an equal one answers false.</param>
    public static bool operator <(TrigonometryAngle left, TrigonometryAngle right) => left.RawValue < right.RawValue;

    /// <summary>Whether <paramref name="left"/> lies later in the turn from zero than <paramref name="right"/>.</summary>
    /// <param name="left">The angle asked about.</param>
    /// <param name="right">The angle it is compared with; an equal one answers false.</param>
    public static bool operator >(TrigonometryAngle left, TrigonometryAngle right) => left.RawValue > right.RawValue;

    /// <summary>Whether <paramref name="left"/> lies no later in the turn from zero than <paramref name="right"/>.</summary>
    /// <param name="left">The angle asked about.</param>
    /// <param name="right">The angle it is compared with; an equal one answers true.</param>
    public static bool operator <=(TrigonometryAngle left, TrigonometryAngle right) => left.RawValue <= right.RawValue;

    /// <summary>Whether <paramref name="left"/> lies no earlier in the turn from zero than <paramref name="right"/>.</summary>
    /// <param name="left">The angle asked about.</param>
    /// <param name="right">The angle it is compared with; an equal one answers true.</param>
    public static bool operator >=(TrigonometryAngle left, TrigonometryAngle right) => left.RawValue >= right.RawValue;

    /// <summary>
    /// This angle carried into the half turn from zero up to (not including) <see cref="HalfTurn"/>, keeping its
    /// position within the half turn: an angle in the other half turns back by a half turn.
    /// </summary>
    public TrigonometryAngle InFirstHalfTurn() => new(RawValue % HalfTurn.RawValue);

    /// <summary>This angle as the whole steps of an 8.8 <see cref="RotationAngle"/>.</summary>
    public RotationAngle ToAngle() => RotationAngle.FromSteps(RawValue);

    /// <inheritdoc />
    public override string ToString() => $"{RawValue}/256 turn";
}
