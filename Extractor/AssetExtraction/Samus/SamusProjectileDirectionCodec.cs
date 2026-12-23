using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The codec between <see cref="SamusProjectileDirection"/> and the cartridge's ten-way aim index, which numbers the
/// aim directions clockwise from up (facing right) through down to up (facing left). The cartridge's direction-indexed
/// tables (projectile headers, muzzle and flare origins, trail directions, arm-cannon covers) and a projectile's
/// direction word, whose low nibble holds it, are read by it; the flare origin tables continue past the ten directions
/// with the standing beam flare's turning placements. This is the one place a direction becomes its index or an index
/// its direction.
/// </summary>
internal static partial class SamusProjectileDirectionCodec
{
    /// <summary>The number of directions the aim index names.</summary>
    internal const int Count = 10;

    /// <summary>The directions in aim-index order.</summary>
    internal static IReadOnlyList<SamusProjectileDirection> InAimOrder { get; } =
    [
        SamusProjectileDirection.UpFacingRight, SamusProjectileDirection.UpRight, SamusProjectileDirection.Right,
        SamusProjectileDirection.DownRight, SamusProjectileDirection.DownFacingRight, SamusProjectileDirection.DownFacingLeft,
        SamusProjectileDirection.DownLeft, SamusProjectileDirection.Left, SamusProjectileDirection.UpLeft,
        SamusProjectileDirection.UpFacingLeft,
    ];

    /// <summary>The turning placements in the order the flare origin tables keep them after the ten directions.</summary>
    internal static IReadOnlyList<SamusTurningAim> TurningPlacementOrder { get; } =
        [SamusTurningAim.Up, SamusTurningAim.Neutral, SamusTurningAim.Down];

    /// <summary>The direction's aim index.</summary>
    /// <param name="direction">One of the ten aims, up and down each counted once for either facing.</param>
    /// <returns>0 through 9, clockwise from up facing right.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The direction is undefined.</exception>
    internal static byte ToAimIndex(this SamusProjectileDirection direction) => checked((byte)PlaceIn(InAimOrder, direction));

    /// <summary>The direction an aim index names.</summary>
    /// <param name="index">0 through 9, clockwise from up facing right.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index names no direction.</exception>
    internal static SamusProjectileDirection FromAimIndex(int index) =>
        index is >= 0 and < Count
            ? InAimOrder[index]
            : throw new ArgumentOutOfRangeException(nameof(index), index, "The aim index names ten directions.");

    /// <summary>
    /// The row of a flare origin table that holds the placement at <paramref name="aim"/>: a muzzle's aim index, or a
    /// turning placement's row after the ten directions.
    /// </summary>
    /// <param name="aim">Where the flare glows: at the muzzle of an aim, rows 0 through 9, or on a turning Samus, rows 10 through 12.</param>
    /// <exception cref="ArgumentException">The flare aim names neither a muzzle nor a turn.</exception>
    internal static int FlarePlacementRow(SamusFlareAim aim) =>
        aim switch
        {
            SamusFlareAim.AtMuzzle muzzle => muzzle.Direction.ToAimIndex(),
            SamusFlareAim.WhileTurning turning => Count + PlaceIn(TurningPlacementOrder, turning.HeldAim),
            _ => throw new ArgumentException("A flare is placed at a muzzle or while turning.", nameof(aim)),
        };

    /// <summary>Where <paramref name="value"/> stands in <paramref name="order"/>.</summary>
    /// <typeparam name="T">The enum the order lists.</typeparam>
    /// <param name="order">The members in the order the cartridge numbers them.</param>
    /// <param name="value">The member whose number is wanted.</param>
    /// <exception cref="ArgumentOutOfRangeException">The order does not hold the value.</exception>
    private static int PlaceIn<T>(IReadOnlyList<T> order, T value) where T : struct, Enum
    {
        for (int place = 0; place < order.Count; place++)
            if (EqualityComparer<T>.Default.Equals(order[place], value))
                return place;
        throw new ArgumentOutOfRangeException(nameof(value), value, $"Undefined {typeof(T).Name}.");
    }
}
