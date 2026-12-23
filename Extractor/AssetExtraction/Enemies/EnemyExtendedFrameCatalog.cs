using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Extracted visual compositions for extended enemy frames as the extractor holds them (#1463): each piece's
/// placement and OAM parts, which the enemy sheet composer composes each frame's one whole picture from (#1513), and the
/// display bindings, which gameplay reads with every other extracted frame's (<see cref="EnemyFrameDisplayBindings"/>).
/// Hitbox records and callback pointers remain application-owned and never come from this JSON.
/// </summary>
public sealed partial class EnemyExtendedFrameCatalog
{
    /// <summary>The compiled frame components and display bindings.</summary>
    internal readonly EnemyExtendedFrameSelection selection;

    /// <summary>Retains validated visual components and same-family display bindings.</summary>
    /// <param name="frames">Each extended frame's sprite components, in drawing order.</param>
    /// <param name="displayFrames">The frame displayed for each frame gameplay shows.</param>
    internal EnemyExtendedFrameCatalog(
        Dictionary<EnemyFrameId, EnemyExtendedDrawComponent[]> frames,
        Dictionary<EnemyFrameId, EnemyFrameId> displayFrames) =>
        selection = new(frames, displayFrames);

    /// <summary>Maps the frame gameplay shows to the editable draw components displayed for it.</summary>
    /// <param name="frame">The frame gameplay shows.</param>
    /// <param name="components">The components in drawing order, or none where the frame is not extracted.</param>
    /// <returns>Whether the frame is extracted; an empty frame is, with no components.</returns>
    internal bool TryGetDisplay(EnemyFrameId frame, out ReadOnlyMemory<EnemyExtendedDrawComponent> components) =>
        EnemyExtendedFrames.TryGetDisplay(this, frame, out components);
}
