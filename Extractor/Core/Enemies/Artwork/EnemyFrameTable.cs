using System.Collections;

namespace SuperMetroid.Core.Enemies.Artwork;

/// <summary>A family's frames mapped to the extracted frames they show; a frame outside the table fails loudly.</summary>
/// <typeparam name="TFrame">The family's own name for the frames its species share.</typeparam>
internal sealed partial class EnemyFrameTable<TFrame> : IEnumerable<KeyValuePair<TFrame, EnemyFrameId>>
    where TFrame : notnull
{
    /// <summary>The extracted frame each family frame shows.</summary>
    private readonly Dictionary<TFrame, EnemyFrameId> _shown = [];

    /// <summary>Records that <paramref name="frame"/> shows <paramref name="shown"/>; a frame is recorded once.</summary>
    /// <param name="frame">A family frame not recorded yet; a repeat throws.</param>
    /// <param name="shown">The picture on the enemy sheets that stands for it.</param>
    internal void Add(TFrame frame, EnemyFrameId shown) => _shown.Add(frame, shown);

    /// <summary>The extracted frame <paramref name="frame"/> shows.</summary>
    /// <param name="frame">A recorded family frame; any other throws.</param>
    internal EnemyFrameId Of(TFrame frame) => _shown.TryGetValue(frame, out EnemyFrameId shown)
        ? shown
        : throw new ArgumentOutOfRangeException(nameof(frame), frame, $"No installed frame is shown by this {typeof(TFrame).Name}.");

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<TFrame, EnemyFrameId>> GetEnumerator() => _shown.GetEnumerator();

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
