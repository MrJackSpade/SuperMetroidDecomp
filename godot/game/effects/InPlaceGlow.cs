using Engine.Actors.Components;
using Godot;

namespace Game.Effects;

/// <summary>
/// The glow of a picture drawn in place of an effect in depth (#4633 to #4637): with the 3D effects off, a shot, a blast,
/// what an enemy spits, a health pickup, the grapple beam or the charge flare shows the cartridge's
/// picture, and that picture gives off light as the effect it stands in for does: it shines over all of itself and
/// lights the room about it (<see cref="SurfaceEmission"/>), in the colours it is shown in: a hyper beam's shot shines
/// in the colours it cycles through, not those of the plasma beam it is pictured as. While the effect shows, its picture is made clear and the
/// glow with it, so the glow is given once and left. A picture that already lights the room by a glow of its own is
/// left as it is. Presentation alone: nothing of play reads it.
/// </summary>
public static class InPlaceGlow
{
    /// <summary>The name a glow given to a visual takes, beside it.</summary>
    private static string NameFor(ActorVisual visual) => $"{visual.Name}InPlaceGlow";

    /// <summary>Gives <paramref name="visual"/> its glow, unless it has one, or a glow of its own that lights the room.</summary>
    /// <exception cref="InvalidOperationException">The visual stands under nothing.</exception>
    public static void Give(ActorVisual visual)
    {
        ArgumentNullException.ThrowIfNull(visual);
        Node parent = visual.GetParent() ?? throw new InvalidOperationException($"The visual \"{visual.Name}\" stands under nothing to glow beside.");
        string name = NameFor(visual);
        if (parent.HasNode(name))
            return;
        string path = $"../{visual.Name}";
        foreach (Node sibling in parent.GetChildren())
        {
            if (sibling is SurfaceEmission { Strength: > 0 } own && own.Visual.ToString() == path)
                return;
        }

        parent.AddChild(new SurfaceEmission { Name = name, Visual = path, ShinesPast = true, FollowsColours = true });
    }
}
