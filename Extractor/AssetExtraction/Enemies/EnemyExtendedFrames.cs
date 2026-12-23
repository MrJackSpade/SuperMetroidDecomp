using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Drawing;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The extracted extended enemy frames as the extractor holds them: a frame's draw components, the components
/// displayed for the frame gameplay shows, and their identity.
/// </summary>
internal static partial class EnemyExtendedFrames
{
    /// <summary>
    /// The components of the extracted frame <paramref name="frame"/> draws, or null when it is not extracted (#2560). The empty
    /// frame draws nothing, so it has no components and needs no stored frame.
    /// </summary>
    /// <param name="catalog">The extracted frames.</param>
    /// <param name="frame">The frame itself; no display binding is followed.</param>
    internal static ReadOnlyMemory<EnemyExtendedDrawComponent>? ComponentsOf(EnemyExtendedFrameCatalog catalog, EnemyFrameId frame) =>
        CommonEnemyEmptyFrames.IsEmpty(frame) ? ReadOnlyMemory<EnemyExtendedDrawComponent>.Empty
        : catalog.selection.Frames.TryGetValue(frame, out EnemyExtendedDrawComponent[]? components) ? new ReadOnlyMemory<EnemyExtendedDrawComponent>(components)
        // Typed as absent: a bare null would convert to an empty component list through the array conversion, and every
        // frame would read as extracted.
        : (ReadOnlyMemory<EnemyExtendedDrawComponent>?)null;

    /// <summary>
    /// The components of the extracted frame displayed for the frame gameplay shows, or null when it is not extracted: the
    /// frame its display binding selects when that frame is extracted, otherwise the frame itself.
    /// </summary>
    /// <param name="catalog">The extracted frames and their display bindings.</param>
    /// <param name="frame">The frame gameplay shows.</param>
    private static ReadOnlyMemory<EnemyExtendedDrawComponent>? DisplayedComponentsOf(EnemyExtendedFrameCatalog catalog, EnemyFrameId frame) =>
        catalog.selection.DisplayFrames.TryGetValue(frame, out EnemyFrameId selected) &&
        catalog.selection.Frames.TryGetValue(selected, out EnemyExtendedDrawComponent[]? components)
            ? new ReadOnlyMemory<EnemyExtendedDrawComponent>(components)
            : ComponentsOf(catalog, frame);

    /// <summary>Maps the frame gameplay shows to the editable draw components displayed for it.</summary>
    /// <param name="catalog">The extracted frames and their display bindings.</param>
    /// <param name="frame">The frame gameplay shows.</param>
    /// <param name="components">The components in drawing order, or none where the frame is not extracted.</param>
    /// <returns>Whether the frame is extracted; an empty frame is, with no components.</returns>
    internal static bool TryGetDisplay(EnemyExtendedFrameCatalog catalog, EnemyFrameId frame, out ReadOnlyMemory<EnemyExtendedDrawComponent> components)
    {
        if (DisplayedComponentsOf(catalog, frame) is { } displayed)
        {
            components = displayed;
            return true;
        }
        components = default;
        return false;
    }
}
