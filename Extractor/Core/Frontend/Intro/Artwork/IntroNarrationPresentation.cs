using System.Collections;

namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>
/// Editable UTF-8 lines and bounded glyph placement for the six English opening-narration pages.
/// Typewriter timing, audio cadence, caret behavior, input waits and scene transitions are the game's own.
/// </summary>
public sealed partial class IntroNarrationPresentation
{
    /// <summary>The six opening text pages, keyed by page in typewriter order, every page checked present as they are kept.</summary>
    private readonly IdentityTable<IntroNarrationPageId, NarrationPage> pages;

    /// <summary>Retains the six pages the extractor validated.</summary>
    /// <param name="pages">The lines of every page, by the page.</param>
    /// <exception cref="ArgumentException">A page is missing.</exception>
    internal IntroNarrationPresentation(Dictionary<IntroNarrationPageId, NarrationPage> pages) => this.pages = new(pages);

    /// <summary>Ordered editable lines for one of the six narration pages.</summary>
    /// <param name="page">The page the typewriter is to type.</param>
    internal NarrationPage GetLines(IntroNarrationPageId page) => pages[page];

    /// <summary>One page's extracted lines, in ascending text-row order.</summary>
    internal sealed partial class NarrationPage : IReadOnlyList<IntroNarrationLine>
    {
        /// <summary>The page's extracted lines.</summary>
        private readonly IntroNarrationLine[] lines;

        /// <summary>Retains the page's extracted lines.</summary>
        /// <param name="lines">Already in ascending text-row order; copied.</param>
        internal NarrationPage(IntroNarrationLine[] lines) => this.lines = [.. lines];

        /// <summary>Number of extracted lines.</summary>
        public int Count => lines.Length;

        /// <summary>The extracted line at a page position.</summary>
        /// <param name="index">From 0 at the top line; outside the page's lines it throws.</param>
        public IntroNarrationLine this[int index] =>
            (uint)index < lines.Length ? lines[index] : throw new ArgumentOutOfRangeException(nameof(index));

        /// <summary>Visits the extracted lines in ascending text-row order.</summary>
        public IEnumerator<IntroNarrationLine> GetEnumerator() => ((IEnumerable<IntroNarrationLine>)lines).GetEnumerator();
        /// <summary>Exposes the same row order to non-generic enumeration.</summary>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
