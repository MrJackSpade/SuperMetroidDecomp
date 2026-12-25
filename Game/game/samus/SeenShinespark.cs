using Engine.Actors.Components;
using Engine.Looks;
using Engine.Mods;
using Engine.Shared;

namespace Game;

/// <summary>
/// Samus's shinespark as a look sees it (#5311), as the look that shows it in the game's place does (<c>draw_shinespark</c>):
/// whether it winds up, flies or has crashed, the way it flies, where she is and the picture she shows; and nothing to change.
/// </summary>
/// <param name="samus">Samus, whose shinespark it is, read as each thing is asked.</param>
[ModKind("seen_shinespark", ForLooks = true)]
public sealed partial class SeenShinespark(Samus samus) : IViewOf
{
    /// <summary>The shinespark she is in; null while she is in none.</summary>
    private ShinesparkState? Spark => samus.State as ShinesparkState;

    /// <inheritdoc/>
    public Godot.GodotObject Seen => samus;

    /// <summary>Where she is in the room.</summary>
    [ForMods]
    private PixelPosition Position => samus.Position;

    /// <summary>The rectangle of her body in the room.</summary>
    [ForMods]
    private LookRect Body => LookRect.Of(samus.BodyRect);

    /// <summary>Whether a shinespark of hers is winding up, waiting to be launched.</summary>
    [ForMods]
    private bool WindingUp => Spark is { IsWindingUp: true };

    /// <summary>Whether she is flying in one.</summary>
    [ForMods]
    private bool Flying => Spark is { IsWindingUp: false, IsCrashing: false };

    /// <summary>Whether one has ended and its crash plays out.</summary>
    [ForMods]
    private bool Crashing => Spark is { IsCrashing: true };

    /// <summary>The way it flies across, or flew before it crashed: 1 right, -1 left, 0 for straight up, as it winds up, and while she is in none.</summary>
    [ForMods]
    private int Across => Spark?.Way.Across ?? 0;

    /// <summary>The way it flies up or down, or flew before it crashed: -1 up, and as it winds up; 0 for level and while she is in none.</summary>
    [ForMods]
    private int Down => Spark?.Way.Down ?? 0;

    /// <summary>The picture her body shows, as a picture a look is handed (<c>seen_picture</c>), fixed as it is now; nil while she shows none.</summary>
    [ForMods]
    private SeenPicture? Picture => samus.GetNodeOrNull<ActorVisual>("Visual/Picture") is { } picture ? SeenPicture.Of(picture, samus.Room) : null;
}
