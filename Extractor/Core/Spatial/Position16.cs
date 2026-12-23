namespace SuperMetroid.Core.Spatial;

/// <summary>An unsigned sixteen-bit position whose axes wrap past 65535.</summary>
/// <remarks>
/// This type is the one owner of the room-coordinate wrap: room, scroll and grid positions wrap at sixteen bits per
/// axis, and the game's behaviour at room edges, in door transitions and in the reproduced glitches depends on it.
/// Its translation operators and <see cref="Wrapped"/> are the only places that wrap
/// is computed for a whole position; <see cref="CoordinateAxis"/> states it for one axis.
/// </remarks>
/// <typeparam name="TSpace">The coordinate space; positions in different spaces never convert implicitly.</typeparam>
public readonly partial record struct Position16<TSpace>
    where TSpace : ISpatialSpace
{
    /// <summary>The position at two coordinates that must already lie in 0 through 65535.</summary>
    /// <param name="x">The horizontal coordinate.</param>
    /// <param name="y">The vertical coordinate.</param>
    public Position16(int x, int y)
    {
        X = checked((ushort)x);
        Y = checked((ushort)y);
    }

    /// <summary>The horizontal coordinate, 0 through 65535.</summary>
    public ushort X { get; init; }

    /// <summary>The vertical coordinate, 0 through 65535.</summary>
    public ushort Y { get; init; }

    /// <summary>The origin.</summary>
    public static Position16<TSpace> Zero => default;

    /// <summary>The position at two coordinates that must already lie in 0 through 65535.</summary>
    /// <param name="x">The distance from the left edge.</param>
    /// <param name="y">The distance from the top edge.</param>
    public static Position16<TSpace> Of(int x, int y) => new(x, y);

    /// <summary>
    /// The position a computation lands on: each computed coordinate past either end of the space continues from the
    /// other end (<see cref="CoordinateAxis.Wrap"/>).
    /// </summary>
    /// <param name="x">The computed horizontal coordinate, which may be negative or past 65535.</param>
    /// <param name="y">The computed vertical coordinate, which may be negative or past 65535.</param>
    public static Position16<TSpace> Wrapped(int x, int y) => new(CoordinateAxis.Wrap(x), CoordinateAxis.Wrap(y));

    /// <summary>Replaces the X axis with a coordinate that must already lie in 0 through 65535.</summary>
    /// <param name="x">The new horizontal coordinate; one outside the range throws rather than wrapping.</param>
    public Position16<TSpace> WithX(int x) => this with { X = checked((ushort)x) };

    /// <summary>Replaces the Y axis with a coordinate that must already lie in 0 through 65535.</summary>
    /// <param name="y">The new vertical coordinate; one outside the range throws rather than wrapping.</param>
    public Position16<TSpace> WithY(int y) => this with { Y = checked((ushort)y) };

    /// <summary>Translates by a signed offset, wrapping each axis at sixteen bits.</summary>
    /// <param name="position">Where the move starts.</param>
    /// <param name="offset">How far right and down it goes, negative for left and up.</param>
    public static Position16<TSpace> operator +(Position16<TSpace> position, Offset16<TSpace> offset) =>
        Wrapped(position.X + offset.X, position.Y + offset.Y);

    /// <summary>The wrapped signed delta from <paramref name="origin"/> to <paramref name="position"/>.</summary>
    /// <param name="position">Where the measured line ends.</param>
    /// <param name="origin">Where it starts.</param>
    public static Offset16<TSpace> operator -(Position16<TSpace> position, Position16<TSpace> origin) =>
        new(CoordinateAxis.Difference(position.X, origin.X), CoordinateAxis.Difference(position.Y, origin.Y));
}
