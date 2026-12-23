using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SuperMetroid.Core;

/// <summary>Reusable validation of the values Core is given. Every operation returns the validated value.</summary>
public static partial class Ensure
{
    /// <summary>Requires a non-null reference and reports the checked value's expression.</summary>
    /// <typeparam name="T">The reference's type.</typeparam>
    /// <param name="value">The reference, returned when it is not null.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentNullException">The reference is null.</exception>
    public static T NotNull<T>(
        [NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : class =>
        value ?? throw new ArgumentNullException(parameterName);

    /// <summary>Requires a read-only span of exactly the specified length.</summary>
    /// <typeparam name="T">What the span holds, which is not looked at.</typeparam>
    /// <param name="value">The span whose length is checked, returned when it is right.</param>
    /// <param name="expected">How many elements it must have.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentException">The span is shorter or longer.</exception>
    public static ReadOnlySpan<T> LengthEqual<T>(
        ReadOnlySpan<T> value,
        int expected,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value.Length != expected)
            throw new ArgumentException($"Length must equal {expected}.", parameterName);
        return value;
    }

    /// <summary>Requires a non-null array that holds at least one element.</summary>
    /// <typeparam name="T">What the array holds, which is not looked at.</typeparam>
    /// <param name="value">The array, returned when it has an element.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentException">The array is empty.</exception>
    public static T[] NotEmpty<T>(
        [NotNull] T[]? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null) =>
        NotNull(value, parameterName).Length > 0
            ? value
            : throw new ArgumentException("Value must hold at least one element.", parameterName);

    /// <summary>Requires a value of at least zero.</summary>
    /// <param name="value">The number, returned when it is not negative.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is negative.</exception>
    public static int AtLeastZero(int value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null) =>
        value >= 0 ? value : throw new ArgumentOutOfRangeException(parameterName, value, "Value must be at least zero.");

    /// <summary>Requires a value of at least zero.</summary>
    /// <param name="value">The 64-bit number, returned when it is not negative.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is negative.</exception>
    public static long AtLeastZero(long value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null) =>
        value >= 0 ? value : throw new ArgumentOutOfRangeException(parameterName, value, "Value must be at least zero.");

    /// <summary>
    /// Requires a key the table lists and returns its entry: the lookup a catalog's identity table answers, rejecting an
    /// identity the table does not hold.
    /// </summary>
    /// <typeparam name="TKey">The identity the table is keyed by.</typeparam>
    /// <typeparam name="TValue">What the table holds for each.</typeparam>
    /// <param name="table">The table looked in.</param>
    /// <param name="key">The identity whose entry is wanted.</param>
    /// <param name="parameterName">What the exception calls the key; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentOutOfRangeException">The table has no entry for the key.</exception>
    public static TValue Listed<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> table, TKey key,
        [CallerArgumentExpression(nameof(key))] string? parameterName = null)
        where TKey : notnull =>
        NotNull(table).TryGetValue(key, out TValue? value)
            ? value
            : throw new ArgumentOutOfRangeException(parameterName, key, "Value is not listed.");

    /// <summary>Requires an index within <paramref name="items"/> and returns its element.</summary>
    /// <typeparam name="T">What the list holds.</typeparam>
    /// <param name="items">The list read from.</param>
    /// <param name="index">The element's place, from 0.</param>
    /// <param name="parameterName">What the exception calls the index; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentOutOfRangeException">The list has no such place.</exception>
    public static T Element<T>(IReadOnlyList<T> items, int index,
        [CallerArgumentExpression(nameof(index))] string? parameterName = null) =>
        (uint)index < (uint)NotNull(items).Count
            ? items[index]
            : throw new ArgumentOutOfRangeException(parameterName, index, $"Index must be below {items.Count}.");

    /// <summary>
    /// Requires a written-out order of an identity's members that lists every member once (#2543): the order a save or a
    /// layering follows instead of the members' declaration order, so reordering the declaration changes neither.
    /// </summary>
    /// <typeparam name="TIdentity">The enum whose members the order lists.</typeparam>
    /// <param name="order">The members as written out, returned when it is whole.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentException">The order misses a member, lists one twice or lists a value that is no member.</exception>
    public static IReadOnlyList<TIdentity> EveryMemberOnce<TIdentity>(IReadOnlyList<TIdentity> order,
        [CallerArgumentExpression(nameof(order))] string? parameterName = null)
        where TIdentity : struct, Enum
    {
        NotNull(order, parameterName);
        TIdentity[] members = Enum.GetValues<TIdentity>();
        if (order.Count != members.Length || order.Distinct().Count() != order.Count || !members.All(order.Contains))
            throw new ArgumentException($"The order must list each of the {members.Length} {typeof(TIdentity).Name} members once.", parameterName);
        return order;
    }

    /// <summary>Requires a value between the two bounds, inclusive.</summary>
    /// <param name="minimum">The least the value may be.</param>
    /// <param name="maximum">The most it may be; one below the minimum throws whatever the value.</param>
    /// <param name="value">The number, returned when it is within the bounds.</param>
    /// <param name="parameterName">What the exception calls it; the compiler fills in the caller's expression.</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is outside the bounds.</exception>
    public static int BetweenInclusive(int minimum, int maximum, int value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (minimum > maximum)
            throw new ArgumentException("Minimum must not exceed maximum.", nameof(minimum));
        if (value < minimum || value > maximum)
            throw new ArgumentOutOfRangeException(parameterName, value, $"Value must be between {minimum} and {maximum}, inclusive.");
        return value;
    }
}
