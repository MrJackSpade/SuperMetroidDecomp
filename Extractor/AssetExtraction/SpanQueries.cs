using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The span queries only the extractor runs (#624): a first match and the arrays it builds from spans, without
/// copying a span to an array first. They keep <see cref="Enumerable"/>'s ordering and exception behavior; operations
/// whose result owns storage say so in their names and allocate exactly that result.
/// </summary>
internal static partial class SpanQueries
{
    /// <summary>Queries over one span of <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">What the span holds.</typeparam>
    /// <param name="span">The span queried, read in order from its first element.</param>
    extension<T>(ReadOnlySpan<T> span)
    {
        /// <summary>The first element satisfying <paramref name="predicate"/>; throws when none does, as <see cref="Enumerable.First{TSource}(IEnumerable{TSource}, Func{TSource, bool})"/> does.</summary>
        /// <param name="predicate">What the element must satisfy; it is not asked of those after the first that does.</param>
        /// <exception cref="InvalidOperationException">No element satisfies the predicate.</exception>
        internal T First(Func<T, bool> predicate)
        {
            Ensure.NotNull(predicate);
            foreach (T item in span)
            {
                if (predicate(item))
                    return item;
            }
            throw new InvalidOperationException("Sequence contains no matching element");
        }

        /// <summary>A new array of <paramref name="selector"/>'s results, in element order. Allocates exactly that array.</summary>
        /// <typeparam name="TResult">What the new array holds.</typeparam>
        /// <param name="selector">Makes an element's result, called once for each.</param>
        internal TResult[] SelectToArray<TResult>(Func<T, TResult> selector)
        {
            Ensure.NotNull(selector);
            var result = new TResult[span.Length];
            for (int index = 0; index < span.Length; index++)
                result[index] = selector(span[index]);
            return result;
        }

    }
}
