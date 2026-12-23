using Engine.Actors.Components;
using Engine.Looks;
using Engine.Mods;

namespace Game.Objects;

/// <summary>
/// Maridia's glass tube as a look that draws in its place sees it (#5311, <c>draw_glass_tube</c>): the pictures its shards show
/// now, as the tube shows them, and nothing to change.
/// </summary>
/// <param name="tube">The tube seen, asked anew each time the look asks.</param>
[ModKind("seen_glass_tube", ForLooks = true)]
public sealed partial class SeenGlassTube(GlassTube tube) : IViewOf
{
    /// <inheritdoc/>
    public Godot.GodotObject Seen => tube;

    /// <summary>
    /// The picture each of its shards shows now where it is drawn, and the mirror image across the tube of each shard shown at
    /// both, as the tube shows them; none before it bursts, or once the last is gone.
    /// </summary>
    /// <returns>The pictures, each as a look is handed a picture the game showed.</returns>
    [ForMods]
    private IReadOnlyList<SeenPicture> Shards()
    {
        var shown = new List<SeenPicture>();
        foreach (ActorVisual visual in tube.ShardVisuals)
        {
            if (SeenPicture.Of(visual, tube.Room) is { } picture)
                shown.Add(picture);
        }

        return shown;
    }
}
