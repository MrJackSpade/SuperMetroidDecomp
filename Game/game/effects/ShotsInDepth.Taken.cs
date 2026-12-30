using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The things a look took the place of the game's own for, whose own pictures show.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>A thing whose look in depth a look took the place of, by its function and the thing: its own picture shows.</summary>
    private sealed class Taken
    {
        /// <summary>Whether the thing was found in the frame being settled: one that was not is forgotten.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The things a look took the place for, each by the name the look took it by and Godot's number of the thing.</summary>
    private readonly Dictionary<(string Function, ulong Thing), Taken> _taken = [];

    /// <summary>Whether a look took the place of the game's own <paramref name="function"/> for the thing <paramref name="id"/>; it is seen this frame.</summary>
    /// <param name="function">The name a look takes the place by, one of the names above.</param>
    /// <param name="id">Godot's number of the thing.</param>
    private bool IsTaken(string function, ulong id)
    {
        if (!_taken.TryGetValue((function, id), out Taken? taken))
            return false;
        taken.Seen = true;
        return true;
    }

    /// <summary>A look took the place of the game's own <paramref name="function"/> for the thing <paramref name="id"/>: its own picture, <paramref name="visual"/>, shows.</summary>
    /// <param name="function">The name the look took the place by.</param>
    /// <param name="id">Godot's number of the thing.</param>
    /// <param name="visual">The visual that shows the thing's own picture.</param>
    private void Take(string function, ulong id, ActorVisual visual)
    {
        _taken[(function, id)] = new Taken { Seen = true };
        ShowOwn(visual);
    }

    /// <summary>Shows <paramref name="visual"/> as it is, giving off light as its effect in depth would, as with effects in depth switched off.</summary>
    /// <param name="visual">The visual, which may have been made clear before.</param>
    private static void ShowOwn(ActorVisual visual)
    {
        visual.Modulate = Colors.White;
        InPlaceGlow.Give(visual);
    }

    /// <summary>
    /// <paramref name="thing"/> as a look sees it, which a look that takes the place of its look in depth is handed: a shot,
    /// an enemy, or, for what no other view is of (an effect, an enemy's remains, a pickup), where it stands.
    /// </summary>
    /// <param name="thing">A shot, an enemy, an effect, an enemy's remains or a pickup; anything else throws.</param>
    private static object SeenOf(Node2D thing) => thing switch
    {
        Projectile shot => new Engine.Looks.SeenShot(shot),
        Enemy enemy => new Engine.Looks.SeenEnemy(enemy),
        Effect effect => new Engine.Looks.SeenPosition(effect, effect.Position),
        Remains remains => new Engine.Looks.SeenPosition(remains, remains.Position),
        Pickup pickup => new Engine.Looks.SeenPosition(pickup, pickup.Position),
        _ => throw new InvalidOperationException($"\"{thing.Name}\", a {thing.GetType().Name}, is nothing a look of the effects in depth is of."),
    };
}
