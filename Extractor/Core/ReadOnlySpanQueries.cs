namespace SuperMetroid.Core;

/// <summary>
/// Queries over a <see cref="ReadOnlySpan{T}"/> without copying it to an array first (#624). Scalar queries iterate the
/// span directly and allocate nothing beyond the given delegate; they keep <see cref="Enumerable"/>'s ordering,
/// short-circuiting and exception behavior. Operations whose result owns storage say so in their names and allocate
/// exactly that result.
/// </summary>
/// <remarks>
/// With C# 14's first-class span conversions, arrays bind to these queries too, in preference to their
/// <see cref="Enumerable"/> counterparts; the results are identical.
/// </remarks>
public static partial class ReadOnlySpanQueries
{
    /// <summary>Queries over one span of <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">What the span holds.</typeparam>
    /// <param name="span">The elements queried, visited first to last.</param>
    extension<T>(ReadOnlySpan<T> span)
    {
        /// <summary>Whether any element satisfies <paramref name="predicate"/>, stopping at the first that does.</summary>
        /// <param name="predicate">The test of an element; none is made of an empty span, for which the answer is false.</param>
        public bool Any(Func<T, bool> predicate)
        {
            Ensure.NotNull(predicate);
            foreach (T item in span)
            {
                if (predicate(item))
                    return true;
            }
            return false;
        }

        /// <summary>Whether every element satisfies <paramref name="predicate"/>, stopping at the first that does not.</summary>
        /// <param name="predicate">The test of an element; none is made of an empty span, for which the answer is true.</param>
        public bool All(Func<T, bool> predicate)
        {
            Ensure.NotNull(predicate);
            foreach (T item in span)
            {
                if (!predicate(item))
                    return false;
            }
            return true;
        }

        /// <summary>The number of elements satisfying <paramref name="predicate"/>.</summary>
        /// <param name="predicate">The test of an element, made once for every one.</param>
        public int Count(Func<T, bool> predicate)
        {
            Ensure.NotNull(predicate);
            int count = 0;
            foreach (T item in span)
            {
                if (predicate(item))
                    count = checked(count + 1);
            }
            return count;
        }

        /// <summary>The checked sum of <paramref name="selector"/> over the elements; overflow throws, as in <see cref="Enumerable"/>.</summary>
        /// <param name="selector">What an element adds; an empty span sums to zero.</param>
        public int Sum(Func<T, int> selector)
        {
            Ensure.NotNull(selector);
            int sum = 0;
            foreach (T item in span)
                sum = checked(sum + selector(item));
            return sum;
        }

        /// <summary>A new dictionary keyed by <paramref name="keySelector"/>; a duplicate key throws, as in <see cref="Enumerable"/>.</summary>
        /// <typeparam name="TKey">The keys, compared in their own way.</typeparam>
        /// <typeparam name="TValue">What the dictionary holds for each key.</typeparam>
        /// <param name="keySelector">An element's key.</param>
        /// <param name="valueSelector">What an element's key is given.</param>
        public Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(Func<T, TKey> keySelector, Func<T, TValue> valueSelector)
            where TKey : notnull => span.ToDictionary(keySelector, valueSelector, comparer: null);

        /// <summary>A new dictionary keyed by <paramref name="keySelector"/> under <paramref name="comparer"/>; a duplicate key throws.</summary>
        /// <typeparam name="TKey">The keys the comparer tells apart.</typeparam>
        /// <typeparam name="TValue">What the dictionary holds for each key.</typeparam>
        /// <param name="keySelector">An element's key.</param>
        /// <param name="valueSelector">What an element's key is given.</param>
        /// <param name="comparer">When two keys are the same; null for the keys' own equality.</param>
        public Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(Func<T, TKey> keySelector, Func<T, TValue> valueSelector,
            IEqualityComparer<TKey>? comparer)
            where TKey : notnull
        {
            Ensure.NotNull(keySelector);
            Ensure.NotNull(valueSelector);
            var result = new Dictionary<TKey, TValue>(span.Length, comparer);
            foreach (T item in span)
                result.Add(keySelector(item), valueSelector(item));
            return result;
        }

    }
}
