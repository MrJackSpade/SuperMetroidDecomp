using System.Runtime.CompilerServices;
using Engine.Content;

namespace Game.Effects;

/// <summary>
/// What is worked out from a library's pictures and kept: for that library alone, and only while its mods are laid as
/// they were when it was worked out. A second session's library, as a game shown within a menu has, keeps its own, and
/// a mod that gives another picture at a path has it worked out anew.
/// </summary>
/// <typeparam name="TKey">What each is kept by, as a picture's name.</typeparam>
/// <typeparam name="TValue">What is kept.</typeparam>
internal sealed class KeptOfLibrary<TKey, TValue>
    where TKey : notnull
{
    private readonly ConditionalWeakTable<ContentLibrary, Kept> _byLibrary = [];

    /// <summary>What is kept for <paramref name="content"/> as its mods are laid now; nothing yet where they have been laid anew.</summary>
    /// <param name="content">The library the pictures come from.</param>
    public Dictionary<TKey, TValue> For(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        Kept kept = _byLibrary.GetOrCreateValue(content);
        if (kept.Layings != content.Layings)
        {
            kept.Made.Clear();
            kept.Layings = content.Layings;
        }

        return kept.Made;
    }

    /// <summary>What one library keeps, and the laying it was worked out under.</summary>
    private sealed class Kept
    {
        /// <summary>How many times the library's mods had been laid when these were worked out.</summary>
        public int Layings { get; set; } = -1;

        /// <summary>What is kept.</summary>
        public Dictionary<TKey, TValue> Made { get; } = [];
    }
}
